namespace OutfitMod;

internal static class PanelNav
{
	public static readonly string[] Tabs = new string[5] { "Gang", "Turf", "Leads", "Reports", "Ledger" };

	public static int Clamp(int tab)
	{
		int i = Tabs.Length;
		if (i <= 0)
		{
			return 0;
		}
		int t = tab % i;
		if (t >= 0)
		{
			return t;
		}
		return t + i;
	}

	public static int Next(int tab)
	{
		return Clamp(tab + 1);
	}

	public static int Prev(int tab)
	{
		return Clamp(tab - 1);
	}

	public static string Name(int tab)
	{
		return Tabs[Clamp(tab)];
	}

	public static string Header(int tab)
	{
		return Name(tab) + " (" + (Clamp(tab) + 1) + "/" + Tabs.Length + ")";
	}
}
