using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace OutfitMod;

// 0.7.482 (Mike 12 Dec 07:51-07:56 "how would we do it ... without breaking the game" / "do it , do everything"):
// men run out of ammo. NPC side only - your own ammo is never written here.
// Who: armed script-spawned men (mod gangs, patrols, raiders, ambushers, nemesis men) within AmmoRealRangeM, and your
// riders. Never: you, lawmen, hostages / captives, plain townsfolk (not script peds), anyone while a story mission runs.
// How: each man gets clip x (AmmoRealReloadsMin..Max + 1) rounds per gun the first time he's seen. Every shot he fires
// (IS_PED_SHOOTING edge) spends one. Dry gun: the game is told it's empty (infinite ammo off, ammo 0); if he keeps
// shooting it anyway it drops at his feet empty. Then he uses his other gun if he has one; with nothing left an enemy
// runs (and can be held up / take hands-up like any unarmed man), your rider stops shooting and sticks to you.
// Your riders refill at camp. Kill switch: Outfit.ini AmmoReal=false.
public sealed partial class OutfitScript
{
	internal sealed class AmmoMan07482
	{
		public bool Crew;

		public bool Shooting;

		public bool Fled;

		public int SeenAt;

		public readonly Dictionary<uint, int> Left = new Dictionary<uint, int>();

		public readonly Dictionary<uint, int> DryAt = new Dictionary<uint, int>();
	}

	internal readonly Dictionary<int, AmmoMan07482> _ammo07482 = new Dictionary<int, AmmoMan07482>();

	private int _ammoScanAt07482;

	private int _ammoLogAt07482;

	// Rounds a tracked dead / living man still has for this gun (-1 = not tracked). For the player-loot cap build.
	internal int AmmoLeft07482(int ped, uint w)
	{
		if (_ammo07482.TryGetValue(ped, out var a) && a.Left.TryGetValue(w, out var n))
		{
			return n;
		}
		return -1;
	}

