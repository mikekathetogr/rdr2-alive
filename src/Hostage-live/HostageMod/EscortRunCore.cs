using System;
using System.Globalization;

namespace HostageMod;

public static class EscortRunCore
{
	public static bool Enabled = true;

	public const float WalkCap = 1f;

	public static float Cap(bool enabled, bool speedRow, int mode, bool onFollow)
	{
		int e = LeadFollowCore.Effective(speedRow, mode);
		if (enabled && onFollow && (e == 2 || e == 3))
		{
			return Math.Max(1f, LeadFollowCore.MoveSpeed(speedRow, mode));
		}
		return 1f;
	}

	public static bool Lifted(float cap)
	{
		return cap > 1f;
	}

	public static string Log(string who, float cap)
	{
		return "[ESCORTRUN] " + who + ": walk-speed cap lifted to " + cap.ToString("0.0", CultureInfo.InvariantCulture) + " (escort speed Run, he follows you)";
	}
}
