namespace OutfitMod;

internal static class CampRun
{
	public const float DefaultRadiusM = 40f;

	public const float DefaultBlend = 3f;

	public const float MinLiftBlend = 2f;

	public static bool InZone(bool campSet, float dist2d, float radiusM, bool atHouse)
	{
		if (atHouse)
		{
			return true;
		}
		if (!campSet)
		{
			return false;
		}
		if (float.IsNaN(dist2d) || float.IsInfinity(dist2d) || dist2d < 0f)
		{
			return false;
		}
		if (float.IsNaN(radiusM) || float.IsInfinity(radiusM) || radiusM < 0f)
		{
			radiusM = 0f;
		}
		return dist2d <= radiusM;
	}

	public static bool ShouldLift(bool enabled, bool inZone, bool onFoot, bool alive, bool downed)
	{
		if (enabled && inZone && onFoot && alive)
		{
			return !downed;
		}
		return false;
	}

	public static float Blend(float requested)
	{
		if (float.IsNaN(requested) || float.IsInfinity(requested) || requested < 2f)
		{
			return 3f;
		}
		if (!(requested > 3f))
		{
			return requested;
		}
		return 3f;
	}
}
