using System;
using System.Collections.Generic;
using System.Linq;
using RDR2;

namespace OutfitMod;

// 0.7.467 (Mike 12 Dec 00:50 "make the rest" - the Armory from the paid-upgrade list): a new paid camp upgrade, "Armory"
// (a gun rack at camp, 3 tiers, normal upkeep, raid damage + repair). It works with the hand-a-gun rule, never around it:
// your men only ever carry real guns - here, the ones in your Arms stockpile (guns your men picked up off bodies).
//   Tier 1: a man resting at camp with no gun takes the best long gun in the stockpile (a sidearm if there is no long gun).
//   Tier 2: he also takes a sidearm (up to HandGunMax guns, 2 by default).
//   Tier 3: he swaps a worse gun for a better one of the same kind; the old one goes back on the rack.
// One man per 8 seconds while you are near camp, with a line each time. Gun damage, ammo and prices are untouched: this only
// decides WHICH stockpile gun a man carries ("better" = a fixed ranking below, e.g. Bolt-action > Springfield > Evans > Lancaster).
// Kill switch: Outfit.ini Armory=false.
public sealed partial class OutfitScript
{
	private int _armoryNext07467;

	private static readonly Dictionary<string, int> ArmoryRank07467 = new Dictionary<string, int>
	{
		{ "WEAPON_RIFLE_BOLTACTION", 10 },
		{ "WEAPON_SNIPERRIFLE_CARCANO", 9 },
		{ "WEAPON_SNIPERRIFLE_ROLLINGBLOCK", 9 },
		{ "WEAPON_RIFLE_SPRINGFIELD", 9 },
		{ "WEAPON_REPEATER_EVANS", 8 },
		{ "WEAPON_SHOTGUN_SEMIAUTO", 8 },
		{ "WEAPON_SHOTGUN_REPEATING", 8 },
		{ "WEAPON_SHOTGUN_PUMP", 7 },
		{ "WEAPON_REPEATER_WINCHESTER", 7 },
		{ "WEAPON_REPEATER_HENRY", 6 },
		{ "WEAPON_REPEATER_CARBINE", 5 },
		{ "WEAPON_SHOTGUN_DOUBLEBARREL", 5 },
		{ "WEAPON_SHOTGUN_SAWEDOFF", 4 },
		{ "WEAPON_RIFLE_VARMINT", 2 },
		{ "WEAPON_PISTOL_MAUSER", 9 },
		{ "WEAPON_PISTOL_SEMIAUTO", 8 },
		{ "WEAPON_PISTOL_M1899", 8 },
		{ "WEAPON_REVOLVER_LEMAT", 8 },
		{ "WEAPON_REVOLVER_SCHOFIELD", 7 },
		{ "WEAPON_REVOLVER_DOUBLEACTION", 6 },
		{ "WEAPON_PISTOL_VOLCANIC", 5 },
		{ "WEAPON_REVOLVER_CATTLEMAN", 5 }
	};

	private static int ArmoryRankOf07467(string w)
	{
		if (string.IsNullOrEmpty(w) || !ArmoryRank07467.TryGetValue(w, out var r))
		{
			return 0;
		}
		return r;
	}

	// "long", "side", or null (not a gun the armory hands out).
	private static string ArmoryKind07467(string w)
	{
		if (string.IsNullOrEmpty(w) || ArmoryRankOf07467(w) == 0)
		{
			return null;
		}
		if (w.Contains("REVOLVER") || w.Contains("PISTOL"))
		{
			return "side";
		}
		return "long";
	}

	private string ArmoryBest07467(List<string> stock, string kind, int better)
	{
		string best = null;
		int br = better;
		foreach (string w in stock)
		{
			if ((kind == null || ArmoryKind07467(w) == kind) && ArmoryRankOf07467(w) > br)
			{
				best = w;
				br = ArmoryRankOf07467(w);
			}
		}
		return best;
	}

	private int ArmoryBody07467(Member m)
	{
		try
		{
			foreach (var b in BodiesOf(m))
			{
				if (b.ped != 0 && N.Exists(b.ped) && !N.IsDead(b.ped))
				{
					return b.ped;
				}
			}
		}
		catch
		{
		}
		return 0;
	}

