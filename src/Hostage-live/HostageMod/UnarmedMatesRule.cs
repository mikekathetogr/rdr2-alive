using System;

namespace HostageMod;

public static class UnarmedMatesRule
{
	public static bool Enabled = true;

	public static bool SkipDiscount = true;

	public static int RadiusM = 30;

	public static int ClampRadius(int v)
	{
		if (v >= 5)
		{
			if (v <= 80)
			{
				return v;
			}
			return 80;
		}
		return 5;
	}

	public static bool AloneOff(MindIn s)
	{
		if (Enabled && s != null)
		{
			return s.UnarmedMates > 0;
		}
		return false;
	}

	public static bool NoDiscount(MindIn s)
	{
		if (AloneOff(s))
		{
			return SkipDiscount;
		}
		return false;
	}

	public static int Friends(MindIn s)
	{
		if (s != null)
		{
			return s.Allies + (Enabled ? Math.Max(0, s.UnarmedMates) : 0);
		}
		return 0;
	}
}
