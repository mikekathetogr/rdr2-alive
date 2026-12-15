using System;

namespace NemesisSystem;

internal static class P4UndoRules
{
	public const int VanillaMs = 120000;

	public static int ClampMinutes(int m)
	{
		if (m < 2)
		{
			return 2;
		}
		if (m > 240)
		{
			return 240;
		}
		return m;
	}

	public static bool StillOpen(bool extend, int gameTime, int undoUntil, int windowMs, bool hasPoint)
	{
		if (!hasPoint)
		{
			return false;
		}
		if (gameTime <= undoUntil)
		{
			return true;
		}
		if (!extend)
		{
			return false;
		}
		int num = undoUntil - 120000 + windowMs;
		return gameTime <= num;
	}

	public static int BumpUntil(int gameTime, int undoUntil)
	{
		int num = gameTime + 1000;
		if (num > undoUntil)
		{
			return num;
		}
		return undoUntil;
	}

	public static string Phrase(int minutes)
	{
		return "within " + minutes + " minutes";
	}

	public static string Rewrite(bool extend, int minutes, string text)
	{
		if (!extend || text == null || text.Length == 0)
		{
			return text;
		}
		if (minutes == 2)
		{
			return text;
		}
		string to = Phrase(minutes);
		if (text.IndexOf("within 2 minutes", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Replace(text, "within 2 minutes", to);
		}
		if (text.IndexOf("within 2 min", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return Replace(text, "within 2 min", "within " + minutes + " min");
		}
		return text;
	}

	private static string Replace(string text, string from, string to)
	{
		int num = text.IndexOf(from, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return text;
		}
		return text.Substring(0, num) + to + text.Substring(num + from.Length);
	}

	public static string LogLine(bool hasPoint, bool stillOpen, bool extend, int minutes)
	{
		if (hasPoint && stillOpen)
		{
			return "restoring the last world (window " + minutes + " min, extend " + (extend ? "on" : "off") + ")";
		}
		if (hasPoint)
		{
			return "nothing to undo (window expired after " + minutes + " min)";
		}
		return "nothing to undo (no restore in this session)";
	}

	public static P4UndoCfg Parse(string[] lines)
	{
		P4UndoCfg p4UndoCfg = new P4UndoCfg();
		if (lines == null)
		{
			return p4UndoCfg;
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
				flag = text.StartsWith("[Undo]", StringComparison.OrdinalIgnoreCase);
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
				string text3 = text.Substring(num2 + 1).Trim();
				string text4 = text3.ToLowerInvariant();
				int result;
				if (text2 == "extend")
				{
					int extend;
					switch (text4)
					{
					default:
						extend = ((!(text4 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						extend = 0;
						break;
					}
					p4UndoCfg.Extend = (byte)extend != 0;
				}
				else if (text2 == "windowminutes" && int.TryParse(text3, out result))
				{
					p4UndoCfg.WindowMinutes = ClampMinutes(result);
				}
			}
		}
		return p4UndoCfg;
	}
}
