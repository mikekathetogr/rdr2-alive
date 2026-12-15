using System;
using System.Globalization;

namespace OutfitMod;

internal static class LedgerDate
{
	public static string Format(long day)
	{
		if (day < 1000)
		{
			return "Day " + day.ToString(CultureInfo.InvariantCulture);
		}
		try
		{
			double max = (DateTime.MaxValue - DateTime.MinValue).TotalDays;
			double i = day;
			if (i > max)
			{
				i = max;
			}
			if (i < 0.0)
			{
				i = 0.0;
			}
			return new DateTime(1, 1, 1).AddDays(i).ToString("MMM d, yyyy", CultureInfo.InvariantCulture);
		}
		catch
		{
			return "Day " + day.ToString(CultureInfo.InvariantCulture);
		}
	}
}
