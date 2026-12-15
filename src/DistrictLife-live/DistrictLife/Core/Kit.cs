// DistrictLife kit (own copy of the RDR2 Alive ini reader, same behaviour as Chronicle 0.1.0's): BCL only.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace DistrictLife.Core;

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
			if (v.StartsWith(";")) v = ""; else { int c = v.IndexOf(" ;"); if (c >= 0) v = v.Substring(0, c).Trim(); }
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
}

internal static class Rng
{
	public static int Clamp(int v, int lo, int hi) => v < lo ? lo : (v > hi ? hi : v);
	public static double Clamp(double v, double lo, double hi) => v < lo ? lo : (v > hi ? hi : v);
}

