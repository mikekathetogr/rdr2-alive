namespace OutfitMod;

internal static class MenuOwnerRules
{
	public static MenuOwner Resolve(bool campOpen, bool captiveOpen, bool f2Open)
	{
		if (!campOpen)
		{
			if (!captiveOpen)
			{
				if (!f2Open)
				{
					return MenuOwner.None;
				}
				return MenuOwner.Outfit;
			}
			return MenuOwner.Captive;
		}
		return MenuOwner.Camp;
	}

	public static string Name(MenuOwner o)
	{
		return o switch
		{
			MenuOwner.Captive => "Captive", 
			MenuOwner.Outfit => "Outfit(F2)", 
			MenuOwner.Camp => "Camp", 
			_ => "None", 
		};
	}

	public static bool CanOpenCamp(MenuOwner cur, out string why)
	{
		why = ((cur == MenuOwner.None) ? null : (Name(cur) + " has the keys"));
		return cur == MenuOwner.None;
	}

	public static CampScope Scope(bool atCampOrHideout, bool nearCampfire)
	{
		if (!atCampOrHideout)
		{
			if (!nearCampfire)
			{
				return CampScope.None;
			}
			return CampScope.Hideout;
		}
		return CampScope.Full;
	}

	public static string[] TabNames(CampScope s)
	{
		return s switch
		{
			CampScope.Hideout => new string[1] { "Hideout" }, 
			CampScope.Full => new string[6] { "Crew", "Purse", "Supplies", "Captives", "Jobs", "Hideout" }, 
			_ => new string[0], 
		};
	}
}
