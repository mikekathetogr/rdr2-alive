using System;

namespace WoundsMod;

internal static class NameSync09981
{
	public static bool Enabled = true;

	public static int EveryMs = 700;

	public static string Pick(string outfit, string nemesis, string claimed)
	{
		if (!string.IsNullOrWhiteSpace(outfit))
		{
			return outfit.Trim();
		}
		if (!string.IsNullOrWhiteSpace(nemesis))
		{
			return nemesis.Trim();
		}
		if (!string.IsNullOrWhiteSpace(claimed))
		{
			return claimed.Trim();
		}
		return null;
	}

	public static bool ShouldReplace(bool enabled, string current, string shared)
	{
		if (enabled && !string.IsNullOrWhiteSpace(shared))
		{
			return !string.Equals(current ?? "", shared, StringComparison.Ordinal);
		}
		return false;
	}

	public static bool Due(int now, int nextAt)
	{
		return now - nextAt >= 0;
	}

	public static string Line(int ped, string was, string to)
	{
		return "[NAMESYNC] ped " + ped + " name '" + (string.IsNullOrEmpty(was) ? "-" : was) + "' -> '" + to + "' (Outfit / Nemesis table wins; prompt label and organic name follow it)";
	}
}
