namespace OutfitMod;

internal static class PostCarryGuard
{
	internal static bool CarriedState(int state)
	{
		if ((state < 4 || state > 9) && state != 11)
		{
			return state == 12;
		}
		return true;
	}

	internal static bool MayTask(bool exists, bool dead, int carriableState, bool hasCarrier)
	{
		if (exists && !dead && !hasCarrier)
		{
			return !CarriedState(carriableState);
		}
		return false;
	}
}
