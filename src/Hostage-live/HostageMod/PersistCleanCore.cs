namespace HostageMod;

internal static class PersistCleanCore
{
	public enum Verdict
	{
		Adopt,
		Cleanup,
		VisFix,
		SkipLive,
		SkipPlayer,
		SkipDead,
		SkipNotHuman,
		SkipStory,
		SkipCrew,
		SkipOutfitCaptive,
		SkipCarry,
		SkipNotOurs,
		SkipOff,
		SkipDupOff,
		SkipNotProvenCopy,
		KeepWouldClean
	}

	public sealed class Facts
	{
		public bool Enabled;

		public bool Exists;

		public bool Dead;

		public bool Player;

		public bool Human;

		public bool Story;

		public bool Crew;

		public bool OutfitCaptive;

		public bool Carry;

		public bool LiveHostage;

		public bool RecordMatch;

		public bool MissionOrBound;

		public bool Invisible;

		public bool TestHook;

		public bool AlreadyAdopted;

		public bool CreatedByUs;

		public bool OutfitDiffers;

		public bool Fighting;

		public bool Downed;

		public bool GettingUp;

		public bool AimedAt;

		public bool Held;

		public bool ForeignMission;
	}

	public const string Tag = "[PERSISTCLEAN]";

	public const string TestTag = "[PERSISTCLEAN-TEST]";

	public static bool Enabled = true;

	public static float MatchM = 3f;

	public static int MaxPerTick = 8;

	public static bool DuplicateDelete = true;

	public static float ClampMatch(float m)
	{
		if (!(m < 1f))
		{
			if (!(m > 10f))
			{
				return m;
			}
			return 10f;
		}
		return 1f;
	}

	public static int ClampMax(int n)
	{
		if (n >= 1)
		{
			if (n <= 20)
			{
				return n;
			}
			return 20;
		}
		return 1;
	}

	public static bool ProvenInvisibleCopy(Facts f)
	{
		if (f == null || !DuplicateDelete)
		{
			return false;
		}
		if (!f.CreatedByUs)
		{
			return false;
		}
		if (!f.Invisible)
		{
			return false;
		}
		if (f.OutfitDiffers || f.Fighting || f.Downed || f.GettingUp || f.AimedAt || f.Held || f.ForeignMission)
		{
			return false;
		}
		return true;
	}

	public static bool DuplicateDeleteOn()
	{
		return DuplicateDelete;
	}

	public static Verdict Decide(Facts f)
	{
		if (f == null || !f.Enabled)
		{
			return Verdict.SkipOff;
		}
		if (!f.Exists)
		{
			return Verdict.SkipNotOurs;
		}
		if (f.Player)
		{
			return Verdict.SkipPlayer;
		}
		if (f.Dead)
		{
			return Verdict.SkipDead;
		}
		if (!f.Human)
		{
			return Verdict.SkipNotHuman;
		}
		if (f.Crew)
		{
			return Verdict.SkipCrew;
		}
		if (f.OutfitCaptive)
		{
			return Verdict.SkipOutfitCaptive;
		}
		if (f.Carry)
		{
			return Verdict.SkipCarry;
		}
		if (f.Story)
		{
			return Verdict.SkipStory;
		}
		if (f.TestHook)
		{
			if (f.LiveHostage && !f.AlreadyAdopted)
			{
				if (!f.Invisible)
				{
					return Verdict.SkipLive;
				}
				return Verdict.VisFix;
			}
			if (f.AlreadyAdopted)
			{
				if (!ProvenInvisibleCopy(f))
				{
					if (DuplicateDelete)
					{
						return Verdict.SkipNotProvenCopy;
					}
					return Verdict.SkipDupOff;
				}
				return Verdict.Cleanup;
			}
			if (f.RecordMatch && !f.AlreadyAdopted)
			{
				return Verdict.Adopt;
			}
			if (!DuplicateDelete)
			{
				return Verdict.SkipDupOff;
			}
			if (!ProvenInvisibleCopy(f))
			{
				return Verdict.SkipNotProvenCopy;
			}
			return Verdict.Cleanup;
		}
		if (!f.RecordMatch)
		{
			return Verdict.SkipNotOurs;
		}
		if (f.LiveHostage && !f.AlreadyAdopted)
		{
			if (!f.Invisible)
			{
				return Verdict.SkipLive;
			}
			return Verdict.VisFix;
		}
		if (f.AlreadyAdopted)
		{
			if (!DuplicateDelete)
			{
				return Verdict.SkipDupOff;
			}
			if (!ProvenInvisibleCopy(f))
			{
				return Verdict.SkipNotProvenCopy;
			}
			return Verdict.Cleanup;
		}
		if (f.MissionOrBound || f.Invisible)
		{
			return Verdict.Adopt;
		}
		return Verdict.SkipNotOurs;
	}

