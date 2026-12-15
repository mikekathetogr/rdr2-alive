// Plan (pure): who holds a town, what that means for the street, and how many of each kind of person that asks for. No game calls.
//  Mood kinds:  player (you hold it) | gang (a gang holds it) | contested (nobody above the control line) | unknown (no influence read - nothing is spawned)
//  Modifiers:   war (a war runs against the holder, or involves a gang with a real share) | losing (the holder is at war with you or its share fell) | takeover (the holder changed in the last 3 real minutes)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DistrictLife.Core;

internal sealed class Mood
{
	public string Town = "", Kind = "unknown", Holder = "", Why = "", Short = "";
	public int HolderShare, YouShare, Trend; public bool War, Losing, Takeover; public string WarGang = "", TookFrom = "";
	public string Sig => Town + "|" + Kind + "|" + Holder + "|" + (War ? "w" : "") + (Losing ? "l" : "") + (Takeover ? "t" : "");
}

internal sealed class Targets
{
	public int Lookouts, CampMen, Civilians, Pairs; public bool Fire;   // Pairs = mother + child (2 people each)
	public int People => Lookouts + CampMen + Civilians + Pairs * 2;
	public override string ToString() => "lookouts " + Lookouts + ", camp men " + CampMen + (Fire ? " +fire" : "") + ", townsfolk " + Civilians + ", family pairs " + Pairs;
}

internal static class Plan
{
	public const string You = "vdl";

