using System;

namespace OutfitMod;

internal static class HoldFire07396
{
	public enum Act
	{
		Fire,
		SideStep,
		Advance,
		NoShot,
		TooFar
	}

	public static bool Enabled = true;

	public static float RepositionM = 8f;

	public const int ExecWindowMs = 45000;

	public const int BurstMs = 3000;

	public const int RegapMs = 150;

	public const int NoLosGraceMs = 1500;

	public const int SideStepMs = 5000;

	public const string LogTag = "[HOLDFIRE]";

	public static Act Decide(bool los, float d, float maxFireM, float moved, float repositionM, int losLostMs, bool stepsLeft)
	{
		float room = repositionM - moved;
		if (los)
		{
			if (d <= maxFireM)
			{
				return Act.Fire;
			}
			if (!(room > 0.75f && stepsLeft))
			{
				return Act.TooFar;
			}
			return Act.Advance;
		}
		if (losLostMs < 1500)
		{
			return Act.Fire;
		}
		if (!(repositionM >= 0.75f && stepsLeft))
		{
			return Act.NoShot;
		}
		return Act.SideStep;
	}

	public static void SideStepPoint(float ax, float ay, float tx, float ty, float repositionM, int side, out float px, out float py)
	{
		float dx = tx - ax;
		float dy = ty - ay;
		float i = (float)Math.Sqrt(dx * dx + dy * dy);
		if (i < 0.1f)
		{
			dx = 1f;
			dy = 0f;
			i = 1f;
		}
		dx /= i;
		dy /= i;
		float len = Math.Max(0f, repositionM) * 0.9f;
		px = ax + (0f - dy) * (float)side * len;
		py = ay + dx * (float)side * len;
	}

	public static void AdvancePoint(float ax, float ay, float tx, float ty, float repositionM, float keepM, out float px, out float py)
	{
		float dx = tx - ax;
		float dy = ty - ay;
		float i = (float)Math.Sqrt(dx * dx + dy * dy);
		if (i < 0.1f)
		{
			px = ax;
			py = ay;
		}
		else
		{
			float step = Math.Max(0f, Math.Min(repositionM * 0.9f, i - keepM));
			px = ax + dx / i * step;
			py = ay + dy / i * step;
		}
	}

	public static bool WithinLimit(float maxDriftM, float repositionM)
	{
		return maxDriftM <= Math.Max(0f, repositionM) + 1.5f;
	}

	public static int EffectiveExecWindowMs()
	{
		if (!Enabled)
		{
			return 10000;
		}
		return 45000;
	}

	public static string NoShotSay(string name)
	{
		return name + ": \"No clear shot from here.\"";
	}

	public static string TooFarSay(string name)
	{
		return name + ": \"Too far from here - not walking in.\"";
	}

	public static string CfgLine()
	{
		return "[HOLDFIRE] [Crew] HoldPositionFire=" + (Enabled ? "on" : "OFF (= 0.7.394)") + " reposition <= " + RepositionM.ToString("0.#") + " m, Execute window " + EffectiveExecWindowMs() + " ms";
	}
}
