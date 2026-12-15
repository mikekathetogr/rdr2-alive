using System;

namespace OutfitMod;

internal static class GrabRules
{
	public static float GrabThreshold = 20f;

	public static float FreeGunBonus = 30f;

	public static float ThreatWeight = 25f;

	public static float ExposureWeight = 20f;

	public static float HealthWeight = 30f;

	public static float CowardPenalty = 20f;

	public static float DistWeight = 0.5f;

	public static float MaxDistM = 30f;

	public static float AloneBonus = 15f;

	public static float MateCoverBonus = 10f;

	public static float LosRangeM = 25f;

	public static float ExposureRadiusM = 3f;

	public static float EyesRadiusM = 10f;

	public static float BreakOffMargin = 10f;

	public static int RecheckMs = 1500;

	public static int ReclaimSeconds = 10;

	public static float Score(GrabIn g, out string parts)
	{
		if (g == null || g.Dist > MaxDistM)
		{
			parts = "out of reach (" + ((g == null) ? "?" : g.Dist.ToString("0")) + " m > " + MaxDistM.ToString("0") + ")";
			return float.NaN;
		}
		float free = (g.FreeGun ? FreeGunBonus : 0f);
		float threat = ThreatWeight * (float)Math.Max(0, g.Threats);
		float expo = ExposureWeight * (float)Math.Max(0, g.Exposure);
		float hp = HealthWeight * (1f - Math.Max(0f, Math.Min(1f, g.Health01)));
		float brave = 0f;
		if (string.Equals(g.Temper, "coward", StringComparison.OrdinalIgnoreCase))
		{
			brave += CowardPenalty;
		}
		if (g.Nerve >= 0 && g.Nerve < 40)
		{
			brave += CowardPenalty * 0.5f;
		}
		float dist = DistWeight * Math.Max(0f, g.Dist);
		float bonus = (g.TargetAlone ? AloneBonus : 0f) + (g.MateCover ? MateCoverBonus : 0f);
		float s = free - threat - expo - hp - brave - dist + bonus;
		parts = "free gun +" + free.ToString("0") + ", threat -" + threat.ToString("0") + " (" + g.Threats + " eyes on him), exposure -" + expo.ToString("0") + " (" + g.Exposure + " guns by the target), health -" + hp.ToString("0") + ", nerve -" + brave.ToString("0") + ", distance -" + dist.ToString("0") + " (" + g.Dist.ToString("0") + " m), bonus +" + bonus.ToString("0") + (g.TargetAlone ? " (target alone)" : "") + (g.MateCover ? " (covered by a mate)" : "");
		return s;
	}

	public static bool Grab(float score)
	{
		if (!float.IsNaN(score))
		{
			return score >= GrabThreshold;
		}
		return false;
	}

	public static bool KeepGoing(float score)
	{
		if (!float.IsNaN(score))
		{
			return score >= GrabThreshold - BreakOffMargin;
		}
		return false;
	}

	public static bool MayTie(bool tieOnlyAfterFight, bool fightOn, bool anyRiderInCombat)
	{
		if (tieOnlyAfterFight)
		{
			if (!fightOn)
			{
				return !anyRiderInCombat;
			}
			return false;
		}
		return true;
	}

	public static string ClaimAction(bool tieWhenIdle, bool coverWhenEnemySeen, bool enemySeen, bool fightOver)
	{
		if (fightOver)
		{
			return "tie";
		}
		if (!enemySeen)
		{
			if (!tieWhenIdle)
			{
				return "cover";
			}
			return "tie";
		}
		if (!coverWhenEnemySeen)
		{
			return "fight";
		}
		return "cover";
	}
}
