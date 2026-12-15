using System.Collections.Generic;

namespace OutfitMod;

internal static class NoPostBan
{
	public const int DefaultDays = 3;

	public const long DayMinutes = 1440L;

	public static long DayOf(long gameMin)
	{
		if (gameMin <= 0)
		{
			return 0L;
		}
		return gameMin / 1440;
	}

	public static string Key(string district, string gang)
	{
		return district + "|" + gang;
	}

	public static string ExpiredLog(string np)
	{
		if (string.IsNullOrEmpty(np))
		{
			return "NO-POST expired";
		}
		int bar = np.IndexOf('|');
		if (bar <= 0 || bar >= np.Length - 1)
		{
			return "NO-POST expired: " + np;
		}
		string district = np.Substring(0, bar);
		string gang = np.Substring(bar + 1);
		int bar2 = gang.IndexOf('|');
		if (bar2 >= 0)
		{
			gang = gang.Substring(0, bar2);
		}
		return "NO-POST expired: " + gang + " back in " + district;
	}

	public static int StampMissing(List<string> noPost, Dictionary<string, long> since, long nowDay)
	{
		if (noPost == null || since == null || nowDay <= 0)
		{
			return 0;
		}
		int i = 0;
		foreach (string np in noPost)
		{
			if (!string.IsNullOrEmpty(np) && (!since.TryGetValue(np, out var start) || start <= 0))
			{
				since[np] = nowDay;
				i++;
			}
		}
		return i;
	}

	public static bool IsExpired(long startDay, long nowDay, int days)
	{
		if (startDay <= 0 || nowDay <= 0)
		{
			return false;
		}
		if (days < 0)
		{
			days = 0;
		}
		return nowDay >= startDay + days;
	}

	public static List<string> Expire(List<string> noPost, Dictionary<string, long> since, long nowDay, int days)
	{
		List<string> gone = new List<string>();
		if (noPost == null || nowDay <= 0)
		{
			return gone;
		}
		for (int i = 0; i < noPost.Count; i++)
		{
			string np2 = noPost[i];
			if (!string.IsNullOrEmpty(np2))
			{
				long start = 0L;
				since?.TryGetValue(np2, out start);
				if (IsExpired(start, nowDay, days))
				{
					gone.Add(np2);
				}
			}
		}
		foreach (string np in gone)
		{
			noPost.Remove(np);
			since?.Remove(np);
		}
		return gone;
	}

	public static void Add(List<string> noPost, Dictionary<string, long> since, string np, long nowDay)
	{
		if (noPost != null && !string.IsNullOrEmpty(np))
		{
			if (!noPost.Contains(np))
			{
				noPost.Add(np);
			}
			if (since != null && nowDay > 0 && (!since.TryGetValue(np, out var start) || start <= 0))
			{
				since[np] = nowDay;
			}
		}
	}

	public static bool IsBanned(List<string> noPost, Dictionary<string, long> since, string district, string gang, long nowDay, int days)
	{
		if (noPost == null)
		{
			return false;
		}
		string np = Key(district, gang);
		if (!noPost.Contains(np))
		{
			return false;
		}
		long start = 0L;
		since?.TryGetValue(np, out start);
		if (IsExpired(start, nowDay, days))
		{
			return false;
		}
		return true;
	}
}
