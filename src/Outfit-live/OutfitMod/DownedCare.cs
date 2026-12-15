using System;

namespace OutfitMod;

internal static class DownedCare
{
	public static bool Enabled = true;

	public const int DownedRetryMsDefault = 15000;

	public static int DownedRetryMs = 15000;

	public static int ClampRetry(int ms)
	{
		return Math.Max(5000, Math.Min(120000, ms));
	}

	public static bool PulseDown(string pulse)
	{
		string s = (pulse ?? "").Trim().ToLowerInvariant();
		if (!(s == "downed") && !(s == "no-pulse"))
		{
			return s == "dead-final";
		}
		return true;
	}

	public static string CprPatientBlock(bool enabled, string pulse)
	{
		string old = CrewCpr.PatientBlock(pulse);
		if (!enabled || old != null)
		{
			return old;
		}
		if (pulse == "downed")
		{
			return "downed, not no-pulse - Wounds revive only brings back a man with no pulse; Heal wounded treats him";
		}
		return null;
	}

	public static bool CprHelperBusy(bool enabled, bool oldBusy, bool onHealJob, bool onCrewJob)
	{
		if (!oldBusy)
		{
			if (enabled)
			{
				return onHealJob || onCrewJob;
			}
			return false;
		}
		return true;
	}

	public static bool HealerDown(bool enabled, bool oldDown, string pulse)
	{
		if (!oldDown)
		{
			if (enabled)
			{
				return PulseDown(pulse);
			}
			return false;
		}
		return true;
	}

	public static bool HealerBusy(bool enabled, bool oldBusy, bool onCpr, bool onSelfHeal)
	{
		if (!oldBusy)
		{
			if (enabled)
			{
				return onCpr || onSelfHeal;
			}
			return false;
		}
		return true;
	}

	public static int RetryMs(bool enabled, bool failed, bool downedOurMan, int okMs, int failMs, int downedRetryMs)
	{
		if (!failed)
		{
			return okMs;
		}
		if (enabled && downedOurMan)
		{
			return Math.Min(failMs, downedRetryMs);
		}
		return failMs;
	}
}
