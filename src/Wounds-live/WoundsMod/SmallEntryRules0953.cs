using System;

namespace WoundsMod;

internal static class SmallEntryRules0953
{
	public static bool Enabled = true;

	public const float DefaultScale = 0.2f;

	public const float MinScale = 0.03f;

	public const float MaxScale = 1f;

	public const int DefaultSecondPassMs = 350;

	public const int MaxSecondPassMs = 1500;

	public const int MaxHolesPerZone = 12;

	public const int MaxPeds = 64;

	public const int MaxJobs = 128;

	public const int MaxJobsPerFrame = 4;

	public static float ClampScale(float s)
	{
		if (float.IsNaN(s) || float.IsInfinity(s))
		{
			return 0.2f;
		}
		return Math.Max(0.03f, Math.Min(1f, s));
	}

	public static int ClampSecondPass(int ms)
	{
		return Math.Max(0, Math.Min(1500, ms));
	}

	public static float SoakScale(bool on, float baseScale, float stepScale, int layers, float entryScale)
	{
		float num = Math.Min(1f, baseScale + stepScale * (float)layers);
		if (!on)
		{
			return num;
		}
		int num2 = Math.Max(1, layers);
		float val = Math.Min(1f, ClampScale(entryScale) + stepScale * (float)(num2 - 1));
		return Math.Min(num, val);
	}

	public static bool WantsHole(bool master, bool holes, bool repaintMode, bool pellets, bool noPart)
	{
		if (master && holes && !repaintMode && !pellets)
		{
			return !noPart;
		}
		return false;
	}

	public static void PlaceEntry(int zone, string entry, float lat, float h, out float u, out float v, out float rot)
	{
		bool flag = (entry ?? "").IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0;
		u = ((zone <= 1) ? ExitHoleRules.Frac(0.5f + Math.Max(-0.24f, Math.Min(0.24f, lat)) + (flag ? 0.5f : 0f)) : (flag ? 0.75f : 0.25f));
		v = ((zone == 0) ? Math.Max(0.05f, Math.Min(0.95f, h)) : 0.5f);
		rot = Math.Abs(h * 997f + lat * 131f) % 360f;
	}

	public static int Pass1Due(int now, int repaintDelayMs)
	{
		return now + repaintDelayMs;
	}

	public static int Pass2Due(int pass1Due, int secondPassMs)
	{
		if (secondPassMs > 0)
		{
			return pass1Due + secondPassMs;
		}
		return -1;
	}

	public static bool Due(int now, int due)
	{
		if (due >= 0)
		{
			return now - due >= 0;
		}
		return false;
	}

	public static bool ExitPainted(int exitDue, int prevFrameNow)
	{
		return prevFrameNow - exitDue >= 0;
	}

	public static string Line(bool pass, string text)
	{
		return "[SMALLENTRY-TEST] " + (pass ? "PASS" : "FAIL") + " " + text;
	}
}
