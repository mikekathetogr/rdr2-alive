namespace HostageMod;

public static class LockOnCore
{
	public static bool Enabled = true;

	public static int RefreshMs = 1000;

	public static float RangeM = 40f;

	public static bool Due(bool on, int now, int last)
	{
		if (on)
		{
			return now - last >= RefreshMs;
		}
		return false;
	}

	public static bool Touch(bool exists, bool dead, bool cantStand, float dist)
	{
		if (exists && !dead && !cantStand && dist >= 0f)
		{
			return dist <= RangeM;
		}
		return false;
	}
}
