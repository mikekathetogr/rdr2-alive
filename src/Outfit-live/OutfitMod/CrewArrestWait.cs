namespace OutfitMod;

public static class CrewArrestWait
{
	public const int MaxWaitMs = 4500;

	public static bool ShouldWait(bool enabled, bool tied, bool clipBusy, int sinceTiedMs)
	{
		if (enabled && tied && clipBusy && sinceTiedMs >= 0)
		{
			return sinceTiedMs < 4500;
		}
		return false;
	}
}
