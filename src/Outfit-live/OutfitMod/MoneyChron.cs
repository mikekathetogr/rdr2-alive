using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class MoneyChron
{
	public const int Keep = 30;

	public static string Date(long dayKey)
	{
		if (dayKey <= 0)
		{
			return "";
		}
		long y = dayKey / 10000;
		long i = dayKey / 100 % 100;
		long d = dayKey % 100;
		return d + "/" + i + "/" + y;
	}

	public static void Add(List<string> log, long dayKey, string text, int keep = 30)
	{
		if (log == null || string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string line = ((dayKey > 0) ? (Date(dayKey) + ": ") : "") + text.Trim();
		if (log.Count <= 0 || !(log[log.Count - 1] == line))
		{
			log.Add(line);
			while (log.Count > Math.Max(1, keep))
			{
				log.RemoveAt(0);
			}
		}
	}

	public static List<string> DayLines(int netCents, int bigSwingCents, int daysCovered, int wagesCents, int owedCents, int lowDays)
	{
		List<string> i = new List<string>();
		if (bigSwingCents > 0 && Math.Abs(netCents) >= bigSwingCents)
		{
			i.Add(((netCents >= 0) ? "A big day: the gang made " : "A bad day: the gang lost ") + EconBooks.D(Math.Abs(netCents)) + ".");
		}
		if (wagesCents > 0 && daysCovered < lowDays)
		{
			i.Add("Money is short: the Purse and chest cover " + daysCovered + ((daysCovered == 1) ? " day" : " days") + " of wages.");
		}
		if (owedCents > 0)
		{
			i.Add("The men went unpaid. You owe them " + EconBooks.D(owedCents) + ".");
		}
		return i;
	}
}
