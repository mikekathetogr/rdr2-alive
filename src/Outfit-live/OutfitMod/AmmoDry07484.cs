using System;
using System.Collections.Generic;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.484 (Mike 12 Dec 10:03 "what happens when they run dry shouldnt they depending on character look around for fallen
// guys guns, grab knife or flee if healthy, or surrender if the pain of the fight takes over?"): an enemy with every gun
// dry no longer just runs. He picks by how hurt he is and his temper:
//   badly hurt (health under AmmoDrySurrenderPct)  -> gives up: hands up, unarmed (your crew never shoot a man with hands up)
//   hothead / proud / cold                          -> scavenges: runs to a gun lying within 20 m (a fallen man's), takes it
//                                                      with one magazine, and fights on; no gun around -> pulls a knife
//   greedy / loyal                                  -> scavenges if a gun is close (10 m), else flees
//   coward / drifter                                -> flees
// A scavenger who can't reach the gun in 10 s gives up on it and pulls the knife. Kill switch: Outfit.ini AmmoDryChoices=false
// (then he just runs, as in 0.7.482).
public sealed partial class OutfitScript
{
	private sealed class DryJob07484
	{
		public int Gun;

		public string Weapon;

		public int Until;
	}

	private readonly Dictionary<int, DryJob07484> _dryJobs07484 = new Dictionary<int, DryJob07484>();

	// Returns true when it handled the dry man (otherwise the caller makes him run).
	private bool AmmoDryChoose07484(int p, AmmoMan07482 a, int now)
	{
		if (!Cfg.AmmoDryChoices)
		{
			return false;
		}
		string temper = "drifter";
		try
		{
			temper = StrangerTemper(p);
		}
		catch
		{
		}
		int pct = 100;
		try
		{
			int mx = Math.Max(1, N.MaxHealth(p));
			pct = N.Health(p) * 100 / mx;
		}
		catch
		{
		}
		a.Fled = true;
		if (pct < Cfg.AmmoDrySurrenderPct)
		{
			try
			{
				N.ClearTasks(p);
				TASK.TASK_HANDS_UP(p, -1, Player, -1, p4: false);
			}
			catch
			{
			}
			Log.Info("[AMMODRY] ped " + p + " (" + temper + ", health " + pct + "%) is dry and hurt - gives up, hands up");
			Recap07479.Note("msg: Out of ammo and hurting, one of them put his hands up.");
			return true;
		}
		bool bold = temper == "hothead" || temper == "proud" || temper == "cold";
		bool middling = temper == "greedy" || temper == "loyal";
		if (!bold && !middling)
		{
			return false;
		}
		string w;
		int gun = DryNearGun07484(p, bold ? 20f : 10f, out w);
		if (gun != 0)
		{
			_dryJobs07484[p] = new DryJob07484
			{
				Gun = gun,
				Weapon = w,
				Until = now + 10000
			};
			try
			{
				N.ClearTasks(p);
				N.NavTo(p, N.Coords(gun), 3f, 0.6f, 40000f);
			}
			catch
			{
			}
			Log.Info("[AMMODRY] ped " + p + " (" + temper + ") is dry - runs for a " + w + " on the ground");
			Recap07479.Note("msg: One of them ran dry and went for a dead man's gun.");
			return true;
		}
		if (bold)
		{
			DryKnife07484(p, temper);
			return true;
		}
		return false;
	}

	private int DryNearGun07484(int p, float r, out string weapon)
	{
		weapon = null;
		Vector3 at = N.Coords(p);
		int best = 0;
		float bd = r;
		try
		{
			foreach (Prop pr in World.GetAllObjects())
			{
				int h = pr.Handle;
				if (h == 0)
				{
					continue;
				}
				float d = Dist(N.Coords(h), at);
				if (d > bd)
				{
					continue;
				}
				bool pickup;
				string w = BagGunsResolve(h, out pickup);
				if (w != null && pickup && !ENTITY.IS_ENTITY_ATTACHED(h))
				{
					best = h;
					bd = d;
					weapon = w;
				}
			}
		}
		catch
		{
		}
		return best;
	}

	private void DryKnife07484(int p, string temper)
	{
		try
		{
			uint knife = N.Hash2("WEAPON_MELEE_KNIFE");
			N.GiveWeapon(p, knife, 0);
			WEAPON.SET_CURRENT_PED_WEAPON(p, knife, equipNow: true, 0, p4: false, p5: false);
			N.CombatPed(p, Player);
		}
		catch
		{
		}
		Log.Info("[AMMODRY] ped " + p + " (" + temper + ") is dry - pulls a knife");
		Recap07479.Note("msg: One of them ran dry and pulled a knife.");
	}

	private void DryJobsTick07484(int now)
	{
		if (_dryJobs07484.Count == 0)
		{
			return;
		}
		List<int> done = new List<int>();
		foreach (KeyValuePair<int, DryJob07484> kv in _dryJobs07484)
		{
			int p = kv.Key;
			DryJob07484 j = kv.Value;
			try
			{
				if (!N.Exists(p) || N.IsDead(p) || IsHostage(p) || IsOutfitCaptive(p))
				{
					done.Add(p);
					continue;
				}
				bool gunThere = j.Gun != 0 && N.Exists(j.Gun);
				if (gunThere && Dist(N.Coords(p), N.Coords(j.Gun)) <= 1.6f)
				{
					uint h = N.Hash2(j.Weapon);
					int clip = 6;
					try
					{
						int cs = WEAPON.GET_WEAPON_CLIP_SIZE(h);
						if (cs > 0 && cs < 60)
						{
							clip = cs;
						}
					}
					catch
					{
					}
					N.DeleteObject(j.Gun);
					N.GiveWeapon(p, h, clip);
					WEAPON.SET_CURRENT_PED_WEAPON(p, h, equipNow: true, 0, p4: false, p5: false);
					if (_ammo07482.TryGetValue(p, out var a))
					{
						a.Left[h] = clip;
						a.DryAt.Remove(h);
						a.Fled = false;
					}
					N.CombatPed(p, Player);
					Log.Info("[AMMODRY] ped " + p + " grabbed a " + j.Weapon + " (" + clip + " rounds) and fights on");
					Recap07479.Note("msg: He grabbed a fallen man's gun and kept fighting.");
					done.Add(p);
				}
				else if (!gunThere || now > j.Until)
				{
					DryKnife07484(p, "gave up on the gun");
					done.Add(p);
				}
			}
			catch
			{
				done.Add(p);
			}
		}
		foreach (int d in done)
		{
			_dryJobs07484.Remove(d);
		}
	}
}