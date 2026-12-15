namespace OutfitMod;

public static class HogtieOnly
{
	public static bool Enabled = false;

	public static int WaitMs = 15000;

	public static string JobEnd(bool enabled, bool hogtieStarted, bool captiveExists, bool captiveDead, bool captiveHandsOff, bool captiveHogtied, bool captiveCarried, bool crewAlive, bool crewDowned, bool recalled, bool mission, bool playerDead, int elapsedMs, int limitMs)
	{
		bool hogtiedIsGoal = enabled;
		return CrewHostageRules.JobEnd(captiveExists, captiveDead, captiveHandsOff, !hogtiedIsGoal && captiveHogtied, captiveCarried, crewAlive, crewDowned, recalled, mission, playerDead, elapsedMs, limitMs);
	}

	public static bool Done(bool hogtied, bool beingHogtied)
	{
		if (hogtied)
		{
			return !beingHogtied;
		}
		return false;
	}

	public static string GoSay(string crew, string target)
	{
		return (crew ?? "Your man") + " goes to hogtie " + (target ?? "him") + ".";
	}

	public static string DoneSay(string crew, string target)
	{
		return (crew ?? "Your man") + " hogties " + (target ?? "him") + ". He is your hostage.";
	}
}
