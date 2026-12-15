using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class ShopBulkGuns
{
	public const string RowLabel = "Buy for the gang";

	public const int QtyMin = 1;

	public const int QtyMax = 5;

	public static readonly ShopGun[] Catalog = new ShopGun[10]
	{
		new ShopGun("WEAPON_REVOLVER_CATTLEMAN", "Cattleman Revolver", 5000, 60),
		new ShopGun("WEAPON_REVOLVER_SCHOFIELD", "Schofield Revolver", 19200, 60),
		new ShopGun("WEAPON_REVOLVER_DOUBLEACTION", "Double-Action Revolver", 6500, 60),
		new ShopGun("WEAPON_PISTOL_VOLCANIC", "Volcanic Pistol", 15000, 60),
		new ShopGun("WEAPON_REPEATER_CARBINE", "Carbine Repeater", 9000, 60),
		new ShopGun("WEAPON_REPEATER_WINCHESTER", "Lancaster Repeater", 24300, 60),
		new ShopGun("WEAPON_REPEATER_HENRY", "Litchfield Repeater", 14500, 60),
		new ShopGun("WEAPON_RIFLE_SPRINGFIELD", "Springfield Rifle", 12000, 30),
		new ShopGun("WEAPON_SNIPERRIFLE_ROLLINGBLOCK", "Rolling Block Rifle", 18700, 16),
		new ShopGun("WEAPON_SHOTGUN_DOUBLEBARREL", "Double-barrel Shotgun", 9500, 24)
	};

	public static bool SellsHere(string kind)
	{
		return string.Equals(kind, "gunsmith", StringComparison.OrdinalIgnoreCase);
	}

	public static int Room(int chestCount, int chestMax)
	{
		return Math.Max(0, chestMax - chestCount);
	}

	public static int MaxQty(int chestCount, int chestMax)
	{
		return Math.Min(5, Room(chestCount, chestMax));
	}

	public static int ClampQty(int qty, int chestCount, int chestMax)
	{
		int max = MaxQty(chestCount, chestMax);
		if (max < 1)
		{
			return 0;
		}
		if (qty < 1)
		{
			return 1;
		}
		if (qty <= max)
		{
			return qty;
		}
		return max;
	}

	public static int Nudge(int qty, int delta, int chestCount, int chestMax)
	{
		return ClampQty(qty + delta, chestCount, chestMax);
	}

	public static int Dir(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return 0;
		}
		string i = key.Trim();
		if (i.Equals("Left", StringComparison.OrdinalIgnoreCase))
		{
			return -1;
		}
		if (i.Equals("Right", StringComparison.OrdinalIgnoreCase))
		{
			return 1;
		}
		return 0;
	}

	// 0.7.445 (Mike 23:5x): bundle deal - buying several guns for the gang at once gets a discount.
	// Only Outfit's own "Buy for the gang" bulk menu; the game's own gunsmith prices are untouched.
	public static bool BundleOn = true;

	public static int BundlePerExtraPct = 5;

	public static int BundleMaxPct = 20;

	public static int BundlePct(int qty)
	{
		if (!BundleOn || qty < 2)
		{
			return 0;
		}
		return Math.Max(0, Math.Min(BundleMaxPct, (qty - 1) * BundlePerExtraPct));
	}

	public static int Total(int cents, int qty)
	{
		int full = cents * Math.Max(0, qty);
		int pct = BundlePct(qty);
		return (pct <= 0) ? full : (full - full * pct / 100);
	}

	public static string Money(int cents)
	{
		if (cents % 100 == 0)
		{
			return "$" + (cents / 100).ToString(CultureInfo.InvariantCulture);
		}
		return "$" + ((double)cents / 100.0).ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static string HubWhy(bool enabled, bool atGunsmith, int cash, int chestCount, int chestMax, IList<ShopGun> catalog)
	{
		if (!enabled || !atGunsmith)
		{
			return "not here";
		}
		if (chestCount >= chestMax)
		{
			return "the chest is full - " + chestMax + " already";
		}
		ShopGun cheap = Cheapest(catalog);
		if (cheap != null && cash < cheap.Cents)
		{
			return "you haven't got the cash - you have " + Money(cash) + ", a " + cheap.Label + " is " + Money(cheap.Cents);
		}
		return null;
	}

	public static ShopGun Cheapest(IList<ShopGun> catalog)
	{
		ShopGun best = null;
		if (catalog == null)
		{
			return null;
		}
		foreach (ShopGun g in catalog)
		{
			if (g != null && (best == null || g.Cents < best.Cents))
			{
				best = g;
			}
		}
		return best;
	}

	public static string GunWhy(int cash, int total, int qty, int chestCount, int chestMax)
	{
		if (qty < 1)
		{
			return "pick a number first";
		}
		int room = Room(chestCount, chestMax);
		if (room <= 0)
		{
			return "the chest is full - " + chestMax + " already";
		}
		if (qty > room)
		{
			return "the chest can only take " + room + " more";
		}
		if (cash < total)
		{
			return "you haven't got the cash - you have " + Money(cash) + ", this is " + Money(total);
		}
		return null;
	}

	public static string GunLabel(ShopGun g, int qty)
	{
		int pct = BundlePct(qty);
		return g.Label + "  " + qty + " x " + Money(g.Cents) + " = " + Money(Total(g.Cents, qty)) + ((pct > 0) ? ("  (bundle -" + pct + "%)") : "");
	}

	public static string QtyLine(int qty, int max)
	{
		return "Number: " + qty + " of " + Math.Max(qty, max) + "   Left / Right to change";
	}

	public static bool PutAll(List<string> chest, string weapon, int ammo, int qty, int max)
	{
		if (chest == null || string.IsNullOrEmpty(weapon) || qty < 1 || chest.Count + qty > max)
		{
			return false;
		}
		for (int i = 0; i < qty; i++)
		{
			if (!GunChest.Put(chest, weapon, ammo, max))
			{
				return false;
			}
		}
		return true;
	}

	public static string SayBought(string label, int qty, int total)
	{
		return qty + " " + label + ((qty == 1) ? "" : "s") + " went into the camp chest (" + Money(total) + "). Your men can take them at camp.";
	}

	public static string LogLine(string weapon, int qty, int total, int chestCount, int chestMax)
	{
		return "SHOP bulk buy " + qty + "x " + weapon + " " + Money(total) + " chest " + chestCount + "/" + chestMax;
	}
}
