namespace OutfitMod;

internal static class SrKeep07430
{
	public static bool Enabled = true;

	public static bool Keeps(bool enabled, bool held, bool bound, bool escorted)
	{
		if (enabled)
		{
			return held || bound || escorted;
		}
		return false;
	}
}