	private bool AmmoCrew07482(int ped)
	{
		try
		{
			if (FollowerOf(ped) != null)
			{
				return true;
			}
			HashSet<int> mp = _memberPeds;
			if (mp != null && mp.Contains(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private int AmmoBudget07482(uint w)
	{
		int clip = 6;
		try
		{
			int c = WEAPON.GET_WEAPON_CLIP_SIZE(w);
			if (c > 0 && c < 60)
			{
				clip = c;
			}
		}
		catch
		{
		}
		int lo = Math.Max(1, Cfg.AmmoRealReloadsMin);
		int hi = Math.Max(lo, Cfg.AmmoRealReloadsMax);
		return clip * (Rng.Next(lo, hi + 1) + 1);
	}

	private void AmmoTick07482(int now, bool mission)
	{
		if (!Cfg.AmmoReal || Player == 0)
		{
			return;
		}
		if (mission || SafeMission())
		{
			if (_ammo07482.Count > 0)
			{
				_ammo07482.Clear();
			}
			return;
		}
		Vector3 me = PPos;
		if (now >= _ammoScanAt07482)
		{
			_ammoScanAt07482 = now + 1000;
			AmmoScan07482(me, now);
		}
		List<int> gone = null;
		foreach (KeyValuePair<int, AmmoMan07482> kv in _ammo07482)
		{
			int p = kv.Key;
			AmmoMan07482 a = kv.Value;
			try
			{
				if (!N.Exists(p))
				{
					(gone ?? (gone = new List<int>())).Add(p);
					continue;
				}
				if (N.IsDead(p) || a.Fled)
				{
					continue;
				}
				bool sh = PED.IS_PED_SHOOTING(p);
				uint w = N.CurrentWeapon(p);
				if (sh && !a.Shooting && w != 0 && w != 2725352035u)
				{
					if (!a.Left.TryGetValue(w, out var left))
					{
						left = AmmoBudget07482(w);
					}
					left = Math.Max(0, left - 1);
					a.Left[w] = left;
					if (left == 0 && !a.DryAt.ContainsKey(w))
					{
						AmmoDry07482(p, a, w, now);
					}
				}
				a.Shooting = sh;
				if (!a.Crew && sh && w != 0 && a.DryAt.TryGetValue(w, out var dryAt) && now - dryAt > 2500)
				{
					// The game ignored "empty" and he still fires it: drop it at his feet, no rounds in it.
					try
					{
						N.DropWeapon(p);
					}
					catch
					{
					}
					a.DryAt[w] = int.MaxValue / 2;
					Log.Info("[AMMOREAL] ped " + p + " kept firing a dry gun - dropped it empty");
				}
				if (!a.Crew && a.DryAt.Count > 0 && !N.IsArmed(p))
				{
					AmmoRun07482(p, a);
				}
			}
			catch
			{
			}
		}
		if (gone != null)
		{
			foreach (int g in gone)
			{
				_ammo07482.Remove(g);
			}
		}
	}

	private void AmmoScan07482(Vector3 me, int now)
	{
		bool atCamp = false;
		try
		{
			atCamp = AtCamp();
		}
		catch
		{
		}
		try
		{
			foreach (Ped pd in World.GetAllPeds())
			{
				int h = pd.Handle;
				if (h == 0 || h == Player || _ammo07482.ContainsKey(h))
				{
					continue;
				}
				if (!N.IsHuman(h) || N.IsDead(h) || Dist(N.Coords(h), me) > Cfg.AmmoRealRangeM)
				{
					continue;
				}
				bool crew = AmmoCrew07482(h);
				if (!crew)
				{
					if (!N.IsMissionEntity(h) || !N.IsArmed(h) || IsLawman(h) || IsHostage(h) || IsOutfitCaptive(h))
					{
						continue;
					}
				}
				else if (!Cfg.AmmoRealCrew)
				{
					continue;
				}
				_ammo07482[h] = new AmmoMan07482
				{
					Crew = crew,
					SeenAt = now
				};
			}
		}
		catch
		{
		}
		// Your riders top up at camp.
		if (atCamp)
		{
			foreach (KeyValuePair<int, AmmoMan07482> kv in _ammo07482)
			{
				if (kv.Value.Crew && (kv.Value.Left.Count > 0 || kv.Value.DryAt.Count > 0))
				{
					foreach (uint w in kv.Value.DryAt.Keys.ToList())
					{
						try
						{
							WEAPON.SET_PED_INFINITE_AMMO(kv.Key, toggle: true, w);
							WEAPON.SET_PED_AMMO(kv.Key, w, AmmoBudget07482(w));
						}
						catch
						{
						}
					}
					kv.Value.Left.Clear();
					kv.Value.DryAt.Clear();
					Log.Info("[AMMOREAL] " + (MemberByPed(kv.Key)?.Name ?? ("ped " + kv.Key)) + " restocked ammo at camp");
				}
			}
		}
		if (now >= _ammoLogAt07482)
		{
			_ammoLogAt07482 = now + 60000;
			int dry = _ammo07482.Values.Count((AmmoMan07482 x) => x.DryAt.Count > 0);
			if (_ammo07482.Count > 0)
			{
				Log.Info("[AMMOREAL] tracking " + _ammo07482.Count + " men (" + _ammo07482.Values.Count((AmmoMan07482 x) => x.Crew) + " yours), " + dry + " ran a gun dry");
			}
		}
	}

	private void AmmoDry07482(int p, AmmoMan07482 a, uint w, int now)
	{
		a.DryAt[w] = now;
		try
		{
			WEAPON.SET_PED_INFINITE_AMMO(p, toggle: false, w);
			WEAPON.SET_PED_AMMO(p, w, 0);
			WEAPON.SET_AMMO_IN_CLIP(p, w, 0);
		}
		catch
		{
		}
		string who = a.Crew ? (MemberByPed(p)?.Name ?? "Your man") : ("ped " + p);
		Log.Info("[AMMOREAL] " + who + " ran his gun 0x" + w.ToString("X8") + " dry");
		if (a.Crew)
		{
			SayOnce0773("ammodry|" + p, who + " is out of ammo for that gun.");
		}
	}

	private void AmmoRun07482(int p, AmmoMan07482 a)
	{
		if (AmmoDryChoose07484(p, a, Game.GameTime))
		{
			return;
		}
		a.Fled = true;
		try
		{
			TASK.TASK_SMART_FLEE_PED(p, Player, 120f, -1, 0, 3f, 0);
		}
		catch
		{
		}
		Log.Info("[AMMOREAL] ped " + p + " is out of ammo and runs");
		Recap07479.Note("msg: One of them ran out of ammo and ran.");
	}
}