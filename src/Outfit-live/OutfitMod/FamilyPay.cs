using System;

namespace OutfitMod;

public static class FamilyPay
{
	public static long PullIn(long dueMin, long nowMin, double hours)
	{
		long cap = nowMin + (long)Math.Round(Math.Max(0.0, hours) * 60.0);
		if (dueMin <= cap)
		{
			return dueMin;
		}
		return cap;
	}

	public static bool IsRansom(string kind)
	{
		return string.Equals(kind, "ransom", StringComparison.OrdinalIgnoreCase);
	}

	public static string Left(long dueMin, long nowMin)
	{
		long left = Math.Max(0L, dueMin - nowMin);
		return left / 60 + "h" + (left % 60).ToString("00") + "m";
	}
}
