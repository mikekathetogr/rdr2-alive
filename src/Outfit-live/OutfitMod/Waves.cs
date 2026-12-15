using System;

namespace OutfitMod;

internal static class Waves
{
	public static uint Seed(string s)
	{
		uint h = 2166136261u;
		string text = s ?? "";
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		if (h != 0)
		{
			return h;
		}
		return 1u;
	}

	public static double U(uint seed)
	{
		uint num = seed ^ (seed << 13);
		uint num2 = num ^ (num >> 17);
		return (double)((num2 ^ (num2 << 5)) % 20001) / 10000.0 - 1.0;
	}

	public static double DayGain(double basePerDay, int me, double econ01, double noise, double u)
	{
		if (me >= 50)
		{
			return basePerDay * (0.5 + (double)me / 100.0) * (0.5 + econ01) * (1.0 + noise * u);
		}
		return 0.0;
	}

	public static int Men(int share, double econ01, int min, int max)
	{
		return Math.Max(min, Math.Min(max, (int)Math.Round(6.0 + 0.4 * (double)share + 6.0 * econ01)));
	}

	public static bool Ready(double t, double threshold, long day, long lastDay, int gapDays, double econ01, double minEcon)
	{
		if (t >= threshold && (lastDay <= 0 || day - lastDay >= gapDays))
		{
			return econ01 >= minEcon;
		}
		return false;
	}

	public static double R(int men, double econ01, int defenders, double defLoyalty, int me)
	{
		double a = (double)men * (1.0 + 0.5 * econ01);
		double d = (double)defenders * (0.5 + defLoyalty / 100.0) + Math.Max(0.0, (double)(me - 50) / 25.0);
		if (!(a + d <= 0.0))
		{
			return a / (a + d);
		}
		return 0.5;
	}

	public static bool RivalWins(double r, int roll100)
	{
		if (!(r >= 0.6))
		{
			if (r > 0.4)
			{
				return roll100 < (int)Math.Round((r - 0.4) / 0.2 * 100.0);
			}
			return false;
		}
		return true;
	}
}
