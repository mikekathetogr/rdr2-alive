using System;

namespace TestBench;

public static class SurrenderGrp
{
	public static bool Enabled = true;

	public const string Mark = "[SURRENDERGRP] ped=";

	public static bool LogHasMove(string hostageLog, int ped)
	{
		if (string.IsNullOrEmpty(hostageLog) || ped == 0)
		{
			return false;
		}
		return hostageLog.IndexOf("[SURRENDERGRP] ped=" + ped + " ", StringComparison.Ordinal) >= 0;
	}

	public static string Verdict(bool enabled, bool stillInEnemyGroup, bool logHasMove)
	{
		if (!enabled)
		{
			return null;
		}
		if (stillInEnemyGroup)
		{
			return "[SURRENDERGRP] FAIL: he has his hands up but is still in the enemy group - your men can still pick him as a target (Hostage 0.6.94 missing, or [SurrenderGroup] Enabled=false).";
		}
		if (logHasMove)
		{
			return "[SURRENDERGRP] PASS: he left the enemy group the moment his hands went up (Hostage.log [SURRENDERGRP]); your men do not target, shoot or hit him.";
		}
		return "[SURRENDERGRP] PASS (group read live): he is no longer in the enemy group. (No [SURRENDERGRP] line in Hostage.log yet.)";
	}
}