	// Called from UpgTick with the distance to camp.
	private void ArmoryTick07467(float dc)
	{
		if (!Cfg.UpgEnabled || !Cfg.Armory || !Cfg.HandGunsEnabled || !Cfg.ArmsStockEnabled || dc > Cfg.CampSpawnRadius)
		{
			return;
		}
		int t = Tier("armory");
		if (t <= 0)
		{
			return;
		}
		int now = Game.GameTime;
		if (now < _armoryNext07467)
		{
			return;
		}
		_armoryNext07467 = now + 8000;
		SaveData d = Store.Data;
		List<string> stock = d.ArmsStock;
		if (stock == null || stock.Count == 0)
		{
			return;
		}
		int max = ((t >= 2) ? Math.Max(1, Cfg.HandGunMax) : 1);
		foreach (Member m in d.Members.Where((Member x) => x != null && x.State == "home" && !x.StdKit))
		{
			if (m.Handed == null)
			{
				m.Handed = new List<string>();
			}
			List<string> has = m.Handed.Select(HandGuns.Name).ToList();
			bool hasLong = has.Any((string w) => ArmoryKind07467(w) == "long");
			bool hasSide = has.Any((string w) => ArmoryKind07467(w) == "side");
			if (has.Count < max)
			{
				string want = ((!hasLong) ? "long" : ((!hasSide) ? "side" : null));
				string pick = ArmoryBest07467(stock, want, 0);
				if (pick == null && has.Count == 0)
				{
					pick = ArmoryBest07467(stock, null, 0);
				}
				if (pick == null || has.Contains(pick))
				{
					continue;
				}
				stock.Remove(pick);
				int ammo = Cfg.HandGunAmmo;
				HandGuns.Add(m.Handed, pick, ammo, Cfg.HandGunMax);
				int ped = ArmoryBody07467(m);
				if (ped != 0)
				{
					try
					{
						uint h = N.Hash2(pick);
						N.GiveWeapon(ped, h, ammo);
						N.SetAmmo(ped, h, ammo);
					}
					catch
					{
					}
				}
				Store.Dirty();
				Log.Info("[ARMORY] " + m.Name + " takes the " + pick + " from the rack (tier " + t + ", had " + ((has.Count == 0) ? "nothing" : string.Join(", ", has)) + ", body " + ((ped != 0) ? "armed now" : "not out") + ") - stockpile " + stock.Count);
				Say(m.Name + " takes the " + DeathGuns.Pretty(pick) + " from the armory.");
				return;
			}
			if (t < 3)
			{
				continue;
			}
			foreach (string old in has.OrderBy(ArmoryRankOf07467))
			{
				string k = ArmoryKind07467(old);
				if (k == null)
				{
					continue;
				}
				string better = ArmoryBest07467(stock, k, ArmoryRankOf07467(old));
				if (better == null || has.Contains(better))
				{
					continue;
				}
				stock.Remove(better);
				stock.Add(old);
				m.Handed.RemoveAll((string e) => HandGuns.Name(e) == old);
				int ammo2 = Cfg.HandGunAmmo;
				HandGuns.Add(m.Handed, better, ammo2, Cfg.HandGunMax);
				int ped2 = ArmoryBody07467(m);
				if (ped2 != 0)
				{
					try
					{
						N.RemoveWeapon(ped2, N.Hash2(old));
						uint h2 = N.Hash2(better);
						N.GiveWeapon(ped2, h2, ammo2);
						N.SetAmmo(ped2, h2, ammo2);
					}
					catch
					{
					}
				}
				Store.Dirty();
				Log.Info("[ARMORY] " + m.Name + " swaps his " + old + " for the " + better + " (tier 3) - the old one goes back on the rack, stockpile " + stock.Count);
				Say(m.Name + " puts back his " + DeathGuns.Pretty(old) + " and takes the " + DeathGuns.Pretty(better) + ".");
				return;
			}
		}
	}
}
