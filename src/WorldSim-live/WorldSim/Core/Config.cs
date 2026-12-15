// WorldSimConfig - WorldSim.ini, parsed without the game (so tests read the shipped ini too).
// ini style follows the other KATHETO mods: [Section], "Key = Value", ';' comments (also trailing).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace WorldSim.Core;

internal enum OwnerMode { Auto, Nemesis, WorldSim }

internal sealed class WorldSimConfig
{
	// [General]
	public bool Enabled = true, Notify = true;
	public int NotifySeconds = 8;
	// [Keys]
	public string OverlayKey = "Ctrl+F8", ForceTickKey = "None", ChronicleScrollKey = "Ctrl+Shift+F8";
	// [Time]
	public int TickHour = 6, MaxCatchUpDays = 7, SavePointEveryGameHours = 3, SavePointsKept = 60, LoadSettleSeconds = 20, RewindMinGameMinutes = 30;
	// [Influence]
	public OwnerMode Owner = OwnerMode.Auto;
	public int NemesisWaitSeconds = 60, ControlAbove = 60, DriftPerDay = 1, ChangeNoteMin = 3, NemesisReadSeconds = 5;
	public readonly List<string> Towns = new List<string>();                                  // display order
	public readonly Dictionary<string, string> TownDistrict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	public readonly Dictionary<string, Dictionary<string, int>> Seed = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
	public readonly Dictionary<string, string> FactionNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	public readonly List<string> WatchTowns = new List<string>();
	// [Chronicle]
	public string ChronicleFile = "WorldSim.Chronicle.txt";
	public int ChronicleKept = 200, ChronicleLinesOnScreen = 14;
	public long ChronicleMaxBytes = 4L * 1024 * 1024;
	// [World]
	public ulong WorldSeed;          // 0 = pick one on the first fresh start (kept in the save)
	// [Debug]
	public bool TestKeys = true, LogVerbose = false;
	public int OverlayRefreshMs = 500;

	public readonly List<string> Problems = new List<string>();

	public static WorldSimConfig Defaults()
	{
		var c = new WorldSimConfig();
		c.ApplyDefaultsLists();
		return c;
	}

	private void ApplyDefaultsLists()
	{
		if (Towns.Count == 0)
		{
			AddTown("Valentine", "heartlands"); AddTown("Strawberry", "big_valley"); AddTown("Rhodes", "scarlett_meadows");
			AddTown("Blackwater", "great_plains"); AddTown("Saint Denis", "bayou_nwa"); AddTown("Annesburg", "roanoke");
			AddTown("Armadillo", "cholla_springs"); AddTown("Tumbleweed", "gaptooth_ridge");
		}
		if (Seed.Count == 0) Seed["Valentine"] = ParseRow("laramie:45, odriscoll:35");
		if (WatchTowns.Count == 0) WatchTowns.Add("Valentine");
		foreach (var kv in new[] {
			("vdl", "You"), ("you", "You"), ("laramie", "Laramie"), ("odriscoll", "O'Driscolls"), ("army", "Army"), ("law", "Law"),
			("lemoyneraiders", "Lemoyne Raiders"), ("skinners", "Skinner Brothers"), ("murfree", "Murfree Brood"), ("delobo", "Del Lobos"),
			("bronte", "Bronte"), ("nightfolk", "Night Folk"), ("klan", "Klan") })
			if (!FactionNames.ContainsKey(kv.Item1)) FactionNames[kv.Item1] = kv.Item2;
	}

	private void AddTown(string town, string district)
	{
		if (!Towns.Contains(town)) Towns.Add(town);
		TownDistrict[town] = district;
	}

	public string Name(string faction)
	{
		if (string.IsNullOrEmpty(faction)) return "nobody";
		return FactionNames.TryGetValue(faction, out var n) ? n : faction;
	}

	public string CanonTown(string town)
	{
		if (town == null) return null;
		foreach (var t in Towns) if (string.Equals(t, town.Trim(), StringComparison.OrdinalIgnoreCase)) return t;
		return null;
	}

