namespace OutfitMod;

internal static class CaptiveGuard
{
	public static bool Blocks(string state, bool beingFreed)
	{
		if (state == "held")
		{
			return !beingFreed;
		}
		return false;
	}

	public static string Line(string name, string spawnFor, string heldBy)
	{
		return "CAPTIVE GUARD " + (name ?? "?") + ": " + spawnFor + " spawn refused - he is held by " + (heldBy ?? "a rival gang") + " (rescue him first)";
	}
}
