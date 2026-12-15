namespace OutfitMod;

internal static class RescuePlace
{
	public static string Why(float dPlayer, float dTownStore, float minFromPlayer, float townM)
	{
		if (dTownStore < townM)
		{
			return "inside a town (" + (int)dTownStore + " m from the store, need " + (int)townM + ")";
		}
		if (dPlayer >= 0f && dPlayer < minFromPlayer)
		{
			return "next to you (" + (int)dPlayer + " m, need " + (int)minFromPlayer + ")";
		}
		return null;
	}

	public static bool SpawnNow(float dPlayer, float minM, float radius)
	{
		if (dPlayer <= radius)
		{
			return dPlayer >= minM;
		}
		return false;
	}
}
