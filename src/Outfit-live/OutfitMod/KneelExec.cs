using System;

namespace OutfitMod;

internal static class KneelExec
{
	public static bool WasKneeling(int lastKneelAt, int now, int graceMs)
	{
		if (lastKneelAt != 0 && now - lastKneelAt >= 0)
		{
			return now - lastKneelAt <= graceMs;
		}
		return false;
	}

	public static double Penalty(bool enabled, bool kneeling, bool byPlayer, bool rivalGang, double kneelPts, double witnesses, double perWitness, double cap)
	{
		if (!enabled || !kneeling || !byPlayer || !rivalGang || kneelPts <= 0.0)
		{
			return 0.0;
		}
		double p = kneelPts + Math.Max(0.0, witnesses) * Math.Max(0.0, perWitness);
		return Math.Min(Math.Max(kneelPts, cap), p);
	}
}
