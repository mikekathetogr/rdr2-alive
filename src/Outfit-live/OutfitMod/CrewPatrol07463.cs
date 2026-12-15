using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.463 (Mike 11 Dec: patrols with REAL men): where your gang holds the most ground, your own men ride patrol.
// The patrol timer already sends 2-4 riders of whichever gang owns the district along the road 120-220 m from you; it
// skipped your own gang ("vdl"). Now, when the owner is you, CrewPatrolMen (2) real members who are resting at camp
// (state home, not recovering, not standing at camp / lounging in town) ride that road instead: their own looks, guns
// and names, friendly blips "Name (patrol)". Same rules as rival patrols: never in town (PatrolNotInTownM), gone after
// PatrolLifeMs or past PatrolDespawnM, nothing during a story mission. While out they show as "(riding patrol)" in the
// gang menu; calling one from the menu brings him off patrol and rides him in as usual. Hold G on one: "Ride with me"
// (he joins your posse, same body) - shown only while your posse has room.
// If they meet rivals or the law they fight, and you get one line: "Eph's patrol is under fire, 300 m north".
// A man killed on patrol is dead the same way a posse man is (DeadStayDead); a man who comes back badly hurt recovers
// at camp. Posted men and men riding with you are never taken.
// Kill switch: Outfit.ini CrewPatrol=false (CrewPatrolMen).
public sealed partial class OutfitScript
{
	private sealed class CrewRider07463
	{
		public Member M;

		public int Ped;

		public int Horse;

		public int Blip;
	}

	private readonly List<CrewRider07463> _crewPatrol07463 = new List<CrewRider07463>();

	private int _crewPatrolStarted07463;

	private bool _crewPatrolPending07463;

	private bool _crewPatrolFireSaid07463;

	private int _crewPatrolLeader07463;

	internal List<int> CrewPatrolPeds07463()
	{
		List<int> list = new List<int>();
		foreach (CrewRider07463 r in _crewPatrol07463)
		{
			if (r.Ped != 0)
			{
				list.Add(r.Ped);
			}
		}
		return list;
	}

