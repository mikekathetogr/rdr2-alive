using System;
using System.Globalization;

namespace OutfitMod;

internal static class RangeRaise
{
	public static bool Enabled = true;

	public const float OldHealM = 40f;

	public const float OldTieAllM = 40f;

	public const float OldEscortM = 40f;

	public const float NewHealM = 50f;

	public const float NewPostFightM = 50f;

	public const float NewTieAllM = 50f;

	public const float NewEscortM = 50f;

	public const float MinM = 10f;

	public const float MaxHealM = 80f;

	public const float MaxF3M = 120f;

	public const float QuietMarginM = 20f;

	public const string LogTag = "[RANGE]";

	public static float Default(bool enabled, float oldM, float newM)
	{
		if (!enabled)
		{
			return oldM;
		}
		return newM;
	}

	public static float PostFight(bool enabled, float key, float healM)
	{
		if (!enabled)
		{
			return 0f;
		}
		return Math.Max(Math.Max(10f, Math.Min(80f, key)), healM);
	}

	public static float HealNow(bool inCheck, float healM, float postFightM)
	{
		if (!inCheck || !(postFightM > 0f))
		{
			return healM;
		}
		return Math.Max(healM, postFightM);
	}

	public static float ArmedRadius(float healM, float postFightM)
	{
		return Math.Max(healM, postFightM) + 20f;
	}

	public static int EffectiveChoice(int choice, bool inCheck, bool captivesAlways, int hostagesChoice = 1)
	{
		if (!(inCheck && captivesAlways) || choice >= hostagesChoice)
		{
			return choice;
		}
		return hostagesChoice;
	}

	public static bool LootMayTake(bool sparesMedics, string jobKind)
	{
		if (sparesMedics)
		{
			if (!(jobKind == "heal") && !(jobKind == "crewtie"))
			{
				return !(jobKind == "tieall");
			}
			return false;
		}
		return true;
	}

	public static string CfgLine(bool enabled, float heal, float pf, float tieAll, float escort, bool captives, bool lootSpares)
	{
		return "[RANGE] ranges: heal " + F(heal) + " m, post-fight check " + ((pf > 0f) ? (F(pf) + " m") : "= heal range") + ", tie-all " + F(tieAll) + " m, take-to-camp " + F(escort) + " m (RangeRaise " + (enabled ? "on" : "off = 0.7.372 defaults") + "); post-fight captives always " + (captives ? "on" : "off") + ", search-bodies spares medics " + (lootSpares ? "on" : "off");
	}

	public static string FarLine(string healer, string patient, string who, float distM, float usedM)
	{
		return "[RANGE] heal job beyond the old " + F(40f) + " m: " + healer + " -> " + patient + " (" + who + ") is " + F(distM) + " m from you (range now " + F(usedM) + " m)";
	}

	public static string SparedLine(int n)
	{
		return "[RANGE] search bodies spared " + n + " rider(s) on a heal / tie job";
	}

	private static string F(float v)
	{
		return v.ToString("0", CultureInfo.InvariantCulture);
	}
}
