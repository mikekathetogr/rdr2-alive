using System;
using System.Globalization;

namespace WoundsMod;

public static class FistDaze
{
	public const float LegacyBodyWeight = 0.25f;

	private static float Clamp(float v, float lo, float hi)
	{
		if (!(v < lo))
		{
			if (!(v > hi))
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	private static string F2(float v)
	{
		return v.ToString("0.00", CultureInfo.InvariantCulture);
	}

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string StageName(int stage)
	{
		return stage switch
		{
			1 => "light", 
			2 => "dizzy", 
			3 => "heavy", 
			4 => "KO", 
			_ => "none", 
		};
	}

	public static float Force(FistRules r, float damage)
	{
		return Clamp(damage / Math.Max(1f, r.RefDamage), 0.1f, 1f);
	}

	public static float Accuracy(FistRules r, bool known, float distM)
	{
		float num = Clamp(r.GlancingAccuracy, 0.05f, 1f);
		if (!known)
		{
			return Clamp(r.NoGeometryAccuracy, num, 1f);
		}
		if (distM <= r.CleanRadiusM)
		{
			return 1f;
		}
		float num2 = Math.Max(0.01f, r.GlanceRadiusM - r.CleanRadiusM);
		return Clamp(1f - (1f - num) * (distM - r.CleanRadiusM) / num2, num, 1f);
	}

	public static bool IsUppercut(FistRules r, FistHit h, out string why)
	{
		why = null;
		if (!r.UpperEnabled)
		{
			why = "uppercut detection off";
			return false;
		}
		if (!h.HeadOrNeckBone)
		{
			why = "not a head hit";
			return false;
		}
		if (!h.FistKnown)
		{
			why = "hand unreadable";
			return false;
		}
		if (!h.UpperKnown)
		{
			why = "climb unreadable";
			return false;
		}
		float num = ((h.UpperPathM > 0.001f) ? (h.UpperRiseM / h.UpperPathM) : 0f);
		string text = "rise " + F2(h.UpperRiseM) + " m, " + (int)Math.Round(num * 100f) + "% straight up, fist " + F2(h.FistDistM) + " m dz " + F2(h.FistDz) + " front " + F2(h.FrontCos);
		if (h.UpperRiseM < r.UpperMinRiseM)
		{
			why = text + " -> hand did not climb enough (< " + F2(r.UpperMinRiseM) + " m)";
			return false;
		}
		if (num < r.UpperMinUpShare)
		{
			why = text + " -> path too flat (< " + (int)Math.Round(r.UpperMinUpShare * 100f) + "% up)";
			return false;
		}
		if (h.FrontCos < r.UpperFrontCos)
		{
			why = text + " -> not from the front";
			return false;
		}
		if (h.FistDistM > r.UpperMaxDistM)
		{
			why = text + " -> fist too far from his head";
			return false;
		}
		if (h.FistDz < r.UpperDzMin || h.FistDz > r.UpperDzMax)
		{
			why = text + " -> fist height outside the chin band";
			return false;
		}
		why = text + " -> UPPERCUT";
		return true;
	}

	public static float UpperChance(FistRules r, float f, float a)
	{
		if (!r.UpperKoEnabled)
		{
			return 0f;
		}
		float val = r.UpperBaseChance + r.UpperPerF * Clamp(f, 0f, 1f) * Clamp(a, 0f, 1f);
		return Math.Min(Clamp(r.UpperMaxChance, 0f, 1f), Math.Max(0f, val));
	}

	public static FistZone Zone(FistRules r, FistHit h)
	{
		if (h.HeadOrNeckBone)
		{
			if (IsUppercut(r, h, out var _))
			{
				return FistZone.Uppercut;
			}
			if (h.FistKnown && h.FistDz >= r.ChinZMin && h.FistDz <= r.ChinZMax && h.FistDistM <= r.ChinMaxDistM && h.FrontCos >= r.ChinFrontCos)
			{
				return FistZone.Chin;
			}
			if (r.Placement && h.FistKnown && Math.Abs(h.FrontCos) <= r.TempleSideCos)
			{
				return FistZone.Temple;
			}
			return FistZone.Head;
		}
		if (!h.Limb)
		{
			if (r.Placement && h.BodyKnown && h.FistKnown && h.FistDistM <= r.BodyMaxDistM)
			{
				if (h.FrontCos >= 0.5f && Math.Abs(h.BodyLat) <= r.PlexusLatM && h.BodyDz >= r.PlexusDzMin && h.BodyDz <= r.PlexusDzMax)
				{
					return FistZone.Plexus;
				}
				if (h.FrontCos >= -0.3f && h.BodyLat >= r.LiverLatMin && h.BodyLat <= r.LiverLatMax && h.BodyDz >= r.LiverDzMin && h.BodyDz <= r.LiverDzMax)
				{
					return FistZone.Liver;
				}
			}
			return FistZone.Body;
		}
		return FistZone.Limb;
	}

	public static float ZoneMult(FistRules r, FistZone z)
	{
		return z switch
		{
			FistZone.Uppercut => r.UpperZoneMult, 
			FistZone.Chin => r.ZoneMultChin, 
			FistZone.Liver => r.ZoneMultLiver, 
			FistZone.Plexus => r.ZoneMultPlexus, 
			FistZone.Temple => r.ZoneMultTemple, 
			FistZone.Head => r.ZoneMultHead, 
			FistZone.Limb => r.ZoneMultLimb, 
			_ => r.ZoneMultBody, 
		};
	}

	public static float Quality(FistRules r, float f, float a, FistZone z)
	{
		float num = Clamp(r.WeightForce, 0f, 1f);
		float num2 = Clamp(r.WeightAccuracy, 0f, 1f);
		float num3 = num + num2;
		return Clamp(((num3 <= 0f) ? ((f + a) * 0.5f) : ((num * f + num2 * a) / num3)) * ZoneMult(r, z), 0f, Math.Max(0.1f, r.QMax));
	}

	public static float RollToughness(FistRules r, double roll01)
	{
		float num = Clamp(r.ToughnessJitter, 0f, 0.5f);
		float num2 = (float)Math.Max(0.0, Math.Min(1.0, roll01));
		return 1f - num + 2f * num * num2;
	}

	public static int StageOf(FistRules r, float daze)
	{
		if (daze >= r.StageKO)
		{
			return 4;
		}
		if (daze >= r.StageHeavy)
		{
			return 3;
		}
		if (daze >= r.StageDizzy)
		{
			return 2;
		}
		if (daze >= r.StageLight)
		{
			return 1;
		}
		return 0;
	}

	public static float ChinChance(FistRules r, float q)
	{
		if (q < r.ChinMinQ)
		{
			return 0f;
		}
		return Math.Min(Clamp(r.ChinMaxChance, 0f, 1f), r.ChinBaseChance + r.ChinPerQ * (q - r.ChinMinQ));
	}

	public static void Decay(FistRules r, FistState st, int nowMs)
	{
		if (st.LastHitMs != 0)
		{
			float num = (float)(nowMs - st.LastHitMs) / 1000f;
			if (!(num <= r.DazeRecoverDelaySec))
			{
				st.Daze = Math.Max(0f, st.Daze - (num - r.DazeRecoverDelaySec) * r.DazeDecayPerSec);
				st.LastHitMs = nowMs - (int)(r.DazeRecoverDelaySec * 1000f);
				st.Stage = Math.Min(3, StageOf(r, st.Daze));
			}
		}
	}

	private static int FxFor(FistRules r, FistState st, int stage, int nowMs)
	{
		if (!r.StaggerFx || stage < 1 || stage > 3)
		{
			return 0;
		}
		if (st.FxStage > stage)
		{
			st.FxStage = stage;
		}
		int num = stage switch
		{
			2 => r.DizzyGapMs, 
			1 => r.StaggerGapMs, 
			_ => r.HeavyGapMs, 
		};
		if (stage <= st.FxStage && nowMs - st.LastFxMs < num)
		{
			return 0;
		}
		st.FxStage = stage;
		st.LastFxMs = nowMs;
		return stage switch
		{
			2 => r.DizzyMs, 
			1 => r.StaggerMs, 
			_ => r.HeavyMs, 
		};
	}

	public static FistOutcome Apply(FistRules r, FistState st, FistHit h, int nowMs, double rollToughness, double rollKo)
	{
		FistOutcome result = default(FistOutcome);
		if (st.Toughness <= 0f)
		{
			st.Toughness = RollToughness(r, rollToughness);
		}
		Decay(r, st, nowMs);
		st.LastHitMs = ((nowMs == 0) ? 1 : nowMs);
		result.Zone = Zone(r, h);
		result.F = Force(r, h.Damage);
		result.A = ((result.Zone == FistZone.Chin || result.Zone == FistZone.Head || result.Zone == FistZone.Uppercut || result.Zone == FistZone.Temple) ? Accuracy(r, h.FistKnown, h.FistDistM) : ((result.Zone == FistZone.Liver || result.Zone == FistZone.Plexus) ? Clamp(r.LiverAccuracy, 0.05f, 1f) : Clamp(r.NoGeometryAccuracy, 0.05f, 1f)));
		result.Q = Quality(r, result.F, result.A, result.Zone);
		float num = ((result.Zone == FistZone.Chin && r.ChinDazeAsHead) ? Quality(r, result.F, result.A, FistZone.Head) : result.Q) * r.DazePerQ;
		if (result.Zone == FistZone.Uppercut)
		{
			num = Quality(r, result.F, result.A, FistZone.Head) * r.DazePerQ * Math.Max(0f, r.UpperDazeMult);
		}
		if (result.Zone == FistZone.Body)
		{
			num = Math.Min(num * r.BodyDazeFactor, r.BodyMaxDazePerHit);
		}
		else if (result.Zone == FistZone.Limb)
		{
			num *= r.LimbDazeFactor;
		}
		if (r.Placement && h.Adrenaline && (result.Zone == FistZone.Body || result.Zone == FistZone.Limb))
		{
			num *= Clamp(r.AdrenalineBodyFactor, 0f, 1f);
		}
		result.Add = num / Math.Max(0.1f, st.Toughness);
		st.Daze += result.Add;
		if (result.Zone == FistZone.Chin && r.ChinKoEnabled)
		{
			result.ChinChance = ChinChance(r, result.Q);
			if (result.ChinChance > 0f && rollKo < (double)result.ChinChance)
			{
				result.ChinKo = true;
				result.Ko = true;
			}
		}
		if (result.Zone == FistZone.Uppercut)
		{
			result.ChinChance = UpperChance(r, result.F, result.A);
			if (result.ChinChance > 0f && rollKo < (double)result.ChinChance)
			{
				result.UpperKo = true;
				result.Ko = true;
			}
		}
		if (result.Zone == FistZone.Temple)
		{
			result.ChinChance = Math.Min(Clamp(r.TempleMax, 0f, 1f), Math.Max(0f, r.TempleBase + r.TemplePerQ * result.Q));
			if (rollKo < (double)result.ChinChance)
			{
				result.ChinKo = true;
				result.Ko = true;
			}
		}
		if (result.Zone == FistZone.Liver)
		{
			result.ChinChance = Math.Min(Clamp(r.LiverFoldMax, 0f, 1f), Math.Max(0f, r.LiverFoldBase + r.LiverFoldPerQ * result.Q));
			result.Fold = rollKo < (double)result.ChinChance;
		}
		if (result.Zone == FistZone.Plexus)
		{
			result.ChinChance = Math.Min(Clamp(r.PlexusWindMax, 0f, 1f), Math.Max(0f, r.PlexusWindBase + r.PlexusWindPerQ * result.Q));
			result.Winded = rollKo < (double)result.ChinChance;
		}
		if (!result.Ko && st.Daze >= r.StageKO)
		{
			result.Ko = true;
		}
		result.Stage = (result.Ko ? 4 : StageOf(r, st.Daze));
		st.Stage = result.Stage;
		if (!result.Ko)
		{
			result.FxMs = FxFor(r, st, result.Stage, nowMs);
			if (result.Fold)
			{
				result.FxMs = Math.Max(result.FxMs, r.LiverFoldMs);
				if (result.Stage < 3) { result.Stage = 3; st.Stage = 3; }
			}
			else if (result.Winded)
			{
				result.FxMs = Math.Max(result.FxMs, r.PlexusWindMs);
			}
		}
		result.Daze = st.Daze;
		result.Describe = "zone=" + result.Zone.ToString() + " F=" + F2(result.F) + "(dmg " + F1(h.Damage) + ") A=" + F2(result.A) + ((h.FistKnown && (result.Zone == FistZone.Head || result.Zone == FistZone.Chin || result.Zone == FistZone.Uppercut)) ? ("(fist " + F2(h.FistDistM) + " m dz " + F2(h.FistDz) + " front " + F2(h.FrontCos) + ")") : ((result.Zone == FistZone.Head || result.Zone == FistZone.Chin || result.Zone == FistZone.Uppercut) ? "(hand unreadable)" : "(n/a)")) + " Q=" + F2(result.Q) + " daze=+" + F1(result.Add) + " -> " + F1(result.Daze) + " stage=" + StageName(result.Stage) + ((result.ChinChance > 0f) ? (((result.Zone == FistZone.Uppercut) ? " uppercut chance=" : ((result.Zone == FistZone.Liver) ? " fold chance=" : ((result.Zone == FistZone.Plexus) ? " wind chance=" : ((result.Zone == FistZone.Temple) ? " temple KO chance=" : " chin chance=")))) + F2(result.ChinChance) + " roll=" + F2((float)rollKo) + ((result.ChinKo || result.UpperKo || result.Fold || result.Winded) ? " -> YES" : " -> no")) : "") + ((result.FxMs > 0) ? (" fx " + result.FxMs + "ms") : "") + (h.BodyKnown ? (" body lat " + F2(h.BodyLat) + " dz " + F2(h.BodyDz)) : "") + (h.Adrenaline ? " adrenaline" : "") + (result.Fold ? " -> LIVER FOLD" : "") + (result.Winded ? " -> WINDED" : "");
		return result;
	}

	public static bool LegacyKo(int headBlows, int bodyBlows, int need)
	{
		return (float)headBlows + (float)bodyBlows * 0.25f >= (float)Math.Max(1, need);
	}

	public static void Wake(FistRules r, FistState st, int nowMs)
	{
		st.Daze = Math.Min(Math.Max(0f, r.KoWakeDaze), r.StageKO - 1f);
		st.Stage = StageOf(r, st.Daze);
		st.FxStage = st.Stage;
		st.LastHitMs = ((nowMs == 0) ? 1 : nowMs);
	}
}
