using System;

namespace OutfitMod;

internal static class DeathHold0997
{
	public static bool Enabled = true;

	public const int MaxHoldMsDefault = 90000;

	public const int GraceMsDefault = 4000;

	public static int MaxHoldMs = 90000;

	public static int GraceMs = 4000;

	public const string NoPulse = "no-pulse";

	public const string DeadFinal = "dead-final";

	public const string Awake = "awake";

	public const string Downed = "downed";

	public static int ClampMax(int ms)
	{
		return Math.Max(5000, Math.Min(300000, ms));
	}

	public static int ClampGrace(int ms)
	{
		return Math.Max(0, Math.Min(15000, ms));
	}

	public static bool Hold(bool enabled, string pulse, int heldMs)
	{
		if (!enabled)
		{
			return false;
		}
		switch ((pulse ?? "").Trim().ToLowerInvariant())
		{
		case "no-pulse":
			return heldMs <= MaxHoldMs;
		case "awake":
		case "downed":
			return heldMs <= GraceMs;
		default:
			return false;
		}
	}

	public static string HoldLine(string name, int ped, string pulse)
	{
		return "[DEATHHOLD] " + name + " (ped " + ped + "): the game says dead, Wounds says " + (string.IsNullOrEmpty(pulse) ? "nothing" : pulse) + " - death, name retirement and funeral wait for the CPR window";
	}

	public static string ReleaseLine(string name, int ped, string pulse, int heldMs)
	{
		return "[DEATHHOLD] " + name + " (ped " + ped + "): window closed after " + heldMs / 1000 + " s (Wounds: " + (string.IsNullOrEmpty(pulse) ? "nothing" : pulse) + ") - the death stands, recorded now";
	}

	public static string CancelLine(string name, int ped, int heldMs)
	{
		return "[DEATHHOLD] " + name + " (ped " + ped + "): alive again after " + heldMs / 1000 + " s - revive confirmed, death / name retirement / funeral were never recorded";
	}
}
