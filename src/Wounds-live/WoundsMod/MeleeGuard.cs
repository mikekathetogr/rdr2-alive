using System;

namespace WoundsMod;

internal static class MeleeGuard
{
	public const int PrfSuppressLethalMelee = 31;

	public const int PrfPreventAllMeleeTakedowns = 36;

	public const int PcfDisableMeleeKnockout = 302;

	public const float DefaultBehindAngle = 110f;

	public const float DefaultRangeM = 2f;

	public static float BehindAngle(float targetHeadingDeg, float targetX, float targetY, float playerX, float playerY)
	{
		float num = playerX - targetX;
		float num2 = playerY - targetY;
		float num3 = (float)Math.Sqrt(num * num + num2 * num2);
		if (num3 < 0.01f)
		{
			return 0f;
		}
		float num4 = targetHeadingDeg * ((float)Math.PI / 180f);
		float num5 = 0f - (float)Math.Sin(num4);
		float num6 = (float)Math.Cos(num4);
		float num7 = (num * num5 + num2 * num6) / num3;
		if (num7 > 1f)
		{
			num7 = 1f;
		}
		if (num7 < -1f)
		{
			num7 = -1f;
		}
		return (float)(Math.Acos(num7) * 180.0 / Math.PI);
	}

	public static bool IsStealthBehind(float angleDeg, float distM, float behindAngleDeg, float rangeM)
	{
		if (distM <= rangeM)
		{
			return angleDeg >= behindAngleDeg;
		}
		return false;
	}

	public static bool ShouldSuppressLethal(bool noLethalMelee, bool holdingBlade, bool allowChoke, bool chokeContext)
	{
		if (!noLethalMelee || holdingBlade)
		{
			return false;
		}
		if (allowChoke && chokeContext)
		{
			return false;
		}
		return true;
	}

	public static bool ShouldDisableVanillaKnockout(bool noVanillaKo, bool allowChoke, bool pedIsChokeTarget)
	{
		if (!noVanillaKo)
		{
			return false;
		}
		if (allowChoke && pedIsChokeTarget)
		{
			return false;
		}
		return true;
	}
}
