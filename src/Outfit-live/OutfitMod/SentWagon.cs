using System;

namespace OutfitMod;

internal static class SentWagon
{
	public static long TravelMin(double km, WagonCfg c)
	{
		return (long)Math.Max(c.MinMinutes, Math.Round(km * c.MinPerKm));
	}

	public static int Payout(int cargo, double km, WagonCfg c)
	{
		return (int)Math.Round((double)cargo * (c.ProfitMult + c.ProfitPerKm * Math.Max(0.0, km)));
	}

	public static int RaidChance(int escort, int onSightGangs, WagonCfg c)
	{
		return Math.Max(c.RaidMin, Math.Min(c.RaidMax, c.RaidBase - c.RaidPerEscort * Math.Max(0, Math.Min(c.EscortMax, escort)) + c.RaidOnSight * Math.Max(0, onSightGangs)));
	}

	public static bool Raid(int chance, int roll)
	{
		if (roll >= 0)
		{
			return roll < chance;
		}
		return false;
	}

	public static string Why(bool atCamp, bool busy, int purse, long cooldownLeftMin, WagonCfg c)
	{
		if (!atCamp)
		{
			return "only from your camp";
		}
		if (busy)
		{
			return "your wagon is still on the road";
		}
		if (cooldownLeftMin > 0)
		{
			return "the next wagon is ready in ~" + Math.Max(1L, (cooldownLeftMin + 59) / 60) + "h";
		}
		if (purse < c.CargoDollars)
		{
			return "goods cost $" + c.CargoDollars + ", the Purse has $" + purse;
		}
		return null;
	}

	public static string Label(string to, double km, int escort, WagonCfg c, int onSight)
	{
		return "Send a wagon to " + to + " ($" + c.CargoDollars + " goods -> ~$" + Payout(c.CargoDollars, km, c) + ", ~" + Math.Max(1L, (TravelMin(km, c) + 59) / 60) + "h, " + escort + " escort, raid " + RaidChance(escort, onSight, c) + "%)";
	}
}
