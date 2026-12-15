using System.Collections.Generic;

namespace OutfitMod;

public static class StandingBind
{
	public const string IniKey = "CrewHostages.StandingBind";

	public const string LogTag = "[TIEALL]";

	public static bool DownedGetsRope(bool enabled, bool downedHandsOff, bool writhe, bool ragdoll)
	{
		return !enabled || downedHandsOff || writhe || ragdoll;
	}

	public static bool AlreadyDone(bool enabled, bool hogtied, bool beingHogtied, bool boundHostage)
	{
		if (!(hogtied || beingHogtied))
		{
			return enabled && boundHostage;
		}
		return true;
	}

	public static bool SkipForMedic(bool enabled, bool medicTreatingThisBody)
	{
		return enabled && medicTreatingThisBody;
	}

	public static string FinishNote(string why, bool targetDead)
	{
		if (string.IsNullOrEmpty(why))
		{
			why = "";
		}
		if (!targetDead)
		{
			return why;
		}
		return why + " (nothing written to a dead body)";
	}

	public static string ExtraBlock(bool enabled, bool hogtied, bool beingHogtied, bool boundHostage, bool medicTreating)
	{
		if (AlreadyDone(enabled, hogtied, beingHogtied, boundHostage))
		{
			return "already bound";
		}
		if (SkipForMedic(enabled, medicTreating))
		{
			return "medic treating";
		}
		return null;
	}

	public static bool TakeRider(HashSet<int> taken, int riderId)
	{
		if (riderId == 0)
		{
			return false;
		}
		if (taken == null)
		{
			return true;
		}
		if (taken.Contains(riderId))
		{
			return false;
		}
		taken.Add(riderId);
		return true;
	}

	public static bool RiderTaken(HashSet<int> taken, int riderId)
	{
		if (taken != null && riderId != 0)
		{
			return taken.Contains(riderId);
		}
		return false;
	}
}
