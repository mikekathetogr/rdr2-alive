using System;
using System.Globalization;

namespace OutfitMod;

internal static class DeathPenalty
{
	public static int CashTaken(bool on, int cashCents, int pct)
	{
		if (on && cashCents > 0)
		{
			return (int)Math.Min(cashCents, (long)cashCents * (long)Clamp(pct) / 100);
		}
		return 0;
	}

	public static double RespectAfter(bool on, double respect, int pct)
	{
		if (on && !(respect <= 0.0))
		{
			return Math.Round(respect * (double)(100 - Clamp(pct)) / 100.0, 1);
		}
		return respect;
	}

	public static int PowerLoss(bool on, int renown, int pct)
	{
		if (on && renown > 0)
		{
			return (int)Math.Ceiling((double)(renown * Clamp(pct)) / 100.0);
		}
		return 0;
	}

	public static bool Applies(bool on, bool mission, bool inMissions)
	{
		if (on)
		{
			return !mission || inMissions;
		}
		return false;
	}

	public static int Clamp(int p)
	{
		return Math.Max(0, Math.Min(100, p));
	}

	public static string Line(string when, string where, int cashBefore, int cashTaken, int respLostTotal, int renownBefore, int renownLoss)
	{
		return when + " | " + (where ?? "unknown") + " | cash $" + ((double)cashBefore / 100.0).ToString("0.00", CultureInfo.InvariantCulture) + " -> $" + ((double)(cashBefore - cashTaken) / 100.0).ToString("0.00", CultureInfo.InvariantCulture) + " | respect -" + respLostTotal + " (all districts) | power " + renownBefore + " -> " + (renownBefore - renownLoss);
	}
}
