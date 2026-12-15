namespace TestBench;

public static class TieAllCore
{
	public sealed class Snap
	{
		public int Living;

		public int Hogtied;

		public int Dead;

		public int DownOrHeld;

		public bool HookFired;

		public bool HookOk;

		public string HookWhy;
	}

	public const string Step = "tieall";

	public const string RowId = "tieall";

	public const int WatchMs = 90000;

	public const int HookAfterMs = 4000;

	public static bool Enabled = true;

	public static int Jobs()
	{
		return 4;
	}

	public static string Label()
	{
		return "Tie them all after a fight";
	}

	public static string StartNote()
	{
		return "tie-them-all-after-a-fight";
	}

	public static string DoText()
	{
		return "Press Enter twice. Open country or a quiet street. Two armed test riders and two armed enemies spawn (Cattleman in hand). Stand back and watch. When they have given up or gone down, this row fires Outfit's F3 Tie them all up order (or you can hold that F3 row yourself). Outfit.ini is not edited. UNTESTED until you run this row.";
	}

	public static string SeeText()
	{
		return "Every living surrendered or downed man is hogtied by a crew man. Dead bodies are left alone. Status line + TestBench.log [TIEALL] show PASS or FAIL. UNTESTED until you run this row.";
	}

	public static string WatchIntro()
	{
		return "Watch: they give up or go down, then the crew hogtie every living one. A dead body is never touched.";
	}

	public static string PassText()
	{
		return "[TIEALL] PASS: the crew hogtied every living surrendered or downed man nearby.";
	}

	public static string FailText()
	{
		return "[TIEALL] FAIL: a surrendered or downed man was still not hogtied.";
	}

	public static string FailDeadOnly()
	{
		return "[TIEALL] FAIL: they were killed. A body is never touched.";
	}

	public static string FailHook(string why)
	{
		return "[TIEALL] FAIL: Outfit did not take the order (" + (why ?? "no hook") + "). Needs Outfit 0.7.339+.";
	}

	public static string FailNone()
	{
		return "[TIEALL] FAIL: nobody gave up or went down in time.";
	}

	public static bool ReadyForHook(bool anyGaveOrDown, int sinceMs)
	{
		if (anyGaveOrDown)
		{
			return sinceMs >= 4000;
		}
		return false;
	}

	public static string Judge(Snap s)
	{
		if (s == null)
		{
			return "FAIL: no scene.";
		}
		if (s.Living == 0 && s.Dead > 0 && s.Hogtied == 0)
		{
			return "FAIL: " + FailDeadOnly();
		}
		if (s.HookFired && !s.HookOk)
		{
			return "FAIL: " + FailHook(s.HookWhy);
		}
		if (s.Living > 0 && s.Hogtied >= s.Living && s.Hogtied > 0)
		{
			return "PASS: " + PassText();
		}
		return null;
	}

	public static string TimeoutText(Snap s)
	{
		if (s != null && s.Living > 0 && s.Hogtied < s.Living)
		{
			return FailText();
		}
		if (s != null && s.Living == 0 && s.Dead > 0)
		{
			return FailDeadOnly();
		}
		return FailNone();
	}
}
