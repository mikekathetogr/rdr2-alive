namespace OutfitMod;

internal static class KillWeapon
{
	public const string FallNote = " (game said fall)";

	public static uint Pick(bool on, bool causeIsFall, bool killerHuman, uint recorded, uint inHand, uint unarmed)
	{
		if (!on || !causeIsFall || !killerHuman)
		{
			return 0u;
		}
		if (recorded != 0 && recorded != unarmed)
		{
			return recorded;
		}
		if (inHand != 0)
		{
			return inHand;
		}
		return recorded;
	}
}
