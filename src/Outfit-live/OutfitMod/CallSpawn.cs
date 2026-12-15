using System;

namespace OutfitMod;

internal static class CallSpawn
{
	public static (float min, float max, bool behind) Ring(int k, float callMin, float callMax)
	{
		return (k % 4) switch
		{
			0 => (min: Math.Max(callMin, 45f), max: Math.Max(callMax, 75f), behind: true), 
			1 => (min: 70f, max: 110f, behind: false), 
			2 => (min: callMin, max: callMax, behind: false), 
			_ => (min: 25f, max: 40f, behind: true), 
		};
	}

	public static string Why(bool walkable, bool indoors, bool roof, bool onScreen, float dYou, float minYou, bool needHidden)
	{
		if (!walkable)
		{
			return "no walkable ground";
		}
		if (indoors)
		{
			return "indoors";
		}
		if (roof)
		{
			return "a roof";
		}
		if (dYou < minYou)
		{
			return "too close (" + (int)dYou + " m)";
		}
		if (needHidden && onScreen)
		{
			return "in plain view";
		}
		return null;
	}

	public static bool NeedHidden(int k)
	{
		return k % 4 < 2;
	}

	public static int RetryMs(int tryNo)
	{
		return 2500 + tryNo * 1500;
	}
}
