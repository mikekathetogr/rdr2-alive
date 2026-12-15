using System;

namespace OutfitMod;

internal static class CatchUp
{
	public static DateTime? Date(long dayKey)
	{
		try
		{
			if (dayKey <= 0)
			{
				return null;
			}
			return new DateTime((int)(dayKey / 10000), (int)(dayKey / 100 % 100), (int)(dayKey % 100));
		}
		catch
		{
			return null;
		}
	}

	public static int ExtraDays(long lastDay, long day, int maxDays)
	{
		DateTime? a = Date(lastDay);
		DateTime? b = Date(day);
		if (!a.HasValue || !b.HasValue || maxDays <= 1)
		{
			return 0;
		}
		int gap = (int)Math.Round((b.Value - a.Value).TotalDays);
		if (gap <= 1)
		{
			return 0;
		}
		return Math.Min(gap, maxDays) - 1;
	}

	public static long ReplayKey(long day, int i)
	{
		return day * 10 + 1 + i;
	}

	public static string Note(int extra, long purseBefore, long purseAfter)
	{
		long d = purseAfter - purseBefore;
		return "You were away " + (extra + 1) + " days: camp kept running. Purse " + ((d >= 0) ? "+" : "-") + "$" + Math.Abs(d) / 100 + " (see Ledger).";
	}
}
