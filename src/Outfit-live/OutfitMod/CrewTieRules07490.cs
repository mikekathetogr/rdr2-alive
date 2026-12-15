using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.490 (Mike 12 Dec 20:57: "wtf did my guy just tie a lawman for wtf." and his yes at 21:26 to:
// "crew tie lawmen only on your order" + "a downed gang man counts as given up"):
//  1) A lawman who gives up to one of your men is no longer claimed / tied on your men's own say-so: they keep him covered
//     and hold fire; he is tied only when YOU order it (F3 "Tie them all up", or a direct order). Kill: CrewTieLawOnOrder=false.
//  2) Once the fight is over, a gang man (not a lawman) who is down and can't stand (ragdoll, writhing, Wounds hands-off) near
//     your men counts as having given up: the nearest free man ties him (the same tie as "Tie them all up", vanilla hogtie).
//     One try per man, a second only after 2 minutes, so a failing tie never loops. Respects row 9 (ROE) like the hands-up
//     path: if row 9 says nobody takes hostages, nobody ties him. Kill: CrewTieDownedGang=false.
// 0.7.502 (Mike 12 Dec 21:33: "yes but can they tie down and cant stand people? i think thye will get stuck..."): he was right to worry -
// tonight the tie on the downed deputy (ragdoll) failed 6 times in a row (20:55:56-20:56:21 [TIEDIAG] "the tie did not take"), and
// 0.7.490 alone would have sent a man over every 2 minutes for ever. Now: a man still rolling or sliding (speed > 0.3) is left
// until he lies still, each downed man gets at most 2 tries in total, and after the second failure your men leave him and you get
// one line: hogtie him yourself if you want him (vanilla). A failed try already ends after 15 s, so nobody stands there stuck.
// Kill: Outfit.ini CrewTieDownedCap=false (back to 0.7.490).
// Log [CREWTIE].
public sealed partial class OutfitScript
{
	private readonly Dictionary<int, int> _ctDownTried07490 = new Dictionary<int, int>();

	private int _ctDownNext07490;

	private readonly Dictionary<int, int> _ctDownTries07502 = new Dictionary<int, int>();

	private readonly HashSet<int> _ctDownToldMike07502 = new HashSet<int>();

	private bool CrewLawOnOrder07490(int ped)
	{
		if (!Cfg.CrewTieLawOnOrder)
		{
			return false;
		}
		try
		{
			if (!IsLawman(ped))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		Log.Info("[CREWTIE] ped " + ped + " is a lawman who gave up to your man - covered and left alone; he's tied only on your order (Tie them all up)");
		return true;
	}

	private void CrewTieDownedTick07490(int now, bool fightOver)
	{
		if (!Cfg.CrewTieDownedGang || !fightOver || now - _ctDownNext07490 < 0)
		{
			return;
		}
		_ctDownNext07490 = now + 3000;
		if (!CrewHostageRules.CrewClaims(CrewPrio()))
		{
			return;
		}
		foreach (int k in _ctDownTried07490.Keys.ToList())
		{
			if (now - _ctDownTried07490[k] > 600000)
			{
				_ctDownTried07490.Remove(k);
			}
		}
		List<Follower> free = new List<Follower>();
		foreach (Follower f in Riders())
		{
			string why;
			if (f != null && f.Ped != 0 && !TieAllRiderBusy(f, out why) && !_ctRuns.Any((CrewTieRun r) => r.F == f))
			{
				free.Add(f);
			}
		}
		if (free.Count == 0)
		{
			return;
		}
		Ped[] all;
		try
		{
			all = World.GetAllPeds();
		}
		catch
		{
			return;
		}
		foreach (Ped p in all)
		{
			int h = p?.Handle ?? 0;
			if (h == 0 || h == Player)
			{
				continue;
			}
			if (_ctDownTried07490.TryGetValue(h, out var at) && now - at < 120000)
			{
				continue;
			}
			int tries02 = 0;
			if (Cfg.CrewTieDownedCap07502 && _ctDownTries07502.TryGetValue(h, out tries02) && tries02 >= 2)
			{
				CrewTieGaveUp07502(h, now);
				continue;
			}
			bool down;
			try
			{
				if (N.IsDead(h) || !N.IsHuman(h) || Dist(N.Coords(h), PPos) > 40f)
				{
					continue;
				}
				down = N.WoundsHandsOff(h) || N.IsRagdoll(h) || N.IsPedInWrithe(h);
			}
			catch
			{
				continue;
			}
			if (!down || _ctPend.ContainsKey(h) || _ctRuns.Any((CrewTieRun r) => r.Captive == h))
			{
				continue;
			}
			if (Cfg.CrewTieDownedCap07502)
			{
				float spd = 0f;
				try
				{
					spd = ENTITY.GET_ENTITY_SPEED(h);
				}
				catch
				{
				}
				if (spd > 0.3f)
				{
					continue;
				}
			}
			try
			{
				if (IsLawman(h))
				{
					continue;
				}
			}
			catch
			{
				continue;
			}
			if (!TieAllTargetSnap(h, out var ok, out var where, out var blk) || !ok)
			{
				continue;
			}
			Follower pick = free.OrderBy((Follower f) => Dist(N.Coords(f.Ped), where)).First();
			_ctDownTried07490[h] = now;
			if (Cfg.CrewTieDownedCap07502)
			{
				_ctDownTries07502[h] = tries02 + 1;
			}
			bool started = false;
			try
			{
				started = TieAllStart(pick, h);
			}
			catch (Exception ex)
			{
				Log.Dbg("[CREWTIE] start: " + ex.Message);
			}
			Log.Info("[CREWTIE] ped " + h + " is a downed gang man (can't stand) - counts as given up: " + (pick.M?.Name ?? "your man") + (started ? " goes to tie him" : " could not start the tie (one more try in 2 min)"));
			if (started)
			{
				free.Remove(pick);
				if (free.Count == 0)
				{
					break;
				}
			}
		}
	}

	private void CrewTieGaveUp07502(int h, int now)
	{
		if (_ctDownToldMike07502.Contains(h) || !_ctDownTried07490.TryGetValue(h, out var at) || now - at < 20000)
		{
			return;
		}
		bool tied = false;
		try
		{
			tied = IsHostage(h) || N.IsHogtied(h) || N.IsDead(h);
		}
		catch
		{
		}
		_ctDownToldMike07502.Add(h);
		if (_ctDownToldMike07502.Count > 256)
		{
			_ctDownToldMike07502.Clear();
		}
		if (tied)
		{
			return;
		}
		Log.Info("[CREWTIE] ped " + h + ": 2 ties on a downed man failed - your men leave him (yours to hogtie)");
		Report("Your men couldn't tie the man who's down. Hogtie him yourself if you want him.");
	}
}
