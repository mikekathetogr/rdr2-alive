namespace WoundsMod;

internal static class DeadNameCore
{
	public static bool Enabled = true;

	// 0.9.9.123 OWNERSHIP.md: Nemesis owns names - ask it first. Kill switch Wounds.ini [DeadName] NemesisFirst=false.
	public static bool NemesisFirst = true;

	public static string Pick(bool enabled, bool dead, string outfit, string nemesis, string claimed, string wounds, out string source)
	{
		source = "";
		if (NemesisFirst && !string.IsNullOrWhiteSpace(nemesis))
		{
			source = "Nemesis";
			return nemesis.Trim();
		}
		if (!string.IsNullOrWhiteSpace(outfit))
		{
			source = "Outfit";
			return outfit.Trim();
		}
		if (!string.IsNullOrWhiteSpace(nemesis))
		{
			source = "Nemesis";
			return nemesis.Trim();
		}
		if (!string.IsNullOrWhiteSpace(claimed))
		{
			source = "Outfit-claimed";
			return claimed.Trim();
		}
		if (enabled && dead && !string.IsNullOrWhiteSpace(wounds))
		{
			source = "Wounds";
			return wounds.Trim();
		}
		return null;
	}

	public static string Line(int ped, string name, string source)
	{
		if (name != null)
		{
			return "[DEADNAME] ped " + ped + " header name '" + name + "' from " + source + ((source == "Wounds") ? " (Outfit / Nemesis gave none)" : "");
		}
		return "[DEADNAME] ped " + ped + ": no name anywhere (Outfit, Nemesis, claimed, Wounds) - header unchanged";
	}
}
