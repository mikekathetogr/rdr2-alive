// Chronicle core (pure logic, unit tested, no game calls): config, the journal (rolling cap, dedupe, rate limit, rewind guard,
// JSON round-trip), the date / place / sentence formatting and the bus text. Game side: Game/ChronicleScript.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Chronicle.Core;

internal sealed class ChronConfig
{
	public bool Enabled = true, DebugLog = false, RewindGuard = true;
	public bool Hostage = true, Wounds = true, Notes = true, NoteShim = true;
	public bool CrewInjuries = true, PlayerInjuries = true, CrewDeaths = true, PlayerDeath = true;
	public int MaxEntries = 500, SaveSec = 20, DedupeSec = 30, CapPerMin = 24, PerPedSec = 45, MaxTextLen = 140, RewindGraceMin = 10, BootDelaySec = 15;
	public string NoteSkip = "";
	public List<string> Problems = new List<string>();
	public static ChronConfig From(Ini i)
	{
		var c = new ChronConfig();
		c.Enabled = i.B("Chronicle.Enabled", c.Enabled); c.DebugLog = i.B("Chronicle.DebugLog", c.DebugLog); c.RewindGuard = i.B("Chronicle.RewindGuard", c.RewindGuard);
		c.MaxEntries = i.I("Chronicle.MaxEntries", c.MaxEntries, 50, 2000); c.SaveSec = i.I("Chronicle.SaveSec", c.SaveSec, 5, 300);
		c.RewindGraceMin = i.I("Chronicle.RewindGraceMin", c.RewindGraceMin, 1, 1440); c.BootDelaySec = i.I("Chronicle.BootDelaySec", c.BootDelaySec, 5, 120);
		c.Hostage = i.B("Sources.Hostage", c.Hostage); c.Wounds = i.B("Sources.Wounds", c.Wounds); c.Notes = i.B("Sources.Notes", c.Notes); c.NoteShim = i.B("Sources.NoteShim", c.NoteShim);
		c.NoteSkip = i.S("Sources.NoteSkip", c.NoteSkip);
		c.CrewInjuries = i.B("Wounds.CrewInjuries", c.CrewInjuries); c.PlayerInjuries = i.B("Wounds.PlayerInjuries", c.PlayerInjuries);
		c.CrewDeaths = i.B("Wounds.CrewDeaths", c.CrewDeaths); c.PlayerDeath = i.B("Wounds.PlayerDeath", c.PlayerDeath);
		c.DedupeSec = i.I("Limits.DedupeSec", c.DedupeSec, 0, 600); c.CapPerMin = i.I("Limits.CapPerMin", c.CapPerMin, 4, 120);
		c.PerPedSec = i.I("Limits.PerPedSec", c.PerPedSec, 0, 600); c.MaxTextLen = i.I("Limits.MaxTextLen", c.MaxTextLen, 60, 300);
		c.Problems.AddRange(i.Problems); return c;
	}
	public bool SkipCat(string cat)
	{
		if (string.IsNullOrWhiteSpace(NoteSkip) || string.IsNullOrEmpty(cat)) return false;
		foreach (var p in NoteSkip.Split(',', ';')) if (p.Trim().Equals(cat.Trim(), StringComparison.OrdinalIgnoreCase)) return true;
		return false;
	}
}

/// the master switch as a static (TestBench reads it by reflection, like the other mods' switch fields)
internal static class ChronState { public static bool Enabled = true; }

internal sealed class Entry
{
	public int Seq; public long T; public string Place = "", Kind = "", Text = "";
}

/// the rolling journal. T = game minutes since 1 Jan 1800 (the same clock GangWar2 uses for days). Never throws on bad input.
internal sealed class Journal
{
	public const string Format = "chronicle-save"; public const int Version = 1;
	public readonly List<Entry> Items = new List<Entry>();
	public int NextSeq = 1; public long StartDay; // StartDay = game day (days since 1800) of "Day 1"; 0 = not set yet
	public int Added, DupeDropped, CooldownDropped, RateDropped, RolledOff, Rewound;
	public bool Dirty;
	private readonly Dictionary<string, int> _seen = new Dictionary<string, int>(StringComparer.Ordinal);
	private readonly Dictionary<string, int> _cool = new Dictionary<string, int>(StringComparer.Ordinal);
	private readonly Queue<int> _stamps = new Queue<int>();

