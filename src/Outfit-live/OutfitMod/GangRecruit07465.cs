using System;
using System.Linq;

namespace OutfitMod;

// 0.7.465 (Mike 11 Dec 22:19 + 12 Dec 00:18 "we should already have this set up in place of course"): recruiting a gang
// man Nemesis has no record of. Seen 22:19: Laramie camp guard "Silas Moss (Laramie Gang)" took "Ride with me" (Nemesis
// talk path), was scored as a plain stranger (52 vs 45, no rival-gang malus) and joined under a fresh Nemesis name,
// "Irvin Middleton". Now, when Nemesis passes no gang for him but our own mod knows one (camp guard, posted man, raider,
// rider, gang relationship group...), he counts as that gang: the same rival-gang malus the hostage path already uses
// (RecruitRivalGangMalus, 8) comes off Nemesis' score, so a man who only just scraped in refuses ("I ride with the
// Laramie Gang."), and the member is saved with that gang. A man who still joins keeps the name you saw on him
// ("Silas Moss"), not a new one. Army, law and your own men are never treated as a rival gang.
// Log [GANGRECRUIT]. Kill switch: Outfit.ini GangRecruitCheck=false.
public sealed partial class OutfitScript
{
	// The name the game was already showing for this man (camp guard label, posted man), without the "(Gang)" tag.
	private string ShownBaseName07465(int ped)
	{
		try
		{
			string label = null;
			if (_guardNames.TryGetValue(ped, out var gn) && !string.IsNullOrEmpty(gn))
			{
				label = gn;
			}
			if (label == null)
			{
				PostMan pm = _postMen.ToArray().FirstOrDefault((PostMan x) => x.Ped == ped);
				if (pm != null && !string.IsNullOrEmpty(pm.Name))
				{
					label = pm.Name;
				}
			}
			if (string.IsNullOrWhiteSpace(label))
			{
				return null;
			}
			label = label.Trim();
			int i = label.LastIndexOf(" (", StringComparison.Ordinal);
			if (i > 0 && label.EndsWith(")", StringComparison.Ordinal))
			{
				label = label.Substring(0, i).Trim();
			}
			if (label.Length == 0 || label.EndsWith(" man", StringComparison.OrdinalIgnoreCase) || label == "Stranger")
			{
				return null;
			}
			return label;
		}
		catch
		{
			return null;
		}
	}

	private string RecruitGangOf07465(int ped)
	{
		string g = null;
		try
		{
			g = FactionOf(ped);
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(g))
		{
			try
			{
				g = RivalGangOf(ped);
			}
			catch
			{
			}
		}
		if (string.IsNullOrEmpty(g))
		{
			return null;
		}
		string k = g.Trim().ToLowerInvariant();
		if (k == "army" || k == "law" || k == "cop" || k == "vdl" || k == "nobody")
		{
			return null;
		}
		return g;
	}

	// Before Nemesis' verdict is turned into a reply: keep his shown name.
	private void GangRecruitName07465(int ped, JoinCtx c, ref string name)
	{
		if (!Cfg.GangRecruitCheck || ped == 0)
		{
			return;
		}
		if (Cfg.OneLifeName07513 && !PlaceholderName07511(name))
		{
			return;
		}
		string shown = ShownBaseName07465(ped);
		if (string.IsNullOrEmpty(shown) || string.Equals(shown, name, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		Log.Info("[GANGRECRUIT] ped " + ped + " keeps the name you saw: " + shown + " (Nemesis offered " + (name ?? "-") + ")");
		name = shown;
		c.Name = shown;
	}

	// After the verdict: a gang man Nemesis didn't know pays the rival-gang malus. Returns a refusal reply, or null.
	private string GangRecruitOdds07465(int ped, JoinCtx c, string name)
	{
		if (!Cfg.GangRecruitCheck || ped == 0 || !string.IsNullOrEmpty(c.Faction))
		{
			return null;
		}
		string gang = RecruitGangOf07465(ped);
		if (gang == null)
		{
			return null;
		}
		c.Faction = gang;
		string gname = Cfg.FactionName(gang);
		int malus = Math.Max(0, Cfg.Rec.RivalGangMalus);
		if (!int.TryParse(c.Score, out var score) || !int.TryParse(c.Need, out var need))
		{
			Log.Info("[GANGRECRUIT] ped " + ped + " (" + (name ?? "?") + ") counted as " + gname + " (Nemesis gave no score to adjust)");
			return null;
		}
		int now = score - malus;
		if (now >= need)
		{
			Log.Info("[GANGRECRUIT] ped " + ped + " (" + (name ?? "?") + ") is " + gname + ": score " + score + " - " + malus + " rival gang = " + now + " vs " + need + " - still joins");
			return null;
		}
		Log.Info("[GANGRECRUIT] ped " + ped + " (" + (name ?? "?") + ") is " + gname + ": score " + score + " - " + malus + " rival gang = " + now + " vs " + need + " - refuses");
		return JoinCrew.Reply("no", (string.IsNullOrEmpty(name) ? "He" : name) + ": \"I ride with the " + gname + ". Not with you.\"");
	}
}

