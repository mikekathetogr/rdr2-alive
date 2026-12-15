using System;
using System.Collections.Generic;

namespace Favors.Core;

internal static class DailyLife
{
	public static readonly LifeSite[] Sites = new LifeSite[28]
	{
		new LifeSite("val_smithfields_bar", "valentine", "bar", "Smithfield's Saloon in Valentine", -313.51f, 805.81f, 118.98f),
		new LifeSite("val_keanes_bar", "valentine", "bar", "Keane's Saloon in Valentine", -238.5f, 769.1f, 118.1f),
		new LifeSite("val_smithfields_poker", "valentine", "poker", "the poker table at Smithfield's Saloon", -310.2f, 801.8f, 118.97f),
		new LifeSite("val_saints_bath", "valentine", "bath", "the bath at Saints Hotel in Valentine", -325.2f, 773.4f, 117.45f),
		new LifeSite("val_smithfields_porch", "valentine", "cigar", "the porch at Smithfield's Saloon", -307.7f, 802.9f, 119f),
		new LifeSite("hrt_flatneck_poker", "valentine", "poker", "the poker table at Flatneck Station", -305f, -352f, 88f),
		new LifeSite("blw_saloon_bar", "blackwater", "bar", "the Blackwater Saloon", -817.59f, -1319.09f, 43.68f),
		new LifeSite("blw_saloon_poker", "blackwater", "poker", "the poker table at the Blackwater Saloon", -815.5f, -1317.5f, 43.68f),
		new LifeSite("blw_saloon_bath", "blackwater", "bath", "the bath at the Blackwater Saloon", -814.8f, -1314.8f, 43.7f),
		new LifeSite("blw_saloon_porch", "blackwater", "cigar", "the porch of the Blackwater Saloon", -814.1f, -1318.7f, 43.7f),
		new LifeSite("sd_bastille_bar", "saint denis", "bar", "Bastille Saloon in Saint Denis", 2639.9f, -1222.9f, 53.4f),
		new LifeSite("sd_doyles_bar", "saint denis", "bar", "Doyle's Tavern in Saint Denis", 2793.2f, -1166.8f, 47.9f),
		new LifeSite("sd_bastille_poker", "saint denis", "poker", "the poker table at Bastille Saloon", 2636.5f, -1224f, 53.4f),
		new LifeSite("sd_hotel_bath", "saint denis", "bath", "the hotel bathhouse in Saint Denis", 2732.4f, -1233.83f, 50.7f),
		new LifeSite("sd_bastille_porch", "saint denis", "cigar", "the porch of Bastille Saloon", 2632f, -1224.2f, 53.4f),
		new LifeSite("rho_parlour_bar", "rhodes", "bar", "the Rhodes Parlour House", 1339.2f, -1375.3f, 80.5f),
		new LifeSite("rho_parlour_porch", "rhodes", "cigar", "the porch of the Rhodes Parlour House", 1349.4f, -1376.5f, 80.5f),
		new LifeSite("str_welcome_porch", "strawberry", "bar", "the Welcome Center porch in Strawberry", -1789.69f, -387.86f, 160.33f),
		new LifeSite("str_street_cigar", "strawberry", "cigar", "the street in Strawberry", -1808.89f, -434f, 158.72f),
		new LifeSite("vho_oldlight_bar", "van horn", "bar", "the Old Light Saloon in Van Horn", 2947.84f, 528.06f, 45.34f),
		new LifeSite("vho_depot_bath", "van horn", "bath", "the bath at the Van Horn depot", 2986f, 571f, 44.8f),
		new LifeSite("vho_oldlight_porch", "van horn", "cigar", "the porch of the Old Light Saloon", 2948f, 523f, 45.3f),
		new LifeSite("tum_saloon_bar", "tumbleweed", "bar", "the Tumbleweed Saloon", -5518.48f, -2906.51f, -1.75f),
		new LifeSite("tum_saloon_poker", "tumbleweed", "poker", "the poker table at the Tumbleweed Saloon", -5516.5f, -2905f, -1.75f),
		new LifeSite("tum_saloon_porch", "tumbleweed", "cigar", "the porch of the Tumbleweed Saloon", -5518f, -2912f, -1.5f),
		new LifeSite("arm_saloon_bar", "armadillo", "bar", "the Armadillo Saloon", -3699.81f, -2594.41f, -13.32f),
		new LifeSite("arm_saloon_porch", "armadillo", "cigar", "the porch of the Armadillo Saloon", -3702f, -2598f, -13.3f),
		new LifeSite("ann_street_cigar", "annesburg", "cigar", "the street in Annesburg", 2922.97f, 1356.31f, 44.71f)
	};

