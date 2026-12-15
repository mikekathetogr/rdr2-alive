using System;

namespace OutfitMod;

internal static class Bug07435
{
	public static bool LawShield = true;

	public static bool NoTail = true;

	public static bool TailShake = true;

	public static bool HorseGuide = true;

	public static float ShakeDistance = 120f;

	public static int ShakeLosSeconds = 20;

	public static int GraceMs = 30000;

	public static int RealCrimeQuietMs = 60000;

	public static int RespawnAfterMs = 90000;

	public static int MaxRespawns = 1;

	public static int StepMs = 250;

	public static float HaveHorseM = 8f;

	public static float RespawnMinM = 25f;

	public static float RespawnMaxM = 60f;

	public static bool RealCrime(double heat, double threshold, long crimeAgeMs)
	{
		if (!(heat >= threshold))
		{
			if (crimeAgeMs >= 0)
			{
				return crimeAgeMs < RealCrimeQuietMs;
			}
			return false;
		}
		return true;
	}

	public static bool ShieldActive(bool enabled, bool boundNow, long sinceBoundMs)
	{
		if (enabled)
		{
			if (!boundNow)
			{
				if (sinceBoundMs >= 0)
				{
					return sinceBoundMs < GraceMs;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static long CrimeAge(int now, int crimeAt)
	{
		if (crimeAt != 0)
		{
			return Math.Max(0L, (long)now - (long)crimeAt);
		}
		return -1L;
	}

	public static bool ShouldShake(bool enabled, float distM, long losLostMs, float distLimit, int losSeconds)
	{
		if (enabled)
		{
			if (!(distLimit > 0f) || !(distM > distLimit))
			{
				if (losSeconds > 0)
				{
					return losLostMs >= (long)losSeconds * 1000L;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static string HorsePlan(bool exists, bool dead, long missingMs, int respawnsDone)
	{
		if (exists && !dead)
		{
			return "ok";
		}
		if (dead)
		{
			if (respawnsDone >= MaxRespawns)
			{
				return "payout";
			}
			return "respawn";
		}
		if (missingMs < RespawnAfterMs)
		{
			return "wait";
		}
		if (respawnsDone >= MaxRespawns)
		{
			return "payout";
		}
		return "respawn";
	}

	public static bool HasHorse(bool mounted, float distM)
	{
		if (!mounted)
		{
			return distM <= HaveHorseM;
		}
		return true;
	}

	public static string Objective(string asker, bool hasHorse)
	{
		string a = (string.IsNullOrWhiteSpace(asker) ? "its owner" : asker);
		if (!hasHorse)
		{
			return "Take " + a + "'s horse (the blip on it) to " + a + ".";
		}
		return "Take the horse to " + a + " (marked on your map).";
	}
}
