using System;

namespace OutfitMod;

internal static class TributeText
{
	public static string Note(string faction, int dollars, string place, int respectGiven, long onSightBeforeMin, long onSightAfterMin)
	{
		string f = (string.IsNullOrEmpty(faction) ? "gang" : faction);
		string where = (string.IsNullOrEmpty(place) ? "this district" : place);
		string s = "You paid the " + f + " $" + Math.Max(0, dollars) + " in " + where + ".";
		if (respectGiven > 0)
		{
			s = s + " +" + respectGiven + " respect in " + where + ".";
		}
		if (onSightBeforeMin > 0)
		{
			s = ((onSightAfterMin > 0) ? (s + " Their shoot-on-sight order is " + DaysText(onSightBeforeMin - onSightAfterMin) + " shorter (" + DaysText(onSightAfterMin) + " left).") : (s + " They no longer shoot you on sight."));
		}
		return s + " Their grudge is unchanged.";
	}

	public static string DaysText(long min)
	{
		if (min <= 0)
		{
			return "0 days";
		}
		if (min >= 1440)
		{
			long d = (min + 720) / 1440;
			return d + ((d == 1) ? " day" : " days");
		}
		long h = min / 60;
		if (h > 0)
		{
			return h + ((h == 1) ? " hour" : " hours");
		}
		return "under an hour";
	}

	public static string Say(string who)
	{
		return (string.IsNullOrEmpty(who) ? "He" : who) + " takes the money.";
	}
}
