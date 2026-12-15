using System;

namespace OutfitMod;

internal static class CrewHoldTrip
{
	public const int MaxExtendMs = 120000;

	public static void Resume(PostTripState s, int heldMs)
	{
		if (s != null && s.Active)
		{
			int add = Math.Max(0, Math.Min(120000, heldMs));
			s.EndAt += add;
			s.Tasked = false;
		}
	}
}
