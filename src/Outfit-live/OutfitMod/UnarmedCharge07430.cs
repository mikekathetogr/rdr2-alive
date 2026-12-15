namespace OutfitMod;

internal static class UnarmedCharge07430
{
	public static bool Enabled = true;

	public const float ChargeM = 12f;

	public const int WindowMs = 6000;

	public static string Signal(bool enabled, bool gun, bool surrendered, bool fleeing, float nearestM, bool inCombatWithUs)
	{
		if (!enabled || gun || surrendered || fleeing || !inCombatWithUs)
		{
			return null;
		}
		if (!(nearestM <= 12f))
		{
			return null;
		}
		return "charged us unarmed";
	}

	public static bool Exempt(bool enabled, bool surrendered, bool fleeing, bool gun, int chargeAgeMs)
	{
		if (enabled && !surrendered && !fleeing && !gun && chargeAgeMs >= 0)
		{
			return chargeAgeMs <= 6000;
		}
		return false;
	}
}
