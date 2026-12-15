using System;
using System.Text.RegularExpressions;

namespace OutfitMod;

internal static class KillToast07386
{
	public static bool KillToasts = true;

	public static bool HeadsUpToasts = true;

	public static bool WitnessToasts = true;

	public static bool OwnDeathToasts = true;

	public const string LogTag = "[KILLTOAST]";

	public const string KindKill = "kill";

	public const string KindHeads = "heads";

	public const string KindWitness = "witness";

	public const string KindOwnDeath = "owndeath";

	public static bool ScoreToasts = false;

	private static readonly Regex KillCountRx = new Regex("you killed \\d+ of theirs", RegexOptions.CultureInvariant);

	private static readonly Regex InAllRx = new Regex("^\\(\\d+ in all\\)", RegexOptions.CultureInvariant);

	public static bool Muted(string kind)
	{
		return kind switch
		{
			"kill" => !KillToasts, 
			"heads" => !HeadsUpToasts, 
			"witness" => !WitnessToasts, 
			"owndeath" => !OwnDeathToasts, 
			_ => false, 
		};
	}

	public static string TrimKillCount(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		Match i = KillCountRx.Match(text);
		if (!i.Success)
		{
			return text;
		}
		int end = i.Index + i.Length;
		int p;
		for (p = end; p < text.Length && text[p] == ' '; p++)
		{
		}
		if (p + 3 <= text.Length && string.CompareOrdinal(text, p, "in ", 0, 3) == 0)
		{
			for (p += 3; p < text.Length && text[p] != ';' && text[p] != '('; p++)
			{
			}
			end = p;
		}
		int q;
		for (q = end; q < text.Length && text[q] == ' '; q++)
		{
		}
		Match a = InAllRx.Match(text.Substring(q));
		if (a.Success)
		{
			end = q + a.Length;
		}
		string t = text.Substring(0, i.Index) + text.Substring(end);
		t = t.Replace(" - ; ", " - ").Replace("  ", " ").Trim();
		while (t.EndsWith("-", StringComparison.Ordinal) || t.EndsWith(";", StringComparison.Ordinal) || t.EndsWith(",", StringComparison.Ordinal))
		{
			t = t.Substring(0, t.Length - 1).TrimEnd();
		}
		while (t.StartsWith("-", StringComparison.Ordinal) || t.StartsWith(";", StringComparison.Ordinal))
		{
			t = t.Substring(1).TrimStart();
		}
		return t;
	}

	public static bool HasKillCount(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return KillCountRx.IsMatch(text);
		}
		return false;
	}

	public static string ScoreLine(string full)
	{
		return "[SCORETOAST] trimmed: " + full;
	}

	public static string MutedLine(string text)
	{
		return "[KILLTOAST] muted on-screen: " + text;
	}

	public static string CfgLine()
	{
		return "[KILLTOAST] cfg KillToasts=" + KillToasts + " HeadsUpToasts=" + HeadsUpToasts + " WitnessToasts=" + WitnessToasts + " OwnDeathToasts=" + OwnDeathToasts + ((KillToasts && HeadsUpToasts && WitnessToasts && OwnDeathToasts) ? " (= 0.7.385 on screen)" : "");
	}
}
