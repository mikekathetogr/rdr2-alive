using System;
using System.Globalization;

namespace OutfitMod;

internal static class TargetCmd
{
	public static bool Enabled = true;

	public const int DigitFirst = 20;

	public const int Count = 7;

	public const string LogTag = "[F3TARGET]";

	public const string SpareWhy = "unarmed, not fighting";

	public const string ExecAttackLabel = "Execute him (hold)";

	public static string ExecAttackBlock(bool down, bool effFists, int freeMen)
	{
		if (down)
		{
			return "he is already down";
		}
		if (effFists)
		{
			return "crew on FISTS ONLY (0 = guns)";
		}
		if (freeMen <= 0)
		{
			return "no free man";
		}
		return null;
	}

	public static bool IsTargetDigit(int d)
	{
		if (d >= 20)
		{
			return d < 27;
		}
		return false;
	}

	public static TgtKind KindOfDigit(int d)
	{
		return (TgtKind)(d - 20);
	}

	public static string Label(TgtKind k, bool effFists, bool canTie, bool canTake, bool exec = false)
	{
		switch (k)
		{
		case TgtKind.HoldUp:
			return "Hold him up";
		case TgtKind.Subdue:
			return "Subdue him (fists)";
		case TgtKind.TieTake:
			if (!canTie)
			{
				if (!canTake)
				{
					return "Tie or take him";
				}
				return "Take him to camp";
			}
			return "Tie him up";
		case TgtKind.Follow:
			return "Follow him";
		case TgtKind.Watch:
			return "Watch him";
		case TgtKind.Leave:
			return "Leave him alone";
		case TgtKind.Attack:
			if (!exec)
			{
				if (!effFists)
				{
					return "Attack him (live fire)";
				}
				return "Punch him (fists only)";
			}
			return "Execute him (hold)";
		default:
			return "";
		}
	}

	public static string Token(TgtKind k)
	{
		return k switch
		{
			TgtKind.HoldUp => "tgt_holdup", 
			TgtKind.Subdue => "tgt_subdue", 
			TgtKind.TieTake => "tgt_tietake", 
			TgtKind.Follow => "tgt_follow", 
			TgtKind.Watch => "tgt_watch", 
			TgtKind.Leave => "tgt_leave", 
			TgtKind.Attack => "tgt_attack", 
			_ => "tgt", 
		};
	}

	public static string ModeWord(bool effFists)
	{
		if (!effFists)
		{
			return "LIVE FIRE";
		}
		return "FISTS ONLY";
	}

	public static string Header(string name, float distM, bool effFists)
	{
		return "Target: " + (string.IsNullOrEmpty(name) ? "Stranger" : name) + "  (" + distM.ToString("0", CultureInfo.InvariantCulture) + " m)   Crew: " + ModeWord(effFists);
	}

	public static bool NoTarget(TgtSnap s)
	{
		if (s != null && s.Exists && !s.Dead && !s.Crew)
		{
			return s.IsPlayer;
		}
		return true;
	}

	public static string Block(TgtKind k, TgtSnap s)
	{
		if (!Enabled)
		{
			return "off";
		}
		if (s == null || !s.Exists)
		{
			return "he is gone";
		}
		if (s.Dead)
		{
			return "he is dead";
		}
		if (s.Crew)
		{
			return "your man";
		}
		if (s.IsPlayer)
		{
			return "you";
		}
		bool gaveUp = s.HandsUp || s.Held;
		switch (k)
		{
		case TgtKind.Leave:
			return null;
		case TgtKind.Follow:
		case TgtKind.Watch:
			if (s.FreeMen > 0)
			{
				return null;
			}
			return "no free man";
		case TgtKind.HoldUp:
			if (gaveUp)
			{
				return "he has already given up";
			}
			if (s.Down)
			{
				return "he is down";
			}
			if (!s.ArrestOn)
			{
				return "crew arrests are off";
			}
			if (s.EffFists)
			{
				return "crew on FISTS ONLY (0 = guns)";
			}
			if (s.InVehicle)
			{
				return "he is in a vehicle";
			}
			if (s.FreeMen <= 0)
			{
				return "no free man";
			}
			return s.ArrestWhy;
		case TgtKind.Subdue:
			if (gaveUp)
			{
				return "crew never hit a man who gave up";
			}
			if (s.Down)
			{
				return "he is down";
			}
			if (!s.SubdueOn)
			{
				return "subdue is off";
			}
			if (s.Lawman)
			{
				return "he is a lawman";
			}
			if (s.Mounted || s.InVehicle)
			{
				return "he is mounted";
			}
			if (s.Armed)
			{
				return "he is armed - hold him up";
			}
			if (!s.Fighting)
			{
				return "crew won't hit an unarmed man who isn't fighting";
			}
			if (s.FreeMen <= 0)
			{
				return "no free man";
			}
			return null;
		case TgtKind.Attack:
			if (gaveUp)
			{
				if (!s.ExecMode)
				{
					return "crew never shoot or punch a man who gave up";
				}
				return ExecAttackBlock(s.Down, s.EffFists, s.FreeMen);
			}
			if (s.Down)
			{
				return "he is already down";
			}
			if (s.Mounted && s.EffFists)
			{
				return "he is mounted";
			}
			if (!s.Armed && !s.Fighting)
			{
				return "crew won't " + (s.EffFists ? "hit" : "shoot") + " an unarmed man who isn't fighting";
			}
			if (s.EffFists && !s.SubdueOn)
			{
				return "fists orders are off";
			}
			if (s.FreeMen <= 0)
			{
				return "no free man";
			}
			return null;
		case TgtKind.TieTake:
			if (s.CanTie || s.CanTake)
			{
				if (s.FreeMen > 0)
				{
					return null;
				}
				return "no free man";
			}
			if (s.TieWhy == "already hogtied" && s.TakeWhy != null)
			{
				return s.TakeWhy;
			}
			if (s.Held && s.TakeWhy != null)
			{
				return s.TakeWhy;
			}
			return "he has to give up first - hold him up";
		default:
			return "not available";
		}
	}

	public static string RefuseSay(string label, string name, string why)
	{
		return label + ": " + why + (string.IsNullOrEmpty(name) ? "" : (" (" + name + ")")) + ".";
	}

	public static string CancelSay(string crew, string name, string why)
	{
		return (string.IsNullOrEmpty(crew) ? "Crew" : crew) + " stood down on " + (string.IsNullOrEmpty(name) ? "him" : name) + ": " + (why ?? "ordered off") + ".";
	}

	public static int MenFor(TgtKind k, int free, int attackMen)
	{
		if (free <= 0)
		{
			return 0;
		}
		if (k == TgtKind.Subdue || k == TgtKind.Attack)
		{
			return Math.Min(free, Math.Max(1, attackMen));
		}
		return 1;
	}

	public static string WatchStep(float distM, float ringM, float loseM, bool targetGone, int elapsedMs, int maxMs)
	{
		if (targetGone || elapsedMs >= maxMs)
		{
			return "end";
		}
		if (distM > loseM)
		{
			return "approach";
		}
		if (!(distM > ringM + 4f))
		{
			return "watch";
		}
		return "approach";
	}

	public static bool FollowRetask(float distM, float gapM, int sinceLastMs, int everyMs)
	{
		if (!(distM > gapM))
		{
			return sinceLastMs >= everyMs;
		}
		return true;
	}
}
