namespace OutfitMod;

internal static class PostHeld
{
	public static string PauseWhy(string hostageHeldReason, bool handsUp, bool kneeling, bool hogtied, bool cuffed, string katHoldOther)
	{
		if (HostageHeld.IsOwnReason(hostageHeldReason))
		{
			return "held by Hostage";
		}
		if (handsUp || kneeling)
		{
			return "held by Hostage";
		}
		if (!string.IsNullOrEmpty(katHoldOther))
		{
			return katHoldOther;
		}
		if (hogtied || cuffed)
		{
			return "tied";
		}
		return null;
	}

	public static bool BlocksRoam(string why)
	{
		return why != null;
	}
}
