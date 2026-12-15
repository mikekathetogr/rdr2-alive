// RDR2 Alive kit (copied per mod, own namespace, no shared DLL): ini reader, seeded dice, canonical JSON writer,
// atomic FNV-checked save store with 3 backups. BCL only - no game, no Newtonsoft, no KatHub, no other mod DLL.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace GangWar2.Core;

internal sealed class Ini
{
	private readonly Dictionary<string, string> _v = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	public readonly List<string> Problems = new List<string>();
	public static Ini FromText(string text)
	{
		var ini = new Ini(); string sec = "";
		foreach (var raw in (text ?? "").Replace("\r", "").Split('\n'))
		{
			string l = raw.Trim();
			if (l.Length == 0 || l[0] == ';' || l[0] == '#') continue;
			if (l[0] == '[' && l.EndsWith("]")) { sec = l.Substring(1, l.Length - 2).Trim(); continue; }
			int eq = l.IndexOf('='); if (eq <= 0) { ini.Problems.Add("ignored line: " + l); continue; }
			string k = l.Substring(0, eq).Trim(), v = l.Substring(eq + 1).Trim();
			int c = v.IndexOf(" ;"); if (c >= 0) v = v.Substring(0, c).Trim();
			ini._v[k] = v; if (sec.Length > 0) ini._v[sec + "." + k] = v;
		}
		return ini;
	}
	public static Ini Load(string path)
	{
		try { if (File.Exists(path)) return FromText(File.ReadAllText(path)); } catch (Exception ex) { var e = new Ini(); e.Problems.Add("ini read failed: " + ex.Message); return e; }
		var n = new Ini(); n.Problems.Add("ini not found, defaults used: " + path); return n;
	}
	public string S(string k, string d) => _v.TryGetValue(k, out string v) && v.Length > 0 ? v : d;
	public int I(string k, int d, int lo = int.MinValue, int hi = int.MaxValue)
	{
		if (!_v.TryGetValue(k, out string v)) return d;
		if (!int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int x)) { Problems.Add(k + "=" + v + " not a number, using " + d); return d; }
		return Rng.Clamp(x, lo, hi);
	}
	public float F(string k, float d, float lo = float.MinValue, float hi = float.MaxValue)
	{
		if (!_v.TryGetValue(k, out string v)) return d;
		if (!float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out float x)) { Problems.Add(k + "=" + v + " not a number, using " + d); return d; }
		return x < lo ? lo : (x > hi ? hi : x);
	}
	public bool B(string k, bool d)
	{
		if (!_v.TryGetValue(k, out string v)) return d;
		if (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase) || v.Equals("yes", StringComparison.OrdinalIgnoreCase)) return true;
		if (v == "0" || v.Equals("false", StringComparison.OrdinalIgnoreCase) || v.Equals("no", StringComparison.OrdinalIgnoreCase)) return false;
		Problems.Add(k + "=" + v + " not true/false, using " + d); return d;
	}
	/// a hotkey; F6 in any combo is refused (Mike's rule) and replaced by the default
	public string Key(string k, string d)
	{
		string v = S(k, d);
		if (Kit.UsesF6(v)) { Problems.Add(k + "=" + v + " refused: F6 is never bound. Using " + d); return d; }
		return v;
	}
}

internal static class Kit
{
	public static bool UsesF6(string combo)
	{
		if (string.IsNullOrEmpty(combo)) return false;
		foreach (var p in combo.Split('+')) if (p.Trim().Equals("F6", StringComparison.OrdinalIgnoreCase)) return true;
		return false;
	}
	public static uint Fnv(string s)
	{
		uint h = 2166136261u;
		if (s != null) for (int i = 0; i < s.Length; i++) { h ^= s[i]; h = unchecked(h * 16777619u); }
		return h;
	}
	public static string F1(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);
	public static string Money(int cents) => "$" + (cents / 100).ToString(CultureInfo.InvariantCulture) + "." + Math.Abs(cents % 100).ToString("00", CultureInfo.InvariantCulture);
}

/// Seeded dice for the HUMAN element only. Same (seed, stream, day, salt) -> same roll (replayable bug reports).
internal static class Rng
{
	public static ulong Mix(ulong z)
	{
		z += 0x9E3779B97F4A7C15UL;
		z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
		z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
		return z ^ (z >> 31);
	}
	public static ulong Hash(string s)
	{
		ulong h = 14695981039346656037UL;
		if (s != null) foreach (char c in s) { h ^= c; h *= 1099511628211UL; }
		return h;
	}
	/// 0..99
	public static int Roll(ulong seed, string stream, int day, int salt)
	{
		ulong z = Mix(seed ^ Mix(Hash(stream ?? "") ^ Mix((ulong)(uint)day << 32 | (uint)salt)));
		return (int)(z % 100UL);
	}
	public static int Range(ulong seed, string stream, int day, int salt, int lo, int hi)
	{
		if (hi <= lo) return lo;
		ulong z = Mix(seed ^ Mix(Hash(stream ?? "") ^ Mix((ulong)(uint)day << 32 | (uint)salt)) ^ 0x5DEECE66DUL);
		return lo + (int)(z % (ulong)(hi - lo + 1));
	}
	public static ulong NewSeed(DateTime now) { ulong s = Mix((ulong)now.Ticks ^ 0xC3A5C85C97CB3127UL); return s == 0 ? 1 : s; }
	public static int Clamp(int v, int lo, int hi) => v < lo ? lo : (v > hi ? hi : v);
	public static double Clamp(double v, double lo, double hi) => v < lo ? lo : (v > hi ? hi : v);
}

