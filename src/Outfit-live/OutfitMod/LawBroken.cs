namespace OutfitMod;

internal static class LawBroken
{
	public static bool On = true;

	public static string Tag(long brokenUntil, long gm)
	{
		if (brokenUntil <= gm)
		{
			return null;
		}
		return "law broken (" + LawPower.Left(brokenUntil - gm) + ")";
	}

	public static string Reason(string district, string town, string why, long brokenUntil, long gm)
	{
		if (brokenUntil <= gm)
		{
			return null;
		}
		string where = ((string.IsNullOrEmpty(town) || town == district) ? district : (district + " (" + town + ")"));
		return "law power BROKEN in " + where + ": " + (string.IsNullOrEmpty(why) ? "you crossed the law there" : why) + " - off for " + LawPower.Left(brokenUntil - gm) + " more";
	}

	public static string BoostRefused(string district, string town, string why, long brokenUntil, long gm)
	{
		return "Test law boost not set: " + Reason(district, town, why, brokenUntil, gm) + ". The boost works again once that runs out.";
	}
}
