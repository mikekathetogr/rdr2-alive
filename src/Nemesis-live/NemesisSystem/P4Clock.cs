namespace NemesisSystem;

internal static class P4Clock
{
	internal static int TestDay;

	internal static long TestMin;

	internal static int Day()
	{
		if (TestDay == 0)
		{
			return GameDate.TodayKey();
		}
		return TestDay;
	}

	internal static long Min(NemesisMod m)
	{
		if (TestMin == 0L)
		{
			return m.GameMinutesNow();
		}
		return TestMin;
	}
}
