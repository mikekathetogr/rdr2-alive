using System;

namespace OutfitMod;

internal static class MissionIncome
{
	public static int Cents(int purseDollars, int respect, bool enabled)
	{
		if (!enabled || respect <= 0)
		{
			return 0;
		}
		return Math.Max(0, purseDollars) * 100;
	}

	public static string Line(int cents)
	{
		return "The gang's take from the job: " + EconBooks.D(cents) + " into the Purse.";
	}
}
