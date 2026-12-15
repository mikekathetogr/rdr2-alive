using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class ArmNoDraw
{
	public static readonly string[] Forbidden = new string[26]
	{
		"F4", "F6", "W", "A", "S", "D", "E", "F", "G", "H",
		"Q", "R", "C", "X", "Z", "B", "Space", "Tab", "Escape", "Return",
		"Enter", "ShiftKey", "ControlKey", "Menu", "LShiftKey", "LControlKey"
	};

	public static string CarriedWhy(bool hisBodyHere, bool near)
	{
		if (hisBodyHere)
		{
			if (near)
			{
				return null;
			}
			return "walk up to him";
		}
		return "he is not here";
	}

	public static string ChestWhy(bool chestHasIt)
	{
		if (!chestHasIt)
		{
			return "the chest is empty";
		}
		return null;
	}

	public static bool ShowHint(bool enabled, bool onFoot, bool menuOpen, bool dead, float dist, float maxM, int carriedGuns)
	{
		if (enabled && onFoot && !menuOpen && !dead && dist >= 0f && dist <= maxM)
		{
			return carriedGuns > 0;
		}
		return false;
	}

	public static string PickGun(IList<string> carried, string held)
	{
		if (carried == null || carried.Count == 0)
		{
			return null;
		}
		if (held != null && carried.Contains(held))
		{
			return held;
		}
		return carried[0];
	}

	public static string HintText(string key, string name, string gunPretty)
	{
		return "[" + key + "] Hand " + (string.IsNullOrEmpty(name) ? "him" : name) + " your " + (string.IsNullOrEmpty(gunPretty) ? "gun" : gunPretty);
	}

	public static string CarriedLabel(string pretty, string where)
	{
		return "Arm him: your " + pretty + (string.IsNullOrEmpty(where) ? "" : (" (" + where + ")"));
	}

	public static string ChestLabel(string pretty)
	{
		return "Arm him: " + pretty + " from the chest";
	}

	public static string SafeKey(string k)
	{
		if (!string.IsNullOrWhiteSpace(k) && !Forbidden.Contains(k.Trim(), StringComparer.OrdinalIgnoreCase))
		{
			return k.Trim().ToUpperInvariant();
		}
		return "N";
	}
}
