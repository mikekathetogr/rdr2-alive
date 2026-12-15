using System;
using System.Text;

namespace Honor.Core;

public static class Catalog
{
	public const string TestFoesRel = "TESTBENCH_FOES";

	public static readonly string[] GangRelNames = new string[21]
	{
		"REL_GANG_ODRISCOLL", "REL_GANG_ODRISCOLLS", "REL_GANG_O_DRISCOLL", "REL_GANG_LEMOYNE_RAIDERS", "REL_GANG_RAIDERS", "REL_GANG_MURFREE_BROOD", "REL_GANG_MURFREE", "REL_GANG_SKINNER_BROTHERS", "REL_GANG_SKINNERS", "REL_GANG_LARAMIE",
		"REL_GANG_LARAMIE_GANG", "REL_GANG_DEL_LOBOS", "REL_GANG_DELLOBOS", "REL_GANG_DEL_LOBO", "REL_GANG_NIGHT_FOLK", "REL_GANG_NIGHTFOLK", "REL_GANG_ANGELO_BRONTE", "REL_GANG_BRONTE", "REL_GANG_KLAN", "REL_GANG_KKK",
		"REL_PLAYER_ENEMY"
	};

	public static readonly string[] LawRelNames = new string[4] { "REL_COP", "REL_PLAYER_COP", "REL_CIV_LAW", "REL_BOUNTY_HUNTER" };

	public static readonly string[] GangModels = new string[15]
	{
		"G_M_M_UNIDUSTER_01", "G_M_M_UNIDUSTER_02", "G_M_M_UNIDUSTER_03", "G_M_M_UNIDUSTER_04", "G_M_M_UNIDUSTER_05", "G_M_Y_UNIEXCONFEDS_01", "G_M_Y_UNIEXCONFEDS_02", "G_M_O_UNIEXCONFEDS_01", "G_M_M_UNIINBRED_01", "G_M_M_UNIMOUNTAINMEN_01",
		"G_M_M_UNIBANDITOS_01", "G_M_M_UNISWAMP_01", "G_M_M_UNIBRONTEGOONS_01", "G_M_M_UNIRANCHERS_01", "G_M_M_UNIRANCHERS_02"
	};

	public static bool IsGangModelName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string text = name.Trim();
		if (text.StartsWith("G_M_M_UNI", StringComparison.OrdinalIgnoreCase) || text.StartsWith("G_M_Y_UNI", StringComparison.OrdinalIgnoreCase) || text.StartsWith("G_M_O_UNI", StringComparison.OrdinalIgnoreCase) || text.StartsWith("G_F_M_UNI", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string[] gangModels = GangModels;
		for (int i = 0; i < gangModels.Length; i++)
		{
			if (gangModels[i].Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsGangRelName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (name.Equals("TESTBENCH_FOES", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] gangRelNames = GangRelNames;
		for (int i = 0; i < gangRelNames.Length; i++)
		{
			if (gangRelNames[i].Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		if (name.StartsWith("REL_GANG_", StringComparison.OrdinalIgnoreCase))
		{
			return name.IndexOf("DUTCH", StringComparison.OrdinalIgnoreCase) < 0;
		}
		return false;
	}

	public static bool IsLawRelName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string[] lawRelNames = LawRelNames;
		for (int i = 0; i < lawRelNames.Length; i++)
		{
			if (lawRelNames[i].Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsTestFoeRelName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return name.Equals("TESTBENCH_FOES", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static uint Joaat(string s)
	{
		uint num = 0u;
		byte[] bytes = Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant());
		foreach (byte b in bytes)
		{
			num += b;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}
}