	public static long Day(long t) => t < 0 ? 0 : t / 1440;
	public int DayNumber(long t) { if (StartDay <= 0) return 1; long d = Day(t) - StartDay + 1; return d < 1 ? 1 : (d > 99999 ? 99999 : (int)d); }

	/// make one clean sentence: no control chars / bars, one space between words, capital first letter, a full stop, cut at maxLen on a word edge
	public static string Clean(string s, int maxLen)
	{
		if (string.IsNullOrWhiteSpace(s)) return "";
		var sb = new StringBuilder(s.Length); bool sp = false;
		foreach (char ch in s)
		{
			char c = ch;
			if (c == '|' || c == '~') c = ' ';
			if (char.IsControl(c) || char.IsWhiteSpace(c)) { sp = true; continue; }
			if (c > 126 && c != '\u2019') { if (c == '\u2018' || c == '\u201C' || c == '\u201D') c = '\''; else if (c == '\u2013' || c == '\u2014') c = '-'; else { c = '?'; } }
			if (c == '\u2019') c = '\'';
			if (sp && sb.Length > 0) sb.Append(' '); sp = false; sb.Append(c);
		}
		string t = sb.ToString().Trim(); if (t.Length == 0) return "";
		t = char.ToUpperInvariant(t[0]) + t.Substring(1);
		if (maxLen < 20) maxLen = 20;
		if (t.Length > maxLen) { int cut = t.LastIndexOf(' ', Math.Max(0, maxLen - 4)); if (cut < maxLen / 2) cut = maxLen - 3; t = t.Substring(0, cut).TrimEnd(' ', ',', ';', ':') + "..."; }
		else { char l = t[t.Length - 1]; if (l != '.' && l != '!' && l != '?') t += "."; }
		return t;
	}
	public static string CleanPlace(string s)
	{
		if (string.IsNullOrWhiteSpace(s)) return "";
		var sb = new StringBuilder(); foreach (char c in s.Trim()) { if (c == '|' || c == '~' || char.IsControl(c) || c > 126) continue; sb.Append(c); }
		string t = sb.ToString().Trim(); return t.Length > 40 ? t.Substring(0, 40).Trim() : t;
	}
	public static string CleanKind(string s)
	{
		if (string.IsNullOrWhiteSpace(s)) return "NOTE";
		var sb = new StringBuilder(); foreach (char c in s.Trim().ToUpperInvariant()) { if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_' || c == '-') sb.Append(c); }
		string t = sb.ToString(); return t.Length == 0 ? "NOTE" : (t.Length > 16 ? t.Substring(0, 16) : t);
	}

	/// add one entry. why = null when added, else the reason it was dropped. coolKey = per-subject cooldown (e.g. "hostage|ped 123"), or null.
	public Entry Add(long t, string place, string kind, string text, int nowMs, ChronConfig c, string coolKey, out string why)
	{
		why = null;
		string txt = Clean(text, c.MaxTextLen);
		if (txt.Length == 0) { why = "empty text"; return null; }
		kind = CleanKind(kind); place = CleanPlace(place);
		string key = kind + "|" + txt;
		if (c.DedupeSec > 0 && _seen.TryGetValue(key, out int at) && unchecked(nowMs - at) >= 0 && unchecked(nowMs - at) < c.DedupeSec * 1000) { DupeDropped++; why = "same line " + (unchecked(nowMs - at) / 1000) + " s ago"; return null; }
		if (coolKey != null && c.PerPedSec > 0 && _cool.TryGetValue(coolKey, out int cat) && unchecked(nowMs - cat) >= 0 && unchecked(nowMs - cat) < c.PerPedSec * 1000) { CooldownDropped++; why = "cooldown " + coolKey; return null; }
		while (_stamps.Count > 0 && (unchecked(nowMs - _stamps.Peek()) >= 60000 || unchecked(nowMs - _stamps.Peek()) < 0)) _stamps.Dequeue();
		if (_stamps.Count >= c.CapPerMin) { RateDropped++; why = "rate limit " + c.CapPerMin + "/min"; return null; }
		_stamps.Enqueue(nowMs); _seen[key] = nowMs; if (coolKey != null) _cool[coolKey] = nowMs;
		if (_seen.Count > 400) Prune(_seen, nowMs, Math.Max(1, c.DedupeSec) * 1000);
		if (_cool.Count > 400) Prune(_cool, nowMs, Math.Max(1, c.PerPedSec) * 1000);
		if (StartDay <= 0) StartDay = Math.Max(1, Day(t));
		var e = new Entry { Seq = NextSeq++, T = t, Place = place, Kind = kind, Text = txt };
		Items.Add(e); Added++; Dirty = true;
		Trim(c.MaxEntries);
		return e;
	}
	private static void Prune(Dictionary<string, int> d, int nowMs, int keepMs)
	{
		foreach (var k in d.Where(kv => unchecked(nowMs - kv.Value) >= keepMs || unchecked(nowMs - kv.Value) < 0).Select(kv => kv.Key).ToList()) d.Remove(k);
	}
	public void Trim(int cap)
	{
		cap = Rng.Clamp(cap, 50, 2000);
		int over = Items.Count - cap; if (over > 0) { Items.RemoveRange(0, over); RolledOff += over; Dirty = true; }
	}

	/// the rewind guard: the game clock is now earlier than entries we hold (an older game save was loaded, or a new game started).
	/// Drops entries more than graceMin game minutes in the future. Returns how many were dropped.
	public int Rewind(long nowT, int graceMin)
	{
		if (nowT <= 0) return 0;
		int n = Items.RemoveAll(e => e.T > nowT + Math.Max(1, graceMin));
		if (n > 0) { Rewound += n; Dirty = true; _seen.Clear(); _cool.Clear(); }
		if (StartDay > Day(nowT)) { StartDay = Day(nowT); Dirty = true; }
		return n;
	}

	/// remove every entry of one kind (the TestBench self-test cleans up after itself)
	public int RemoveKind(string kind) { int n = Items.RemoveAll(e => e.Kind == CleanKind(kind)); if (n > 0) { Dirty = true; _seen.Clear(); _cool.Clear(); } return n; }

	public List<Entry> Recent(int n) { n = Rng.Clamp(n, 1, 500); var r = new List<Entry>(); for (int i = Items.Count - 1; i >= 0 && r.Count < n; i--) r.Add(Items[i]); return r; }

	// ---- persistence (tree for SaveStore.Wrap / Unwrap) ----
	public Dictionary<string, object> ToData()
	{
		var d = new Dictionary<string, object>();
		d["start"] = StartDay; d["seq"] = NextSeq;
		var l = new List<object>(Items.Count);
		foreach (var e in Items) l.Add(new List<object> { e.Seq, e.T, e.Place, e.Kind, e.Text });
		d["e"] = l; return d;
	}
	public static Journal FromData(Dictionary<string, object> d, int cap)
	{
		var j = new Journal();
		j.StartDay = CJson.Lg(d, "start", 0); j.NextSeq = Math.Max(1, CJson.I(d, "seq", 1));
		foreach (var o in CJson.L(d, "e"))
		{
			var a = o as List<object>; if (a == null || a.Count < 5) throw new FormatException("entry shape");
			if (!(a[0] is double s) || !(a[1] is double t)) throw new FormatException("entry numbers");
			j.Items.Add(new Entry { Seq = (int)s, T = (long)t, Place = a[2] as string ?? "", Kind = a[3] as string ?? "", Text = a[4] as string ?? "" });
		}
		int mx = 0; foreach (var e in j.Items) if (e.Seq > mx) mx = e.Seq; if (j.NextSeq <= mx) j.NextSeq = mx + 1;
		j.Trim(cap); j.Dirty = false; j.RolledOff = 0; return j;
	}
}

/// dates, times, the line formats the menu and the file use
internal static class Fmt
{
	private static readonly DateTime Epoch = new DateTime(1800, 1, 1);
	public static long Minutes(int year, int month1, int day, int hour, int minute)
	{
		int y = Rng.Clamp(year, 1, 9998), mo = Rng.Clamp(month1, 1, 12), d = Rng.Clamp(day, 1, DateTime.DaysInMonth(y, mo));
		return (long)(new DateTime(y, mo, d) - Epoch).TotalMinutes + Rng.Clamp(hour, 0, 23) * 60 + Rng.Clamp(minute, 0, 59);
	}
	public static bool PlausibleYear(int y) => y >= 1895 && y <= 1912;
	public static DateTime At(long t) { try { return Epoch.AddMinutes(Math.Max(0, Math.Min(t, 4000000000L))); } catch { return Epoch; } }
	public static string Date(long t) => At(t).ToString("d MMM yyyy", CultureInfo.InvariantCulture);
	public static string Time(long t) => At(t).ToString("HH:mm", CultureInfo.InvariantCulture);
	public static string Heading(Journal j, long t) => "Day " + j.DayNumber(t).ToString(CultureInfo.InvariantCulture) + " - " + Date(t);
	/// the flat form: "Day 4, 21:40, Valentine: Silas tied Elton Olden."
	public static string Line(Journal j, Entry e) => "Day " + j.DayNumber(e.T).ToString(CultureInfo.InvariantCulture) + ", " + Time(e.T) + (e.Place.Length > 0 ? ", " + e.Place : "") + ": " + e.Text;
	/// the menu form under a day heading: "21:40  Valentine: text"
	public static string MenuLine(Entry e) => Time(e.T) + "  " + (e.Place.Length > 0 ? e.Place + ": " : "") + e.Text;
	/// bus record: E|seq|day|HH:mm|date|place|kind|text   (text and place never hold a bar)
	public static string Record(Journal j, Entry e) => "E|" + e.Seq.ToString(CultureInfo.InvariantCulture) + "|" + j.DayNumber(e.T).ToString(CultureInfo.InvariantCulture) + "|" + Time(e.T) + "|" + Date(e.T) + "|" + e.Place + "|" + e.Kind + "|" + e.Text;
	public sealed class Rec { public int Seq, Day; public string Time, Date, Place, Kind, Text; }
	public static Rec ParseRecord(string line)
	{
		if (string.IsNullOrEmpty(line) || !line.StartsWith("E|", StringComparison.Ordinal)) return null;
		var p = line.Split(new[] { '|' }, 8); if (p.Length < 8) return null;
		if (!int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int seq) || !int.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int day)) return null;
		return new Rec { Seq = seq, Day = day, Time = p[3], Date = p[4], Place = p[5], Kind = p[6], Text = p[7] };
	}
	/// the bus answer: "version", "count", "enabled", "recent" + n (newest first), "day"
	public static string Query(Journal j, bool enabled, string version, string what, string arg, long nowT)
	{
		switch ((what ?? "").ToLowerInvariant())
		{
			case "version": return version;
			case "enabled": return enabled ? "1" : "0";
			case "count": return j.Items.Count.ToString(CultureInfo.InvariantCulture);
			case "day": return j.DayNumber(nowT).ToString(CultureInfo.InvariantCulture);
			case "recent":
				{
					int n = 20; if (!string.IsNullOrEmpty(arg)) int.TryParse(arg, NumberStyles.Integer, CultureInfo.InvariantCulture, out n); if (n <= 0) n = 20;
					return string.Join("\n", j.Recent(n).Select(e => Record(j, e)));
				}
		}
		return null;
	}
	/// day groups for a newest-first record list: heading "Day 4 - 12 Oct 1899", lines "21:40  Valentine: text"
	public static List<KeyValuePair<string, List<string>>> Groups(IEnumerable<Rec> recent)
	{
		var res = new List<KeyValuePair<string, List<string>>>(); string cur = null; List<string> lines = null;
		foreach (var r in recent)
		{
			string h = "Day " + r.Day.ToString(CultureInfo.InvariantCulture) + " - " + r.Date;
			if (h != cur) { cur = h; lines = new List<string>(); res.Add(new KeyValuePair<string, List<string>>(h, lines)); }
			lines.Add(r.Time + "  " + (string.IsNullOrEmpty(r.Place) ? "" : r.Place + ": ") + r.Text);
		}
		return res;
	}
}

