using System;

namespace NemesisSystem;

internal static class P4InterroOpaqueRules
{
	public const int SolidR = 10;

	public const int SolidG = 10;

	public const int SolidB = 9;

	public const int SolidAlpha = 255;

	public const int OldGreyAlpha = 170;

	public static bool Replace(bool on, bool inInterro)
	{
		return on && inInterro;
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
				flag = text.StartsWith("[UI]", StringComparison.OrdinalIgnoreCase);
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
				if (text2 == "interrogateopaquebg")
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

	public static string Judge(bool on, bool interroDrawn, int solidBrushes, int oldBrushes)
	{
		if (!on)
		{
			return "OFF: [UI] InterrogateOpaqueBg is off - the interrogation background is the old 2.30 grey box (alpha " + 170 + ")";
		}
		if (!interroDrawn)
		{
			return "WAIT: the interrogation menu has not been drawn yet - open it (interroopaque) and wait a few seconds, then judge";
		}
		if (solidBrushes > 0 && oldBrushes == 0)
		{
			return "PASS: " + solidBrushes + " interrogation background(s) drawn solid (Theme.Panel 10,10,9 alpha 255), none through the old grey box";
		}
		return "FAIL: " + solidBrushes + " solid background(s), " + oldBrushes + " interrogation background(s) went through the old path";
	}
}
