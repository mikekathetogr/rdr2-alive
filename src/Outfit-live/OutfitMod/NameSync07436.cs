using System;

namespace OutfitMod;

public static class NameSync07436
{
	public const string Switch = "[Names] CaptiveNameSync";

	public static bool Enabled = true;

	public static string NewName(bool enabled, string recordName, string tableName, Func<string, bool> realName)
	{
		if (!enabled)
		{
			return null;
		}
		if (string.IsNullOrWhiteSpace(tableName))
		{
			return null;
		}
		string t = tableName.Trim();
		if (realName != null && !realName(t))
		{
			return null;
		}
		if (string.Equals((recordName ?? "").Trim(), t, StringComparison.Ordinal))
		{
			return null;
		}
		return t;
	}

	public static string Line(string oldName, string newName, int ped)
	{
		return "[NAMESYNC] ped " + ped + ": captive record '" + (oldName ?? "?") + "' -> '" + newName + "' (the gang name table is the one source of truth)";
	}

	public static string CfgLine()
	{
		return "[NAMESYNC] cfg [Names] CaptiveNameSync=" + Enabled + " (false = 0.7.435: captive record keeps its own name)";
	}
}
