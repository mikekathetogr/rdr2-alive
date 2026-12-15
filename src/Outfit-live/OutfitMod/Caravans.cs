using System;

namespace OutfitMod;

internal static class Caravans
{
	public static int CarryCents(int chestCents, int pct, int minDollars, int maxDollars)
	{
		int c = chestCents * pct / 100;
		if (c < minDollars * 100)
		{
			return 0;
		}
		return Math.Min(c, maxDollars * 100);
	}

	public static int Guards(int carryCents, int baseGuards)
	{
		return baseGuards + Math.Min(4, carryCents / 10000);
	}

	public static int WinPct(int men, int guards)
	{
		return Math.Max(10, Math.Min(90, 50 + (men - guards) * 12));
	}

	public static (int hurt, bool taken) Loss(int r)
	{
		return (hurt: 1, taken: r < 35);
	}
}
