namespace WoundsMod;

internal static class DisarmDropRule
{
	public static bool Enabled = true;

	public static float WatchM = 4f;

	public static int WindowMs = 1500;

	public static int SettleMs = 400;

	public const int Wait = 0;

	public const int Drop = 1;

	public const int Skip = 2;

	public const int HandsOff = 3;

	public static int Decide(bool on, int sinceEmptyMs, bool stillOwns, bool youGotIt, bool alive, bool awake)
	{
		if (!on)
		{
			return 2;
		}
		if (sinceEmptyMs < SettleMs)
		{
			return 0;
		}
		if (!stillOwns || youGotIt)
		{
			return 2;
		}
		if (!alive || !awake)
		{
			return 3;
		}
		return 1;
	}

	public static bool IsGunHash(uint w, bool melee, bool projectile)
	{
		if (w != 0 && w != 2725352035u && !melee)
		{
			return !projectile;
		}
		return false;
	}
}
