using System;

namespace OutfitMod;

internal static class OneName
{
	public static string Pick(bool on, string townName, string nemesisName)
	{
		if (!on || string.IsNullOrWhiteSpace(townName))
		{
			if (!string.IsNullOrWhiteSpace(nemesisName))
			{
				return nemesisName;
			}
			return townName;
		}
		return townName;
	}

	public static string Remap(string current, string townName, bool townDead, bool nameTakenByOther)
	{
		if (string.IsNullOrWhiteSpace(townName) || townDead || nameTakenByOther)
		{
			return null;
		}
		if (string.Equals(current, townName, StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return townName;
	}
}
