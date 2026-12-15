using System;

namespace OutfitMod;

internal static class HireCost
{
	public static int ShortLoyalty(bool paidFull, int penalty)
	{
		if (!paidFull)
		{
			return Math.Max(0, penalty);
		}
		return 0;
	}

	public static string Line(string name, int paidCents, bool full)
	{
		if (!full)
		{
			return name + " signed on short - the gang couldn't pay his full fee. He'll remember it.";
		}
		return name + " took his signing money (" + EconBooks.D(paidCents) + ").";
	}
}
