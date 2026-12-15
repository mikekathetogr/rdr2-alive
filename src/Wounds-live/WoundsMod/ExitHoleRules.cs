using System;

namespace WoundsMod;

internal static class ExitHoleRules
{
	public const int MaxPending = 64;

	public static float Frac(float x)
	{
		x -= (float)Math.Floor(x);
		return x;
	}

	public static bool Wants(bool vanillaMode, bool enabled, bool lodged, string exit, bool pellets, bool aliveAtHit)
	{
		return vanillaMode && enabled && !lodged && !string.IsNullOrEmpty(exit) && !pellets && aliveAtHit;
	}

	public static void Place(int zone, string entry, float lat, float h, out float u, out float v, out float rot)
	{
		bool flag = (entry ?? "").IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0;
		float num = ((zone <= 1) ? Frac(0.5f + Math.Max(-0.24f, Math.Min(0.24f, lat)) + (flag ? 0.5f : 0f)) : (flag ? 0.75f : 0.25f));
		v = ((zone == 0) ? Math.Max(0.05f, Math.Min(0.95f, h)) : 0.5f);
		float num2 = Math.Abs(h * 997f + lat * 131f) % 360f;
		u = Frac(num + 0.5f);
		rot = (num2 + 90f) % 360f;
	}
}
