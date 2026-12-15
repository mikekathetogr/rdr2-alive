using System;

namespace OutfitMod;

internal static class PromptPlacePolicy
{
	public static bool RetryLockOnGroup(string mode, bool allFailed, int anchorPed, int group, int groupPage, int lastTriedGroup, int nowMs, int failedAtMs, int minGapMs)
	{
		if (!string.Equals(mode, "auto", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!allFailed || anchorPed == 0 || group == 0 || groupPage < 0)
		{
			return false;
		}
		if (group == lastTriedGroup)
		{
			return false;
		}
		if (nowMs - failedAtMs < minGapMs)
		{
			return false;
		}
		return true;
	}
}
