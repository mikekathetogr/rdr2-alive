namespace WoundsMod;

internal static class DeathRule
{
	public static bool IsPinWipe(bool died, uint weapon, int damager, bool restrainedOrKo, float dmg, float minDmg, int msSinceWeaponHit, int weaponWindowMs = 1500)
	{
		if (died)
		{
			return false;
		}
		if (weapon != 0 && weapon != 2725352035u)
		{
			return false;
		}
		if (damager != 0)
		{
			return false;
		}
		if (msSinceWeaponHit >= 0 && msSinceWeaponHit < weaponWindowMs)
		{
			return false;
		}
		if (dmg < minDmg)
		{
			return false;
		}
		return restrainedOrKo;
	}

	public static bool MayUndoDeath(int stabs, string cause)
	{
		if (stabs > 0)
		{
			return false;
		}
		if (cause != null && (cause.StartsWith("blood loss") || cause.StartsWith("stabbed")))
		{
			return false;
		}
		return true;
	}
}
