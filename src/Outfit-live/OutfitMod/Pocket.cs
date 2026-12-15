using System;

namespace OutfitMod;

internal static class Pocket
{
	public static int Take(int stillOwedCents, int cashCents, int keepCents)
	{
		return Math.Max(0, Math.Min(Math.Max(0, stillOwedCents), Math.Max(0, cashCents) - Math.Max(0, keepCents)));
	}
}
