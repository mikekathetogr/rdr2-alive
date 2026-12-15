namespace OutfitMod;

internal static class GunKeep
{
	public static bool KeepsHis(bool on, string why)
	{
		if (on)
		{
			if (!(why == "arm"))
			{
				return why == "hand";
			}
			return true;
		}
		return false;
	}

	public static string SayLine(bool on, string man, string gun)
	{
		if (!on)
		{
			return man + " takes your " + gun + ".";
		}
		return man + " gets a " + gun + " of his own. You keep yours.";
	}
}