internal sealed class District { public string Key, Name, Town; public float TX, TY; }

/// where Mike is: the game's own district zone (type 10, same keys as Outfit / Nemesis) + the nearest of the eight towns
internal static class Places
{
	public static readonly District[] All =
	{
		new District { Key = "heartlands", Name = "the Heartlands", Town = "Valentine", TX = -324.63f, TY = 803.98f },
		new District { Key = "scarlett_meadows", Name = "Scarlett Meadows", Town = "Rhodes", TX = 1328.17f, TY = -1293.22f },
		new District { Key = "bayou_nwa", Name = "Bayou Nwa", Town = "Saint Denis", TX = 2824.86f, TY = -1319.70f },
		new District { Key = "roanoke", Name = "Roanoke Ridge", Town = "Annesburg", TX = 2932.45f, TY = 1302.07f },
		new District { Key = "big_valley", Name = "Big Valley", Town = "Strawberry", TX = -1789.69f, TY = -387.86f },
		new District { Key = "great_plains", Name = "the Great Plains", Town = "Blackwater", TX = -785.28f, TY = -1323.79f },
		new District { Key = "cholla_springs", Name = "Cholla Springs", Town = "Armadillo", TX = -3687.33f, TY = -2622.47f },
		new District { Key = "gaptooth_ridge", Name = "Gaptooth Ridge", Town = "Tumbleweed", TX = -5485.73f, TY = -2938.13f },
		new District { Key = "bluewater_marsh", Name = "Bluewater Marsh" }, new District { Key = "bluegill_marsh", Name = "Bluegill Marsh" },
		new District { Key = "cumberland", Name = "Cumberland Forest" }, new District { Key = "grizzlies_east", Name = "the Grizzlies" },
		new District { Key = "grizzlies_west", Name = "the Grizzlies" }, new District { Key = "grizzlies", Name = "the Grizzlies" },
		new District { Key = "tall_trees", Name = "Tall Trees" }, new District { Key = "hennigans_stead", Name = "Hennigan's Stead" }, new District { Key = "rio_bravo", Name = "Rio Bravo" },
	};
	/// the game's joaat-style string hash, as Outfit's N.Hash2 (lower-cased UTF-8, one-at-a-time)
	public static uint Hash(string s)
	{
		uint h = 0; foreach (byte b in Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant())) { h += b; h += h << 10; h ^= h >> 6; }
		h += h << 3; h ^= h >> 11; h += h << 15; return h;
	}
	private static Dictionary<uint, District> _by;
	public static District ByZone(uint zoneHash)
	{
		if (_by == null) { var d = new Dictionary<uint, District>(); foreach (var x in All) d[Hash(x.Key.ToUpperInvariant())] = x; _by = d; }
		return zoneHash != 0 && _by.TryGetValue(zoneHash, out var r) ? r : null;
	}
	/// "Valentine" within townM, "near Valentine" within nearM, else the district name, else ""
	public static string Name(District zone, float x, float y, float townM = 450f, float nearM = 1600f)
	{
		District best = null; float bd = float.MaxValue;
		foreach (var d in All) { if (d.Town == null) continue; float dx = d.TX - x, dy = d.TY - y, dd = (float)Math.Sqrt(dx * dx + dy * dy); if (dd < bd) { bd = dd; best = d; } }
		if (best != null && bd <= townM) return best.Town;
		if (best != null && bd <= nearM) return "near " + best.Town;
		return zone != null ? zone.Name : "";
	}
}

