using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

public static class TieAllRules
{
	public struct Rider
	{
		public int Id;

		public float X;

		public float Y;

		public bool Free;

		public string Busy;

		public Rider(int id, float x, float y, bool free, string busy = null)
		{
			Id = id;
			X = x;
			Y = y;
			Free = free;
			Busy = busy;
		}
	}

	public struct Mark
	{
		public int Id;

		public float X;

		public float Y;

		public bool Ok;

		public Mark(int id, float x, float y, bool ok)
		{
			Id = id;
			X = x;
			Y = y;
			Ok = ok;
		}
	}

	public sealed class Pair
	{
		public int RiderId;

		public int TargetId;

		public float Dist;

		public Pair(int r, int t, float d)
		{
			RiderId = r;
			TargetId = t;
			Dist = d;
		}
	}

	public sealed class Plan
	{
		public List<Pair> Pairs = new List<Pair>();

		public int LeftRiders;

		public int LeftTargets;

		public int SkippedDeadOrNot;

		public string Why;
	}

	public const string RowLabel = "Tie them all up";

	public const string RowAck = "Your men will hogtie every surrendered or downed man nearby.";

	public const string Token = "tie_all";

	public const string LogTag = "[TIEALL]";

	public const float DefaultRangeM = 40f;

	public const int WaitMs = 15000;

	public const int Digit = 13;

	public static bool TargetOk(bool exists, bool dead, bool handsOff, bool ragdoll, bool writhe, bool handsUp, bool surrendered, bool held, bool hogtied, bool beingHogtied, bool carried, bool isCrew, bool isPlayer, bool fightInvolved)
	{
		if (!exists || dead || isCrew || isPlayer || carried)
		{
			return false;
		}
		if (hogtied || beingHogtied)
		{
			return false;
		}
		bool num = handsUp || surrendered || held;
		bool down = handsOff || ragdoll || writhe;
		if (num)
		{
			return true;
		}
		return down && fightInvolved;
	}

	public static string TargetBlock(bool exists, bool dead, bool handsOff, bool ragdoll, bool writhe, bool handsUp, bool surrendered, bool held, bool hogtied, bool beingHogtied, bool carried, bool isCrew, bool isPlayer, bool fightInvolved)
	{
		if (!exists)
		{
			return "gone";
		}
		if (isPlayer)
		{
			return "you";
		}
		if (isCrew)
		{
			return "your man";
		}
		if (dead)
		{
			return "dead";
		}
		if (carried)
		{
			return "carried";
		}
		if (hogtied || beingHogtied)
		{
			return "already hogtied";
		}
		if (TargetOk(exists, dead, handsOff, ragdoll, writhe, handsUp, surrendered, held, hogtied, beingHogtied, carried, isCrew, isPlayer, fightInvolved))
		{
			return null;
		}
		return "not a surrendered or downed enemy";
	}

	public static bool RiderOk(bool exists, bool alive, bool down, bool busy)
	{
		if (exists && alive && !down)
		{
			return !busy;
		}
		return false;
	}

	public static string RiderBlock(bool exists, bool alive, bool down, bool busy, string busyWhy)
	{
		if (!exists || !alive)
		{
			return "gone";
		}
		if (down)
		{
			return "down";
		}
		if (busy)
		{
			if (!string.IsNullOrEmpty(busyWhy))
			{
				return busyWhy;
			}
			return "busy";
		}
		return null;
	}

	public static float Dist(float x1, float y1, float x2, float y2)
	{
		float num = x1 - x2;
		float dy = y1 - y2;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static Plan Assign(IList<Rider> riders, IList<Mark> marks, float rangeM)
	{
		Plan plan = new Plan();
		List<Rider> free = (riders ?? Array.Empty<Rider>()).Where((Rider r) => r.Free).ToList();
		List<Mark> caps = new List<Mark>();
		foreach (Mark i in marks ?? Array.Empty<Mark>())
		{
			if (!i.Ok)
			{
				plan.SkippedDeadOrNot++;
			}
			else
			{
				caps.Add(i);
			}
		}
		if (free.Count == 0)
		{
			plan.Why = "no free man";
			plan.LeftTargets = caps.Count;
			return plan;
		}
		if (caps.Count == 0)
		{
			plan.Why = "no surrendered or downed man nearby";
			plan.LeftRiders = free.Count;
			return plan;
		}
		HashSet<int> usedR = new HashSet<int>();
		HashSet<int> usedT = new HashSet<int>();
		while (true)
		{
			Pair best = null;
			foreach (Rider r2 in free)
			{
				if (usedR.Contains(r2.Id))
				{
					continue;
				}
				foreach (Mark t in caps)
				{
					if (!usedT.Contains(t.Id))
					{
						float d = Dist(r2.X, r2.Y, t.X, t.Y);
						if (!(d > rangeM) && (best == null || d < best.Dist))
						{
							best = new Pair(r2.Id, t.Id, d);
						}
					}
				}
			}
			if (best == null)
			{
				break;
			}
			plan.Pairs.Add(best);
			usedR.Add(best.RiderId);
			usedT.Add(best.TargetId);
		}
		plan.LeftRiders = free.Count - usedR.Count;
		plan.LeftTargets = caps.Count - usedT.Count;
		if (plan.Pairs.Count == 0)
		{
			plan.Why = "nobody is close enough";
		}
		return plan;
	}

	public static string Preview(int pairs, int leftRiders, int leftTargets)
	{
		if (pairs <= 0)
		{
			return "Tie them all up: nobody to hogtie.  (hold to try anyway)";
		}
		string s = "Tie them all up: " + pairs + ((pairs == 1) ? " man" : " men") + "  (hold to have the crew hogtie them)";
		if (leftTargets > 0)
		{
			s = s + " - " + leftTargets + " left for a free man";
		}
		if (leftRiders > 0)
		{
			s = s + " - " + leftRiders + " riders stay with you";
		}
		return s;
	}

	public static string StartSay(int done, int leftTargets)
	{
		if (done <= 0)
		{
			return "Nobody to hogtie.";
		}
		string s = ((done == 1) ? "One man is going to hogtie him." : (done + " men are going to hogtie them."));
		if (leftTargets > 0)
		{
			s = s + " " + leftTargets + " still waiting for a free man.";
		}
		return s;
	}

	public static string LogLine(int done, int leftRiders, int leftTargets, int skipped)
	{
		return "[TIEALL] start " + done + " hogtie" + ((done == 1) ? "" : "s") + ", riders left " + leftRiders + ", targets left " + leftTargets + ", skipped " + skipped;
	}
}
