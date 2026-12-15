using System;
using System.Globalization;

namespace OutfitMod;

public static class DipSrc07426
{
	public enum Verdict
	{
		Ours,
		SelfDefense,
		Unknown
	}

	public enum Act
	{
		Kill,
		Hostage,
		Holdup,
		Grab,
		Treasury
	}

	public static bool Sources = true;

	public static bool SelfDefenseRule = true;

	public static bool AimCountsAsHostile = true;

	public static bool AimFallbackFacing = false;

	public static double KillDown = 5.0;

	public static double HostageDown = 4.0;

	public static double HoldupDown = 3.0;

	public static double GrabDown = 2.0;

	public static double TreasuryDown = 10.0;

	public static double RivalKillUp = 1.5;

	public static double RivalDayCap = 6.0;

	public static double UnknownMult = 0.5;

	public static int WordDelayGameMin = 60;

	public static int WhyKeep = 6;

	public static int MemoryMs = 120000;

	public static float AimM = 25f;

	public static float AimFacingDeg = 35f;

	public static double BasePts(Act a)
	{
		return a switch
		{
			Act.Grab => GrabDown, 
			Act.Holdup => HoldupDown, 
			Act.Hostage => HostageDown, 
			Act.Kill => KillDown, 
			_ => TreasuryDown, 
		};
	}

	public static double Cost(Act a, Verdict v)
	{
		double b = Math.Max(0.0, BasePts(a));
		if (a == Act.Treasury)
		{
			return 0.0 - b;
		}
		if (!SelfDefenseRule)
		{
			return 0.0 - b;
		}
		return v switch
		{
			Verdict.SelfDefense => 0.0, 
			Verdict.Unknown => (0.0 - b) * Clamp01(UnknownMult), 
			_ => 0.0 - b, 
		};
	}

	private static double Clamp01(double v)
	{
		if (!double.IsNaN(v))
		{
			return Math.Max(0.0, Math.Min(1.0, v));
		}
		return 0.5;
	}

	public static string Guilty(bool surrendered, bool fleeing, bool gunOut, bool stateKnown)
	{
		if (!stateKnown)
		{
			return null;
		}
		if (surrendered)
		{
			return "he had given up";
		}
		if (fleeing)
		{
			return "he was running away";
		}
		if (!gunOut)
		{
			return "he never had a gun out";
		}
		return null;
	}

	public static string Act2Word(Act a)
	{
		return a switch
		{
			Act.Grab => "grabbed", 
			Act.Holdup => "held up", 
			Act.Hostage => "took", 
			Act.Kill => "killed", 
			_ => "robbed", 
		};
	}

	public static string WhyLine(Act a, Verdict v, string victim, string guilty, string started, bool told)
	{
		string who = (string.IsNullOrEmpty(victim) ? "one of their men" : victim);
		if (a == Act.Treasury)
		{
			return (told ? "Word got round: " : "") + "you robbed their stash.";
		}
		string did = "You " + Act2Word(a) + " " + who;
		if (guilty != null)
		{
			return did + " - " + guilty + ". They won't forget it.";
		}
		if (!SelfDefenseRule)
		{
			return did + ".";
		}
		return v switch
		{
			Verdict.SelfDefense => did + ", but " + (string.IsNullOrEmpty(started) ? "they started it" : started) + (told ? ". Word got round it was their fault - no grudge." : ". Their men saw it - no grudge."), 
			Verdict.Unknown => did + ". Nobody can say who started it, so it counts for less.", 
			_ => did + (string.IsNullOrEmpty(started) ? "" : (" - " + started)) + ". " + (told ? "Word got round." : "Their men saw it."), 
		};
	}

	public static string RivalLine(string victimGang)
	{
		return "Word reached them you dropped one of the " + victimGang + ". They liked hearing it.";
	}

	public static bool Facing(float hx, float hy, float headingDeg, float tx, float ty, float maxDeg)
	{
		double num = (double)headingDeg * Math.PI / 180.0;
		double fx = 0.0 - Math.Sin(num);
		double fy = Math.Cos(num);
		double dx = tx - hx;
		double dy = ty - hy;
		double len = Math.Sqrt(dx * dx + dy * dy);
		if (len < 0.01)
		{
			return true;
		}
		return (fx * dx + fy * dy) / len >= Math.Cos((double)Math.Max(1f, Math.Min(180f, maxDeg)) * Math.PI / 180.0);
	}

	public static string AimSignal(bool gunOut, float distM, bool targetOurs, bool facing, bool combatOurs)
	{
		if (!AimCountsAsHostile || !gunOut || distM > AimM || distM < 0f)
		{
			return null;
		}
		if (targetOurs && facing)
		{
			return "aim";
		}
		if (combatOurs)
		{
			return "came at you armed";
		}
		if (AimFallbackFacing && facing)
		{
			return "gun out, facing you";
		}
		return null;
	}

	public static string CfgLine()
	{
		return "[DIPLOMACY] sources cfg Sources=" + Sources + " SelfDefenseRule=" + SelfDefenseRule + " AimCountsAsHostile=" + AimCountsAsHostile + " AimFallbackFacing=" + AimFallbackFacing + " kill=" + F(KillDown) + " hostage=" + F(HostageDown) + " holdup=" + F(HoldupDown) + " grab=" + F(GrabDown) + " stash=" + F(TreasuryDown) + " rivalUp=" + F(RivalKillUp) + " rivalDayCap=" + F(RivalDayCap) + " unknownMult=" + F(UnknownMult) + " wordDelay=" + WordDelayGameMin + " game min aim=" + F(AimM) + " m/" + F(AimFacingDeg) + " deg";
	}

	private static string F(double v)
	{
		return v.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
