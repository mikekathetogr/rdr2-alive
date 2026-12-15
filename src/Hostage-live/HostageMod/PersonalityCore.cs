using System;
using System.Globalization;

namespace HostageMod;

public static class PersonalityCore
{
	public enum FleeAct
	{
		Keep,
		Reissue,
		End
	}

	public static bool Enabled = true;

	public const int CowardPctDefault = 12;

	public const int StubbornPctDefault = 8;

	public static int CowardPct = 12;

	public static int StubbornPct = 8;

	public const float StubbornHurtBelowDefault = 0.5f;

	public const float CowardHurtBelowDefault = 0.7f;

	public static float StubbornHurtBelow = 0.5f;

	public static float CowardHurtBelow = 0.7f;

	public const int CowardGritBonusDefault = 10;

	public static int CowardGritBonus = 10;

	public const int CowardRatioDefault = 2;

	public static int CowardRatio = 2;

	public const int CowardFleeSecDefault = 20;

	public static int CowardFleeSec = 20;

	public const string Salt = "H0110-personality";

	public const string Coward = "coward";

	public const string Stubborn = "stubborn";

	public const string Normal = "normal";

	public static string TestForce = "";

	private static int _cycle;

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

	public static int ClampPct(int p)
	{
		if (p >= 0)
		{
			if (p <= 30)
			{
				return p;
			}
			return 30;
		}
		return 0;
	}

	public static int ClampSec(int s)
	{
		if (s >= 5)
		{
			if (s <= 60)
			{
				return s;
			}
			return 60;
		}
		return 5;
	}

	public static int ClampBonus(int b)
	{
		if (b >= 0)
		{
			if (b <= 30)
			{
				return b;
			}
			return 30;
		}
		return 0;
	}

	public static string SeedText(string nemesisName, uint model, float x, float y)
	{
		if (!string.IsNullOrEmpty(nemesisName))
		{
			return "H0110-personality|nem|" + nemesisName;
		}
		return "H0110-personality|m" + model.ToString(CultureInfo.InvariantCulture) + "|" + ((int)Math.Floor(x / 10f)).ToString(CultureInfo.InvariantCulture) + "|" + ((int)Math.Floor(y / 10f)).ToString(CultureInfo.InvariantCulture);
	}

	public static int Roll(string seed)
	{
		uint h = 2166136261u;
		string text = seed ?? "";
		foreach (char c in text)
		{
			h ^= (byte)(c & 0xFFu);
			h *= 16777619;
			h ^= (byte)((uint)((int)c >> 8) & 0xFFu);
			h *= 16777619;
		}
		return (int)(h % 100);
	}

	public static string Kind(int roll, int cowardPct, int stubbornPct)
	{
		cowardPct = ClampPct(cowardPct);
		stubbornPct = ClampPct(stubbornPct);
		if (roll < cowardPct)
		{
			return "coward";
		}
		if (roll >= 100 - stubbornPct)
		{
			return "stubborn";
		}
		return "normal";
	}

	public static string Forced()
	{
		string f = (TestForce ?? "").Trim().ToLowerInvariant();
		switch (f)
		{
		case "coward":
		case "stubborn":
		case "normal":
			return f;
		case "cycle":
		{
			string result = (new string[3] { "coward", "stubborn", "normal" })[_cycle % 3];
			_cycle++;
			return result;
		}
		default:
			return null;
		}
	}

	public static void ResetCycle()
	{
		_cycle = 0;
	}

	public static string WhyNot(bool enabled, bool exists, bool human, bool dead, bool isPlayer, bool isCrew, bool lawman, bool friendly, bool story, bool held, bool surrendered, bool downed, bool hostile, bool armed)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!exists || !human || dead || isPlayer)
		{
			return "not a live man";
		}
		if (isCrew)
		{
			return "crew";
		}
		if (lawman)
		{
			return "lawman";
		}
		if (friendly)
		{
			return "friendly";
		}
		if (story)
		{
			return "story character";
		}
		if (held || surrendered)
		{
			return "held / surrendered";
		}
		if (downed)
		{
			return "down";
		}
		if (!hostile)
		{
			return "not fighting you";
		}
		if (!armed)
		{
			return "unarmed / civilian";
		}
		return null;
	}

	public static bool StubbornHolds(MindIn s)
	{
		if (Enabled && s != null && s.Personality == "stubborn" && !s.SureSurrender)
		{
			return s.HealthFrac >= StubbornHurtBelow;
		}
		return false;
	}

	public static bool IsCoward(MindIn s)
	{
		if (Enabled && s != null)
		{
			return s.Personality == "coward";
		}
		return false;
	}

	public static int GritBonus(MindIn s)
	{
		if (!IsCoward(s))
		{
			return 0;
		}
		return CowardGritBonus;
	}

	public static int RequiredFor(MindIn s, int required)
	{
		if (!IsCoward(s))
		{
			return required;
		}
		return Math.Min(required, 1);
	}

	public static bool OutnumberedBy(int yourSide, int hisSide, int ratio)
	{
		if (hisSide >= 1)
		{
			return yourSide >= ClampRatio(ratio) * hisSide;
		}
		return false;
	}

	public static bool CowardRuns(bool outnumbered, float healthFrac)
	{
		if (!outnumbered)
		{
			return healthFrac < CowardHurtBelow;
		}
		return true;
	}

	public static FleeAct FleeNext(int elapsedMs, int fleeMs, bool stillFleeing, int reissues, int maxReissues, bool hitSince, bool cancelOnHit, float nearestThreatM, float cancelNearM, out string why)
	{
		why = null;
		if (elapsedMs >= fleeMs)
		{
			why = "time up";
			return FleeAct.End;
		}
		if (cancelOnHit && hitSince)
		{
			why = "hit";
			return FleeAct.End;
		}
		if (cancelNearM > 0f && nearestThreatM >= 0f && nearestThreatM < cancelNearM)
		{
			why = "you / crew within " + cancelNearM.ToString("0") + " m";
			return FleeAct.End;
		}
		if (!stillFleeing && reissues < maxReissues && elapsedMs >= 1500)
		{
			return FleeAct.Reissue;
		}
		return FleeAct.Keep;
	}

	public static string RollLine(int ped, int roll, string kind, string seed, bool forced)
	{
		return "[PERSONALITY] ped=" + ped + " roll=" + roll + " -> " + kind + (forced ? " (TESTBENCH forced)" : "") + " (seed " + seed + "; coward < " + ClampPct(CowardPct) + ", stubborn >= " + (100 - ClampPct(StubbornPct)) + ")";
	}

	public static string StubbornLine(int ped)
	{
		return "[PERSONALITY] ped=" + ped + " stubborn - holds out";
	}
}
