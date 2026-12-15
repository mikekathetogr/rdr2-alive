using System;

namespace OutfitMod;

internal static class SquadMap
{
	public static double Frac(long now, long left, long arrive)
	{
		if (arrive <= left)
		{
			return 1.0;
		}
		return Math.Max(0.0, Math.Min(1.0, (double)(now - left) / (double)(arrive - left)));
	}

	public static (float x, float y) At(float fx, float fy, float tx, float ty, double f)
	{
		return (x: (float)((double)fx + (double)(tx - fx) * f), y: (float)((double)fy + (double)(ty - fy) * f));
	}

	public static string Name(string squad, string target, bool there)
	{
		return squad + (there ? " at " : " -> ") + target;
	}

	public static bool Moved(float ox, float oy, float nx, float ny, float minM)
	{
		return (ox - nx) * (ox - nx) + (oy - ny) * (oy - ny) >= minM * minM;
	}
}
