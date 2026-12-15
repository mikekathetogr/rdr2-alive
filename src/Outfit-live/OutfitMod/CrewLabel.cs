using System;

namespace OutfitMod;

internal static class CrewLabel
{
	public static bool Enabled = true;

	public static bool CrewTreated(string detail)
	{
		return detail?.StartsWith("npc", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	public static string OwnManNote(bool enabled, string detail, string name, int loyaltyAdd)
	{
		return ((enabled && CrewTreated(detail)) ? "A rider patched up " : "You patched up ") + name + ". Loyalty +" + loyaltyAdd + ".";
	}
}
