using System;

namespace OutfitMod;

internal static class Patrol0912
{
	public const int Points = 6;

	public static float Radius(float wantM, float roamM, float leashMult)
	{
		return Math.Max(10f, Math.Min(wantM, roamM * leashMult * 0.9f));
	}

	public static double StartAngle(string id)
	{
		uint h = 2166136261u;
		string text = id ?? "";
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		return (double)(h % 360) * Math.PI / 180.0;
	}

	public static void Point(float cx, float cy, float r, int leg, string id, out float x, out float y)
	{
		double a = StartAngle(id) + (double)((leg % 6 + 6) % 6) * (Math.PI / 3.0);
		x = cx + (float)(Math.Cos(a) * (double)r);
		y = cy + (float)(Math.Sin(a) * (double)r);
	}

	public static bool Roll(int pct, int rnd0to99)
	{
		if (pct > 0)
		{
			return rnd0to99 < pct;
		}
		return false;
	}
}
