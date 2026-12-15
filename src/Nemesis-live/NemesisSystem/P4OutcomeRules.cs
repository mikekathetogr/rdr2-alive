using System;

namespace NemesisSystem;

internal static class P4OutcomeRules
{
	public static bool Refuse(bool on, string outcome, int timesKilledPlayer)
	{
		if (!on || outcome == null)
		{
			return false;
		}
		if (string.Equals(outcome.Trim(), "killed you", StringComparison.OrdinalIgnoreCase))
		{
			return timesKilledPlayer <= 0;
		}
		return false;
	}

	public static string Correct(bool on, string last, int timesKilledPlayer, bool isAlive, bool killedByPlayer)
	{
		if (!Refuse(on, last, timesKilledPlayer))
		{
			return last;
		}
		if (!isAlive && killedByPlayer)
		{
			return "killed";
		}
		return null;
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
				if (text2 == "truelastoutcome")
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
