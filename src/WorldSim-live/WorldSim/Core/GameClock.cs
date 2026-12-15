// Game-date arithmetic (pure). abs = game minutes since 1898-01-01 00:00. A "tick day" is the day whose TickHour (06:00)
// has passed: 05:59 on the 3rd still belongs to tick day 2.
using System;
using System.Globalization;

namespace WorldSim.Core;

internal static class GameClock
{
	private static readonly DateTime Epoch = new DateTime(1898, 1, 1);

	/// month0 = 0..11 (the game's GET_CLOCK_MONTH). Out-of-range parts are clamped.
	public static int DayIndex(int year, int month0, int day)
	{
		int m = Math.Max(0, Math.Min(11, month0)) + 1;
		int y = Math.Max(1898, Math.Min(9998, year));
		int d = Math.Max(1, Math.Min(DateTime.DaysInMonth(y, m), day));
		return (int)(new DateTime(y, m, d) - Epoch).TotalDays;
	}

	public static long Abs(int year, int month0, int day, int hour, int minute)
	{
		return DayIndex(year, month0, day) * 1440L + Math.Max(0, Math.Min(23, hour)) * 60L + Math.Max(0, Math.Min(59, minute));
	}

	public static int TickDay(long abs, int tickHour) { return (int)Math.Floor((abs - tickHour * 60L) / 1440.0); }

	/// abs of the TickHour of a tick day
	public static long TickAbs(int tickDay, int tickHour) { return tickDay * 1440L + tickHour * 60L; }

	public static string Date(int dayIndex) { return Epoch.AddDays(dayIndex).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }

	public static string Stamp(long abs)
	{
		if (abs < 0) return "-";
		return Epoch.AddMinutes(abs).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
	}

	public static string Span(long minutes)
	{
		if (minutes < 0) minutes = 0;
		return (minutes / 60) + "h" + (minutes % 60).ToString("00", CultureInfo.InvariantCulture) + "m";
	}
}
