using System;
using System.IO;

namespace NemesisSystem;

internal static class P4RideWords
{
	private static bool _plain = true;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	public static string Hint(int chance)
	{
		if (chance >= 90)
		{
			return "he'll say yes";
		}
		if (chance >= 65)
		{
			return "he'll likely say yes";
		}
		if (chance >= 35)
		{
			return "could go either way";
		}
		if (chance >= 10)
		{
			return "he'll likely say no";
		}
		return "he won't say yes";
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
				flag = text.StartsWith("[Ride]", StringComparison.OrdinalIgnoreCase);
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
				if (text2 == "plainwords")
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

	internal static bool Plain()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at < 20000)
		{
			return _plain;
		}
		_at = tickCount;
		try
		{
			if (_path == null)
			{
				_path = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), Path.Combine("enRAGE", "nemesis_phase4.ini"));
			}
			if (File.Exists(_path))
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
				if (lastWriteTimeUtc != _stamp)
				{
					_stamp = lastWriteTimeUtc;
					_plain = Parse(File.ReadAllLines(_path));
					P4Log.Line("[RIDE] settings read from nemesis_phase4.ini: plain words " + (_plain ? "on" : "OFF (numbers shown)"));
				}
			}
			else if (_stamp != DateTime.MinValue)
			{
				_stamp = DateTime.MinValue;
				_plain = true;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("ride ini", ex);
		}
		return _plain;
	}
}
