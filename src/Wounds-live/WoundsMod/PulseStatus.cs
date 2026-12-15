namespace WoundsMod;

internal static class PulseStatus
{
	public const string Awake = "awake";

	public const string Downed = "downed";

	public const string NoPulse = "no-pulse";

	public const string DeadFinal = "dead-final";

	public static string Of(bool exists, bool isDead, bool revivable, string bodyState)
	{
		if (isDead && revivable)
		{
			return "no-pulse";
		}
		if (isDead)
		{
			return "dead-final";
		}
		switch ((bodyState ?? "").Trim().ToLowerInvariant())
		{
		case "dead":
			return "dead-final";
		case "downed":
		case "writhing":
		case "unconscious":
		case "lfd":
		case "dazed":
			return "downed";
		default:
			return "awake";
		}
	}

	public static bool MayRevive(bool exists, bool isDead, bool revivable, string cprBlocker)
	{
		if (!exists || !isDead || !revivable)
		{
			return false;
		}
		return string.IsNullOrEmpty(cprBlocker);
	}
}
