namespace WoundsMod;

internal static class PlayerHitLog
{
	public static bool On = true;

	public static int MinGapMs = 400;

	public static string Line(int before, int after, bool woundsHit)
	{
		return "[PLAYERHP] -" + (before - after) + " hp (" + before + " -> " + after + ")" + (woundsHit ? " - Wounds took it as a hit" : " - not a Wounds hit yet (classified below or dropped by a guard)");
	}

	public static string Who(string attacker, string weapon, string kind, int dmg)
	{
		return "[PLAYERHP] by " + (string.IsNullOrEmpty(attacker) ? "nobody seen" : attacker) + ", weapon " + (string.IsNullOrEmpty(weapon) ? "none" : weapon) + ", kind " + kind + ", " + dmg + " hp";
	}

	public static bool Due(int now, int lastAt, int gap)
	{
		if (now - lastAt < gap)
		{
			return now < lastAt;
		}
		return true;
	}
}
