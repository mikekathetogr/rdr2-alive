using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class Aftermath07413
{
	public static bool Enabled = true;

	public static float MaxDistM = 1000f;

	public const float HardMaxM = 1000f;

	public const float MinCapM = 100f;

	public static float Cap()
	{
		return Math.Max(100f, Math.Min(1000f, MaxDistM));
	}

	public static float EffRange(float range)
	{
		if (!Enabled)
		{
			return range;
		}
		return Math.Min(range, Cap());
	}

	public static bool Allowed(float distM, float range)
	{
		return distM <= EffRange(range);
	}

	public static List<(string id, float x, float y, float z, string title)> Filter(List<(string id, float x, float y, float z, string title)> all, float px, float py, float range)
	{
		if (all == null || !Enabled)
		{
			return all;
		}
		List<(string, float, float, float, string)> r = new List<(string, float, float, float, string)>();
		foreach (var e in all)
		{
			double num = e.x - px;
			double dy = e.y - py;
			if (Allowed((float)Math.Sqrt(num * num + dy * dy), range))
			{
				r.Add(e);
			}
		}
		return r;
	}

	public static string CfgLine()
	{
		return "[AFTERMATH1KM] 0.7.413 Enabled=" + Enabled + " MaxDistM=" + (int)Cap() + " (aftermath markers / list / tracker never past " + (int)Cap() + " m; false = 0.7.412, range 2500 m)";
	}
}
