using System;
using System.Collections.Generic;
using System.Linq;
using RDR2.Native;

namespace OutfitMod;

// 0.7.539 (Mike's 13-14 Dec playtests, queued and built 14 Dec at his "BUILD NOW"):
//  1) Captives never witness (13 Dec #10, 14 Dec 02:08: "Isaiah Crabtree / Stranger - Witness" on the caged Norwood): a man
//     held at camp (pole, cage, wagon), a hostage, or one Hostage lists as a captive is never a WORD witness. [CaptiveNoWitness]
//  2) A raid on your camp can't "flee" while you stand in it (13 Dec 12:50:57 "sacked your hideout" with Mike there, $6 taken):
//     a raider who surrendered, has his hands up, is tied or held counts as beaten; the 8-minute timeout only counts as "you
//     fled" if you are more than 320 m away - with you there it ends as a stand-off: they ride off, nothing taken. [RaidFair]
//  3) Held-up men go back to base (14 Dec 02:13 "when my guys hold up someone they should take him back to base when out of
//     combat, not leave them there"): 15 s after a fight is over, held-up / hogtied men near you are handed to riders for the
//     ride to camp (the same run as the F3 "Take hostages to camp" row). A man you are leading yourself is never taken. [AutoEscort]
// Kill switches in Outfit.ini: CaptiveNoWitness=false, RaidFair=false, AutoEscort=false.
public sealed partial class OutfitScript
{
	private readonly HashSet<int> _surrendered07539 = new HashSet<int>();

	private int _autoEscortAt07539;

	private int _autoEscortLogAt07539;

	// 4) Loot takes guns (14 Dec #9 "WHY IS OUR ARMORY STILL ALWAYS EMPTY?"): the whole session had 0 [BODYGUNS] lines -
	//    a corpse no longer reports its guns (HAS_PED_GOT_WEAPON on a dead ped), so a body search found none. Now the guns a
	//    gang man carries are noted while he is alive and near you, and a body search takes those. They go to the arms
	//    stockpile (the camp armory) like before. [LootGunsSeen]
	private readonly Dictionary<int, List<string>> _gunsSeen07539 = new Dictionary<int, List<string>>();

	internal void GunsSeen07539(int h)
	{
		if (!Cfg.LootGunsSeen07539 || h == 0)
		{
			return;
		}
		if (_gunsSeen07539.ContainsKey(h))
		{
			try
			{
				if (!N.IsDead(h))
				{
					_gunsSeenPos07539[h] = N.Coords(h);
				}
			}
			catch
			{
			}
			return;
		}
		try
		{
			if (N.IsDead(h) || FollowerOf(h) != null || IsLawman(h) || FactionOf(h) == null)
			{
				return;
			}
			if (_gunsSeen07539.Count > 300)
			{
				_gunsSeen07539.Clear();
			}
			List<string> list = new List<string>();
			foreach (string w in AllGuns)
			{
				try
				{
					if (N.HasWeapon(h, N.Hash2(w)))
					{
						list.Add(w);
					}
				}
				catch
				{
				}
			}
			_gunsSeen07539[h] = list;
			_gunsSeenPos07539[h] = N.Coords(h);
		}
		catch
		{
		}
	}

	private readonly Dictionary<int, RDR2.Math.Vector3> _gunsSeenPos07539 = new Dictionary<int, RDR2.Math.Vector3>();

