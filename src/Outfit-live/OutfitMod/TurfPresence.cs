using System;
using System.Globalization;

namespace OutfitMod;

internal static class TurfPresence
{
	public static double Gain(int men, bool scale, double first, double extra, double cap)
	{
		if (men <= 0)
		{
			return 0.0;
		}
		if (!scale)
		{
			return first;
		}
		return Math.Min(Math.Max(0.0, cap), first + Math.Max(0.0, extra) * (double)(men - 1));
	}

	public static int MinutesToTick(int hour, int minute)
	{
		return Math.Max(1, 1440 - (Math.Max(0, Math.Min(23, hour)) * 60 + Math.Max(0, Math.Min(59, minute))));
	}

	public static string TickText(int mins)
	{
		int h = mins / 60;
		int i = mins % 60;
		if (h <= 0)
		{
			return "next turf tick in " + i + "m (game time, midnight)";
		}
		return "next turf tick in " + h + "h " + i + "m (game time, midnight)";
	}

	public static string Line(int men, double gain, double cap)
	{
		if (men > 0)
		{
			return men + ((men == 1) ? " man" : " men") + " posted: +" + gain.ToString("0.00", CultureInfo.InvariantCulture) + "/day" + ((gain >= cap - 1E-09) ? (" (cap " + cap.ToString("0.00", CultureInfo.InvariantCulture) + ")") : "");
		}
		return "no men posted: no presence gain";
	}
}
