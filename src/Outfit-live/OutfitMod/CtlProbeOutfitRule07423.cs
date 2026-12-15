using System;

namespace OutfitMod;

internal static class CtlProbeOutfitRule07423
{
	public static bool GiveUp(bool enabled, bool everOn, int offSamples, int minOffSamples)
	{
		if (enabled && !everOn)
		{
			return offSamples >= Math.Max(1, minOffSamples);
		}
		return false;
	}
}
