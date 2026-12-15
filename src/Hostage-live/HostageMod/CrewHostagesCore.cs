using System;

namespace HostageMod;

public static class CrewHostagesCore
{
	public static bool Enabled = true;

	public static float RadiusM = 30f;

	public static float PlayerRangeM = 80f;

	public static int Cap = 0;

	public static int CooldownSec = 0;

	public static bool UnwatchedFlee = true;

	public static int UnwatchedFleeSeconds = 8;

	public static float EyesRadiusM = 10f;

	public static float WatchConeDeg = 70f;

	public static float GunConeDeg = 25f;

	public static float LosRangeM = 25f;

	public static int RollEveryMs = 3000;

	public static int TieWaitSec = 600;

	public const int ModeKillAll = 0;

	public const int ModeTake = 1;

	public const int ModeTargets = 2;

	public static bool HogtieDowned = true;

	public static bool CrewSideArrest = true;

	public static bool KeepSurrenderInHogtie = true;

	public static int FleeMs => Math.Max(5, Math.Min(10, UnwatchedFleeSeconds)) * 1000;

	public static int CrewCaptorFor(bool enabled, int crew, int player, bool crewExists, bool crewDead, bool crewDown)
	{
		if (!enabled || crew == 0 || crew == player || !crewExists || crewDead || crewDown)
		{
			return player;
		}
		return crew;
	}

	public static bool Accepting(bool busUp, int mode)
	{
		if (busUp)
		{
			return mode != 0;
		}
		return true;
	}

	public static string BraveryFails(string temper, bool terrified, string pain, bool hurtBad, bool unarmed, int allies)
	{
		string text = (temper ?? "").Trim().ToLowerInvariant();
		string p = (pain ?? "").Trim().ToLowerInvariant();
		if (text == "coward")
		{
			return "coward";
		}
		if (terrified)
		{
			return "terrified";
		}
		if (p == "beg")
		{
			return "adrenaline gone, begging";
		}
		if (hurtBad && p.Length > 0)
		{
			return "badly hurt, adrenaline worn off";
		}
		if (unarmed && allies <= 0)
		{
			return "no gun and nobody left with him";
		}
		return null;
	}

	public static string GritFails(bool givesUp, int grit, int threshold)
	{
		if (!givesUp)
		{
			return null;
		}
		return "grit " + grit + " < " + threshold;
	}

	public static string Verdict(bool accepting, int activeCrewHostages, bool crewCooling, bool wouldGiveUpToMike, string braveryFail)
	{
		if (!accepting)
		{
			return "kill them all (F3 row 9)";
		}
		if (Cap > 0 && activeCrewHostages >= Cap)
		{
			return "crew hostage cap " + activeCrewHostages + "/" + Cap;
		}
		if (crewCooling)
		{
			return "your man just took one (cooldown)";
		}
		if (!wouldGiveUpToMike)
		{
			return "would not give up to you either";
		}
		if (braveryFail == null)
		{
			return "holds his nerve";
		}
		return null;
	}

	public static bool InRange(float toCrew, float toPlayer)
	{
		if (toCrew >= 0f && toCrew <= RadiusM)
		{
			return toPlayer <= PlayerRangeM;
		}
		return false;
	}

	public static bool Cooling(int crewReadyAt, int now)
	{
		if (CooldownSec > 0 && crewReadyAt != 0)
		{
			return crewReadyAt - now > 0;
		}
		return false;
	}

	public static bool Facing(float fx, float fy, float hdg, float tx, float ty, float coneDeg)
	{
		double dx = tx - fx;
		double dy = ty - fy;
		double len = Math.Sqrt(dx * dx + dy * dy);
		if (len < 0.5)
		{
			return true;
		}
		double num = (double)hdg * Math.PI / 180.0;
		double ax = 0.0 - Math.Sin(num);
		double ay = Math.Cos(num);
		return (ax * dx + ay * dy) / len >= Math.Cos((double)coneDeg * Math.PI / 180.0);
	}

