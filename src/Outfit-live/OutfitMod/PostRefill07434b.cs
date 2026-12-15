using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

public static class PostRefill07434b
{
	public const string Switch = "[Posts] RefillVanished";

	public static bool Enabled = true;

	public const int MaxVanishes = 3;

	public const int WindowMin = 30;

	public const int HeldMax = 16;

	public static int SlotIndex(string slot, string prefix)
	{
		if (slot == null || prefix == null || !slot.StartsWith(prefix, StringComparison.Ordinal))
		{
			return -1;
		}
		if (!int.TryParse(slot.Substring(prefix.Length), NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) || i < 0)
		{
			return -1;
		}
		return i;
	}

	public static int FirstFreeSlot(ICollection<int> liveSlots, Predicate<int> isBlocked, int wanted)
	{
		for (int i = 0; i < wanted; i++)
		{
			if ((liveSlots == null || !liveSlots.Contains(i)) && (isBlocked == null || !isBlocked(i)))
			{
				return i;
			}
		}
		return -1;
	}

	public static bool AllowRefill(List<long> recent, long gm)
	{
		if (recent == null)
		{
			return true;
		}
		recent.RemoveAll((long t) => gm - t > 30 || t > gm);
		recent.Add(gm);
		return recent.Count <= 3;
	}

	public static string VanishLine(string name, string gang, string slot, string district, float distM, bool refill, int hours)
	{
		return "[POSTGONE] " + (name ?? "a posted man") + " (" + (gang ?? "?") + ") slot " + (slot ?? "?") + " in " + (district ?? "?") + ": ped no longer exists, not dead, not far (" + distM.ToString("0", CultureInfo.InvariantCulture) + " m from you) - " + (refill ? "his slot refills at once" : ("vanished too often (" + 3 + "+ in " + 30 + " game min) - slot blocked " + hours + " h as before"));
	}

	public static string HeldLine(string name, string gang, string slot, string what)
	{
		return "[POSTGONE] " + (name ?? "a posted man") + " (" + (gang ?? "?") + ") slot " + (slot ?? "?") + ": " + what;
	}

	public static string CfgLine()
	{
		return "[POSTGONE] cfg [Posts] RefillVanished=" + Enabled + " (false = 0.7.432: silent MarkGone by list index, 12 h block)";
	}
}
