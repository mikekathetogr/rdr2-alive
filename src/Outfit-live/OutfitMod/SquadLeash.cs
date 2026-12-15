namespace OutfitMod;

internal static class SquadLeash
{
	public static bool Pull(bool enabled, bool inCombat, float distM, float leashM, bool downed)
	{
		if (!enabled || !inCombat || downed || leashM <= 0f)
		{
			return false;
		}
		return distM > leashM;
	}
}
