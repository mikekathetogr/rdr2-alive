using System;

namespace OutfitMod;

internal static class PostTrip
{
	public const float Gallop = 3f;

	public const int GallopFlags = 0;

	public const float LegacyRun = 2f;

	public const float LegacyWalk = 1.2f;

	public const int LegacyFlags = 786603;

	public const float SkipFarM = 150f;

	public const int CheckMs = 500;

	public const int StuckMs = 8000;

	public const float StuckM = 3f;

	public const int MinSec = 5;

	public const int MaxSecCap = 600;

	public const float PaperMps = 14f;

	public static bool Enabled(int maxSec)
	{
		return maxSec > 0;
	}

	public static int ClampSec(int s)
	{
		if (s > 0)
		{
			return Math.Max(15, Math.Min(600, s));
		}
		return 0;
	}

	public static int TripMs(float distM, int maxSec)
	{
		int cap = Math.Max(5, ClampSec(maxSec)) * 1000;
		double ms = (double)(Math.Max(0f, distM) / 14f) * 1000.0 + 5000.0;
		return (int)Math.Max(5000.0, Math.Min(cap, ms));
	}

	public static int PaperMs(int now, int endAt, float distM, int maxSec)
	{
		int left = Math.Max(5000, endAt - now);
		int need = TripMs(distM, maxSec);
		return Math.Max(5000, Math.Min(left, need));
	}

	public static bool Due(int now, int endAt)
	{
		return now - endAt >= 0;
	}

	public static float Speed(bool gallop, float distM)
	{
		if (!gallop)
		{
			if (!(distM > 40f))
			{
				return 1.2f;
			}
			return 2f;
		}
		return 3f;
	}

	public static int Flags(bool gallop)
	{
		if (!gallop)
		{
			return 786603;
		}
		return 0;
	}

	public static PostTripState Start(int now, float distM, int maxSec)
	{
		return new PostTripState
		{
			Active = true,
			StartAt = now,
			EndAt = now + TripMs(distM, maxSec)
		};
	}

	public static bool Stuck(PostTripState s, int now, float x, float y)
	{
		if (!s.Tasked)
		{
			return true;
		}
		if (now - s.TaskAt < 8000)
		{
			return false;
		}
		float num = x - s.TaskX;
		float dy = y - s.TaskY;
		return Math.Sqrt(num * num + dy * dy) < 3.0;
	}

	public static void MarkTasked(PostTripState s, int now, float x, float y)
	{
		s.Tasked = true;
		s.TaskAt = now;
		s.TaskX = x;
		s.TaskY = y;
	}

	public static PostTripAct Step(PostTripState s, int now, float distSpot, float arriveM, float distMike, Func<bool> onScreen, bool skipOn, bool combat, float x, float y)
	{
		if (s == null || !s.Active)
		{
			return PostTripAct.None;
		}
		if (distSpot <= arriveM)
		{
			s.Active = false;
			return PostTripAct.Arrive;
		}
		if (combat)
		{
			return PostTripAct.None;
		}
		if (skipOn && now >= s.NextCheckAt)
		{
			s.NextCheckAt = now + 500;
			bool late = now >= s.EndAt;
			if ((distMike > 150f || late) && !onScreen())
			{
				s.Active = false;
				s.Skipped = true;
				return PostTripAct.Skip;
			}
		}
		if (!Stuck(s, now, x, y))
		{
			return PostTripAct.None;
		}
		return PostTripAct.Task;
	}

	public static string EtaText(int msLeft)
	{
		int s = Math.Max(1, (msLeft + 999) / 1000);
		if (s <= 5)
		{
			return "a few seconds";
		}
		if (s < 100)
		{
			return "about " + (s + 4) / 5 * 5 + " s";
		}
		return "about " + (s + 59) / 60 + " min";
	}
}
