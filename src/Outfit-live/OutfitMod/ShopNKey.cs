using System;

namespace OutfitMod;

internal static class ShopNKey
{
	public const string BusFlag = "OutfitMod.v1.ShopKeyOwnsN";

	public const string WoundsOpenShop = "WoundsMod.v1.OpenShop";

	public const string WoundsCommand = "WoundsMod.v1.Command";

	public const string WoundsCommandName = "openshop";

	public const string BuyRowLabel = "Buy medical supplies";

	public const string BuyRowKey = "shopmeds";

	public static bool SellsMeds(string shopKind)
	{
		if (string.IsNullOrWhiteSpace(shopKind))
		{
			return false;
		}
		string i = shopKind.Trim();
		if (!i.Equals("doctor", StringComparison.OrdinalIgnoreCase))
		{
			return i.Equals("general store", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool OwnsN(bool selfDrawOn, bool atCounter, bool selfOn, int rows, string shopKeyName)
	{
		if (!selfDrawOn)
		{
			return false;
		}
		if (!selfOn && (!atCounter || rows <= 0))
		{
			return false;
		}
		return ShopDraw.KeyMatches(shopKeyName, "N");
	}

	public static string SafeKey(string k)
	{
		string t = ArmNoDraw.SafeKey(k);
		if (t.Equals("K", StringComparison.OrdinalIgnoreCase) || t.Equals("L", StringComparison.OrdinalIgnoreCase))
		{
			return "N";
		}
		return t;
	}

	public static string OpenWhy(bool hookPresent, bool opened)
	{
		if (opened)
		{
			return null;
		}
		if (!hookPresent)
		{
			return "Wounds has no OpenShop hook yet (needs WoundsMod.v1.OpenShop Func<bool>, or WoundsMod.v1.Command \"openshop\")";
		}
		return "Wounds did not open the buy menu (not at a doctor / general store, or its offer is hidden)";
	}

	public static bool PendFresh(int now, int at, int pendMs)
	{
		if (at >= 0 && pendMs > 0 && now - at >= 0)
		{
			return now - at <= pendMs;
		}
		return false;
	}
}
