using RDR2;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NemesisSystem;

// 1.0.4.2 (Mike 13 Dec 03:39 Q70 "I CAPTURED HIM ALIVE AND YOU CHANGED HIS NAME"; OWNERSHIP.md: Nemesis owns names).
// One registry, keyed by ped handle. The FIRST name a man gets is his name for life.
//  - NemesisMod.v1.Register(ped, name, source) -> the name to use. If he already has a different name (registry, Nemesis
//    record, Outfit claim) that name wins, the new one is refused and [NAMEMISMATCH] is logged.
//  - NemesisMod.v1.NewName(faction) -> a fresh unused name from the gang's own list (or the American list). Other mods use
//    this instead of their own name lists, then Register it.
//  - NameOf (NemesisHeld.NameFor) reads the registry first, and logs [OWNERCHECK] if any other source says something else.
//  Kill switch: NemesisMod.ini [Names] OneRegistry=false.
public partial class NemesisMod
{
	internal static bool OneRegistry1042 = true;

	internal static bool LonerGuard1042 = true;

	internal static bool NoSelfLead1045 = true;

	internal static bool TagUsesRegistry1045 = true;

	internal readonly System.Collections.Generic.HashSet<int> _nameSplitLogged1045 = new System.Collections.Generic.HashSet<int>();

	private static readonly Dictionary<int, (string Name, string Src)> _reg1042 = new Dictionary<int, (string, string)>();

	private static readonly Dictionary<int, int> _mmLogAt1042 = new Dictionary<int, int>();

	private static readonly object _regLock1042 = new object();

	private static bool _bound1042;

	internal static int Mismatches1042;

