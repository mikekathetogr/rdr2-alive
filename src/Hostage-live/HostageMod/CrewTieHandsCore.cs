namespace HostageMod;

internal static class CrewTieHandsCore
{
	public sealed class Plan
	{
		public string Block;

		public bool Vanilla;

		public bool ViaOwnList;

		public bool DownCaptiveHog;
	}

	public static bool Enabled = true;

	public const string LogTag = "[CREWTIEHANDS]";

	public const int LogEveryMs = 5000;

	public static bool HandsUpForTie(bool enabled, bool forCrew, bool onHoldList)
	{
		if (!forCrew)
		{
			return enabled && onHoldList;
		}
		return true;
	}

	public static bool StandingHandsUp(bool enabled, bool onHoldList, bool downCaptive, bool lieStill, bool wOut, bool ragdoll, bool writhe, bool gettingUp, bool lying)
	{
		if (enabled && onHoldList && !downCaptive && !lieStill && !wOut && !ragdoll && !writhe && !gettingUp)
		{
			return !lying;
		}
		return false;
	}

	public static bool CantStandMeansBody(bool woundsCantStand, bool standingHandsUp)
	{
		if (woundsCantStand)
		{
			return !standingHandsUp;
		}
		return false;
	}

	public static Plan Decide(bool enabled, bool exists, bool dead, bool woundsOut, bool hogtied, bool beingHogtied, bool carried, bool ragdoll, bool forCrew, bool onHoldList, bool downCaptive, bool alreadyHostage, bool crewOk, float crewDist, float reachM, bool hogtieDowned, int mode)
	{
		Plan p = new Plan();
		bool rag = ragdoll || (enabled && downCaptive);
		p.DownCaptiveHog = enabled && downCaptive && !ragdoll;
		bool handsUp = HandsUpForTie(enabled, forCrew, onHoldList);
		p.Block = CrewHostagesCore.TieBlock(exists, dead, woundsOut, hogtied, beingHogtied, carried, rag, handsUp, alreadyHostage, crewOk, crewDist, reachM, hogtieDowned, mode);
		if (p.Block != null)
		{
			return p;
		}
		p.Vanilla = CrewHostagesCore.UseVanillaHogtie(hogtieDowned, woundsOut, rag, mode);
		if (!p.Vanilla)
		{
			p.ViaOwnList = enabled && !forCrew && onHoldList && !alreadyHostage;
		}
		return p;
	}

	public static string AcceptLog(int ped, int crew, bool vanilla, bool downCaptive)
	{
		return "[CREWTIEHANDS] ped=" + ped + " crew=" + crew + ": " + ((!vanilla) ? "he is hands-up for you (not for the crew) - the crew's standing tie is accepted (Track+Bind, same as your own Tie hands)" : (downCaptive ? "he is a down captive (lying) - the crew hogties him the vanilla way, no Bind, nothing written to his body" : "downed - vanilla hogtie"));
	}

	public static string StandLog(int ped)
	{
		return "[CREWTIEHANDS] ped=" + ped + ": Wounds says can't stand but he stands hands-up on the list - not a vanilla body, G options / Tie hands stay (was 'vanilla-downed ... no Hostage circles')";
	}

	public static bool ShouldLog(int lastAt, int now)
	{
		if (lastAt != 0)
		{
			return now - lastAt >= 5000;
		}
		return true;
	}
}
