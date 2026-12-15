using System;

namespace NemesisSystem;

internal static class P4MenuCardsRules
{
	public static bool Hide(bool enabled, object busValue)
	{
		if (enabled && busValue is bool)
		{
			return (bool)busValue;
		}
		return false;
	}

	public static bool Parse(string[] lines)
	{
		bool result = true;
		if (lines == null)
		{
			return result;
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
				if (num2 <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
				string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
				if (text2 == "hideunderoutfitmenu")
				{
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
					result = (byte)num3 != 0;
				}
			}
		}
		return result;
	}
}
