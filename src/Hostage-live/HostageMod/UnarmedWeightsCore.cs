using System;
using System.Globalization;

namespace HostageMod;

public static class UnarmedWeightsCore
{
	public enum Beh
	{
		Flee,
		Surrender,
		Stay,
		Charge
	}

	public struct W
	{
		public float Flee;

		public float Sur;

		public float Stay;

		public float Charge;

		public float Total;

		public float Pers;

		public float Num;
	}

	public static bool Enabled = true;

	public const int BaseFleeD = 40;

	public const int BaseSurD = 35;

	public const int BaseStayD = 20;

	public const int BaseChargeD = 3;

	public const int CowFleeD = 50;

	public const int CowSurD = 15;

	public const int CowStayD = 20;

	public const int StbFleeD = 20;

	public const int StbSurD = 25;

	public const int StbStayD = 30;

	public const int StbChargeD = 12;

	public const int NumbersPctD = 100;

	public const int PhaseStayD = 10;

	public const int PhaseSurD = 5;

	public const int PhaseSecD = 8;

	public static int BaseFlee = 40;

	public static int BaseSur = 35;

	public static int BaseStay = 20;

	public static int BaseCharge = 3;

	public static int CowFlee = 50;

	public static int CowSur = 15;

	public static int CowStay = 20;

	public static int StbFlee = 20;

	public static int StbSur = 25;

	public static int StbStay = 30;

	public static int StbCharge = 12;

	public static int NumbersPct = 100;

	public static int PhaseStay = 10;

	public static int PhaseSur = 5;

	public static int PhaseSec = 8;

	public const string Salt = "|unarmed-beh|";

	public static bool SingleDecision = true;

	public const int StayPressureMD = 2;

	public const int HurtPctD = 90;

	public static int StayPressureM = 2;

	public static int HurtPct = 90;

	public static int TestRoll = -1;

	public const int MaxPhase = 3;

	public static int ClampPressureM(int v)
	{
		if (v >= 0)
		{
			if (v <= 20)
			{
				return v;
			}
			return 20;
		}
		return 0;
	}

	public static int ClampHurtPct(int v)
	{
		if (v >= 20)
		{
			if (v <= 100)
			{
				return v;
			}
			return 100;
		}
		return 20;
	}

	public static bool RefusalHolds(Beh b, float gunM, float hurt)
	{
		if (SingleDecision && b != 0 && !Pressed(gunM))
		{
			return !Hit(hurt);
		}
		return false;
	}

	public static bool Pressed(float gunM)
	{
		if (gunM >= 0f)
		{
			return gunM < (float)ClampPressureM(StayPressureM);
		}
		return false;
	}

	public static bool Hit(float hurt)
	{
		if (hurt >= 0f)
		{
			return hurt < (float)ClampHurtPct(HurtPct) / 100f;
		}
		return false;
	}

	public static string HoldLine(int ped, string kind, Beh b, float gunM)
	{
		return "[UNARMED] ped=" + ped + " " + kind + " refused your demand but the weighted roll said " + b.ToString().ToUpperInvariant() + " - that is the ONE decision: he does not bolt (gun " + gunM.ToString("0.0", CultureInfo.InvariantCulture) + " m, not hit, not pressed); kill switch [UnarmedWeights] SingleDecision=false";
	}

	public static string BoltWhy(Beh b, float gunM, float hurt)
	{
		if (b != 0)
		{
			if (!Hit(hurt))
			{
				if (!Pressed(gunM))
				{
					return "weighted roll";
				}
				return "weighted " + b.ToString().ToUpperInvariant() + " no longer holds: gun on him at " + gunM.ToString("0.0", CultureInfo.InvariantCulture) + " m";
			}
			return "weighted " + b.ToString().ToUpperInvariant() + " no longer holds: he is hit (" + (hurt * 100f).ToString("0", CultureInfo.InvariantCulture) + "% health)";
		}
		return "weighted roll said FLEE";
	}

	public static int ClampW(int v)
	{
		if (v >= 0)
		{
			if (v <= 100)
			{
				return v;
			}
			return 100;
		}
		return 0;
	}

	public static int ClampPct(int v)
	{
		if (v >= 0)
		{
			if (v <= 300)
			{
				return v;
			}
			return 300;
		}
		return 0;
	}

	public static int ClampPhaseSec(int v)
	{
		if (v >= 3)
		{
			if (v <= 30)
			{
				return v;
			}
			return 30;
		}
		return 3;
	}

	public static int Phase(int msSinceDecisionStart, int graceMs)
	{
		int t = msSinceDecisionStart - graceMs;
		if (t < 0)
		{
			return 0;
		}
		int p = t / (ClampPhaseSec(PhaseSec) * 1000);
		if (p <= 3)
		{
			return p;
		}
		return 3;
	}

