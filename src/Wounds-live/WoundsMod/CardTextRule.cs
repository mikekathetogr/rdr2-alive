using System;

namespace WoundsMod;

internal static class CardTextRule
{
	public static bool Enabled = true;

	public static int PhraseBreak(string s, int i, int n)
	{
		if (s == null || n < 8)
		{
			return -1;
		}
		for (int num = Math.Min(s.Length, i + n) - 2; num >= i + n / 2; num--)
		{
			if ((s[num] == ',' || s[num] == ':') && num + 1 < s.Length && s[num + 1] == ' ')
			{
				return num + 1;
			}
		}
		return -1;
	}
}
