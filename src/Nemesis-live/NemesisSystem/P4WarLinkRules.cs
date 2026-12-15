using System;
using System.Globalization;
using System.Text;

namespace NemesisSystem;

internal static class P4WarLinkRules
{
	public static string NormGang(string g)
	{
		if (string.IsNullOrEmpty(g))
		{
			return "";
		}
		char[] array = new char[g.Length];
		int length = 0;
		for (int i = 0; i < g.Length; i++)
		{
			char c = char.ToLowerInvariant(g[i]);
			if (c >= 'a' && c <= 'z')
			{
				array[length++] = c;
			}
		}
		string text = new string(array, 0, length);
		switch (text)
		{
		case "odriscolls":
		case "odriscollboys":
		case "odriscollgang":
			return "odriscoll";
		case "lemoyne":
		case "raiders":
		case "lemoyneraider":
			return "lemoyneraiders";
		case "dellobo":
		case "dellobos":
		case "delobos":
			return "delobo";
		case "skinner":
		case "skinnerbrothers":
		case "skinnerbros":
			return "skinners";
		case "murfreebrood":
		case "murfrees":
			return "murfree";
		case "laramiegang":
			return "laramie";
		default:
			return text;
		}
	}

	private static bool IsWarPhase(string p)
	{
		if (p == null)
		{
			return false;
		}
		p = p.Trim().ToLowerInvariant();
		switch (p)
		{
		default:
			return p == "active";
		case "war":
		case "war-declared":
		case "declared":
			return true;
		}
	}

	public static bool Find(string text, string gang, out float mult, out int cap, out int intensity, out string phase)
	{
		mult = 0f;
		cap = -1;
		intensity = -1;
		phase = null;
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(gang))
		{
			return false;
		}
		string text2 = NormGang(gang);
		if (text2.Length == 0)
		{
			return false;
		}
		string[] array = text.Replace("\r", "\n").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i].Trim();
			if (!text3.StartsWith("WS|", StringComparison.Ordinal))
			{
				continue;
			}
			string[] array2 = text3.Split('|');
			if (array2.Length >= 5 && !(NormGang(array2[3]) != text2) && IsWarPhase(array2[4]))
			{
				phase = array2[4].Trim();
				if (array2.Length > 5 && int.TryParse(array2[5].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					intensity = result;
				}
				if (array2.Length > 7 && float.TryParse(array2[7].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && result2 > 0f)
				{
					mult = ((result2 < 1f) ? 1f : ((result2 > 4f) ? 4f : result2));
				}
				if (array2.Length > 8 && int.TryParse(array2[8].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					cap = result;
				}
				return true;
			}
		}
		return false;
	}

	public static string MirrorLines(string file)
	{
		if (string.IsNullOrEmpty(file))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		int startIndex = 0;
		while (true)
		{
			int num = file.IndexOf("WS|", startIndex, StringComparison.Ordinal);
			if (num < 0)
			{
				break;
			}
			int i;
			for (i = num; i < file.Length && file[i] != '"' && file[i] != '\n' && file[i] != '\r' && file[i] != ',' && file[i] != ']'; i++)
			{
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append(file, num, i - num);
			startIndex = i;
		}
		return stringBuilder.ToString();
	}

	public static int WarFromText(string text, string gang, bool multFromGangWar2, out float mult, out string why)
	{
		mult = 0f;
		if (!Find(text, gang, out var mult2, out var cap, out var intensity, out var phase))
		{
			why = "no war line for " + NormGang(gang);
			return -1;
		}
		if (multFromGangWar2 && mult2 > 0f)
		{
			mult = mult2;
		}
		why = NormGang(gang) + " " + phase + " (GangWar2 intensity " + intensity + ", mult " + ((mult2 > 0f) ? mult2.ToString("0.##", CultureInfo.InvariantCulture) : "?") + ", GangWar2 cap " + cap + " ignored: Nemesis max squad / field cap win)";
		return 100;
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

	public static void ParseInto(string[] lines, out bool fix, out bool mirror, out bool multFromGangWar2)
	{
		fix = true;
		mirror = true;
		multFromGangWar2 = true;
		if (lines == null)
		{
			return;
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
				flag = text.StartsWith("[CrewThreat]", StringComparison.OrdinalIgnoreCase);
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
				if (num2 > 0)
				{
					string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
					string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					switch (text2)
					{
					case "warlinkfix":
						fix = !Off(text3);
						break;
					case "warlinkmirror":
						mirror = !Off(text3);
						break;
					case "warmultfrom":
						multFromGangWar2 = text3 != "nemesis";
						break;
					}
				}
			}
		}
	}
}
