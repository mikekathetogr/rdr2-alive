using System;
using System.Globalization;

namespace HostageMod;

public static class GiveUpGrit
{
	private static float BaseOf(MindIn s, bool nemKnown, out string why)
	{
		float b;
		if (nemKnown && s.Bravery >= 0)
		{
			b = GritRules.BraveBase + GritRules.BravePerPoint * (float)s.Bravery;
			why = "bravery " + s.Bravery;
		}
		else
		{
			b = (s.Temper ?? "").ToLowerInvariant() switch
			{
				"coward" => GritRules.CowardBase, 
				"loyal" => GritRules.LoyalBase, 
				"greedy" => GritRules.GreedyBase, 
				"drifter" => GritRules.DrifterBase, 
				"cold" => GritRules.ColdBase, 
				"proud" => GritRules.ProudBase, 
				"hothead" => GritRules.HotheadBase, 
				_ => GritRules.UnknownBase, 
			};
			why = "temper " + (string.IsNullOrEmpty(s.Temper) ? "n/a" : s.Temper);
		}
		if (nemKnown && s.Bravery >= 0 && string.Equals(s.Temper, "coward", StringComparison.OrdinalIgnoreCase))
		{
			b = Math.Min(b, GritRules.CowardBase + 10f);
		}
		return b;
	}

