namespace OutfitMod;

internal static class ShotLog07430
{
	public static bool NeedsTarget = true;

	public static bool Log(bool needsTarget, bool currentTargetIsHim, bool inCombatWithHim)
	{
		return !needsTarget || currentTargetIsHim || inCombatWithHim;
	}
}
