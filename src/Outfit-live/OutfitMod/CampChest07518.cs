using System;
using System.Collections.Generic;

namespace OutfitMod;

// 0.7.518 (Mike 12 Dec 23:44 Q12 "theres a chest in front of me yet i cant pick it up, why is this a thing?",
// 23:52 Q13 "the Q pops up everywhere on all camps", 00:14 Q10 "the extra gun goes to the camp chest").
//  - The camp menu (Q at your camp) opens on a "Chest" tab: what is in the gun chest, put the gun in your hand in,
//    take one back. Each camp/hideout row now has one short line saying what it does. Kill: CampChestTab / CampExplain.
//  - Q only shows at your own camp or a campfire at your own hideout; make/move camp lives in F2 > My camp.
//    Kill: OwnFireOnly=false.
//  - New bus OutfitMod.v1.ChestAddGun(weapon, ammo) -> bool, so Hostage can send a duplicate gun you took off a man
//    straight to the camp chest. Log [CHESTBUS].
public sealed partial class OutfitScript
{
	private List<MenuItem> CampChestRows07518()
	{
		List<MenuItem> L = new List<MenuItem>();
		L.Add(MenuItem.InfoRow("chestwhat", "Your camp chest keeps spare guns. Your men take one from it when they have none.", null));
		GunChestRows(L);
		return L;
	}

	private void ChestBusInit07518()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("OutfitMod.v1.ChestAddGun", (Func<string, int, bool>)ChestAddGun07518);
		}
		catch (Exception ex)
		{
			Log.Dbg("[CHESTBUS] " + ex.Message);
		}
	}

	private bool ChestAddGun07518(string weapon, int ammo)
	{
		try
		{
			if (!Cfg.ChestGunsEnabled || string.IsNullOrEmpty(weapon) || !Store.Data.CampSet)
			{
				Log.Info("[CHESTBUS] " + (weapon ?? "?") + " not stored: " + ((!Store.Data.CampSet) ? "no camp pitched" : "chest off"));
				return false;
			}
			List<string> chest = Store.Data.GunChest;
			if (chest.Count >= Cfg.ChestGunMax)
			{
				Log.Info("[CHESTBUS] " + weapon + " not stored: chest full (" + chest.Count + "/" + Cfg.ChestGunMax + ")");
				return false;
			}
			chest.Add(weapon + ":" + Math.Max(0, ammo));
			Store.Dirty();
			Log.Info("[CHESTBUS] " + weapon + " (" + ammo + " rounds) sent to the camp chest (" + chest.Count + "/" + Cfg.ChestGunMax + ")");
			return true;
		}
		catch (Exception ex)
		{
			Log.Dbg("[CHESTBUS] " + ex.Message);
			return false;
		}
	}
}
