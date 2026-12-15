using System;

namespace OutfitMod;

internal static class EconSpend
{
	public static (int chest, int purse) Split(int cents, int chestCents, int purseCents)
	{
		cents = Math.Max(0, cents);
		int c = Math.Min(cents, Math.Max(0, chestCents));
		int p = Math.Min(cents - c, Math.Max(0, purseCents));
		return (chest: c, purse: p);
	}

	public static bool Full(int cents, (int chest, int purse) s)
	{
		return s.chest + s.purse >= Math.Max(0, cents);
	}

	public static int MedsCents(int men, bool campSet, int perDayDollars)
	{
		if (!(men > 0 && campSet))
		{
			return 0;
		}
		return Math.Max(0, perDayDollars) * 100;
	}

	public static int MedsRestock(bool paidFull, int campMeds, int cap)
	{
		if (!paidFull || (cap > 0 && campMeds >= cap))
		{
			return 0;
		}
		return 1;
	}
}
