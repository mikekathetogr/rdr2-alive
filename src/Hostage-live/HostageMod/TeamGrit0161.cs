using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;

namespace HostageMod;

// 0.6.161 team grit (Mike 15 Dec 16:59 Athens: 1a "men going down, plus the boss dropping and being outnumbered - within
// reason, I DONT WANNA BREAK THE GAME BY MAKING EVERYONE BE COWARDS"; 2a "cowards give up, most run, the 1 or 2 toughest
// cover the retreat - but C [regroup] is also good if it made sense"; 3b "we should use the same underlying logic, survival
// instinct must be in each man as it is in me ... they are fucking cowboys and killers").
// Every side in a fight - each gang fighting you, and your own crew - has one team grit (100 at the start):
//   - each man down costs 55 / men-in-fight (min 3), a dead man 80 / men-in-fight; the boss going down costs 20
//     (enemy boss = the Nemesis leading them; your crew's boss = you);
//   - being outnumbered pulls it down while it lasts: 2:1 -10, 3:1 -20;
//   - 15 s without a new loss, it climbs back 1 a second.
// The side breaks at 40 (hard men - camp defenders, guards, hit squads, Nemesis riders - at 15). That is tough on purpose:
// 6 normal men fight on until about 5 are down, or 4 if you also outnumber them or drop their boss.
// When an enemy side breaks: a coward within 30 m of you throws down his gun and gives up, the 1-2 toughest (one per three
// standing) keep shooting for 20 s to cover, the rest run. If they get their nerve back (grit 60+), you are 70 m+ away and
// they still outnumber you, they turn and come back once.
// When your crew breaks (same numbers, same logic): the toughest 1-2 keep shooting, the rest fall back to you. Outfit owns
// the crew, so Hostage only says who does what (bus HostageMod.v1.TeamGrit(ped) -> "run" / "cover" / "") and Outfit moves
// them. They steady again at grit 55, or when the fight ends.
// Hostage.ini [TeamGrit] Enabled=false falls back to the 0.6.160 losses rule; BreakAt, HardBreakAt, CrewBreaks tune it.
internal sealed partial class HoldUp
{
	internal static bool TeamGritOn = true;

	internal static float GritBreakAt = 40f;

	internal static float GritHardBreakAt = 15f;

	internal static bool GritCrewBreaks = true;

	private const float LossDown0161 = 55f;

	private const float LossDead0161 = 80f;

	private const float LeaderHit0161 = 20f;

	private Side0160 _crew0161;

	private int _crewStanding0161 = 1;

	private int _enemyStanding0161;

	private bool _crewBroken0161;

	private readonly Dictionary<int, string> _roles0161 = new Dictionary<int, string>();

	private bool _gritBus0161;

