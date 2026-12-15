using System;
using RDR2.Native;

namespace OutfitMod;

// 0.7.452 (Mike 11 Dec 22:00): "when I tell my men to loot around, I mean the guns too. Pick up any guns, equip themselves,
// carry the rest to camp." Before: only gun pickups within 2.5 m of a body went to the camp stockpile; nobody armed himself.
// Now: (1) the search radius round a body is CrewGunLootBodyM (6 m); (2) a gun the looting man is missing a better class of
// (long gun: repeater / rifle / shotgun; sidearm: revolver / pistol) he keeps, equips and gets the dead man's rounds for;
// (3) everything else goes to the camp arms stockpile as before. Vanilla damage / ammo / prices are untouched; the player's
// own inventory is never written. Kill switch: Outfit.ini CrewGunLoot=false.
internal static class CrewGunLoot07452
{
	public static bool Enabled = true;

	public static int Rank(string w)
	{
		if (string.IsNullOrEmpty(w))
		{
			return 0;
		}
		string s = w.ToUpperInvariant();
		if (s.Contains("SNIPERRIFLE") || s.Contains("RIFLE_") || s.Contains("SHOTGUN") || s.Contains("REPEATER"))
		{
			return 2;
		}
		if (s.Contains("REVOLVER") || s.Contains("PISTOL"))
		{
			return 1;
		}
		return 0;
	}
}

public sealed partial class OutfitScript
{
	// True = the man kept it (equipped), false = goes to the stockpile.
	private bool CrewKeepGun07452(Follower f, string w)
	{
		if (!CrewGunLoot07452.Enabled || f == null || f.Ped == 0 || string.IsNullOrEmpty(w))
		{
			return false;
		}
		int rank = CrewGunLoot07452.Rank(w);
		if (rank == 0)
		{
			return false;
		}
		uint hash = N.Hash2(w);
		try
		{
			if (N.HasWeapon(f.Ped, hash))
			{
				return false;
			}
			int best = 0;
			foreach (string v in ArmsStock.Models.Values)
			{
				int r = CrewGunLoot07452.Rank(v);
				if (r > best && N.HasWeapon(f.Ped, N.Hash2(v)))
				{
					best = r;
				}
			}
			if (best >= rank)
			{
				return false;
			}
			N.GiveWeapon(f.Ped, hash, (rank == 2) ? 24 : 18);
			try
			{
				WEAPON.SET_CURRENT_PED_WEAPON(f.Ped, hash, equipNow: true, 0, p4: false, p5: false);
			}
			catch
			{
			}
			Log.Info("[CREWGUNLOOT] " + (f.M?.Name ?? "?") + " keeps and equips " + w + " (his best was class " + best + ", this is " + rank + ")");
			Say((f.M?.Name ?? "Your man") + " takes the " + DeathGuns.Pretty(w) + " for himself.");
			return true;
		}
		catch (Exception ex)
		{
			Log.Dbg("[CREWGUNLOOT] keep: " + ex.Message);
			return false;
		}
	}

}
