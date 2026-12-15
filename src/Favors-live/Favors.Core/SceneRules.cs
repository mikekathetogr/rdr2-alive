namespace Favors.Core;

internal static class SceneRules
{
	public static bool SideDamageAlerts(bool switchOn, bool alreadyAlerted, bool damagedByYou, bool lastDamagerIsYourSide, bool sourceOfDeathIsYourSide)
	{
		if (!switchOn || alreadyAlerted)
		{
			return false;
		}
		return damagedByYou || lastDamagerIsYourSide || sourceOfDeathIsYourSide;
	}

	public static bool CrewShotIsLoud(bool switchOn, bool crewShooting, bool quietWeapon, float distToSite, float loudM)
	{
		if (switchOn && crewShooting && !quietWeapon)
		{
			return distToSite <= loudM;
		}
		return false;
	}

	public static LeftoverAct Leftover(bool switchOn, bool exists, bool dead, bool heldOrCarried, float dist, bool onScreen, float farM)
	{
		if (!exists)
		{
			return LeftoverAct.Release;
		}
		if (dead)
		{
			return LeftoverAct.Release;
		}
		if (!switchOn)
		{
			return LeftoverAct.Release;
		}
		if (heldOrCarried)
		{
			return LeftoverAct.Keep;
		}
		if (dist > farM)
		{
			return LeftoverAct.Delete;
		}
		if (!onScreen && dist > 25f)
		{
			return LeftoverAct.Delete;
		}
		return LeftoverAct.Keep;
	}
}
