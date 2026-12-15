using System.Globalization;

namespace OutfitMod;

internal static class Vest
{
	public static bool SellsHere(string kind)
	{
		if (string.IsNullOrEmpty(kind))
		{
			return false;
		}
		string i = kind.Trim().ToLowerInvariant();
		if (!(i == "general store"))
		{
			return i == "gunsmith";
		}
		return true;
	}

	public static bool CanBuy(bool already, int cashCents, int costCents)
	{
		if (!already && costCents > 0)
		{
			return cashCents >= costCents;
		}
		return false;
	}

	public static string Block(bool sells, bool already, int cashCents, int costCents)
	{
		if (!sells)
		{
			return "not sold here";
		}
		if (already)
		{
			return "already wearing one";
		}
		if (costCents <= 0)
		{
			return "not for sale";
		}
		if (cashCents < costCents)
		{
			return "not enough cash";
		}
		return null;
	}

	public static string Label(string who, int costCents, string why)
	{
		string w = (string.IsNullOrEmpty(who) ? "a vest" : ("a vest for " + who));
		string p = " (" + Dollars(costCents) + ")";
		return "Buy " + w + p + (string.IsNullOrEmpty(why) ? "" : (" (" + why + ")"));
	}

	public static string Dollars(int cents)
	{
		if (cents % 100 == 0)
		{
			return cents / 100 + " dollars";
		}
		return ((double)cents / 100.0).ToString("0.00", CultureInfo.InvariantCulture) + " dollars";
	}

	public static float Mult(bool enabled, bool has, float vestMult)
	{
		if (!enabled || !has)
		{
			return 1f;
		}
		float i = vestMult;
		if (i < 0.05f)
		{
			i = 0.05f;
		}
		if (i > 1f)
		{
			i = 1f;
		}
		return i;
	}

	public static string Bought(string who, int costCents)
	{
		return (string.IsNullOrEmpty(who) ? "You put on a vest" : (who + " puts on a vest")) + " (" + Dollars(costCents) + "). It will only help once Wounds reads it.";
	}
}
