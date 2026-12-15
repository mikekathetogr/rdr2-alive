// Influence rules (pure). A row is faction -> 0..100 for one town.
// Control = the single highest faction AND strictly above ControlAbove (60). A tie for highest = nobody controls.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WorldSim.Core;

internal static class Influence
{
	public static int Clamp(int v) { return v < 0 ? 0 : (v > 100 ? 100 : v); }

	public static string ControlOf(Dictionary<string, int> row, int above)
	{
		if (row == null) return null;
		string best = null; int bestV = -1; bool tie = false;
		foreach (var kv in row)
		{
			if (kv.Value > bestV) { bestV = kv.Value; best = kv.Key; tie = false; }
			else if (kv.Value == bestV) tie = true;
		}
		if (best == null || tie || bestV <= above) return null;
		return best;
	}

	public static Dictionary<string, int> Copy(Dictionary<string, int> row)
	{
		var r = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (row != null) foreach (var kv in row) r[kv.Key] = kv.Value;
		return r;
	}

	/// "laramie:45,odriscoll:35" sorted by value desc then key (stable text for logs, bus and tests)
	public static string Text(Dictionary<string, int> row)
	{
		if (row == null || row.Count == 0) return "";
		return string.Join(",", row.Where(kv => kv.Value > 0).OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => kv.Key + ":" + kv.Value));
	}

	/// human line for the overlay / chronicle: "Laramie 45, O'Driscolls 35, You 0"
	public static string Human(Dictionary<string, int> row, Func<string, string> name, int max = 4)
	{
		if (row == null || row.Count == 0) return "no gang has a hold";
		var sb = new StringBuilder();
		int n = 0;
		foreach (var kv in row.Where(kv => kv.Value > 0).OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key, StringComparer.Ordinal))
		{
			if (n++ >= max) break;
			if (sb.Length > 0) sb.Append(", ");
			sb.Append(name(kv.Key)).Append(' ').Append(kv.Value);
		}
		return sb.Length == 0 ? "no gang has a hold" : sb.ToString();
	}

	public sealed class Change { public string Faction; public int Old, New; }

	/// per-faction differences of at least minAbs points (both directions), sorted by size
	public static List<Change> Diff(Dictionary<string, int> before, Dictionary<string, int> after, int minAbs)
	{
		var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (before != null) foreach (var k in before.Keys) keys.Add(k);
		if (after != null) foreach (var k in after.Keys) keys.Add(k);
		var r = new List<Change>();
		foreach (var k in keys)
		{
			int o = before != null && before.TryGetValue(k, out var a) ? a : 0;
			int n = after != null && after.TryGetValue(k, out var b) ? b : 0;
			if (Math.Abs(n - o) >= minAbs) r.Add(new Change { Faction = k, Old = o, New = n });
		}
		r.Sort((x, y) => { int c = Math.Abs(y.New - y.Old).CompareTo(Math.Abs(x.New - x.Old)); return c != 0 ? c : string.CompareOrdinal(x.Faction, y.Faction); });
		return r;
	}
}

/// where influence numbers come from. WorldSim owns its own table only when no other owner exists (standalone).
internal interface IInfluenceSource
{
	string Name { get; }
	bool Available { get; }
	/// a copy of the live row for a district key, or null
	Dictionary<string, int> Row(string district);
}
