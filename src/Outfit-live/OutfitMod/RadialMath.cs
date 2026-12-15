using System;

namespace OutfitMod;

internal static class RadialMath
{
	public const double TwoPi = Math.PI * 2.0;

	public static int Wrap(int i, int n)
	{
		if (n > 0)
		{
			return (i % n + n) % n;
		}
		return 0;
	}

	public static double SliceAngle(int i, int n)
	{
		if (n > 0)
		{
			return (double)Wrap(i, n) * (Math.PI * 2.0) / (double)n;
		}
		return 0.0;
	}

	public static void SlicePos(int i, int n, float cx, float cy, float rx, float ry, out float x, out float y)
	{
		double a = SliceAngle(i, n);
		x = cx + rx * (float)Math.Sin(a);
		y = cy - ry * (float)Math.Cos(a);
	}

	public static int SliceFromVector(float dx, float dy, int n, float deadZone)
	{
		if (n <= 0)
		{
			return -1;
		}
		double len = Math.Sqrt((double)dx * (double)dx + (double)dy * (double)dy);
		if (len < (double)deadZone || len <= 1E-09)
		{
			return -1;
		}
		double a = Math.Atan2(dx, 0f - dy);
		if (a < 0.0)
		{
			a += Math.PI * 2.0;
		}
		double w = Math.PI * 2.0 / (double)n;
		return (int)Math.Floor((a + w / 2.0) / w) % n;
	}

	public static void SliceDir(int i, int n, out float dx, out float dy)
	{
		double a = SliceAngle(i, n);
		dx = (float)Math.Sin(a);
		dy = 0f - (float)Math.Cos(a);
	}

	public static int Step(int cur, int delta, int n)
	{
		return Wrap(cur + delta, n);
	}

	public static void Clamp(ref float x, ref float y, float max)
	{
		double len = Math.Sqrt((double)x * (double)x + (double)y * (double)y);
		if (len > (double)max && len > 1E-09)
		{
			float i = (float)((double)max / len);
			x *= i;
			y *= i;
		}
	}

	public static int SliceFromDigit(int digit, int n)
	{
		if (digit < 1 || digit > n)
		{
			return -1;
		}
		return digit - 1;
	}
}
