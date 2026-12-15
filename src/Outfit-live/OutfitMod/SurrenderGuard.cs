using System;
using System.Globalization;

namespace OutfitMod;

internal static class SurrenderGuard
{
	public static bool Enabled = true;

	public static int FastMs = 100;

	public static int RecentMs = 15000;

	public const string LogTag = "[SHOTDIAG]";

	public static int ClampFast(int v)
	{
		return Math.Max(100, Math.Min(1000, v));
	}

	public static int ClampRecent(int v)
	{
		return Math.Max(1000, Math.Min(120000, v));
	}

	public static int Ms(bool enabled, int baseMs, int fastMs, bool anyRecent)
	{
		if (!(enabled && anyRecent) || fastMs >= baseMs)
		{
			return baseMs;
		}
		return fastMs;
	}

	public static bool Recent(int ageMs, int recentMs)
	{
		if (ageMs >= 0)
		{
			return ageMs <= recentMs;
		}
		return false;
	}

	public static string Line(string shooter, string victim, int surrenderedForMs, int guardMs, bool shooterArmed, bool targetOnHim, bool melee, bool stoodDown, string whyNotBlocked)
	{
		return "[SHOTDIAG] shooter=" + (shooter ?? "?") + " victim=" + (victim ?? "?") + " surrendered " + ((surrenderedForMs < 0) ? "?" : (((double)surrenderedForMs / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + "s")) + " ago | guard " + guardMs + "ms | " + (melee ? "melee" : (shooterArmed ? "armed" : "no gun in hand")) + " | target on him=" + (targetOnHim ? "yes" : "no") + " | stood down=" + (stoodDown ? "yes" : "no") + " | " + ((surrenderedForMs >= 0 && surrenderedForMs < guardMs * 2) ? "within two guard ticks: guard was late" : (targetOnHim ? "crew was targeting him" : "not the crew's target: likely game AI / stray fire")) + " | " + (whyNotBlocked ?? "?");
	}

	public static string CfgLine(bool enabled, int fastMs, int recentMs)
	{
		return "[SHOTDIAG] " + (enabled ? ("on: guard every " + fastMs + " ms for " + recentMs / 1000 + " s after a surrender; every shot on a surrendered man gets a diagnosis line") : "off = 0.7.380");
	}
}
