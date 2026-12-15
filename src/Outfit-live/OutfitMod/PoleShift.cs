using System;

namespace OutfitMod;

internal static class PoleShift
{
	public static bool Enabled = true;

	public static float Right = 0.7f;

	public const float DefaultRight = 0.7f;

	public const float RightMin = -2f;

	public const float RightMax = 2f;

	public static float ClampRight(float r)
	{
		return Math.Max(-2f, Math.Min(2f, r));
	}

	public static float AppliedRight()
	{
		return AppliedRight(Enabled, Right);
	}

	public static float AppliedRight(bool enabled, float right)
	{
		if (!enabled)
		{
			return 0f;
		}
		return right;
	}

	public static float Facing(float poleX, float poleY, float centerX, float centerY)
	{
		return (float)(Math.Atan2(0f - (centerX - poleX), centerY - poleY) * 180.0 / Math.PI);
	}

	public static void Spot(float poleX, float poleY, float back, float right, float centerX, float centerY, out float x, out float y, out float heading)
	{
		heading = Facing(poleX, poleY, centerX, centerY);
		double num = (double)heading * Math.PI / 180.0;
		float fx = (float)(0.0 - Math.Sin(num));
		float fy = (float)Math.Cos(num);
		float rx = (float)Math.Cos(num);
		float ry = (float)Math.Sin(num);
		x = poleX + fx * back + rx * right;
		y = poleY + fy * back + ry * right;
	}

	public static float Dist2(float ax, float ay, float bx, float by)
	{
		float num = ax - bx;
		float dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}
}
