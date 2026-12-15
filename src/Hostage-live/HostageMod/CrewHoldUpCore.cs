using System;

namespace HostageMod;

public static class CrewHoldUpCore
{
	public static bool Enabled = true;

	public static bool LawTie = true;

	public static float CrewRangeM = 10f;

	public static float PlayerRangeM = 80f;

	public static float CoverM = 8f;

	public static int RollEveryMs = 3000;

	public static int MaxChance = 85;

	public static int TickMs = 750;

	public static bool Neutralise = true;

	public static int Chance(float healthFrac, int allies, int crewNear, string temper)
	{
		if (crewNear <= 0)
		{
			return 0;
		}
		int c = 0;
		if (healthFrac < 0.5f)
		{
			c += 35;
		}
		if (healthFrac < 0.25f)
		{
			c += 25;
		}
		if (allies <= 0)
		{
			c += 25;
		}
		if (crewNear >= allies + 2)
		{
			c += 15;
		}
		if (c == 0)
		{
			return 0;
		}
		switch ((temper ?? "").ToLowerInvariant())
		{
		case "coward":
			c += 20;
			break;
		case "hothead":
			c -= 20;
			break;
		case "proud":
			c -= 10;
			break;
		case "loyal":
			c -= 5;
			break;
		}
		return Math.Max(0, Math.Min(MaxChance, c));
	}

	public static string WhyNot(bool exists, bool human, bool dead, bool isPlayer, bool isCrew, bool isLaw, bool mounted, bool hogtied, bool writhe, bool ragdoll, bool alreadyHeld, bool hostile)
	{
		if (!exists || !human || dead)
		{
			return "not a living man";
		}
		if (isPlayer || isCrew)
		{
			return "one of yours";
		}
		if (!hostile)
		{
			return "not fighting you";
		}
		if (isLaw && !LawTie)
		{
			return "lawman (law is yours to handle)";
		}
		if (mounted)
		{
			return "on a horse";
		}
		if (hogtied || writhe || ragdoll)
		{
			return "down (Wounds / Hostage own him)";
		}
		if (alreadyHeld)
		{
			return "already held";
		}
		return null;
	}

	public static string LawLine(int ped, int crewPed, string how)
	{
		return "[LAWTIE] lawman ped=" + ped + " gave up to crew ped=" + crewPed + " (" + how + "): the crew may tie him, heal him and take him hostage; no heat / bounty change from Hostage";
	}

	public static bool JudgeAsLaw(bool lawTie, bool isLaw)
	{
		return lawTie && isLaw;
	}

	public static bool Rolls(int chance, int roll0to99)
	{
		if (chance > 0)
		{
			return roll0to99 < chance;
		}
		return false;
	}

	public static string Line(string who, string crewName)
	{
		return (string.IsNullOrEmpty(who) ? "He" : who) + " throws his hands up for " + (string.IsNullOrEmpty(crewName) ? "your man" : crewName) + ".";
	}

	public static float CoverDist(float toPlayer, float toCrew)
	{
		if (!(toCrew >= 0f) || !(toCrew <= CoverM))
		{
			return toPlayer;
		}
		return Math.Min(toPlayer, toCrew);
	}
}
