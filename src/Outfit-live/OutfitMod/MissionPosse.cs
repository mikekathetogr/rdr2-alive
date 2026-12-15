using System;

namespace OutfitMod;

public static class MissionPosse
{
	public static bool Enabled = true;

	public static bool IsTestRider(string memberId)
	{
		if (!string.IsNullOrEmpty(memberId))
		{
			return memberId.StartsWith("tb-sim-", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool SendHome(bool enabled, string memberId)
	{
		if (enabled)
		{
			return !IsTestRider(memberId);
		}
		return true;
	}

	public static string KeepLog(string name, string id)
	{
		return "[MISSIONPOSSE] kept test rider " + (name ?? "?") + " (" + (id ?? "?") + ") in the posse during the story-mission flag (KeepTestRidersInMission)";
	}
}
