using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class ZeroPay
{
	public static string ProtectionWhy(bool turfOnline, int dealShops, IList<string> zeroTowns)
	{
		if (!turfOnline)
		{
			return "Protection: $0 today - Nemesis territory isn't loaded.";
		}
		if (dealShops <= 0)
		{
			return "Protection: $0 today - no storekeeper pays you yet (Offer Protection at a shop).";
		}
		if (zeroTowns == null || zeroTowns.Count == 0)
		{
			return "Protection: $0 today - the pay rounded down to $0.";
		}
		int k = Math.Min(4, zeroTowns.Count);
		List<string> j = new List<string>();
		for (int i = 0; i < k; i++)
		{
			j.Add(zeroTowns[i]);
		}
		return "Protection: $0 today - " + string.Join(", ", j) + ((zeroTowns.Count > k) ? (" (+" + (zeroTowns.Count - k) + " more)") : "") + ".";
	}

	public static string TownZero(string town, string note)
	{
		return (string.IsNullOrEmpty(town) ? "a town" : town) + ": " + (string.IsNullOrEmpty(note) ? "pay rounds to $0" : note);
	}

	public static string DealRow(string text, string why)
	{
		return (string.IsNullOrEmpty(text) ? "Deal" : text) + ": $0 today - " + (string.IsNullOrEmpty(why) ? "not possible" : why);
	}

	public static string CrossWhy(string faction, double standing)
	{
		return " They double-crossed you - your standing with the " + (string.IsNullOrEmpty(faction) ? "gang" : faction) + " is " + Math.Round(standing).ToString("0") + " (the lower it is, the likelier).";
	}
}
