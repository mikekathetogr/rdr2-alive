using System;

namespace HostageMod;

public static class GiveUpMind
{
	public const int Civilian = 0;

	public const int Armed = 1;

	public const int Enemy = 2;

	public const int Lawman = 3;

	public const int Friendly = 4;

	public static int EffAnger(MindIn s)
	{
		return Math.Max(s.Anger, Math.Max(s.Hate, s.Grudge));
	}

	public static bool Terrified(MindIn s, MindRules r)
	{
		return s.Fear >= r.FearBreaksAt;
	}

	public static bool DrawsOnYou(MindIn s, MindRules r, bool nemKnown)
	{
		if (!nemKnown || s.Temper == "coward" || Terrified(s, r))
		{
			return false;
		}
		if (EffAnger(s) < r.AngerDrawAt)
		{
			return s.Bravery >= r.BraveryDrawAt;
		}
		return true;
	}

	public static int RequiredPressure(MindIn s, MindRules r)
	{
		int need = ((s.Cls == 3) ? r.LawMinPressure : ((s.Cls == 2) ? r.EnemyMinPressure : ((s.Cls != 1) ? r.ArmedMinPressure : r.ArmedClassMinPressure)));
		return PersonalityCore.RequiredFor(s, need);
	}

	public static int HealthyAllyCount(MindIn s)
	{
		if (s.HealthyAllies < 0)
		{
			return Math.Max(0, s.Allies);
		}
		return s.HealthyAllies;
	}

	public static bool AlliesPointSatisfied(MindIn s, MindRules r)
	{
		if (s.Allies <= 0)
		{
			return true;
		}
		if (!r.SurroundPressure || !r.AlliesOutnumberedIgnored)
		{
			return false;
		}
		int healthy = HealthyAllyCount(s);
		if (healthy <= 0)
		{
			return true;
		}
		if (r.OutnumberRatio <= 0)
		{
			return false;
		}
		return s.CrewNear >= r.OutnumberRatio * healthy;
	}

	public static bool IsOutnumbered(MindIn s, MindRules r)
	{
		if (!r.SurroundPressure || r.OutnumberRatio <= 0)
		{
			return false;
		}
		int side = 1 + Math.Max(0, s.Allies);
		return s.CrewNear >= r.OutnumberRatio * side;
	}

	public static int SurroundPoints(int crewNear, MindRules r)
	{
		if (!r.SurroundPressure)
		{
			return 0;
		}
		if (crewNear >= r.SurroundFull)
		{
			return 3;
		}
		if (crewNear >= r.SurroundMid)
		{
			return 2;
		}
		if (crewNear >= r.SurroundNear)
		{
			return 1;
		}
		return 0;
	}

	public static int EffectiveAimMs(int crewNear, MindRules r)
	{
		if (!r.SurroundPressure)
		{
			return r.ArmedMinAimMs;
		}
		if (crewNear >= r.SurroundFull)
		{
			return r.SurroundAimFullMs;
		}
		if (crewNear >= r.SurroundMid)
		{
			return r.SurroundAimMidMs;
		}
		if (crewNear >= r.SurroundNear)
		{
			return r.SurroundAimNearMs;
		}
		return r.ArmedMinAimMs;
	}

	public static bool FearPointSatisfied(MindIn s, MindRules r)
	{
		if (s.Fear >= r.FearPressureAt)
		{
			return true;
		}
		if (r.SurroundPressure && r.SurroundFearSkipAt > 0)
		{
			return s.CrewNear >= r.SurroundFearSkipAt;
		}
		return false;
	}

	public static string PressureFacts(MindIn s, MindRules r)
	{
		int pp = PressurePoints(s, r);
		int need = RequiredPressure(s, r);
		int healthy = HealthyAllyCount(s);
		string t = "pressure " + pp + "/" + need + ", crew " + s.CrewNear + " within " + r.SurroundRangeM.ToString("0") + " m, allies " + s.Allies + " (" + healthy + " healthy), ratio " + s.CrewNear + ":" + healthy;
		if (!r.SurroundPressure)
		{
			return t + " (SurroundPressure off)";
		}
		t = t + ", surround +" + SurroundPoints(s.CrewNear, r);
		if (IsOutnumbered(s, r))
		{
			t += ", outnumbered +3";
		}
		t = t + ", allies point " + ((!AlliesPointSatisfied(s, r)) ? "blocked" : ((s.Allies <= 0) ? "alone" : "outnumbered"));
		t = t + ", aim need " + EffectiveAimMs(s.CrewNear, r) + " ms";
		if (FearPointSatisfied(s, r) && s.Fear < r.FearPressureAt)
		{
			t += ", fear skip";
		}
		return t;
	}

