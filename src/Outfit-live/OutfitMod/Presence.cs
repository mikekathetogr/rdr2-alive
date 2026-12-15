using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class Presence
{
	public const double Cap = 30.0;

	public static double Clamp(double v)
	{
		return Math.Max(-30.0, Math.Min(30.0, v));
	}

	public static double Decay(double v, double perDay)
	{
		if (!(v > 0.0))
		{
			return Math.Min(0.0, v + perDay);
		}
		return Math.Max(0.0, v - perDay);
	}

	public static int Apply(int share, double off)
	{
		return Math.Max(0, Math.Min(100, (int)Math.Round((double)share + off)));
	}

	public static double MikePosted(int posted, double perMan, double cap)
	{
		return Math.Min(cap, (double)Math.Max(0, posted) * perMan);
	}

	public static Dictionary<string, int> Adjust(Dictionary<string, int> row, Func<string, double> off)
	{
		Dictionary<string, int> r = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (row == null)
		{
			return r;
		}
		foreach (KeyValuePair<string, int> kv in row)
		{
			r[kv.Key] = Apply(kv.Value, off(kv.Key));
		}
		return r;
	}
}
