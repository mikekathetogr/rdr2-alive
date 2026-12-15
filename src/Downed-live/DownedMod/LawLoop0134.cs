using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace DownedMod;

// 0.1.34 (Mike 13 Dec 03:23-03:34, Q58-Q65 "they jailed me, still wanted ... spawned and they still hunt me ... once i kill
// them the wanted level should stop ... in any town i got more than 30% nobody shall bat an eye"). Downed is the law master:
//  1) ClearLawVerified: every jail / arrest / camp / roadside wake clears wanted level + score + bounty + bounty-hunter
//     pursuit, then CHECKS it (wanted level, law incident, bounty) at +2 s and +10 s and clears again if anything is back.
//     The log shows the real state, not the call. [Law] VerifiedClear.
//  2) Safe wake: health at least WakeHealthPct (80%), and NoDownSec (60 s) you can't be put down. For WantedOffSec (60 s)
//     the game can't give you a wanted level. Both end the moment you shoot or swing at someone. [SafeWake].
//  3) Watch: for 60 s after a wake, any wanted/bounty that comes back is logged with the nearest armed man and cleared.
//     [Law] WakeWatch.
//  4) Chase ends: once lawmen have been on you, the wanted ends when none of them is alive within 250 m (you killed them
//     or they're gone) or none has seen you for LostSightSec (20 s). The bounty for the crime stays; the chase stops.
//     [Law] ChaseEndsOnKillOrLost, LostSightSec.
//  5) Your towns: where your turf share is OwnTownPct (30%) or more (Outfit bus OutfitMod.v1.TurfShareHere), the game
//     can't give you a wanted level at all. [Law] OwnTownImmune, OwnTownPct.
//  6) Pardon (Mike 03:26 "I WANT A FUCKING PARDON NEXT GAME"): once, 20 s after the next load, everything law is
//     cleared and the law mods are told (bus KATHETO.LawWipe.v1). Marker scripts\Downed.pardon1213.done. [Downed] Pardon1213.
public partial class DownedScript
{
	private int _lcCheck2At0134;

	private int _lcCheck10At0134;

	private string _lcWhy0134 = "";

	private int _safeUntil0134;

	private int _wantedOffUntil0134;

	private int _watchUntil0134;

	private int _nextWatchLog0134;

	private bool _wantedOffSet0134;

	private int _nextChase0134;

	private bool _chaseEngaged0134;

	private int _chaseLastSeen0134;

	private int _chaseNoneSince0134;

	private bool _ownTownOn0134;

	private int _nextOwnTown0134;

	private int _pardonDue0134;

	private bool _pardonDone0134;

	private const string PardonToken0134 = "pardon-20261213";

	internal void ClearLawVerified(string why)
	{
		if (!Cfg.VerifiedClear0134)
		{
			return;
		}
		ClearLawOnce0134();
		int now = Game.GameTime;
		_lcWhy0134 = why ?? "";
		_lcCheck2At0134 = now + 2000;
		_lcCheck10At0134 = now + 10000;
		Log.Info("[LAWCLEAR] " + _lcWhy0134 + ": cleared - now " + LawState0134());
	}

	private void ClearLawOnce0134()
	{
		try
		{
			N.ClearBounty();
		}
		catch
		{
		}
		try
		{
			N.SetBounty(0);
		}
		catch
		{
		}
		try
		{
			N.ClearWantedScore();
		}
		catch
		{
		}
		try
		{
			N.ClearWantedLevel();
		}
		catch
		{
		}
		try
		{
			LAW._SET_BOUNTY_HUNTER_PURSUIT_CLEARED();
		}
		catch
		{
		}
	}

