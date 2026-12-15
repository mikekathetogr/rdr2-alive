using System;
using System.Globalization;

namespace OutfitMod;

internal static class AffinityDecay
{
	public static double Step(double v, double perDay, double volume, double quietVol = 5.0, double busyVol = 25.0)
	{
		if (perDay <= 0.0 || v == 0.0 || double.IsNaN(v))
		{
			return v;
		}
		double a = Math.Abs(v);
		double distF = 0.5 + Math.Min(1.0, a / 100.0);
		double d = perDay * distF * VolFactor(volume, quietVol, busyVol);
		if (d >= a)
		{
			return 0.0;
		}
		return Math.Max(-100.0, Math.Min(100.0, v - (double)Math.Sign(v) * d));
	}

	public static double VolFactor(double volume, double quietVol = 5.0, double busyVol = 25.0)
	{
		volume = Math.Abs(volume);
		if (busyVol <= quietVol)
		{
			busyVol = quietVol + 1.0;
		}
		if (volume <= quietVol)
		{
			return 1.5;
		}
		if (volume >= busyVol)
		{
			return 0.5;
		}
		return 1.5 - (volume - quietVol) / (busyVol - quietVol);
	}

	public static double Days(double v, int days, double perDay, double volume, int maxDays = 7, double quietVol = 5.0, double busyVol = 25.0)
	{
		days = Math.Max(0, Math.Min(maxDays, days));
		for (int i = 0; i < days; i++)
		{
			v = Step(v, perDay, (i == 0) ? volume : 0.0, quietVol, busyVol);
		}
		return v;
	}

	public static long DayNumber(long dayKey)
	{
		if (dayKey <= 0)
		{
			return 0L;
		}
		int y = (int)(dayKey / 10000);
		int i = (int)(dayKey / 100 % 100);
		int d = (int)(dayKey % 100);
		try
		{
			return (long)(new DateTime(Math.Max(1, Math.Min(9999, y)), i, d) - new DateTime(1, 1, 1)).TotalDays;
		}
		catch
		{
			return 0L;
		}
	}

	public static int DaysBetween(long fromKey, long toKey)
	{
		long a = DayNumber(fromKey);
		long b = DayNumber(toKey);
		if (a <= 0 || b <= 0 || b <= a)
		{
			return 0;
		}
		return (int)Math.Min(2147483647L, b - a);
	}

	public static string Line(string who, double before, double after, double vol)
	{
		return who + " " + before.ToString("0.#", CultureInfo.InvariantCulture) + " -> " + after.ToString("0.#", CultureInfo.InvariantCulture) + " (vol " + vol.ToString("0.#", CultureInfo.InvariantCulture) + ", x" + VolFactor(vol).ToString("0.##", CultureInfo.InvariantCulture) + ")";
	}
}
