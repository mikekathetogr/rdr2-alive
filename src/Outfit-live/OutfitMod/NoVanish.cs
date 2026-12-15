namespace OutfitMod;

internal static class NoVanish
{
	public static bool Seen(bool los, bool onScreen)
	{
		return los && onScreen;
	}

	public static bool CanRemove(bool exists, bool dead, float distM, bool los, bool onScreen, float farM)
	{
		if (exists && !dead)
		{
			if (!(distM >= farM))
			{
				return !Seen(los, onScreen);
			}
			return true;
		}
		return false;
	}

	public static bool StopWatching(bool exists, bool dead)
	{
		return !exists || dead;
	}
}
