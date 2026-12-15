using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GunStore
{
	public static List<string> ToStore(List<string> now, ISet<string> baseline, ISet<string> seenLastScan, string inHandSlot, int max)
	{
		List<string> L = new List<string>();
		if (now == null || now.Count <= max)
		{
			return L;
		}
		int extra = now.Count - max;
		foreach (string s2 in now.Where((string s) => !baseline.Contains(s) && seenLastScan.Contains(s) && s != inHandSlot).Reverse())
		{
			if (L.Count >= extra)
			{
				break;
			}
			L.Add(s2);
		}
		return L;
	}
}
