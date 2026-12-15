using System;

namespace OutfitMod;

internal static class RankPay
{
	public static CaptiveTier Tier(int rank)
	{
		if (rank < 5)
		{
			if (rank < 4)
			{
				if (rank < 2)
				{
					return CaptiveTier.Regular;
				}
				return CaptiveTier.Captain;
			}
			return CaptiveTier.Lieutenant;
		}
		return CaptiveTier.Boss;
	}

	public static double Mult(CaptiveTier t, double captain, double lieutenant, double boss)
	{
		return t switch
		{
			CaptiveTier.Captain => Math.Max(0.0, captain), 
			CaptiveTier.Lieutenant => Math.Max(0.0, lieutenant), 
			CaptiveTier.Boss => Math.Max(0.0, boss), 
			_ => 1.0, 
		};
	}

	public static int Apply(int price, int rank, bool enabled, double captain, double lieutenant, double boss)
	{
		if (!enabled || price <= 0)
		{
			return price;
		}
		double v = (double)price * Mult(Tier(rank), captain, lieutenant, boss);
		if (v > 2147483647.0)
		{
			return int.MaxValue;
		}
		return Math.Max(1, (int)Math.Round(v, MidpointRounding.AwayFromZero));
	}

	public static int EffectiveRank(int saved, int live)
	{
		return Math.Max(Math.Max(0, saved), live);
	}

	public static string Label(CaptiveTier t)
	{
		return t switch
		{
			CaptiveTier.Captain => "captain", 
			CaptiveTier.Lieutenant => "lieutenant", 
			CaptiveTier.Boss => "boss", 
			_ => "regular", 
		};
	}
}