	/// "laramie:45,odriscoll:35" (WorldSim.v1.Query influence) -> row. Garbage in = empty row, never throws.
	public static Dictionary<string, int> ParseRow(string text)
	{
		var r = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(text)) return r;
		foreach (var part in text.Split(','))
		{
			int c = part.IndexOf(':'); if (c <= 0) continue;
			string k = part.Substring(0, c).Trim(); if (k.Length == 0) continue;
			if (int.TryParse(part.Substring(c + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) r[k] = v < 0 ? 0 : (v > 100 ? 100 : v);
		}
		return r;
	}

	/// the one gang with the top share above the line (a tie for the top = nobody), like WorldSim's own rule
	public static string Control(Dictionary<string, int> row, int above)
	{
		if (row == null) return null; string best = null; int bv = -1; bool tie = false;
		foreach (var kv in row) { if (kv.Value > bv) { bv = kv.Value; best = kv.Key; tie = false; } else if (kv.Value == bv) tie = true; }
		return best == null || tie || bv <= above ? null : best;
	}

	/// warGangs = gang ids a war is running with (GangWar2 wars + Outfit AtWar). trend = holder's share now minus ~2 minutes ago (0 when unknown).
	public static Mood Read(string town, Dictionary<string, int> row, string control, ICollection<string> warGangs, int trend, bool takeover, string tookFrom, int controlAbove = 60)
	{
		var m = new Mood { Town = town ?? "" };
		if (row == null || row.Count == 0) { m.Kind = "unknown"; m.Short = "no influence read yet"; m.Why = m.Town + ": no influence reading yet, so nothing is added here."; return m; }
		row.TryGetValue(You, out int you); m.YouShare = you;
		m.Holder = control ?? ""; m.Trend = trend; m.Takeover = takeover; m.TookFrom = tookFrom ?? "";
		bool Wars(string g) => warGangs != null && warGangs.Any(w => string.Equals(w, g, StringComparison.OrdinalIgnoreCase));
		if (control == null) m.Kind = "contested";
		else if (string.Equals(control, You, StringComparison.OrdinalIgnoreCase)) { m.Kind = "player"; m.Holder = You; }
		else m.Kind = "gang";
		m.HolderShare = m.Holder.Length > 0 && row.TryGetValue(m.Holder, out int hv) ? hv : 0;
		// war: against the holder, or any gang with a real share (25+) is at war with you
		if (m.Kind == "gang" && Wars(m.Holder)) { m.War = true; m.WarGang = m.Holder; }
		else foreach (var kv in row.OrderByDescending(x => x.Value)) { if (kv.Key.Equals(You, StringComparison.OrdinalIgnoreCase) || kv.Value < 25) continue; if (Wars(kv.Key)) { m.War = true; m.WarGang = kv.Key; break; } }
		m.Losing = m.Kind == "gang" && ((m.War && m.WarGang.Equals(m.Holder, StringComparison.OrdinalIgnoreCase)) || trend <= -3);
		string tn = m.Town;
		if (m.Takeover && m.Holder.Length > 0)
		{
			m.Short = "takeover";
			m.Why = tn + ": takeover - " + Gangs.The(m.Holder) + (m.TookFrom.Length > 0 ? " took it from " + Gangs.The(m.TookFrom) : " took it") + " (" + m.HolderShare + " of 100). " + (m.Kind == "player" ? "Your men are putting up their lookouts." : "Their lookouts have just gone up.");
		}
		else if (m.Kind == "player")
			m.Why = m.War ? tn + ": you hold it (" + m.YouShare + ") but there is a war with " + Gangs.Name(m.WarGang) + " - lookouts watch the road, fewer people walk."
				: tn + ": you hold it (" + m.YouShare + ") and it is calm - townsfolk, mothers and children are out, your men keep a lookout and a fire.";
		else if (m.Kind == "gang" && m.Losing)
			m.Why = tn + ": " + Gangs.Name(m.Holder) + " are losing it (" + m.HolderShare + (m.War ? ", war with them" : ", slipping " + (-trend)) + ") - almost nobody walks, one lookout stays.";
		else if (m.Kind == "gang" && m.War)
			m.Why = tn + ": " + Gangs.Name(m.Holder) + " hold it (" + m.HolderShare + ") during a war - lookouts on the road, townsfolk stay in.";
		else if (m.Kind == "gang")
			m.Why = tn + ": " + Gangs.Name(m.Holder) + " hold it (" + m.HolderShare + ") - their lookouts and camp are out, fewer townsfolk than a calm town of yours.";
		else
			m.Why = tn + ": nobody holds it (" + TopText(row) + ") - few townsfolk, no lookouts or camp.";
		if (m.Short.Length == 0) m.Short = m.Kind + (m.War ? "+war" : "") + (m.Losing ? "+losing" : "");
		return m;
	}

	public static string TopText(Dictionary<string, int> row)
	{
		return string.Join(", ", row.Where(kv => kv.Value > 0).OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key, StringComparer.Ordinal).Take(3).Select(kv => Gangs.Name(kv.Key) + " " + kv.Value));
	}

	/// night = townsfolk and children are indoors (21:00-05:00). hour 0..23
	public static bool IsNight(int hour) => hour >= 21 || hour < 5;

	public static Targets For(Mood m, DlConfig c, int hour)
	{
		var t = new Targets();
		if (m == null || m.Kind == "unknown" || !c.Enabled) return t;
		bool night = c.NightQuiet && IsNight(hour);
		double civFactor; int look; int camp; bool fire = false; int pairs = 0;
		switch (m.Kind)
		{
			case "player":
				civFactor = m.War ? 0.15 : 1.0; look = m.War ? 3 : 2; camp = m.War ? 0 : 2; fire = !m.War;
				if (!m.War) pairs = c.FamilyPairs;
				break;
			case "gang":
				if (m.Losing) { civFactor = m.War ? 0.0 : 0.1; look = 1; camp = 0; }
				else if (m.War) { civFactor = 0.15; look = 3; camp = 0; }
				else { civFactor = 0.45; look = 3; camp = 2; fire = true; }
				break;
			default: // contested
				civFactor = 0.3; look = 0; camp = 0; break;
		}
		if (m.Takeover && m.Kind == "gang") { look = Math.Max(look, 2); }
		t.Lookouts = c.Lookouts ? Math.Min(look, c.LookoutsMax) : 0;
		t.Fire = c.Campfire && fire && c.MaxProps > 0;
		t.CampMen = t.Fire ? Math.Min(camp, c.CampMenMax) : 0;
		t.Civilians = c.Civilians && !night ? (int)Math.Round(c.CivMax * civFactor, MidpointRounding.AwayFromZero) : 0;
		t.Pairs = c.Civilians && c.Families && !night && m.Kind == "player" && !m.War ? Math.Min(pairs, c.FamilyPairs) : 0;
		return t;
	}

