using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class ArmsStock
{
	public static readonly Dictionary<string, string> Models = new Dictionary<string, string>
	{
		{ "w_revolver_cattleman01", "WEAPON_REVOLVER_CATTLEMAN" },
		{ "w_revolver_schofield01", "WEAPON_REVOLVER_SCHOFIELD" },
		{ "w_revolver_doubleaction01", "WEAPON_REVOLVER_DOUBLEACTION" },
		{ "w_revolver_lemat01", "WEAPON_REVOLVER_LEMAT" },
		{ "w_pistol_volcanic01", "WEAPON_PISTOL_VOLCANIC" },
		{ "w_pistol_semiauto01", "WEAPON_PISTOL_SEMIAUTO" },
		{ "w_pistol_mauser01", "WEAPON_PISTOL_MAUSER" },
		{ "w_pistol_m189902", "WEAPON_PISTOL_M1899" },
		{ "w_repeater_carbine01", "WEAPON_REPEATER_CARBINE" },
		{ "w_repeater_winchester01", "WEAPON_REPEATER_WINCHESTER" },
		{ "w_repeater_henry01", "WEAPON_REPEATER_HENRY" },
		{ "w_repeater_evans01", "WEAPON_REPEATER_EVANS" },
		{ "w_rifle_varmint01", "WEAPON_RIFLE_VARMINT" },
		{ "w_rifle_springfield01", "WEAPON_RIFLE_SPRINGFIELD" },
		{ "w_rifle_boltaction01", "WEAPON_RIFLE_BOLTACTION" },
		{ "w_rifle_carcano01", "WEAPON_SNIPERRIFLE_CARCANO" },
		{ "w_rifle_rollingblock01", "WEAPON_SNIPERRIFLE_ROLLINGBLOCK" },
		{ "w_shotgun_doublebarrel01", "WEAPON_SHOTGUN_DOUBLEBARREL" },
		{ "w_shotgun_pumpaction01", "WEAPON_SHOTGUN_PUMP" },
		{ "w_shotgun_sawed01", "WEAPON_SHOTGUN_SAWEDOFF" },
		{ "w_shotgun_repeating01", "WEAPON_SHOTGUN_REPEATING" },
		{ "w_shotgun_semiauto01", "WEAPON_SHOTGUN_SEMIAUTO" }
	};

	public static bool Take(bool knownGun, bool attached, float toBodyM, float toYouM, float bodyM, float keepNearYouM, int stockCount, int max)
	{
		if (knownGun && !attached && toBodyM <= bodyM && toYouM > keepNearYouM)
		{
			return stockCount < max;
		}
		return false;
	}

	public static int SellCents(int count, int dollarsEach)
	{
		return Math.Max(0, count) * Math.Max(0, dollarsEach) * 100;
	}

	public static string Summary(IList<string> stock, Func<string, string> pretty)
	{
		if (stock == null || stock.Count == 0)
		{
			return "empty";
		}
		return string.Join(", ", from x in stock
			group x by x into g
			orderby g.Count() descending
			select ((g.Count() > 1) ? (g.Count() + "x ") : "") + pretty(g.Key));
	}
}
