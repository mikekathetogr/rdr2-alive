using System;

namespace OutfitMod;

public static class TieImmediately
{
	public static bool Enabled = true;

	public const float MaxDistM = 80f;

	public const float GoBonus = 100f;

	public static string Action(bool on, string coverFirstAction)
	{
		if (!on)
		{
			return coverFirstAction;
		}
		return "tie";
	}

	public static string ClaimSay(bool on, string crew, string target)
	{
		return (crew ?? "Your man") + (on ? " goes to tie " : " goes to cover ") + (target ?? "him") + ".";
	}

	public static string PendLog(bool on, int recheckMs)
	{
		if (!on)
		{
			return "your men weigh the grab every " + recheckMs + " ms, tie once the fight is over";
		}
		return "your man walks over and ties him now (no cover hold)";
	}

	public static float RangeM(bool on, float normal)
	{
		if (!on)
		{
			return normal;
		}
		return Math.Max(normal, 80f);
	}

	public static bool GrabNow(bool on, bool inRange, bool normalGrab)
	{
		if (!on)
		{
			return normalGrab;
		}
		return inRange;
	}

	public static bool StayOnJob(bool on, bool normalKeep)
	{
		return on || normalKeep;
	}

	internal static float Score(GrabIn g, bool on, out string parts)
	{
		if (!on)
		{
			return GrabRules.Score(g, out parts);
		}
		if (g == null || g.Dist > 80f)
		{
			parts = "out of reach (" + ((g == null) ? "?" : g.Dist.ToString("0")) + " m > " + 80f.ToString("0") + ")";
			return float.NaN;
		}
		int th = g.Threats;
		int ex = g.Exposure;
		g.Threats = 0;
		g.Exposure = 0;
		float maxDistM = GrabRules.MaxDistM;
		GrabRules.MaxDistM = 80f;
		float s = GrabRules.Score(g, out var baseParts);
		GrabRules.MaxDistM = maxDistM;
		g.Threats = th;
		g.Exposure = ex;
		if (float.IsNaN(s))
		{
			parts = baseParts;
			return s;
		}
		s += 100f;
		parts = "tie immediately +" + 100f.ToString("0") + " (no cover hold), " + baseParts;
		return s;
	}
}
