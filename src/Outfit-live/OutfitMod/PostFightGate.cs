using System;

namespace OutfitMod;

internal static class PostFightGate
{
	public static bool Enabled = true;

	public const int MaxWaitMsDefault = 25000;

	public static int MaxWaitMs = 25000;

	public static int ClampWait(int ms)
	{
		return Math.Max(5000, Math.Min(120000, ms));
	}

	public static string Hold(bool enabled, int selfRunning, int selfPending, bool pendingUnknown, int quietMs, int maxWaitMs)
	{
		if (!enabled)
		{
			return null;
		}
		if (selfRunning + selfPending <= 0 && !pendingUnknown)
		{
			return null;
		}
		if (quietMs >= maxWaitMs)
		{
			return null;
		}
		return "phase 1: " + ((selfRunning > 0) ? (selfRunning + " rider(s) patching themselves up") : "") + ((selfRunning > 0 && (selfPending > 0 || pendingUnknown)) ? ", " : "") + ((selfPending > 0 || pendingUnknown) ? (((selfPending > 0) ? selfPending.ToString() : "more") + " about to") : "");
	}

	public static bool PatientHeld(string hold, bool patientDowned)
	{
		if (hold != null)
		{
			return !patientDowned;
		}
		return false;
	}

	public static bool PatientDowned(string pulse, bool writhe)
	{
		string s = (pulse ?? "").Trim().ToLowerInvariant();
		if (!writhe && !(s == "downed"))
		{
			return s == "no-pulse";
		}
		return true;
	}
}
