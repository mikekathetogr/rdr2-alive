using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;

namespace HostageMod;

// 0.6.160 retreat (Mike 12 Dec 01:11 "if im in a gunfight and i pull away and they still shooting they can tactical retreat
// or keep chasing ... retreat and take their wounded"; 14 Dec 20:57 "build the enemies retreat ... connect it without
// breaking the owner first thing, will probably need to be integrated in the hostage mod").
// Owners respected: Hostage owns fight-or-yield (this file), Wounds owns bodies (asked through WoundsMod.v1.BodyState,
// GetNeededTreatments, ApplyTreatmentBy), Nemesis owns names (not touched), Downed owns the law (lawmen never retreat here).
// A side fighting you (men of one relationship group in combat with you within 150 m) falls back together when:
//   1) losses: half the men it started with are down or dead (hard men - camp defenders, guards, hit squads - at 70%), or
//   2) you pull away: you are 60 m+ from all of them for 8 s and they choose to fall back instead of chasing
//      (normal men fall back 65% of the time, hard men only 30% - the rest keep chasing).
// Falling back = run from you (they still shoot if cornered); a man who is down but alive is picked up by the nearest
// retreating mate if you are 40 m+ away: Wounds does the first aid, then he runs with them. The dead are left behind.
// A side retreats once; after 3 min it can fight again. Surrender is unchanged: a cornered man still rolls his grit.
// Hostage.ini [Retreat] Enabled=false turns it off; LossPct, HardLossPct, PullAwayM, PullAwaySec, FallBackPct,
// HardFallBackPct, HelpWounded tune it.
internal sealed partial class HoldUp
{
	internal static bool RetreatOn = true;

	internal static int RetreatLossPct = 50;

	internal static int RetreatHardLossPct = 70;

	internal static float RetreatPullAwayM = 60f;

	internal static int RetreatPullAwaySec = 8;

	internal static int RetreatFallBackPct = 65;

	internal static int RetreatHardFallBackPct = 30;

	internal static bool RetreatHelpWounded = true;

	private sealed class Side0160
	{
		public uint Rel;

		public readonly HashSet<int> Men = new HashSet<int>();

		public int Peak;

		public int LastSeen;

		public int FarSince;

		public bool PullRolled;

		public int RetreatAt;

		public bool Hard;

		public readonly Dictionary<int, int> Helping = new Dictionary<int, int>();

		public readonly HashSet<int> Tried = new HashSet<int>();

		// 0.6.161 team grit
		public float Grit = 100f;

		public readonly HashSet<int> LostDown = new HashSet<int>();

		public readonly HashSet<int> LostDead = new HashSet<int>();

		public bool LeaderDown;

		public int LastLossAt;

		public int LastGritAt;

		public bool Regrouped;

		public readonly HashSet<int> Cover = new HashSet<int>();

		public int CoverUntil;

		public int Standing;
	}

	private readonly Dictionary<uint, Side0160> _sides0160 = new Dictionary<uint, Side0160>();

	private int _retreatAt0160;

	private readonly Random _retreatRng0160 = new Random();

	internal void RetreatTick0160(int now)
	{
		if (!RetreatOn || now - _retreatAt0160 < 1000)
		{
			return;
		}
		_retreatAt0160 = now;
		int pl = N.PlayerPed();
		if (pl == 0 || N.IsDead(pl))
		{
			_sides0160.Clear();
			return;
		}
		Vector3 pp = N.Coords(pl);
		Ped[] all;
		try
		{
			all = World.GetAllPeds();
		}
		catch
		{
			return;
		}
		Dictionary<uint, List<int>> fighting = new Dictionary<uint, List<int>>();
		List<int> crewMen = new List<int>();
		foreach (Ped p in all)
		{
			int h = p?.Handle ?? 0;
			if (h == 0 || h == pl)
			{
				continue;
			}
			try
			{
				if (!N.Exists(h) || N.IsDead(h) || !N.IsHuman(h) || Dist(N.Coords(h), pp) > 150f)
				{
					continue;
				}
				bool crewMan = false;
				try
				{
					crewMan = _chIsMember != null && _chIsMember(h);
				}
				catch
				{
				}
				if (crewMan)
				{
					crewMen.Add(h);
					continue;
				}
				if (!N.IsInCombatWith(h, pl))
				{
					continue;
				}
				if (NotOurs0160(h))
				{
					continue;
				}
				uint rel = N.RelGroup(h);
				if (!fighting.TryGetValue(rel, out var l))
				{
					fighting[rel] = l = new List<int>();
				}
				l.Add(h);
			}
			catch
			{
			}
		}
		foreach (KeyValuePair<uint, List<int>> kv in fighting)
		{
			if (!_sides0160.TryGetValue(kv.Key, out var s))
			{
				_sides0160[kv.Key] = s = new Side0160
				{
					Rel = kv.Key
				};
			}
			s.LastSeen = now;
			foreach (int h2 in kv.Value)
			{
				if (s.Men.Add(h2) && !s.Hard && Grit0160.IsHard(h2))
				{
					s.Hard = true;
				}
			}
		}
		try
		{
			CrewGritTick0161(crewMen, now, pl);
		}
		catch (Exception exC)
		{
			Log.Info("[TEAMGRIT] crew error: " + exC.Message);
		}
		List<uint> drop = new List<uint>();
		foreach (Side0160 s2 in _sides0160.Values)
		{
			try
			{
				SideTick0160(s2, now, pl, pp, drop);
			}
			catch (Exception ex)
			{
				Log.Info("[RETREAT] side error: " + ex.Message);
				drop.Add(s2.Rel);
			}
		}
		foreach (uint d in drop)
		{
			if (_sides0160.TryGetValue(d, out var gone))
			{
				foreach (int m in gone.Men)
				{
					SetRole0161(m, "");
				}
			}
			_sides0160.Remove(d);
		}
	}

