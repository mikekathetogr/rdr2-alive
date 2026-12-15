using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class CompactMenu
{
	public const float LeftX = 0.012f;

	public const float TopY = 0.03f;

	public static float[] Place(bool topLeft, float cfgX, float cfgY, float cfgW, float compactW)
	{
		if (topLeft)
		{
			return new float[3] { 0.012f, 0.03f, compactW };
		}
		return new float[3] { cfgX, cfgY, cfgW };
	}

	public static MenuCmd CampRoute(string key, bool inSub, bool nonBlocking)
	{
		key = MenuKeyName.Norm(key);
		if (!nonBlocking)
		{
			return MenuKeys.Route(MenuOwner.Camp, key, inSub);
		}
		switch (key)
		{
		case "F2":
		case "F3":
			return MenuCmd.CloseAndPass;
		case "Up":
			return MenuCmd.Up;
		case "Down":
			return MenuCmd.Down;
		case "Enter":
			return MenuCmd.Pick;
		case "Back":
		case "Escape":
			return MenuCmd.Back;
		case "Left":
			if (!inSub)
			{
				return MenuCmd.TabPrev;
			}
			return MenuCmd.Back;
		case "Right":
			if (!inSub)
			{
				return MenuCmd.TabNext;
			}
			return MenuCmd.Pick;
		case "Q":
			return MenuCmd.Swallow;
		default:
			if (MenuKeys.DigitOf(key) <= 0)
			{
				return MenuCmd.NotMine;
			}
			return MenuCmd.Digit;
		}
	}

	public static int Chars(float colW, float scale)
	{
		return Math.Max(6, (int)(colW / (0.0225f * Math.Max(0.1f, scale))));
	}

	public static string Fit(string s, int n)
	{
		if (string.IsNullOrEmpty(s) || s.Length <= n)
		{
			return s;
		}
		if (n <= 3)
		{
			return s.Substring(0, Math.Max(0, n));
		}
		return s.Substring(0, n - 3).TrimEnd() + "...";
	}

	public static string[] Cells(MenuItem r, int labelChars, int rightChars)
	{
		if (r != null)
		{
			string lab = r.Label + ((r.Sub != null) ? " >" : "");
			string right = (r.On ? r.Detail : (string.IsNullOrEmpty(r.Why) ? null : ("(" + r.Why + ")")));
			return new string[2]
			{
				Fit(lab, labelChars),
				string.IsNullOrEmpty(right) ? null : Fit(right, rightChars)
			};
		}
		return new string[2] { "", null };
	}

	public static string Foot(MenuItem r, int labelChars)
	{
		if (r == null)
		{
			return null;
		}
		if (!r.On && !r.Info)
		{
			return "Why: " + (string.IsNullOrEmpty(r.Why) ? "not available right now" : r.Why);
		}
		string full = r.Full ?? r.Label;
		if (!string.IsNullOrEmpty(full) && full.Length > labelChars)
		{
			return full;
		}
		return null;
	}

	public static List<string> FootLines(string s, int width)
	{
		List<string> L = LedgerMenu.Wrap(s ?? "", width);
		if (L.Count > 2)
		{
			L = L.GetRange(0, 2);
			L[1] = Fit(L[1] + " ...", width);
		}
		return L;
	}
}
