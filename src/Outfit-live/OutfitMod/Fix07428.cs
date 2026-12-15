namespace OutfitMod;

internal static class Fix07428
{
	public static bool CampMenuBurial = true;

	public static bool ArmFromTiedGuards = true;

	public static bool MayBury(bool graveEnabled, bool fromMenu)
	{
		if (!graveEnabled)
		{
			if (fromMenu)
			{
				return CampMenuBurial;
			}
			return false;
		}
		return true;
	}

	public static bool MayTouchBody(bool graveEnabled)
	{
		return graveEnabled;
	}

	public static string RefuseLine(bool graveEnabled, bool fromMenu)
	{
		if (!MayBury(graveEnabled, fromMenu))
		{
			return "[GRAVE] burial refused: [Grave] Enabled=false" + (fromMenu ? " and [Grave] CampMenuBurial=false" : " (not from the camp menu)");
		}
		return null;
	}

	public static float RiderScore(float dist, bool armed, bool isRescued)
	{
		return dist - (isRescued ? 100f : 0f) - ((!armed) ? 20f : 0f);
	}

	public static bool KeepOne(bool on, bool targetIsGuard, bool searcherArmed)
	{
		if (on && targetIsGuard)
		{
			return !searcherArmed;
		}
		return false;
	}

	public static string KeepLine(string crew, string gun, string guard)
	{
		return (crew ?? "Your man") + " takes the " + (gun ?? "gun") + " off " + (guard ?? "the tied guard") + ".";
	}

	public static string CfgLine()
	{
		return "[FIX0428] cfg [Grave] CampMenuBurial=" + CampMenuBurial + " [Rescue] ArmFromTiedGuards=" + ArmFromTiedGuards;
	}
}