	/// what can really be spawned under the cap: lookouts, then townsfolk, then camp men, then family pairs (two slots each). Never above cap.
	public static Targets Allocate(Targets want, int cap)
	{
		var r = new Targets { Fire = want.Fire }; int left = Math.Max(0, cap);
		r.Lookouts = Math.Min(want.Lookouts, left); left -= r.Lookouts;
		r.Civilians = Math.Min(want.Civilians, left); left -= r.Civilians;
		r.CampMen = Math.Min(want.CampMen, left); left -= r.CampMen;
		r.Pairs = Math.Min(want.Pairs, left / 2); left -= r.Pairs * 2;
		return r;
	}
}

/// holder history per town (real ms): trend of the holder's share over about two minutes, and takeover detection
internal sealed class TownWatch
{
	private readonly List<KeyValuePair<long, int>> _shares = new List<KeyValuePair<long, int>>();
	public string LastHolder; public bool HaveHolder; public long TakeoverUntilMs; public string TookFrom = ""; private string _histHolder = "";
	public const int TrendWindowMs = 120000, TakeoverMs = 180000;

	/// call with every read (a few seconds apart). holder = control id or "" (nobody)
	public void Observe(long nowMs, string holder, int holderShare)
	{
		holder = holder ?? "";
		if (HaveHolder && !string.Equals(LastHolder, holder, StringComparison.OrdinalIgnoreCase) && holder.Length > 0)
		{ TakeoverUntilMs = nowMs + TakeoverMs; TookFrom = LastHolder ?? ""; }
		LastHolder = holder; HaveHolder = true;
		if (!string.Equals(_histHolder, holder, StringComparison.OrdinalIgnoreCase)) { _shares.Clear(); _histHolder = holder; }
		_shares.Add(new KeyValuePair<long, int>(nowMs, holderShare));
		while (_shares.Count > 2 && nowMs - _shares[0].Key > TrendWindowMs + 30000) _shares.RemoveAt(0);
	}

	public bool Takeover(long nowMs) => nowMs < TakeoverUntilMs;

	/// holder's share now minus the oldest sample inside the window (needs 60+ s of history, else 0)
	public int Trend(long nowMs)
	{
		if (_shares.Count < 2) return 0;
		var last = _shares[_shares.Count - 1]; KeyValuePair<long, int>? old = null;
		foreach (var s in _shares) if (nowMs - s.Key <= TrendWindowMs) { old = s; break; }
		if (old == null || last.Key - old.Value.Key < 60000) return 0;
		return last.Value - old.Value.Value;
	}
}

/// where in a town each kind may stand: townsfolk in the inner part, lookouts and camps out toward the edge (d = metres from the town centre, r = the town's active radius)
internal static class Spots
{
	public static bool Ok(string kind, float d, float r)
	{
		if (r <= 0) return false;
		float f = d / r;
		switch (kind)
		{
			case "lookout": return f >= 0.35f && f <= 1.0f;
			case "camp": case "fire": return f >= 0.5f && f <= 1.0f;
			default: return f <= 0.8f; // civ, family
		}
	}
	/// GTA/RDR heading (degrees, 0 = +Y) that faces from (fx,fy) toward (tx,ty)
	public static float HeadingTo(float fx, float fy, float tx, float ty) { double h = Math.Atan2(-(tx - fx), ty - fy) * 180.0 / Math.PI; if (h < 0) h += 360; return (float)h; }
}
