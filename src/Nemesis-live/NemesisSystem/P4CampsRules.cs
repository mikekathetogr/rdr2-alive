using System;
using System.Globalization;
using System.Text;

namespace NemesisSystem;

internal static class P4CampsRules
{
	public const string Key = "NemesisMod.v1.Camps";

	public const string VersionKey = "NemesisMod.v1.Camps.Version";

	public const string Contract = "nemesis-camps 1 (2.66): CAMP|1|<id>|<owner|none>|<x>|<y>|<z>|<hideout 0/1>|<known 0/1>|<label>|<nemesis|game|learned>, rebuilt <= 1/5s";

	public static string Clean(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "none";
		}
		StringBuilder stringBuilder = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			stringBuilder.Append((c == '|' || c == '\n' || c == '\r') ? '_' : c);
		}
		string text = stringBuilder.ToString().Trim();
		if (text.Length != 0)
		{
			return text;
		}
		return "none";
	}

	private static string Fx(float v)
	{
		return ((float.IsNaN(v) || float.IsInfinity(v)) ? 0f : v).ToString("0.0", CultureInfo.InvariantCulture);
	}

	public static string Line(string id, string owner, float x, float y, float z, bool hideout, bool known, string label, string src)
	{
		return "CAMP|1|" + Clean(id) + "|" + Clean(owner) + "|" + Fx(x) + "|" + Fx(y) + "|" + Fx(z) + "|" + (hideout ? "1" : "0") + "|" + (known ? "1" : "0") + "|" + Clean(label) + "|" + ((src == "nemesis" || src == "learned") ? src : "game");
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
				if (num2 > 0 && text.Substring(0, num2).Trim().ToLowerInvariant() == "camps")
				{
					result = !Off(text.Substring(num2 + 1).Trim().ToLowerInvariant());
				}
			}
		}
		return result;
	}
}
