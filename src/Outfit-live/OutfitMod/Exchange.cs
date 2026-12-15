using System;

namespace OutfitMod;

internal static class Exchange
{
	public static int MenFor(int prisonerRank, int officerRank, int officerMen)
	{
		if (prisonerRank < officerRank)
		{
			return 1;
		}
		return Math.Max(1, officerMen);
	}

	public static string Key(string prisonerId, string memberId)
	{
		return (prisonerId ?? "?") + ">" + (memberId ?? "?");
	}

	public static string Offer(string gang, string prisoner, string man)
	{
		return "Word from the " + gang + ": " + man + " for " + prisoner + ", no tricks. Camp Q > Captives.";
	}
}
