using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class CrewArrest
{
	internal sealed class Tick
	{
		public bool Enabled = true;

		public bool Mission;

		public SuspectView S;

		public bool CrewAlive = true;

		public bool CrewDowned;

		public bool CrewHurt;

		public bool CrewRecalled;

		public bool PlayerAiming;

		public float PlayerDist;

		public bool Held;

		public int StartedAt;

		public int HeldAt;

		public int Now;

		public bool LostSight;
	}

	public static string BodyBlock(SuspectView s)
	{
		if (s == null || !s.Exists || s.Ped == 0)
		{
			return "gone";
		}
		if (s.IsPlayer)
		{
			return "player";
		}
		if (!s.Human)
		{
			return "not_human";
		}
		if (s.Dead)
		{
			return "dead";
		}
		if (s.WoundsHandsOff)
		{
			return "wounds_hands_off";
		}
		if (s.WoundsDown)
		{
			return "wounds_down";
		}
		if (s.Writhe)
		{
			return "writhe";
		}
		if (s.Hogtied || s.BeingHogtied)
		{
			return "hogtied";
		}
		if (s.Cuffed)
		{
			return "cuffed";
		}
		if (s.Carried)
		{
			return "carried";
		}
		if (s.Grappled)
		{
			return "grappled";
		}
		if (s.IsCaptive)
		{
			return "captive";
		}
		if (s.IsHostage)
		{
			return "hostage";
		}
		if (s.IsCrew || s.IsOurMan)
		{
			return "crew";
		}
		if (s.Story)
		{
			return "story";
		}
		if (s.HeldByOtherMod)
		{
			return "other_mod";
		}
		return null;
	}

	public static bool Wounded(SuspectView s)
	{
		if (s != null)
		{
			if (!(s.Health01 < 0.7f) && s.Wounds <= 0 && !(s.Blood < 85f))
			{
				return s.Shock >= 40f;
			}
			return true;
		}
		return false;
	}

	public static bool IsFleeing(SuspectView s)
	{
		if (s != null)
		{
			if (!s.Fleeing)
			{
				if (s.MovingAway)
				{
					if (s.Armed && !Wounded(s))
					{
						return s.Intimidated;
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static string TriggerBlock(ArrestCfg c, SuspectView s, int now)
	{
		if (c == null || !c.Enabled)
		{
			return "disabled";
		}
		string b = BodyBlock(s);
		if (b != null)
		{
			return b;
		}
		if (s.LastHitMs == 0)
		{
			return "no_hit";
		}
		if (now - s.LastHitMs > c.RecentHitMs || now - s.LastHitMs < 0)
		{
			return "hit_too_old";
		}
		if (!IsFleeing(s))
		{
			return "not_fleeing";
		}
		if (s.InVehicle)
		{
			return "in_vehicle";
		}
		if (s.DistToCrew > c.RangeM)
		{
			return "out_of_range";
		}
		if (s.Mounted && s.DistToCrew > c.MountedMaxM)
		{
			return "mounted_out_of_range";
		}
		if (s.DistToCrew < c.MinDistM)
		{
			return "too_close";
		}
		return null;
	}

	public static string CrewBlock(ArrestCfg c, CrewView v)
	{
		if (v == null || v.Ped == 0 || !v.Alive)
		{
			return "dead";
		}
		if (v.Downed)
		{
			return "downed";
		}
		if (v.HubHeld)
		{
			return "held_by_other_mod";
		}
		if (v.OnShootJob)
		{
			return "shoot_order";
		}
		if (v.OnOtherJob)
		{
			return "busy";
		}
		if (v.Holding)
		{
			return "already_holding";
		}
		if (v.Posted)
		{
			return "posted";
		}
		if (v.FistsOnly || !v.HasGun)
		{
			return "no_gun";
		}
		if (v.InVehicle)
		{
			return "in_vehicle";
		}
		if (v.DistToSuspect > c.RangeM)
		{
			return "out_of_range";
		}
		return null;
	}

	public static int PickCrew(ArrestCfg c, IList<CrewView> crew)
	{
		int best = -1;
		float bestD = float.MaxValue;
		bool bestHit = false;
		for (int i = 0; i < crew.Count; i++)
		{
			CrewView v = crew[i];
			if (CrewBlock(c, v) == null && (best < 0 || (v.HitSuspect && !bestHit) || (v.HitSuspect == bestHit && v.DistToSuspect < bestD)))
			{
				best = i;
				bestD = v.DistToSuspect;
				bestHit = v.HitSuspect;
			}
		}
		return best;
	}

	public static bool CapReached(ArrestCfg c, int active)
	{
		return active >= Math.Max(0, c.MaxSimultaneous);
	}

	public static bool PreferArrest(ArrestCfg c, bool holdFire, bool fleeing)
	{
		if (c.Enabled)
		{
			return (holdFire && c.HoldFirePrefersArrest) || fleeing;
		}
		return false;
	}

	public static int SurrenderPct(ArrestCfg c, SuspectView s, int aimers, float dist, int bolted)
	{
		double p = c.SurrenderBasePct;
		p += (1.0 - Clamp01(s.Health01)) * 30.0;
		p += (double)(Math.Min(3, Math.Max(0, s.Wounds)) * 8);
		if (s.Blood < 60f)
		{
			p += 10.0;
		}
		else if (s.Blood < 85f)
		{
			p += 4.0;
		}
		if (s.Shock >= 60f)
		{
			p += 8.0;
		}
		p += (double)(Math.Max(0, Math.Min(4, aimers) - 1) * 12);
		if (dist <= 6f)
		{
			p += 8.0;
		}
		else if (dist > 15f)
		{
			p -= 10.0;
		}
		bool hurt = Wounded(s);
		if (s.Armed && !hurt)
		{
			p -= 18.0;
		}
		else if (s.Armed)
		{
			p -= 6.0;
		}
		if (s.Gang)
		{
			p -= 10.0;
		}
		if (s.Nerve >= 0)
		{
			p -= (double)(Math.Min(100, s.Nerve) - 50) * 0.3;
		}
		if (s.Mounted)
		{
			p -= 10.0;
		}
		if (s.Intimidated)
		{
			p += 10.0;
		}
		p -= (double)(Math.Max(0, bolted) * 15);
		int r = (int)Math.Round(p, MidpointRounding.AwayFromZero);
		return Math.Max(5, Math.Min(97, r));
	}

	public static bool Brave(SuspectView s)
	{
		if (s.Armed && !Wounded(s))
		{
			if (s.Nerve < 65)
			{
				if (s.Gang)
				{
					return s.Nerve < 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static ArrestOutcome Roll(int pct, int roll, SuspectView s, bool drewBefore)
	{
		if (roll < pct)
		{
			return ArrestOutcome.Yield;
		}
		if (Brave(s) && !drewBefore)
		{
			return ArrestOutcome.Draw;
		}
		return ArrestOutcome.Bolt;
	}

	public static ArrestEnd Check(ArrestCfg c, Tick t)
	{
		if (!t.Enabled || !c.Enabled)
		{
			return ArrestEnd.Disabled;
		}
		if (t.Mission)
		{
			return ArrestEnd.Mission;
		}
		SuspectView s = t.S;
		if (s == null || !s.Exists || s.Dead)
		{
			return ArrestEnd.SuspectDead;
		}
		if (s.WoundsHandsOff || s.WoundsDown || s.Writhe)
		{
			return ArrestEnd.SuspectDown;
		}
		if (s.Hogtied || s.BeingHogtied)
		{
			return ArrestEnd.Tied;
		}
		if (s.Cuffed)
		{
			return ArrestEnd.Cuffed;
		}
		if (s.Carried || s.Grappled)
		{
			return ArrestEnd.Carried;
		}
		if (s.IsCaptive)
		{
			return ArrestEnd.Captive;
		}
		if (s.IsHostage)
		{
			return ArrestEnd.Hostage;
		}
		if (s.Story)
		{
			return ArrestEnd.Story;
		}
		if (s.HeldByOtherMod)
		{
			return ArrestEnd.OtherMod;
		}
		if (t.PlayerDist <= c.HandoffNearM)
		{
			return ArrestEnd.PlayerNear;
		}
		if (t.PlayerAiming && t.PlayerDist <= c.HandoffAimM && t.Held)
		{
			return ArrestEnd.PlayerAim;
		}
		if (!t.CrewAlive || t.CrewDowned)
		{
			return ArrestEnd.CrewDown;
		}
		if (t.CrewHurt)
		{
			return ArrestEnd.CrewHit;
		}
		if (t.CrewRecalled)
		{
			return ArrestEnd.CrewRecalled;
		}
		if (t.PlayerDist > c.PlayerLeaveM)
		{
			return ArrestEnd.PlayerLeft;
		}
		if (t.Now - t.StartedAt >= c.TimeoutSec * 1000)
		{
			return ArrestEnd.Timeout;
		}
		if (!t.Held && t.Now - t.StartedAt >= c.ChaseMs)
		{
			return ArrestEnd.Lost;
		}
		if (!t.Held && s.DistToCrew > c.RangeM * 1.5f)
		{
			return ArrestEnd.Lost;
		}
		return ArrestEnd.None;
	}

	public static bool MayTouchSuspect(ArrestEnd e)
	{
		if ((uint)(e - 3) <= 8u)
		{
			return false;
		}
		return true;
	}

	public static bool LiftOwnBlock(ArrestEnd e)
	{
		if (!MayTouchSuspect(e) && e != ArrestEnd.SuspectDead)
		{
			return e == ArrestEnd.SuspectDown;
		}
		return true;
	}

	public static bool IsHandoff(ArrestEnd e)
	{
		if (e != ArrestEnd.PlayerAim && e != ArrestEnd.PlayerNear && e != ArrestEnd.Tied && e != ArrestEnd.Cuffed && e != ArrestEnd.Carried && e != ArrestEnd.Captive)
		{
			return e == ArrestEnd.Hostage;
		}
		return true;
	}

	public static bool MayTouchCrew(ArrestEnd e, bool crewAlive, bool crewDowned)
	{
		if (crewAlive && !crewDowned && e != ArrestEnd.CrewDown)
		{
			return e != ArrestEnd.CrewRecalled;
		}
		return false;
	}

	public static bool HandsUpToPlayer(ArrestEnd e)
	{
		if (e != ArrestEnd.PlayerAim)
		{
			return e == ArrestEnd.PlayerNear;
		}
		return true;
	}

	public static string Token(ArrestEnd e)
	{
		if (IsHandoff(e))
		{
			return "handed_off";
		}
		if ((uint)(e - 14) <= 1u || (uint)(e - 19) <= 2u)
		{
			return "broken";
		}
		return "released";
	}

	public static string Why(ArrestEnd e)
	{
		return e switch
		{
			ArrestEnd.Disabled => "CrewArrestEnabled=false", 
			ArrestEnd.Mission => "story mission", 
			ArrestEnd.SuspectDead => "suspect dead", 
			ArrestEnd.SuspectDown => "Wounds has him (down / KO / left for dead) - hands off", 
			ArrestEnd.Tied => "hogtied", 
			ArrestEnd.Cuffed => "cuffed", 
			ArrestEnd.Carried => "grabbed / carried", 
			ArrestEnd.Captive => "Outfit captive", 
			ArrestEnd.Hostage => "Hostage took him", 
			ArrestEnd.OtherMod => "another mod holds him", 
			ArrestEnd.Story => "story character", 
			ArrestEnd.PlayerAim => "you have him at gunpoint", 
			ArrestEnd.PlayerNear => "you walked up to him", 
			ArrestEnd.CrewDown => "crewman down", 
			ArrestEnd.CrewHit => "crewman got shot", 
			ArrestEnd.CrewRecalled => "crewman called away", 
			ArrestEnd.PlayerLeft => "you rode off", 
			ArrestEnd.Timeout => "nobody came for him", 
			ArrestEnd.Lost => "lost him", 
			ArrestEnd.Broken => "he ran for it", 
			ArrestEnd.Drew => "he drew on us", 
			_ => "", 
		};
	}

	public static void HoldSpot(ArrestCfg c, float cx, float cy, float sx, float sy, out float x, out float y)
	{
		float dx = cx - sx;
		float dy = cy - sy;
		float d = (float)Math.Sqrt(dx * dx + dy * dy);
		if (d < 0.01f)
		{
			x = sx + c.HoldMinM;
			y = sy;
			return;
		}
		float want = Math.Max(c.HoldMinM, Math.Min(c.HoldMaxM, d));
		float want2 = ((d > c.HoldMaxM) ? ((c.HoldMinM + c.HoldMaxM) * 0.5f) : want);
		x = sx + dx / d * want2;
		y = sy + dy / d * want2;
	}

	public static int Movement(ArrestCfg c, float d)
	{
		return (d > c.HoldMaxM) ? 1 : 0;
	}

	public static bool InChallengeRange(ArrestCfg c, float d)
	{
		return d <= c.ChallengeM;
	}

	public static string BlipLabel(string suspect, string crew)
	{
		return (string.IsNullOrEmpty(suspect) ? "Suspect" : suspect) + " (held by " + (string.IsNullOrEmpty(crew) ? "your man" : crew) + ")";
	}

	public static string HeldMsg(string crew, string suspect)
	{
		return (string.IsNullOrEmpty(crew) ? "Your man" : crew) + " is holding " + (string.IsNullOrEmpty(suspect) ? "him" : suspect) + " at gunpoint!";
	}

	public static void ParseWounds(string q, SuspectView s)
	{
		if (string.IsNullOrEmpty(q) || s == null)
		{
			return;
		}
		string[] array = q.Split(';');
		foreach (string kv in array)
		{
			switch (kv)
			{
			case "state=dead":
				s.Dead = true;
				continue;
			case "down=1":
			case "ko=1":
			case "unconscious=1":
			case "cantstand=1":
			case "lfd=1":
				s.WoundsDown = true;
				continue;
			}
			if (kv.StartsWith("blood=", StringComparison.Ordinal))
			{
				if (float.TryParse(kv.Substring(6), NumberStyles.Float, CultureInfo.InvariantCulture, out var b))
				{
					s.Blood = b;
				}
				continue;
			}
			if (kv.StartsWith("shock=", StringComparison.Ordinal))
			{
				if (float.TryParse(kv.Substring(6), NumberStyles.Float, CultureInfo.InvariantCulture, out var h))
				{
					s.Shock = h;
				}
				continue;
			}
			if (!kv.StartsWith("wounds=", StringComparison.Ordinal))
			{
				continue;
			}
			int i = 0;
			string[] array2 = kv.Substring(7).Split('|');
			foreach (string w in array2)
			{
				if (w.Length > 0 && w.IndexOf("+sealed", StringComparison.Ordinal) < 0)
				{
					i++;
				}
			}
			s.Wounds = i;
		}
	}

	private static double Clamp01(float v)
	{
		return (v < 0f) ? 0f : ((v > 1f) ? 1f : v);
	}
}
