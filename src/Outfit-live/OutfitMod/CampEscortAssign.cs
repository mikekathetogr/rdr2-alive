using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class CampEscortAssign
{
	public struct Rider
	{
		public int Id;

		public float X;

		public float Y;

		public bool Free;

		public string Block;

		public Rider(int id, float x, float y, bool free, string block = null)
		{
			Id = id;
			X = x;
			Y = y;
			Free = free;
			Block = block;
		}
	}

	public struct Hostage
	{
		public int Id;

		public float X;

		public float Y;

		public bool HeldUp;

		public bool Hogtied;

		public bool Led;

		public bool Dead;

		public bool Down;

		public bool Crew;

		public bool AlreadyHeld;

		public bool Story;

		public Hostage(int id, float x, float y, bool heldUp, bool hogtied, bool led, bool dead, bool down, bool crew, bool alreadyHeld, bool story)
		{
			Id = id;
			X = x;
			Y = y;
			HeldUp = heldUp;
			Hogtied = hogtied;
			Led = led;
			Dead = dead;
			Down = down;
			Crew = crew;
			AlreadyHeld = alreadyHeld;
			Story = story;
		}
	}

	public struct Pair
	{
		public int RiderId;

		public int HostageId;

		public float Dist;

		public Pair(int riderId, int hostageId, float dist)
		{
			RiderId = riderId;
			HostageId = hostageId;
			Dist = dist;
		}
	}

	public sealed class Plan
	{
		public readonly List<Pair> Pairs = new List<Pair>();

		public int LeftRiders;

		public int LeftHostages;

		public int NoSlot;

		public int SkippedDeadOrDown;

		public string Why;
	}

	public const string LogTag = "[F3ESCORT]";

	public const string RowLabel = "Take hostages to camp";

	public const string RowAck = "We'll take them to camp.";

	public const string Token = "take_to_camp";

	public static bool HostageOk(bool dead, bool down, bool tied, bool heldUp, bool led, bool isCrew, bool alreadyHeld, bool story)
	{
		return CrewEscortRules.CaptiveOk(dead, down, tied, heldUp || led, isCrew, alreadyHeld, story);
	}

	public static string HostageBlock(bool dead, bool down, bool tied, bool heldUp, bool led, bool isCrew, bool alreadyHeld, bool story)
	{
		return CrewEscortRules.CaptiveBlock(dead, down, tied, heldUp || led, isCrew, alreadyHeld, story);
	}

	public static float Dist2(float ax, float ay, float bx, float by)
	{
		float num = ax - bx;
		float dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static Plan Assign(IList<Rider> riders, IList<Hostage> hostages, int freeSlots, float rangeM)
	{
		Plan plan = new Plan();
		List<Rider> free = new List<Rider>();
		if (riders != null)
		{
			foreach (Rider r in riders)
			{
				if (r.Free && r.Id != 0)
				{
					free.Add(r);
				}
			}
		}
		List<Hostage> caps = new List<Hostage>();
		if (hostages != null)
		{
			foreach (Hostage h in hostages)
			{
				if (h.Id != 0)
				{
					if (h.Dead || h.Down)
					{
						plan.SkippedDeadOrDown++;
					}
					else if (HostageOk(h.Dead, h.Down, h.Hogtied, h.HeldUp, h.Led, h.Crew, h.AlreadyHeld, h.Story))
					{
						caps.Add(h);
					}
				}
			}
		}
		if (free.Count == 0)
		{
			plan.Why = "nobody free to take them";
			plan.LeftHostages = caps.Count;
			return plan;
		}
		if (caps.Count == 0)
		{
			plan.Why = "no held-up, hogtied or led man nearby";
			plan.LeftRiders = free.Count;
			return plan;
		}
		if (freeSlots <= 0)
		{
			plan.Why = "no free pole, cage or wagon";
			plan.NoSlot = caps.Count;
			plan.LeftRiders = free.Count;
			plan.LeftHostages = caps.Count;
			return plan;
		}
		HashSet<int> usedR = new HashSet<int>();
		HashSet<int> usedH = new HashSet<int>();
		int slots;
		for (slots = freeSlots; slots > 0; slots--)
		{
			int bi = -1;
			int bj = -1;
			float best = rangeM + 0.01f;
			for (int i = 0; i < free.Count; i++)
			{
				if (usedR.Contains(free[i].Id))
				{
					continue;
				}
				for (int j = 0; j < caps.Count; j++)
				{
					if (!usedH.Contains(caps[j].Id))
					{
						float d = Dist2(free[i].X, free[i].Y, caps[j].X, caps[j].Y);
						if (d < best)
						{
							best = d;
							bi = i;
							bj = j;
						}
					}
				}
			}
			if (bi < 0)
			{
				break;
			}
			usedR.Add(free[bi].Id);
			usedH.Add(caps[bj].Id);
			plan.Pairs.Add(new Pair(free[bi].Id, caps[bj].Id, best));
		}
		plan.LeftRiders = free.Count - usedR.Count;
		plan.LeftHostages = caps.Count - usedH.Count;
		if (plan.Pairs.Count == 0)
		{
			plan.Why = bestWhy(free, caps, rangeM);
			return plan;
		}
		if (slots == 0 && plan.LeftHostages > 0)
		{
			plan.NoSlot = plan.LeftHostages;
		}
		return plan;
	}

	private static string bestWhy(List<Rider> free, List<Hostage> caps, float rangeM)
	{
		bool anyInRange = false;
		foreach (Rider r in free)
		{
			foreach (Hostage h in caps)
			{
				if (Dist2(r.X, r.Y, h.X, h.Y) <= rangeM)
				{
					anyInRange = true;
					break;
				}
			}
		}
		if (!anyInRange)
		{
			return "no held-up, hogtied or led man nearby";
		}
		return "can't assign them now";
	}

	public static string RowWhy(bool campSet, bool enabled, int freeRiders, int hostages, int slots)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!campSet)
		{
			return "set up camp first";
		}
		if (freeRiders <= 0)
		{
			return "nobody free to take them";
		}
		if (hostages <= 0)
		{
			return "no held-up, hogtied or led man nearby";
		}
		if (slots <= 0)
		{
			return "no free pole, cage or wagon";
		}
		return null;
	}

	public static string Preview(int pairs, int leftRiders, int leftHostages, int slots)
	{
		string s = "Take hostages to camp: " + pairs + " to assign";
		if (leftHostages > 0)
		{
			s = s + ", " + leftHostages + " with no free man or slot";
		}
		if (leftRiders > 0)
		{
			s = s + ", " + leftRiders + " men left with no hostage";
		}
		if (slots >= 0)
		{
			s += "  (hold to send them)";
		}
		return s;
	}

	public static string StartSay(int pairs, int leftRiders, int leftHostages)
	{
		if (pairs <= 0)
		{
			return "Nobody to take to camp right now.";
		}
		string s = ((pairs == 1) ? "One man is taking a hostage to camp." : (pairs + " men are each taking a hostage to camp."));
		if (leftHostages > 0)
		{
			s = s + " " + leftHostages + ((leftHostages == 1) ? " is left with no free man or slot." : " are left with no free man or slot.");
		}
		if (leftRiders > 0)
		{
			s += " The rest stay with you.";
		}
		return s;
	}

	public static string LogLine(int pairs, int leftRiders, int leftHostages, int skippedDead, int noSlot)
	{
		return "[F3ESCORT] assigned=" + pairs + " leftRiders=" + leftRiders + " leftHostages=" + leftHostages + " skippedDeadOrDown=" + skippedDead + " noSlot=" + noSlot;
	}
}
