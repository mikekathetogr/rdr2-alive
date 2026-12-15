namespace OutfitMod;

internal static class SrStale
{
	public static bool Enabled = true;

	public const int WindowMs = 30000;

	public static bool Live(bool enabled, int ageMs, bool exists, bool dead)
	{
		if (!enabled)
		{
			return true;
		}
		if (!exists || dead)
		{
			return false;
		}
		if (ageMs < 0 || ageMs >= 30000)
		{
			return false;
		}
		return true;
	}

	public static string Why(int ageMs, bool exists, bool dead)
	{
		if (exists)
		{
			if (!dead)
			{
				return "older than " + 30 + " s";
			}
			return "dead";
		}
		return "gone";
	}
}
