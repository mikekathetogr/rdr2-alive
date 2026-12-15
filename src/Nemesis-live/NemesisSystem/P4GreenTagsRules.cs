using System;
using System.Collections.Generic;

namespace NemesisSystem;

internal static class P4GreenTagsRules
{
	public const int R = 110;

	public const int G = 200;

	public const int B = 120;

	public static bool IsTitle(string text)
	{
		return text?.Trim().EndsWith("Your gang", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	public static bool Green(string text, bool inCards, bool nameOn, bool titleOn, HashSet<string> crewNames)
	{
		if (!inCards || text == null || text.Length == 0)
		{
			return false;
		}
		if (titleOn && IsTitle(text))
		{
			return true;
		}
		if (nameOn && crewNames != null && crewNames.Contains(text))
		{
			return true;
		}
		return false;
	}

	public static void Parse(string[] lines, out bool nameOn, out bool titleOn)
	{
		nameOn = true;
		titleOn = false;
		if (lines == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				flag = text.StartsWith("[NameCards]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('=');
				if (num2 > 0)
				{
					string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
					string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					int num3;
					switch (text3)
					{
					default:
						num3 = ((!(text3 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						num3 = 0;
						break;
					}
					bool flag2 = (byte)num3 != 0;
					if (text2 == "greencrewname")
					{
						nameOn = flag2;
					}
					if (text2 == "greencrewtitle")
					{
						titleOn = flag2;
					}
				}
			}
		}
	}
}
