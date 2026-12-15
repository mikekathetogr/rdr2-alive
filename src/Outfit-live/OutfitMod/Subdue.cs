using System;
using System.Globalization;

namespace OutfitMod;

internal static class Subdue
{
	public static bool Enabled = true;

	public static bool UnarmedOnly = true;

	public static float RangeM = 25f;

	public static int MaxSimultaneous = 3;

	public static int MaxSec = 20;

	public static int HostageLimit = 24;

	public static string StopAtDaze = "dizzy";

	public static bool IncludeStubborn = false;

	public const float AttackerNearPlayerM = 12f;

	public const int CooldownMs = 8000;

	public const int MinSec = 5;

	public const int ScanMs = 500;

	public const int StepMs = 250;

	public const string LogTag = "[SUBDUE]";

	public static float ClampRange(float v)
	{
		return Math.Max(5f, Math.Min(60f, v));
	}

	public static int ClampMax(int v)
	{
		return Math.Max(1, Math.Min(6, v));
	}

	public static int ClampSec(int v)
	{
		return Math.Max(5, Math.Min(120, v));
	}

	public static int ClampLimit(int v)
	{
		return Math.Max(1, Math.Min(60, v));
	}

	public static string NormStage(string s)
	{
		string t = (s ?? "").Trim().ToLowerInvariant();
		if (!(t == "light") && !(t == "heavy"))
		{
			return "dizzy";
		}
		return t;
	}

	public static int BlowBudget(string stage)
	{
		string text = NormStage(stage);
		if (!(text == "light"))
		{
			if (text == "heavy")
			{
				return 7;
			}
			return 5;
		}
		return 3;
	}

	public static string TriggerBlock(bool enabled, bool unarmedOnly, bool exists, bool human, bool dead, bool isCrew, bool lawman, bool mounted, bool inVehicle, string bodyBlock, bool fightingYou, bool hurtYou, bool inMelee, bool weaponInHand, bool meleeWeaponInHand, float distToPlayer, bool coolingDown, int blows, int budget, int hostages, int hostageLimit, bool holdFire, bool fistsMode, bool mission, bool alreadyGivenUp)
	{
		if (!enabled)
		{
			return "off";
		}
		if (mission)
		{
			return "story mission";
		}
		if (holdFire)
		{
			return "hold fire is on";
		}
		if (fistsMode)
		{
			return "fists-only mode is on";
		}
		if (!exists || !human || dead)
		{
			return "not a living man";
		}
		if (isCrew)
		{
			return "your man";
		}
		if (lawman)
		{
			return "lawman";
		}
		if (mounted)
		{
			return "on a horse";
		}
		if (inVehicle)
		{
			return "in a vehicle";
		}
		if (bodyBlock != null)
		{
			return "hands off: " + bodyBlock;
		}
		if (alreadyGivenUp)
		{
			return "already given up";
		}
		if (weaponInHand && !(!unarmedOnly && meleeWeaponInHand))
		{
			return "has a weapon in hand";
		}
		if (!fightingYou)
		{
			return "not fighting you";
		}
		if (!hurtYou && !inMelee)
		{
			return "not attacking you (no hit, not in melee)";
		}
		if (distToPlayer > 12f)
		{
			return "too far from you";
		}
		if (coolingDown)
		{
			return "cooling down";
		}
		if (blows >= budget)
		{
			return "blow budget used";
		}
		if (hostages >= hostageLimit)
		{
			return "hostage room full (" + hostages + "/" + hostageLimit + ")";
		}
		return null;
	}

	public static string GivenUp(string handsUpWhy, bool hogtied, bool beingHogtied, bool hostage, string downWhy, out bool endsOnly)
	{
		endsOnly = false;
		if (!string.IsNullOrEmpty(handsUpWhy))
		{
			return handsUpWhy;
		}
		if (hostage)
		{
			return "Hostage holds him";
		}
		if (hogtied || beingHogtied)
		{
			return "hogtied";
		}
		if (!string.IsNullOrEmpty(downWhy))
		{
			endsOnly = true;
			return downWhy;
		}
		return null;
	}

	public static string EndReason(bool enabled, bool mission, bool playerDead, bool holdFire, bool riderGone, bool riderDown, bool riderHurt, bool riderRecalled, bool riderHasGun, bool targetGone, bool targetDead, string givenUpWhy, bool targetHasWeapon, bool targetMounted, int blows, int budget, int elapsedMs, int maxSec)
	{
		if (!enabled)
		{
			return "off";
		}
		if (mission)
		{
			return "story mission";
		}
		if (playerDead)
		{
			return "you died";
		}
		if (targetGone)
		{
			return "he is gone";
		}
		if (targetDead)
		{
			return "he is dead";
		}
		if (!string.IsNullOrEmpty(givenUpWhy))
		{
			return givenUpWhy;
		}
		if (riderGone)
		{
			return "your man is gone";
		}
		if (riderDown)
		{
			return "your man is down";
		}
		if (riderRecalled)
		{
			return "your man was called away";
		}
		if (holdFire)
		{
			return "hold fire";
		}
		if (targetHasWeapon)
		{
			return "he drew a weapon";
		}
		if (riderHasGun)
		{
			return "your man's gun came back to his hand";
		}
		if (riderHurt)
		{
			return "your man got shot";
		}
		if (targetMounted)
		{
			return "he got on a horse";
		}
		if (blows >= budget)
		{
			return "blow budget reached";
		}
		if (elapsedMs >= maxSec * 1000)
		{
			return "time up";
		}
		return null;
	}

	public static bool IsGivenUpEnd(string why)
	{
		if (!(why == "hands up") && !(why == "hogtied"))
		{
			return why == "Hostage holds him";
		}
		return true;
	}

	public static bool IsBlow(bool damagedByRider, int hpBefore, int hpNow)
	{
		if (damagedByRider && hpBefore > 0 && hpNow >= 0)
		{
			return hpNow < hpBefore;
		}
		return false;
	}

	public static string StartLine(string rider, int target, float dM, int active, int max, string stage, int budget)
	{
		return "[SUBDUE] " + (rider ?? "?") + " goes at ped " + target + " with fists (" + dM.ToString("0.0", CultureInfo.InvariantCulture) + " m, unarmed man fighting you; stop at " + stage + " ~" + budget + " blows, active " + active + "/" + max + ")";
	}

	public static string EndLine(string rider, int target, string why, int blows, int ms, bool givenUp, bool handedBack)
	{
		return "[SUBDUE] end " + (rider ?? "?") + " -> ped " + target + ": " + why + " (" + blows + " blows, " + ((double)ms / 1000.0).ToString("0.0", CultureInfo.InvariantCulture) + " s)" + (givenUp ? " - he gave up: the existing tie paths take him (this job ties nobody)" : "") + (handedBack ? ", gun back in hand" : "");
	}

	public static string CfgLine(bool enabled, bool unarmedOnly, float rangeM, int maxSim, int maxSec, string stage, int hostageLimit)
	{
		return "[SUBDUE] " + (enabled ? ("on: a free crew man beats an unarmed man who is fighting you with fists until he gives up (range " + rangeM.ToString("0", CultureInfo.InvariantCulture) + " m, " + maxSim + " at once, " + maxSec + " s max, stop at " + NormStage(stage) + " ~" + BlowBudget(stage) + " blows, " + (unarmedOnly ? "unarmed men only" : "also men with a melee weapon") + ", hostage room " + hostageLimit + ")") : "off = 0.7.381");
	}
}
