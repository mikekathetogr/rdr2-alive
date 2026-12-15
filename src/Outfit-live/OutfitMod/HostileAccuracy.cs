using System;

namespace OutfitMod;

internal static class HostileAccuracy
{
	public static int Scale(int baseAcc, float scale)
	{
		if (float.IsNaN(scale) || scale < 0f)
		{
			scale = 0f;
		}
		if (scale > 1f)
		{
			scale = 1f;
		}
		int b = Math.Max(0, Math.Min(100, baseAcc));
		return Math.Max(0, Math.Min(100, (int)Math.Round((float)b * scale, MidpointRounding.AwayFromZero)));
	}

	public static int Ability(int acc)
	{
		return (acc >= 30) ? 1 : 0;
	}
}
