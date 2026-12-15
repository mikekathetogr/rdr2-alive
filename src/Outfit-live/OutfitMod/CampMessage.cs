namespace OutfitMod;

internal static class CampMessage
{
	public static bool On = true;

	public static bool Offer(bool on, bool campSet, float distToCamp, float campM)
	{
		if (on && campSet)
		{
			return distToCamp > campM;
		}
		return true;
	}
}
