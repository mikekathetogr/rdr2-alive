using System;

namespace WoundsMod;

internal static class LowBloodRules
{
	public static int ShockCap(float eff, float shockBlood, float runCapBlood, bool soften)
	{
		if (eff >= shockBlood)
		{
			return 3;
		}
		if (!soften)
		{
			return 1;
		}
		if (!(eff < runCapBlood))
		{
			return 2;
		}
		return 1;
	}

	public static bool Vision(float eff, float shockBlood, float visionBlood, bool soften)
	{
		if (!soften)
		{
			return eff < shockBlood;
		}
		return eff < Math.Min(shockBlood, visionBlood);
	}
}
