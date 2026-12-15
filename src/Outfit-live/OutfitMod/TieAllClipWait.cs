using System;

namespace OutfitMod;

internal static class TieAllClipWait
{
	public static bool Enabled = true;

	public const string LogTag = "[TIECLIP]";

	public const string ArrestDict = "mech_melee@pistol@_male@_ambient@_healthy@_streamed";

	public static readonly string[] Sides = new string[4] { "front", "back", "left", "right" };

	public const string FinishWhy = "tied";

	public static string ClipName(string side)
	{
		return "arrest_enter_from_" + side + "_aiming_v1_att";
	}

	public static bool Applies(bool enabled, string block, bool tieStartedByJob)
	{
		if (enabled && tieStartedByJob)
		{
			return block == "already bound";
		}
		return false;
	}

	public static bool Hold(bool crewOk, bool sideArrest, bool clipBusy, int sinceTiedMs)
	{
		if (crewOk)
		{
			return CrewArrestWait.ShouldWait(sideArrest, tied: true, clipBusy, sinceTiedMs);
		}
		return false;
	}

	public static string Line(string crew, int ped, int waitedMs, bool playingNow, bool playedDuring, string clip, bool clipBusyNow, bool capped)
	{
		return "[TIECLIP] " + (string.IsNullOrEmpty(crew) ? "crew" : crew) + " ped " + ped + ": arrest clip " + (capped ? ("still busy at the " + 4500 + " ms cap - tie counted anyway") : "done") + ", waited " + Math.Max(0, waitedMs) + " ms, playing=" + (playingNow ? "true" : "false") + ((clip != null) ? (" (" + clip + ")") : "") + " seen_playing=" + (playedDuring ? "true" : "false") + " hostage_busy=" + (clipBusyNow ? "true" : "false");
	}
}
