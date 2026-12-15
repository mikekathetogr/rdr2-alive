using System;

namespace OutfitMod;

internal static class ReportKinds
{
	public static string Classify(string body)
	{
		string t = (body ?? "").ToLowerInvariant();
		if (t.Length == 0)
		{
			return "news";
		}
		if (Has(t, "hitting the camp", "coming for", "coming at", "raid", "rode into", "shoot on sight", "ran off", "slipped off", "overrun", "took the", "sprung", "hit your man", "mean to hit"))
		{
			return "threat";
		}
		if (Has(t, "sheriff", "the law", "lawman", "witness", "bounty", "word got to", "told them what you did"))
		{
			return "law";
		}
		if (Has(t, "buried", "loyalty +", "held the camp", "ride with you", "won't forget", "rescued", "rides in", "your men", "job done", "crew"))
		{
			return "crew";
		}
		if (t.IndexOf('$') >= 0 || Has(t, "paid", "purse", "upkeep", "protection", "tribute", "opium", "businesses"))
		{
			return "money";
		}
		return "news";
	}

	private static bool Has(string t, params string[] ws)
	{
		foreach (string w in ws)
		{
			if (t.IndexOf(w, StringComparison.Ordinal) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public static int[] Color(string kind)
	{
		return kind switch
		{
			"money" => new int[3] { 235, 205, 125 }, 
			"crew" => new int[3] { 165, 225, 150 }, 
			"law" => new int[3] { 150, 185, 235 }, 
			"threat" => new int[3] { 238, 140, 120 }, 
			_ => new int[3] { 215, 205, 190 }, 
		};
	}

	public static string Tag(string kind)
	{
		return kind switch
		{
			"money" => "MONEY", 
			"crew" => "CREW", 
			"law" => "LAW", 
			"threat" => "TROUBLE", 
			_ => "NEWS", 
		};
	}

	public static void SplitStamp(string full, out string stamp, out string body)
	{
		stamp = "";
		body = full ?? "";
		if (body.StartsWith("Day ", StringComparison.Ordinal))
		{
			int e = body.IndexOf(":00  ", StringComparison.Ordinal);
			if (e > 0 && e < 14)
			{
				stamp = body.Substring(0, e + 3);
				body = body.Substring(e + 5).TrimStart();
			}
		}
	}
}
