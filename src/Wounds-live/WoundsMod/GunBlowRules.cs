using System;

namespace WoundsMod;

internal static class GunBlowRules
{
	public enum Kind
	{
		Ignore,
		Gunshot,
		PistolWhip
	}

	public const uint CattlemanDual = 3696650808u;

	public const uint SchofieldDual = 3489083810u;

	public static bool IsDualWield(uint hash, string name)
	{
		if (hash == 3696650808u || hash == 3489083810u)
		{
			return true;
		}
		if (!string.IsNullOrEmpty(name))
		{
			return name.IndexOf("DUALWIELD", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static bool IsSelfCaused(int damager, int victim, bool alreadyDeadByWounds)
	{
		if (alreadyDeadByWounds)
		{
			return true;
		}
		if (damager != 0)
		{
			return damager == victim;
		}
		return false;
	}

	public static bool IsOwnHeldPhantom(bool victimIsPlayer, int damager, bool hasShotEvidence, bool hasMeleeEvidence)
	{
		if (victimIsPlayer && damager == 0 && !hasShotEvidence)
		{
			return !hasMeleeEvidence;
		}
		return false;
	}

	public static bool RealMeleeEvidence(bool inMeleeOrGrapple, float rangeM, float gunBlowRange)
	{
		if (!inMeleeOrGrapple)
		{
			return false;
		}
		float num = ((gunBlowRange > 0f) ? gunBlowRange : 1.8f);
		if (num < 2.05f)
		{
			num = 2.05f;
		}
		if (rangeM > 0f)
		{
			return rangeM <= num;
		}
		return false;
	}

	public static Kind Classify(bool enabled, bool selfCaused, bool alreadyDeadByWounds, bool isFirearm, bool isDualWield, bool hasShotEvidence, bool hasMeleeEvidence, bool hasDamageBone)
	{
		if (!isFirearm && !isDualWield)
		{
			return Kind.Ignore;
		}
		if (!enabled)
		{
			if (!hasShotEvidence)
			{
				return Kind.PistolWhip;
			}
			return Kind.Gunshot;
		}
		if (selfCaused || alreadyDeadByWounds)
		{
			return Kind.Ignore;
		}
		if (hasShotEvidence)
		{
			return Kind.Gunshot;
		}
		if (hasMeleeEvidence)
		{
			return Kind.PistolWhip;
		}
		if (isDualWield)
		{
			if (!hasDamageBone)
			{
				return Kind.Ignore;
			}
			return Kind.Gunshot;
		}
		return Kind.PistolWhip;
	}
}
