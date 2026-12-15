using System;
using System.Collections.Generic;

namespace HostageMod;

public static class RobAllWeaponsCore
{
	public static bool Enabled = true;

	public static bool TakeKnives = false;

	public static readonly string[] Slots = new string[17]
	{
		"SLOT_REVOLVER_CATTLEMAN", "SLOT_REVOLVER_DOUBLEACTION", "SLOT_REVOLVER_SCHOFIELD", "SLOT_REVOLVER_LEMAT", "SLOT_REVOLVER_NAVY", "SLOT_PISTOL_VOLCANIC", "SLOT_PISTOL_M1899", "SLOT_PISTOL_MAUSER", "SLOT_PISTOL_SEMIAUTO", "SLOT_SHOTGUN_SAWEDOFF",
		"SLOT_REPEATER", "SLOT_RIFLE", "SLOT_SHOTGUN", "SLOT_SNIPERRIFLE", "SLOT_BOW", "SLOT_KNIFE", "SLOT_SHOULDER"
	};

	public static readonly string[] Knives = new string[14]
	{
		"WEAPON_MELEE_KNIFE", "WEAPON_MELEE_KNIFE_MINER", "WEAPON_MELEE_KNIFE_CIVIL_WAR", "WEAPON_MELEE_KNIFE_JAWBONE", "WEAPON_MELEE_KNIFE_VAMPIRE", "WEAPON_MELEE_KNIFE_HORROR", "WEAPON_MELEE_KNIFE_RUSTIC", "WEAPON_MELEE_KNIFE_TRADER", "WEAPON_MELEE_MACHETE", "WEAPON_MELEE_MACHETE_HORROR",
		"WEAPON_MELEE_MACHETE_COLLECTOR", "WEAPON_MELEE_HATCHET", "WEAPON_MELEE_HATCHET_HUNTER", "WEAPON_MELEE_CLEAVER"
	};

	private static readonly string[] ExtraGunNames = new string[3] { "WEAPON_SHOTGUN_DOUBLEBARREL_EXOTIC", "WEAPON_RIFLE_BOLTACTION", "WEAPON_BOW_IMPROVED" };

	public const uint Unarmed = 2725352035u;

	public static string NameOf(uint hash, Func<string, uint> hashOf, bool knives)
	{
		if (hash == 0 || hash == 2725352035u || hashOf == null)
		{
			return null;
		}
		string[] guns = RobCarryCore.Guns;
		foreach (string g3 in guns)
		{
			if (hashOf(g3) == hash)
			{
				return g3;
			}
		}
		guns = ExtraGunNames;
		foreach (string g2 in guns)
		{
			if (hashOf(g2) == hash)
			{
				return g2;
			}
		}
		if (knives)
		{
			guns = Knives;
			foreach (string g in guns)
			{
				if (hashOf(g) == hash)
				{
					return g;
				}
			}
		}
		return null;
	}

	public static bool IsKnife(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string w = name.ToUpperInvariant();
		string[] knives = Knives;
		for (int i = 0; i < knives.Length; i++)
		{
			if (knives[i] == w)
			{
				return true;
			}
		}
		return false;
	}

	public static List<string> Merge(IEnumerable<string> alreadyTaken, IEnumerable<uint> onBody, Func<string, uint> hashOf, bool knives)
	{
		List<string> res = new List<string>();
		if (alreadyTaken != null)
		{
			foreach (string g in alreadyTaken)
			{
				if (!string.IsNullOrEmpty(g) && !res.Contains(g))
				{
					res.Add(g);
				}
			}
		}
		if (onBody != null)
		{
			foreach (uint item in onBody)
			{
				string i = NameOf(item, hashOf, knives);
				if (i != null && !res.Contains(i))
				{
					res.Add(i);
				}
			}
		}
		return res;
	}
}
