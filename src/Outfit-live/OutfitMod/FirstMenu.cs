using System;
using System.Collections.Generic;
using System.Text;

namespace OutfitMod;

internal static class FirstMenu
{
	public static string Prefix(bool selected)
	{
		if (!selected)
		{
			return "  ";
		}
		return "> ";
	}

	public static string RowText(string label, bool hasSub, string detail, bool on, string why, bool info)
	{
		string t = label + (hasSub ? " >" : "");
		if (on)
		{
			if (!string.IsNullOrEmpty(detail))
			{
				t = t + (info ? ":  " : " - ") + detail;
			}
		}
		else if (!string.IsNullOrEmpty(why))
		{
			t = t + "  (" + why + ")";
		}
		return t;
	}

	public static string Title(string title, string sub, string tabName, int tabIdx, int tabCount, bool inSub, bool camp)
	{
		string head = title + "  -  " + ((inSub && !string.IsNullOrEmpty(sub)) ? sub : (tabName + " (" + (tabIdx + 1) + "/" + Math.Max(1, tabCount) + ")"));
		return head + "      Up/Down: pick    Enter: do it    Left/Right: " + (inSub ? "back / open" : "section") + "    Backspace: " + (inSub ? "back" : "close") + (camp ? "" : "    F2: districts");
	}

	public static string TabsLine(IList<string> names, int idx)
	{
		StringBuilder sb = new StringBuilder("  ");
		for (int i = 0; i < names.Count; i++)
		{
			if (i > 0)
			{
				sb.Append("   ");
			}
			sb.Append((i == idx) ? ("[" + names[i] + "]") : names[i]);
		}
		return sb.ToString();
	}

	public static bool HasNumberPrefix(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		string t = s.TrimStart(' ', '>');
		int i;
		for (i = 0; i < t.Length && char.IsDigit(t[i]); i++)
		{
		}
		if (i > 0 && i < t.Length && i <= 2 && (t[i] == ' ' || t[i] == '.' || t[i] == ')'))
		{
			return i == 1;
		}
		return false;
	}
}
