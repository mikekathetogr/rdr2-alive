namespace OutfitMod;

public static class HoldFireNearby
{
	public const float NearbyM = 25f;

	public static bool MustStandDown(bool respect, bool nearbyOn, bool surrendered, bool tied, bool currentTargetIsHim, bool inCombatWithHim, bool aimingAtHim, bool shootingAtHim, bool shooting, bool meleeing, bool inCombatAny, bool aimingAny, bool nearby, bool los, bool inCone)
	{
		if (!respect || !surrendered || tied)
		{
			return false;
		}
		if (!nearbyOn)
		{
			return HoldFireEvery.MustStandDown(respect, surrendered, currentTargetIsHim, inCombatWithHim, aimingAtHim, shootingAtHim);
		}
		if (currentTargetIsHim || inCombatWithHim || aimingAtHim || shootingAtHim)
		{
			return true;
		}
		if (IsClose(nearby, los, inCone) && IsAggressive(shooting, meleeing, inCombatAny, aimingAny))
		{
			return true;
		}
		return false;
	}

	public static bool IsClose(bool nearby, bool los, bool inCone)
	{
		return nearby || los || inCone;
	}

	public static bool IsAggressive(bool shooting, bool meleeing, bool inCombatAny, bool aimingAny)
	{
		return shooting || meleeing || inCombatAny || aimingAny;
	}

	public static bool IsMeleeThreat(bool inMeleeCombat, bool gunButtOrMeleeBlow)
	{
		return inMeleeCombat || gunButtOrMeleeBlow;
	}

	public static bool InRange(float distM)
	{
		if (distM >= 0f)
		{
			return distM <= 25f;
		}
		return false;
	}

	public static bool ShouldLog(bool shooterIsCrew, bool victimIsPlayer, bool detectedSurrendered, bool alreadyLoggedThisHit)
	{
		if (victimIsPlayer)
		{
			return false;
		}
		if (!shooterIsCrew)
		{
			return false;
		}
		if (!detectedSurrendered)
		{
			return false;
		}
		if (alreadyLoggedThisHit)
		{
			return false;
		}
		return true;
	}

	public static bool IsCrewShooter(bool inPosse, bool isOurMan, bool hasTbSimId, bool posseOrTestName)
	{
		return inPosse || isOurMan || hasTbSimId || posseOrTestName;
	}

	public static bool NeedImmediateClear(bool stillShooting, bool stillMeleeing, bool stillInCombatWithHim)
	{
		return stillShooting || stillMeleeing || stillInCombatWithHim;
	}

	public static string Why(bool currentTargetIsHim, bool meleeing, bool stoodDown)
	{
		if (meleeing && !currentTargetIsHim)
		{
			if (!stoodDown)
			{
				return "melee, current target was not him";
			}
			return "melee, current target was not him (stood down)";
		}
		if (meleeing)
		{
			if (!stoodDown)
			{
				return "melee / pistol-whip";
			}
			return "melee / pistol-whip (stood down)";
		}
		if (!currentTargetIsHim)
		{
			if (!stoodDown)
			{
				return "native fire, current target was not him";
			}
			return "native fire, current target was not him (stood down)";
		}
		if (!stoodDown)
		{
			return "hold-fire promise did not stand him down";
		}
		return "hold-fire stood him down";
	}
}
