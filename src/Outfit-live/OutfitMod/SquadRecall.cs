namespace OutfitMod;

internal static class SquadRecall
{
	public static string Why(bool enabled, long now, long arriveMin, bool liveFight)
	{
		if (!enabled)
		{
			return "recall is off (SquadHit.Recall)";
		}
		if (liveFight)
		{
			return "they are fighting it out now";
		}
		if (now >= arriveMin)
		{
			return "they are already at the target";
		}
		return null;
	}
}
