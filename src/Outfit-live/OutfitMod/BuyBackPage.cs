namespace OutfitMod;

internal static class BuyBackPage
{
	public static bool Shows(bool enabled, string state)
	{
		if (enabled)
		{
			return state == "held";
		}
		return false;
	}

	public static (bool on, string why) Can(int cashCents, int cost)
	{
		if (cashCents < cost * 100)
		{
			return (on: false, why: "you have $" + cashCents / 100 + " of $" + cost);
		}
		return (on: true, why: null);
	}

	public static string Label(bool armed, string name, int cost, string gang)
	{
		if (!armed)
		{
			return "Buy him back ($" + cost + ")";
		}
		return "Press Enter again: pay $" + cost + " to the " + gang + " for " + name;
	}

	public static bool Armed(int armedAt, int now, int windowMs)
	{
		if (armedAt != 0 && now - armedAt >= 0)
		{
			return now - armedAt < windowMs;
		}
		return false;
	}
}
