using System;

namespace OutfitMod;

internal static class PosseFix
{
	public static bool TimerStuck(int now, int next)
	{
		return next - now > 60000;
	}

	public static bool DropStaleRider(bool onScreen, float distToYou)
	{
		if (onScreen)
		{
			return distToYou > 60f;
		}
		return true;
	}

	public static bool CanCallBack(string state, bool riding)
	{
		if (!riding)
		{
			return state == "enroute";
		}
		return false;
	}

	public static bool CanCallOff(string state)
	{
		return state == "coming";
	}

	public static bool GroundOk(bool found, float groundZ, float yourZ, bool water)
	{
		if (found && !water)
		{
			return Math.Abs(groundZ - yourZ) < 25f;
		}
		return false;
	}

	public static bool LogAgain(int lastAt, int now, bool seen)
	{
		if (seen && now - lastAt < 60000)
		{
			return now - lastAt < 0;
		}
		return true;
	}
}
