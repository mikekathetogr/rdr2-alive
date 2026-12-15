using System;

namespace OutfitMod;

internal static class KidnapField
{
	public static string Of(string by, string where)
	{
		if (string.IsNullOrEmpty(by))
		{
			return null;
		}
		string b = Clean(by);
		string w = Clean(where ?? "");
		if (w.Length <= 0)
		{
			return "K:" + b;
		}
		return "K:" + b + ":" + w;
	}

	public static string FromRow(string row)
	{
		if (string.IsNullOrEmpty(row))
		{
			return null;
		}
		string[] f = row.TrimEnd('\r').Split('|');
		for (int i = 16; i < f.Length; i++)
		{
			if (f[i] != null && f[i].StartsWith("K:", StringComparison.Ordinal))
			{
				return f[i];
			}
		}
		return null;
	}

	private static string Clean(string s)
	{
		return s.Replace('|', '/').Replace(':', ',').Replace('\n', ' ')
			.Replace('\r', ' ')
			.Trim();
	}
}
