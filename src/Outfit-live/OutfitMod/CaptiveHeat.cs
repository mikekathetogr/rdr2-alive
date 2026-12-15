using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class CaptiveHeat
{
	public static string WhyHeld(string dealKind, string dealGang, string postRecId, string gangName, string fromCell)
	{
		if (!string.IsNullOrEmpty(dealKind))
		{
			return "held for a " + dealKind + " deal" + (string.IsNullOrEmpty(dealGang) ? "" : (" with the " + dealGang));
		}
		if (!string.IsNullOrEmpty(postRecId))
		{
			return "taken off a " + (gangName ?? "gang") + " post";
		}
		if (!string.IsNullOrEmpty(fromCell))
		{
			return "let out of the " + fromCell + ", still bound";
		}
		return "taken" + ((gangName != null) ? (" from the " + gangName) : "") + " - no deal yet";
	}

	public static int Bonus(IEnumerable<double> daysHeldEach, int perManPct, int perDayPct, int maxPct)
	{
		double s = 0.0;
		foreach (double d in daysHeldEach ?? new double[0])
		{
			s += (double)perManPct + (double)perDayPct * Math.Max(0.0, d);
		}
		return (int)Math.Round(Math.Max(0.0, Math.Min(maxPct, s)));
	}

	public static string Level(int pct)
	{
		if (pct < 50)
		{
			if (pct < 30)
			{
				if (pct < 15)
				{
					return "cold";
				}
				return "warm";
			}
			return "hot";
		}
		return "boiling";
	}

	public static string Bar(int pct, int width = 10)
	{
		int p = Math.Max(0, Math.Min(100, pct));
		int i = (int)Math.Round((double)p / 100.0 * (double)width);
		return "[" + new string('#', i) + new string('-', width - i) + "] " + p + "% " + Level(p);
	}

	public static long NextRollMin(long nowMin, long lastCheckMin, int checkHours, long lastRaidMin, int cooldownHours)
	{
		long a = ((lastCheckMin <= 0) ? 0 : (lastCheckMin + (long)checkHours * 60L - nowMin));
		long b = ((lastRaidMin <= 0) ? 0 : (lastRaidMin + (long)cooldownHours * 60L - nowMin));
		return Math.Max(0L, Math.Max(a, b));
	}

	public static string When(long mins)
	{
		if (mins > 0)
		{
			if (mins >= 60)
			{
				if (mins < 2880)
				{
					return "next check in " + mins / 60 + "h";
				}
				return "next check in " + mins / 1440 + "d";
			}
			return "next check in <1h";
		}
		return "next check any time";
	}

	public static string Tail(long nextMin, bool campKnown, bool targetsHim)
	{
		if (campKnown)
		{
			if (targetsHim)
			{
				return When(nextMin);
			}
			return "another gang is first in line";
		}
		return "they don't know your camp yet (scouts first)";
	}

	public static string Line(int pct, long nextMin, bool campKnown, bool targetsHim)
	{
		return Bar(pct) + ", " + Tail(nextMin, campKnown, targetsHim);
	}
}
