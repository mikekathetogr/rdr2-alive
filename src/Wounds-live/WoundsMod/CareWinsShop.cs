namespace WoundsMod;

internal static class CareWinsShop
{
	public static bool IsRealCare(bool dead, bool hasWoundsOrStabilized, bool downOrOut, bool restrained)
	{
		return dead || hasWoundsOrStabilized || downOrOut || restrained;
	}

	public static bool PedHidesShop(int ped, bool realCare)
	{
		return ped > 0 && realCare;
	}

	public static bool VisibleHidesShop(int visibleCount, int pKey, bool pKeyIsRealCare)
	{
		if (visibleCount <= 0)
		{
			return false;
		}
		if (pKey == -1)
		{
			return true;
		}
		if (pKey > 0)
		{
			return pKeyIsRealCare;
		}
		return false;
	}
}
