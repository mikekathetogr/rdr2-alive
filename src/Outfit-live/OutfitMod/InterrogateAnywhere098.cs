namespace OutfitMod;

public static class InterrogateAnywhere098
{
	public const string Switch = "[Captive] InterrogateAnywhere";

	public static bool Enabled = true;

	public static bool IsLooseKind(string kind)
	{
		if (!(kind == "sit"))
		{
			return kind == "follow";
		}
		return true;
	}

	public static bool OfferPrompt(bool enabled, bool outfitHeld, string kind, bool groundBody)
	{
		if (enabled && outfitHeld && IsLooseKind(kind))
		{
			return !groundBody;
		}
		return false;
	}

	public static bool MenuClosesOnLoose(bool enabled, bool loose)
	{
		if (loose)
		{
			return !enabled;
		}
		return false;
	}

	public static bool OfferFollowSitRows(bool enabled, bool loose)
	{
		return enabled && loose;
	}

	public static bool HideLetOut(bool enabled, bool loose)
	{
		return enabled && loose;
	}

	public static string ReleaseRowLabel(bool enabled, bool loose)
	{
		if (!(enabled && loose))
		{
			return null;
		}
		return "Release";
	}

	public static bool StaysHeldLoose(bool enabled, bool keepIrons)
	{
		return keepIrons || enabled;
	}

	public static string CfgLine()
	{
		return "[Captive] InterrogateAnywhere=" + (Enabled ? "true" : "false") + " (false = 0.7.436: no Interrogate on a loose / shackled captive)";
	}
}
