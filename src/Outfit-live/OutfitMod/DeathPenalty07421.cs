using System.Globalization;

namespace OutfitMod;

internal static class DeathPenalty07421
{
	public const bool DefaultTrustMissionFlag = false;

	public const bool ProvenStoryMission = false;

	public static bool MissionSkips(bool mission, bool inMissions, bool trustMissionFlag, bool provenStoryMission)
	{
		if (mission && !inMissions)
		{
			return trustMissionFlag || provenStoryMission;
		}
		return false;
	}

	public static bool Applies(bool on, bool mission, bool inMissions, bool trustMissionFlag, bool provenStoryMission)
	{
		if (on)
		{
			return !MissionSkips(mission, inMissions, trustMissionFlag, provenStoryMission);
		}
		return false;
	}

	public static string Why(bool on, bool mission, bool inMissions, bool trustMissionFlag, bool provenStoryMission)
	{
		if (!on)
		{
			return "no penalty: death penalty is off (DeathPenalty=false)";
		}
		if (!mission)
		{
			return "penalty applies: mission flag is off";
		}
		if (inMissions)
		{
			return "penalty applies: mission flag is on but DeathPenaltyInMissions=true";
		}
		if (trustMissionFlag)
		{
			return "no penalty: mission flag is on and DeathPenaltyTrustMissionFlag=true (old 0.7.420 rule)";
		}
		if (provenStoryMission)
		{
			return "no penalty: a real story mission is proven running";
		}
		return "penalty applies: mission flag is on, but DeathPenaltyTrustMissionFlag=false and no real story mission is proven (the flag alone never skips)";
	}

	private static string D(int cents)
	{
		return "$" + ((double)cents / 100.0).ToString("0.00", CultureInfo.InvariantCulture);
	}

	private static string R(double v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string BeforeAfter(bool applied, int cashBefore, int cashAfter, double respBefore, double respAfter, int powerBefore, int powerAfter)
	{
		return "[DEATHPEN] " + (applied ? "penalty applied" : "no penalty") + ": cash before " + D(cashBefore) + " -> after " + D(cashAfter) + " | respect before " + R(respBefore) + " -> after " + R(respAfter) + " (all districts) | power before " + powerBefore + " -> after " + powerAfter;
	}

	public static string Transition(bool nowOn, bool usedByOutfit, bool disableDuringMissions, bool dead, bool loading, bool screenDark)
	{
		return "[MISSIONFLAG] Game.IsMissionActive " + (nowOn ? "OFF -> ON" : "ON -> OFF") + " | Outfit uses it as mission=" + usedByOutfit + " (DisableDuringMissions=" + disableDuringMissions + ") | you dead=" + dead + ", loading=" + loading + ", screen dark=" + screenDark + " (context at the change; what set the flag is not known to Outfit)";
	}
}
