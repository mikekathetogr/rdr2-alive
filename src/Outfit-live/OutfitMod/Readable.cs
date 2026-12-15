using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class Readable
{
	public const float LineH = 0.0195f;

	public const int MaxRowLines = 4;

	public const string Legend = "2nd line: shares (up / down = change this week)  |  Economy 0-100, 50 = steady  |  Alert 0-100 = how watchful the law is  |  Fear = how much the town fears you  |  * = open favour";

	public static string N0(double v)
	{
		return ((int)Math.Round(v)).ToString(CultureInfo.InvariantCulture);
	}

	public static string Econ(double econ)
	{
		return "Economy " + N0(TownEcon.Of(econ)) + " (" + TownEcon.Word(econ) + ")";
	}

	public static string Alert(double alert)
	{
		return "Alert " + N0(TownAlert.Clamp(alert)) + " (" + TownAlert.Word(alert) + ")";
	}

	public static string Fear(double fear)
	{
		return "Fear " + N0(fear);
	}

	public static string Trend(int tv)
	{
		if (tv <= 0)
		{
			if (tv >= 0)
			{
				return "";
			}
			return " (down " + -tv + " this week)";
		}
		return " (up " + tv + " this week)";
	}

	public static string Deals(int n)
	{
		if (n != 1)
		{
			return n + " protection deals";
		}
		return "1 protection deal";
	}

	public static string Biz(int n)
	{
		if (n != 1)
		{
			return "you own " + n + " businesses";
		}
		return "you own 1 business";
	}

	public static string Men(int n)
	{
		if (n > 0)
		{
			if (n != 1)
			{
				return n + " men";
			}
			return "1 man";
		}
		return "no men";
	}

	public static string Gang(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return "nobody";
		}
		if (!name.StartsWith("the ", StringComparison.OrdinalIgnoreCase))
		{
			return name;
		}
		return name.Substring(4);
	}

	public static List<string> RowLines(string label, string right, int labelChars, int rightChars, int fullChars)
	{
		label = label ?? "";
		if (label.Length <= labelChars && (string.IsNullOrEmpty(right) || right.Length <= rightChars))
		{
			return null;
		}
		List<string> L = new List<string>();
		L.AddRange(LedgerMenu.Wrap(label, fullChars));
		if (!string.IsNullOrEmpty(right))
		{
			foreach (string s in LedgerMenu.Wrap(right, Math.Max(10, fullChars - 2)))
			{
				L.Add("  " + s);
			}
		}
		if (L.Count == 0)
		{
			L.Add("");
		}
		if (L.Count > 4)
		{
			L = L.GetRange(0, 4);
			L[3] = L[3].TrimEnd() + " ...";
		}
		return L;
	}

	public static float RowH(float baseH, int lines)
	{
		if (lines > 1)
		{
			return Math.Max(baseH, 0.006f + (float)lines * 0.0195f);
		}
		return baseH;
	}

	public static int First(IList<float> heights, int sel, float budget)
	{
		int j = heights?.Count ?? 0;
		if (j == 0)
		{
			return 0;
		}
		sel = Math.Max(0, Math.Min(j - 1, sel));
		float total = 0f;
		foreach (float h in heights)
		{
			total += h;
		}
		if (total <= budget)
		{
			return 0;
		}
		int first;
		for (first = Math.Max(0, sel - 2); first < sel; first++)
		{
			float s = 0f;
			for (int i = first; i <= sel; i++)
			{
				s += heights[i];
			}
			if (s <= budget)
			{
				break;
			}
		}
		return first;
	}

	public static int Count(IList<float> heights, int first, float budget)
	{
		int j = heights?.Count ?? 0;
		float s = 0f;
		int c = 0;
		for (int i = first; i < j && (c <= 0 || !(s + heights[i] > budget)); i++)
		{
			s += heights[i];
			c++;
		}
		return Math.Max(c, (j > first) ? 1 : 0);
	}

	public static string Foot(string label, string detail, string full, bool on, bool info, string why)
	{
		if (!on && !info)
		{
			return "Why: " + (string.IsNullOrEmpty(why) ? "not available right now" : why);
		}
		if (!string.IsNullOrEmpty(full) && full != label)
		{
			return full;
		}
		return null;
	}
}
