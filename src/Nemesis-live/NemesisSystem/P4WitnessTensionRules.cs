using System;

namespace NemesisSystem;

internal static class P4WitnessTensionRules
{
	public const float SeeM = 60f;

	public const float HearM = 15f;

	public static bool IsKillReason(string why)
	{
		if (why == null)
		{
			return false;
		}
		if (!why.StartsWith("killed ", StringComparison.Ordinal))
		{
			return false;
		}
		if (!why.EndsWith(" of their men", StringComparison.Ordinal))
		{
			return why.IndexOf(", rank ", StringComparison.Ordinal) > 0;
		}
		return true;
	}

	public static bool IsWitness(bool alive, bool human, bool isPlayer, bool isCrew, float d, bool los)
	{
		if (!alive || !human || isPlayer || isCrew)
		{
			return false;
		}
		if (d <= 15f)
		{
			return true;
		}
		return d <= 60f && los;
	}

	public static bool Drop(bool on, string why, int witnesses)
	{
		if (on && IsKillReason(why))
		{
			return witnesses <= 0;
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
				flag = text.StartsWith("[World]", StringComparison.OrdinalIgnoreCase);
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
				if (text2 == "witnessonlytension")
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
