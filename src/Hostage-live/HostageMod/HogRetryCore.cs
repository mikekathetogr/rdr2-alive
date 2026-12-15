using System.Globalization;

namespace HostageMod;

public static class HogRetryCore
{
	public enum Act
	{
		Wait,
		Retry,
		GiveUp
	}

	public static bool Enabled = true;

	public const int MaxRetriesDefault = 2;

	public const int RetryAfterMsDefault = 6000;

	public const float MaxCrewDistMDefault = 12f;

	public static int MaxRetries = 2;

	public static int RetryAfterMs = 6000;

	public static float MaxCrewDistM = 12f;

	public const int FinalWaitMs = 15000;

	public static int ClampRetries(int v)
	{
		if (v >= 0)
		{
			if (v <= 5)
			{
				return v;
			}
			return 5;
		}
		return 0;
	}

	public static int ClampAfter(int v)
	{
		if (v >= 2000)
		{
			if (v <= 14000)
			{
				return v;
			}
			return 14000;
		}
		return 2000;
	}

	public static float ClampDist(float v)
	{
		if (!(v < 3f))
		{
			if (!(v > 40f))
			{
				return v;
			}
			return 40f;
		}
		return 3f;
	}

	public static Act Next(bool enabled, int attempts, int elapsedMs, bool crewFit)
	{
		if (!enabled)
		{
			if (elapsedMs <= 15000)
			{
				return Act.Wait;
			}
			return Act.GiveUp;
		}
		int retries = ClampRetries(MaxRetries);
		if (attempts <= retries)
		{
			if (elapsedMs < ClampAfter(RetryAfterMs))
			{
				return Act.Wait;
			}
			if (!crewFit)
			{
				return Act.GiveUp;
			}
			return Act.Retry;
		}
		if (elapsedMs <= 15000)
		{
			return Act.Wait;
		}
		return Act.GiveUp;
	}

	public static string Diag(int ped, int crew, int attempt, int ofMax, float distM, bool pedRagdoll, bool pedWrithe, bool pedIncap, bool woundsOut, bool cantStand, bool beingHogtied, bool pedKoHogTask, bool crewAlive, bool crewDown)
	{
		return "[HOGDIAG] ped=" + ped + " crew=" + crew + " attempt " + attempt + "/" + ofMax + " not hogtied yet: crew " + distM.ToString("0.0", CultureInfo.InvariantCulture) + " m away, ped ragdoll=" + pedRagdoll + " writhe=" + pedWrithe + " incapacitated=" + pedIncap + " woundsOut=" + woundsOut + " cantStand=" + cantStand + " beingHogtied=" + beingHogtied + " koHogtieTask=" + pedKoHogTask + ", crew alive=" + crewAlive + " down=" + crewDown;
	}

	public static string RetryLine(int ped, int crew, int attempt, int ofMax)
	{
		return "[HOGRETRY] ped=" + ped + " crew=" + crew + " vanilla hogtie asked again (attempt " + attempt + "/" + ofMax + ")";
	}

	public static string GiveUpLine(int ped, int crew, int attempts, string why)
	{
		return "[HOGRETRY] ped=" + ped + " crew=" + crew + " gave up after " + attempts + " attempt(s): " + why;
	}
}
