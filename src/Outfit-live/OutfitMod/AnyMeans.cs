namespace OutfitMod;

internal static class AnyMeans
{
	public static bool Option = true;

	public static bool IniOn = false;

	public static float MaxDistM = 80f;

	public const float GoBonus = 100f;

	public static bool IsOn(int prio)
	{
		return prio == 3;
	}

	public static string Action(bool on, bool coverEnabled, bool tieWhenIdle, bool coverWhenEnemySeen, bool enemySeen, bool fightOver)
	{
		if (!on)
		{
			return CoverFirst.Action(coverEnabled, tieWhenIdle, coverWhenEnemySeen, enemySeen, fightOver);
		}
		return "tie";
	}

	public static float Score(GrabIn g, bool on, out string parts)
	{
		if (!on)
		{
			return GrabRules.Score(g, out parts);
		}
		if (g == null || g.Dist > MaxDistM)
		{
			parts = "out of reach (" + ((g == null) ? "?" : g.Dist.ToString("0")) + " m > " + MaxDistM.ToString("0") + ")";
			return float.NaN;
		}
		int th = g.Threats;
		int ex = g.Exposure;
		g.Threats = 0;
		g.Exposure = 0;
		float maxDistM = GrabRules.MaxDistM;
		GrabRules.MaxDistM = MaxDistM;
		float s = GrabRules.Score(g, out var baseParts);
		GrabRules.MaxDistM = maxDistM;
		g.Threats = th;
		g.Exposure = ex;
		if (float.IsNaN(s))
		{
			parts = baseParts;
			return s;
		}
		s += 100f;
		parts = "any means +" + 100f.ToString("0") + " (enemies ignored), " + baseParts;
		return s;
	}

	public static bool KeepGoing(float score, bool on)
	{
		if (!on)
		{
			return GrabRules.KeepGoing(score);
		}
		return !float.IsNaN(score);
	}

	public static bool Hogtie(bool hogtieOnly, int prio)
	{
		if (!hogtieOnly)
		{
			return IsOn(prio);
		}
		return true;
	}
}
