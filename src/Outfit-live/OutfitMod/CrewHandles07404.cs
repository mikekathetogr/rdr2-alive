using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OutfitMod;

public static class CrewHandles07404
{
	public static bool Enabled = true;

	public const int RebuildMs = 1000;

	public const string Key = "Outfit.v1.CrewHandles";

	public const string VersionKey = "Outfit.v1.CrewHandles.Version";

	public const string Contract = "outfit-crewhandles 1 (0.7.404): CH|1|<YOUR GANG name>|<ped handle int>, one line per living spawned crew man, rebuilt <= 1/s";

	public static string Clean(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
		}
		return "";
	}

	public static string Line(string name, int ped)
	{
		return "CH|1|" + Clean(name) + "|" + ped.ToString(CultureInfo.InvariantCulture);
	}

	public static string Build(IEnumerable<(string name, int ped, bool alive)> rows)
	{
		if (rows == null)
		{
			return "";
		}
		HashSet<int> seen = new HashSet<int>();
		List<(string, int)> keep = new List<(string, int)>();
		foreach (var r in rows)
		{
			if (r.ped != 0 && r.alive && !string.IsNullOrWhiteSpace(r.name) && seen.Add(r.ped))
			{
				keep.Add((Clean(r.name), r.ped));
			}
		}
		keep.Sort(delegate((string, int) a, (string, int) b)
		{
			int num = string.CompareOrdinal(a.Item1, b.Item1);
			return (num == 0) ? a.Item2.CompareTo(b.Item2) : num;
		});
		StringBuilder sb = new StringBuilder();
		foreach (var i in keep)
		{
			if (sb.Length > 0)
			{
				sb.Append('\n');
			}
			sb.Append(Line(i.Item1, i.Item2));
		}
		return sb.ToString();
	}

	public static Dictionary<string, int> Parse(string text)
	{
		Dictionary<string, int> d = new Dictionary<string, int>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(text))
		{
			return d;
		}
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] a = array[i].Trim('\r').Split('|');
			if (a.Length == 4 && !(a[0] != "CH") && !(a[1] != "1") && a[2].Length != 0 && int.TryParse(a[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var p) && p != 0)
			{
				d[a[2]] = p;
			}
		}
		return d;
	}

	public static bool Due(int now, int last)
	{
		if (last != 0)
		{
			return now - last >= 1000;
		}
		return true;
	}

	public static string CfgLine()
	{
		return "[CREWHANDLES] bus Outfit.v1.CrewHandles " + (Enabled ? "ON" : "OFF ([Bus] CrewHandles=false: key never published)") + ", rebuilt <= 1/s, read-only";
	}
}
