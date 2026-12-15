using System;

namespace OutfitMod;

internal static class SuppliesCost
{
	public static int Cents(int units, int centsPer)
	{
		return Math.Max(0, units) * Math.Max(0, centsPer);
	}
}
