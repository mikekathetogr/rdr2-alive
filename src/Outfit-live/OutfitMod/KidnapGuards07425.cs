using System;

namespace OutfitMod;

internal static class KidnapGuards07425
{
	public enum St
	{
		Calm,
		Warned,
		Fight
	}

	public static bool Enabled = true;

	public static bool ArmOnBody = true;

	public static bool Warn = true;

	public static bool FightOnFree = true;

	public static bool Names = true;

	public static float WarnM = 30f;

	public static float StopM = 4f;

	public static float DrawM = 20f;

	public static float CaptiveM = 6f;

	public static float KeepM = 150f;

	public static int ArmChecks = 3;

	public static int KeepAfterMs = 90000;

	public static string FightWhy(bool on, St st, bool guardHurtOrDead, bool youShooting, bool aimingAtThem, bool gunOut, float youToNearestGuard, float youToCaptive, bool cutLoose, bool handedOver)
	{
		if (!on || st == St.Fight || handedOver)
		{
			return null;
		}
		if (guardHurtOrDead)
		{
			return "a guard was hit";
		}
		if (youShooting && youToNearestGuard <= KeepM)
		{
			return "you opened fire";
		}
		if (cutLoose)
		{
			return "you cut him loose";
		}
		if (aimingAtThem)
		{
			return "you drew on them";
		}
		if (st == St.Warned && gunOut && youToNearestGuard <= DrawM)
		{
			return "gun out after the warning";
		}
		if (youToCaptive <= CaptiveM)
		{
			return "you went for him";
		}
		return null;
	}

	public static bool ShouldWarn(bool on, St st, float youToNearestGuard)
	{
		if (on && st == St.Calm)
		{
			return youToNearestGuard <= WarnM;
		}
		return false;
	}

	public static string WarnLine(string who, string gang, string captive)
	{
		return (string.IsNullOrEmpty(who) ? ("A " + (gang ?? "gang") + " man") : who) + ": \"That's far enough. " + (string.IsNullOrEmpty(captive) ? "He" : captive) + " stays with us. Talk business, or walk away.\"";
	}

	public static bool KeepTracking(bool fight, bool alive, float distYou, int sinceEndMs)
	{
		if (fight && alive && distYou <= KeepM)
		{
			return sinceEndMs <= KeepAfterMs;
		}
		return false;
	}

	public static float ClampM(float v, float lo, float hi, float dflt)
	{
		if (!float.IsNaN(v))
		{
			return Math.Max(lo, Math.Min(hi, v));
		}
		return dflt;
	}

	public static string CfgLine()
	{
		return "[KIDNAPGUARD] cfg [KidnapGuards] Enabled=" + Enabled + " ArmOnBody=" + ArmOnBody + " Warn=" + Warn + " FightOnFree=" + FightOnFree + " Names=" + Names + " WarnM=" + WarnM + " DrawM=" + DrawM + " CaptiveM=" + CaptiveM + (Enabled ? "" : " (= 0.7.424)");
	}
}
