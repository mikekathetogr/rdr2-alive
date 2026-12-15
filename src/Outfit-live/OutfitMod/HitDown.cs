namespace OutfitMod;

internal static class HitDown
{
	public const double DefaultDays = 1.0;

	public const long DayMinutes = 1440L;

	public static bool BlocksPay(long hitUntilMin, long nowMin)
	{
		return hitUntilMin > nowMin;
	}

	public static bool PaysAfter(long hitAtMin, double days, long nowMin)
	{
		return !BlocksPay(hitAtMin + (long)(days * 1440.0), nowMin);
	}

	public static long CapUntil(long hitUntilMin, long nowMin, long maxRemainMin)
	{
		if (maxRemainMin < 0)
		{
			maxRemainMin = 0L;
		}
		if (hitUntilMin <= nowMin)
		{
			return hitUntilMin;
		}
		long cap = nowMin + maxRemainMin;
		if (hitUntilMin <= cap)
		{
			return hitUntilMin;
		}
		return cap;
	}
}
