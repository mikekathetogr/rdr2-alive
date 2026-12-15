using System;

namespace OutfitMod;

internal static class CrewSurrender
{
	public enum Outcome
	{
		Wait,
		Saved,
		Taken,
		Dead
	}

	public static bool Cornered(int hpPct, int enemies, int friends, float youM, bool youDown, float youFarM)
	{
		if (hpPct < 30 && enemies >= Math.Max(1, friends) * 2 && enemies >= 3)
		{
			if (!youDown)
			{
				return youM > youFarM;
			}
			return true;
		}
		return false;
	}

	public static int Chance(string temper, int loyalty)
	{
		int c = 35;
		switch (temper)
		{
		case "coward":
			c += 25;
			break;
		case "greedy":
		case "drifter":
			c += 10;
			break;
		case "proud":
		case "hothead":
			c -= 20;
			break;
		case "loyal":
			c -= 5;
			break;
		}
		if (loyalty < 30)
		{
			c += 10;
		}
		return Math.Max(5, Math.Min(70, c));
	}

	public static Outcome Resolve(bool alive, bool down, float youM, float saveM, int now, int until, int enemiesNear)
	{
		if (!alive || down)
		{
			return Outcome.Dead;
		}
		if (youM <= saveM)
		{
			return Outcome.Saved;
		}
		if (now < until)
		{
			return Outcome.Wait;
		}
		if (enemiesNear <= 0)
		{
			return Outcome.Saved;
		}
		return Outcome.Taken;
	}

	public static string SayUp(string name)
	{
		return name + " throws his hands up - get to him!";
	}

	public static string SayTaken(string name, string gang)
	{
		return name + " was taken by " + gang + ". Rescue him (see the map).";
	}
}