internal sealed class Said { public string Kind, Text, CoolKey; }

/// turns bus facts into plain sentences. null = not worth a line. who: "you" (Mike), "crew" (a member of the gang), "other".
internal static class Narrator
{
	private static string Cap(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

	public static Said Hostage(string kind, string detail, string name, int ped)
	{
		string n = string.IsNullOrWhiteSpace(name) ? "a man" : name.Trim(); detail = (detail ?? "").Trim().ToLowerInvariant();
		string ck = "hostage|" + ped; string text;
		switch ((kind ?? "").ToLowerInvariant())
		{
			case "captured":
				switch (detail)
				{
					case "holdup": text = "You held up " + n + " and tied them up"; break;
					case "hogtie": text = "You hogtied " + n; break;
					case "downed": text = "You tied up " + n + " after knocking them down"; break;
					case "rear_grapple": text = "You grabbed " + n + " from behind and tied them up"; break;
					case "crew": text = "Your crew tied up " + n; break;
					case "api": text = Cap(n) + " was tied up"; break;
					default: text = Cap(n) + " was taken prisoner"; break;
				}
				return new Said { Kind = "HOSTAGE", Text = text, CoolKey = ck };
			case "released":
				if (detail == "menu" || detail == "prompt" || detail == "told_to_run" || detail == "pin let go") return new Said { Kind = "HOSTAGE", Text = "You let " + n + " go", CoolKey = ck + "|let" };
				return null; // despawned / hogtie_ended / hogtie_failed / escaped / api / player_died are bookkeeping, not story
			case "letgo": return new Said { Kind = "HOSTAGE", Text = "You let " + n + " go", CoolKey = ck + "|let" };
			case "escaped": return new Said { Kind = "HOSTAGE", Text = Cap(n) + " got away", CoolKey = ck + "|esc" };
			case "recaptured": return new Said { Kind = "HOSTAGE", Text = Cap(n) + " was caught again", CoolKey = ck + "|rec" };
			case "executed": return new Said { Kind = "HOSTAGE", Text = Cap(n) + (detail == "hanged" ? " was hanged" : " was executed"), CoolKey = ck + "|end" };
			case "died": return new Said { Kind = "HOSTAGE", Text = Cap(n) + " died in captivity", CoolKey = ck + "|end" };
			case "interrogated": return new Said { Kind = "HOSTAGE", Text = "You questioned " + n, CoolKey = ck + "|ask" };
		}
		return null;
	}

	private static readonly Dictionary<string, string> Severe = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "Head", "a head wound" }, { "Heart", "a wound to the heart" }, { "Aorta", "a torn aorta" }, { "Lung", "a punctured lung" }, { "Liver", "a liver wound" }, { "Kidney", "a kidney wound" },
		{ "Spleen", "a spleen wound" }, { "Stomach", "a stomach wound" }, { "Gut", "a gut wound" }, { "Spine", "a spine injury" }, { "NeckArtery", "a cut neck artery" },
		{ "FemoralArtery", "a cut leg artery" }, { "BrachialArtery", "a cut arm artery" }, { "Fracture", "a broken bone" }, { "Concussion", "a concussion" }, { "VenaCava", "a deep belly wound" }, { "Bladder", "a belly wound" },
	};
	/// "Fracture(Left Leg)" / "Flesh,Fracture@LeftLeg (api)" / "Head" -> the severe ones as plain words ("a broken bone (left leg)"); none = ""
	public static string SevereWords(string detail)
	{
		if (string.IsNullOrWhiteSpace(detail)) return "";
		var found = new List<string>();
		foreach (string raw in detail.Split(','))
		{
			string tok = raw.Trim(); if (tok.EndsWith("(api)", StringComparison.OrdinalIgnoreCase)) tok = tok.Substring(0, tok.Length - 5).Trim();
			if (tok.Length == 0) continue;
			int n = 0; while (n < tok.Length && char.IsLetter(tok[n])) n++;
			if (n == 0 || !Severe.TryGetValue(tok.Substring(0, n), out string words)) continue;
			string limb = ""; string rest = tok.Substring(n).Trim();
			if (rest.StartsWith("(") && rest.EndsWith(")") && rest.Length > 2) limb = rest.Substring(1, rest.Length - 2);
			else if (rest.StartsWith("@") && rest.Length > 1) limb = rest.Substring(1);
			limb = SplitCamel(limb.Trim()).ToLowerInvariant();
			string w = limb.Length > 0 && limb.Length < 24 ? words + " (" + limb + ")" : words;
			if (!found.Contains(w)) found.Add(w);
			if (found.Count >= 2) break;
		}
		return string.Join(" and ", found);
	}
	private static string SplitCamel(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		var sb = new StringBuilder(); for (int i = 0; i < s.Length; i++) { if (i > 0 && char.IsUpper(s[i]) && char.IsLower(s[i - 1])) sb.Append(' '); sb.Append(s[i]); }
		return sb.ToString().Trim();
	}

	public static Said Wounds(ChronConfig c, string kind, string detail, string name, string who, int ped)
	{
		bool you = who == "you", crew = who == "crew"; if (!you && !crew) return null;
		string n = string.IsNullOrWhiteSpace(name) ? "A man of yours" : name.Trim(); string ck = "wounds|" + ped;
		switch ((kind ?? "").ToLowerInvariant())
		{
			case "wounded":
				{
					if ((you && !c.PlayerInjuries) || (crew && !c.CrewInjuries)) return null;
					string w = SevereWords(detail); if (w.Length == 0) return null;
					return new Said { Kind = "WOUND", Text = (you ? "You were badly hurt: " : Cap(n) + " was badly hurt: ") + w, CoolKey = ck + "|hurt" };
				}
			case "died":
				{
					if (you ? !c.PlayerDeath : !c.CrewDeaths) return null;
					bool bled = (detail ?? "").IndexOf("bled", StringComparison.OrdinalIgnoreCase) >= 0 || (detail ?? "").IndexOf("bleed", StringComparison.OrdinalIgnoreCase) >= 0;
					return new Said { Kind = "DEATH", Text = you ? (bled ? "You bled out" : "You were killed") : Cap(n) + (bled ? " bled to death" : " was killed"), CoolKey = ck + "|dead" };
				}
			case "revived":
				if ((you && !c.PlayerInjuries) || (crew && !c.CrewInjuries)) return null;
				return new Said { Kind = "WOUND", Text = you ? "You were brought back from the edge" : Cap(n) + " was brought back from the edge", CoolKey = ck + "|rev" };
			case "stabilized":
				if (you || !c.CrewInjuries) return null;
				return new Said { Kind = "WOUND", Text = Cap(n) + " was patched up and stabilised", CoolKey = ck + "|stab" };
		}
		return null;
	}
}

internal static class WorldSimImport
{
	private static readonly System.Text.RegularExpressions.Regex Rx = new System.Text.RegularExpressions.Regex(@"^Day \S+ (?:\([^)]*\) )?(?<place>[^:]{0,40}): (?<text>.*?)(?:  \[[^\]]*\])?$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
	/// one line of WorldSim's own chronicle ("Day 3 (12 Oct 1899) Valentine: text  [source]") -> place + text. "World" = no place.
	public static bool Parse(string line, out string place, out string text)
	{
		place = ""; text = "";
		if (string.IsNullOrWhiteSpace(line)) return false;
		var m = Rx.Match(line.Trim()); if (!m.Success) return false;
		place = m.Groups["place"].Value.Trim(); if (place == "World") place = ""; text = m.Groups["text"].Value.Trim();
		return text.Length > 0;
	}
}
