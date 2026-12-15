using System;
using System.Globalization;

namespace OutfitMod;

internal static class PatrolRing
{
	public const float DefNear = 120f;

	public const float DefFar = 220f;

	public const float MinNear = 50f;

	public const float MaxNear = 400f;

	public const float MaxFar = 600f;

	public const float MinGap = 40f;

	public const int Tries = 16;

	public const int RearTries = 10;

	public static void Clamp(ref float near, ref float far)
	{
		if (float.IsNaN(near))
		{
			near = 120f;
		}
		if (float.IsNaN(far))
		{
			far = 220f;
		}
		near = Math.Max(50f, Math.Min(400f, near));
		far = Math.Max(near + 40f, Math.Min(600f, far));
	}

	public static double CamAngle(float yawDeg)
	{
		double y = (double)yawDeg * Math.PI / 180.0;
		return Math.Atan2(Math.Cos(y), 0.0 - Math.Sin(y));
	}

	public static double PickAngle(double camAngle, double u, bool behind)
	{
		if (!behind)
		{
			return u * Math.PI * 2.0;
		}
		return camAngle + Math.PI / 2.0 + u * Math.PI;
	}

	public static float Radius(float near, float far, double u)
	{
		return near + (float)u * (far - near);
	}

	public static bool Accept(float d, float near, float far)
	{
		if (d >= near * 0.85f)
		{
			return d <= far;
		}
		return false;
	}

	public static bool Behind(double camAngle, float dx, float dy)
	{
		return (double)dx * Math.Cos(camAngle) + (double)dy * Math.Sin(camAngle) < 0.0;
	}

	public static float FallbackFar(float near, float far)
	{
		return Math.Max(far, Math.Min(400f, far * 1.6f));
	}

	public static string Line(int n, string gang, float d, float near, float far, bool behind, bool fallback)
	{
		return "PATROL " + n + " " + gang + " riders on the road " + d.ToString("0", CultureInfo.InvariantCulture) + " m out (ring " + near.ToString("0", CultureInfo.InvariantCulture) + "-" + far.ToString("0", CultureInfo.InvariantCulture) + " m" + (fallback ? ", wider fallback" : "") + (behind ? ", behind the camera" : ", in front") + "), heading past you";
	}
}
