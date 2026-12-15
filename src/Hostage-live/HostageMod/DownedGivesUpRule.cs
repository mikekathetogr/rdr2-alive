namespace HostageMod;

public static class DownedGivesUpRule
{
	public static bool Enabled = true;

	public static bool Applies(bool enabled, bool cantStand, bool armed, int mine, int his)
	{
		if (enabled && cantStand && armed)
		{
			return mine > his;
		}
		return false;
	}

	public static string Line(int ped, int mine, int his)
	{
		return "[DOWNEDGIVESUP] ped=" + ped + " can't stand, armed, outnumbered " + his + " v " + mine + ": he drops his gun and gives up (adrenaline and fear do not matter)";
	}
}
