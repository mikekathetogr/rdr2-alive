using System;

namespace OutfitMod;

internal static class CrewFlee
{
	public static int Chance(int hpPct, int enemies, int friends, int fallenThisFight, string temper, int loyalty, bool youClose)
	{
		int c = 0;
		if (hpPct < 25)
		{
			c += 35;
		}
		else if (hpPct < 45)
		{
			c += 15;
		}
		if (friends < 1)
		{
			friends = 1;
		}
		if (enemies >= friends * 3)
		{
			c += 30;
		}
		else if (enemies >= friends * 2)
		{
			c += 15;
		}
		if (fallenThisFight >= 2)
		{
			c += 15;
		}
		if (c == 0)
		{
			return 0;
		}
		switch (temper)
		{
		case "coward":
			c += 20;
			break;
		case "drifter":
		case "greedy":
			c += 5;
			break;
		case "loyal":
			c -= 15;
			break;
		case "proud":
		case "hothead":
			c -= 10;
			break;
		}
		if (loyalty < 30)
		{
			c += 10;
		}
		else if (loyalty >= 80)
		{
			c -= 15;
		}
		if (youClose)
		{
			c -= ((hpPct < 25) ? 5 : 20);
		}
		return Math.Max(0, Math.Min(60, c));
	}

	public static bool Roll(int chance, int rnd0to99)
	{
		if (chance > 0)
		{
			return rnd0to99 < chance;
		}
		return false;
	}

	public static string Say(string name)
	{
		return name + " breaks and runs!";
	}

	public static string Back(string name)
	{
		return name + " comes back, shamefaced.";
	}
}