	public static readonly MissionTell[] Tells = new MissionTell[4]
	{
		new MissionTell
		{
			Id = "cigar",
			Brief = "He never puts that cigar down. Look for the man with the cigar.",
			MarkScenario = "WORLD_HUMAN_SMOKE_CIGAR",
			DecoyScenarios = new string[3] { "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_DRINKING", "WORLD_HUMAN_LEAN_BARREL" }
		},
		new MissionTell
		{
			Id = "bar",
			Brief = "He's at the bar. Look for the man with a glass in his hand.",
			MarkScenario = "WORLD_HUMAN_BARCUSTOMER",
			DecoyScenarios = new string[3] { "WORLD_HUMAN_BARCUSTOMER", "WORLD_HUMAN_DRINKING", "WORLD_HUMAN_SMOKE" }
		},
		new MissionTell
		{
			Id = "poker",
			Brief = "He's at the poker table. Look for the man in the game.",
			MarkScenario = "MINIGAME_POKER_PLAYER",
			DecoyScenarios = new string[3] { "MINIGAME_POKER_PLAYER", "WORLD_HUMAN_DRINKING", "WORLD_HUMAN_SMOKE" }
		},
		new MissionTell
		{
			Id = "bath",
			Brief = "He's taking a bath. You'll find him at the bathhouse.",
			MarkScenario = "WORLD_HUMAN_WASH_FACE_BUCKET_GROUND",
			DecoyScenarios = new string[3] { "WORLD_HUMAN_SMOKE_CIGAR", "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_LEAN_BARREL" }
		}
	};

	public static readonly string[] GuardScenarios = new string[4] { "WORLD_HUMAN_SMOKE", "WORLD_HUMAN_DRINKING", "WORLD_HUMAN_LEAN_BARREL", "WORLD_HUMAN_GUARD_LAZY" };

	public static string TownKey(string town)
	{
		string text = (town ?? "").Trim().ToLowerInvariant();
		switch (text)
		{
		case "saint denis":
		case "saintdenis":
			return "saint denis";
		case "vanhorn":
			return "van horn";
		default:
			return text;
		}
	}

	public static bool InHours(string kind, int hour)
	{
		if (hour < 0 || hour > 23)
		{
			return true;
		}
		switch (kind ?? "")
		{
		case "bath":
			if (hour < 8 || hour > 12)
			{
				if (hour >= 19)
				{
					return hour <= 23;
				}
				return false;
			}
			return true;
		case "poker":
			if (hour < 14)
			{
				return hour <= 2;
			}
			return true;
		case "bar":
			if (hour < 11)
			{
				return hour <= 2;
			}
			return true;
		case "cigar":
			if (hour >= 7)
			{
				return hour <= 22;
			}
			return false;
		default:
			return true;
		}
	}

	public static MissionTell Tell(string id)
	{
		if (!string.IsNullOrEmpty(id))
		{
			MissionTell[] tells = Tells;
			foreach (MissionTell missionTell in tells)
			{
				if (missionTell.Id == id)
				{
					return missionTell;
				}
			}
		}
		return Tells[0];
	}

	public static string TellId(string kind)
	{
		return (kind ?? "") switch
		{
			"bar" => "bar", 
			"poker" => "poker", 
			"bath" => "bath", 
			_ => "cigar", 
		};
	}

	public static List<LifeSite> InTown(string town)
	{
		string text = TownKey(town);
		List<LifeSite> list = new List<LifeSite>();
		LifeSite[] sites = Sites;
		foreach (LifeSite lifeSite in sites)
		{
			if (lifeSite.Town == text)
			{
				list.Add(lifeSite);
			}
		}
		return list;
	}

	public static LifeSite Pick(string town, int roll, int hour)
	{
		List<LifeSite> list = InTown(town);
		if (list.Count == 0)
		{
			return null;
		}
		List<LifeSite> list2 = new List<LifeSite>();
		foreach (LifeSite item in list)
		{
			if (InHours(item.Kind, hour))
			{
				list2.Add(item);
			}
		}
		List<LifeSite> list3 = ((list2.Count > 0) ? list2 : list);
		int index = Math.Abs(roll) % list3.Count;
		return list3[index];
	}

	public static LifeSite Companion(string town, LifeSite mark, int salt)
	{
		List<LifeSite> list = InTown(town);
		List<LifeSite> list2 = new List<LifeSite>();
		foreach (LifeSite item in list)
		{
			if (item.Kind == "cigar" || (item.Kind == "bar" && (mark == null || item.Id != mark.Id)))
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			return mark;
		}
		return list2[Math.Abs(salt) % list2.Count];
	}

	public static bool MayUseScenario(bool exists, bool dead, bool ragdoll, bool held)
	{
		if (exists && !dead && !ragdoll)
		{
			return !held;
		}
		return false;
	}

	public static bool MustLeave(bool inCombat, bool aimedAt, bool holdupApproach)
	{
		return inCombat || aimedAt || holdupApproach;
	}

	public static bool IsLifeTell(string tellId)
	{
		if (string.IsNullOrEmpty(tellId))
		{
			return false;
		}
		MissionTell[] tells = Tells;
		for (int i = 0; i < tells.Length; i++)
		{
			if (tells[i].Id == tellId)
			{
				return true;
			}
		}
		return false;
	}
}
