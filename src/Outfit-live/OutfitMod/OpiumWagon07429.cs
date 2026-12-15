using System;

namespace OutfitMod;

internal static class OpiumWagon07429
{
	public static bool Enabled = true;

	public static int ExtraRaidPct = 10;

	public static int LawPct = 30;

	public static int WitnessPct = 35;

	public static int MaxPlaces = 4;

	public static int GangStandingHit = 8;

	public static int LawHeat = 15;

	public static int RaidChance(int baseChance)
	{
		return Math.Max(0, Math.Min(95, baseChance + ExtraRaidPct));
	}

	public static string Raider(int lawRoll, string topGang, bool topIsGang)
	{
		if (lawRoll >= LawPct)
		{
			if (!topIsGang || string.IsNullOrEmpty(topGang))
			{
				return "road agents";
			}
			return topGang;
		}
		return "law";
	}

	public static bool Witnessed(int roll)
	{
		if (roll >= 0)
		{
			return roll < WitnessPct;
		}
		return false;
	}

	public static bool Held(bool owned, int share, int minShare)
	{
		if (!owned)
		{
			return share >= minShare;
		}
		return true;
	}

	public static string Risk(int chance)
	{
		if (chance < 40)
		{
			if (chance < 20)
			{
				return "a quiet road";
			}
			return "some risk on the road";
		}
		return "a risky road";
	}

	public static string Label(string town, int hours, string risk)
	{
		return "Load the opium on a wagon to " + town + " (about " + Math.Max(1, hours) + "h, " + risk + ")";
	}

	public static int Sellable(bool on, int campStock, int arrivedHere, int want)
	{
		return Math.Max(0, Math.Min(on ? arrivedHere : campStock, want));
	}

	public static string CfgLine()
	{
		return "[OPIUMWAGON] cfg [OpiumWagon] Enabled=" + Enabled + " ExtraRaidPct=" + ExtraRaidPct + " LawPct=" + LawPct + " WitnessPct=" + WitnessPct + (Enabled ? "" : " (= 0.7.428)");
	}
}
