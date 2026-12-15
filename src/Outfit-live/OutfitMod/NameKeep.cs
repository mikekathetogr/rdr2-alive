using System;

namespace OutfitMod;

internal static class NameKeep
{
	public static bool Differs(string ours, string nemesis)
	{
		if (!string.IsNullOrWhiteSpace(ours) && !string.IsNullOrWhiteSpace(nemesis))
		{
			return !string.Equals(ours.Trim(), nemesis.Trim(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool Due(int now, int lastAt, int periodMs)
	{
		if (lastAt != 0)
		{
			return now - lastAt >= Math.Max(250, periodMs);
		}
		return true;
	}

	public static string Line(string ours, string nemesis, int ped)
	{
		return "NAMEKEEP " + ours + " (ped " + ped + "): Nemesis called him " + nemesis + " - name claimed again";
	}
}
