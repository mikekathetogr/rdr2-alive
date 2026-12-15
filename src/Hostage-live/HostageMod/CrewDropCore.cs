using System;
using System.Globalization;

namespace HostageMod;

public static class CrewDropCore
{
	public static bool Enabled = true;

	public const float RangeMDefault = 30f;

	public const float RangeMOld = 12f;

	public static bool FarRange = true;

	public static float RangeM = 30f;

	public static float ClampRange(float m)
	{
		return Math.Max(3f, Math.Min(60f, m));
	}

	public static float Effective(bool farRange, float iniRangeM)
	{
		if (!farRange)
		{
			return 12f;
		}
		return ClampRange(iniRangeM);
	}

	public static bool InRange(float d)
	{
		if (d >= 0f)
		{
			return d <= RangeM;
		}
		return false;
	}

	public static bool Downed(bool writhe, bool cantStand, bool crawl)
	{
		return writhe || cantStand || crawl;
	}

	public static string Block(bool enabled, bool accepting, float crewDist, bool crewGunInHand, bool exists, bool human, bool dead, bool isPlayer, bool isCrew, bool lawBlocked, bool mounted, bool hogtied, bool woundsOut, bool alreadyHeld, bool surrendered, bool story, bool outfitCaptive, bool carried, bool friendly, bool hostile, bool armed, bool hurtQualifies, bool downed)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!accepting)
		{
			return "kill them all (F3 row 9)";
		}
		if (!exists || !human || dead)
		{
			return "not a living man";
		}
		if (woundsOut)
		{
			return "Wounds has him (unconscious / left for dead) - hands off";
		}
		if (isPlayer || isCrew)
		{
			return "one of yours";
		}
		if (!hostile)
		{
			return "not fighting you";
		}
		if (friendly)
		{
			return "friendly";
		}
		if (lawBlocked)
		{
			return "lawman (law is yours to handle)";
		}
		if (surrendered || alreadyHeld)
		{
			return "already held";
		}
		if (hogtied)
		{
			return "hogtied";
		}
		if (mounted)
		{
			return "on a horse";
		}
		if (carried)
		{
			return "carried";
		}
		if (story)
		{
			return "story character";
		}
		if (outfitCaptive)
		{
			return "outfit captive";
		}
		if (!crewGunInHand)
		{
			return "your man has no gun in hand";
		}
		if (!InRange(crewDist))
		{
			return "your man is not close enough";
		}
		if (!hurtQualifies || !downed)
		{
			return "not downed (the crew grit roll decides)";
		}
		if (!armed)
		{
			return "no gun to drop";
		}
		return null;
	}

	public static string Line(int ped, int crew, string crewName, float dist, string why)
	{
		return "[CREWDROP] FORCE DROP ped=" + ped + " by crew ped=" + crew + " (" + (string.IsNullOrEmpty(crewName) ? "?" : crewName) + ", " + dist.ToString("0.0", CultureInfo.InvariantCulture) + " m): " + why + " - gun to the ground, he stays down, crew hold fire";
	}
}
