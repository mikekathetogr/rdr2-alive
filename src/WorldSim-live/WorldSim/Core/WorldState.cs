// WorldState - everything WorldSim owns and saves (pure, unit-tested on the box).
// Save file: { format, version, check (FNV-1a of the data text), data }. A file that fails any check is rejected whole,
// never half-read (SaveStore then falls back to the 3 backups).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WorldSim.Core;

internal sealed class ChronicleEntry
{
	public long Seq, Abs = -1;
	public int Day;                 // WorldSim day number (1 = the first day WorldSim saw), 0 = not anchored yet
	public string Place = "", Cat = "", Text = "", Source = "";

	public string Line()
	{
		string when = Abs < 0 ? "Day ?" : "Day " + Day + " (" + GameClock.Stamp(Abs) + ")";
		return when + " " + (string.IsNullOrEmpty(Place) ? "World" : Place) + ": " + Text + (string.IsNullOrEmpty(Source) ? "" : "  [" + Source + "]");
	}
}

internal sealed class WorldState
{
	public const string Format = "KATHETO.WorldSim.save";
	public const int SchemaVersion = 1;
	public const string ModVersion = "0.1.0";

	public string WrittenBy = ModVersion;
	public long SaveSeq;
	public ulong WorldSeed;
	public bool Anchored;
	public int StartTickDay = -1, LastTickDay = -1;
	public long LastClockAbs = -1, LastSavePointAbs = -1;
	public long TicksRun, DaysSkipped, Restores, ChronicleSeq;
	public string LastTickReal = "-", OwnerLast = "";
	/// WorldSim's own influence table: used ONLY while WorldSim is the influence owner (no Nemesis). town -> faction -> 0..100
	public Dictionary<string, Dictionary<string, int>> Own = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
	/// what the owner showed at the last dawn (for the "what changed today" lines). town -> faction -> value
	public Dictionary<string, Dictionary<string, int>> Seen = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
	public Dictionary<string, string> SeenControl = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	public List<ChronicleEntry> Chronicle = new List<ChronicleEntry>();

	public int DayNumber(int tickDay) { return StartTickDay < 0 ? 0 : tickDay - StartTickDay + 1; }

	public static WorldState Fresh(WorldSimConfig cfg, ulong seed)
	{
		var s = new WorldState { WorldSeed = seed == 0 ? 1 : seed };
		foreach (var t in cfg.Towns)
			s.Own[t] = cfg.Seed.TryGetValue(t, out var row) ? Influence.Copy(row) : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		return s;
	}

	/// baseline (from the ini seed) for drift
	public static Dictionary<string, int> Baseline(WorldSimConfig cfg, string town)
	{
		return cfg.Seed.TryGetValue(town, out var row) ? row : new Dictionary<string, int>();
	}

	// ---------------- writing ----------------
	public string DataJson()
	{
		var sb = new StringBuilder(4096);
		sb.Append("{\n    \"writtenBy\": "); MiniJson.Q(sb, WrittenBy);
		sb.Append(",\n    \"saveSeq\": ").Append(SaveSeq);
		sb.Append(",\n    \"worldSeed\": "); MiniJson.Q(sb, WorldSeed.ToString(CultureInfo.InvariantCulture));
		sb.Append(",\n    \"anchored\": ").Append(Anchored ? "true" : "false");
		sb.Append(",\n    \"startTickDay\": ").Append(StartTickDay);
		sb.Append(",\n    \"lastTickDay\": ").Append(LastTickDay);
		sb.Append(",\n    \"lastClockAbs\": ").Append(LastClockAbs);
		sb.Append(",\n    \"lastSavePointAbs\": ").Append(LastSavePointAbs);
		sb.Append(",\n    \"ticksRun\": ").Append(TicksRun);
		sb.Append(",\n    \"daysSkipped\": ").Append(DaysSkipped);
		sb.Append(",\n    \"restores\": ").Append(Restores);
		sb.Append(",\n    \"chronicleSeq\": ").Append(ChronicleSeq);
		sb.Append(",\n    \"lastTickReal\": "); MiniJson.Q(sb, LastTickReal);
		sb.Append(",\n    \"ownerLast\": "); MiniJson.Q(sb, OwnerLast);
		sb.Append(",\n    \"own\": "); Table(sb, Own);
		sb.Append(",\n    \"seen\": "); Table(sb, Seen);
		sb.Append(",\n    \"seenControl\": {");
		bool first = true;
		foreach (var k in Sorted(SeenControl.Keys))
		{
			sb.Append(first ? "" : ", "); first = false;
			MiniJson.Q(sb, k); sb.Append(": "); MiniJson.Q(sb, SeenControl[k] ?? "");
		}
		sb.Append("}");
		sb.Append(",\n    \"chronicle\": [");
		for (int i = 0; i < Chronicle.Count; i++)
		{
			var e = Chronicle[i];
			sb.Append(i == 0 ? "\n      " : ",\n      ");
			sb.Append("{\"seq\": ").Append(e.Seq).Append(", \"abs\": ").Append(e.Abs).Append(", \"day\": ").Append(e.Day).Append(", \"place\": ");
			MiniJson.Q(sb, e.Place); sb.Append(", \"cat\": "); MiniJson.Q(sb, e.Cat); sb.Append(", \"text\": "); MiniJson.Q(sb, e.Text);
			sb.Append(", \"source\": "); MiniJson.Q(sb, e.Source); sb.Append('}');
		}
		sb.Append(Chronicle.Count > 0 ? "\n    ]" : "]");
		sb.Append("\n  }");
		return sb.ToString();
	}

