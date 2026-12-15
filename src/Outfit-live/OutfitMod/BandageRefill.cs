using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class BandageRefill
{
	public static int[] Plan(IList<RefillMan> men, int start, int camp, int campUnits, int keepCamp, out int campLeft)
	{
		int k = men?.Count ?? 0;
		int[] give = new int[k];
		campLeft = Math.Max(0, camp);
		int unit = Math.Max(1, campUnits);
		int keep = Math.Max(0, keepCamp);
		if (k == 0 || start <= 0)
		{
			return give;
		}
		List<int> order = new List<int>();
		for (int j = 0; j < k; j++)
		{
			if (men[j] != null && men[j].Pocket >= 0 && men[j].Pocket < start)
			{
				order.Add(j);
			}
		}
		order.Sort(delegate(int a, int b)
		{
			int num = men[a].Pocket.CompareTo(men[b].Pocket);
			return (num == 0) ? string.CompareOrdinal(men[a].Name ?? "", men[b].Name ?? "") : num;
		});
		bool any = true;
		while (any)
		{
			any = false;
			foreach (int i in order)
			{
				if (men[i].Pocket + give[i] < start)
				{
					if (campLeft - unit < keep)
					{
						return give;
					}
					give[i]++;
					campLeft -= unit;
					any = true;
				}
			}
		}
		return give;
	}

	public static string Line(IList<RefillMan> men, int[] give, int campLeft)
	{
		if (men == null || give == null)
		{
			return null;
		}
		List<string> parts = new List<string>();
		int total = 0;
		for (int i = 0; i < men.Count && i < give.Length; i++)
		{
			if (give[i] > 0)
			{
				parts.Add((men[i].Name ?? "?") + " +" + give[i]);
				total += give[i];
			}
		}
		if (total == 0)
		{
			return null;
		}
		return "At camp, your men restocked " + total + " bandage" + ((total == 1) ? "" : "s") + " from the camp stash (" + string.Join(", ", parts) + "). Camp stash: " + campLeft + ".";
	}
}
