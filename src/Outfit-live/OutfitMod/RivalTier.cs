using System;

namespace OutfitMod;

internal static class RivalTier
{
	public static int Of(int share, OutpostCfg c)
	{
		if (share < c.TierMin)
		{
			return 0;
		}
		if (share >= c.TierWildMin)
		{
			return 3;
		}
		if (share >= c.TierOutpostMin)
		{
			return 2;
		}
		return 1;
	}

	public static bool Allows(int tier, OutpostKind k)
	{
		if (tier >= 3)
		{
			return true;
		}
		if (tier == 2)
		{
			if (k != 0)
			{
				return k == OutpostKind.Settlement;
			}
			return true;
		}
		return false;
	}

	public static string Name(int tier)
	{
		return tier switch
		{
			1 => "tier 1 (towns only)", 
			2 => "tier 2 (towns + outposts)", 
			3 => "tier 3 (towns + outposts + road camps + lookouts)", 
			_ => "tier 0 (no posts)", 
		};
	}

	public static int MenAt(OutpostKind k, int share, OutpostCfg c)
	{
		switch (k)
		{
		case OutpostKind.Ranch:
		case OutpostKind.Settlement:
			if (share < c.MenHighShare)
			{
				return c.MenRanch;
			}
			return c.MenRanchHigh;
		case OutpostKind.RoadCamp:
			if (share < c.RoadCampHighShare)
			{
				return c.MenRoadCamp;
			}
			return c.MenRoadCampHigh;
		default:
			if (share < c.LookoutHighShare)
			{
				return c.MenLookout;
			}
			return c.MenLookoutHigh;
		}
	}

	public static int Lookouts(int share, OutpostCfg c)
	{
		if (share < c.TierWildMin)
		{
			return 0;
		}
		return Math.Max(0, Math.Min(c.LookoutMax, 1 + (share - c.TierWildMin) / 10));
	}
}
