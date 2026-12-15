namespace OutfitMod;

internal static class CaptiveRaidWitness07430
{
	public static bool WitnessedOnly = true;

	public static bool Skips(bool witnessedOnly, bool capturedSeen)
	{
		if (witnessedOnly)
		{
			return !capturedSeen;
		}
		return false;
	}
}
