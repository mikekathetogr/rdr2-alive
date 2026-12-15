using System;
using System.Globalization;

namespace TestBench;

public static class KillCmpCore
{
	public const string Step = "killcmp";

	public const string RowId = "killcmp";

	public const string ModeStep = "killmode";

	public const string ModeRowId = "killmode";

	public const int FirstKillAfterMs = 4000;

	public const int SecondKillGapMs = 3000;

	public const int PollMs = 500;

	public const int WatchMs = 22000;

	public static bool Enabled = true;

	public static readonly string[] Cycle = new string[4] { "legacy", "gunshot", "ragdoll", "both" };

	public static int Jobs()
	{
		return 3;
	}

	public static string Label()
	{
		return "Kill test: one man as me, one as crew";
	}

	public static string ModeLabel()
	{
		return "Kill test mode: next (legacy/gunshot/...)";
	}

	public static string StartNote()
	{
		return "kill-test";
	}

	public static string DoText()
	{
		return "Press Enter twice in open country. Two men and one crew shooter spawn. About 4 s later the first man is killed as YOU, 3 s after that the second as the CREW man, both through Wounds' real kill path. Watch the bodies: do they drop at once in a ragdoll, or does a death animation play? The status line and Wounds.log [KILLTEST] give the numbers. Run it once per mode (use the next row to change the mode). Nothing is written to a body after it is dead.";
	}

	public static string SeeText()
	{
		return "Two lines, one per kill: ME / CREW, the mode, PASS or FAIL-ANIM / FAIL-FELL / FAIL-ALIVE, whether he ragdolled (before the kill / at death / never), ms until dead, metres fallen before dead, and the death cause hash (0xCDC174B0 = WEAPON_FALL). PASS = ragdoll and dead before he fell half a metre. UNTESTED until you run it.";
	}

	public static string ModeDoText()
	{
		return "Press Enter. Wounds' kill mode changes in memory only (Wounds.ini is never edited, it resets when the game restarts). Order: legacy (the old kill), gunshot (0.9.9.44 damage call), ragdoll (0.9.9.45 lethal-frame ragdoll), both. Needs Wounds 0.9.9.44+ (ragdoll / both need 0.9.9.45).";
	}

	public static string ModeSeeText()
	{
		return "The line says the mode now in force. Then run the kill test row and compare the lines per mode.";
	}

	public static string WatchIntro()
	{
		return "Watching: men spawned. Killing the first as you in a few seconds...";
	}

	public static string FailHook(string why)
	{
		return "FAIL: Wounds' kill hook did not answer (" + (why ?? "no reply") + "). Needs Wounds 0.9.9.44+ with [TestBenchHook] Enabled.";
	}

	public static string FailTimeout()
	{
		return "FAIL: Wounds gave no [KILLTEST] result in time. See Wounds.log.";
	}

	public static bool IsOk(string reply)
	{
		return reply?.StartsWith("ok", StringComparison.Ordinal) ?? false;
	}

	public static bool HookMissing(string reply)
	{
		if (reply != null && reply.IndexOf("test hook not found", StringComparison.OrdinalIgnoreCase) < 0 && !reply.StartsWith("unknown", StringComparison.OrdinalIgnoreCase))
		{
			return reply.IndexOf("hook disabled", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	public static string Field(string line, string key)
	{
		if (string.IsNullOrEmpty(line))
		{
			return null;
		}
		string text = key + "=";
		int num = 0;
		while (num < line.Length)
		{
			int num2 = line.IndexOf(text, num, StringComparison.Ordinal);
			if (num2 < 0)
			{
				return null;
			}
			if (num2 == 0 || line[num2 - 1] == ' ')
			{
				int num3 = num2 + text.Length;
				int num4 = line.IndexOf(' ', num3);
				if (num4 >= 0)
				{
					return line.Substring(num3, num4 - num3);
				}
				return line.Substring(num3);
			}
			num = num2 + 1;
		}
		return null;
	}

	public static string FindLine(string results, int ped)
	{
		if (string.IsNullOrEmpty(results))
		{
			return null;
		}
		string[] array = results.Split(new string[1] { " || " }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			if (text.Contains("[KILLTEST]") && Field(text, "ped") == ped.ToString(CultureInfo.InvariantCulture))
			{
				return text.Trim();
			}
		}
		return null;
	}

	public static string Summarize(string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return "no result";
		}
		string text = (Field(line, "who") ?? "?").ToUpperInvariant();
		string text2 = Field(line, "mode") ?? "?";
		string text3 = Field(line, "verdict") ?? "?";
		string text4 = Field(line, "ragdoll") ?? "?";
		int num = line.IndexOf("ragdoll=", StringComparison.Ordinal);
		if (num >= 0 && text4 == "after-death")
		{
			int num2 = line.IndexOf(" deadAtMs=", num, StringComparison.Ordinal);
			if (num2 > num)
			{
				text4 = line.Substring(num + 8, num2 - num - 8);
			}
		}
		string text5 = Field(line, "deadAtMs") ?? "?";
		string text6 = Field(line, "dropAtDeadM") ?? "?";
		string text7 = Field(line, "cause") ?? "?";
		string text8 = Field(line, "animFlag") ?? "?";
		return text + " [" + text2 + "] " + text3 + " | " + text8 + ", ragdoll " + text4 + ", dead at " + text5 + " ms, fell " + text6 + " m, cause " + text7;
	}

	public static string NextMode(string statusReply)
	{
		string text = Field(statusReply, "override");
		int num = Array.IndexOf(Cycle, text ?? "");
		if (num < 0)
		{
			return Cycle[0];
		}
		return Cycle[(num + 1) % Cycle.Length];
	}

	public static string ModeLine(string reply)
	{
		return "Kill mode: " + (reply ?? "no reply");
	}
}
