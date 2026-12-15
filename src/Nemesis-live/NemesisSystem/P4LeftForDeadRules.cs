using System;

namespace NemesisSystem;

internal static class P4LeftForDeadRules
{
	public static bool Applies(bool enabled, bool isAlive, bool presumedDead)
	{
		return enabled && isAlive && presumedDead;
	}

	public static string Fix(string text)
	{
		if (text == null)
		{
			return null;
		}
		int i;
		for (i = 0; i < text.Length && text[i] == ' '; i++)
		{
		}
		string text2 = text.Substring(i);
		if (text2.StartsWith("KILLED BY YOU", StringComparison.Ordinal))
		{
			return text.Substring(0, i) + "LEFT FOR DEAD BY YOU" + text2.Substring(13);
		}
		if (text2.StartsWith("KILLED by ", StringComparison.Ordinal))
		{
			return text.Substring(0, i) + "LEFT FOR DEAD by " + text2.Substring(10);
		}
		if (text2.StartsWith("KILLED BY ", StringComparison.Ordinal))
		{
			return text.Substring(0, i) + "LEFT FOR DEAD BY " + text2.Substring(10);
		}
		return text;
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
				flag = text.StartsWith("[History]", StringComparison.OrdinalIgnoreCase);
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
				if (text2 == "leftfordeadwording")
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
