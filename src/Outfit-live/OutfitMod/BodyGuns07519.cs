using System;
using System.Collections.Generic;
using RDR2.Native;

namespace OutfitMod;

// 0.7.519 (Mike 13 Dec 00:06 Q20 "my posse doesnt pick up guns when looting, they just have one gun ... didnt i ask for
// them to carry as many as possible?"). A body search only took cash: the dead man's guns stay ON him (not a ground
// pick-up), so the loose-gun sweep found nothing. Now the searching man takes every gun on the body: guns he doesn't
// have go into his own kit (equipped, kept for good, up to BodyGunsCarry, default 4), the rest go to the arms stockpile
// (its carry limit still applies). Log [BODYGUNS]. Kill switch: Outfit.ini BodyGuns=false.
public sealed partial class OutfitScript
{
	private int BodyGuns07519(Follower f, int body)
	{
		if (!Cfg.BodyGuns07519 || f == null || f.Ped == 0 || body == 0 || !N.Exists(body))
		{
			return 0;
		}
		SaveData d = Store.Data;
		if (d.ArmsStock == null)
		{
			d.ArmsStock = new List<string>();
		}
		int kept = 0;
		int stocked = 0;
		List<string> names = new List<string>();
		foreach (string w in AllGuns)
		{
			uint h = N.Hash2(w);
			bool has = false;
			try
			{
				has = N.HasWeapon(body, h);
			}
			catch
			{
			}
			if (!has)
			{
				continue;
			}
			bool mine = false;
			try
			{
				mine = N.HasWeapon(f.Ped, h);
			}
			catch
			{
			}
			Member m = f.M;
			bool toKit = !mine && m != null && Cfg.HandGunsEnabled && !m.StdKit && m.Handed.Count < Cfg.BodyGunsCarry07519;
			if (!toKit && (!Cfg.ArmsStockEnabled || d.ArmsStock.Count >= Cfg.ArmsStockMax || CrewCarryLeft07461(f) <= 0))
			{
				continue;
			}
			try
			{
				N.RemoveWeapon(body, h);
			}
			catch
			{
				continue;
			}
			if (toKit)
			{
				try
				{
					N.GiveWeapon(f.Ped, h, Cfg.HandGunAmmo);
				}
				catch
				{
				}
				HandGuns.Add(m.Handed, w, Cfg.HandGunAmmo, Cfg.BodyGunsCarry07519);
				kept++;
			}
			else
			{
				d.ArmsStock.Add(w);
				CrewCarryAdd07461(f);
				stocked++;
			}
			names.Add(Pretty(w));
		}
		if (kept + stocked == 0)
		{
			// 0.7.539: the corpse reports no guns - take the ones he was seen carrying alive.
			List<string> seen = TakeGunsSeen07539(body);
			if (seen != null)
			{
				foreach (string w in seen)
				{
					if (!Cfg.ArmsStockEnabled || d.ArmsStock.Count >= Cfg.ArmsStockMax || CrewCarryLeft07461(f) <= 0)
					{
						break;
					}
					try
					{
						N.RemoveWeapon(body, N.Hash2(w));
					}
					catch
					{
					}
					d.ArmsStock.Add(w);
					CrewCarryAdd07461(f);
					stocked++;
					names.Add(Pretty(w));
				}
			}
			Log.Info("[BODYGUNS] " + (f.M?.Name ?? "your man") + " searched body " + body + ": " + ((stocked > 0) ? ("took " + string.Join(", ", names) + " (seen on him alive) -> armory stockpile") : ("no guns on him" + ((seen == null) ? " (never seen alive)" : ""))));
		}
		if (kept + stocked > 0)
		{
			Store.Dirty();
			Log.Info("[BODYGUNS] " + (f.M?.Name ?? "your man") + " took " + string.Join(", ", names) + " off body " + body + " (kept " + kept + ", stockpile " + stocked + ")");
			if (kept > 0)
			{
				Say((f.M?.Name ?? "Your man") + " takes " + string.Join(", ", names) + " off the body.");
			}
		}
		return kept + stocked;
	}
}
