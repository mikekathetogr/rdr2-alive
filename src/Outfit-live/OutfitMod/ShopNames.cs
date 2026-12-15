using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class ShopNames
{
	public static string Title(string kind)
	{
		if (string.IsNullOrWhiteSpace(kind))
		{
			return "Store";
		}
		string[] parts = kind.Trim().Replace('_', ' ').Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			string p = parts[i].ToLowerInvariant();
			parts[i] = char.ToUpperInvariant(p[0]) + p.Substring(1);
		}
		return string.Join(" ", parts);
	}

	public static string Store(string town, string kind)
	{
		return (string.IsNullOrWhiteSpace(town) ? "" : (town.Trim() + " ")) + Title(kind);
	}

	public static List<string> Payers(string town, IEnumerable<KeyValuePair<string, bool>> shops, bool legacyDeal)
	{
		List<string> L = new List<string>();
		if (shops != null)
		{
			foreach (KeyValuePair<string, bool> item in shops.Where((KeyValuePair<string, bool> x) => x.Value).OrderBy((KeyValuePair<string, bool> x) => x.Key, StringComparer.OrdinalIgnoreCase))
			{
				L.Add(Store(town, item.Key));
			}
		}
		if (L.Count == 0 && legacyDeal)
		{
			L.Add(Store(town, "storekeeper"));
		}
		return L;
	}

	public static string Line(List<string> all, int max = 6)
	{
		if (all == null || all.Count == 0)
		{
			return "Paying protection: nobody yet";
		}
		List<string> shown = all.Take(Math.Max(1, max)).ToList();
		return "Paying protection: " + string.Join(", ", shown) + ((all.Count > shown.Count) ? (" +" + (all.Count - shown.Count) + " more") : "");
	}
}
