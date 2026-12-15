using System;
using System.Globalization;

namespace Honor.Core;

public sealed class HonorConfig
{
	public bool Enabled = true;

	public bool NoLossVsGang = true;

	public bool NoLossVsSurrendered = true;

	// 0.1.3 (#17, Mike YES 12 Dec 23:26): killing soldiers who attacked or hunted you first costs no honor.
	// A random army patrol you start on still costs. Kill switch: Honor.ini NoLossVsArmyAttackers=false.
	public bool NoLossVsArmyAttackers = true;

	public int HonorGlobal = 11170;

	public int WindowMs = 2500;

	public int HoldMs = 800;

	public bool LogVerbose;

	public bool WoundEventFix = true;

	public bool TestBenchHookEnabled = true;

	public bool SplitKillCategories = true;

	public int FightGapMs = 30000;

	public bool LogHitSummary = true;

	public static HonorConfig Defaults()
	{
		return new HonorConfig();
	}

	public static bool ParseBool(string v, bool fallback)
	{
		if (string.IsNullOrWhiteSpace(v))
		{
			return fallback;
		}
		switch (v.Trim().ToLowerInvariant())
		{
		case "1":
		case "true":
		case "yes":
		case "on":
			return true;
		case "0":
		case "false":
		case "no":
		case "off":
			return false;
		default:
			return fallback;
		}
	}

	public static int ParseInt(string v, int fallback)
	{
		if (string.IsNullOrWhiteSpace(v))
		{
			return fallback;
		}
		string text = v.Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && int.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			return result2;
		}
		return fallback;
	}

	public void Apply(string section, string key, string value)
	{
		if (string.IsNullOrEmpty(key))
		{
			return;
		}
		string text = (section ?? "").Trim();
		string text2 = key.Trim();
		string v = value ?? "";
		if (text.Equals("Honor", StringComparison.OrdinalIgnoreCase) || text.Equals("General", StringComparison.OrdinalIgnoreCase) || text == "")
		{
			if (text2.Equals("Enabled", StringComparison.OrdinalIgnoreCase))
			{
				Enabled = ParseBool(v, Enabled);
			}
			else if (text2.Equals("NoLossVsGang", StringComparison.OrdinalIgnoreCase))
			{
				NoLossVsGang = ParseBool(v, NoLossVsGang);
			}
			else if (text2.Equals("NoLossVsSurrendered", StringComparison.OrdinalIgnoreCase))
			{
				NoLossVsSurrendered = ParseBool(v, NoLossVsSurrendered);
			}
			else if (text2.Equals("NoLossVsArmyAttackers", StringComparison.OrdinalIgnoreCase))
			{
				NoLossVsArmyAttackers = ParseBool(v, NoLossVsArmyAttackers);
			}
			else if (text2.Equals("HonorGlobal", StringComparison.OrdinalIgnoreCase))
			{
				HonorGlobal = ParseInt(v, HonorGlobal);
			}
			else if (text2.Equals("WindowMs", StringComparison.OrdinalIgnoreCase))
			{
				WindowMs = Math.Max(200, Math.Min(15000, ParseInt(v, WindowMs)));
			}
			else if (text2.Equals("HoldMs", StringComparison.OrdinalIgnoreCase))
			{
				HoldMs = Math.Max(0, Math.Min(5000, ParseInt(v, HoldMs)));
			}
			else if (text2.Equals("LogVerbose", StringComparison.OrdinalIgnoreCase))
			{
				LogVerbose = ParseBool(v, LogVerbose);
			}
			else if (text2.Equals("WoundEventFix", StringComparison.OrdinalIgnoreCase))
			{
				WoundEventFix = ParseBool(v, WoundEventFix);
			}
		}
		else if (text.Equals("Counts", StringComparison.OrdinalIgnoreCase))
		{
			if (text2.Equals("SplitKillCategories", StringComparison.OrdinalIgnoreCase))
			{
				SplitKillCategories = ParseBool(v, SplitKillCategories);
			}
			else if (text2.Equals("FightGapMs", StringComparison.OrdinalIgnoreCase))
			{
				FightGapMs = Math.Max(2000, Math.Min(300000, ParseInt(v, FightGapMs)));
			}
			else if (text2.Equals("LogHitSummary", StringComparison.OrdinalIgnoreCase))
			{
				LogHitSummary = ParseBool(v, LogHitSummary);
			}
		}
		else if (text.Equals("TestBenchHook", StringComparison.OrdinalIgnoreCase) && text2.Equals("Enabled", StringComparison.OrdinalIgnoreCase))
		{
			TestBenchHookEnabled = ParseBool(v, TestBenchHookEnabled);
		}
	}

	public static HonorConfig Parse(string text)
	{
		HonorConfig honorConfig = Defaults();
		if (string.IsNullOrEmpty(text))
		{
			return honorConfig;
		}
		string section = "";
		string[] array = text.Replace("\r\n", "\n").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.Length == 0 || text2.StartsWith(";") || text2.StartsWith("#"))
			{
				continue;
			}
			if (text2.StartsWith("[") && text2.EndsWith("]"))
			{
				section = text2.Substring(1, text2.Length - 2).Trim();
				continue;
			}
			int num = text2.IndexOf('=');
			if (num > 0)
			{
				honorConfig.Apply(section, text2.Substring(0, num).Trim(), text2.Substring(num + 1).Trim());
			}
		}
		return honorConfig;
	}
}
