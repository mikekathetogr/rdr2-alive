using System;

namespace NemesisSystem;

internal static class P4CrewTagsRules
{
	public const string Label = "Your gang";

	public static bool IsCrewNote(string note)
	{
		if (note == null || note.Length == 0)
		{
			return false;
		}
		string text = note.Trim();
		if (text.Equals("rides with you", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (text.Equals("Your gang", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (text.Equals("your gang", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public static string PreferName(string outfitName, string currentName)
	{
		if (outfitName != null && outfitName.Length > 0)
		{
			return outfitName;
		}
		return currentName;
	}

	public static bool IsCrew(bool isMember, bool alreadyCrewStory)
	{
		return isMember || alreadyCrewStory;
	}

	public static bool NeedsWrite(string want, string haveName, bool haveMet, bool haveStory, string haveNote)
	{
		if (want == null || want.Length == 0)
		{
			return false;
		}
		if (haveName != want)
		{
			return true;
		}
		if (!haveMet || !haveStory)
		{
			return true;
		}
		if (haveNote != "Your gang")
		{
			return true;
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
				if (text2 == "crewidentity")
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
