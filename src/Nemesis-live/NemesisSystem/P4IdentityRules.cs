using System;

namespace NemesisSystem;

internal static class P4IdentityRules
{
	public static int Keep(int[] handles, float[] dist, int n)
	{
		int num = -1;
		for (int i = 0; i < n; i++)
		{
			if (num < 0 || dist[i] < dist[num] || (dist[i] == dist[num] && handles[i] < handles[num]))
			{
				num = i;
			}
		}
		return num;
	}

	public static bool DropStrangerName(bool on, bool hasRecord, bool hasNamed)
	{
		return on && hasRecord && hasNamed;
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
				if (text2 == "oneidentity")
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
