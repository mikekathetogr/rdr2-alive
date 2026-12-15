using System;

namespace OutfitMod;

internal static class TentSleep
{
	public struct ClockRun
	{
		public int Phase;

		public int At;

		public int Hours;
	}

	public static int Hours(int clockHour, int napHours)
	{
		if (clockHour >= 19)
		{
			return 24 - clockHour + 7;
		}
		if (clockHour < 5)
		{
			return 7 - clockHour;
		}
		return Math.Max(1, Math.Min(12, napHours));
	}

	public static string WhyNot(bool on, bool campSet, bool nearBed, bool mounted, bool combat, bool menuOpen, bool mission, bool wanted)
	{
		if (!on)
		{
			return "CampSleep off";
		}
		if (!campSet)
		{
			return "no camp";
		}
		if (!nearBed)
		{
			return "not at a tent or bedroll";
		}
		if (mounted)
		{
			return "on a horse";
		}
		if (combat)
		{
			return "in a fight";
		}
		if (menuOpen)
		{
			return "a menu is open";
		}
		if (mission)
		{
			return "story mission";
		}
		if (wanted)
		{
			return "the law is after you";
		}
		return null;
	}

	public static bool NeedConfirm(bool deadly, int warnedAt, int now, int windowMs)
	{
		if (deadly)
		{
			if (warnedAt != 0 && now - warnedAt <= windowMs)
			{
				return now - warnedAt < 0;
			}
			return true;
		}
		return false;
	}

	public static string WhyNotMenu(bool on, bool mounted, bool combat, bool mission, bool wanted)
	{
		return WhyNot(on, campSet: true, nearBed: true, mounted, combat, menuOpen: false, mission, wanted);
	}

	public static string RefuseLine(string why)
	{
		if (!string.IsNullOrEmpty(why))
		{
			return "Can't sleep - " + why;
		}
		return null;
	}

	public static ClockRun Begin(int now, int hours, int fadeOutMs, int waitAfterFadeMs, Action<int> fadeOut)
	{
		fadeOut?.Invoke(fadeOutMs);
		ClockRun result = default(ClockRun);
		result.Phase = 1;
		result.At = now + waitAfterFadeMs;
		result.Hours = hours;
		return result;
	}

	public static ClockRun Step(ClockRun c, int now, bool dead, int afterClockMs, int fadeInMs, Action<int> addHours, Action<int> fadeIn)
	{
		if (c.Phase == 0)
		{
			return c;
		}
		if (now - c.At < 0 && !dead)
		{
			return c;
		}
		ClockRun result;
		if (c.Phase == 1 && !dead)
		{
			addHours?.Invoke(c.Hours);
			result = default(ClockRun);
			result.Phase = 2;
			result.At = now + afterClockMs;
			result.Hours = c.Hours;
			return result;
		}
		fadeIn?.Invoke(fadeInMs);
		result = default(ClockRun);
		result.Phase = 0;
		result.At = c.At;
		result.Hours = c.Hours;
		return result;
	}
}
