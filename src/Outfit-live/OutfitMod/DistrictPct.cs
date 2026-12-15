using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class DistrictPct
{
	public sealed class Share
	{
		public string Id;

		public int Pct;

		public Share()
		{
		}

		public Share(string id, int pct)
		{
			Id = id;
			Pct = pct;
		}
	}

	public static List<Share> Alloc(IEnumerable<KeyValuePair<string, int>> row, int max = 4)
	{
		List<Share> outp = new List<Share>();
		if (row == null)
		{
			return outp;
		}
		List<KeyValuePair<string, int>> pos = new List<KeyValuePair<string, int>>();
		int sum = 0;
		foreach (KeyValuePair<string, int> kv2 in row)
		{
			if (!string.IsNullOrEmpty(kv2.Key) && kv2.Value > 0)
			{
				pos.Add(kv2);
				sum += kv2.Value;
			}
		}
		if (pos.Count == 0 || sum <= 0)
		{
			return outp;
		}
		List<(string id, int floor, double frac, int raw)> acc = new List<(string, int, double, int)>();
		int floors = 0;
		foreach (KeyValuePair<string, int> kv in pos)
		{
			double exact = (double)kv.Value * 100.0 / (double)sum;
			int floor = (int)Math.Floor(exact);
			acc.Add((kv.Key, floor, exact - (double)floor, kv.Value));
			floors += floor;
		}
		int remain = 100 - floors;
		foreach (int k in (from i in Enumerable.Range(0, acc.Count)
			orderby acc[i].frac descending, acc[i].raw descending
			select i).ThenBy((int i) => acc[i].id, StringComparer.Ordinal))
		{
			if (remain <= 0)
			{
				break;
			}
			(string, int, double, int) t2 = acc[k];
			acc[k] = (t2.Item1, t2.Item2 + 1, t2.Item3, t2.Item4);
			remain--;
		}
		foreach (var t in (from x in acc
			orderby x.floor descending, x.raw descending
			select x).ThenBy(((string id, int floor, double frac, int raw) x) => x.id, StringComparer.Ordinal))
		{
			if (t.floor > 0)
			{
				outp.Add(new Share(t.id, t.floor));
			}
		}
		if (max > 0 && outp.Count > max)
		{
			int rest = 0;
			for (int j = max - 1; j < outp.Count; j++)
			{
				rest += outp[j].Pct;
			}
			outp = outp.Take(max - 1).ToList();
			if (rest > 0)
			{
				outp.Add(new Share("others", rest));
			}
		}
		return outp;
	}

	public static int Sum(IEnumerable<Share> shares)
	{
		int i = 0;
		if (shares == null)
		{
			return 0;
		}
		foreach (Share s in shares)
		{
			i += s.Pct;
		}
		return i;
	}

	public static string Cell(Share s, Func<string, string> nameOf)
	{
		if (s == null)
		{
			return "";
		}
		string name = ((nameOf != null) ? (nameOf(s.Id) ?? s.Id) : s.Id);
		return s.Pct.ToString(CultureInfo.InvariantCulture) + "% " + name;
	}

	public static string Line(IEnumerable<Share> shares, Func<string, string> nameOf)
	{
		if (shares == null)
		{
			return "";
		}
		List<string> parts = new List<string>();
		foreach (Share s in shares)
		{
			parts.Add(Cell(s, nameOf));
		}
		return string.Join("  ", parts);
	}
}