	// Mike 14 Dec 02:04 #9 and 02:50 "look how many guns are down yet my guys say no guns around": dropped guns are pickups the
	// object scan doesn't see (0 loose guns within 25 m at 02:50:04 / 02:50:09). F3 loot now also takes the guns of every enemy
	// seen armed who died (or whose body is gone) within 30 m of you - what he carried goes to the stockpile. [LootGunsSeen]
	internal int DeadGunsNear07539(Follower f, RDR2.Math.Vector3 me)
	{
		if (!Cfg.LootGunsSeen07539)
		{
			return 0;
		}
		int got = 0;
		try
		{
			SaveData d = Store.Data;
			foreach (int ped in _gunsSeen07539.Keys.ToList())
			{
				bool gone;
				try
				{
					gone = !N.Exists(ped) || N.IsDead(ped);
				}
				catch
				{
					gone = true;
				}
				if (!gone || !_gunsSeenPos07539.TryGetValue(ped, out var at) || Dist(at, me) > 30f)
				{
					continue;
				}
				List<string> guns = _gunsSeen07539[ped];
				_gunsSeen07539.Remove(ped);
				_gunsSeenPos07539.Remove(ped);
				foreach (string w in guns ?? new List<string>())
				{
					if (d.ArmsStock.Count >= Cfg.ArmsStockMax)
					{
						break;
					}
					d.ArmsStock.Add(w);
					got++;
				}
				Log.Info("[LOOTAREA] " + (f?.M?.Name ?? "your men") + " took " + (guns?.Count ?? 0) + " gun(s) of fallen ped " + ped + " (seen on him alive) - stockpile " + d.ArmsStock.Count);
			}
			if (got > 0)
			{
				Store.Dirty();
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[LOOTAREA] dead guns: " + ex.Message);
		}
		return got;
	}

	internal List<string> TakeGunsSeen07539(int body)
	{
		if (!Cfg.LootGunsSeen07539 || !_gunsSeen07539.TryGetValue(body, out var list))
		{
			return null;
		}
		_gunsSeen07539.Remove(body);
		return list;
	}

	internal void NoteSurrender07539(int ped)
	{
		if (ped == 0)
		{
			return;
		}
		if (_surrendered07539.Count > 256)
		{
			_surrendered07539.Clear();
		}
		_surrendered07539.Add(ped);
	}

	internal bool CaptiveNoWitness07539(int h)
	{
		if (!Cfg.CaptiveNoWitness07539 || h == 0)
		{
			return false;
		}
		try
		{
			if (IsOutfitCaptive(h) || IsHostage(h))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	// Raiders still in the fight: alive, not surrendered, not tied or held.
	internal int RaidFightersLeft07539()
	{
		int n = 0;
		foreach (int h in _raiders.Keys)
		{
			try
			{
				if (!N.Exists(h) || N.IsDead(h))
				{
					continue;
				}
				if (Cfg.RaidFair07539 && (_surrendered07539.Contains(h) || IsHostage(h) || IsOutfitCaptive(h) || N.IsHogtied(h) || N.IsCuffed(h)))
				{
					continue;
				}
				n++;
			}
			catch
			{
			}
		}
		return n;
	}

	// The raid timer ran out with Mike still near camp: a stand-off, nothing taken.
	internal void RaidStandOff07539()
	{
		DistrictState ds = DS(_raidDistrict);
		string who = ((ds != null) ? Cfg.FactionName(ds.Holder) : "raiders");
		Say("The " + who + " give up on your camp and ride off. Nothing taken.");
		Log.Info("[RAIDFAIR] raid in " + _raidDistrict + " timed out with you " + (int)Dist2D(PPos, _raidCenter) + " m from camp - stand-off, nothing taken (old rule: 'fled', purse cut)");
		CleanupRaid(won: false, "standoff");
	}

	private void AutoEscortTick07539(int now)
	{
		if (!Cfg.AutoEscort07539 || _fightNow || _fightLastTrue == 0 || now - _fightLastTrue < 15000 || now - _autoEscortAt07539 < 30000)
		{
			return;
		}
		_autoEscortAt07539 = now;
		try
		{
			if (!CommandEscortOn(out var why))
			{
				return;
			}
			List<Follower> men;
			CampEscortAssign.Plan plan = EscortF3Plan(out men);
			foreach (CampEscortAssign.Pair p in plan.Pairs)
			{
				if (EscortIsLed(p.HostageId))
				{
					if (now - _autoEscortLogAt07539 > 60000)
					{
						_autoEscortLogAt07539 = now;
						Log.Info("[AUTOESCORT] skipped: you are leading ped " + p.HostageId + " yourself");
					}
					return;
				}
			}
			Log.Info("[AUTOESCORT] fight over " + (now - _fightLastTrue) / 1000 + " s: " + plan.Pairs.Count + " held man/men go to camp with riders");
			CommandEscortDo();
		}
		catch (Exception ex)
		{
			Log.Dbg("[AUTOESCORT] " + ex.Message);
		}
	}

	// Mike 14 Dec 02:36 (F2 Reports): "after clicking and reading a report or note, it moves me to the middle of the list, the new
	// gets taken out but then after a while it pops back in". Cause: the list keeps 20 letters, but Nemesis offers more than 20
	// every 5 s (02:37:00 / 02:37:10 the same Dennis Hickman letters "kept" again), so read letters were trimmed and re-added as
	// NEW at the top - rows shifted, NEW came back, and twins showed. A letter id or text already kept this session is never
	// added again, and a letter "from" a man you hold captive is dropped (Herbert Linville at the pole). [LetterNoChurn]
	private readonly HashSet<string> _letEver07539 = new HashSet<string>();

	private bool _letEverSeeded07539;

	internal bool LetterSeenBefore07539(LetterRec r)
	{
		if (!Cfg.LetterNoChurn07539 || r == null)
		{
			return false;
		}
		try
		{
			if (!_letEverSeeded07539)
			{
				_letEverSeeded07539 = true;
				foreach (LetterRec k in Store.Data.Letters)
				{
					if (k?.Id != null)
					{
						_letEver07539.Add("id:" + k.Id);
					}
					if (!string.IsNullOrEmpty(k?.Text))
					{
						_letEver07539.Add("tx:" + k.Text);
					}
				}
			}
			if (r.Id != null && _letEver07539.Contains("id:" + r.Id))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(r.Text) && _letEver07539.Contains("tx:" + r.Text))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(r.From) && r.Kind == "rat" && FromCaptive07539(r.From))
			{
				Log.Info("[LETTERS] dropped: letter from " + r.From + ", who is your captive");
				_letEver07539.Add("id:" + r.Id);
				return true;
			}
			if (r.Id != null)
			{
				_letEver07539.Add("id:" + r.Id);
			}
			if (!string.IsNullOrEmpty(r.Text))
			{
				_letEver07539.Add("tx:" + r.Text);
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool FromCaptive07539(string name)
	{
		try
		{
			foreach (CampCaptive c in Store.Data.CampCaptives)
			{
				if (c?.Person?.Name != null && string.Equals(c.Person.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private int _forceWalk07539;

	private bool GcWalkInstead07539(GcRun r)
	{
		try
		{
			if (r?.F == null || r.Cargo == 0 || !N.Exists(r.Cargo) || N.IsDead(r.Cargo))
			{
				return false;
			}
			int cap = r.Cargo;
			_gcRuns.Remove(r);
			// OWNER-FALLBACK captives: not a loss - the same man is handed straight back to EscortPressed below, which books him
			// again as a walking escort (and reports it to Hostage's ledger as before).
			if (r.Rec != null)
			{
				Escorts.Remove(r.Rec);
				Store.Dirty();
			}
			if (r.M != null)
			{
				r.M.State = "posse";
			}
			try
			{
				N.ClearTasks(r.Ped);
			}
			catch
			{
			}
			Log.Info("[WALKINSTEAD] " + (r.M?.Name ?? "?") + " could not lift " + r.CargoName + " (state " + SafeCs(cap) + ") - ties and walks him to camp instead");
			_forceWalk07539 = cap;
			try
			{
				EscortPressed(r.F, cap);
			}
			finally
			{
				_forceWalk07539 = 0;
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.Dbg("[WALKINSTEAD] " + ex.Message);
			return false;
		}
	}

	// Mike 14 Dec 02:40 "this guy is bugged as fuck. marked hostage, then not hostage, then kneeling, then running to me and
	// fighting" (Moses Hatch, ped 6312452): 02:38:09 Hostage took him (hogtied), 02:38:18 Outfit's Go-back-to-camp carry released
	// him from Hostage so Sebastian could lift him - and in that gap Hostage saw a free man: 02:38:19 he "surrendered" again to
	// Alpheus (kneel), got combat tasks, stood, and the lift failed ("state 0"). A man Outfit is carrying or walking to camp, or
	// handed over from Hostage in the last 60 s, now reads as an Outfit captive on the bus Hostage already checks
	// (OutfitMod.v1.IsCaptive), so Hostage leaves him alone - one owner at a time. [TransitIsCaptive]
	private readonly Dictionary<int, int> _handoff07539 = new Dictionary<int, int>();

	internal void NoteHandoff07539(int ped)
	{
		if (ped != 0)
		{
			_handoff07539[ped] = Environment.TickCount;
		}
	}

	internal bool InTransit07539(int ped)
	{
		if (!Cfg.TransitIsCaptive07539 || ped == 0)
		{
			return false;
		}
		try
		{
			if (_handoff07539.TryGetValue(ped, out var at) && Environment.TickCount - at < 60000)
			{
				return true;
			}
			foreach (GcRun r in _gcRuns)
			{
				if (r != null && r.Cargo == ped)
				{
					return true;
				}
			}
			foreach (EscortRun e in _escortRuns)
			{
				if (e != null && e.Ped == ped)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	// Mike 14 Dec 02:44 "since im on sight with the laramies shouldnt they be shooting me right now?" (Valentine auction yard:
	// Laramie guards Hugh Dobbs, Nelson Briggs, Philo Knowles standing around at 4-7 m). They were tip-site guards: hostile group,
	// but TASK_GUARD_CURRENT_POSITION + keep-task held them until shot at. Now a guard opens fire once you come within 25 m;
	// a man who gave up, is held or is a captive is left alone. [TipGuardsEngage]
	private readonly HashSet<int> _tipEngaged07539 = new HashSet<int>();

	private void TipAggro07539(TipRun run)
	{
		if (!Cfg.TipGuardsEngage07539 || run == null || !run.Spawned || run.Resolved || run.Guards.Count == 0)
		{
			return;
		}
		try
		{
			int pl = N.PlayerPed();
			if (pl == 0 || N.IsDead(pl))
			{
				return;
			}
			foreach (int g in run.Guards)
			{
				if (_tipEngaged07539.Contains(g) || !N.Exists(g) || N.IsDead(g) || IsHostage(g) || IsOutfitCaptive(g) || InTransit07539(g))
				{
					continue;
				}
				if (Dist2D(N.Coords(g), PPos) > 25f)
				{
					continue;
				}
				_tipEngaged07539.Add(g);
				PED.SET_PED_KEEP_TASK(g, toggle: false);
				TASK.TASK_COMBAT_PED(g, pl, 0, 16);
				Log.Info("[TIPAGGRO] " + (Cfg.FactionName(run.Tip?.Gang ?? "") ?? "gang") + " guard ped " + g + " opens fire - you came within 25 m of the " + (run.Tip?.Id ?? "?") + " site");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[TIPAGGRO] " + ex.Message);
		}
	}

	// Mike 14 Dec 02:45 at the Valentine stockyards tip: "i opened the chest without them shooting... the chest also was empty and
	// all in all idk what even the purpose of this is." The tip site was guards + a prop chest with nothing in it and no payout
	// on clearing. Now: the tip letter says what to do and what it pays; clearing the guards pays the gang's money from the box
	// ($60-$150 by guard count, logged); and the guards fight (TipGuardsEngage). [TipPay]
	private void TipPay07539(TipRun run)
	{
		if (!Cfg.TipPay07539 || run == null || (run.Tip != null && run.Tip.Test))
		{
			return;
		}
		try
		{
			int dollars = Math.Min(150, 40 + 20 * Math.Max(1, run.Guards.Count) + Rng.Next(0, 21));
			N.AddCash(dollars * 100);
			string gang = Cfg.FactionName(run.Tip?.Gang ?? "") ?? "gang";
			Say("You break open the " + gang + " strongbox: $" + dollars + " of their pay is yours.");
			Log.Info("[TIPPAY] " + (run.Tip?.Id ?? "?") + " cleared - paid $" + dollars + " (" + run.Guards.Count + " guards)");
		}
		catch (Exception ex)
		{
			Log.Dbg("[TIPPAY] " + ex.Message);
		}
	}

	private void TipExplain07539(LetterRec r)
	{
		if (!Cfg.TipPay07539 || r == null || !r.HasPlace || r.Src == null || r.Src.IndexOf("heat tip", StringComparison.OrdinalIgnoreCase) < 0 || string.IsNullOrEmpty(r.Text) || r.Text.Contains("strongbox"))
		{
			return;
		}
		r.Text = r.Text.TrimEnd() + " Ride there, kill the guards and their strongbox money is yours.";
	}

	// ---- Cellar upgrades + captives breaking over time (Mike 14 Dec 02:49 "i should be able to upgrade the cellars to hold
	// more people and also maybe the more they stay on the cellar the more broken they are over time and easier to
	// interrogate"; approved 03:06). Outfit.ini CellarUpgrade=false / BreakOverTime=false turn them off.

	private int _poleCountLive07539;

	private int PoleCountWanted07539()
	{
		int lvl = Cfg.CellarUpgrade07539 ? Math.Max(0, Math.Min(3, Store.Data?.CellarLevel07539 ?? 0)) : 0;
		return Math.Max(1, Math.Min(6, Cfg.CampPoles + lvl));
	}

	private void CellarUpgradeRow07539(List<(string, Action, bool)> items)
	{
		if (!Cfg.CellarUpgrade07539)
		{
			return;
		}
		SaveData d = Store.Data;
		int lvl = Math.Max(0, d.CellarLevel07539);
		if (lvl >= 3 || Cfg.CampPoles + lvl >= 6)
		{
			return;
		}
		int dollars = 60 + 40 * lvl;
		bool afford = d.CampCashCents + d.PurseCents >= dollars * 100;
		items.Add(("Put up another captive post ($" + dollars + ", holds " + (Cfg.CampPoles + lvl + 1) + " at the posts)" + (afford ? "" : " - not enough money"), delegate
		{
			int cost = dollars * 100;
			if (d.CampCashCents + d.PurseCents < cost)
			{
				Say("You need $" + dollars + " in camp cash or your purse.");
				return;
			}
			int fromCamp = Math.Min(d.CampCashCents, cost);
			d.CampCashCents -= fromCamp;
			d.PurseCents -= cost - fromCamp;
			d.CellarLevel07539 = lvl + 1;
			Store.Dirty();
			Say("Your men sink another post. It stands the next time you ride back into camp - room for " + PoleCountWanted07539() + " men at the posts.");
			Log.Info("[CELLAR] post bought level " + d.CellarLevel07539 + " for $" + dollars + " (camp $" + fromCamp / 100 + ", purse $" + (cost - fromCamp) / 100 + ") -> posts " + PoleCountWanted07539());
		}, afford));
	}

	// Every full day a man is held in camp wears him down: +12 fear a day (up to +60 in all), handed to Nemesis right before
	// the interrogation menu opens, so a man held for days talks easier.
	private void BreakOverTime07539(HeldMan h)
	{
		if (!Cfg.BreakOverTime07539 || h?.Save == null || h.Ped == 0)
		{
			return;
		}
		try
		{
			long days = Math.Max(0L, (GameMin() - h.Save.HeldMin) / 1440L);
			int want = (int)Math.Min(60L, days * 12L);
			int add = want - Math.Max(0, h.Save.BrokeFear07539);
			if (add <= 0)
			{
				return;
			}
			if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Beat") is Func<int, float, string, string> beat)
			{
				beat(h.Ped, add, "held " + days + " day(s) in your camp");
				h.Save.BrokeFear07539 = want;
				Store.Dirty();
				Log.Info("[BREAK] " + (h.Save.Person?.Name ?? ("ped " + h.Ped)) + " held " + days + " day(s): +" + add + " fear before questioning (total " + want + ")");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[BREAK] " + ex.Message);
		}
	}
}