	public static W Weights(string kind, bool brave, float numbers, int phase, bool chargeOk, int gritDiscount)
	{
		bool num = kind == "coward";
		bool stb = kind == "stubborn";
		float f = ClampW(BaseFlee);
		float s = ClampW(BaseSur);
		float y = ClampW(BaseStay);
		float c = ClampW(BaseCharge);
		float pf = 0f;
		float ps = 0f;
		float py = 0f;
		float pc = 0f;
		if (num)
		{
			pf = ClampW(CowFlee);
			ps = ClampW(CowSur);
			py = -ClampW(CowStay);
		}
		else if (stb)
		{
			pf = -ClampW(StbFlee);
			ps = -ClampW(StbSur);
			py = ClampW(StbStay);
			pc = ClampW(StbCharge);
		}
		else if (brave)
		{
			pf = (float)(-ClampW(StbFlee)) / 2f;
			ps = (float)(-ClampW(StbSur)) / 2f;
			py = (float)ClampW(StbStay) / 2f;
			pc = (float)ClampW(StbCharge) / 2f;
		}
		f += pf;
		s += ps;
		y += py;
		c += pc;
		float i = (float)ClampPct(NumbersPct) / 100f;
		float nf = 0f;
		float ns = 0f;
		float ny = 0f;
		float nc = 0f;
		if (numbers < 0f)
		{
			ny = 0f - (ns = (nf = (0f - numbers) * i));
		}
		else if (numbers > 0f)
		{
			float num2 = (ny = numbers * i);
			nc = num2 / 2f;
			ns = (0f - num2) / 2f;
		}
		f += nf;
		s += ns;
		y += ny;
		c += nc;
		float sh = (float)Math.Max(0, gritDiscount) / 4f;
		f += sh;
		s += sh;
		y -= sh;
		int ph = ((phase >= 0) ? ((phase > 3) ? 3 : phase) : 0);
		if (ph == 0)
		{
			y += (float)ClampW(PhaseStay);
		}
		else
		{
			y -= (float)(ClampW(PhaseStay) * ph);
			s += (float)(ClampW(PhaseSur) * ph);
		}
		if (num || !chargeOk)
		{
			c = 0f;
		}
		f = Math.Max(0f, f);
		s = Math.Max(0f, s);
		y = Math.Max(0f, y);
		c = Math.Max(0f, c);
		W w2 = default(W);
		w2.Flee = f;
		w2.Sur = s;
		w2.Stay = y;
		w2.Charge = c;
		W w = w2;
		w.Total = f + s + y + c;
		w.Pers = Math.Abs(pf) + Math.Abs(ps) + Math.Abs(py) + Math.Abs(pc);
		w.Num = Math.Abs(nf) + Math.Abs(ns) + Math.Abs(ny) + Math.Abs(nc);
		return w;
	}

	public static int Roll(string personalitySeed, int phase)
	{
		if (TestRoll < 0)
		{
			return PersonalityCore.Roll(UnarmedCore.Seed(personalitySeed, "|unarmed-beh|" + phase));
		}
		return Math.Min(99, TestRoll);
	}

	public static Beh Pick(W w, int roll)
	{
		if (w.Total <= 0f)
		{
			return Beh.Flee;
		}
		float x = ((float)((roll >= 0) ? (roll % 100) : 0) + 0.5f) / 100f * w.Total;
		if (x < w.Flee)
		{
			return Beh.Flee;
		}
		x -= w.Flee;
		if (x < w.Sur)
		{
			return Beh.Surrender;
		}
		x -= w.Sur;
		if (x < w.Stay)
		{
			return Beh.Stay;
		}
		if (!(w.Charge > 0f))
		{
			return Beh.Stay;
		}
		return Beh.Charge;
	}

	public static string Pct(float v, float total)
	{
		if (!(total <= 0f))
		{
			return (100f * v / total).ToString("0", CultureInfo.InvariantCulture);
		}
		return "0";
	}

	public static string Line(int ped, string kind, bool brave, int grit, float numbers, int mine, int his, int phase, W w, int roll, Beh b, string target)
	{
		return "[UNARMED-BEH] ped=" + ped + " " + kind + (brave ? "(brave)" : "") + " grit=" + grit + " personality=" + w.Pers.ToString("0", CultureInfo.InvariantCulture) + " numbers=" + numbers.ToString("+0.0;-0.0;0.0", CultureInfo.InvariantCulture) + " (" + ((mine < 0) ? "?" : mine.ToString(CultureInfo.InvariantCulture)) + " v " + ((his < 0) ? "?" : his.ToString(CultureInfo.InvariantCulture)) + ") phase=" + phase + " weights% flee " + Pct(w.Flee, w.Total) + " / surrender " + Pct(w.Sur, w.Total) + " / stay " + Pct(w.Stay, w.Total) + " / charge " + Pct(w.Charge, w.Total) + " roll=" + roll + " -> " + b.ToString().ToUpperInvariant() + ((target != null) ? (" (" + target + ")") : "");
	}
}
