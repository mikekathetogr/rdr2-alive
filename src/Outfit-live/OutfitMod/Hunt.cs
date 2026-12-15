using System;
using System.Globalization;

namespace OutfitMod;

internal static class Hunt
{
	public const string Kind = "man";

	public static bool IsHunt(string kind)
	{
		return kind == "man";
	}

	public static string Label(string name, string gangName, double km, int win)
	{
		return "Hunt " + name + " (" + gangName + ") " + km.ToString("0.0", CultureInfo.InvariantCulture) + " km, win ~" + win + "%";
	}

	public static int Chance(int baseChance, int rank, int rankMinus)
	{
		return Math.Max(5, baseChance - Math.Max(0, rank - 1) * rankMinus);
	}
}
