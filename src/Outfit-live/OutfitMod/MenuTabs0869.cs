namespace OutfitMod;

internal static class MenuTabs0869
{
	public static readonly string[] Sections = new string[4] { "Districts", "Leads", "Reports", "Ledger" };

	public static int PanelTab(string section)
	{
		return section switch
		{
			"Districts" => 1, 
			"Leads" => 2, 
			"Reports" => 3, 
			"Ledger" => 4, 
			_ => 0, 
		};
	}

	public static bool IsHeading(float s, int r, int g, int b)
	{
		if (s >= 0.3f && r == 235 && g == 220)
		{
			return b == 190;
		}
		return false;
	}
}
