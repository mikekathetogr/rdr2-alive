namespace OutfitMod;

internal static class ArmedSpare95
{
	public static bool Enabled = true;

	public static int ConfirmMs = 800;

	public static bool Armed(bool enabled, bool exists, bool dead, bool tied, bool crew, bool armedNow, int armedSince, int now)
	{
		if (enabled && exists && !dead && !tied && !crew && armedNow && armedSince != 0)
		{
			return now - armedSince >= ConfirmMs;
		}
		return false;
	}

	public static bool Hostile(int relToMike, bool combatWithMike)
	{
		return relToMike >= 4 || combatWithMike;
	}

	public static string Line(int ped, string where)
	{
		return "[ARMEDSPARE] ped " + ped + " holds a weapon again - NOT spared (" + where + "): crew may engage him; an empty-handed surrendered man is still never shot";
	}
}
