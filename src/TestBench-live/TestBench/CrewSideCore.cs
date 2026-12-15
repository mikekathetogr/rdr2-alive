using System;

namespace TestBench;

public static class CrewSideCore
{
	public sealed class Info
	{
		public bool CrewSide;

		public bool PlayerArrest;

		public string Line;
	}

	public static bool Enabled = true;

	public const float JumpM = 3.5f;

	public const int JumpMs = 800;

	public const int LogLines = 80;

	public const string CrewMark = "crew-side arrest: clips play on crew ped";

	public const string PlayerMarkA = "vanilla TASK_ARREST_PED issued (player";

	public const string PlayerMarkB = "arrest pair kept victim in place";

	public static bool Jumped(float dx, float dy, float dz, int dtMs, bool mounted)
	{
		if (mounted || dtMs < 0 || dtMs > 800)
		{
			return false;
		}
		return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz) > 3.5f;
	}

	public static Info ParseHostageLog(string text)
	{
		Info info = new Info();
		if (string.IsNullOrEmpty(text))
		{
			return info;
		}
		string[] array = text.Replace("\r\n", "\n").Split('\n');
		for (int i = Math.Max(0, array.Length - 80); i < array.Length; i++)
		{
			string text2 = array[i];
			if (text2.IndexOf("crew-side arrest: clips play on crew ped", StringComparison.Ordinal) >= 0)
			{
				info.CrewSide = true;
				info.Line = text2.Trim();
			}
			if (text2.IndexOf("vanilla TASK_ARREST_PED issued (player", StringComparison.Ordinal) >= 0 || (text2.IndexOf("arrest pair kept victim in place", StringComparison.Ordinal) >= 0 && text2.IndexOf("player was", StringComparison.Ordinal) >= 0 && text2.IndexOf("crew ped", StringComparison.Ordinal) < 0))
			{
				info.PlayerArrest = true;
				info.Line = text2.Trim();
			}
		}
		return info;
	}

	public static string Verdict(bool enabled, bool jumped, Info info)
	{
		if (!enabled)
		{
			return null;
		}
		if (jumped)
		{
			return "[CREWSIDE] FAIL: you were moved while your man tied him (a jump of " + 3.5f.ToString("0.0") + "+ m). The arrest ran on you.";
		}
		if (info != null && info.PlayerArrest)
		{
			return "[CREWSIDE] FAIL: Hostage.log shows the arrest ran on YOU (" + info.Line + ").";
		}
		if (info != null && info.CrewSide)
		{
			return "[CREWSIDE] PASS: your man tied him, you were not moved and no capture animation ran on you.";
		}
		return "[CREWSIDE] UNKNOWN: you were not moved, but Hostage.log has no crew-side line (Hostage 0.6.92 not installed, or [CrewHostages] CrewSideArrest=false).";
	}

	public static string Intro()
	{
		return "Also checks you are NOT moved or animated when your man ties him (Hostage 0.6.92): [CREWSIDE] PASS / FAIL in the status line and TestBench.log.";
	}
}
