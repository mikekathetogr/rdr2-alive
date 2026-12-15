namespace OutfitMod;

internal static class ArrestGiveUp
{
	public const int None = 0;

	public const int Bolted = 1;

	public const int OutOfSight = 2;

	public const int TooLong = 3;

	public static int Why(bool enabled, bool held, int bolts, int maxBolts, int unseenMs, int loseSightMs, int elapsedMs, int timeoutMs)
	{
		if (!enabled)
		{
			return 0;
		}
		if (maxBolts > 0 && bolts >= maxBolts)
		{
			return 1;
		}
		if (!held && loseSightMs > 0 && unseenMs >= loseSightMs)
		{
			return 2;
		}
		if (timeoutMs > 0 && elapsedMs >= timeoutMs)
		{
			return 3;
		}
		return 0;
	}

	public static string Text(int why, int bolts, int loseSightSec, int timeoutSec)
	{
		return why switch
		{
			1 => "gave up: he bolted " + bolts + " times", 
			2 => "gave up: out of sight " + loseSightSec + " s", 
			3 => "gave up: " + timeoutSec + " s and nobody came", 
			_ => "", 
		};
	}
}
