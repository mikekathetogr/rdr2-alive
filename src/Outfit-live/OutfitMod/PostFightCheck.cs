using System;

namespace OutfitMod;

internal static class PostFightCheck
{
	public enum Ev
	{
		None,
		Check,
		Cancelled,
		Ended
	}

	public sealed class Clock
	{
		public bool SawFight;

		public bool Active;

		public int Checks;

		public int StartAt;

		public int NextAt;

		public int EndAt;

		public void Reset()
		{
			SawFight = false;
			Active = false;
			Checks = 0;
		}

		public Ev Step(bool enabled, int now, bool noisy, int quietMs, int delayMs, int repeatMs, int durationMs)
		{
			if (!enabled)
			{
				bool active = Active;
				Reset();
				if (!active)
				{
					return Ev.None;
				}
				return Ev.Cancelled;
			}
			if (noisy)
			{
				bool active2 = Active;
				Active = false;
				SawFight = true;
				if (!active2)
				{
					return Ev.None;
				}
				return Ev.Cancelled;
			}
			if (!Active)
			{
				if (!SawFight || quietMs < delayMs)
				{
					return Ev.None;
				}
				Active = true;
				SawFight = false;
				Checks = 1;
				StartAt = now;
				NextAt = now + repeatMs;
				EndAt = now + durationMs;
				return Ev.Check;
			}
			if (now - NextAt >= 0 && NextAt - StartAt <= durationMs)
			{
				Checks++;
				NextAt += repeatMs;
				if (now - NextAt >= 0)
				{
					NextAt = now + repeatMs;
				}
				return Ev.Check;
			}
			if (now - EndAt >= 0 || NextAt - StartAt > durationMs)
			{
				Active = false;
				return Ev.Ended;
			}
			return Ev.None;
		}
	}

	public static bool Enabled = true;

	public const int DelayMsDefault = 5000;

	public const int RepeatMsDefault = 10000;

	public const int DurationMsDefault = 180000;

	public static int DelayMs = 5000;

	public static int RepeatMs = 10000;

	public static int DurationMs = 180000;

	public static float RadiusM = 0f;

	public const float PreferRangeM = 25f;

	public static int ClampDelay(int ms)
	{
		return Math.Max(1000, Math.Min(60000, ms));
	}

	public static int ClampRepeat(int ms)
	{
		return Math.Max(2000, Math.Min(120000, ms));
	}

	public static int ClampDuration(int ms)
	{
		return Math.Max(10000, Math.Min(900000, ms));
	}

	public static bool Better(int skillA, float distA, int skillB, float distB, float preferM)
	{
		bool inA = distA <= preferM;
		bool inB = distB <= preferM;
		if (inA != inB)
		{
			return inA;
		}
		if (inA && skillA != skillB)
		{
			return skillA > skillB;
		}
		return distA < distB;
	}

	public static bool QuietOverride(bool enabled, bool active, bool noisy, int quietMs, int delayMs)
	{
		if (enabled && active && !noisy)
		{
			return quietMs >= delayMs;
		}
		return false;
	}
}
