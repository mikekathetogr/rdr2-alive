namespace OutfitMod;

internal static class LootWhy
{
	public static string Reason(bool exists, bool human, bool dead, bool searched, bool woundsHandsOff, bool attached, bool yourMan, bool held, float distToYou, float radius)
	{
		if (!exists || !human)
		{
			return "the body is gone";
		}
		if (!dead)
		{
			return "he is not dead (knocked out or down men are never searched)";
		}
		if (searched)
		{
			return "that body was already searched";
		}
		if (woundsHandsOff)
		{
			return "Wounds has the body (hands off)";
		}
		if (attached)
		{
			return "the body is being carried or is on a horse";
		}
		if (yourMan)
		{
			return "it is one of your own men";
		}
		if (held)
		{
			return "he is a hostage or a captive";
		}
		if (distToYou > radius)
		{
			return "the body is too far from you (" + distToYou.ToString("0") + " m)";
		}
		if (distToYou < 1.6f)
		{
			return "you are standing at that body yourself";
		}
		return null;
	}

	public static string EmptyLine(string why)
	{
		if (!string.IsNullOrEmpty(why))
		{
			return "Your men came back empty-handed - " + why + ".";
		}
		return "Your men came back empty-handed.";
	}
}
