using System;

namespace OutfitMod;

internal static class TieMedic
{
	public static bool Enabled = true;

	public static int CapMs = 20000;

	public const int CapMinMs = 5000;

	public const int CapMaxMs = 120000;

	public const int PendingMs = 45000;

	public const string LogTag = "[TIEMEDIC]";

	public static int ClampCapSeconds(int s)
	{
		return Math.Max(5, Math.Min(120, s));
	}

	public static bool MedicBlocks(bool enabled, bool medicOnHim, int waitedMs, int capMs)
	{
		if (medicOnHim)
		{
			if (enabled)
			{
				return waitedMs < capMs;
			}
			return true;
		}
		return false;
	}

	public static bool HealYields(bool enabled, bool captive, bool tieWanted, int wantedForMs)
	{
		if (enabled && captive && tieWanted && wantedForMs >= 0)
		{
			return wantedForMs < 45000;
		}
		return false;
	}

	public static string CapLine(int ped, int waitedMs, int capMs)
	{
		return "[TIEMEDIC] ped " + ped + ": a medic has been on him " + waitedMs / 1000 + " s (cap " + capMs / 1000 + " s) - the tie goes ahead now, the medic keeps treating, nothing written to him";
	}

	public static string YieldLine(int ped)
	{
		return "[TIEMEDIC] HEAL waits on ped " + ped + ": the crew is about to tie him - the tie goes first, the heal resumes once he is tied (or after " + 45 + " s)";
	}

	public static string Status(bool enabled, int capMs, int capHits, int yields, int waiting)
	{
		return "[TIEMEDIC] " + (enabled ? "on" : "off") + ", cap " + capMs / 1000 + " s, tie waiting on a medic " + waiting + ", cap reached " + capHits + "x, heal stepped aside " + yields + "x";
	}
}
