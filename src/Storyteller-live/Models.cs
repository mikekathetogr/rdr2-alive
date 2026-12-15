// Model / scenario / prop names (all already used or confirmed in the RDR2 ped list, see README). A name the game refuses is skipped and remembered (the script marks it bad).
using System;
using System.Collections.Generic;

namespace Storyteller.Core;

internal static class Models
{
	/// gang id (WorldSim / Nemesis keys) -> ambient gang models, same ones Outfit's gang table uses
	public static readonly Dictionary<string, string[]> Gang = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
	{
		["odriscoll"] = new[] { "G_M_M_UNIDUSTER_01", "G_M_M_UNIDUSTER_02", "G_M_M_UNIDUSTER_03", "G_M_M_UNIDUSTER_04", "G_M_M_UNIDUSTER_05" },
		["lemoyneraiders"] = new[] { "G_M_Y_UNIEXCONFEDS_01", "G_M_Y_UNIEXCONFEDS_02" },
		["murfree"] = new[] { "G_M_M_UNIINBRED_01" },
		["skinners"] = new[] { "G_M_M_UNIMOUNTAINMEN_01" },
		["laramie"] = new[] { "G_M_M_UNIRANCHERS_01" },
		["delobo"] = new[] { "G_M_M_UNIBANDITOS_01" },
		["nightfolk"] = new[] { "G_M_M_UNISWAMP_01" },
		["bronte"] = new[] { "G_M_M_UNIBRONTEGOONS_01" },
		["klan"] = new[] { "G_M_M_UNICRIMINALS_01" },
		["army"] = new[] { "S_M_M_ARMY_01" },
		["vdl"] = new[] { "A_M_M_RANCHER_01", "A_M_M_VALFARMER_01" },   // your side: ranch hands, not a gang look
	};

	public static string[] ForGang(string gang) => gang != null && Gang.TryGetValue(gang, out var m) ? m : new string[0];

	/// townsfolk by town: men, women
	public static readonly Dictionary<string, string[][]> Folk = new Dictionary<string, string[][]>(StringComparer.OrdinalIgnoreCase)
	{
		["Valentine"] = new[] { new[] { "A_M_M_VALTOWNFOLK_01", "A_M_M_VALTOWNFOLK_02", "U_M_M_VALTOWNFOLK_01", "U_M_M_VALTOWNFOLK_02" }, new[] { "A_F_M_VALTOWNFOLK_01", "U_F_M_VALTOWNFOLK_01", "U_F_M_VALTOWNFOLK_02" } },
		["Strawberry"] = new[] { new[] { "A_M_M_STRTOWNFOLK_01" }, new[] { "A_F_M_STRTOWNFOLK_01" } },
		["Rhodes"] = new[] { new[] { "A_M_M_RHDTOWNFOLK_01", "A_M_M_RHDTOWNFOLK_02" }, new[] { "A_F_M_RHDTOWNFOLK_01", "A_F_M_RHDTOWNFOLK_02" } },
		["Blackwater"] = new[] { new[] { "A_M_M_BLWTOWNFOLK_01" }, new[] { "A_F_M_BLWTOWNFOLK_01", "A_F_M_BLWTOWNFOLK_02" } },
		["Saint Denis"] = new[] { new[] { "A_M_M_LOWERSDTOWNFOLK_01", "A_M_M_LOWERSDTOWNFOLK_02", "A_M_M_MIDDLESDTOWNFOLK_01" }, new[] { "A_F_M_LOWERSDTOWNFOLK_01", "A_F_M_LOWERSDTOWNFOLK_02", "A_F_M_MIDDLESDTOWNFOLK_01" } },
		["Annesburg"] = new[] { new[] { "A_M_M_ASBTOWNFOLK_01" }, new[] { "A_F_M_ASBTOWNFOLK_01" } },
		["Armadillo"] = new[] { new[] { "A_M_M_ARMTOWNFOLK_01", "A_M_M_ARMTOWNFOLK_02" }, new[] { "A_F_M_ARMTOWNFOLK_01", "A_F_M_ARMTOWNFOLK_02" } },
		["Tumbleweed"] = new[] { new[] { "A_M_M_TUMTOWNFOLK_01", "A_M_M_TUMTOWNFOLK_02" }, new[] { "A_F_M_TUMTOWNFOLK_01", "A_F_M_TUMTOWNFOLK_02" } },
	};
	/// ordinary ambient children (street kids and homestead children) - never a story character, never a boss
	public static readonly string[] Kids = { "A_M_Y_NBXSTREETKIDS_01", "A_M_Y_NBXSTREETKIDS_SLUMS_01", "A_M_Y_SDSTREETKIDS_SLUMS_02", "U_M_Y_CZPHOMESTEADSON_01", "U_M_Y_CZPHOMESTEADSON_02", "U_M_Y_CZPHOMESTEADSON_03", "U_F_Y_CZPHOMESTEADDAUGHTER_01" };

	public static string[] Men(string town) => Folk.TryGetValue(town ?? "", out var f) ? f[0] : new string[0];
	public static string[] Women(string town) => Folk.TryGetValue(town ?? "", out var f) ? f[1] : new string[0];

	// scenarios already used by the other mods (Outfit camp / posts / hideouts)
	public static readonly string[] LookoutDay = { "WORLD_HUMAN_GUARD_LAZY", "WORLD_HUMAN_GUARD_SCOUT", "WORLD_HUMAN_SMOKE" };
	public static readonly string[] LookoutNight = { "WORLD_HUMAN_GUARD_LANTERN", "WORLD_HUMAN_SMOKE" };
	public static readonly string[] CampSeat = { "WORLD_HUMAN_SIT_GROUND", "WORLD_HUMAN_SMOKE" };
	public const string CampfireProp = "p_campfirecombined01x"; // the vanilla combined campfire Outfit's camp uses
}

