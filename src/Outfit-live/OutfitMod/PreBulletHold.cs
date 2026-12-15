namespace OutfitMod;

public static class PreBulletHold
{
	public const int AimHoldMs = 2500;

	public static bool UseAimHold(bool enabled, bool targetIsHim, bool inCombatWithHim, bool shooting, bool hasGun, bool downOrDead)
	{
		if (enabled && hasGun && !downOrDead)
		{
			return targetIsHim || inCombatWithHim || shooting;
		}
		return false;
	}

	public static bool HoldIsFresh(int nowMs, int untilMs, bool shooting, bool melee)
	{
		if (!shooting && !melee && untilMs != 0 && untilMs - nowMs > 0)
		{
			return untilMs - nowMs <= 2500;
		}
		return false;
	}
}