	private bool LawOn0134(out int wanted, out bool incident, out int bounty)
	{
		wanted = 0;
		incident = false;
		bounty = 0;
		int pid = N.PlayerId();
		try
		{
			wanted = PLAYER.GET_PLAYER_WANTED_LEVEL(pid);
		}
		catch
		{
		}
		try
		{
			incident = LAW.IS_LAW_INCIDENT_ACTIVE(pid);
		}
		catch
		{
		}
		try
		{
			bounty = N.Bounty();
		}
		catch
		{
		}
		return wanted > 0 || incident;
	}

	private string LawState0134()
	{
		LawOn0134(out var w, out var inc, out var b);
		return "wanted " + w + ", law incident " + inc + ", bounty " + b + "c";
	}

	private void LawAfterWake0134(int now, string kind)
	{
		ClearLawVerified("woke (" + kind + ")");
		if (Cfg.WakeHealthPct0134 > 0)
		{
			SetWakeHealth((float)Cfg.WakeHealthPct0134 / 100f);
		}
		if (Cfg.NoDownSec0134 > 0)
		{
			_safeUntil0134 = now + Cfg.NoDownSec0134 * 1000;
			_protectUntil = Math.Max(_protectUntil, _safeUntil0134);
		}
		if (Cfg.WantedOffSec0134 > 0)
		{
			_wantedOffUntil0134 = now + Cfg.WantedOffSec0134 * 1000;
			SetWantedOff0134(on: true, "after wake");
		}
		if (Cfg.WakeWatch0134)
		{
			_watchUntil0134 = now + 60000;
			_nextWatchLog0134 = now + 1000;
		}
		Log.Info("[SAFEWAKE] " + kind + ": hp " + N.Health(_player) + "/" + N.MaxHealth(_player) + ", can't be downed " + Cfg.NoDownSec0134 + " s, no wanted " + Cfg.WantedOffSec0134 + " s (ends if you attack)");
	}

	private void SetWantedOff0134(bool on, string why)
	{
		if (on == _wantedOffSet0134)
		{
			return;
		}
		try
		{
			PLAYER._SET_DISABLE_PLAYER_WANTED_LEVEL(N.PlayerId(), on);
			_wantedOffSet0134 = on;
			Log.Info("[LAWOFF] wanted level " + (on ? "OFF" : "back on") + " (" + why + ")");
		}
		catch (Exception ex)
		{
			Log.Error("[LAWOFF] " + ex.Message);
		}
	}

	private bool PlayerAttacking0134()
	{
		try
		{
			if (Function.Call<bool>(3774412487161016737uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(_player) }))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (Function.Call<bool>(5629670148008661337uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(_player) }) && N.ControlPressed(N.Hash("INPUT_MELEE_ATTACK")))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void LawLoopTick0134(int now)
	{
		PardonTick0134(now);
		if (_lcCheck2At0134 != 0 && now >= _lcCheck2At0134)
		{
			_lcCheck2At0134 = 0;
			LawRecheck0134("+2 s");
		}
		if (_lcCheck10At0134 != 0 && now >= _lcCheck10At0134)
		{
			_lcCheck10At0134 = 0;
			LawRecheck0134("+10 s");
		}
		bool attacking = (_safeUntil0134 > now || _wantedOffUntil0134 > now) && PlayerAttacking0134();
		if (_safeUntil0134 > now && attacking)
		{
			_safeUntil0134 = 0;
			_protectUntil = Math.Min(_protectUntil, now);
			Log.Info("[SAFEWAKE] you attacked - protection over");
		}
		if (_wantedOffUntil0134 > now && attacking)
		{
			_wantedOffUntil0134 = 0;
			Log.Info("[SAFEWAKE] you attacked - the law can see you again");
		}
		OwnTownTick0134(now);
		bool wantOff = (_wantedOffUntil0134 > now) || _ownTownOn0134;
		SetWantedOff0134(wantOff, wantOff ? ((_ownTownOn0134 ? "your town" : "after wake")) : "safe time over / left your town");
		if (_watchUntil0134 > now && now >= _nextWatchLog0134)
		{
			_nextWatchLog0134 = now + 1000;
			if (LawOn0134(out var w, out var inc, out var b) && !attacking)
			{
				Log.Info("[LAWWATCH] law came back " + (60 - (_watchUntil0134 - now) / 1000) + " s after the wake: wanted " + w + " incident " + inc + " bounty " + b + "c - nearest armed man: " + NearestArmed0134() + " - clearing");
				ClearLawOnce0134();
			}
		}
		else if (_watchUntil0134 != 0 && now >= _watchUntil0134)
		{
			_watchUntil0134 = 0;
			Log.Info("[LAWWATCH] 60 s after the wake: " + LawState0134());
		}
		ChaseTick0134(now);
	}

