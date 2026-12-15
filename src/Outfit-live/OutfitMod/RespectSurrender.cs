namespace OutfitMod;

internal static class RespectSurrender
{
	public static string BlockReason(bool enabled, bool isPlayer, bool handsUp, bool hostageHeld)
	{
		if (isPlayer)
		{
			return null;
		}
		if (!enabled)
		{
			return null;
		}
		if (handsUp)
		{
			return "hands up";
		}
		if (hostageHeld)
		{
			return "Hostage holds him";
		}
		return null;
	}

	public static bool Surrendered(bool handsUp, bool hostageHeld)
	{
		return handsUp || hostageHeld;
	}

	public static string CrewAction(bool enabled, bool surrendered, bool takeHostages, bool alreadyTieJob)
	{
		if (!enabled || !surrendered)
		{
			return "none";
		}
		if (alreadyTieJob)
		{
			return "leave-tie";
		}
		if (takeHostages)
		{
			return "disarm-tie";
		}
		return "move-on";
	}

	public static bool TakeHostages(int prio)
	{
		prio = CrewHostageRules.Migrate(prio);
		if (prio != 0)
		{
			return prio == 3;
		}
		return true;
	}

	public static string ShotLog(string shooter, string victim, int distM, string whyNotBlocked)
	{
		return "[SURRENDER-SHOT] shooter=" + (shooter ?? "?") + " victim=" + (victim ?? "?") + " dist=" + distM + "m why not blocked=" + (whyNotBlocked ?? "unknown");
	}

	public static string WhyMissed(bool enabled, bool detectedSurrendered, bool shooterIsCrew, bool currentTargetIsHim, bool alreadyDead)
	{
		if (!shooterIsCrew)
		{
			return "shooter is not a crew man";
		}
		if (!enabled)
		{
			return "RespectSurrender=false";
		}
		if (!detectedSurrendered)
		{
			if (!alreadyDead)
			{
				return "not detected as surrendered";
			}
			return "not detected as surrendered (already dead)";
		}
		if (!currentTargetIsHim)
		{
			return "native fire, current target was not him";
		}
		return "hold-fire promise did not stand him down";
	}

	public static bool MayWriteBody(bool dead, bool ko)
	{
		if (!dead)
		{
			return !ko;
		}
		return false;
	}
}