/// Canonical JSON writer: same tree -> same text, so the FNV check can be recomputed from a parsed file.
internal static class CJson
{
	public static string Write(object o) { var sb = new StringBuilder(); W(sb, o); return sb.ToString(); }
	private static void W(StringBuilder sb, object o)
	{
		switch (o)
		{
			case null: sb.Append("null"); return;
			case string s: MiniJson.Q(sb, s); return;
			case bool b: sb.Append(b ? "true" : "false"); return;
			case int i: sb.Append(i.ToString(CultureInfo.InvariantCulture)); return;
			case long l: sb.Append(l.ToString(CultureInfo.InvariantCulture)); return;
			case ulong u: sb.Append(u.ToString(CultureInfo.InvariantCulture)); return;
			case float f: Num(sb, f); return;
			case double d: Num(sb, d); return;
			case Dictionary<string, object> m:
				{
					var keys = new List<string>(m.Keys); keys.Sort(StringComparer.Ordinal);
					sb.Append('{'); bool first = true;
					foreach (var k in keys) { if (!first) sb.Append(','); first = false; MiniJson.Q(sb, k); sb.Append(':'); W(sb, m[k]); }
					sb.Append('}'); return;
				}
			case System.Collections.IEnumerable e:
				{
					sb.Append('['); bool first = true;
					foreach (var x in e) { if (!first) sb.Append(','); first = false; W(sb, x); }
					sb.Append(']'); return;
				}
			default: MiniJson.Q(sb, Convert.ToString(o, CultureInfo.InvariantCulture)); return;
		}
	}
	private static void Num(StringBuilder sb, double d)
	{
		if (double.IsNaN(d) || double.IsInfinity(d)) d = 0;
		if (Math.Floor(d) == d && Math.Abs(d) < 9e15) sb.Append(((long)d).ToString(CultureInfo.InvariantCulture));
		else sb.Append(d.ToString("R", CultureInfo.InvariantCulture));
	}
	// typed readers that tolerate missing fields (defaults) but reject wrong types
	public static Dictionary<string, object> O(object o) => o as Dictionary<string, object> ?? throw new FormatException("object expected");
	public static List<object> L(Dictionary<string, object> d, string k) { if (!d.TryGetValue(k, out object v) || v == null) return new List<object>(); return v as List<object> ?? throw new FormatException(k + ": array expected"); }
	public static string S(Dictionary<string, object> d, string k, string def = "") { if (!d.TryGetValue(k, out object v) || v == null) return def; return v as string ?? throw new FormatException(k + ": string expected"); }
	public static double D(Dictionary<string, object> d, string k, double def = 0) { if (!d.TryGetValue(k, out object v) || v == null) return def; if (v is double x) return x; throw new FormatException(k + ": number expected"); }
	public static int I(Dictionary<string, object> d, string k, int def = 0) => (int)D(d, k, def);
	public static long Lg(Dictionary<string, object> d, string k, long def = 0) => (long)D(d, k, def);
	public static ulong U(Dictionary<string, object> d, string k, ulong def = 0) { if (!d.TryGetValue(k, out object v) || v == null) return def; if (v is double x) return (ulong)x; if (v is string s && ulong.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong u)) return u; throw new FormatException(k + ": number expected"); }
	public static bool B(Dictionary<string, object> d, string k, bool def = false) { if (!d.TryGetValue(k, out object v) || v == null) return def; if (v is bool b) return b; throw new FormatException(k + ": bool expected"); }
}

/// Save wrapper { format, version, check (FNV-1a X8 of the canonical data), data } + atomic store with .1/.2/.3 backups.
internal sealed class SaveStore
{
	public readonly string Path, Format, Name;
	public int Writes, Failures; public string LastError = "", LoadSource = "fresh";
	public readonly List<string> Problems = new List<string>();
	public string CorruptCopy;
	private bool _rotated; private readonly object _io = new object();
	public SaveStore(string path, string format) { Path = path; Format = format; Name = System.IO.Path.GetFileNameWithoutExtension(System.IO.Path.GetFileNameWithoutExtension(path)); }
	public string Backup(int n) => Path.Substring(0, Path.Length - 5) + "." + n + ".json";

