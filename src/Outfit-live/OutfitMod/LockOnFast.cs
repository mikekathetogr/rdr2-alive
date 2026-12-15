namespace OutfitMod;

internal static class LockOnFast
{
	public static bool On = true;

	public static int WindowMs = 120000;

	public static bool Skip(bool on, int anchor, bool groupShown, int lastFailAnchor, int lastFailAt, int now, int windowMs)
	{
		if (on && anchor != 0 && groupShown && anchor == lastFailAnchor && now - lastFailAt >= 0)
		{
			return now - lastFailAt < windowMs;
		}
		return false;
	}
}
