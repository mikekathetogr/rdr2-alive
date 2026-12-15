namespace OutfitMod;

internal static class F2Cycle
{
	public static bool ToDistrictView(bool menuOpenOnGang, bool keep)
	{
		return menuOpenOnGang && keep;
	}

	public static string Next(bool panelOpen, bool viewIsDistricts, bool keep)
	{
		if (!panelOpen)
		{
			return "open";
		}
		if (viewIsDistricts)
		{
			return "closed";
		}
		if (!ToDistrictView(menuOpenOnGang: true, keep))
		{
			return "closed";
		}
		return "districts";
	}
}
