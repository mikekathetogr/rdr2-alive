namespace OutfitMod;

internal static class EscortFix07430
{
	public static bool Disarm = true;

	public static bool KeepNeutral = true;

	public static bool StandKneeler = true;

	public static bool UnstickFast = true;

	public static bool ShouldDisarm(bool enabled, bool exists, bool dead, bool gunInHand)
	{
		return enabled && exists && !dead && gunInHand;
	}

	public static bool StandUp(bool enabled, bool kneeling)
	{
		return enabled && kneeling;
	}

	public static int StallWindowMs(bool fast)
	{
		if (!fast)
		{
			return 6000;
		}
		return 4000;
	}

	public static int StallNeeded(bool fast)
	{
		if (!fast)
		{
			return 2;
		}
		return 1;
	}

	public static float ProbeUpM(bool fast)
	{
		if (!fast)
		{
			return 50f;
		}
		return 3f;
	}
}
