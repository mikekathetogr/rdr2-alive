using System;

namespace HostageMod;

internal static class Names0134
{
	public static bool RealNames = true;

	public static string Pick(bool on, string nemesis, string outfit, string label)
	{
		if (!on)
		{
			return label;
		}
		if (Good(nemesis))
		{
			return nemesis.Trim();
		}
		if (Good(outfit))
		{
			return outfit.Trim();
		}
		return label;
	}

	public static bool Good(string n)
	{
		if (!string.IsNullOrWhiteSpace(n) && !n.Trim().Equals("Stranger", StringComparison.OrdinalIgnoreCase))
		{
			return !n.Trim().StartsWith("Hostage ", StringComparison.Ordinal);
		}
		return false;
	}
}
