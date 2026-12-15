using System;

namespace OutfitMod;

internal static class Infight
{
	public static int StartPct(int chestCents, int belowDollars, int officers, int basePct)
	{
		if (chestCents >= belowDollars * 100)
		{
			return 0;
		}
		int p = basePct + (belowDollars * 100 - Math.Max(0, chestCents)) * 10 / Math.Max(1, belowDollars * 100) + ((officers <= 2) ? 10 : 0);
		return Math.Max(0, Math.Min(60, p));
	}

	public static int Days(int r)
	{
		return 2 + r % 3;
	}

	public static int BleedCents(int chestCents, int pct)
	{
		return Math.Max(0, chestCents * pct / 100);
	}

	public static bool Defects(int r, int pct, int rank)
	{
		if (rank >= 2 && rank <= 3)
		{
			return r < pct;
		}
		return false;
	}
}