	private void LawRecheck0134(string when)
	{
		if (LawOn0134(out var w, out var inc, out var b) || b > 0)
		{
			Log.Info("[LAWCLEAR] " + _lcWhy0134 + " " + when + ": still on (wanted " + w + ", incident " + inc + ", bounty " + b + "c) - clearing again");
			ClearLawOnce0134();
			Log.Info("[LAWCLEAR] " + _lcWhy0134 + " " + when + " after re-clear: " + LawState0134());
		}
		else
		{
			Log.Info("[LAWCLEAR] " + _lcWhy0134 + " " + when + ": verified clear (" + LawState0134() + ")");
		}
	}

	private string NearestArmed0134()
	{
		try
		{
			Vector3 me = N.Coords(_player);
			float best = 9999f;
			string what = "none within 80 m";
			foreach (Ped p in World.GetAllPeds())
			{
				if ((Entity)(object)p == (Entity)null)
				{
					continue;
				}
				int h = ((PoolObject)p).Handle;
				if (h == 0 || h == _player || !N.Exists(h) || N.IsDead(h) || !N.IsHuman(h))
				{
					continue;
				}
				float d = Dist(N.Coords(h), me);
				if (d < best && d < 80f && N.InCombatWith(h, _player))
				{
					best = d;
					uint g = N.RelGroup(h);
					_relNames.TryGetValue(g, out var gn);
					what = "ped " + h + " " + (gn ?? ("group " + g)) + " " + (int)d + " m";
				}
			}
			return what;
		}
		catch
		{
			return "?";
		}
	}

