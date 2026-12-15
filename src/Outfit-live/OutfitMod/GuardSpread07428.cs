using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

public static class GuardSpread07428
{
	public static bool Enabled = true;

	public static float MinSpacingM = 2.5f;

	public const int Tries = 6;

	public const float FanRadiusMin = 5f;

	public const float FanRadiusMax = 9f;

	public static float ClampSpacing(float v)
	{
		if (!float.IsNaN(v))
		{
			if (!(v < 1f))
			{
				if (!(v > 6f))
				{
					return v;
				}
				return 6f;
			}
			return 1f;
		}
		return 2.5f;
	}

	public static float Dist(float ax, float ay, float bx, float by)
	{
		float num = ax - bx;
		float dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static bool Clear(float x, float y, IList<float[]> taken, float minM)
	{
		if (taken == null)
		{
			return true;
		}
		for (int i = 0; i < taken.Count; i++)
		{
			float[] t = taken[i];
			if (t != null && t.Length >= 2 && Dist(x, y, t[0], t[1]) < minM)
			{
				return false;
			}
		}
		return true;
	}

	public static void Fan(float cx, float cy, int i, int n, float startDeg, out float x, out float y)
	{
		if (n < 1)
		{
			n = 1;
		}
		double a = ((double)startDeg + 360.0 * (double)i / (double)n) * Math.PI / 180.0;
		float r = 5f + 4f * ((float)(i * 37 % 100) / 99f);
		x = cx + (float)Math.Cos(a) * r;
		y = cy + (float)Math.Sin(a) * r;
	}

	public static float Tightest(IList<float[]> pts)
	{
		float best = float.MaxValue;
		if (pts == null)
		{
			return best;
		}
		for (int i = 0; i < pts.Count; i++)
		{
			for (int j = i + 1; j < pts.Count; j++)
			{
				float d = Dist(pts[i][0], pts[i][1], pts[j][0], pts[j][1]);
				if (d < best)
				{
					best = d;
				}
			}
		}
		return best;
	}

	public static string Line(string captive, int guards, float tightest, int fans, int crowded)
	{
		return "[GUARDSPREAD] " + captive + ": " + guards + " guards, tightest gap " + ((tightest == float.MaxValue) ? "n/a" : tightest.ToString("0.0", CultureInfo.InvariantCulture)) + " m, " + fans + " on a fan point, " + crowded + " still crowded";
	}
}
