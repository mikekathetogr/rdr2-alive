using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class RivalBooks
{
	public static Dictionary<string, double> Shares(IEnumerable<(string gang, int share)> rows, int townCount, int minShare)
	{
		Dictionary<string, double> r = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		if (rows == null || townCount <= 0)
		{
			return r;
		}
		foreach (var x in rows)
		{
			if (!string.IsNullOrEmpty(x.gang) && x.share >= minShare)
			{
				r.TryGetValue(x.gang, out var v);
				r[x.gang] = v + (double)Math.Min(100, x.share);
			}
		}
		foreach (string item in r.Keys.ToList())
		{
			r[item] /= townCount;
		}
		return r;
	}

	public static string Line(string gangName, int cents, int chestCents)
	{
		return "The " + gangName + " took " + EconBooks.D(cents) + " from the towns today (war chest " + EconBooks.D(chestCents) + ").";
	}
}
