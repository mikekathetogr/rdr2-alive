namespace OutfitMod;

internal static class OutfitMenuNav
{
	public static readonly string[] Sections = new string[4] { "Districts", "Leads", "Reports", "Ledger" };

	public static int PanelTabFor(int section, int panelTabs)
	{
		if (section < 0 || section >= Sections.Length)
		{
			return 0;
		}
		return MenuTabs0869.PanelTab(Sections[section]);
	}

	public static MenuCmd Route(string key, bool inSub)
	{
		key = MenuKeyName.Norm(key);
		switch (key)
		{
		case "Up":
			return MenuCmd.Up;
		case "Down":
			return MenuCmd.Down;
		case "Enter":
			return MenuCmd.Pick;
		case "Back":
		case "Escape":
			return MenuCmd.Back;
		case "Left":
			if (!inSub)
			{
				return MenuCmd.TabPrev;
			}
			return MenuCmd.Back;
		case "Right":
			if (!inSub)
			{
				return MenuCmd.TabNext;
			}
			return MenuCmd.Pick;
		case "Q":
			return MenuCmd.Swallow;
		default:
			if (MenuKeys.DigitOf(key) <= 0)
			{
				return MenuCmd.NotMine;
			}
			return MenuCmd.Digit;
		}
	}
}
