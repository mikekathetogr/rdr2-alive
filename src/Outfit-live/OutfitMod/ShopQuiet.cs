using System.Globalization;

namespace OutfitMod;

internal static class ShopQuiet
{
	public static string HintOffWhy(bool enabled, bool pauseActive, bool playerControlOn)
	{
		if (enabled)
		{
			if (!pauseActive)
			{
				if (playerControlOn)
				{
					return null;
				}
				return "the game has your controls (shop / scene open)";
			}
			return "a vanilla menu is open";
		}
		return null;
	}

	public static bool NoDisable(bool enabled, bool atCounter)
	{
		return enabled && atCounter;
	}

	public static bool NoPersonCircles(bool enabled, bool modelIsShopkeeper, bool isOurMan, bool isHeldByUs)
	{
		if (enabled && modelIsShopkeeper && !isOurMan)
		{
			return !isHeldByUs;
		}
		return false;
	}

	public static string ClerkState(bool exists, bool dead, bool hogtied, bool ragdoll, bool ours)
	{
		if (exists)
		{
			if (!dead)
			{
				if (!ours)
				{
					if (!hogtied)
					{
						if (!ragdoll)
						{
							return "alive";
						}
						return "down";
					}
					return "tied";
				}
				return "one of your men";
			}
			return "DEAD";
		}
		return "gone";
	}

	public static string Line(string shop, int ped, uint model, string clerk, float dist, int nativeVisible, bool nativeDisabled, bool pause, bool control, string verdict)
	{
		return "[SHOPCHK] " + shop + " clerk ped=" + ped + " model=0x" + model.ToString("X8") + " " + clerk + " d=" + dist.ToString("0.0", CultureInfo.InvariantCulture) + "m | Outfit native circles visible=" + nativeVisible + " control-disabled=" + nativeDisabled + " | pauseMenu=" + pause + " playerControl=" + control + " | " + verdict;
	}

	public static string Verdict(string clerk, bool outfitTouching)
	{
		switch (clerk)
		{
		default:
			if (!outfitTouching)
			{
				return "Outfit is off the counter; a blank catalogue now is the game's";
			}
			return "Outfit is touching the counter (should be false in 0.7.144)";
		case "gone":
			return "no clerk ped";
		case "tied":
		case "down":
			return "clerk is " + clerk + ": the vanilla shop will not serve until he is up";
		case "DEAD":
			return "clerk is dead: the vanilla shop will not open until a new clerk is in (game day)";
		}
	}
}