	public static string Wrap(string format, int version, Dictionary<string, object> data)
	{
		string d = CJson.Write(data);
		return "{\"format\":\"" + format + "\",\"version\":" + version.ToString(CultureInfo.InvariantCulture) + ",\"check\":\"" + Kit.Fnv(d).ToString("X8", CultureInfo.InvariantCulture) + "\",\"data\":" + d + "}\n";
	}
	/// throws on any problem (wrong format, check mismatch, malformed)
	public static Dictionary<string, object> Unwrap(string format, string text)
	{
		var root = CJson.O(MiniJson.Parse(text));
		if (CJson.S(root, "format") != format) throw new FormatException("format is not " + format);
		var data = CJson.O(root.TryGetValue("data", out object o) ? o : null);
		string want = CJson.S(root, "check"), got = Kit.Fnv(CJson.Write(data)).ToString("X8", CultureInfo.InvariantCulture);
		if (!string.Equals(want, got, StringComparison.OrdinalIgnoreCase)) throw new FormatException("check mismatch (file " + want + ", content " + got + ")");
		return data;
	}

	public Dictionary<string, object> Load()
	{
		lock (_io)
		{
			Problems.Clear(); LoadSource = "fresh";
			string[] cand = { Path, Backup(1), Backup(2), Backup(3) }; string[] names = { "main", "backup1", "backup2", "backup3" };
			bool mainBad = false;
			for (int i = 0; i < cand.Length; i++)
			{
				if (!File.Exists(cand[i])) { if (i == 0) Problems.Add("main save not found"); continue; }
				try { var d = Unwrap(Format, File.ReadAllText(cand[i], Encoding.UTF8)); LoadSource = names[i]; KeepCorrupt(mainBad); return d; }
				catch (Exception ex) { Problems.Add(names[i] + " rejected: " + ex.Message); if (i == 0) mainBad = true; }
			}
			KeepCorrupt(mainBad);
			return null;
		}
	}
	private void KeepCorrupt(bool mainBad)
	{
		if (!mainBad) return;
		try
		{
			string dir = System.IO.Path.GetDirectoryName(Path); if (string.IsNullOrEmpty(dir)) dir = ".";
			string cc = System.IO.Path.Combine(dir, Name + ".save.corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".json");
			File.Copy(Path, cc, true); CorruptCopy = cc;
			var old = new List<string>(Directory.GetFiles(dir, Name + ".save.corrupt-*.json")); old.Sort(StringComparer.Ordinal);
			for (int i = 0; i + 5 < old.Count; i++) { try { File.Delete(old[i]); } catch { } }
		}
		catch (Exception ex) { Problems.Add("could not keep the damaged file: " + ex.Message); }
	}

	public bool Write(string text, bool rotate)
	{
		lock (_io)
		{
			try
			{
				string dir = System.IO.Path.GetDirectoryName(Path); if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
				string tmp = Path + ".tmp"; byte[] bytes = new UTF8Encoding(false).GetBytes(text ?? "");
				using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough)) { fs.Write(bytes, 0, bytes.Length); fs.Flush(true); }
				bool exists = File.Exists(Path);
				if (exists && (rotate || !_rotated))
				{
					if (File.Exists(Backup(3))) File.Delete(Backup(3));
					if (File.Exists(Backup(2))) File.Move(Backup(2), Backup(3));
					if (File.Exists(Backup(1))) File.Move(Backup(1), Backup(2));
					File.Copy(Path, Backup(1), true); _rotated = true;
				}
				if (exists) File.Replace(tmp, Path, null); else File.Move(tmp, Path);
				Writes++; LastError = ""; return true;
			}
			catch (Exception ex) { Failures++; LastError = ex.GetType().Name + ": " + ex.Message; return false; }
		}
	}
}

/// Parses Nemesis' Turf.Rows bus text: "D|key|name|youHold|owned|topRivalId|rivalName|rivalHold|ride|town|..."
internal sealed class TurfRow { public string Key, Name, TopRival, RivalName, Town; public int YouHold, RivalHold; public bool Owned; }
internal static class Turf
{
	public static List<TurfRow> Parse(string rows)
	{
		var l = new List<TurfRow>();
		if (string.IsNullOrEmpty(rows)) return l;
		foreach (var line in rows.Replace("\r", "").Split('\n'))
		{
			if (!line.StartsWith("D|", StringComparison.Ordinal)) continue;
			var p = line.Split('|'); if (p.Length < 10) continue;
			int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int you);
			int.TryParse(p[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out int riv);
			l.Add(new TurfRow { Key = p[1], Name = p[2], YouHold = you, Owned = p[4] == "1", TopRival = p[5], RivalName = p[6], RivalHold = riv, Town = p[9] });
		}
		return l;
	}
}
