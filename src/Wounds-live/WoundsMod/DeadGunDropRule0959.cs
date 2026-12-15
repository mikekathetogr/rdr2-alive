namespace WoundsMod;

internal static class DeadGunDropRule0959
{
	public static bool Enabled = true;

	public static float RangeM = 40f;

	public static int SettleMs = 1500;

	public static float PickupNearM = 2.5f;

	public static int ForgetMs = 20000;

	public const int Wait = 0;

	public const int Drop = 1;

	public const int Skip = 2;

	public const int Forget = 3;

	public static bool ShouldFlag(bool on, bool isPlayer, bool human, bool alive, bool alreadyFlagged, float distM)
	{
		if (on && !isPlayer && human && alive && !alreadyFlagged)
		{
			return distM <= RangeM;
		}
		return false;
	}

	public static int AfterDeath(bool on, int msSinceDeath, bool stillOwnsGun, bool pickupNear, bool tried)
	{
		if (!on || tried)
		{
			return 2;
		}
		if (msSinceDeath < 0)
		{
			return 0;
		}
		if (msSinceDeath > ForgetMs)
		{
			return 3;
		}
		if (msSinceDeath < SettleMs)
		{
			return 0;
		}
		if (!stillOwnsGun || pickupNear)
		{
			return 2;
		}
		return 1;
	}

	public static bool IsGun(uint w, bool melee, bool projectile)
	{
		if (w != 0 && w != 2725352035u && !melee)
		{
			return !projectile;
		}
		return false;
	}

	public static string Judge(bool pickupNear, bool stillOwns, out string why)
	{
		if (pickupNear)
		{
			why = null;
			return "PASS";
		}
		why = (stillOwns ? "the gun is still on him and nothing lies on the ground" : "no pickup by him and he no longer has the gun (taken by someone?)");
		if (!stillOwns)
		{
			return "INFO";
		}
		return "FAIL";
	}
}
