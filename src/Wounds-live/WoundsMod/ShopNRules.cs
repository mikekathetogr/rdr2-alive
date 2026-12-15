using System;

namespace WoundsMod;

public static class ShopNRules
{
	public const string BusFlag = "OutfitMod.v1.ShopKeyOwnsN";

	public const string OpenShopKey = "WoundsMod.v1.OpenShop";

	public const string SellsHereKey = "WoundsMod.v1.SellsHere";

	public const string CommandVerb = "openshop";

	public const string OutfitLanePrefix = "Outfit";

	public static bool OutfitOwnsN(object busValue)
	{
		if (busValue is bool)
		{
			return (bool)busValue;
		}
		return false;
	}

	public static bool StepAside(bool enabled, object busValue, bool woundsKeyIsPlainN)
	{
		if (enabled && woundsKeyIsPlainN)
		{
			return OutfitOwnsN(busValue);
		}
		return false;
	}

	public static bool IsOutfitLane(string owner)
	{
		if (!string.IsNullOrEmpty(owner))
		{
			return owner.StartsWith("Outfit", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool PendFresh(int now, int pendAt, int retryMs)
	{
		if (pendAt >= 0 && now - pendAt >= 0)
		{
			return now - pendAt <= Math.Max(0, retryMs);
		}
		return false;
	}

	public static string AsideLine(string shop, bool aside)
	{
		if (!aside)
		{
			return "[SHOPN] at " + shop + ": Outfit does not own N - Wounds' own [N] Buy supplies is back";
		}
		return "[SHOPN] at " + shop + ": Outfit owns N (OutfitMod.v1.ShopKeyOwnsN=true) - Wounds' own [N] hint and key stand aside; Outfit's N menu has 'Buy medical supplies'";
	}
}
