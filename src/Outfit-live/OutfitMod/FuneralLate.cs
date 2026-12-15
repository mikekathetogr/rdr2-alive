using System;
using System.Globalization;

namespace OutfitMod;

internal static class FuneralLate
{
	public const bool DefaultPenalty = false;

	public static int SkipLoss(bool penalty, float baseLoss, bool liked, float likedMult)
	{
		if (!penalty)
		{
			return 0;
		}
		return Math.Max(0, (int)Math.Round(baseLoss * (liked ? likedMult : 1f)));
	}

	public static float GainMult(bool penalty, bool late, float lateMult)
	{
		if (!(penalty && late))
		{
			return 1f;
		}
		return lateMult;
	}

	public static bool NerveHit(bool penalty, int nerveHit)
	{
		if (penalty)
		{
			return nerveHit > 0;
		}
		return false;
	}

	public static string LateLine(string name, double hrs)
	{
		return "FUNERAL late: " + name + " not buried after " + Math.Round(hrs).ToString("0", CultureInfo.InvariantCulture) + "h - no penalty (FuneralLatePenalty=false), bury him any time for the full loyalty";
	}
}
