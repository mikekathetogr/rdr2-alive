namespace OutfitMod;

internal static class GvgSkip07430
{
	public static bool SurrenderedRivals = true;

	public static bool Skips(bool enabled, bool surrendered)
	{
		return enabled && surrendered;
	}
}
