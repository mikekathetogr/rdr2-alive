using System;
using System.Globalization;

namespace OutfitMod;

internal static class GroundCarry
{
	public static double Add(double carry, double delta, out int whole)
	{
		if (double.IsNaN(carry) || double.IsInfinity(carry))
		{
			carry = 0.0;
		}
		if (double.IsNaN(delta) || double.IsInfinity(delta))
		{
			delta = 0.0;
		}
		double c = carry + delta;
		whole = (int)Math.Truncate(c + ((c >= 0.0) ? 1E-09 : (-1E-09)));
		double rest = c - (double)whole;
		if (Math.Abs(rest) < 1E-09)
		{
			rest = 0.0;
		}
		return rest;
	}

	public static string Line(string district, int men, double gain, int sent, double carry)
	{
		return "TURFPOST " + district + ": " + men + " posted -> +" + gain.ToString("0.00", CultureInfo.InvariantCulture) + " (sent " + ((sent >= 0) ? "+" : "") + sent + " to Nemesis, carry " + carry.ToString("0.00", CultureInfo.InvariantCulture) + ")";
	}
}
