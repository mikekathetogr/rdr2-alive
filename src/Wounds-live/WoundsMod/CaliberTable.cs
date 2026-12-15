using System;
using System.Collections.Generic;
using System.Globalization;

namespace WoundsMod;

public sealed class CaliberTable
{
	public readonly Dictionary<Caliber, CaliberProfile> Profiles = new Dictionary<Caliber, CaliberProfile>();

	public readonly Dictionary<uint, Caliber> Weapons = new Dictionary<uint, Caliber>();

	public readonly Dictionary<uint, string> WeaponNames = new Dictionary<uint, string>();

	public bool Enabled = true;

	public static readonly Dictionary<string, Caliber> DefaultWeapons = new Dictionary<string, Caliber>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"WEAPON_REVOLVER_CATTLEMAN",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_MEXICAN",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_JOHN",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_NAVY",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_NAVY_CROSSOVER",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION_GAMBLER",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION_EXOTIC",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION_MICAH",
			Caliber.SmallPistol
		},
		{
			"WEAPON_PISTOL_VOLCANIC",
			Caliber.SmallPistol
		},
		{
			"WEAPON_PISTOL_SEMIAUTO",
			Caliber.SmallPistol
		},
		{
			"WEAPON_PISTOL_M1899",
			Caliber.SmallPistol
		},
		{
			"WEAPON_RIFLE_VARMINT",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_GOLDEN",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_CALLOWAY",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_LEMAT",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_PISTOL_MAUSER",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_PISTOL_MAUSER_DRUNK",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REPEATER_CARBINE",
			Caliber.Repeater
		},
		{
			"WEAPON_REPEATER_WINCHESTER",
			Caliber.Repeater
		},
		{
			"WEAPON_REPEATER_HENRY",
			Caliber.Repeater
		},
		{
			"WEAPON_REPEATER_EVANS",
			Caliber.Repeater
		},
		{
			"WEAPON_REPEATER_CARBINE_SADIE",
			Caliber.Repeater
		},
		{
			"WEAPON_REPEATER_WINCHESTER_JOHN",
			Caliber.Repeater
		},
		{
			"WEAPON_RIFLE_SPRINGFIELD",
			Caliber.Rifle
		},
		{
			"WEAPON_RIFLE_BOLTACTION",
			Caliber.Rifle
		},
		{
			"WEAPON_RIFLE_ELEPHANT",
			Caliber.Sniper
		},
		{
			"WEAPON_SNIPERRIFLE_ROLLINGBLOCK",
			Caliber.Sniper
		},
		{
			"WEAPON_SNIPERRIFLE_ROLLINGBLOCK_EXOTIC",
			Caliber.Sniper
		},
		{
			"WEAPON_SNIPERRIFLE_CARCANO",
			Caliber.Sniper
		},
		{
			"WEAPON_SHOTGUN_DOUBLEBARREL",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_DOUBLEBARREL_EXOTIC",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_SAWEDOFF",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_SAWEDOFF_CHARLES",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_PUMP",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_REPEATING",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_SEMIAUTO",
			Caliber.Shotgun
		},
		{
			"WEAPON_BOW",
			Caliber.Arrow
		},
		{
			"WEAPON_BOW_IMPROVED",
			Caliber.Arrow
		},
		{
			"WEAPON_BOW_CHARLES",
			Caliber.Arrow
		},
		{
			"WEAPON_MELEE_KNIFE",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_JAWBONE",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_TRADER",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_HORROR",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_RUSTIC",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_CIVIL_WAR",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_BEAR",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_MINER",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_VAMPIRE",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_JOHN",
			Caliber.Knife
		},
		{
			"WEAPON_THROWN_TOMAHAWK",
			Caliber.Knife
		},
		{
			"WEAPON_THROWN_TOMAHAWK_ANCIENT",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_HATCHET",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_HATCHET_HUNTER",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_MACHETE_COLLECTOR",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_MACHETE",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_CLEAVER",
			Caliber.Knife
		},
		{
			"WEAPON_THROWN_THROWING_KNIVES",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_MICAH",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_DUTCH",
			Caliber.Knife
		}
	};

	public static readonly Dictionary<string, Caliber> ExtraWeapons = new Dictionary<string, Caliber>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"WEAPON_REVOLVER_CATTLEMAN_DUALWIELD",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_HOSEA",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_HOSEA_DUALWIELD",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_KIERAN",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_LENNY",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_SADIE",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_SADIE_DUALWIELD",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_SEAN",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_CATTLEMAN_PIG",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION_DUALWIELD",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION_JAVIER",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_DOUBLEACTION_MICAH_DUALWIELD",
			Caliber.SmallPistol
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_DUALWIELD",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_BILL",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_BOUNTYHUNTER",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_DUTCH",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_DUTCH_DUALWIELD",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REVOLVER_SCHOFIELD_UNCLE",
			Caliber.HeavyRevolver
		},
		{
			"WEAPON_REPEATER_LANCASTER",
			Caliber.Repeater
		},
		{
			"WEAPON_REPEATER_WINCHESTER_COLLECTOR",
			Caliber.Repeater
		},
		{
			"WEAPON_RIFLE_BOLTACTION_BILL",
			Caliber.Rifle
		},
		{
			"WEAPON_RIFLE_BOLTACTION_BOUNTYHUNTER",
			Caliber.Rifle
		},
		{
			"WEAPON_RIFLE_VARMINT_NATURALIST",
			Caliber.SmallPistol
		},
		{
			"WEAPON_SHOTGUN_FOLDING",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_PUMP_TRADER",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_DOUBLEBARREL_KRAMPUS",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_DOUBLEBARREL_UNCLE",
			Caliber.Shotgun
		},
		{
			"WEAPON_SHOTGUN_SEMIAUTO_HOSEA",
			Caliber.Shotgun
		},
		{
			"WEAPON_SNIPERRIFLE_ROLLINGBLOCK_LENNY",
			Caliber.Sniper
		},
		{
			"WEAPON_SNIPERRIFLE_ROLLINGBLOCK_REAPER",
			Caliber.Sniper
		},
		{
			"WEAPON_PISTOL_VOLCANIC_COLLECTOR",
			Caliber.SmallPistol
		},
		{
			"WEAPON_MELEE_KNIFE_BILL",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_CHARLES",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_HOSEA",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_JAVIER",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_KIERAN",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_LENNY",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_SADIE",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_SEAN",
			Caliber.Knife
		},
		{
			"WEAPON_MELEE_KNIFE_UNCLE",
			Caliber.Knife
		},
		{
			"WEAPON_UNARMED",
			Caliber.Unknown
		}
	};

	public CaliberProfile Get(Caliber c)
	{
		if (!Profiles.TryGetValue(c, out var value))
		{
			return Profiles[Caliber.Unknown];
		}
		return value;
	}

	public Caliber ClassOf(uint weapon)
	{
		if (weapon == 0)
		{
			return Caliber.Unknown;
		}
		if (Weapons.TryGetValue(weapon, out var value))
		{
			return value;
		}
		return ClassFromGroup(N.WeaponGroup(weapon));
	}

	public bool IsPenetratingWeapon(uint weapon)
	{
		return ClassOf(weapon) != Caliber.Unknown;
	}

	public bool IsFirearmOrBow(uint weapon)
	{
		Caliber caliber = ClassOf(weapon);
		if (caliber != 0)
		{
			return caliber != Caliber.Knife;
		}
		return false;
	}

	public string NameOf(uint weapon)
	{
		if (weapon == 0)
		{
			return "none";
		}
		if (WeaponNames.TryGetValue(weapon, out var value))
		{
			return value;
		}
		return "0x" + weapon.ToString("X8");
	}

	public static Caliber ClassFromGroup(uint group)
	{
		if (group == 0)
		{
			return Caliber.Unknown;
		}
		if (group == Joaat("GROUP_PISTOL"))
		{
			return Caliber.SmallPistol;
		}
		if (group == Joaat("GROUP_REVOLVER"))
		{
			return Caliber.HeavyRevolver;
		}
		if (group == Joaat("GROUP_REPEATER"))
		{
			return Caliber.Repeater;
		}
		if (group == Joaat("GROUP_RIFLE"))
		{
			return Caliber.Rifle;
		}
		if (group == Joaat("GROUP_SNIPER") || group == Joaat("GROUP_SNIPERRIFLE"))
		{
			return Caliber.Sniper;
		}
		if (group == Joaat("GROUP_SHOTGUN"))
		{
			return Caliber.Shotgun;
		}
		if (group == Joaat("GROUP_BOW"))
		{
			return Caliber.Arrow;
		}
		return Caliber.Unknown;
	}

	public CaliberProfile ForWeapon(uint weapon)
	{
		if (!Enabled)
		{
			return Get(Caliber.Unknown);
		}
		return Get(ClassOf(weapon));
	}

	private static CaliberProfile P(Caliber c, float pen, float bone, float bleed)
	{
		return new CaliberProfile
		{
			Class = c,
			Penetration = pen,
			BoneMult = bone,
			BleedMult = bleed
		};
	}

	public static CaliberTable Default(float unknownPenetration = 0.45f)
	{
		CaliberTable caliberTable = new CaliberTable();
		caliberTable.Profiles[Caliber.Unknown] = P(Caliber.Unknown, unknownPenetration, 1f, 1f);
		caliberTable.Profiles[Caliber.SmallPistol] = P(Caliber.SmallPistol, 0.3f, 0.8f, 0.9f);
		caliberTable.Profiles[Caliber.HeavyRevolver] = P(Caliber.HeavyRevolver, 0.45f, 1.2f, 1.15f);
		caliberTable.Profiles[Caliber.Repeater] = P(Caliber.Repeater, 0.5f, 1.3f, 1.1f);
		caliberTable.Profiles[Caliber.Rifle] = P(Caliber.Rifle, 0.7f, 1.8f, 1.3f);
		caliberTable.Profiles[Caliber.Sniper] = P(Caliber.Sniper, 0.85f, 2.2f, 1.4f);
		caliberTable.Profiles[Caliber.Shotgun] = new CaliberProfile
		{
			Class = Caliber.Shotgun,
			Penetration = 0.08f,
			BoneMult = 0.6f,
			BleedMult = 0.7f,
			Pellets = 5,
			SpreadPerM = 0.025f,
			MaxSpread = 0.25f,
			CloseRange = 10f
		};
		caliberTable.Profiles[Caliber.Arrow] = new CaliberProfile
		{
			Class = Caliber.Arrow,
			Penetration = 0.35f,
			BoneMult = 0.7f,
			BleedMult = 1.2f,
			LodgedBleedMult = 0.35f
		};
		caliberTable.Profiles[Caliber.Knife] = P(Caliber.Knife, 0.14f, 0.3f, 1.2f);
		foreach (KeyValuePair<string, Caliber> defaultWeapon in DefaultWeapons)
		{
			uint key = Joaat(defaultWeapon.Key);
			caliberTable.Weapons[key] = defaultWeapon.Value;
			caliberTable.WeaponNames[key] = defaultWeapon.Key;
		}
		foreach (KeyValuePair<string, Caliber> extraWeapon in ExtraWeapons)
		{
			uint key2 = Joaat(extraWeapon.Key);
			if (!caliberTable.Weapons.ContainsKey(key2))
			{
				caliberTable.Weapons[key2] = extraWeapon.Value;
			}
			caliberTable.WeaponNames[key2] = extraWeapon.Key;
		}
		return caliberTable;
	}

	public static uint Joaat(string s)
	{
		uint num = 0u;
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			num += c;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	public bool ParseProfile(Caliber c, string v)
	{
		if (string.IsNullOrWhiteSpace(v))
		{
			return false;
		}
		string[] array = v.Split(',');
		List<float> list = new List<float>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (!float.TryParse(array2[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return false;
			}
			list.Add(result);
		}
		if (list.Count < 3)
		{
			return false;
		}
		CaliberProfile caliberProfile = Get(c).Clone();
		caliberProfile.Class = c;
		caliberProfile.Penetration = Clamp(list[0], 0.02f, 1.5f);
		caliberProfile.BoneMult = Clamp(list[1], 0f, 5f);
		caliberProfile.BleedMult = Clamp(list[2], 0f, 5f);
		if (c == Caliber.Shotgun && list.Count >= 7)
		{
			caliberProfile.Pellets = (int)Clamp(list[3], 1f, 9f);
			caliberProfile.SpreadPerM = Clamp(list[4], 0f, 0.2f);
			caliberProfile.MaxSpread = Clamp(list[5], 0f, 0.6f);
			caliberProfile.CloseRange = Clamp(list[6], 0f, 60f);
		}
		if (c == Caliber.Arrow && list.Count >= 4)
		{
			caliberProfile.LodgedBleedMult = Clamp(list[3], 0f, 1f);
		}
		Profiles[c] = caliberProfile;
		return true;
	}

	public static bool TryWeaponHash(string key, out uint h)
	{
		key = (key ?? "").Trim();
		h = 0u;
		if (key.Length == 0)
		{
			return false;
		}
		if (key.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			return uint.TryParse(key.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out h);
		}
		h = Joaat(key);
		return true;
	}

	private static float Clamp(float v, float a, float b)
	{
		if (!(v < a))
		{
			if (!(v > b))
			{
				return v;
			}
			return b;
		}
		return a;
	}
}
