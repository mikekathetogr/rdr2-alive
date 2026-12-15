namespace WoundsMod;

public static class RespawnFallRule0966
{
	public static bool Enabled = true;

	public const int DefaultGraceMs = 6000;

	public static int GraceMs = 6000;

	public static int ClampGrace(int ms)
	{
		if (ms >= 0)
		{
			if (ms <= 30000)
			{
				return ms;
			}
			return 30000;
		}
		return 0;
	}

	public static bool Skip(bool on, bool isPlayer, int msSinceRespawn, int graceMs, int damager, int player, uint weapon, int bone, bool fallOrUnknown)
	{
		if (!on || !isPlayer || msSinceRespawn < 0 || msSinceRespawn > graceMs)
		{
			return false;
		}
		if (damager != 0 && damager != player)
		{
			return false;
		}
		if (weapon != 0 || bone != 0)
		{
			return false;
		}
		return fallOrUnknown;
	}
}
