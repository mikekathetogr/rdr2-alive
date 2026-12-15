using System;

namespace DownedMod.Core;

public static class Treat
{
	public static int Severity(int hp, int downedHp, WoundsInfo w)
	{
		float num = ((downedHp <= 0) ? 0f : Math.Max(0f, Math.Min(1f, (float)hp / (float)downedHp)));
		float num2 = 1f - num;
		if (w == null || !w.Valid)
		{
			return Clamp((int)Math.Round(15f + num2 * 60f));
		}
		return Clamp((int)Math.Round(num2 * 30f + (float)Math.Min(60, w.OrganScore) + Math.Max(0f, 60f - w.Blood) * 0.6f));
	}

	public static int AttemptsNeeded(int severity, TreatTuning k)
	{
		if (severity < k.OneTryBelow)
		{
			return 1;
		}
		if (severity < k.TwoTriesBelow)
		{
			return 2;
		}
		if (severity < k.ThreeTriesBelow)
		{
			return 3;
		}
		return 0;
	}

	public static int DurationMs(int severity, TreatTuning k)
	{
		return Math.Min(k.MaxMs, k.BaseMs + Math.Max(0, severity) * k.MsPerSeverity);
	}

	private static int Clamp(int v)
	{
		return Math.Max(0, Math.Min(100, v));
	}
}