	internal static void Bind1042()
	{
		if (_bound1042)
		{
			return;
		}
		_bound1042 = true;
		try
		{
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Register", new Func<int, string, string, string>(Register1042));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.NewName", new Func<string, string>(NewName1042));
			AppDomain.CurrentDomain.SetData("NemesisMod.v1.Names.Version", "nemesis-names 1.0.4.2 (one registry)");
			if (CardBus1043)
			{
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.CardOpen", new Func<string>(CardOpen1043));
			}
		}
		catch
		{
		}
	}

	internal static string Registered1042(int h)
	{
		if (!OneRegistry1042 || h == 0)
		{
			return null;
		}
		lock (_regLock1042)
		{
			return _reg1042.TryGetValue(h, out var v) ? v.Name : null;
		}
	}

	private static bool Placeholder1042(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return true;
		}
		string t = s.Trim().ToLowerInvariant();
		return t == "a stranger" || t == "stranger" || t == "?" || t == "unknown" || t == "him" || t.StartsWith("a ") || t.StartsWith("the ") || t.StartsWith("stranger #") || t.StartsWith("woman #") || t.StartsWith("ped ");
	}

	internal static string Register1042(int h, string name, string src)
	{
		if (h == 0 || Placeholder1042(name))
		{
			return Registered1042(h) ?? name;
		}
		name = name.Trim();
		if (!OneRegistry1042)
		{
			return name;
		}
		string had = Registered1042(h);
		if (had == null)
		{
			try
			{
				had = NemesisHeld.NameForNoReg1042(h);
			}
			catch
			{
			}
			if (Placeholder1042(had))
			{
				had = null;
			}
		}
		lock (_regLock1042)
		{
			if (had != null && !string.Equals(had, name, StringComparison.OrdinalIgnoreCase))
			{
				_reg1042[h] = (had, _reg1042.TryGetValue(h, out var o) ? o.Src : "nemesis");
				Mismatch1042(h, had, name, src);
				return had;
			}
			_reg1042[h] = (name, src ?? "?");
			if (_reg1042.Count > 6000)
			{
				_reg1042.Clear();
			}
		}
		return name;
	}

	internal static void Mismatch1042(int h, string keep, string offered, string src)
	{
		Mismatches1042++;
		int now = Environment.TickCount;
		lock (_regLock1042)
		{
			if (_mmLogAt1042.TryGetValue(h, out var at) && now - at < 10000 && now >= at)
			{
				return;
			}
			_mmLogAt1042[h] = now;
		}
		try
		{
			_modRef1042?.GrudgeLog("[NAMEMISMATCH] ped " + h + ": is '" + keep + "', " + (src ?? "?") + " offered '" + offered + "' - kept '" + keep + "' (Nemesis owns names)");
		}
		catch
		{
		}
	}

	internal static NemesisMod _modRef1042;

	internal static string NewName1042(string faction)
	{
		try
		{
			Gang g = null;
			if (!string.IsNullOrEmpty(faction))
			{
				g = Gangs.ById(faction) ?? Gangs.All.FirstOrDefault((Gang x) => x != null && x.Name != null && x.Name.IndexOf(faction, StringComparison.OrdinalIgnoreCase) >= 0);
			}
			string[] first = (g?.FirstNames != null && g.FirstNames.Length > 0) ? g.FirstNames : NameBank.AmericanFirst;
			string[] last = (g?.LastNames != null && g.LastNames.Length > 0) ? g.LastNames : NameBank.AmericanLast;
			Random rng = _newNameRng1042;
			HashSet<string> used;
			lock (_regLock1042)
			{
				used = new HashSet<string>(_reg1042.Values.Select(((string Name, string Src) v) => v.Name), StringComparer.OrdinalIgnoreCase);
			}
			try
			{
				if (_modRef1042 != null)
				{
					foreach (NemesisRecord r in _modRef1042.Roster)
					{
						if (r?.Name != null)
						{
							used.Add(r.Name);
						}
					}
				}
			}
			catch
			{
			}
			string pick = null;
			for (int i = 0; i < 40; i++)
			{
				pick = first[rng.Next(first.Length)] + " " + last[rng.Next(last.Length)];
				if (!used.Contains(pick))
				{
					break;
				}
			}
			return pick;
		}
		catch
		{
			return null;
		}
	}

	private static readonly Random _newNameRng1042 = new Random();

	private void LonerRoamsSafe1042(RDR2.Ped player, long now)
	{
		if (!LonerGuard1042)
		{
			LonerRoams(player, now);
			return;
		}
		// The old loop died on one bad record ("Value cannot be null") and skipped every loner after it.
		// Same loop, one record at a time, and the log names the record and what was null.
		List<NemesisRecord> list;
		try
		{
			list = Roster.Where((NemesisRecord x) => x != null && Loner(x) && x.IsAlive && !x.PresumedDead).ToList();
		}
		catch (Exception ex)
		{
			GrudgeLog("LONER roams: roster scan failed: " + ex.Message);
			return;
		}
		foreach (NemesisRecord item in list)
		{
			try
			{
				if (!OffStage(item))
				{
					string text = ((player != null) ? NearestTown(player.Position) : null);
					if (text != null && (item.WhereNow != text || item.WhereSince > now))
					{
						item.WhereNow = text;
						item.WhereSince = now;
						_rosterDirty = true;
						GrudgeLog("LONER " + item.Name + ": met near " + text + " - he's there now");
					}
					continue;
				}
				string text2 = LonerTown(item, now);
				if (text2 != null && !item.Paralyzed && item.RestUntil <= now)
				{
					int num = (int)(3 + (uint)Seeds.Stable($"stay/{item.Id}/{item.WhereSince}") % 5u);
					if (now - item.WhereSince >= (long)num * 1440L && _rng.Next(100) < 10)
					{
						LonerRide(item, LonerNextTown(item, text2), now, line: true, $"{num} days in {text2}");
					}
				}
			}
			catch (Exception ex2)
			{
				GrudgeLog("LONER roams: skipped " + (item.Name ?? "?") + " (id " + (item.Id ?? "null") + ", where '" + (item.WhereNow ?? "null") + "'): " + ex2.GetType().Name + " " + ex2.Message);
			}
		}
	}

	internal static bool CardBus1043 = true;

	// Q34: tells Wounds (and anyone) that a Nemesis talk/interrogation card or menu is on screen, straight from the live instance.
	internal static string CardOpen1043()
	{
		NemesisMod m = _modRef1042;
		if (m == null || !CardBus1043)
		{
			return null;
		}
		try
		{
			if (m._convo != null)
			{
				return "talk";
			}
			if (m._tg != null)
			{
				return "telegraph";
			}
			if (m._menu != null && m._menu.IsOpen)
			{
				return "menu";
			}
			if (m._iniPanel != null && m._iniPanel.IsOpen)
			{
				return "settings";
			}
			if (m._bulletImpact != null && m._bulletImpact.ViewerOpen)
			{
				return "x-ray";
			}
			if (m._welcome != null && m._welcome.IsOpen)
			{
				return "welcome";
			}
			if (Game.GameTime - m._convoClosedAt < 800)
			{
				return "talk";
			}
		}
		catch
		{
		}
		return null;
	}
}
