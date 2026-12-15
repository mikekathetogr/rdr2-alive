using System.Collections.Generic;

namespace HostageMod;

public static class PlayerAnimWatchCore
{
	public sealed class Entry
	{
		public string Dict;

		public string Clip;

		public int Duration;

		public int Flags;

		public int StartAt;

		public int InactiveSince;

		public int StopAt;
	}

	public enum Verdict
	{
		Keep,
		Forget,
		SoftStop,
		Clear
	}

	public sealed class Stuck
	{
		public int Since;

		public float AX;

		public float AY;
	}

	public static bool Enabled = true;

	public const int MarginMsDefault = 3000;

	public const int LoopGraceMsDefault = 2500;

	public const int EscalateMsDefault = 1500;

	public const int StuckMsDefault = 8000;

	public const int MaxClipMsDefault = 15000;

	public static int MarginMs = 3000;

	public static int LoopGraceMs = 2500;

	public static int EscalateMs = 1500;

	public static int StuckMs = 8000;

	public static int MaxClipMs = 15000;

	public const float StuckMoveM = 0.35f;

	public static int PlayerId;

	public static readonly List<Entry> Entries = new List<Entry>();

	public static int Clamp(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	public static int Elapsed(int now, int since)
	{
		return now - since;
	}

	private static int NZ(int now)
	{
		if (now != 0)
		{
			return now;
		}
		return 1;
	}

	public static void Note(int ped, string dict, string clip, int durationMs, int flags, int now)
	{
		if (!Enabled || PlayerId == 0 || ped != PlayerId || dict == null || clip == null)
		{
			return;
		}
		foreach (Entry e in Entries)
		{
			if (e.Dict == dict && e.Clip == clip)
			{
				e.Duration = durationMs;
				e.Flags = flags;
				e.StartAt = NZ(now);
				e.InactiveSince = 0;
				e.StopAt = 0;
				return;
			}
		}
		if (Entries.Count >= 32)
		{
			Entries.RemoveAt(0);
		}
		Entries.Add(new Entry
		{
			Dict = dict,
			Clip = clip,
			Duration = durationMs,
			Flags = flags,
			StartAt = NZ(now)
		});
	}

	public static bool IsLoop(int flags, int durationMs)
	{
		if (((uint)flags & (true ? 1u : 0u)) != 0)
		{
			return durationMs <= 0;
		}
		return false;
	}

	public static Verdict Judge(Entry e, bool playing, bool ownerActive, int now)
	{
		if (!playing)
		{
			return Verdict.Forget;
		}
		int since;
		int limit;
		if (e.Duration > 0)
		{
			since = e.StartAt;
			limit = e.Duration + MarginMs;
		}
		else if (IsLoop(e.Flags, e.Duration))
		{
			if (ownerActive)
			{
				e.InactiveSince = 0;
				e.StopAt = 0;
				return Verdict.Keep;
			}
			if (e.InactiveSince == 0)
			{
				e.InactiveSince = NZ(now);
			}
			since = e.InactiveSince;
			limit = LoopGraceMs;
		}
		else
		{
			since = e.StartAt;
			limit = MaxClipMs;
		}
		if (Elapsed(now, since) < limit)
		{
			return Verdict.Keep;
		}
		if (e.StopAt == 0)
		{
			e.StopAt = NZ(now);
			return Verdict.SoftStop;
		}
		if (Elapsed(now, e.StopAt) >= EscalateMs)
		{
			return Verdict.Clear;
		}
		return Verdict.Keep;
	}

	public static bool StuckStep(Stuck s, bool grabClipOn, bool input, float x, float y, int now, int stuckMs)
	{
		if (stuckMs <= 0 || !grabClipOn || !input)
		{
			s.Since = 0;
			return false;
		}
		if (s.Since == 0)
		{
			s.Since = NZ(now);
			s.AX = x;
			s.AY = y;
			return false;
		}
		float num = x - s.AX;
		float dy = y - s.AY;
		if (num * num + dy * dy > 0.122499995f)
		{
			s.Since = NZ(now);
			s.AX = x;
			s.AY = y;
			return false;
		}
		if (Elapsed(now, s.Since) >= stuckMs)
		{
			s.Since = 0;
			return true;
		}
		return false;
	}

	public static bool DragFlagsOrphaned(bool flagsSet, bool anyGrabbed, int idleSince, int now, int idleMs)
	{
		if (flagsSet && !anyGrabbed && idleSince != 0)
		{
			return Elapsed(now, idleSince) >= idleMs;
		}
		return false;
	}

	public static string Log(string what, string dict, string clip, int ms)
	{
		return "[ANIMWATCH] " + what + " " + dict + "/" + clip + " (" + ms + " ms)";
	}
}
