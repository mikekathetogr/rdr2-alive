using System;

namespace HostageMod;

public static class RobEndingCore
{
	public enum End
	{
		WalkOff,
		Cover,
		KnockDown,
		Hogtie,
		Random_Marker
	}

	public enum CoverStep
	{
		Keep,
		EndLeft,
		EndTime
	}

	public static bool Enabled = true;

	public static string Ending = "Cover";

	public static float LeaveM = 25f;

	public static int MaxMs = 30000;

	public static float BackOffM = 6f;

	public static int KnockDownMs = 4000;

	public static int HogtieMs = 20000;

	public static End Parse(string s)
	{
		return (s ?? "").Trim().ToLowerInvariant() switch
		{
			"knockdown" => End.KnockDown, 
			"hogtie" => End.Hogtie, 
			"random" => End.Random_Marker, 
			"walkoff" => End.WalkOff, 
			_ => End.Cover, 
		};
	}

	public static End Choose(bool enabled, string setting, string releaseWhy, int roll)
	{
		if (!enabled)
		{
			return End.WalkOff;
		}
		if (!IsRobbery(releaseWhy))
		{
			return End.WalkOff;
		}
		End e = Parse(setting);
		if (e == End.Random_Marker)
		{
			if (roll % 2 != 0)
			{
				return End.KnockDown;
			}
			return End.Cover;
		}
		return e;
	}

	public static bool IsRobbery(string why)
	{
		string w = (why ?? "").Trim().ToLowerInvariant();
		if (!(w == "robbed"))
		{
			return w == "robbed and let go";
		}
		return true;
	}

	public static CoverStep Judge(int now, int startedAt, float dist, float leaveM, int maxMs)
	{
		if (dist >= leaveM)
		{
			return CoverStep.EndLeft;
		}
		if (now - startedAt >= maxMs || now < startedAt - 5000)
		{
			return CoverStep.EndTime;
		}
		return CoverStep.Keep;
	}

	public static void BackOffPoint(float mx, float my, float rx, float ry, float backM, out float x, out float y)
	{
		float dx = rx - mx;
		float dy = ry - my;
		float len = (float)Math.Sqrt(dx * dx + dy * dy);
		if (len < 0.1f)
		{
			x = rx + backM;
			y = ry;
		}
		else
		{
			x = rx + dx / len * backM;
			y = ry + dy / len * backM;
		}
	}
}
