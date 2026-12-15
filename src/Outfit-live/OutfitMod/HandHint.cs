using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class HandHint
{
	public static bool On = true;

	public static List<string> Offer(IList<string> carried, IList<string> handed)
	{
		List<string> L = new List<string>();
		if (carried == null)
		{
			return L;
		}
		HashSet<string> has = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (handed != null)
		{
			foreach (string item in handed)
			{
				string w = HandGuns.Name(item);
				if (!string.IsNullOrEmpty(w))
				{
					has.Add(w);
				}
			}
		}
		foreach (string g in carried)
		{
			if (!string.IsNullOrEmpty(g) && !has.Contains(g))
			{
				L.Add(g);
			}
		}
		return L;
	}
}
