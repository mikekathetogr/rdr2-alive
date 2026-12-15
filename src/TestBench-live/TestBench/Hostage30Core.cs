using System;

namespace TestBench;

public static class Hostage30Core
{
	public const int Default = 30;

	public const int Min = 1;

	public const int Max = 40;

	public const int Batch = 5;

	public const int GapMs = 6000;

	public const int ReportExtraMs = 14000;

	public static int Count(string arg)
	{
		if (!int.TryParse(arg ?? "", out var result))
		{
			result = 30;
		}
		if (result >= 1)
		{
			if (result <= 40)
			{
				return result;
			}
			return 40;
		}
		return 1;
	}

	public static bool IsClean(string arg)
	{
		return string.Equals(arg, "clean", StringComparison.Ordinal);
	}

	public static int Batches(int n)
	{
		return (n + 5 - 1) / 5;
	}

	public static int BatchSize(int n, int index)
	{
		return Math.Min(5, n - index * 5);
	}

	public static int ReportAt(int n)
	{
		return (Batches(n) - 1) * 6000 + 14000;
	}

	public static string Warning(int n)
	{
		return "STRESS TEST: this row spawns " + n + " men and ties them all to your Hostage, in batches of " + 5 + " over about " + Batches(n) * 6000 / 1000 + " s, to see what the raised cap does to the frame time. Expect a busy screen and possible frame drops. The game's own ped limit is UNPROVEN: if fewer than " + n + " are tied, the report says how many. Do NOT run it in a mission or a town fight. About 2.5 minutes after Enter the men are released and sent away.";
	}

	public static string Report(int asked, int spawned, int tied, int alive, int worldPeds, int cap)
	{
		return "[HOSTAGE30] asked " + asked + ", spawned " + spawned + " (" + alive + " still alive), TIED by Hostage " + tied + ", not tied / refused " + Math.Max(0, alive - tied) + ", Hostage cap " + ((cap < 0) ? "?" : cap.ToString()) + ", world peds now " + worldPeds + ((spawned < asked) ? ". FEWER SPAWNED than asked: the game refused peds (engine ped pool, UNPROVEN) or the spawn queue was busy" : "") + ((tied < alive) ? ". Not tied = over the Hostage cap or the capture failed (a hint 'You can't handle more than N hostages' appears)" : "");
	}

	public static string CleanText(int released, int left)
	{
		return "[HOSTAGE30] clean: released " + released + " of Hostage's men, " + left + " left (dead / still held)";
	}
}
