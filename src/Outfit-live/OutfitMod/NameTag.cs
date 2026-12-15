using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class NameTag
{
	public static readonly int R = 90;

	public static readonly int G = 210;

	public static readonly int B = 90;

	public static List<NameCand> Pick(IEnumerable<NameCand> all, float rangeM, int max)
	{
		List<NameCand> i = new List<NameCand>();
		if (all == null || max <= 0)
		{
			return i;
		}
		HashSet<int> seen = new HashSet<int>();
		foreach (NameCand c in all)
		{
			if (c != null && c.Ped != 0 && c.Exists && c.Alive && !string.IsNullOrWhiteSpace(c.Name) && !(c.Dist < 0f) && !(c.Dist > rangeM) && seen.Add(c.Ped))
			{
				i.Add(c);
			}
		}
		i.Sort((NameCand a, NameCand b) => a.Dist.CompareTo(b.Dist));
		if (i.Count > max)
		{
			i.RemoveRange(max, i.Count - max);
		}
		return i;
	}

	public static bool OnScreen(bool projected, float x, float y)
	{
		if (projected && x > 0.02f && x < 0.98f && y > 0.03f)
		{
			return y < 0.97f;
		}
		return false;
	}

	public static float Scale(float dist, float rangeM)
	{
		if (rangeM <= 0f)
		{
			return 0.3f;
		}
		float t = Math.Max(0f, Math.Min(1f, dist / rangeM));
		return 0.3f - 0.1f * t;
	}

	public static int Alpha(float dist, float rangeM)
	{
		if (rangeM <= 0f)
		{
			return 230;
		}
		float t = dist / rangeM;
		if (t <= 0.7f)
		{
			return 230;
		}
		if (t >= 1f)
		{
			return 0;
		}
		return (int)Math.Round(230f * (1f - (t - 0.7f) / 0.3f));
	}

	public static string Label(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return null;
		}
		string s = name.Replace("~", "").Trim();
		if (s.Length > 24)
		{
			s = s.Substring(0, 23) + ".";
		}
		if (s.Length != 0)
		{
			return s;
		}
		return null;
	}

	public static bool Show(bool enabled, bool dead, bool mission, bool fading, bool menuOpen)
	{
		if (enabled && !dead && !mission && !fading)
		{
			return !menuOpen;
		}
		return false;
	}
}