	private void ChaseTick0134(int now)
	{
		if (!Cfg.ChaseEnds0134 || now < _nextChase0134 || _st != St.Normal)
		{
			return;
		}
		_nextChase0134 = now + 1000;
		if (!LawOn0134(out var _, out var _, out var _))
		{
			_chaseEngaged0134 = false;
			_chaseNoneSince0134 = 0;
			return;
		}
		int alive = 0;
		bool seen = false;
		try
		{
			Vector3 me = N.Coords(_player);
			foreach (Ped p in World.GetAllPeds())
			{
				if ((Entity)(object)p == (Entity)null)
				{
					continue;
				}
				int h = ((PoolObject)p).Handle;
				if (h == 0 || h == _player || !N.Exists(h) || N.IsDead(h) || !_law.Contains(N.RelGroup(h)))
				{
					continue;
				}
				if (Dist(N.Coords(h), me) > 250f)
				{
					continue;
				}
				bool on = false;
				try
				{
					on = N.InCombatWith(h, _player);
				}
				catch
				{
				}
				if (!on)
				{
					continue;
				}
				alive++;
				try
				{
					if (PED.CAN_PED_SEE_ENTITY(h, _player, false, false) != 0)
					{
						seen = true;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
			return;
		}
		if (alive > 0)
		{
			if (!_chaseEngaged0134)
			{
				_chaseEngaged0134 = true;
				_chaseLastSeen0134 = now;
				Log.Info("[CHASE] lawmen on you (" + alive + ")");
			}
			_chaseNoneSince0134 = 0;
			if (seen)
			{
				_chaseLastSeen0134 = now;
			}
		}
		if (!_chaseEngaged0134)
		{
			return;
		}
		if (alive == 0)
		{
			if (_chaseNoneSince0134 == 0)
			{
				_chaseNoneSince0134 = now;
			}
			if (now - _chaseNoneSince0134 >= 3000)
			{
				EndChase0134("no lawman left on you");
			}
			return;
		}
		if (now - _chaseLastSeen0134 >= Math.Max(5, Cfg.LostSightSec0134) * 1000)
		{
			EndChase0134("they lost you (" + Cfg.LostSightSec0134 + " s unseen)");
		}
	}

	private void EndChase0134(string why)
	{
		_chaseEngaged0134 = false;
		_chaseNoneSince0134 = 0;
		int bounty = 0;
		try
		{
			bounty = N.Bounty();
		}
		catch
		{
		}
		try
		{
			N.ClearWantedLevel();
		}
		catch
		{
		}
		try
		{
			N.ClearWantedScore();
		}
		catch
		{
		}
		Log.Info("[CHASE] over - " + why + ": wanted cleared, bounty kept " + bounty + "c - now " + LawState0134());
		try
		{
			RDR2.UI.Screen.DisplaySubtitle("The law's off your back.");
		}
		catch
		{
		}
	}

	private void OwnTownTick0134(int now)
	{
		if (now < _nextOwnTown0134)
		{
			return;
		}
		_nextOwnTown0134 = now + 2000;
		bool was = _ownTownOn0134;
		_ownTownOn0134 = false;
		if (!Cfg.OwnTownImmune0134)
		{
			return;
		}
		int pct = -1;
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.TurfShareHere") is Func<int> f)
			{
				pct = f();
			}
		}
		catch
		{
		}
		_ownTownOn0134 = pct >= Cfg.OwnTownPct0134;
		if (_ownTownOn0134 && !was)
		{
			Log.Info("[OWNTOWN] your share here " + pct + "% (>= " + Cfg.OwnTownPct0134 + "%) - the law leaves you alone");
			if (LawOn0134(out var _, out var _, out var _))
			{
				ClearLawOnce0134();
			}
		}
		else if (!_ownTownOn0134 && was)
		{
			Log.Info("[OWNTOWN] left your town (share " + pct + "%)");
		}
	}

	private void PardonTick0134(int now)
	{
		if (_pardonDone0134 || !Cfg.Pardon1213)
		{
			return;
		}
		string marker = null;
		try
		{
			marker = System.IO.Path.Combine(Log.GameDir(), "scripts", "Downed.pardon1213.done");
			if (System.IO.File.Exists(marker) && System.IO.File.ReadAllText(marker).Contains(PardonToken0134))
			{
				_pardonDone0134 = true;
				return;
			}
		}
		catch
		{
		}
		if (_pardonDue0134 == 0)
		{
			_pardonDue0134 = now + 20000;
			return;
		}
		if (now < _pardonDue0134)
		{
			return;
		}
		_pardonDone0134 = true;
		string before = LawState0134();
		ClearLawOnce0134();
		try
		{
			AppDomain.CurrentDomain.SetData("KATHETO.LawWipe.v1", Game.GameTime);
		}
		catch
		{
		}
		_lcWhy0134 = "pardon";
		_lcCheck2At0134 = now + 2000;
		_lcCheck10At0134 = now + 10000;
		try
		{
			if (marker != null)
			{
				System.IO.File.WriteAllText(marker, PardonToken0134 + " done " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " (" + before + ")");
			}
		}
		catch (Exception ex)
		{
			Log.Error("[PARDON] marker: " + ex.Message);
		}
		Log.Info("[PARDON] one-time pardon: before " + before + " -> now " + LawState0134() + "; law mods told (gang grudges untouched)");
		try
		{
			RDR2.UI.Screen.DisplaySubtitle("Pardoned. Clean slate - no bounty, no wanted, anywhere.");
		}
		catch
		{
		}
	}
}