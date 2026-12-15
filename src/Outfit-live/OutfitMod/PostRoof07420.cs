using System;
using System.Globalization;

namespace OutfitMod;

public static class PostRoof07420
{
	public enum Step
	{
		None,
		Warp,
		Sideways,
		Respawn
	}

	public const string Switch = "[Posts] PostedRoofFix";

	public static bool Enabled = true;

	public const float DefaultNearM = 150f;

	public const float DefaultGapM = 3f;

	public static float NearM = 150f;

	public static float GapM = 3f;

	public static bool Applies(bool enabled, float distToPlayer, float nearM)
	{
		if (enabled && distToPlayer >= 0f)
		{
			return distToPlayer <= nearM;
		}
		return false;
	}

	public static bool IsRoof(bool haveGroundBelow, float feetZ, float groundBelowZ, float gap)
	{
		if (haveGroundBelow)
		{
			return feetZ - groundBelowZ > gap;
		}
		return false;
	}

	public static Step Next(bool onRoof, int failed)
	{
		if (onRoof)
		{
			if (failed > 0)
			{
				if (failed != 1)
				{
					return Step.Respawn;
				}
				return Step.Sideways;
			}
			return Step.Warp;
		}
		return Step.None;
	}

	public static bool Moved(float zBefore, float zAfter)
	{
		return Math.Abs(zBefore - zAfter) >= 1f;
	}

	public static string CfgLine()
	{
		return "[POSTROOF] cfg [Posts] PostedRoofFix=" + Enabled + " near=" + NearM.ToString("0", CultureInfo.InvariantCulture) + " m gap=" + GapM.ToString("0.0", CultureInfo.InvariantCulture) + " m (posted men near you that stand on a roof: warp, then sideways to street ground, then respawn on a street spot)";
	}
}
