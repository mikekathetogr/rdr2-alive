using System.Globalization;

namespace HostageMod;

public static class FleeCore
{
	public static bool Enabled = true;

	public const float FarMDefault = 35f;

	public const float ClearMDefault = 15f;

	public const int FleePctDefault = 25;

	public const int FleeSecDefault = 25;

	public const int RatioDefault = 2;

	public static float FarM = 35f;

	public static float ClearM = 15f;

	public static int FleePct = 25;

	public static int FleeSec = 25;

	public static int Ratio = 2;

	public const float MinHealth = 0.9f;

	public const int EventGraceMs = 60000;

	public static int TestPct = -1;

	public static int EffPct
	{
		get
		{
			if (TestPct < 0)
			{
				return ClampPct(FleePct);
			}
			return ClampPct(TestPct);
		}
	}

	public static float ClampFar(float m)
	{
		if (!(m < 10f))
		{
			if (!(m > 120f))
			{
				return m;
			}
			return 120f;
		}
		return 10f;
	}

	public static float ClampClear(float m)
	{
		if (!(m < 3f))
		{
			if (!(m > 60f))
			{
				return m;
			}
			return 60f;
		}
		return 3f;
	}

	public static int ClampPct(int p)
	{
		if (p >= 0)
		{
			if (p <= 100)
			{
				return p;
			}
			return 100;
		}
		return 0;
	}

	public static int ClampSec(int s)
	{
		if (s >= 5)
		{
			if (s <= 120)
			{
				return s;
			}
			return 120;
		}
		return 5;
	}

	public static int ClampRatio(int r)
	{
		if (r >= 1)
		{
			if (r <= 10)
			{
				return r;
			}
			return 10;
		}
		return 1;
	}

	public static bool RollYes(string kind, int fleeRoll)
	{
		if (kind == "coward")
		{
			return true;
		}
		if (kind == "stubborn")
		{
			return false;
		}
		if (fleeRoll >= 0)
		{
			return fleeRoll < EffPct;
		}
		return false;
	}

	public static string SeedFlee(string personalitySeed)
	{
		return personalitySeed + "|flee";
	}

	public static string WhyNot(bool enabled, bool exists, bool onFoot, bool eligible, bool inAssess, bool alreadyRunning, bool eventGrace, bool held, bool downed, float distToYou, float nearestFriendM, int yourSide, int hisSide, float health, string kind, int fleeRoll)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!exists)
		{
			return "gone";
		}
		if (!eligible)
		{
			return "not a hostile armed enemy";
		}
		if (held || downed)
		{
			return "held / surrendered / down";
		}
		if (!onFoot)
		{
			return "mounted";
		}
		if (alreadyRunning)
		{
			return "already running";
		}
		if (inAssess)
		{
			return "in the Assess pause (Assess first)";
		}
		if (eventGrace)
		{
			return "ambush man, first 60 s";
		}
		if (health <= 0.9f)
		{
			return "hurt (condition " + health.ToString("0.00", CultureInfo.InvariantCulture) + ")";
		}
		if (distToYou < FarM)
		{
			return "closer than " + FarM.ToString("0") + " m";
		}
		if (nearestFriendM >= 0f && nearestFriendM < ClearM)
		{
			return "you / crew within " + ClearM.ToString("0") + " m of him";
		}
		if (!PersonalityCore.OutnumberedBy(yourSide, hisSide, Ratio))
		{
			return "not outnumbered " + Ratio + ":1 (his side " + hisSide + " v your armed side " + yourSide + ")";
		}
		if (!RollYes(kind, fleeRoll))
		{
			if (!(kind == "stubborn"))
			{
				return "roll " + fleeRoll + " >= " + EffPct + "% (normal man stays)";
			}
			return "stubborn - never runs";
		}
		return null;
	}

	public static bool IsRollReason(string why)
	{
		if (why != null)
		{
			if (!why.StartsWith("stubborn - never runs"))
			{
				return why.StartsWith("roll ");
			}
			return true;
		}
		return false;
	}

	public static bool EventGraceActive(int nowMs, int spawnedAtMs)
	{
		if (spawnedAtMs != 0 && nowMs - spawnedAtMs < 60000)
		{
			return nowMs - spawnedAtMs >= 0;
		}
		return false;
	}

	public static string Reason(float distToYou, int yourSide, int hisSide, string kind, int fleeRoll)
	{
		return distToYou.ToString("0") + " m from you, nobody of yours within " + ClearM.ToString("0") + " m, outnumbered " + hisSide + " v " + yourSide + " (rule " + Ratio + ":1), " + kind + ((kind == "normal") ? (" flee roll " + fleeRoll + " < " + EffPct + "%") : "");
	}
}
