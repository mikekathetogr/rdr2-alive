namespace HostageMod;

public static class LieDownCore
{
	public static bool Enabled = true;

	public static bool IsLieDownOrder(bool isLieDown)
	{
		return isLieDown;
	}

	public static bool TreatAsVanillaDowned(bool enabled, bool isLieDownHostage)
	{
		return !(enabled && isLieDownHostage);
	}

	public static bool SkipVanillaGetUp(bool enabled, bool isLieDownHostage)
	{
		return enabled && isLieDownHostage;
	}

	public static bool SkipWalkIntoNudge(bool enabled, bool isLieDownHostage)
	{
		return enabled && isLieDownHostage;
	}

	public static bool RestoreLieDownNotStop(bool enabled, bool isLieDownHostage)
	{
		return enabled && isLieDownHostage;
	}

	public static bool ArmVanillaCarry(bool enabled, bool isLieDownHostage, bool carried, bool hogtied)
	{
		if (enabled && isLieDownHostage && !carried)
		{
			return !hogtied;
		}
		return false;
	}

	public static bool ReissueDownPose(bool enabled, bool isLieDownHostage, bool carried, bool hogtied, bool gettingUp, bool lyingOrRagdoll, bool standingOrWalking, bool cooldownReady)
	{
		if (enabled && isLieDownHostage && !carried && !hogtied && cooldownReady)
		{
			if (!(gettingUp || standingOrWalking))
			{
				return !lyingOrRagdoll;
			}
			return true;
		}
		return false;
	}

	public static bool KnockOutLimpForCarry(bool enabled)
	{
		return enabled;
	}
}
