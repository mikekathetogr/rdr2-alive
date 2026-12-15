using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace NemesisSystem;

internal static class HistoryFormat
{
	private const string Sep = "  |  ";

	private const string Mark = "\u0001";

	private static readonly string[] StatWords = new string[17]
	{
		"hate", "fear", "grudge", "anger", "cruelty", "loyalty", "humour", "humor", "greed", "pride",
		"nerve", "like", "tie", "fury", "camp", "family", "rank"
	};

	private static readonly Regex StatRx = new Regex("\\b(" + string.Join("|", StatWords) + ")\\s+(\\d+%?(?:/\\d+)?)(?:\\s*(?:->|to)\\s*(\\d+%?))?(?:\\s*\\((Resentful|Vengeful|Murderous)\\))?(?:\\s*\\(x(\\d+\\.\\d+)\\))?", RegexOptions.Compiled);

	private static readonly Regex MultRx = new Regex("\\(x(\\d+\\.\\d+)\\s*([^)]*)\\)", RegexOptions.Compiled);

	private static readonly Regex MoodRx = new Regex("\\(([a-z]+) (\\d+)\\)", RegexOptions.Compiled);

	private static readonly Regex LedgerRx = new Regex("^\\+(\\d+) (.+)$", RegexOptions.Compiled);

	private static readonly Dictionary<string, string> Answers = new Dictionary<string, string>
	{
		["holedup"] = "where the boss is holed up",
		["orders"] = "the outfit's orders",
		["wants"] = "what he's after",
		["bossnature"] = "what his boss is like",
		["threads"] = "what he's mixed up in",
		["catch"] = "when to catch his boss",
		["news"] = "the outfit's news",
		["stores"] = "where the outfit keeps its supplies",
		["past"] = "his past",
		["people"] = "who he knows",
		["bargain"] = "a deal",
		["worstgrudge"] = "who hates you most"
	};

