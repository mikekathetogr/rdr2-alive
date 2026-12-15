namespace TestBench;

public static class MissionFlip
{
	public static bool Enabled = true;

	public const int PollMs = 250;

	public const int ReminderMs = 60000;

	private static int _last = -1;

	private static int _lastAt;

	private static int _remindAt;

	public static string Decide(bool enabled, bool nowActive, int now)
	{
		if (!enabled)
		{
			return null;
		}
		if (_last == -1)
		{
			_last = (nowActive ? 1 : 0);
			_lastAt = now;
			_remindAt = now + 60000;
			return "first read: " + (nowActive ? "TRUE" : "false");
		}
		bool flag = _last == 1;
		if (flag != nowActive)
		{
			string text = Span(now - _lastAt);
			_last = (nowActive ? 1 : 0);
			_lastAt = now;
			_remindAt = now + 60000;
			return "FLIPPED " + (flag ? "true -> false" : "false -> TRUE") + " (was " + (flag ? "true" : "false") + " for " + text + ")";
		}
		if (nowActive && now - _remindAt >= 0)
		{
			_remindAt = now + 60000;
			return "still TRUE for " + Span(now - _lastAt);
		}
		return null;
	}

	public static void Reset()
	{
		_last = -1;
		_lastAt = 0;
		_remindAt = 0;
	}

	public static string Span(int ms)
	{
		if (ms >= 1000)
		{
			return ms / 1000 + " s";
		}
		return ms + " ms";
	}

	public static string Line(string what, string ctx)
	{
		return "[MISSIONFLIP] " + what + " | " + ctx;
	}
}
