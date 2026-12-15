using System;

namespace WoundsMod;

internal static class HHint
{
	public const int LingerMs = 600;

	public static bool DeadTag;

	public static string HideWhy(bool enabled, int ped, float dist, float range, bool helpless, bool menuOpen, bool busy, bool shopMenu, bool vanillaUi, bool onFoot)
	{
		if (!enabled)
		{
			return "off ([HCheck] HintEnabled=false)";
		}
		if (ped == 0)
		{
			return "nobody to check";
		}
		if (dist > range)
		{
			return "too far (" + dist.ToString("0.0") + " m)";
		}
		if (!helpless)
		{
			return "standing man (vanilla talk keeps H)";
		}
		if (menuOpen)
		{
			return "a Wounds menu is open";
		}
		if (busy)
		{
			return "treating";
		}
		if (shopMenu)
		{
			return "shop menu open";
		}
		if (vanillaUi)
		{
			return "vanilla menu / catalogue / scene";
		}
		if (!onFoot)
		{
			return "not on foot";
		}
		return null;
	}

	public static bool Linger(int lastShownPed, int lastShownAt, int now, string why)
	{
		if (lastShownPed == 0 || why == null)
		{
			return false;
		}
		if ((why == "nobody to check" || why.StartsWith("too far", StringComparison.Ordinal)) && now >= lastShownAt)
		{
			return now - lastShownAt < 600;
		}
		return false;
	}

	public static string Text(bool dead, string name)
	{
		string text = (string.IsNullOrEmpty(name) ? "" : ("  -  " + name));
		return "[Hold H]  " + (dead ? ("Check wounds" + text + (DeadTag ? " (dead)" : "")) : ("Check & treat" + text));
	}
}