	private static string Cap(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1);
		}
		return s;
	}

	private static string Tidy(string s)
	{
		return Regex.Replace(s ?? "", "\\s{2,}", " ").Trim().Trim(',', ';', '-', ' ')
			.Trim();
	}

	public static string Lay(string text, bool female = false)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (text.StartsWith("as a stranger: ", StringComparison.Ordinal))
		{
			return Ledger(text.Substring(15), female);
		}
		if (text.StartsWith("RANK ", StringComparison.Ordinal))
		{
			return text;
		}
		if (!StatRx.IsMatch(text) && !MultRx.IsMatch(text))
		{
			return text;
		}
		int num = text.IndexOf(": ", StringComparison.Ordinal);
		int num2 = text.IndexOf(" - ", StringComparison.Ordinal);
		int num3 = text.IndexOf(" (", StringComparison.Ordinal);
		int num4 = ((num >= 0) ? num : num2);
		if (num4 < 0 && num3 >= 0 && StatRx.IsMatch(text.Substring(num3)))
		{
			num4 = num3;
		}
		string text2;
		string text3;
		if (num4 < 0)
		{
			num4 = StatRx.Match(text).Index;
			text2 = text.Substring(0, num4);
			text3 = text.Substring(num4);
		}
		else
		{
			text2 = text.Substring(0, num4);
			text3 = text.Substring(num4 + ((num4 == num) ? 2 : ((num4 != num2) ? 1 : 3)));
		}
		text2 = Head(text2.TrimEnd());
		string text4 = null;
		int num5 = text3.IndexOf("; now wants: ", StringComparison.Ordinal);
		if (num5 >= 0)
		{
			text4 = "Now wants: " + text3.Substring(num5 + 13).Trim();
			text3 = text3.Substring(0, num5);
		}
		List<string> stats = new List<string>();
		List<string> mults = new List<string>();
		text3 = MultRx.Replace(text3, delegate(Match m)
		{
			string text9 = m.Groups[2].Value.Trim();
			mults.Add("x" + m.Groups[1].Value + ((text9.Length > 0) ? (": " + text9) : ""));
			return " ";
		});
		text3 = MoodRx.Replace(text3, (Match m) => (!StatWords.Contains(m.Groups[1].Value)) ? Add(stats, Cap(m.Groups[1].Value) + " " + m.Groups[2].Value) : m.Value);
		text3 = StatRx.Replace(text3, delegate(Match m)
		{
			string value2 = m.Groups[1].Value;
			string text7 = value2 switch
			{
				"humor" => "Humour", 
				"family" => "Family odds", 
				"camp" => "Camp odds", 
				_ => Cap(value2), 
			};
			string value3 = m.Groups[2].Value;
			string value4 = m.Groups[3].Value;
			string text8 = ((value4.Length > 0 && value4 != value3) ? (value3 + " -> " + value4) : ((value4.Length > 0) ? value4 : value3));
			if (m.Groups[4].Success)
			{
				text8 = text8 + " (" + m.Groups[4].Value + ")";
			}
			if (m.Groups[5].Success)
			{
				text8 = text8 + " (x" + m.Groups[5].Value + ")";
			}
			return Add(stats, text7 + " " + text8);
		});
		text3 = Regex.Replace(text3, "\u0001\\s*->|->\\s*\u0001", "\u0001").Replace("\u0001", " ");
		text3 = Regex.Replace(text3, "\\(\\s*[,\\s]*\\)", " ");
		text3 = Regex.Replace(text3, "\\(\\s*,\\s*", "(");
		text3 = Regex.Replace(text3, "\\s*,\\s*\\)", ")");
		List<string> list = (from x in text3.Split(new string[2] { " - ", "  " }, StringSplitOptions.RemoveEmptyEntries).Select(Tidy)
			where x.Length > 0
			select x).ToList();
		string text5 = null;
		List<string> list2 = new List<string>();
		foreach (string item in list)
		{
			string text6 = ((item.StartsWith("(") && item.EndsWith(")")) ? item.Substring(1, item.Length - 2) : item);
			if (text6.StartsWith("answered ", StringComparison.Ordinal))
			{
				text6 = "told you " + string.Join(", ", from x in text6.Substring(9).Split(new string[1] { ", " }, StringSplitOptions.None)
					select (!Answers.TryGetValue(x, out var value)) ? x : value);
			}
			if (text5 == null && list2.Count == 0 && !item.StartsWith("("))
			{
				text5 = text6;
			}
			else
			{
				list2.Add(Cap(text6));
			}
		}
		List<string> list3 = new List<string> { (text5 != null) ? (text2 + ": " + text5) : text2 };
		list3.AddRange(stats);
		list3.AddRange(mults);
		list3.AddRange(list2);
		if (text4 != null)
		{
			list3.Add(text4);
		}
		return string.Join("  |  ", list3);
	}

	private static string Add(List<string> to, string s)
	{
		to.Add(s);
		return "\u0001";
	}

	private static string Head(string head)
	{
		if (head.StartsWith("MIND ", StringComparison.Ordinal))
		{
			head = head.Substring(5).ToUpperInvariant();
		}
		else if (head.StartsWith("FRIEND heard ", StringComparison.Ordinal) || head.StartsWith("KIN heard ", StringComparison.Ordinal))
		{
			head = "HEARD " + head.Substring(head.IndexOf(" heard ", StringComparison.Ordinal) + 7);
		}
		return Regex.Replace(head, "\\(([A-Z][a-z]+(?:[A-Z][a-z]+)+|[A-Z][a-z]+)\\)", (Match m) => "(" + Regex.Replace(m.Groups[1].Value, "(?<!^)([A-Z])", " $1").ToLowerInvariant() + ")");
	}

	private static string Ledger(string list, bool female)
	{
		List<(string what, int n, int sum)> list2 = new List<(string what, int n, int sum)>();
		string[] array = list.Split(new string[1] { ", " }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			Match match = LedgerRx.Match(text.Trim());
			if (!match.Success)
			{
				return "as a stranger: " + list;
			}
			string what = match.Groups[2].Value;
			int num = int.Parse(match.Groups[1].Value);
			int num2 = list2.FindIndex(((string what, int n, int sum) x) => x.what == what);
			if (num2 < 0)
			{
				list2.Add((what, 1, num));
			}
			else
			{
				list2[num2] = (what, list2[num2].Item2 + 1, list2[num2].Item3 + num);
			}
		}
		List<string> list3 = new List<string> { female ? "BEFORE SHE WAS YOUR NEMESIS" : "BEFORE HE WAS YOUR NEMESIS" };
		list3.AddRange(from x in list2
			orderby x.sum descending
			select string.Format("{0}{1} +{2}", Cap(x.what), (x.n > 1) ? $" x{x.n}" : "", x.sum));
		return string.Join("  |  ", list3);
	}

	public static string Separate(string shown)
	{
		if (string.IsNullOrEmpty(shown))
		{
			return shown;
		}
		shown = Regex.Replace(shown, "\\s+->\\s+", " -> ");
		return Regex.Replace(shown, "\\s{2,}", "  |  ").Trim();
	}
}
