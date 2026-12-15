namespace OutfitMod;

internal static class ArmChest07425
{
	public static bool Enabled = true;

	public static string Line(string name, string gunPretty)
	{
		return FirstName(name) + " takes the " + (gunPretty ?? "gun") + " from the camp chest.";
	}

	public static string FirstName(string n)
	{
		if (string.IsNullOrWhiteSpace(n))
		{
			return "Your man";
		}
		n = n.Trim();
		int i = n.IndexOf(' ');
		if (i <= 0)
		{
			return n;
		}
		return n.Substring(0, i);
	}

	public static bool Toast(bool tookFromChest)
	{
		return !tookFromChest;
	}

	public static string CfgLine()
	{
		return "[ARMCHEST] cfg [Crew] ArmFromChest=" + Enabled + " (false = 0.7.424: a man with no gun only gets the No gun note)";
	}
}
