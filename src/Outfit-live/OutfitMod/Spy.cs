using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class Spy
{
	public enum Day
	{
		Intel,
		Taken,
		Killed,
		Home
	}

	public static int CaughtPct(int basePct, string temper, int loyalty, int daysIn)
	{
		int c = basePct + Math.Max(0, daysIn - 1) * 2;
		switch (temper)
		{
		case "cold":
		case "loyal":
			c -= 2;
			break;
		case "hothead":
		case "proud":
			c += 4;
			break;
		}
		if (loyalty < 30)
		{
			c += 3;
		}
		return Math.Max(1, Math.Min(40, c));
	}

	public static Day Roll(int caughtPct, int killedOfCaughtPct, int r1, int r2, int daysIn, int spyDays)
	{
		if (r1 < caughtPct)
		{
			if (r2 >= killedOfCaughtPct)
			{
				return Day.Taken;
			}
			return Day.Killed;
		}
		if (daysIn < spyDays)
		{
			return Day.Intel;
		}
		return Day.Home;
	}

	public static string Intel(string name, string gangName, int chestCents, string dirtyTown, double dirtyInDays, int townsTop)
	{
		List<string> parts = new List<string> { "war chest $" + Math.Max(0, chestCents) / 100 };
		if (!string.IsNullOrEmpty(dirtyTown))
		{
			parts.Add("next dirty hit on " + dirtyTown + ((dirtyInDays <= 0.5) ? " any time now" : (" in ~" + Math.Ceiling(dirtyInDays) + " day(s)")));
		}
		else
		{
			parts.Add("no dirty hit planned");
		}
		parts.Add("on top in " + townsTop + " district(s)");
		return name + " (inside the " + gangName + "): " + string.Join(", ", parts) + ".";
	}
}
