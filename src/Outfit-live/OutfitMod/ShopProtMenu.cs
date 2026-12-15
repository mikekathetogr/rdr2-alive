using System.Collections.Generic;

namespace OutfitMod;

internal static class ShopProtMenu
{
	public static string Why(bool turfOnline, bool already, bool cooling)
	{
		if (turfOnline)
		{
			if (!already)
			{
				if (!cooling)
				{
					return "";
				}
				return " (try again tomorrow)";
			}
			return " (already pays)";
		}
		return " (territory offline)";
	}

	public static bool CanDeal(bool turfOnline, bool hasShop, bool already, bool cooling)
	{
		if (turfOnline && hasShop && !already)
		{
			return !cooling;
		}
		return false;
	}

	public static string CollectLabel(bool owned, bool done)
	{
		return (owned ? "Collect dues" : "Shake down the store") + (done ? " (done today)" : "");
	}

	public static string OfferLabel(string why)
	{
		return "Offer protection" + why;
	}

	public static string ThreatenLabel(string why)
	{
		return "Threaten him into paying" + why;
	}

	public static List<string> CoreLabels(bool owned, bool done, bool turfOnline, bool hasShop, bool already, bool cooling)
	{
		string why = Why(turfOnline, already, cooling);
		return new List<string>
		{
			CollectLabel(owned, done),
			OfferLabel(why),
			ThreatenLabel(why)
		};
	}
}
