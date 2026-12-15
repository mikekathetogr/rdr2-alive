using System;

namespace OutfitMod;

internal static class ItemWhy
{
	public static (string label, string why, bool info) Split(string label, bool on, bool enabled)
	{
		if (!enabled || on || string.IsNullOrEmpty(label))
		{
			return (label: label, why: on ? null : "", info: false);
		}
		string s = label.TrimEnd();
		int open = (s.EndsWith(")", StringComparison.Ordinal) ? s.LastIndexOf(" (", StringComparison.Ordinal) : (-1));
		string head = ((open > 0) ? s.Substring(0, open) : s);
		if (head.IndexOf(':') >= 0)
		{
			return (label: label, why: null, info: true);
		}
		if (open <= 0)
		{
			return (label: label, why: "", info: false);
		}
		string why = s.Substring(open + 2, s.Length - open - 3).Trim();
		if (why.Length != 0)
		{
			return (label: head, why: why, info: false);
		}
		return (label: label, why: "", info: false);
	}

	public static string PurseShort(int purse, int need)
	{
		return "the Purse has $" + purse + " of the $" + need + " goods; your cash and the chest don't count";
	}
}
