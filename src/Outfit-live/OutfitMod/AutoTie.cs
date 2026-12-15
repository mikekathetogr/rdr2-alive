namespace OutfitMod;

public static class AutoTie
{
	public const int QuietMs = 6000;

	public const int WindowMs = 180000;

	public const int RetryMs = 4000;

	public static string Verdict(bool enabled, bool fightOn, bool mission, bool dead, bool doneThisFight, bool runsActive, int sinceCombatMs, int quietMs, int windowMs)
	{
		if (!enabled)
		{
			return "off";
		}
		if (fightOn)
		{
			return "fighting";
		}
		if (mission)
		{
			return "mission";
		}
		if (dead)
		{
			return "you are down";
		}
		if (doneThisFight)
		{
			return "done";
		}
		if (sinceCombatMs < 0)
		{
			return "no fight";
		}
		if (sinceCombatMs < quietMs)
		{
			return "wait";
		}
		if (sinceCombatMs > windowMs)
		{
			return "too late";
		}
		if (runsActive)
		{
			return "tying";
		}
		return null;
	}

	public static string StartLog(int quietS)
	{
		return "[AUTOTIE] fight over (" + quietS + " s quiet): riders tie every surrendered / downed man nearby (any row 9 mode, nobody hurt)";
	}

	public static string NoneLog(string why)
	{
		return "[AUTOTIE] fight over, nobody to tie yet (" + why + ") - checking again";
	}
}