	private static string DirWord07463(float dx, float dy)
	{
		double deg = Math.Atan2(dx, dy) * 180.0 / Math.PI;
		if (deg < 0.0)
		{
			deg += 360.0;
		}
		string[] names = new string[8] { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
		return names[(int)Math.Round(deg / 45.0) % 8];
	}

	private List<Member> CrewPatrolFree07463()
	{
		long gm = GameMin();
		return (from m in Store.Data.Members
			where StateCode(m) == "home" && m.RecoverUntilMin <= gm && m.Model != 0 && BodiesOf(m).Count == 0
			orderby Rng.Next()
			select m).ToList();
	}

	// Called by PatrolTick when your gang holds the most ground here and a patrol is due.
	private void SpawnCrewPatrol07463(Vector3 from, Vector3 to)
	{
		if (_crewPatrol07463.Count > 0 || _crewPatrolPending07463)
		{
			PatrolSkip("your own patrol is still out");
			return;
		}
		int need = Math.Max(1, Cfg.CrewPatrolMen);
		List<Member> men = CrewPatrolFree07463().Take(need).ToList();
		if (men.Count < need)
		{
			PatrolSkip("your ground, but only " + men.Count + " of your men are free at camp (a patrol needs " + need + ")");
			return;
		}
		if (PoolHold07424("crew patrol"))
		{
			return;
		}
		foreach (Member m in men)
		{
			m.State = "patrol";
		}
		Store.Dirty();
		_crewPatrolPending07463 = true;
		_crewPatrolLeader07463 = 0;
		uint hm = N.Hash2(Cfg.FollowerHorseModel);
		WithModel(hm, delegate(bool okH)
		{
			CrewPatrolSpawnNext07463(men, 0, from, to, hm, okH);
		});
	}

	private void CrewPatrolSpawnNext07463(List<Member> men, int i, Vector3 from, Vector3 to, uint hm, bool okH)
	{
		if (i >= men.Count)
		{
			_crewPatrolPending07463 = false;
			try
			{
				STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(hm);
			}
			catch
			{
			}
			_crewPatrolStarted07463 = Now;
			_crewPatrolFireSaid07463 = false;
			if (_crewPatrol07463.Count == 0)
			{
				Log.Info("PATROL (yours): nobody could be spawned - all back at camp");
				return;
			}
			string names = string.Join(" and ", _crewPatrol07463.Select((CrewRider07463 r) => r.M.Name));
			Log.Info("PATROL (yours) " + names + " ride your ground, " + Dist2D(from, PPos).ToString("0") + " m out, to " + to.X.ToString("0") + "," + to.Y.ToString("0"));
			Toast07386("crewpatrol", names + " are riding patrol on your ground.");
			return;
		}
		Member m = men[i];
		WithModel(m.Model, delegate(bool ok)
		{
			if (!ok || m.State != "patrol" || !Cfg.CrewPatrol)
			{
				if (m.State == "patrol")
				{
					m.State = "home";
				}
				Log.Info("PATROL (yours) " + m.Name + ": " + ((!ok) ? "model did not load" : "called off") + " - stays at camp");
				CrewPatrolSpawnNext07463(men, i + 1, from, to, hm, okH);
				return;
			}
			Vector3 at = new Vector3(from.X + (float)(i % 2) * 2.5f, from.Y + (float)(i / 2) * 3f, from.Z + 0.5f);
			int ped = CreatePed(m.Model, at, 0f);
			if (ped == 0)
			{
				m.State = "home";
				Log.Info("PATROL (yours) " + m.Name + ": could not be placed - stays at camp");
				CrewPatrolSpawnNext07463(men, i + 1, from, to, hm, okH);
				return;
			}
			int horse = (okH ? CreatePed(hm, at, 0f) : 0);
			int blip = 0;
			try
			{
				N.SetMission(ped);
				ApplyLook(ped, m);
				PED.SET_BLOCKING_OF_NON_TEMPORARY_EVENTS(ped, toggle: false);
				PED.SET_PED_RELATIONSHIP_GROUP_HASH(ped, RelPlayer());
				PED.SET_PED_FLEE_ATTRIBUTES(ped, 0, enable: false);
				PED.SET_PED_COMBAT_ATTRIBUTES(ped, 46, enabled: true);
				PED.SET_PED_COMBAT_ATTRIBUTES(ped, 5, enabled: true);
				PED.SET_PED_ACCURACY(ped, 45);
				ClaimName(ped, m.Name ?? "Your man", force: true);
				PED.SET_PED_CAN_BE_TARGETTED_BY_PLAYER(ped, N.PlayerId(), toggle: true);
				ArmMember(ped, m);
				ApplyStats(ped, m);
				if (horse != 0)
				{
					N.SetOntoMount(ped, horse, -1);
				}
				if (_crewPatrolLeader07463 == 0)
				{
					_crewPatrolLeader07463 = ped;
					TASK.TASK_GO_TO_COORD_ANY_MEANS(ped, to.X, to.Y, to.Z, Cfg.PatrolSpeed, 0, p6: false, 786603, -1f);
				}
				else
				{
					Function.Call(3479844549214047358uL, ped, _crewPatrolLeader07463, (i % 2 == 0) ? (-2f) : 2f, -3f * (float)((i + 1) / 2), 0f, Cfg.PatrolSpeed, -1, 3f, true, false, false, false, false, false);
				}
				PED.SET_PED_KEEP_TASK(ped, toggle: true);
				if (Cfg.FollowerBlips)
				{
					blip = MAP.BLIP_ADD_FOR_ENTITY(N.Hash2(string.IsNullOrWhiteSpace(Cfg.MemberBlipStyle) ? "BLIP_STYLE_FRIENDLY" : Cfg.MemberBlipStyle.Trim()), ped);
					if (blip != 0)
					{
						MAP._SET_BLIP_NAME(blip, (m.Name ?? "Your man") + " (patrol)");
					}
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("crew patrol rider: " + ex.Message);
			}
			_crewPatrol07463.Add(new CrewRider07463
			{
				M = m,
				Ped = ped,
				Horse = horse,
				Blip = blip
			});
			try
			{
				STREAMING.SET_MODEL_AS_NO_LONGER_NEEDED(m.Model);
			}
			catch
			{
			}
			CrewPatrolSpawnNext07463(men, i + 1, from, to, hm, okH);
		});
	}

	private void CrewPatrolDropBlip07463(CrewRider07463 r)
	{
		try
		{
			if (r.Blip != 0)
			{
				N.RemoveBlip(r.Blip);
			}
		}
		catch
		{
		}
		r.Blip = 0;
	}

	// Takes one man off patrol and back to camp (his body is removed). Returns true if he was on patrol.
	private bool CrewPatrolHome07463(CrewRider07463 r, string why)
	{
		CrewPatrolDropBlip07463(r);
		bool hurt = false;
		bool alive = N.Exists(r.Ped) && !N.IsDead(r.Ped);
		if (alive)
		{
			try
			{
				int hp = N.Health(r.Ped);
				int mx = N.MaxHealth(r.Ped);
				hurt = mx > 0 && hp < mx / 2;
			}
			catch
			{
			}
			Delete(r.Ped);
		}
		else if (N.Exists(r.Ped))
		{
			Release(r.Ped);
		}
		if (r.Horse != 0)
		{
			try
			{
				if (N.Exists(r.Horse) && !N.IsDead(r.Horse) && (!N.IsOnMount(Player) || N.GetMount(Player) != r.Horse))
				{
					Delete(r.Horse);
				}
				else
				{
					Release(r.Horse);
				}
			}
			catch
			{
			}
		}
		_crewPatrol07463.Remove(r);
		if (r.M != null && r.M.State == "patrol")
		{
			r.M.State = "home";
			if (hurt)
			{
				try
				{
					StartRecover(r.M, 0.5f, "patrol");
				}
				catch
				{
				}
			}
			Store.Dirty();
		}
		Log.Info("PATROL (yours) " + (r.M?.Name ?? "?") + " back at camp (" + why + ")" + (hurt ? " - hurt, recovering" : ""));
		return true;
	}

	// From the gang menu: calling a man who is out on patrol takes him off it first.
	internal void CrewPatrolRecall07463(Member m)
	{
		CrewRider07463 r = _crewPatrol07463.FirstOrDefault((CrewRider07463 x) => x.M == m);
		if (r != null)
		{
			CrewPatrolHome07463(r, "you called him");
		}
		else if (m != null && m.State == "patrol")
		{
			m.State = "home";
			Store.Dirty();
		}
	}

	private void CrewPatrolUpkeep07463(int now, bool mission)
	{
		if (_crewPatrol07463.Count == 0 || _crewPatrolPending07463)
		{
			return;
		}
		bool old = now - _crewPatrolStarted07463 > Cfg.PatrolLifeMs;
		for (int i = _crewPatrol07463.Count - 1; i >= 0; i--)
		{
			CrewRider07463 r = _crewPatrol07463[i];
			if (r.M == null || r.M.State != "patrol")
			{
				CrewPatrolDropBlip07463(r);
				_crewPatrol07463.RemoveAt(i);
				continue;
			}
			if (!N.Exists(r.Ped))
			{
				CrewPatrolHome07463(r, "body gone");
				continue;
			}
			if (N.IsDead(r.Ped))
			{
				if (DeathHeld0997(r.Ped, r.M.Name))
				{
					continue;
				}
				CrewPatrolDropBlip07463(r);
				_crewPatrol07463.RemoveAt(i);
				MarkDead0991(r.M, r.Ped, "killed riding patrol", "patrol");
				Release(r.Ped);
				if (r.Horse != 0)
				{
					Release(r.Horse);
				}
				continue;
			}
			float dx = N.Coords(r.Ped).X - PPos.X;
			float dy = N.Coords(r.Ped).Y - PPos.Y;
			float d = (float)Math.Sqrt(dx * dx + dy * dy);
			bool combat = false;
			try
			{
				combat = PED.IS_PED_IN_COMBAT(r.Ped, 0);
			}
			catch
			{
			}
			if (combat && !_crewPatrolFireSaid07463)
			{
				_crewPatrolFireSaid07463 = true;
				string line = r.M.Name + "'s patrol is under fire, " + ((int)(d / 10f) * 10) + " m " + DirWord07463(dx, dy) + ".";
				Toast07386("crewpatrol", line);
				Log.Info("PATROL (yours) " + line);
			}
			if (mission || !Cfg.CrewPatrol || d > Cfg.PatrolDespawnM || (old && !combat))
			{
				CrewPatrolHome07463(r, mission ? "story mission" : ((!Cfg.CrewPatrol) ? "switched off" : ((d > Cfg.PatrolDespawnM) ? "far away" : "patrol over")));
			}
		}
	}

	// Hold G on a man out on patrol: "Ride with me" (same body joins your posse).
	private bool CrewPatrolPrompts07463(int target, ref int anchor, ref string ptitle)
	{
		if (target == 0 || _crewPatrol07463.Count == 0)
		{
			return false;
		}
		CrewRider07463 r = _crewPatrol07463.FirstOrDefault((CrewRider07463 x) => x.Ped == target);
		if (r == null || r.M == null || !N.Exists(target) || N.IsDead(target))
		{
			return false;
		}
		anchor = target;
		ptitle = (r.M.Name ?? "Your man") + " (your man, on patrol)";
		bool room = RidingCount < Cfg.PosseCap;
		_person.Show("order", room ? "Ride with me" : ("Ride with me (posse full " + RidingCount + "/" + Cfg.PosseCap + ")"), delegate
		{
			CrewPatrolJoin07463(r);
		}, room);
		return true;
	}

	private void CrewPatrolJoin07463(CrewRider07463 r)
	{
		if (!_crewPatrol07463.Contains(r) || RidingCount >= Cfg.PosseCap || !N.Exists(r.Ped) || N.IsDead(r.Ped))
		{
			return;
		}
		CrewPatrolDropBlip07463(r);
		_crewPatrol07463.Remove(r);
		if (_crewPatrolLeader07463 == r.Ped)
		{
			_crewPatrolLeader07463 = 0;
		}
		r.M.State = "home";
		MakeFollower(r.M, r.Ped);
		Follower f = FollowerOf(r.Ped);
		if (f != null && r.Horse != 0 && N.Exists(r.Horse) && !N.IsDead(r.Horse))
		{
			f.Horse = r.Horse;
		}
		Log.Info("PATROL (yours) " + r.M.Name + " leaves the patrol and rides with you (same body)");
		Say((r.M.Name ?? "Your man") + " falls in with you.");
	}
}
