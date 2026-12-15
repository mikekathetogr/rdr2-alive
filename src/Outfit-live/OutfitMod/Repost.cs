using System;

namespace OutfitMod;

internal static class Repost
{
	public static int BanDays(int noPostDays, int share)
	{
		return Math.Max(1, (int)Math.Round((double)noPostDays * (1.5 - (double)Math.Max(0, Math.Min(100, share)) / 100.0)));
	}

	public static double Ramp(long sinceMin, long nowMin, int startPct, int rampDays)
	{
		if (sinceMin <= 0 || rampDays <= 0)
		{
			return 1.0;
		}
		double t = Math.Max(0.0, Math.Min(1.0, (double)(nowMin - sinceMin) / ((double)rampDays * 1440.0)));
		return (double)startPct / 100.0 + (1.0 - (double)startPct / 100.0) * t;
	}

	public static int Count(int n, double ramp)
	{
		if (n > 0)
		{
			return Math.Max(1, (int)Math.Round((double)n * ramp));
		}
		return n;
	}

	public static (string d, string g) Split(string np)
	{
		if (string.IsNullOrEmpty(np))
		{
			return (d: null, g: null);
		}
		string[] p = np.Split('|');
		if (p.Length >= 2)
		{
			return (d: p[0], g: p[1]);
		}
		return (d: null, g: null);
	}
}
