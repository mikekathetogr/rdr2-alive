using System;

namespace HostageMod;

public static class AimKeepRule
{
	public static bool Enabled = true;

	public static int KeepMs = 120000;

	public static int ClampKeep(int v)
	{
		if (v >= 5000)
		{
			if (v <= 600000)
			{
				return v;
			}
			return 600000;
		}
		return 5000;
	}

	public static int Start(bool enabled, int now, bool hasKept, int keptAt, int earnedMs, int keepMs)
	{
		if (!enabled || !hasKept)
		{
			return now;
		}
		int age = now - keptAt;
		if (age < 0 || age > keepMs)
		{
			return now;
		}
		return now - Math.Max(0, earnedMs);
	}
}