	public static bool Brave(MindIn s, bool nemKnown)
	{
		if (!nemKnown || s.Bravery < GritRules.BraveAdrenalineAt)
		{
			return string.Equals(s.Temper, "hothead", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static int Grit(MindIn s, MindRules r, GritIn g, bool nemKnown, out string parts)
	{
		if (s.SureSurrender)
		{
			parts = "from behind and close: 0";
			return 0;
		}
		if (nemKnown && GiveUpMind.Terrified(s, r))
		{
			parts = "terrified (fear " + s.Fear + "): 0";
			return 0;
		}
		bool coward = string.Equals(s.Temper, "coward", StringComparison.OrdinalIgnoreCase);
		bool unarmedGun = s.Unarmed && UnarmedCore.GritOn && !UnarmedMatesRule.NoDiscount(s);
		if (g != null && g.Adrenaline && !coward && Brave(s, nemKnown))
		{
			if (!unarmedGun)
			{
				parts = "brave (" + (nemKnown ? ("bravery " + s.Bravery) : "hothead") + ") on adrenaline: 100";
				return 100;
			}
			float capped = UnarmedCore.BraveGrit(unarmedUnderGun: true, 100f) + UnarmedCore.GritDelta(unarmedUnderGun: true);
			int gb = (int)Math.Round(Math.Max(0f, Math.Min(100f, capped)));
			parts = "brave (" + (nemKnown ? ("bravery " + s.Bravery) : "hothead") + ") on adrenaline: capped " + UnarmedCore.BraveGrit(unarmedUnderGun: true, 100f).ToString("0") + ", unarmed " + UnarmedCore.GritDelta(unarmedUnderGun: true).ToString("+0;-0;0") + " (fists vs a gun)";
			return gb;
		}
		string bw;
		float b = BaseOf(s, nemKnown, out bw);
		float cls = ((s.Cls == 3) ? GritRules.LawBonus : ((s.Cls == 2) ? GritRules.EnemyBonus : ((s.Cls == 1) ? GritRules.ArmedBonus : ((s.Cls == 0) ? GritRules.CivilianBonus : 0f))));
		float adr = ((g != null && g.Adrenaline) ? (GritRules.AdrenalineGrit * GritOddsCore.AdrenalineScale(g.AdrenalineFrac)) : 0f);
		float blood = ((g != null) ? (GritRules.BloodWeight * Math.Max(0f, Math.Min(100f, g.BloodLostPct))) : 0f);
		float shock = ((g != null) ? (GritRules.ShockWeight * (float)Math.Max(0, g.Shock - 1)) : 0f);
		string pn = g?.Pain ?? "";
		float pain = pn switch
		{
			"fight" => GritRules.PainFight, 
			"flee" => GritRules.PainFlee, 
			"beg" => GritRules.PainBeg, 
			_ => 0f, 
		};
		float hp = GritRules.HealthWeight * (1f - Math.Max(0f, Math.Min(1f, s.HealthFrac)));
		float fear = ((s.Fear >= 0) ? (GritRules.FearWeight * (float)s.Fear) : 0f);
		float odds = ((GiveUpMind.AlliesPointSatisfied(s, r) && !UnarmedMatesRule.AloneOff(s)) ? (0f - GritRules.AloneWeight) : (GritRules.AllyWeight * (float)Math.Min(3, UnarmedMatesRule.Friends(s))));
		int pp = GiveUpMind.PressurePoints(s, r);
		float press = GritRules.PressureWeight * (float)pp;
		float traitD = GritOddsCore.TraitPoints(s.Personality);
		float numD = GritOddsCore.NumbersPoints(s.OddsMine, s.OddsHis);
		float v = b + cls + adr - blood - shock - pain - hp - fear + odds - press + traitD + numD;
		float unarmedD = UnarmedCore.GritDelta(s.Unarmed && !UnarmedMatesRule.NoDiscount(s));
		v += unarmedD;
		int grit = (int)Math.Round(Math.Max(0f, Math.Min(100f, v)));
		parts = "base " + b.ToString("0") + " (" + bw + "), class " + cls.ToString("+0;-0;0") + ", adrenaline +" + adr.ToString("0") + ((g == null || !g.WoundsKnown) ? " (no Wounds data)" : ((!g.Adrenaline) ? (g.Hit ? " (worn off)" : " (calm)") : (g.Hit ? " (hit, still on it)" : " (in a fight)"))) + ", blood -" + blood.ToString("0") + ((g != null) ? (" (" + g.BloodLostPct.ToString("0") + "% lost)") : "") + ", shock -" + shock.ToString("0") + ((g != null) ? (" (class " + g.Shock + ")") : "") + ", pain -" + pain.ToString("0") + ((pn.Length > 0) ? (" (" + pn + ")") : "") + ", condition -" + hp.ToString("0") + " (" + s.HealthFrac.ToString("0.00") + "), fear -" + fear.ToString("0") + ", odds " + odds.ToString("+0;-0;0") + " (" + UnarmedMatesRule.Friends(s) + " friends" + (UnarmedMatesRule.AloneOff(s) ? (", " + s.UnarmedMates + " unarmed mates") : "") + "), pressure -" + press.ToString("0") + " (" + pp + " pts)" + ((unarmedD != 0f) ? (", unarmed " + unarmedD.ToString("+0;-0;0") + " (fists vs a gun)") : "") + (GritOddsCore.Enabled ? (", " + GritOddsCore.Parts(s.Personality, s.OddsMine, s.OddsHis, traitD, numD) + ((g != null && g.Adrenaline && GritOddsCore.AdrenalineFade) ? (", adrenaline fade x" + GritOddsCore.AdrenalineScale(g.AdrenalineFrac).ToString("0.00", CultureInfo.InvariantCulture)) : "")) : "");
		return grit;
	}

	public static bool IsCoward(MindIn s)
	{
		return string.Equals(s.Temper, "coward", StringComparison.OrdinalIgnoreCase);
	}

	public static int Threshold(MindIn s, bool nemKnown)
	{
		int pb = PersonalityCore.GritBonus(s);
		if (!GritRules.IsLayered)
		{
			return Math.Min(99, GritTune.Eff(GritRules.SurrenderGritThreshold) + pb);
		}
		if (IsCoward(s))
		{
			return Math.Min(99, GritTune.Eff(GritRules.CowardThreshold) + pb);
		}
		if (Brave(s, nemKnown))
		{
			return Math.Min(99, GritTune.Eff(GritRules.BraveThreshold) + pb);
		}
		return Math.Min(99, GritTune.Eff(GritRules.NormalThreshold) + pb);
	}

	public static string Personality(MindIn s, bool nemKnown)
	{
		if (!IsCoward(s))
		{
			if (!Brave(s, nemKnown))
			{
				return "normal";
			}
			return "brave";
		}
		return "coward";
	}

	public static float FadeFrac(int elapsedMs, float fadeSec)
	{
		float fade = Math.Max(1f, fadeSec) * 1000f;
		return Math.Max(0f, Math.Min(1f, 1f - (float)Math.Max(0, elapsedMs) / fade));
	}

	public static float AdrenalineBump(GritIn g)
	{
		float frac = ((g != null && g.AdrenalineFrac >= 0f) ? Math.Max(0f, Math.Min(1f, g.AdrenalineFrac)) : ((g != null && g.Adrenaline) ? 1f : 0f));
		return GritRules.AdrenalineGrit * frac;
	}

	public static bool FakeSurrender(MindIn s, bool nemKnown, bool armed, bool badlyHurt, bool clearShot, double roll)
	{
		if (!Brave(s, nemKnown) || !armed || badlyHurt || !clearShot)
		{
			return false;
		}
		return roll < (double)GritRules.FakeSurrenderChance;
	}

	public static int LayeredGrit(MindIn s, MindRules r, GritIn g, bool nemKnown, out string parts)
	{
		if (s.SureSurrender)
		{
			parts = "from behind and close: 0";
			return 0;
		}
		float b = GritRules.LayeredBase;
		float cls = ((s.Cls == 3) ? GritRules.LawBonus : ((s.Cls == 2) ? GritRules.EnemyBonus : ((s.Cls == 1) ? GritRules.ArmedBonus : ((s.Cls == 0) ? GritRules.CivilianBonus : 0f))));
		float adr = AdrenalineBump(g);
		float blood = ((g != null) ? (GritRules.BloodWeight * Math.Max(0f, Math.Min(100f, g.BloodLostPct))) : 0f);
		float shock = ((g != null) ? (GritRules.ShockWeight * (float)Math.Max(0, g.Shock - 1)) : 0f);
		string pn = g?.Pain ?? "";
		float pain = pn switch
		{
			"fight" => GritRules.PainFight, 
			"flee" => GritRules.PainFlee, 
			"beg" => GritRules.PainBeg, 
			_ => 0f, 
		};
		float hp = GritRules.HealthWeight * (1f - Math.Max(0f, Math.Min(1f, s.HealthFrac)));
		float fear = ((s.Fear >= 0) ? (GritRules.FearWeight * (float)s.Fear) : 0f);
		float odds = ((GiveUpMind.AlliesPointSatisfied(s, r) && !UnarmedMatesRule.AloneOff(s)) ? (0f - GritRules.AloneWeight) : (GritRules.AllyWeight * (float)Math.Min(3, UnarmedMatesRule.Friends(s))));
		int pp = GiveUpMind.PressurePoints(s, r);
		float press = GritRules.PressureWeight * (float)pp;
		float hitYou = (s.HitYou ? GritRules.HitYouGrit : 0f);
		float traitL = GritOddsCore.TraitPoints(s.Personality);
		float numL = GritOddsCore.NumbersPoints(s.OddsMine, s.OddsHis);
		float v = b + cls + adr - blood - shock - pain - hp - fear + odds - press + hitYou + traitL + numL;
		float unarmedD = UnarmedCore.GritDelta(s.Unarmed && !UnarmedMatesRule.NoDiscount(s));
		v += unarmedD;
		int grit = (int)Math.Round(Math.Max(0f, Math.Min(100f, v)));
		string who = Personality(s, nemKnown);
		int th = Threshold(s, nemKnown);
		string fade = ((g != null && g.AdrenalineFrac >= 0f) ? (" fade " + (g.AdrenalineFrac * 100f).ToString("0") + "%") : ((g != null && g.Adrenaline) ? " (full)" : " (none)"));
		parts = "layered " + who + " th " + th + ", base " + b.ToString("0") + " (shared, bravery only in the threshold), class " + cls.ToString("+0;-0;0") + ", adrenaline +" + adr.ToString("0") + fade + ((g == null || !g.WoundsKnown) ? " (no Wounds data)" : "") + ", blood -" + blood.ToString("0") + ((g != null) ? (" (" + g.BloodLostPct.ToString("0") + "% lost)") : "") + ", shock -" + shock.ToString("0") + ((g != null) ? (" (class " + g.Shock + ")") : "") + ", pain -" + pain.ToString("0") + ((pn.Length > 0) ? (" (" + pn + ")") : "") + ", condition -" + hp.ToString("0") + " (" + s.HealthFrac.ToString("0.00") + "), fear -" + fear.ToString("0") + ", odds " + odds.ToString("+0;-0;0") + " (" + UnarmedMatesRule.Friends(s) + " friends" + (UnarmedMatesRule.AloneOff(s) ? (", " + s.UnarmedMates + " unarmed mates") : "") + "), pressure -" + press.ToString("0") + " (" + pp + " pts)" + (s.HitYou ? (", he shot you +" + GritRules.HitYouGrit.ToString("0")) : "") + ((unarmedD != 0f) ? (", unarmed " + unarmedD.ToString("+0;-0;0") + " (fists vs a gun)") : "") + (GritOddsCore.Enabled ? (", " + GritOddsCore.Parts(s.Personality, s.OddsMine, s.OddsHis, traitL, numL)) : "");
		return grit;
	}

	public static bool GivesUp(MindIn s, MindRules r, GritIn g, bool nemKnown, out int grit, out string why)
	{
		if (GritRules.IsLayered)
		{
			grit = LayeredGrit(s, r, g, nemKnown, out var lp);
			int th = Threshold(s, nemKnown);
			if (s.SureSurrender)
			{
				why = lp;
				return true;
			}
			if (PersonalityCore.StubbornHolds(s))
			{
				why = "stubborn - holds out; grit " + grit + " (" + lp + ")";
				return false;
			}
			if (Grit0160.Holds(s, ref grit, out var gw))
			{
				why = gw + "; grit " + grit + " (" + lp + ")";
				return false;
			}
			if (s.WeaponInHand && r.ArmedRequirePressure && !GiveUpMind.SurroundHoldReady(s, r))
			{
				why = "gate: surround hold " + s.AimedMs + "/" + GiveUpMind.EffectiveAimMs(s.CrewNear, r) + " ms; grit " + grit + " (" + lp + ")";
				return false;
			}
			why = "grit " + grit + ((grit < th) ? " < " : " >= ") + th + " (" + lp + ")";
			return grit < th;
		}
		grit = Grit(s, r, g, nemKnown, out var parts);
		if (s.SureSurrender)
		{
			why = parts;
			return true;
		}
		if (PersonalityCore.StubbornHolds(s))
		{
			why = "stubborn - holds out; grit " + grit + " (" + parts + ")";
			return false;
		}
		if (Grit0160.Holds(s, ref grit, out var gw2))
		{
			why = gw2 + "; grit " + grit + " (" + parts + ")";
			return false;
		}
		if (s.WeaponInHand && r.ArmedRequirePressure && !GiveUpMind.HasEnoughPressure(s, r))
		{
			why = "gate: gun in hand, not enough pressure (" + GiveUpMind.PressurePoints(s, r) + "/" + GiveUpMind.RequiredPressure(s, r) + "); grit " + grit + " (" + parts + ")" + GateFacts0135.Halves(s, r);
			return false;
		}
		int thG = Threshold(s, nemKnown);
		why = "grit " + grit + ((grit < thG) ? " < " : " >= ") + thG + " (" + parts + ")";
		return grit < thG;
	}
}
