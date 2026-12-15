using System;

namespace WoundsMod;

public static class BleedVisualRules0957
{
	public static bool Enabled = true;

	public const int DefaultMinLayers = 1;

	public const int MaxMinLayers = 8;

	public static int ClampMinLayers(int v)
	{
		if (v < 0)
		{
			return 0;
		}
		if (v > 8)
		{
			return 8;
		}
		return v;
	}

	public static bool IsGunshot(string caliber)
	{
		if (string.IsNullOrEmpty(caliber))
		{
			return false;
		}
		switch (caliber)
		{
		case "SmallPistol":
		case "HeavyRevolver":
		case "Repeater":
		case "Rifle":
		case "Sniper":
		case "Shotgun":
			return true;
		default:
			return false;
		}
	}

	public static bool IsSurface(WoundType t)
	{
		if (t == WoundType.Head || (uint)(t - 9) <= 3u)
		{
			return true;
		}
		return false;
	}

	public static bool WantsForcedLayer(bool enabled, bool gunshot, bool open, int layers, int minLayers, int maxLayers)
	{
		if (!enabled || !gunshot || !open)
		{
			return false;
		}
		int num = Math.Min(ClampMinLayers(minLayers), Math.Max(0, maxLayers));
		return layers < num;
	}

	public static bool WantsEarlyPack(bool enabled, bool gunshot, bool open, float packAtPct, bool alreadyPacked, int layers)
	{
		if (!enabled || !gunshot || !open || alreadyPacked)
		{
			return false;
		}
		if (!(packAtPct > 0f))
		{
			return false;
		}
		return layers >= 1;
	}

	public static bool ReplaceDripPick(bool enabled, bool candGunshot, bool candSurface, float candBleed, bool haveBest, bool bestGunshot, bool bestSurface, float bestBleed)
	{
		if (!haveBest)
		{
			return candBleed > bestBleed;
		}
		if (enabled)
		{
			bool flag = candGunshot && candSurface;
			bool flag2 = bestGunshot && bestSurface;
			if (flag != flag2)
			{
				return flag;
			}
		}
		return candBleed > bestBleed;
	}

	public static bool WoundOk(int layers, int minLayers, string packName, bool packed)
	{
		if (layers < Math.Min(ClampMinLayers(minLayers), 8))
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(packName) && !packed)
		{
			return false;
		}
		return true;
	}

	public static string Line(bool ok, string text)
	{
		return "[BLEEDVIS-TEST] " + (ok ? "PASS " : "FAIL ") + text;
	}
}
