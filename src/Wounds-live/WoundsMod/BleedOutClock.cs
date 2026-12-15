using System;

namespace WoundsMod;

internal static class BleedOutClock
{
	public const float FiniteLimit = 10000000f;

	public static bool IsTime(float s)
	{
		if (float.IsNaN(s) || float.IsInfinity(s))
		{
			return false;
		}
		return s < 10000000f;
	}

	public static string Secs(float s)
	{
		int num = Math.Max(1, (int)Math.Ceiling(s));
		if (num < 120)
		{
			return num + "s";
		}
		return num / 60 + "m " + (num % 60).ToString("00") + "s";
	}

	public static float TimeToBleedOut(float blood, float bleedPerSec)
	{
		if (bleedPerSec <= 0.0001f)
		{
			return float.MaxValue;
		}
		return blood / bleedPerSec;
	}

	public static string Outlook(bool fatal, bool red, float soonestSec, string cause, bool bellyGameHours)
	{
		if (fatal)
		{
			return "Beyond help.";
		}
		if (red)
		{
			if (!IsTime(soonestSec))
			{
				return "treat now";
			}
			return "dies in " + Secs(soonestSec) + " (" + cause + ")";
		}
		if (IsTime(soonestSec))
		{
			return "dies in " + Secs(soonestSec) + " (" + cause + ")";
		}
		if (bellyGameHours)
		{
			return "belly wound kills in game hours";
		}
		return "needs care";
	}
}
