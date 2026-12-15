namespace OutfitMod;

internal static class LawTie
{
	public static bool Enabled = true;

	public const string Tag = "[LAWTIE]";

	public static bool HealAsCaptive(bool enabled, bool lawman, bool downed, bool hostile)
	{
		if (enabled && lawman && downed)
		{
			return !hostile;
		}
		return false;
	}

	public static bool TieInFight(bool enabled, bool lawman, bool down)
	{
		return enabled && lawman && down;
	}

	public static string HealLine(int ped)
	{
		return "[LAWTIE] ped " + ped + " is a downed lawman, not fighting: Heal wounded treats him like a captive (Wounds API only, nothing written to him)";
	}

	public static string TieLine(int ped)
	{
		return "[LAWTIE] ped " + ped + " is a downed lawman: tie them all up may take him (vanilla hogtie, no heat / bounty change from Outfit)";
	}
}