	public static bool InRange(float ax, float ay, float az, float bx, float by, float bz, float m)
	{
		float num = ax - bx;
		float dy = ay - by;
		float dz = az - bz;
		float lim = ((m < 0f) ? 0f : m);
		return num * num + dy * dy + dz * dz <= lim * lim;
	}

	public static bool Closer(float ax, float ay, float az, float bx, float by, float bz, float tx, float ty, float tz)
	{
		float num = (ax - tx) * (ax - tx) + (ay - ty) * (ay - ty) + (az - tz) * (az - tz);
		float db = (bx - tx) * (bx - tx) + (by - ty) * (by - ty) + (bz - tz) * (bz - tz);
		return num <= db;
	}

	public static int AdoptScore(Facts f)
	{
		if (f == null)
		{
			return -1;
		}
		int s = 0;
		if (f.MissionOrBound)
		{
			s += 4;
		}
		if (f.Invisible)
		{
			s += 2;
		}
		if (f.TestHook)
		{
			s++;
		}
		return s;
	}

	public static string VerdictText(Verdict v)
	{
		return v switch
		{
			Verdict.Adopt => "adopt", 
			Verdict.Cleanup => "cleanup", 
			Verdict.VisFix => "visfix", 
			Verdict.SkipLive => "live (kept)", 
			Verdict.SkipPlayer => "that is you", 
			Verdict.SkipDead => "dead body: the game owns it, not touched", 
			Verdict.SkipNotHuman => "not a man", 
			Verdict.SkipStory => "story character: not touched", 
			Verdict.SkipCrew => "crew man: not touched", 
			Verdict.SkipOutfitCaptive => "Outfit's own captive: not touched", 
			Verdict.SkipCarry => "being looted or carried: not touched", 
			Verdict.SkipNotOurs => "not proven ours", 
			Verdict.SkipOff => "off", 
			Verdict.SkipDupOff => "duplicate delete off ([PersistClean] DuplicateDelete=false): kept", 
			Verdict.SkipNotProvenCopy => "not a proven invisible copy we created for this record: kept", 
			Verdict.KeepWouldClean => "kept (old rule would have deleted him)", 
			_ => "?", 
		};
	}

	public static string Line(int ped, string id, Verdict v, string extra)
	{
		return "[PERSISTCLEAN] ped=" + ped + " id=" + (id ?? "?") + " result=" + VerdictText(v) + (string.IsNullOrEmpty(extra) ? "" : (" " + extra));
	}

	public static string OffText()
	{
		return "PersistClean is off ([PersistClean] Enabled=false).";
	}

	public static string TestNeedOn()
	{
		return "[PERSISTCLEAN-TEST] INFO: PersistClean is off ([PersistClean] Enabled=false) - the row cannot test it.";
	}

	public static string TestPass(int adopted, int cleaned, int vis, int left)
	{
		return "[PERSISTCLEAN-TEST] PASS adopted=" + adopted + " cleaned=" + cleaned + " visfix=" + vis + " leftover=" + left;
	}

	public static string TestFail(string why)
	{
		return "[PERSISTCLEAN-TEST] FAIL " + why;
	}
}
