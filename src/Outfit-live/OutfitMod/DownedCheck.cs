using System;

namespace OutfitMod;

internal static class DownedCheck
{
	public static bool Enabled = true;

	public const int IntervalMsDefault = 30000;

	public const float SafeMDefault = 25f;

	public static int IntervalMs = 30000;

	public static float SafeM = 25f;

	public static int ClampInterval(int ms)
	{
		return Math.Max(10000, Math.Min(120000, ms));
	}

	public static float ClampSafe(float m)
	{
		return Math.Max(10f, Math.Min(60f, m));
	}

	public static bool Due(bool enabled, bool quiet, int sinceLastMs, int intervalMs)
	{
		if (enabled && !quiet)
		{
			return sinceLastMs >= intervalMs;
		}
		return false;
	}

	public static string PatientBlock(bool alive, string pulse, bool ourMan, bool captive, int rank, bool fieldTreatmentLeft, bool carriedOrMounted)
	{
		if (!alive)
		{
			return "dead";
		}
		if ((pulse ?? "").Trim().ToLowerInvariant() != "downed")
		{
			return "not downed";
		}
		if (!ourMan && !captive)
		{
			return "not ours or a captive";
		}
		if (rank < 0)
		{
			return "the heal choice leaves him out";
		}
		if (carriedOrMounted)
		{
			return "carried / mounted";
		}
		if (!fieldTreatmentLeft)
		{
			return "nothing a rider can treat";
		}
		return null;
	}

	public static string MedicBlock(bool alive, bool down, bool inCombat, bool posted, bool busy, bool armedNearMedic, bool armedNearPatient, float distM, float radiusM)
	{
		if (!alive)
		{
			return "dead";
		}
		if (down)
		{
			return "down";
		}
		if (inCombat)
		{
			return "in combat";
		}
		if (posted)
		{
			return "posted";
		}
		if (busy)
		{
			return "busy";
		}
		if (armedNearMedic)
		{
			return "armed hostile near him";
		}
		if (armedNearPatient)
		{
			return "armed hostile near the patient";
		}
		if (distM > radiusM)
		{
			return "too far";
		}
		return null;
	}

	public static string SafeRunEnd(bool medicInCombat, bool armedNearMedic, bool armedNearPatient)
	{
		if (medicInCombat)
		{
			return "the medic is in combat";
		}
		if (armedNearMedic || armedNearPatient)
		{
			return "an armed hostile came within range";
		}
		return null;
	}

	public static bool ShutOnFight(bool enabled, bool safeRun)
	{
		return !(enabled && safeRun);
	}
}
