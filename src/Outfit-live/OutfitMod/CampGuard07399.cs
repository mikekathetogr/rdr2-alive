using System.Globalization;

namespace OutfitMod;

public static class CampGuard07399
{
	public static bool CampMen = true;

	public static bool Captives = true;

	public static bool Neutral = true;

	public static bool HitLog = true;

	public const string Tag = "[CAMPGUARD]";

	public const string HitTag = "[CREWHITPLAYER]";

	public const string Held = "Outfit camp captive";

	public const int StandCoolMs = 1500;

	public const int NeutralCoolMs = 4000;

	public const int HitDedupeMs = 1000;

	public static string CaptiveWhy(bool on, bool held, bool loose)
	{
		if (!on || !(held || loose))
		{
			return null;
		}
		return "Outfit camp captive";
	}

	public static bool MayNeutralise(bool on, bool held, bool dead, string bodyState, bool hostageHolds, int relToPlayer, uint curGroup, uint captiveGroup)
	{
		if (!on || !held || dead)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(bodyState) && bodyState != "awake")
		{
			return false;
		}
		if (hostageHolds)
		{
			return false;
		}
		if (captiveGroup == 0 || curGroup == captiveGroup)
		{
			return false;
		}
		return relToPlayer >= 4;
	}

	public static bool MayRestore(bool dead, string bodyState, uint curGroup, uint captiveGroup, uint orig)
	{
		if (dead || orig == 0 || captiveGroup == 0 || curGroup != captiveGroup)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(bodyState))
		{
			return bodyState == "awake";
		}
		return true;
	}

	public static bool CooldownOver(int now, int at, int ms)
	{
		if (now >= at)
		{
			return now - at >= ms;
		}
		return true;
	}

	public static string StandLine(string man, int manPed, int victim, string why)
	{
		return "[CAMPGUARD] " + man + " (camp man, ped " + manPed + ") stops shooting ped " + victim + " (" + (why ?? "invalid target") + ")";
	}

	public static string NeutralLine(string name, int ped, uint from, uint to, int rel)
	{
		return "[CAMPGUARD] " + name + " (ped " + ped + ") held at camp, hostile to you (rel " + rel + ") -> neutral group 0x" + to.ToString("X8", CultureInfo.InvariantCulture) + " (was 0x" + from.ToString("X8", CultureInfo.InvariantCulture) + ") - crew will not shoot him";
	}

	public static string RestoreLine(string name, int ped, uint to)
	{
		return "[CAMPGUARD] " + name + " (ped " + ped + ") no longer held -> own group 0x" + to.ToString("X8", CultureInfo.InvariantCulture) + " back";
	}

	public static string HitLine(string name, int ped, string order, string state)
	{
		return "[CREWHITPLAYER] " + name + " (ped " + ped + ") hit YOU | order " + order + " | " + state;
	}

	public static string CfgLine()
	{
		return "[CAMPGUARD] CampMenGuard=" + CampMen + " ProtectCampCaptives=" + Captives + " CampCaptiveNeutral=" + Neutral + " CrewHitPlayerLog=" + HitLog + ((CampMen || Captives) ? "" : " (0.7.397 behaviour)");
	}
}