	private bool NotOurs0160(int h)
	{
		if (_surrendered.ContainsKey(h))
		{
			return true;
		}
		try
		{
			if (_chIsMember != null && _chIsMember(h))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("HostageMod.v1.IsCaptive") is Func<int, bool> cap && cap(h))
			{
				return true;
			}
		}
		catch
		{
		}
		// Lawmen belong to Downed: they never retreat through this.
		string relName = null;
		try
		{
			uint rel = N.RelGroup(h);
			if (rel == N.Hash("REL_COP") || rel == N.Hash("REL_PINKERTONS") || rel == N.Hash("REL_GUAMA_LAW") || rel == N.Hash("REL_BOUNTY_HUNTER"))
			{
				relName = "law";
			}
		}
		catch
		{
		}
		return relName != null;
	}

	private void SideTick0160(Side0160 s, int now, int pl, Vector3 pp, List<uint> drop)
	{
		int standing = 0;
		int down = 0;
		int dead = 0;
		float nearest = float.MaxValue;
		List<int> standingMen = new List<int>();
		List<int> downMen = new List<int>();
		List<int> downAll = new List<int>();
		List<int> deadAll = new List<int>();
		foreach (int h in s.Men)
		{
			bool exists = false;
			try
			{
				exists = N.Exists(h);
			}
			catch
			{
			}
			if (!exists)
			{
				dead++;
				deadAll.Add(h);
				continue;
			}
			string body = HostageScript.WoundsBody(h);
			if (body == "dead" || N.IsDead(h))
			{
				dead++;
				deadAll.Add(h);
				continue;
			}
			if (_surrendered.ContainsKey(h) || N.IsHogtied(h))
			{
				down++;
				downAll.Add(h);
				continue;
			}
			if (body == "unconscious" || body == "lfd" || body == "downed" || body == "writhing")
			{
				down++;
				downMen.Add(h);
				downAll.Add(h);
				continue;
			}
			standing++;
			standingMen.Add(h);
			float d = Dist(N.Coords(h), pp);
			if (d < nearest)
			{
				nearest = d;
			}
		}
		int total = standing + down + dead;
		if (total > s.Peak)
		{
			s.Peak = total;
		}
		s.Standing = standing;
		GritUpdate0161(s, now, downAll, deadAll);
		if (standing == 0)
		{
			if (now - s.LastSeen > 30000)
			{
				drop.Add(s.Rel);
			}
			return;
		}
		if (s.RetreatAt != 0)
		{
			if (now - s.RetreatAt > 180000)
			{
				Log.Info("[RETREAT] side " + s.Rel.ToString("X8") + " can fight again (3 min since they fell back)");
				drop.Add(s.Rel);
				return;
			}
			if (TryRegroup0161(s, now, standingMen, nearest, pl))
			{
				return;
			}
			KeepRetreating0160(s, standingMen, downMen, now, pl, pp);
			return;
		}
		if (now - s.LastSeen > 60000)
		{
			drop.Add(s.Rel);
			return;
		}
		int lost = down + dead;
		string why = null;
		if (TeamGritOn)
		{
			why = GritBreaks0161(s, standing, _crewStanding0161);
		}
		else
		{
			int lossPct = s.Hard ? RetreatHardLossPct : RetreatLossPct;
			if (s.Peak >= 2 && lost >= 1 && lost * 100 >= s.Peak * lossPct)
			{
				why = lost + " of " + s.Peak + " down or dead (" + lossPct + "% rule" + (s.Hard ? ", hard men" : "") + ")";
			}
		}
		if (why == null)
		{
			if (nearest >= RetreatPullAwayM)
			{
				if (s.FarSince == 0)
				{
					s.FarSince = now;
				}
				if (!s.PullRolled && now - s.FarSince >= RetreatPullAwaySec * 1000)
				{
					s.PullRolled = true;
					int pct = s.Hard ? RetreatHardFallBackPct : RetreatFallBackPct;
					int roll = _retreatRng0160.Next(100);
					if (roll < pct)
					{
						why = "you pulled away " + (int)nearest + " m - they chose to fall back (" + roll + " < " + pct + ")";
					}
					else
					{
						Log.Info("[RETREAT] side " + s.Rel.ToString("X8") + ": you pulled away " + (int)nearest + " m - they keep chasing (" + roll + " >= " + pct + ")");
					}
				}
			}
			else
			{
				s.FarSince = 0;
				s.PullRolled = false;
			}
		}
		if (why == null)
		{
			return;
		}
		s.RetreatAt = now;
		Log.Info("[RETREAT] side " + s.Rel.ToString("X8") + " falls back: " + why + " - " + standing + " running, " + downMen.Count + " wounded on the ground, " + dead + " dead left");
		try
		{
			CaptiveLedger0159.Tell?.Invoke(standing == 1 ? "He's falling back." : "They're falling back.");
		}
		catch
		{
		}
		BreakRoles0161(s, standingMen, now, pl, pp);
	}

	private void KeepRetreating0160(Side0160 s, List<int> standingMen, List<int> downMen, int now, int pl, Vector3 pp)
	{
		bool coverOver = now >= s.CoverUntil;
		foreach (int h in standingMen)
		{
			if (s.Helping.ContainsKey(h))
			{
				continue;
			}
			if (s.Cover.Contains(h))
			{
				if (!coverOver)
				{
					continue;
				}
				s.Cover.Remove(h);
				Log.Info("[TEAMGRIT] ped " + h + " stops covering and runs after his friends");
			}
			try
			{
				if (!N.IsFleeing(h) && Dist(N.Coords(h), pp) < 120f && !_surrendered.ContainsKey(h))
				{
					N.SmartFlee(h, pl, 250f);
				}
			}
			catch
			{
			}
		}
		if (!RetreatHelpWounded || downMen.Count == 0)
		{
			return;
		}
		foreach (int w in downMen)
		{
			if (Dist(N.Coords(w), pp) < 40f || s.Helping.ContainsValue(w))
			{
				continue;
			}
			int best = 0;
			float bd = 60f;
			foreach (int h2 in standingMen)
			{
				if (s.Helping.ContainsKey(h2))
				{
					continue;
				}
				float d = Dist(N.Coords(h2), N.Coords(w));
				if (d < bd && Dist(N.Coords(h2), pp) >= 40f && !s.Cover.Contains(h2))
				{
					bd = d;
					best = h2;
				}
			}
			if (best == 0)
			{
				continue;
			}
			s.Helping[best] = w;
			try
			{
				N.ClearTasks(best);
				N.FollowOffset(best, w, new Vector3(0.6f, 0f, 0f), 2f, 0.8f, walkOnly: false);
			}
			catch
			{
			}
			Log.Info("[RETREAT] ped " + best + " goes back for wounded mate " + w + " (" + (int)bd + " m)");
			break;
		}
		List<int> done = new List<int>();
		foreach (KeyValuePair<int, int> kv in s.Helping)
		{
			int helper = kv.Key;
			int w2 = kv.Value;
			bool stop = false;
			string how = null;
			try
			{
				if (!N.Exists(helper) || N.IsDead(helper) || !N.Exists(w2) || N.IsDead(w2) || HostageScript.WoundsBody(w2) == "dead")
				{
					stop = true;
					how = "helper or wounded gone/dead";
				}
				else if (Dist(N.Coords(helper), pp) < 25f || Dist(N.Coords(w2), pp) < 25f)
				{
					stop = true;
					how = "you came too close - he runs";
				}
				else if (HostageScript.WoundsBody(w2) == "awake")
				{
					stop = true;
					how = "wounded is on his feet";
				}
				else if (Dist(N.Coords(helper), N.Coords(w2)) < 2.5f && s.Tried.Add(helper))
				{
					string[] need = (AppDomain.CurrentDomain.GetData("WoundsMod.v1.GetNeededTreatments") as Func<int, string[]>)?.Invoke(w2);
					Func<int, int, string, float, bool> apply = AppDomain.CurrentDomain.GetData("WoundsMod.v1.ApplyTreatmentBy") as Func<int, int, string, float, bool>;
					if (need != null && need.Length > 0 && apply != null && apply(helper, w2, need[0], 0.5f))
					{
						Log.Info("[RETREAT] ped " + helper + " patches up " + w2 + " (" + need[0] + ", by Wounds)");
					}
					else
					{
						Log.Info("[RETREAT] ped " + helper + " could not patch up " + w2 + " (Wounds said no or nothing to treat) - he waits with him a little");
					}
				}
				if (!stop && now - s.RetreatAt > 45000)
				{
					stop = true;
					how = "took too long";
				}
			}
			catch
			{
				stop = true;
				how = "error";
			}
			if (stop)
			{
				done.Add(helper);
				Log.Info("[RETREAT] ped " + helper + " stops helping " + w2 + ": " + how);
				try
				{
					N.SmartFlee(helper, pl, 250f);
					if (how == "wounded is on his feet")
					{
						N.SmartFlee(w2, pl, 250f);
					}
				}
				catch
				{
				}
			}
		}
		foreach (int d in done)
		{
			s.Helping.Remove(d);
		}
	}
}