	public static int PressurePoints(MindIn s, MindRules r)
	{
		int i = 0;
		if (s.Dist <= r.CloseDistance)
		{
			i++;
		}
		if (s.HealthFrac <= r.ArmedPressureHealth)
		{
			i++;
		}
		if (s.FreshKill)
		{
			i++;
		}
		if (AlliesPointSatisfied(s, r))
		{
			i++;
		}
		if (s.HeadAim)
		{
			i++;
		}
		if (s.AimedMs >= EffectiveAimMs(s.CrewNear, r))
		{
			i++;
		}
		if (FearPointSatisfied(s, r))
		{
			i++;
		}
		if (r.SurroundPressure)
		{
			i += SurroundPoints(s.CrewNear, r);
			if (IsOutnumbered(s, r))
			{
				i += 3;
			}
		}
		return i;
	}

	public static int LegacyPressurePoints(MindIn s, MindRules r)
	{
		int i = 0;
		if (s.Dist <= r.CloseDistance)
		{
			i++;
		}
		if (s.HealthFrac <= r.ArmedPressureHealth)
		{
			i++;
		}
		if (s.FreshKill)
		{
			i++;
		}
		if (s.Allies <= 0)
		{
			i++;
		}
		if (s.HeadAim)
		{
			i++;
		}
		if (s.AimedMs >= r.ArmedMinAimMs)
		{
			i++;
		}
		if (s.Fear >= r.FearPressureAt)
		{
			i++;
		}
		return i;
	}

	public static bool SurroundHoldReady(MindIn s, MindRules r)
	{
		if (!r.SurroundPressure)
		{
			return true;
		}
		if (LegacyPressurePoints(s, r) >= RequiredPressure(s, r))
		{
			return true;
		}
		return s.AimedMs >= EffectiveAimMs(s.CrewNear, r);
	}

	public static bool HasEnoughPressure(MindIn s, MindRules r)
	{
		if (s.SureSurrender)
		{
			return true;
		}
		if (!r.ArmedRequirePressure || !s.WeaponInHand)
		{
			return true;
		}
		if (PressurePoints(s, r) < RequiredPressure(s, r))
		{
			return false;
		}
		return SurroundHoldReady(s, r);
	}

	public static bool IntimidationAllowed(MindIn s, MindRules r)
	{
		if (s.SureSurrender)
		{
			return true;
		}
		if (PersonalityCore.StubbornHolds(s))
		{
			return false;
		}
		if (s.WeaponInHand && r.ArmedRequirePressure && !HasEnoughPressure(s, r))
		{
			return false;
		}
		if (s.Cls == 3)
		{
			if (!(s.HealthFrac < r.LawWoundedHealth))
			{
				return AlliesPointSatisfied(s, r);
			}
			return true;
		}
		if (s.Cls == 2)
		{
			if (!(s.HealthFrac < r.EnemyWoundedHealth) && !s.HeadAim && !s.FreshKill)
			{
				return AlliesPointSatisfied(s, r);
			}
			return true;
		}
		return true;
	}

	public static bool RefuseCondition(MindIn s, MindRules r, bool nemKnown)
	{
		if (s.SureSurrender)
		{
			return false;
		}
		if (s.WeaponInHand && r.ArmedRefuseEnabled && s.HealthFrac >= r.RefuseHealth && !HasEnoughPressure(s, r))
		{
			return true;
		}
		if (s.Cls == 0)
		{
			return false;
		}
		if ((s.Cls == 2 || s.Cls == 3) && !IntimidationAllowed(s, r))
		{
			return true;
		}
		if (s.Temper == "coward" || Terrified(s, r))
		{
			return false;
		}
		bool healthy = s.HealthFrac >= r.RefuseHealth;
		if (healthy && !s.HeadAim && !s.FreshKill && s.Allies >= r.RefuseAllies && !AlliesPointSatisfied(s, r))
		{
			return true;
		}
		if (s.Temper == "hothead" && healthy && !s.HeadAim)
		{
			return true;
		}
		if (healthy && !s.HeadAim && DrawsOnYou(s, r, nemKnown))
		{
			return true;
		}
		return false;
	}

	public static bool WouldGiveUp(MindIn s, MindRules r, bool nemKnown)
	{
		if (IntimidationAllowed(s, r))
		{
			return !RefuseCondition(s, r, nemKnown);
		}
		return false;
	}
}
