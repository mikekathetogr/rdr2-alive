namespace OutfitMod;

internal static class DefendLeader07430
{
	public static bool Enabled = true;

	public static float RangeM = 60f;

	public const int ReorderMs = 1500;

	public const int HoldMs = 20000;

	public const int HitWindowMs = 10000;

	public static float ClampRange(float v)
	{
		if (!float.IsNaN(v))
		{
			if (!(v < 10f))
			{
				if (!(v > 150f))
				{
					return v;
				}
				return 150f;
			}
			return 10f;
		}
		return 60f;
	}

	public static bool IsAttacker(bool enabled, bool inCombatWithLeader, bool gunInHand, bool targetsLeader, bool shooting, bool hitLeaderRecently)
	{
		if (enabled)
		{
			if (!hitLeaderRecently && !(shooting && targetsLeader))
			{
				if (inCombatWithLeader)
				{
					return gunInHand || targetsLeader;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool LiveFire(bool gunInHand, bool shooting, bool targetsLeader, bool hit)
	{
		if (gunInHand)
		{
			return shooting || targetsLeader || hit;
		}
		return false;
	}

	public static bool InRange(float crewToAttackerM, float crewToLeaderM, float rangeM)
	{
		if (!(crewToAttackerM <= rangeM))
		{
			return crewToLeaderM <= rangeM;
		}
		return true;
	}

	public static bool Outranks(string jobKind)
	{
		if (!string.IsNullOrEmpty(jobKind))
		{
			return jobKind != "exec";
		}
		return false;
	}

	public static bool MayOrder(int now, int lastAt, int reorderMs)
	{
		int d = now - lastAt;
		if (lastAt != 0 && d < reorderMs)
		{
			return d < 0;
		}
		return true;
	}

	public static bool SkipStandDown(bool enabled, bool shooterTargetIsAttacker, bool victimIsAttacker)
	{
		if (enabled && shooterTargetIsAttacker)
		{
			return !victimIsAttacker;
		}
		return false;
	}
}
