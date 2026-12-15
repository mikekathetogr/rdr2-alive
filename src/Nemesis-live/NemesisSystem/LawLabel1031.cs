using System;
using System.IO;

namespace NemesisSystem;

// 1.0.3.1: lawmen with no Nemesis record show "Lawman" on the prompt title instead of "Stranger" (see PromptTitle).
// Kill switch: NemesisMod.ini [Labels] LawmanTitle=false.
internal static class LawLabel1031
{
	internal static bool Flag(string iniPath, string section, string key, bool d)
	{
		try
		{
			if (string.IsNullOrEmpty(iniPath) || !File.Exists(iniPath))
			{
				return d;
			}
			bool inSec = false;
			foreach (string raw in File.ReadAllLines(iniPath))
			{
				string l = raw.Trim();
				if (l.StartsWith("[", StringComparison.Ordinal))
				{
					inSec = string.Equals(l.Trim('[', ']').Trim(), section, StringComparison.OrdinalIgnoreCase);
					continue;
				}
				if (!inSec)
				{
					continue;
				}
				int e = l.IndexOf('=');
				if (e > 0 && string.Equals(l.Substring(0, e).Trim(), key, StringComparison.OrdinalIgnoreCase))
				{
					string v = l.Substring(e + 1).Trim().ToLowerInvariant();
					return !(v == "false" || v == "0" || v == "no" || v == "off");
				}
			}
		}
		catch
		{
		}
		return d;
	}
}
