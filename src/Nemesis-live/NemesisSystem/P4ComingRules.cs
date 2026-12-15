using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace NemesisSystem;

internal static class P4ComingRules
{
	public const string Key = "Nemesis.v1.ComingForYou";

	public const string VersionKey = "Nemesis.v1.ComingForYou.Version";

	public const string Contract = "nemesis-comingforyou 1 (2.58): CF|1|<gang>|<distM or -1>|<squadSize, 0=unknown>|<squad|assassin|rat|war|letter|test>, rebuilt <= 1/s";

	private static string Clean(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "unknown";
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			stringBuilder.Append((c == '|' || c == '\n' || c == '\r') ? '_' : c);
		}
		if (stringBuilder.ToString().Trim().Length != 0)
		{
			return stringBuilder.ToString().Trim();
		}
		return "unknown";
	}

	public static bool Source(string s)
	{
		switch (s)
		{
		default:
			return s == "test";
		case "squad":
		case "assassin":
		case "rat":
		case "war":
		case "letter":
			return true;
		}
	}

	public static string Line(string gang, float dist, int size, string source)
	{
		int num = ((dist < 0f || float.IsNaN(dist) || float.IsInfinity(dist)) ? (-1) : ((int)Math.Floor(dist + 0.5f)));
		return "CF|1|" + Clean(gang) + "|" + num.ToString(CultureInfo.InvariantCulture) + "|" + ((size >= 0) ? size : 0).ToString(CultureInfo.InvariantCulture) + "|" + (Source(source) ? source : "squad");
	}

	public static string KindSource(string kind, bool attack, bool forced)
	{
		if (forced)
		{
			return "test";
		}
		switch (kind)
		{
		case "Sniper":
			return "assassin";
		case "Ambush":
		case "Riders":
		case "Ahead":
		case "Callout":
			return "squad";
		default:
			if (!attack)
			{
				return null;
			}
			return "squad";
		}
	}

	public static string Join(List<string> lines)
	{
		if (lines == null || lines.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < lines.Count; i++)
		{
			if (lines[i] != null && hashSet.Add(lines[i]))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('\n');
				}
				stringBuilder.Append(lines[i]);
			}
		}
		return stringBuilder.ToString();
	}

	private static bool Off(string v)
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
				flag = text.StartsWith("[Bus]", StringComparison.OrdinalIgnoreCase);
			}
			else if (flag)
			{
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('=');
				if (num2 > 0 && text.Substring(0, num2).Trim().ToLowerInvariant() == "comingforyou")
				{
					result = !Off(text.Substring(num2 + 1).Trim().ToLowerInvariant());
				}
			}
		}
		return result;
	}
}
