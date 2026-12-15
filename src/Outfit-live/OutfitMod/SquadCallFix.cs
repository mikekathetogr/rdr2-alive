namespace OutfitMod;

internal static class SquadCallFix
{
	public static bool Riding(bool on, bool anyPosseEntry, bool following)
	{
		if (!on)
		{
			return anyPosseEntry;
		}
		return following;
	}
}
