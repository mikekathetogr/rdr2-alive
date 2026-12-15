namespace OutfitMod;

internal static class HoldFight
{
	public static bool Fight(bool enabled, bool rawCombat, int now, ref int lastSeen, int coolMs)
	{
		if (!enabled)
		{
			return rawCombat;
		}
		if (rawCombat)
		{
			lastSeen = now;
			return true;
		}
		if (lastSeen != 0 && now - lastSeen >= 0)
		{
			return now - lastSeen < coolMs;
		}
		return false;
	}
}
