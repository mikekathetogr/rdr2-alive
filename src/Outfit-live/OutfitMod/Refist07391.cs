namespace OutfitMod;

public static class Refist07391
{
	public static bool Enabled = true;

	public static int MaxRefists = 4;

	public static int Clamp(int v)
	{
		if (v >= 0)
		{
			if (v <= 10)
			{
				return v;
			}
			return 10;
		}
		return 0;
	}

	public static bool Refist(bool enabled, bool riderHasGun, int refistsSoFar, int max)
	{
		if (enabled && riderHasGun)
		{
			return refistsSoFar < max;
		}
		return false;
	}
}
