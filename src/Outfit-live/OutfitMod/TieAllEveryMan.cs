using System;

namespace OutfitMod;

public static class TieAllEveryMan
{
	public const float OpenPairM = 10000f;

	public static float PairRangeM(bool on, float rangeM)
	{
		if (!on)
		{
			return rangeM;
		}
		return 10000f;
	}

	public static bool FillAllLeftovers(bool on)
	{
		return on;
	}

	public static bool StealShootJob(bool on, string kind)
	{
		if (on)
		{
			return string.Equals(kind, "shoot", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool IsAlreadyTied(string block)
	{
		if (!(block == "already bound"))
		{
			return block == "already hogtied";
		}
		return true;
	}

	public static string CountLog(int found, int assigned, int tied, int leftover, int skipped)
	{
		return "[TIEALL] found=" + found + " assigned=" + assigned + " tied=" + tied + " leftover=" + leftover + " skipped=" + skipped;
	}
}