	public static string Watches(bool aimingAtHim, bool gunInHand, bool facingGun, bool facingEyes, bool los, float dist)
	{
		if (aimingAtHim)
		{
			return "gun on him";
		}
		if (gunInHand && facingGun && los && dist <= LosRangeM)
		{
			return "gun on him";
		}
		if (facingEyes && los && dist <= EyesRadiusM)
		{
			return "eyes on him";
		}
		return null;
	}

	public static string Unwatched(bool enabled, bool watched, int unwatchedMs, bool canStand, string braveryFail)
	{
		if (!enabled || watched || unwatchedMs < FleeMs)
		{
			return null;
		}
		if (!canStand)
		{
			return "stay";
		}
		if (braveryFail != null)
		{
			return "stay";
		}
		return "run";
	}

	public static string Line(string crewName, string why)
	{
		return "He gives up to " + (string.IsNullOrEmpty(crewName) ? "your man" : crewName) + (string.IsNullOrEmpty(why) ? "." : (" (" + why + ")."));
	}

	public static string Detail(int crewPed)
	{
		return "crew:" + crewPed;
	}

	public static int CrewFromDetail(string detail)
	{
		if (string.IsNullOrEmpty(detail) || !detail.StartsWith("crew:", StringComparison.Ordinal))
		{
			return 0;
		}
		if (!int.TryParse(detail.Substring(5), out var h))
		{
			return 0;
		}
		return h;
	}

	public static string TieBlock(bool exists, bool dead, bool woundsOut, bool hogtied, bool beingHogtied, bool carried, bool ragdoll, bool handsUpForCrew, bool alreadyHostage, bool crewOk, float crewDist, float reachM, bool hogtieDowned = false, int mode = 1)
	{
		if (!exists || dead)
		{
			return "gone or dead";
		}
		if (hogtied || beingHogtied)
		{
			return "hogtied (the game's rope - hands off)";
		}
		if (carried)
		{
			return "carried";
		}
		bool downed = woundsOut || ragdoll;
		if (downed)
		{
			if (!hogtieDowned)
			{
				if (!woundsOut)
				{
					return "on the ground";
				}
				return "Wounds has him (unconscious / left for dead)";
			}
			if (mode == 2)
			{
				return "prioritize targets - leave him";
			}
		}
		if (alreadyHostage && !downed)
		{
			return null;
		}
		if (!handsUpForCrew && !downed)
		{
			return "not holding his hands up for your man";
		}
		if (!crewOk)
		{
			return "your man can't (dead / down)";
		}
		if (crewDist > reachM)
		{
			return "your man is not next to him";
		}
		return null;
	}

	public static string HogRegisterBlock(bool exists, bool dead, bool woundsOut, bool hogtied, bool beingHogtied, bool carried, bool alreadyHostage, bool crewOk, float crewDist, float reachM, bool hogtieDowned = false)
	{
		if (!exists || dead)
		{
			return "gone or dead";
		}
		if (woundsOut && !hogtieDowned)
		{
			return "Wounds has him (unconscious / left for dead)";
		}
		if (carried)
		{
			return "carried";
		}
		if (beingHogtied && !hogtied)
		{
			return "still being hogtied";
		}
		if (!hogtied)
		{
			return "not hogtied yet";
		}
		if (alreadyHostage)
		{
			return null;
		}
		if (!crewOk)
		{
			return "your man can't (dead / down)";
		}
		if (crewDist > reachM)
		{
			return "your man is not next to him";
		}
		return null;
	}

	public static bool UseVanillaHogtie(bool hogtieDowned, bool woundsOut, bool ragdoll, int mode)
	{
		if (hogtieDowned && (woundsOut || ragdoll))
		{
			return mode != 2;
		}
		return false;
	}

	public static bool MayEndHoldUpWhenDown(bool endHoldUpWhenDown, bool keepDuringCrewJob, bool crewHogPending, bool beingHogtied, bool handsUpForCrew)
	{
		if (!endHoldUpWhenDown)
		{
			return false;
		}
		if (keepDuringCrewJob && (crewHogPending || beingHogtied || handsUpForCrew))
		{
			return false;
		}
		return true;
	}
}
