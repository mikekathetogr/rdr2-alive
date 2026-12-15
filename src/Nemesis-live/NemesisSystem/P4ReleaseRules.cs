namespace NemesisSystem;

internal static class P4ReleaseRules
{
	public const int DownMs = 2500;

	public const int EveryMs = 500;

	public static bool Releasable(OurRole r)
	{
		if (r == OurRole.None || r == OurRole.Crew || r == OurRole.HiredGun || r == OurRole.Companion)
		{
			return false;
		}
		return true;
	}

	public static bool Step(P4RelState s, bool down, int now)
	{
		if (!down)
		{
			s.Seen = false;
			return false;
		}
		if (s.Done)
		{
			return false;
		}
		if (!s.Seen)
		{
			s.Seen = true;
			s.Since = now;
			return false;
		}
		if (now - s.Since >= 2500)
		{
			s.Done = true;
			return true;
		}
		return false;
	}
}
