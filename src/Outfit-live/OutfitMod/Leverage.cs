using System;

namespace OutfitMod;

internal static class Leverage
{
	public enum Snatch
	{
		Done,
		Failed
	}

	public static Snatch Roll(int failPct, int r)
	{
		if (r >= failPct)
		{
			return Snatch.Done;
		}
		return Snatch.Failed;
	}

	public static int FailPct(int basePct, int men, int rank)
	{
		return Math.Max(5, Math.Min(60, basePct - (men - 2) * 5 + ((rank >= 5) ? 10 : 0)));
	}

	public static int TributeCents(int chestCents, int pct, int capDollars)
	{
		return Math.Max(0, Math.Min(Math.Min(chestCents, capDollars * 100), chestCents * pct / 100));
	}

	public static bool GivesUpBoss(int rank, bool alreadyGave)
	{
		if (rank == 4)
		{
			return !alreadyGave;
		}
		return false;
	}
}
