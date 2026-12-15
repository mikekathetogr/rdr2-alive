namespace WoundsMod;

public static class CardCloseRules
{
	public static string Reason(bool enabled, bool actionRunning, float movedM, int idleMs, float closeDistanceM, int autoCloseMs)
	{
		if (!enabled || actionRunning)
		{
			return null;
		}
		if (closeDistanceM > 0f && movedM > closeDistanceM)
		{
			return "you walked " + movedM.ToString("0.0") + " m away";
		}
		if (autoCloseMs > 0 && idleMs >= autoCloseMs)
		{
			return "no key for " + autoCloseMs / 1000 + " s";
		}
		return null;
	}
}
