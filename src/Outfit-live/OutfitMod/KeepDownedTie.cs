namespace OutfitMod;

public static class KeepDownedTie
{
	public static bool Enabled = true;

	public static int TieWaitMs = 15000;

	public static bool StayOnList(bool exists, bool dead, bool handsOff, bool tieWanted, bool keep)
	{
		if (exists && !dead)
		{
			if (handsOff)
			{
				return keep && tieWanted;
			}
			return true;
		}
		return false;
	}

	public static int PhaseWaitMs(bool keep, bool downOrHog, int standingMs, int downMs)
	{
		if (!(keep && downOrHog))
		{
			return standingMs;
		}
		return downMs;
	}

	public static string JobEnd(bool keep, bool tieWanted, bool hogtieIsGoal, bool captiveExists, bool captiveDead, bool captiveHandsOff, bool captiveHogtied, bool captiveCarried, bool crewAlive, bool crewDowned, bool recalled, bool mission, bool playerDead, int elapsedMs, int limitMs)
	{
		if (!captiveExists || captiveDead)
		{
			return "he is gone";
		}
		if (playerDead)
		{
			return "you died";
		}
		if (mission)
		{
			return "mission";
		}
		if (!crewAlive)
		{
			return "your man is dead";
		}
		if (crewDowned)
		{
			return "your man is down";
		}
		if (recalled)
		{
			return "you gave him another order";
		}
		bool holdForHog = (keep && tieWanted) || hogtieIsGoal;
		if (captiveHandsOff && !holdForHog)
		{
			return "he is down (Wounds owns him)";
		}
		if (captiveHogtied && !holdForHog)
		{
			return "he is hogtied";
		}
		if (captiveCarried)
		{
			return "he is carried";
		}
		if (elapsedMs > limitMs)
		{
			return "took too long";
		}
		return null;
	}
}
