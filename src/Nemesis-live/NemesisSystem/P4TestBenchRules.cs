using System;

namespace NemesisSystem;

internal static class P4TestBenchRules
{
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
				flag = text.StartsWith("[TestBenchHook]", StringComparison.OrdinalIgnoreCase);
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
					text = text.Substring(0, num).Trim();
				}
				int num2 = text.IndexOf('=');
				if (num2 <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
				string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
				if (text2 == "enabled")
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

	public static int UntilFor(int gameTime, int minutesAgo)
	{
		if (minutesAgo < 0)
		{
			minutesAgo = 0;
		}
		if (minutesAgo > 240)
		{
			minutesAgo = 240;
		}
		return gameTime + 120000 - minutesAgo * 60000;
	}

	public static int MinutesAgo(int gameTime, int undoUntil)
	{
		int num = undoUntil - 120000;
		int num2 = gameTime - num;
		if (num2 < 0)
		{
			num2 = 0;
		}
		return num2 / 60000;
	}
}
