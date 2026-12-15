namespace OutfitMod;

internal static class ShopWhyOnce
{
	public static (string label, string why, bool info) Row(string cleanLabel, bool on, bool enabled)
	{
		if (!enabled || on)
		{
			return (label: cleanLabel, why: on ? null : ShopDraw.Why(cleanLabel, on: false), info: false);
		}
		(string, string, bool) sp = ItemWhy.Split(cleanLabel, on: false, enabled: true);
		if (sp.Item3)
		{
			return (label: cleanLabel, why: null, info: true);
		}
		return (label: sp.Item1, why: string.IsNullOrEmpty(sp.Item2) ? null : sp.Item2, info: false);
	}

	public static bool HideFoot(bool enabled, string tab, bool rowOn, bool rowInfo)
	{
		if (enabled && tab == "Shop" && !rowOn)
		{
			return !rowInfo;
		}
		return false;
	}
}