	/// "laramie:45, odriscoll:35" -> {laramie:45, odriscoll:35}; values clamped to 0..100; keys lower-case
	public static Dictionary<string, int> ParseRow(string s)
	{
		var r = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(s)) return r;
		foreach (string part in s.Split(','))
		{
			string[] p = part.Split(':');
			if (p.Length != 2) continue;
			string k = p[0].Trim().ToLowerInvariant();
			if (k.Length == 0 || !int.TryParse(p[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) continue;
			r[k] = n < 0 ? 0 : (n > 100 ? 100 : n);
		}
		return r;
	}

	public static WorldSimConfig Load(string path)
	{
		var c = new WorldSimConfig();
		if (path == null || !File.Exists(path)) { c.Problems.Add("ini not found, defaults used: " + path); c.ApplyDefaultsLists(); return c; }
		string section = "";
		bool townsSet = false, seedSet = false, watchSet = false;
		foreach (string raw in File.ReadAllLines(path))
		{
			string line = raw;
			int sc = line.IndexOf(';'); if (sc >= 0) line = line.Substring(0, sc);
			line = line.Trim();
			if (line.Length == 0) continue;
			if (line.StartsWith("[") && line.EndsWith("]")) { section = line.Substring(1, line.Length - 2).Trim(); continue; }
			int eq = line.IndexOf('=');
			if (eq <= 0) { c.Problems.Add("ignored line: " + raw.Trim()); continue; }
			string k = line.Substring(0, eq).Trim(), v = line.Substring(eq + 1).Trim();
			try { c.Set(section, k, v, ref townsSet, ref seedSet, ref watchSet); }
			catch (Exception ex) { c.Problems.Add("[" + section + "] " + k + ": " + ex.Message); }
		}
		c.ApplyDefaultsLists();
		return c;
	}

	private static bool B(string v) { return v.Equals("true", StringComparison.OrdinalIgnoreCase) || v == "1" || v.Equals("yes", StringComparison.OrdinalIgnoreCase); }
	private static int I(string v, int lo, int hi) { int n = int.Parse(v, NumberStyles.Integer, CultureInfo.InvariantCulture); if (n < lo || n > hi) throw new FormatException(v + " outside " + lo + ".." + hi); return n; }

	private void Set(string sec, string k, string v, ref bool townsSet, ref bool seedSet, ref bool watchSet)
	{
		string s = sec.ToLowerInvariant(), key = k.ToLowerInvariant();
		switch (s)
		{
		case "general":
			if (key == "enabled") Enabled = B(v); else if (key == "notify") Notify = B(v); else if (key == "notifyseconds") NotifySeconds = I(v, 1, 60); else Unknown(sec, k);
			break;
		case "keys":
			if (key == "overlaykey") OverlayKey = v; else if (key == "forcetickkey") ForceTickKey = v; else if (key == "chroniclescrollkey") ChronicleScrollKey = v; else Unknown(sec, k);
			break;
		case "time":
			if (key == "tickhour") TickHour = I(v, 0, 23);
			else if (key == "maxcatchupdays") MaxCatchUpDays = I(v, 0, 60);
			else if (key == "savepointeverygamehours") SavePointEveryGameHours = I(v, 1, 24);
			else if (key == "savepointskept") SavePointsKept = I(v, 2, 500);
			else if (key == "loadsettleseconds") LoadSettleSeconds = I(v, 0, 300);
			else if (key == "rewindmingameminutes") RewindMinGameMinutes = I(v, 1, 1440);
			else Unknown(sec, k);
			break;
		case "influence":
			if (key == "owner") Owner = (OwnerMode)Enum.Parse(typeof(OwnerMode), v, true);
			else if (key == "nemesiswaitseconds") NemesisWaitSeconds = I(v, 0, 600);
			else if (key == "controlabove") ControlAbove = I(v, 0, 99);
			else if (key == "driftperday") DriftPerDay = I(v, 0, 50);
			else if (key == "changenotemin") ChangeNoteMin = I(v, 1, 100);
			else if (key == "nemesisreadseconds") NemesisReadSeconds = I(v, 1, 120);
			else if (key == "watchtowns") { if (!watchSet) { WatchTowns.Clear(); watchSet = true; } foreach (var t in v.Split(',')) if (t.Trim().Length > 0) WatchTowns.Add(t.Trim()); }
			else if (key.StartsWith("town."))
			{
				if (!townsSet) { Towns.Clear(); TownDistrict.Clear(); townsSet = true; }
				AddTown(k.Substring(5).Trim(), v.Trim().ToLowerInvariant());
			}
			else if (key.StartsWith("seed."))
			{
				if (!seedSet) { Seed.Clear(); seedSet = true; }
				Seed[k.Substring(5).Trim()] = ParseRow(v);
			}
			else if (key.StartsWith("name.")) FactionNames[k.Substring(5).Trim().ToLowerInvariant()] = v;
			else Unknown(sec, k);
			break;
		case "chronicle":
			if (key == "file") ChronicleFile = v;
			else if (key == "kept") ChronicleKept = I(v, 10, 2000);
			else if (key == "linesonscreen") ChronicleLinesOnScreen = I(v, 3, 30);
			else if (key == "maxfilemb") ChronicleMaxBytes = I(v, 1, 100) * 1024L * 1024L;
			else Unknown(sec, k);
			break;
		case "world":
			if (key == "seed") WorldSeed = ulong.Parse(v, NumberStyles.Integer, CultureInfo.InvariantCulture); else Unknown(sec, k);
			break;
		case "debug":
			if (key == "testkeys") TestKeys = B(v); else if (key == "logverbose") LogVerbose = B(v); else if (key == "overlayrefreshms") OverlayRefreshMs = I(v, 100, 5000); else Unknown(sec, k);
			break;
		default: Unknown(sec, k); break;
		}
	}

	private void Unknown(string sec, string k) { Problems.Add("unknown key [" + sec + "] " + k + " (ignored)"); }
}
