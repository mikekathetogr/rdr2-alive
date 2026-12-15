using System;

namespace NemesisSystem;

internal static class P4GroundRules
{
	public const string GainPhrase = "are gaining ground in";

	public const string LosePhrase = "are losing their grip on";

	private static bool No(string v)
	{
		switch (v)
		{
		default:
			return v == "off";
		case "false":
		case "0":
		case "no":
			return true;
		}
	}

	public static int Direction(int prev, int now)
	{
		if (now <= prev)
		{
			if (now >= prev)
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public static string Rewrite(string text, int prev, int now)
	{
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		int num = Direction(prev, now);
		if (num == 0)
		{
			return null;
		}
		bool flag = text.IndexOf("are gaining ground in", StringComparison.Ordinal) >= 0;
		bool flag2 = text.IndexOf("are losing their grip on", StringComparison.Ordinal) >= 0;
		if (flag == flag2)
		{
			return null;
		}
		if (num < 0 && flag)
		{
			return text.Replace("are gaining ground in", "are losing their grip on");
		}
		if (num > 0 && flag2)
		{
			return text.Replace("are losing their grip on", "are gaining ground in");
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
				flag = text.StartsWith("[Territory]", StringComparison.OrdinalIgnoreCase);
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
					string v = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					if (text2 == "groundbyprevious")
					{
						result = !No(v);
					}
				}
			}
		}
		return result;
	}
}
