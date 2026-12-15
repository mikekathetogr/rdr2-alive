using System;

namespace OutfitMod;

internal static class DoubleCupLogic
{
	public static readonly string[] ForbiddenKeys = new string[41]
	{
		"F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11",
		"Tab", "N", "K", "L", "Q", "E", "F", "G", "H", "R",
		"I", "T", "X", "Y", "Insert", "End", "Space", "Enter", "Return", "Escape",
		"W", "A", "S", "D", "C", "Z", "B", "M", "P", "U",
		"O"
	};

	public static bool KeyAllowed(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return false;
		}
		if (name.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string[] forbiddenKeys = ForbiddenKeys;
		foreach (string f in forbiddenKeys)
		{
			if (name.Trim().Equals(f, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		return true;
	}

	public static void StackOffset(float x, float y, float z, float dx, float dy, float dz, out float ox, out float oy, out float oz)
	{
		ox = x + dx;
		oy = y + dy;
		oz = z + dz;
	}

	public static string ModelOrFallback(string model, string fallback1, string fallback2)
	{
		if (!string.IsNullOrWhiteSpace(model))
		{
			return model.Trim();
		}
		if (!string.IsNullOrWhiteSpace(fallback1))
		{
			return fallback1.Trim();
		}
		if (!string.IsNullOrWhiteSpace(fallback2))
		{
			return fallback2.Trim();
		}
		return "p_cup01x";
	}

	public static int StackCount(int n)
	{
		if (n >= 1)
		{
			if (n <= 2)
			{
				return n;
			}
			return 2;
		}
		return 1;
	}

	public static string HideWhy(bool enabled, bool wanted, bool dead, bool down, bool weapon, bool swim, bool carry, bool faded, bool noControl, bool ragdoll, bool loading)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!wanted)
		{
			return "toggled off";
		}
		if (loading)
		{
			return "loading";
		}
		if (dead)
		{
			return "dead";
		}
		if (down)
		{
			return "downed";
		}
		if (ragdoll)
		{
			return "ragdoll";
		}
		if (weapon)
		{
			return "weapon";
		}
		if (swim)
		{
			return "swimming";
		}
		if (carry)
		{
			return "carrying";
		}
		if (faded)
		{
			return "fade";
		}
		if (noControl)
		{
			return "cutscene";
		}
		return null;
	}
}
