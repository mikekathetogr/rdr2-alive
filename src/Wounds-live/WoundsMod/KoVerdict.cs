namespace WoundsMod;

public static class KoVerdict
{
	public enum StaleKoAct
	{
		KeepHandsOff,
		ClearStaleRecord,
		ClearAndDropFresh
	}

	public const int UprightClearGraceMs = 2000;

	public static bool IsVanillaKoNotDead(bool taskKnockedOut, bool hasRealFatalWound)
	{
		if (taskKnockedOut)
		{
			return !hasRealFatalWound;
		}
		return false;
	}

	public static bool RecordAsKillMove(bool isMelee, bool dmgAtOrAboveMin, bool taskKnockedOut, bool hasRealFatalWound)
	{
		if (!isMelee || !dmgAtOrAboveMin)
		{
			return false;
		}
		if (IsVanillaKoNotDead(taskKnockedOut, hasRealFatalWound))
		{
			return false;
		}
		return true;
	}

	public static bool StampExternalDead(bool gameReportsDead, bool taskKnockedOut, bool hasRealFatalWound)
	{
		if (!gameReportsDead)
		{
			return false;
		}
		if (IsVanillaKoNotDead(taskKnockedOut, hasRealFatalWound))
		{
			return false;
		}
		return true;
	}

	public static bool ShowUnconsciousCardInsteadOfDead(bool taskKnockedOut, bool hasRealFatalWound)
	{
		return IsVanillaKoNotDead(taskKnockedOut, hasRealFatalWound);
	}

	public static bool LfdTimerMayKill(bool standingUpright)
	{
		return !standingUpright;
	}

	public static bool MayClearStaleBecauseUpright(bool standingUpright, int msSinceApplied, int graceMs = 2000)
	{
		if (!standingUpright)
		{
			return false;
		}
		if (msSinceApplied < 0)
		{
			msSinceApplied = 0;
		}
		if (graceMs < 0)
		{
			graceMs = 0;
		}
		return msSinceApplied >= graceMs;
	}

	public static StaleKoAct StaleKoWhileUpright(bool standingUpright, bool newKoHeadBlow)
	{
		if (!standingUpright)
		{
			return StaleKoAct.KeepHandsOff;
		}
		if (newKoHeadBlow)
		{
			return StaleKoAct.ClearAndDropFresh;
		}
		return StaleKoAct.ClearStaleRecord;
	}

	public static bool SkipRetask(bool alreadyHasKoRecord, bool standingUpright, bool hogtiedOrCarried)
	{
		if (!alreadyHasKoRecord)
		{
			return false;
		}
		if (hogtiedOrCarried)
		{
			return true;
		}
		if (standingUpright)
		{
			return false;
		}
		return true;
	}
}
