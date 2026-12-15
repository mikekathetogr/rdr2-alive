using System;
using System.Globalization;

namespace HostageMod;

public static class UnarmedCore
{
	public enum Act
	{
		Run,
		Fight
	}

	public static bool Enabled = true;

	public static bool GritPart = true;

	public static bool RefusePart = true;

	public static bool ScanPart = true;

	public static bool IncludeNemesis = true;

	public const int GritDiscountDefault = 20;

	public const int BraveCapDefault = 60;

	public const int ChargeChanceDefault = 12;

	public const int BraveThresholdDefault = 75;

	public const int NormalRunPctDefault = 100;

	public const int GraceSecDefault = 2;

	public const int FleeSecDefault = 20;

	public const int MaxRunsDefault = 5;

	public const float ScanMDefault = 40f;

	public const float ChargeMaxMDefault = 10f;

	public const float CrewThreatMDefault = 15f;

	public static int GritDiscount = 20;

	public static int BraveCap = 60;

	public static int ChargeChance = 12;

	public static int BraveThreshold = 75;

	public static int NormalRunPct = 100;

	public static int GraceSec = 2;

	public static int FleeSec = 20;

	public static int MaxRuns = 5;

	public static float ScanM = 40f;

	public static float ChargeMaxM = 10f;

	public static float CrewThreatM = 15f;

	public static int TestRoll = -1;

	public const string SaltCharge = "|unarmed";

	public const string SaltRun = "|unarmed-run";

	public static bool GritOn
	{
		get
		{
			if (Enabled)
			{
				return GritPart;
			}
			return false;
		}
	}

	public static bool RefuseOn
	{
		get
		{
			if (Enabled)
			{
				return RefusePart;
			}
			return false;
		}
	}

	public static bool ScanOn
	{
		get
		{
			if (Enabled)
			{
				return ScanPart;
			}
			return false;
		}
	}

	public static bool RollThem => Enabled;

	public static int ClampGrit(int v)
	{
		if (v >= 0)
		{
			if (v <= 40)
			{
				return v;
			}
			return 40;
		}
		return 0;
	}

	public static int ClampCap(int v)
	{
		if (v >= 30)
		{
			if (v <= 100)
			{
				return v;
			}
			return 100;
		}
		return 30;
	}

	public static int ClampPct(int v)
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

	public static int ClampBrave(int v)
	{
		if (v >= 50)
		{
			if (v <= 100)
			{
				return v;
			}
			return 100;
		}
		return 50;
	}

	public static int ClampSec(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	public static float ClampM(float v, float lo, float hi)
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

	public static bool Eligible(bool enabled, bool hasWeaponInHand, bool isArmed, bool gunOnHim)
	{
		return enabled && !hasWeaponInHand && !isArmed && gunOnHim;
	}

	public static bool GunThreat(bool youHoldGun, float distToYou, float crewNearestM)
	{
		if (!youHoldGun || !(distToYou <= ScanM))
		{
			if (crewNearestM >= 0f)
			{
				return crewNearestM <= CrewThreatM;
			}
			return false;
		}
		return true;
	}

	public static float GritDelta(bool unarmedUnderGun)
	{
		if (!unarmedUnderGun || !GritOn)
		{
			return 0f;
		}
		return -ClampGrit(GritDiscount);
	}

	public static float BraveGrit(bool unarmedUnderGun, float normalBrave)
	{
		if (!unarmedUnderGun || !GritOn)
		{
			return normalBrave;
		}
		return Math.Min(normalBrave, ClampCap(BraveCap));
	}

	public static bool IsBrave(string kind, int nemBravery, string temper)
	{
		if (kind == "coward")
		{
			return false;
		}
		if (kind == "stubborn")
		{
			return true;
		}
		if (nemBravery >= ClampBrave(BraveThreshold))
		{
			return true;
		}
		return string.Equals(temper, "hothead", StringComparison.OrdinalIgnoreCase);
	}

	public static string Seed(string personalitySeed, string salt)
	{
		return personalitySeed + salt;
	}

	public static int ChargeRoll(string personalitySeed)
	{
		if (TestRoll < 0)
		{
			return PersonalityCore.Roll(Seed(personalitySeed, "|unarmed"));
		}
		return Math.Min(99, TestRoll);
	}

	public static int RunRoll(string personalitySeed)
	{
		if (TestRoll < 0)
		{
			return PersonalityCore.Roll(Seed(personalitySeed, "|unarmed-run"));
		}
		return Math.Min(99, TestRoll);
	}

	public static bool Charger(bool brave, int chargeRoll)
	{
		if (brave && chargeRoll >= 0)
		{
			return chargeRoll < ClampPct(ChargeChance);
		}
		return false;
	}

	public static Act Decide(string kind, bool brave, int chargeRoll, int runRoll, float distToGun, out string why)
	{
		if (kind == "coward")
		{
			why = "coward - always runs";
			return Act.Run;
		}
		if (Charger(brave, chargeRoll))
		{
			if (distToGun <= ClampM(ChargeMaxM, 3f, 40f))
			{
				why = "brave, charge roll " + chargeRoll + " < " + ClampPct(ChargeChance) + "% and only " + distToGun.ToString("0", CultureInfo.InvariantCulture) + " m from the gun - he charges";
				return Act.Fight;
			}
			why = "brave, charge roll " + chargeRoll + " < " + ClampPct(ChargeChance) + "% but " + distToGun.ToString("0", CultureInfo.InvariantCulture) + " m is too far to charge (limit " + ClampM(ChargeMaxM, 3f, 40f).ToString("0", CultureInfo.InvariantCulture) + " m) - he runs";
			return Act.Run;
		}
		if (runRoll >= 0 && runRoll < ClampPct(NormalRunPct))
		{
			why = (brave ? "brave" : "normal") + ", no charge (roll " + chargeRoll + " >= " + ClampPct(ChargeChance) + "%), run roll " + runRoll + " < " + ClampPct(NormalRunPct) + "% - he runs";
			return Act.Run;
		}
		why = "run roll " + runRoll + " >= " + ClampPct(NormalRunPct) + "% - he stays in the fight";
		return Act.Fight;
	}

	public static string RunLine(int ped, string kind, string why, float distToGun, int fleeSec)
	{
		return "[UNARMED] ped=" + ped + " " + kind + " runs for " + fleeSec + " s: fists vs a gun (" + distToGun.ToString("0", CultureInfo.InvariantCulture) + " m): " + why;
	}

	public static string StayLine(int ped, string kind, string why)
	{
		return "[UNARMED] ped=" + ped + " " + kind + " stays in the fight: " + why;
	}

	public static string BoltLine(int ped, string kind, string why)
	{
		return "[UNARMED] ped=" + ped + " " + kind + " will not give up but has no gun - he bolts instead of drawing: " + why;
	}
}
