using System;
using System.Linq;

namespace OutfitMod;

internal static class Snow
{
	public static readonly string[] Types = new string[6] { "SNOW", "SNOWLIGHT", "BLIZZARD", "GROUNDBLIZZARD", "WHITEOUT", "SNOWCLEARING" };

	public static bool IsSnow(uint weather, Func<string, uint> hash)
	{
		if (weather != 0)
		{
			return Types.Any((string t) => hash(t) == weather);
		}
		return false;
	}

	public static long Travel(long travelMin, bool snowing, int slowerPct)
	{
		if (!snowing)
		{
			return travelMin;
		}
		return travelMin + travelMin * Math.Max(0, slowerPct) / 100;
	}

	public static int Pct(int pct, bool snowing, int cutPct)
	{
		if (!snowing)
		{
			return pct;
		}
		return pct * (100 - Math.Max(0, Math.Min(100, cutPct))) / 100;
	}

	public static bool SnowyDay(long seenDay, long today)
	{
		if (seenDay > 0)
		{
			return today - seenDay <= 1;
		}
		return false;
	}
}
