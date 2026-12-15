using System;

namespace HostageMod;

internal static class AssessCore
{
	public enum Act
	{
		Cover,
		StepBack,
		Hold,
		Resume
	}

	public static bool Enabled = true;

	public static bool ArmedOutnumbered = true;

	public const int RatioDefault = 3;

	public static int Ratio = 3;

	public const int MinEnemies = 3;

	public const int MinMsDefault = 2000;

	public const int MaxMsDefault = 4000;

	public static int MinMs = 2000;

	public static int MaxMs = 4000;

	public const int CooldownMs = 60000;

	public const int TickMs = 500;

	public const int CoverCheckMs = 800;

	public const float CloseM = 6f;

	public const float FarM = 45f;

	public const float StepBackM = 3.5f;

	public const int MaxAtOnce = 3;

	public const int MaxPerScan = 3;

	public static int ClampRatio(int r)
	{
		if (r >= 2)
		{
			if (r <= 10)
			{
				return r;
			}
			return 10;
		}
		return 2;
	}

	public static int ClampSec(int s)
	{
		if (s >= 1)
		{
			if (s <= 8)
			{
				return s;
			}
			return 8;
		}
		return 1;
	}

	public static int ClampMs(int ms, int lo, int hi)
	{
		if (ms >= lo)
		{
			if (ms <= hi)
			{
				return ms;
			}
			return hi;
		}
		return lo;
	}

	public static bool Outnumbered(int enemies, int mine, int ratio)
	{
		if (mine < 1)
		{
			mine = 1;
		}
		if (enemies >= 3)
		{
			return enemies >= ClampRatio(ratio) * mine;
		}
		return false;
	}

	public static bool BadlyOutnumbered(int his, int mine, int ratio)
	{
		if (his < 1)
		{
			his = 1;
		}
		if (mine >= 3)
		{
			return mine >= ClampRatio(ratio) * his;
		}
		return false;
	}

	public static string FlipStartLine(int ped, int his, int mine, int ratio, int pauseMs, float dist)
	{
		return "[ASSESS] ped=" + ped + " ARMED and badly outnumbered: he " + his + " v " + mine + " yours (rule " + ratio + ":1, min " + 3 + "), " + dist.ToString("0") + " m from you: steps back and checks around " + ((float)pauseMs / 1000f).ToString("0.0") + " s, cover first, then the weighted choice (flee / give up / fight on)";
	}

	public static int PauseMs(int roll, int minMs, int maxMs)
	{
		if (maxMs < minMs)
		{
			maxMs = minMs;
		}
		if (roll < 0)
		{
			roll = 0;
		}
		if (roll > 99)
		{
			roll = 99;
		}
		return minMs + (int)((long)(maxMs - minMs) * (long)roll / 99);
	}

	public static string WhyNot(bool enabled, bool exists, bool human, bool dead, bool isPlayer, bool surrendered, bool heldOrSession, bool downed, bool mounted, bool armed, bool hostile, bool isEnemyClass, bool cooling, bool busy, float distToYou, float nearestFriend)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!exists || !human || dead || isPlayer)
		{
			return "not a live man";
		}
		if (surrendered || heldOrSession)
		{
			return "held / surrendered / under your aim";
		}
		if (downed)
		{
			return "down";
		}
		if (mounted)
		{
			return "mounted";
		}
		if (!armed)
		{
			return "unarmed";
		}
		if (!hostile)
		{
			return "not fighting you";
		}
		if (!isEnemyClass)
		{
			return "not an enemy";
		}
		if (cooling)
		{
			return "cooldown";
		}
		if (busy)
		{
			return "already assessing";
		}
		if (distToYou > 45f)
		{
			return "too far";
		}
		if (nearestFriend < 6f)
		{
			return "you / crew on top of him";
		}
		return null;
	}

	public static Act Next(int elapsedMs, int pauseMs, bool coverTried, bool coverTaken, bool stepped, bool hurtSince, bool friendClose, out string why)
	{
		why = null;
		if (hurtSince)
		{
			why = "hit while pausing";
			return Act.Resume;
		}
		if (friendClose)
		{
			why = "you / crew close";
			return Act.Resume;
		}
		if (elapsedMs >= Math.Min(pauseMs, MaxMs))
		{
			why = "time up";
			return Act.Resume;
		}
		if (!coverTried)
		{
			return Act.Cover;
		}
		if (coverTaken)
		{
			return Act.Hold;
		}
		if (!stepped && elapsedMs >= 800)
		{
			return Act.StepBack;
		}
		return Act.Hold;
	}

	public static void StepBackPoint(float ex, float ey, float tx, float ty, float meters, out float px, out float py)
	{
		float dx = ex - tx;
		float dy = ey - ty;
		float len = (float)Math.Sqrt(dx * dx + dy * dy);
		if (len < 0.01f)
		{
			dx = 1f;
			dy = 0f;
			len = 1f;
		}
		px = ex + dx / len * meters;
		py = ey + dy / len * meters;
	}

	public static string StartLine(int ped, int enemies, int mine, int ratio, int pauseMs, float dist)
	{
		return "[ASSESS] ped=" + ped + " outnumbered " + enemies + " v " + mine + " (rule " + ratio + ":1, min " + 3 + "), " + dist.ToString("0") + " m from you: steps back and checks around " + ((float)pauseMs / 1000f).ToString("0.0") + " s, cover first";
	}

	public static string EndLine(int ped, int elapsedMs, string how, string why)
	{
		return "[ASSESS] ped=" + ped + " done after " + elapsedMs + " ms (" + how + "; " + why + ") - back in the fight";
	}
}
