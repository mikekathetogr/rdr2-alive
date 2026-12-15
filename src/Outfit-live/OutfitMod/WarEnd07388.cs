namespace OutfitMod;

public static class WarEnd07388
{
	public enum Seen
	{
		Alive,
		Dead,
		Held,
		Vanished
	}

	public static bool Enabled = true;

	public static bool DeathLoses = true;

	public static bool VanishNoWin = true;

	public static Seen Next(Seen prev, bool exists, bool dead, bool held)
	{
		if (prev == Seen.Dead || prev == Seen.Held || prev == Seen.Vanished)
		{
			if (!(prev == Seen.Held && exists && dead))
			{
				return prev;
			}
			return Seen.Dead;
		}
		if (!exists)
		{
			return Seen.Vanished;
		}
		if (dead)
		{
			return Seen.Dead;
		}
		if (held)
		{
			return Seen.Held;
		}
		return Seen.Alive;
	}

	public static string Judge(bool vanishRule, int dead, int held, int vanished)
	{
		if (!vanishRule)
		{
			return "won";
		}
		int beaten = dead + held;
		if (beaten == 0)
		{
			return "nowin";
		}
		if (beaten < vanished)
		{
			return "nowin";
		}
		return "won";
	}

	public static bool EndOnDeath(bool enabled, bool deathRule, bool playerDead)
	{
		return enabled && deathRule && playerDead;
	}

	public static string CfgLine()
	{
		return "[WAREND] cfg WarEndRules=" + Enabled + " WarDeathLoses=" + DeathLoses + " WarVanishNoWin=" + VanishNoWin + (Enabled ? "" : " (= 0.7.386)");
	}
}
