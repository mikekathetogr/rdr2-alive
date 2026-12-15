using System;
using System.Globalization;

namespace HostageMod;

public static class GritOddsCore
{
	public static bool Enabled = true;

	public static bool AdrenalineFade = true;

	public static bool TestCountRiders = false;

	public const int PoolDefault = 30;

	public const int PersonalityPctDefault = 60;

	public const int MinSideDefault = 2;

	public const int AdvantagePctDefault = 50;

	public const int FadeFloorPctDefault = 40;

	public const int P32Default = 25;

	public const int P21Default = 50;

	public const int P31Default = 80;

	public const int P51Default = 100;

	public static int Pool = 30;

	public static int PersonalityPct = 60;

	public static int MinSide = 2;

	public static int AdvantagePct = 50;

	public static int FadeFloorPct = 40;

	public static int P32 = 25;

	public static int P21 = 50;

	public static int P31 = 80;

	public static int P51 = 100;

	public static float TraitMax => (float)(ClampPool(Pool) * ClampPct(PersonalityPct)) / 100f;

	public static float NumbersCap => (float)(ClampPool(Pool) * (100 - ClampPct(PersonalityPct))) / 100f;

	public static int ClampPool(int v)
	{
		if (v >= 0)
		{
			if (v <= 60)
			{
				return v;
			}
			return 60;
		}
		return 0;
	}

	public static int ClampPct(int v)
	{
		if (v >= 0)
		{
			if (v <= 100)
			{
				return v;
			}
			return 100;
		}
		return 0;
	}

	public static int ClampSide(int v)
	{
		if (v >= 2)
		{
			if (v <= 20)
			{
				return v;
			}
			return 20;
		}
		return 2;
	}

	public static float TraitPoints(string personality)
	{
		if (!Enabled || !PersonalityCore.Enabled)
		{
			return 0f;
		}
		if (personality == "coward")
		{
			return 0f - TraitMax;
		}
		if (personality == "stubborn")
		{
			return TraitMax;
		}
		return 0f;
	}

	public static float Frac(float ratio)
	{
		float a = (float)ClampPct(P32) / 100f;
		float b = (float)ClampPct(P21) / 100f;
		float c = (float)ClampPct(P31) / 100f;
		float d = (float)ClampPct(P51) / 100f;
		if (ratio <= 1f)
		{
			return 0f;
		}
		if (ratio >= 5f)
		{
			return d;
		}
		if (ratio >= 3f)
		{
			return c + (d - c) * (ratio - 3f) / 2f;
		}
		if (ratio >= 2f)
		{
			return b + (c - b) * (ratio - 2f);
		}
		if (ratio >= 1.5f)
		{
			return a + (b - a) * (ratio - 1.5f) / 0.5f;
		}
		return a * (ratio - 1f) / 0.5f;
	}

	public static float NumbersPoints(int mine, int his)
	{
		if (!Enabled || mine < 0 || his < 1)
		{
			return 0f;
		}
		int big = Math.Max(mine, his);
		int small = Math.Max(1, Math.Min(mine, his));
		if (big < ClampSide(MinSide) || big == small)
		{
			return 0f;
		}
		float pts = NumbersCap * Frac((float)big / (float)small);
		if (mine > his)
		{
			return 0f - pts;
		}
		return pts * (float)ClampPct(AdvantagePct) / 100f;
	}

	public static float AdrenalineScale(float frac)
	{
		if (!Enabled || !AdrenalineFade)
		{
			return 1f;
		}
		float val = (float)ClampPct(FadeFloorPct) / 100f;
		float f = ((frac < 0f) ? 1f : Math.Max(0f, Math.Min(1f, frac)));
		return Math.Max(val, f);
	}

	public static string Parts(string personality, int mine, int his, float trait, float numbers)
	{
		string t = ((trait != 0f) ? personality : "normal") + " " + trait.ToString("+0;-0;0", CultureInfo.InvariantCulture);
		string i = ((mine < 0) ? "numbers n/a" : ("numbers " + mine + " v " + his + " " + numbers.ToString("+0.#;-0.#;0", CultureInfo.InvariantCulture)));
		return "personality " + t + ", " + i;
	}
}
