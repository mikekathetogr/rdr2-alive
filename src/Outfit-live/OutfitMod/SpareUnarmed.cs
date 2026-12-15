using System;

namespace OutfitMod;

internal static class SpareUnarmed
{
	public static bool Enabled = true;

	public static int GraceMs = 1000;

	public const string LogTag = "[SPAREUNARMED]";

	public static int ClampGrace(int v)
	{
		return Math.Max(0, Math.Min(10000, v));
	}

	public static string Why(bool enabled, bool exists, bool dead, bool weaponInHand, bool fightingUs, int since, int now)
	{
		if (!enabled || !exists || dead || weaponInHand || fightingUs)
		{
			return null;
		}
		if (since == 0)
		{
			return null;
		}
		if (now - since < GraceMs)
		{
			return null;
		}
		return "unarmed, not fighting";
	}

	public static string Line(int ped, string why, int graceMs)
	{
		return "[SPAREUNARMED] ped " + ped + " spared by the crew: " + why + " (no weapon in hand for " + graceMs + " ms+, not in combat with you or the posse)";
	}

	public static string CfgLine(bool enabled, int graceMs)
	{
		return "[SPAREUNARMED] " + (enabled ? ("on: the crew stands down on a man with no weapon in hand who is not fighting you or the posse (grace " + graceMs + " ms)") : "off = 0.7.378");
	}
}