	private void GritBus0161()
	{
		if (_gritBus0161)
		{
			return;
		}
		_gritBus0161 = true;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.TeamGrit", new Func<int, string>(RoleOf0161));
			Log.Info("[OWNERCHECK] team grit bus HostageMod.v1.TeamGrit published - Hostage says who runs or covers, Outfit moves the crew");
		}
		catch
		{
		}
	}

	internal string RoleOf0161(int ped)
	{
		try
		{
			lock (_roles0161)
			{
				return _roles0161.TryGetValue(ped, out var r) ? r : "";
			}
		}
		catch
		{
			return "";
		}
	}

	private void SetRole0161(int ped, string role)
	{
		lock (_roles0161)
		{
			if (string.IsNullOrEmpty(role))
			{
				_roles0161.Remove(ped);
			}
			else
			{
				_roles0161[ped] = role;
			}
		}
	}

	private static bool IsLeader0161(int ped)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("NemesisMod.v1.IsLeader") is Func<int, bool> f && f(ped);
		}
		catch
		{
			return false;
		}
	}

	private void GritUpdate0161(Side0160 s, int now, List<int> downAll, List<int> deadAll)
	{
		float men = Math.Max(3, s.Peak);
		foreach (int h in downAll)
		{
			if (s.LostDown.Add(h) && !s.LostDead.Contains(h))
			{
				s.Grit -= LossDown0161 / men;
				s.LastLossAt = now;
				LeaderCheck0161(s, h, now);
			}
		}
		foreach (int h2 in deadAll)
		{
			if (s.LostDead.Add(h2))
			{
				s.Grit -= s.LostDown.Contains(h2) ? (LossDead0161 - LossDown0161) / men : LossDead0161 / men;
				s.LostDown.Add(h2);
				s.LastLossAt = now;
				LeaderCheck0161(s, h2, now);
			}
		}
		if (s.LastGritAt != 0 && now - s.LastLossAt > 15000 && s.Grit < 100f)
		{
			s.Grit = Math.Min(100f, s.Grit + (now - s.LastGritAt) / 1000f);
		}
		s.LastGritAt = now;
	}

	private void LeaderCheck0161(Side0160 s, int h, int now)
	{
		if (s.LeaderDown)
		{
			return;
		}
		bool boss = (s.Rel == 0) ? (h == N.PlayerPed()) : IsLeader0161(h);
		if (boss)
		{
			s.LeaderDown = true;
			s.Grit -= LeaderHit0161;
			Log.Info("[TEAMGRIT] " + SideName0161(s) + ": their boss (ped " + h + ") is down - grit -" + LeaderHit0161 + " -> " + s.Grit.ToString("0"));
		}
	}

	private static string SideName0161(Side0160 s)
	{
		return (s.Rel == 0) ? "your crew" : ("side " + s.Rel.ToString("X8"));
	}

	private static float Outnumbered0161(int own, int other, out string why)
	{
		why = null;
		if (own <= 0)
		{
			return 0f;
		}
		float r = (float)other / own;
		if (r >= 3f)
		{
			why = "outnumbered " + other + " to " + own;
			return 20f;
		}
		if (r >= 2f)
		{
			why = "outnumbered " + other + " to " + own;
			return 10f;
		}
		return 0f;
	}

	private string GritBreaks0161(Side0160 s, int own, int other)
	{
		if (s.LostDown.Count == 0)
		{
			return null;
		}
		string why;
		float pen = Outnumbered0161(own, other, out why);
		float eff = s.Grit - pen;
		float at = s.Hard ? GritHardBreakAt : GritBreakAt;
		if (eff > at)
		{
			return null;
		}
		return "team grit " + eff.ToString("0") + " <= " + at.ToString("0") + (s.Hard ? " (hard men)" : "") + ": " + s.LostDead.Count + " dead, " + (s.LostDown.Count - s.LostDead.Count) + " down of " + s.Peak + (s.LeaderDown ? ", boss down" : "") + ((why != null) ? (", " + why) : "");
	}

	private void BreakRoles0161(Side0160 s, List<int> standingMen, int now, int pl, Vector3 pp)
	{
		List<int> run = new List<int>();
		List<int> left = new List<int>();
		foreach (int h in standingMen)
		{
			bool hard = Grit0160.IsHard(h);
			string pers = null;
			try
			{
				pers = PersonalityOf(h, pl, now, log: false);
			}
			catch
			{
			}
			if (!hard && pers == "coward" && Dist(N.Coords(h), pp) <= 30f)
			{
				try
				{
					BreakSurrender0161(h, pl, now);
					continue;
				}
				catch (Exception ex)
				{
					Log.Info("[TEAMGRIT] ped " + h + " coward give-up failed: " + ex.Message + " - he runs");
				}
			}
			left.Add(h);
		}
		int covers = Math.Min(2, left.Count / 3);
		foreach (int c in left.OrderByDescending((int x) => (Grit0160.IsHard(x) ? 1000 : 0) + SafeHealth0161(x)).Take(covers))
		{
			s.Cover.Add(c);
			SetRole0161(c, "cover");
			Log.Info("[TEAMGRIT] ped " + c + " stays behind to cover the others (20 s)");
		}
		s.CoverUntil = now + 20000;
		foreach (int h2 in left)
		{
			if (s.Cover.Contains(h2))
			{
				continue;
			}
			SetRole0161(h2, "run");
			try
			{
				N.SmartFlee(h2, pl, 250f);
			}
			catch
			{
			}
			run.Add(h2);
		}
		Log.Info("[TEAMGRIT] " + SideName0161(s) + " breaks: " + run.Count + " run, " + s.Cover.Count + " cover, " + (standingMen.Count - left.Count) + " give up");
	}

	private static int SafeHealth0161(int h)
	{
		try
		{
			return N.Health(h);
		}
		catch
		{
			return 0;
		}
	}

	private void BreakSurrender0161(int ped, int player, int now)
	{
		DropGunOnGround(ped);
		ReArmClear(ped);
		Sur sur = new Sur
		{
			At = now,
			LastNear = now,
			Name = "He",
			KeepMs = Math.Max(8000, Cfg.SurrenderGraceMs)
		};
		try
		{
			NemInfo nem = NemesisBridge.Lookup(ped, player, now, Cfg);
			if (nem != null && !string.IsNullOrEmpty(nem.Name))
			{
				sur.Name = nem.Name;
			}
		}
		catch
		{
		}
		LockHandsUp(ped, player, sur, first: true);
		_surrendered[ped] = sur;
		SgNow(ped, "team grit broke");
		_mem.Remove(ped);
		ApplyMorale(ped, player, now);
		_s.Hint("His friends are running - he throws down his gun.");
		Log.Info("[TEAMGRIT] ped " + ped + " (coward) gives up as his side breaks");
	}

	private bool TryRegroup0161(Side0160 s, int now, List<int> standingMen, float nearest, int pl)
	{
		if (!TeamGritOn || s.Regrouped || now - s.RetreatAt < 25000 || s.Grit < 60f || nearest < 70f || standingMen.Count < 2 || standingMen.Count < _crewStanding0161 + 1)
		{
			return false;
		}
		s.Regrouped = true;
		s.RetreatAt = 0;
		s.Cover.Clear();
		s.Helping.Clear();
		s.FarSince = 0;
		s.PullRolled = false;
		foreach (int h in standingMen)
		{
			SetRole0161(h, "");
			try
			{
				N.CombatPed(h, pl);
			}
			catch
			{
			}
		}
		Log.Info("[TEAMGRIT] " + SideName0161(s) + " regroups and comes back: grit " + s.Grit.ToString("0") + ", " + standingMen.Count + " of them vs " + _crewStanding0161 + " of you");
		try
		{
			CaptiveLedger0159.Tell?.Invoke("They've regrouped - they're coming back!");
		}
		catch
		{
		}
		return true;
	}

	// Your crew: same numbers, same logic. Called every second from RetreatTick0160 with the crew men it found.
	private void CrewGritTick0161(List<int> crewMen, int now, int pl)
	{
		GritBus0161();
		_enemyStanding0161 = 0;
		bool fight = false;
		foreach (Side0160 e in _sides0160.Values)
		{
			if (now - e.LastSeen < 10000 && e.RetreatAt == 0)
			{
				fight = true;
				_enemyStanding0161 += e.Standing;
			}
		}
		if (!fight)
		{
			if (_crew0161 != null)
			{
				if (_crewBroken0161)
				{
					Log.Info("[TEAMGRIT] your crew: fight over - they steady");
				}
				foreach (int m in _crew0161.Men)
				{
					SetRole0161(m, "");
				}
			}
			_crew0161 = null;
			_crewBroken0161 = false;
			_crewStanding0161 = 1 + crewMen.Count;
			return;
		}
		if (_crew0161 == null)
		{
			_crew0161 = new Side0160
			{
				Rel = 0
			};
		}
		Side0160 s = _crew0161;
		s.LastSeen = now;
		s.Men.Add(pl);
		foreach (int c in crewMen)
		{
			s.Men.Add(c);
		}
		List<int> standing = new List<int>();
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
			string body = exists ? HostageScript.WoundsBody(h) : "dead";
			if (!exists || body == "dead" || N.IsDead(h))
			{
				deadAll.Add(h);
			}
			else if (body == "unconscious" || body == "lfd" || body == "downed" || body == "writhing" || body == "bledout" || N.IsHogtied(h))
			{
				downAll.Add(h);
			}
			else
			{
				standing.Add(h);
			}
		}
		int total = standing.Count + downAll.Count + deadAll.Count;
		if (total > s.Peak)
		{
			s.Peak = total;
		}
		s.Standing = standing.Count;
		_crewStanding0161 = Math.Max(1, standing.Count);
		GritUpdate0161(s, now, downAll, deadAll);
		if (!GritCrewBreaks || !TeamGritOn)
		{
			return;
		}
		if (_crewBroken0161)
		{
			string w;
			if (s.Grit - Outnumbered0161(standing.Count, _enemyStanding0161, out w) >= 55f)
			{
				_crewBroken0161 = false;
				foreach (int m2 in s.Men)
				{
					SetRole0161(m2, "");
				}
				Log.Info("[TEAMGRIT] your crew steadies (grit " + s.Grit.ToString("0") + ") - back in the fight");
				try
				{
					CaptiveLedger0159.Tell?.Invoke("Your boys steady - they're back in it.");
				}
				catch
				{
				}
			}
			return;
		}
		string why = GritBreaks0161(s, standing.Count, _enemyStanding0161);
		if (why == null)
		{
			return;
		}
		_crewBroken0161 = true;
		List<int> men = standing.Where((int x) => x != pl).ToList();
		int covers = (men.Count >= 2) ? Math.Max(1, Math.Min(2, men.Count / 3)) : 0;
		HashSet<int> cover = new HashSet<int>(men.OrderByDescending((int x) => (Grit0160.IsHard(x) ? 1000 : 0) + SafeHealth0161(x)).Take(covers));
		foreach (int m3 in men)
		{
			SetRole0161(m3, cover.Contains(m3) ? "cover" : "run");
		}
		Log.Info("[TEAMGRIT] your crew breaks: " + why + " - " + (men.Count - cover.Count) + " fall back to you, " + cover.Count + " keep shooting");
		try
		{
			CaptiveLedger0159.Tell?.Invoke("Your boys are breaking - they fall back to you!");
		}
		catch
		{
		}
	}
}
