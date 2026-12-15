using System.Collections.Generic;

namespace OutfitMod;

internal static class ThreatWhy
{
	public static string Causes(int myShare, int theirs, int posted, int deals, int kills, int presenceHours, bool owned, string ride, string gang)
	{
		List<string> L = new List<string>();
		if (owned)
		{
			L.Add("you own this town");
		}
		else if (myShare > 0)
		{
			L.Add("you're pushing into " + (string.IsNullOrEmpty(gang) ? "their" : (gang + "'s")) + " ground (you " + myShare + ", them " + theirs + ")");
		}
		if (posted > 0)
		{
			L.Add((posted == 1) ? "1 of your men is posted here" : (posted + " of your men are posted here"));
		}
		if (deals > 0)
		{
			L.Add((deals == 1) ? "you signed up a store" : ("you signed up " + deals + " stores"));
		}
		if (kills > 0)
		{
			L.Add((kills == 1) ? "you killed 1 of theirs here" : ("you killed " + kills + " of theirs here"));
		}
		if (presenceHours >= 6 && L.Count == 0)
		{
			L.Add("you've been seen here " + presenceHours + " h");
		}
		if (!string.IsNullOrEmpty(ride))
		{
			L.Add("riders out: " + ride);
		}
		if (L.Count == 0)
		{
			return "they claim this town and you showed up";
		}
		return string.Join(", ", L);
	}

	public static string Line(string baseText, string causes)
	{
		if (!string.IsNullOrEmpty(causes))
		{
			return baseText + " - because " + causes;
		}
		return baseText;
	}
}