	private static List<string> Sorted(IEnumerable<string> keys) { var l = new List<string>(keys); l.Sort(StringComparer.Ordinal); return l; }

	private static void Table(StringBuilder sb, Dictionary<string, Dictionary<string, int>> t)
	{
		sb.Append('{');
		bool first = true;
		foreach (var town in Sorted(t.Keys))
		{
			sb.Append(first ? "\n      " : ",\n      "); first = false;
			MiniJson.Q(sb, town); sb.Append(": {");
			bool f2 = true;
			foreach (var fac in Sorted(t[town].Keys))
			{
				sb.Append(f2 ? "" : ", "); f2 = false;
				MiniJson.Q(sb, fac); sb.Append(": ").Append(t[town][fac]);
			}
			sb.Append('}');
		}
		sb.Append(first ? "}" : "\n    }");
	}

	public string ToFileText()
	{
		string data = DataJson();
		var sb = new StringBuilder(data.Length + 200);
		sb.Append("{\n  \"format\": \"").Append(Format).Append("\",\n  \"version\": ").Append(SchemaVersion)
			.Append(",\n  \"check\": \"").Append(Fnv(data).ToString("X8", CultureInfo.InvariantCulture)).Append("\",\n  \"data\": ")
			.Append(data).Append("\n}\n");
		return sb.ToString();
	}

	public static uint Fnv(string s)
	{
		uint h = 2166136261u;
		for (int i = 0; i < s.Length; i++) { h ^= s[i]; h = unchecked(h * 16777619u); }
		return h;
	}

	// ---------------- reading (strict) ----------------
	public static WorldState FromFileText(string text)
	{
		var root = MiniJson.Obj(MiniJson.Parse(text), "root");
		if (MiniJson.Text(root, "format") != Format) throw new FormatException("not a WorldSim save");
		int ver = MiniJson.Int(root, "version");
		if (ver < 1 || ver > SchemaVersion) throw new FormatException("save version " + ver + " not supported (this build reads 1.." + SchemaVersion + ")");
		var d = MiniJson.Obj(MiniJson.Field(root, "data"), "data");
		var s = new WorldState();
		s.WrittenBy = MiniJson.Text(d, "writtenBy");
		s.SaveSeq = MiniJson.Long(d, "saveSeq");
		if (!ulong.TryParse(MiniJson.Text(d, "worldSeed"), NumberStyles.Integer, CultureInfo.InvariantCulture, out s.WorldSeed)) throw new FormatException("worldSeed");
		object a = MiniJson.Field(d, "anchored"); if (!(a is bool)) throw new FormatException("anchored: bool expected"); s.Anchored = (bool)a;
		s.StartTickDay = MiniJson.Int(d, "startTickDay");
		s.LastTickDay = MiniJson.Int(d, "lastTickDay");
		s.LastClockAbs = MiniJson.Long(d, "lastClockAbs");
		s.LastSavePointAbs = MiniJson.Long(d, "lastSavePointAbs");
		s.TicksRun = MiniJson.Long(d, "ticksRun");
		s.DaysSkipped = MiniJson.Long(d, "daysSkipped");
		s.Restores = MiniJson.Long(d, "restores");
		s.ChronicleSeq = MiniJson.Long(d, "chronicleSeq");
		s.LastTickReal = MiniJson.Text(d, "lastTickReal");
		s.OwnerLast = MiniJson.Text(d, "ownerLast");
		s.Own = ReadTable(MiniJson.Field(d, "own"), "own");
		s.Seen = ReadTable(MiniJson.Field(d, "seen"), "seen");
		var sc = MiniJson.Obj(MiniJson.Field(d, "seenControl"), "seenControl");
		foreach (var kv in sc) { if (!(kv.Value is string)) throw new FormatException("seenControl." + kv.Key); s.SeenControl[kv.Key] = (string)kv.Value; }
		var list = MiniJson.Field(d, "chronicle") as List<object>;
		if (list == null) throw new FormatException("chronicle: array expected");
		foreach (var o in list)
		{
			var e = MiniJson.Obj(o, "chronicle entry");
			s.Chronicle.Add(new ChronicleEntry
			{
				Seq = MiniJson.Long(e, "seq"), Abs = MiniJson.Long(e, "abs"), Day = MiniJson.Int(e, "day"),
				Place = MiniJson.Text(e, "place"), Cat = MiniJson.Text(e, "cat"), Text = MiniJson.Text(e, "text"), Source = MiniJson.Text(e, "source"),
			});
		}
		if (s.Anchored && (s.StartTickDay < 0 || s.LastTickDay < s.StartTickDay - 1 || s.LastClockAbs < 0)) throw new FormatException("tick days inconsistent");
		string want = MiniJson.Text(root, "check");
		string got = Fnv(s.DataJson()).ToString("X8", CultureInfo.InvariantCulture);
		if (!string.Equals(want, got, StringComparison.OrdinalIgnoreCase)) throw new FormatException("check mismatch (file " + want + ", content " + got + ")");
		return s;
	}

	private static Dictionary<string, Dictionary<string, int>> ReadTable(object o, string what)
	{
		var t = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
		foreach (var kv in MiniJson.Obj(o, what))
		{
			var row = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			var src = MiniJson.Obj(kv.Value, what + "." + kv.Key);
			foreach (var f in src.Keys)
			{
				int v = MiniJson.Int(src, f);
				if (v < 0 || v > 100) throw new FormatException(what + "." + kv.Key + "." + f + " out of range: " + v);
				row[f] = v;
			}
			t[kv.Key] = row;
		}
		return t;
	}
}
