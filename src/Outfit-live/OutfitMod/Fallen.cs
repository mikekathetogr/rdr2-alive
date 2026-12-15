using System;

namespace OutfitMod;

internal static class Fallen
{
	public static string Ago(long nowMin, long diedMin)
	{
		long i = Math.Max(0L, nowMin - diedMin);
		if (i < 2880)
		{
			return i / 60 + "h ago";
		}
		return i / 1440 + "d ago";
	}

	public static string Detail(string how, string where, long nowMin, long diedMin)
	{
		return (string.IsNullOrEmpty(how) ? "how not recorded" : how) + ", " + (string.IsNullOrEmpty(where) ? "place not recorded" : where) + ", " + Ago(nowMin, diedMin);
	}

	public static string BuryWhy(bool atCamp, bool nearHouse, bool funeralRunning, bool enabled)
	{
		if (enabled)
		{
			if (!funeralRunning)
			{
				if (atCamp)
				{
					if (!nearHouse)
					{
						return null;
					}
					return "step away from the house";
				}
				return "only at your camp";
			}
			return "a burial is going on";
		}
		return "funerals are off in Outfit.ini";
	}
}
