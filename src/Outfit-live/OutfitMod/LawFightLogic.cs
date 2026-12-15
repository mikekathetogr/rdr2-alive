namespace OutfitMod;

internal static class LawFightLogic
{
	public static bool GangBusiness(bool on, bool gangShootout, int lawFighters, int minLaw)
	{
		if (gangShootout)
		{
			if (on)
			{
				return lawFighters < ((minLaw < 1) ? 1 : minLaw);
			}
			return true;
		}
		return false;
	}

	public static bool LawmanFighting(bool shooting, bool inCombat, bool armed, float dist, float radius)
	{
		if (dist <= radius)
		{
			if (!shooting)
			{
				return inCombat && armed;
			}
			return true;
		}
		return false;
	}

	public static string Decision(int lawFighters)
	{
		return "law in the fight - " + lawFighters + " lawm" + ((lawFighters == 1) ? "a" : "e") + "n shooting, not gang business (vanilla law runs, no heat from it)";
	}
}
