namespace HostageMod;

public static class ReArmGuardRule
{
	public enum Act
	{
		None,
		Watch,
		Revert
	}

	public static bool Enabled = true;

	public static int GraceMs = 1500;

	public static int ConfirmMs = 400;

	public static int CooldownMs = 20000;

	public static bool Applies(bool injuredHold, bool dropWeaponOnSurrender, bool holdDisarmHeld)
	{
		return injuredHold || dropWeaponOnSurrender || holdDisarmHeld;
	}

	public static Act Step(bool enabled, bool applies, bool exists, bool dead, bool owned, bool outCold, bool armedNow, int ageMs, int armedSince, int now)
	{
		if (!enabled || !applies || !exists || dead || owned || outCold)
		{
			return Act.None;
		}
		if (!armedNow)
		{
			return Act.None;
		}
		if (ageMs < GraceMs)
		{
			return Act.None;
		}
		if (armedSince == 0)
		{
			return Act.Watch;
		}
		if (now - armedSince < ConfirmMs)
		{
			return Act.Watch;
		}
		return Act.Revert;
	}

	public static bool Cooling(bool enabled, int until, int now)
	{
		if (enabled && until != 0)
		{
			return until - now > 0;
		}
		return false;
	}

	public static bool CountsAsHandsUp(bool enabled, bool listed, bool armedNow, int ageMs)
	{
		if (listed)
		{
			if (enabled && armedNow)
			{
				return ageMs < GraceMs;
			}
			return true;
		}
		return false;
	}

	public static string RevertLog(int ped, uint weapon, bool downCaptive, bool lieStill, uint backTo)
	{
		return "[REARM] ped=" + ped + " holds a weapon again (0x" + weapon.ToString("X8") + ") " + (downCaptive ? "while down-captive" : (lieStill ? "while lying" : "while hands up")) + " - NOT surrendered: back to group 0x" + backTo.ToString("X8") + ", off the hands-up list, crew may engage him; no crew drop / downed override on him for " + CooldownMs / 1000 + " s";
	}

	public static string SkipLog(int ped, string who)
	{
		return "[REARM] ped=" + ped + ": " + who + " skipped - he re-armed " + CooldownMs / 1000 + " s ago and is hostile";
	}
}
