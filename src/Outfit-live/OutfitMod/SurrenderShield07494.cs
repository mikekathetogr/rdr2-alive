using System;
using System.Collections.Generic;
using System.Linq;
using RDR2.Native;

namespace OutfitMod;

// 0.7.494 (Mike 12 Dec 20:38 Q7, hard rule "a surrendered man is never shot or punched by crew"): at 20:33 camp man Irvin
// Middleton kept hitting surrendered Edmund Kearney for 10 s - the stand-down cleared his tasks, but the game re-tasked him
// onto the next enemy and his rounds kept landing on Kearney ("native fire, current target was not him (stood down)").
// Now a man who has given up (and isn't tied, or on your execute order) can only be hurt by YOU while he stays given up:
// your men's bullets and fists can't hurt him, whoever they're aiming at. Off again the moment he stops being given up,
// dies, or you order him executed. Log [SURRENDER-SHIELD]. Kill switch: Outfit.ini SurrenderShield=false.
public sealed partial class OutfitScript
{
	private readonly HashSet<int> _srShield07494 = new HashSet<int>();

	private int _srShieldAt07494;

	private void SurrenderShieldTick07494(int now)
	{
		if (!Cfg.SurrenderShield07494 || !Cfg.RespectSurrender)
		{
			SurrenderShieldClear07494("off");
			return;
		}
		if (now - _srShieldAt07494 < 400 && now >= _srShieldAt07494)
		{
			return;
		}
		_srShieldAt07494 = now;
		HashSet<int> want = new HashSet<int>();
		HashSet<int> cands = new HashSet<int>();
		try
		{
			foreach (int p in SrSeenKeys07360())
			{
				cands.Add(p);
			}
		}
		catch
		{
		}
		if (_pgNear != null)
		{
			foreach (int p2 in _pgNear)
			{
				cands.Add(p2);
			}
		}
		foreach (int p3 in _srShield07494)
		{
			cands.Add(p3);
		}
		foreach (int p4 in cands)
		{
			if (p4 == 0 || p4 == Player)
			{
				continue;
			}
			try
			{
				if (!N.Exists(p4) || N.IsDead(p4) || N.IsHogtied(p4) || IsHostage(p4))
				{
					continue;
				}
				if (SurrenderWhy07331(p4) == null && !SrSeenLive07360(p4))
				{
					continue;
				}
				if (_exRuns != null && _exRuns.Any((ExecRun r) => r != null && r.Victim == p4))
				{
					continue;
				}
				want.Add(p4);
			}
			catch
			{
			}
		}
		foreach (int p5 in want)
		{
			if (_srShield07494.Add(p5))
			{
				try
				{
					ENTITY.SET_ENTITY_ONLY_DAMAGED_BY_PLAYER(p5, true);
				}
				catch
				{
				}
				Log.Info("[SURRENDER-SHIELD] on " + CrewShotName07343(p5) + " (ped " + p5 + ") - gave up; only you can hurt him now");
			}
		}
		foreach (int p6 in _srShield07494.Where((int x) => !want.Contains(x)).ToList())
		{
			_srShield07494.Remove(p6);
			try
			{
				if (N.Exists(p6))
				{
					ENTITY.SET_ENTITY_ONLY_DAMAGED_BY_PLAYER(p6, false);
				}
			}
			catch
			{
			}
			Log.Info("[SURRENDER-SHIELD] off ped " + p6 + " (no longer given up, tied, dead or on an execute order)");
		}
	}

	private void SurrenderShieldClear07494(string why)
	{
		if (_srShield07494.Count == 0)
		{
			return;
		}
		foreach (int p in _srShield07494.ToList())
		{
			try
			{
				if (N.Exists(p))
				{
					ENTITY.SET_ENTITY_ONLY_DAMAGED_BY_PLAYER(p, false);
				}
			}
			catch
			{
			}
		}
		Log.Info("[SURRENDER-SHIELD] cleared " + _srShield07494.Count + " (" + why + ")");
		_srShield07494.Clear();
	}
}
