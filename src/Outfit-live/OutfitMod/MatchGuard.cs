namespace OutfitMod;

internal static class MatchGuard
{
	public static string Skip(bool handGunsEnabled, bool stdKit, int handed, bool inCombat, bool canTask)
	{
		if (handed > 0)
		{
			return "carries the guns you handed him";
		}
		if (handGunsEnabled && !stdKit)
		{
			return "hand-a-gun rule (he carries what you hand him)";
		}
		if (inCombat)
		{
			return "in a fight";
		}
		if (!canTask)
		{
			return "busy";
		}
		return null;
	}
}
