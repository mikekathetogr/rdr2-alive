using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class CallPick
{
	public static bool CanCome(CallPickMan m)
	{
		if (m != null && !m.Riding)
		{
			if (!(m.State == "home"))
			{
				return m.State == "posted";
			}
			return true;
		}
		return false;
	}

	public static List<(string squad, int free, int total)> Squads(IEnumerable<CallPickMan> men)
	{
		return (from m in men ?? Enumerable.Empty<CallPickMan>()
			where !string.IsNullOrEmpty(m.Squad)
			group m by m.Squad into g
			select (Key: g.Key, g.Count(CanCome), g.Count()) into x
			orderby x.Key
			select x).ToList();
	}

	public static int Slots(int riding, int cap)
	{
		return Math.Max(0, cap - riding);
	}
}
