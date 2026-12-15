using System;

namespace TestBench;

public static class SquadLeaveCore
{
	public enum Verdict
	{
		Keep,
		Reissue,
		Delete,
		LetGo
	}

	public static bool Enabled = true;

	public const int TickMs = 1000;

	public const int ReissueMs = 6000;

	public const int LeaveTimeoutMs = 60000;

	public const int LeaveDistM = 90;

	public const int DeleteFarM = 60;

	public const float WalkSpeed = 1.6f;

	public static float[] Target(float px, float py, float mx, float my, float fallbackHeadingDeg)
	{
		double num = mx - px;
		double num2 = my - py;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 < 0.5)
		{
			double num4 = (double)fallbackHeadingDeg * Math.PI / 180.0;
			num = 0.0 - Math.Sin(num4);
			num2 = Math.Cos(num4);
			num3 = 1.0;
		}
		return new float[2]
		{
			(float)((double)px + num / num3 * 90.0),
			(float)((double)py + num2 / num3 * 90.0)
		};
	}

	public static float[] FanTarget(float px, float py, float mx, float my, float headingDeg, int index, int count)
	{
		float[] array = Target(px, py, mx, my, headingDeg);
		if (count <= 1)
		{
			return array;
		}
		double num = ((double)index / (double)(count - 1) - 0.5) * 70.0 * Math.PI / 180.0;
		double num2 = array[0] - px;
		double num3 = array[1] - py;
		double num4 = Math.Cos(num);
		double num5 = Math.Sin(num);
		return new float[2]
		{
			(float)((double)px + num2 * num4 - num3 * num5),
			(float)((double)py + num2 * num5 + num3 * num4)
		};
	}

	public static Verdict Decide(bool exists, bool dead, bool free, float distM, bool onScreen, int elapsedMs, int sinceOrderMs)
	{
		if (!exists || dead)
		{
			return Verdict.LetGo;
		}
		if (!free)
		{
			return Verdict.LetGo;
		}
		if (distM >= 60f && !onScreen)
		{
			return Verdict.Delete;
		}
		if (elapsedMs >= 60000)
		{
			if (!(distM >= 30f) || onScreen)
			{
				return Verdict.LetGo;
			}
			return Verdict.Delete;
		}
		if (sinceOrderMs >= 6000)
		{
			return Verdict.Reissue;
		}
		return Verdict.Keep;
	}

	public static string Tail(int walking)
	{
		if (walking > 0)
		{
			return " " + walking + " walk off and are removed once out of sight.";
		}
		return "";
	}

	public static string StartLog(int n)
	{
		return "[SQUADLEAVE] " + n + " ex-riders walk away from you (" + 90 + " m), removed when " + 60 + " m off screen";
	}

	public static string EndLog(string name, int ped, string why)
	{
		return "[SQUADLEAVE] " + name + " ped=" + ped + ": " + why;
	}
}
