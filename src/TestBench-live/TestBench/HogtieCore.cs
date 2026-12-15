using System;
using System.IO;

namespace TestBench;

public static class HogtieCore
{
	public enum Ini
	{
		Missing,
		Off,
		On
	}

	public const string Kind = "hogonly";

	public const string Section = "CrewHostages";

	public const string Key = "HogtieOnly";

	public const int WatchMs = 60000;

	public static bool IsKind(string kind)
	{
		return kind == "hogonly";
	}

	public static Ini Read(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Ini.Missing;
		}
		string text2 = "";
		string[] array = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i];
			int num = text3.IndexOf(';');
			if (num >= 0)
			{
				text3 = text3.Substring(0, num);
			}
			text3 = text3.Trim();
			if (text3.Length == 0)
			{
				continue;
			}
			if (text3[0] == '[' && text3.IndexOf(']') > 1)
			{
				text2 = text3.Substring(1, text3.IndexOf(']') - 1).Trim();
				continue;
			}
			int num2 = text3.IndexOf('=');
			if (num2 > 0 && text2.Equals("CrewHostages", StringComparison.OrdinalIgnoreCase) && text3.Substring(0, num2).Trim().Equals("HogtieOnly", StringComparison.OrdinalIgnoreCase))
			{
				string text4 = text3.Substring(num2 + 1).Trim();
				if (text4.Equals("false", StringComparison.OrdinalIgnoreCase) || text4 == "0" || text4.Equals("no", StringComparison.OrdinalIgnoreCase) || text4.Equals("off", StringComparison.OrdinalIgnoreCase))
				{
					return Ini.Off;
				}
				return Ini.On;
			}
		}
		return Ini.Missing;
	}

	public static Ini LiveIni()
	{
		try
		{
			if (string.IsNullOrEmpty(SimCore.OutfitIniPath) || !File.Exists(SimCore.OutfitIniPath))
			{
				return Ini.Missing;
			}
			return Read(File.ReadAllText(SimCore.OutfitIniPath));
		}
		catch
		{
			return Ini.Missing;
		}
	}

	public static string StartNote()
	{
		return "hogtie-only crew arrest";
	}

	public static string WatchIntro()
	{
		return "Watch: your man runs up, gets close, and hogties him (vanilla rope). No hold, no cuff. HogtieOnly is on for this test only (live switch; Outfit.ini is not edited). Outfit.log CREWHOSTAGE / Hostage.log [CREWHOSTAGE].";
	}

	public static string PassText()
	{
		return "He's hogtied (vanilla rope) - the hogtie-only path ran. No hold, no cuff.";
	}

	public static string HandsTiedText()
	{
		return "He's hands-tied, not hogtied. HogtieOnly may not have been on. The scene keeps watching for a vanilla hogtie.";
	}

	public static string ModeLine(bool liveOn, bool toggled, Ini ini)
	{
		string text = ini switch
		{
			Ini.Off => "ini HogtieOnly=false (default / off)", 
			Ini.On => "ini HogtieOnly=true", 
			_ => "ini key missing (defaults to off)", 
		};
		if (toggled && liveOn)
		{
			return "HogtieOnly is ON for this test (live switch; " + text + "). Outfit.ini is not edited. Ini is read when Outfit starts.";
		}
		if (liveOn)
		{
			return "HogtieOnly is already on (" + text + ").";
		}
		return "HogtieOnly is off (" + text + "). This row could not turn the live switch on. Set [CrewHostages] HogtieOnly=true in Outfit.ini and reload scripts (Insert) or restart, then run the row again.";
	}

	public static string Label()
	{
		return "Hogtie-only crew arrest";
	}
}
