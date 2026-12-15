namespace OutfitMod;

internal static class CaptiveBleed
{
	public static bool MayTreatDowned(bool sentHomeCrewHeal, bool ourMan, bool captive, bool captiveBleed, bool alive)
	{
		if (alive)
		{
			if (!(sentHomeCrewHeal && ourMan))
			{
				return captiveBleed && captive;
			}
			return true;
		}
		return false;
	}

	public static bool KeepOnList(bool stayForTie, bool exists, bool dead, bool captiveBleed)
	{
		if (!stayForTie)
		{
			if (captiveBleed && exists)
			{
				return !dead;
			}
			return false;
		}
		return true;
	}

	public static bool IsCaptive(bool outfitCaptive, bool hostage, bool pending, bool surrenderedOrHandsUp)
	{
		return outfitCaptive || hostage || pending || surrenderedOrHandsUp;
	}
}
