using System;
using System.Globalization;

namespace OutfitMod;

internal static class TownPrices
{
	public static double Mult(double econ, double low, double high)
	{
		double v = TownEcon.Of(econ);
		low = Math.Max(0.1, Math.Min(1.0, low));
		high = Math.Max(1.0, Math.Min(5.0, high));
		if (!(v <= 50.0))
		{
			return 1.0 + (high - 1.0) * ((v - 50.0) / 50.0);
		}
		return low + (1.0 - low) * (v / 50.0);
	}

	public static int Apply(int amount, double mult)
	{
		if (amount > 0)
		{
			return Math.Max(1, (int)Math.Round((double)amount * mult));
		}
		return amount;
	}

	public static string X(double mult)
	{
		return "x" + mult.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static string Line(string town, double econ, double pMult, double iMult)
	{
		return (string.IsNullOrEmpty(town) ? "Town" : town) + " " + TownEcon.Word(econ) + ": buy " + X(pMult) + ", earn " + X(iMult);
	}
}
