namespace OutfitMod;

internal static class ParleyLeadHint
{
	public const string Intel = "Check F2 > Intel";

	public const string Rumors = "Check Rumors (F2)";

	public static string Text(bool intelTab)
	{
		if (!intelTab)
		{
			return "Check Rumors (F2)";
		}
		return "Check F2 > Intel";
	}

	public static string Line(string who, string gang, string target, int price, bool intelTab)
	{
		return (who ?? "A man") + " of the " + gang + " sold you a lead on " + target + " ($" + price + "). " + Text(intelTab) + " - he may have lied.";
	}
}
