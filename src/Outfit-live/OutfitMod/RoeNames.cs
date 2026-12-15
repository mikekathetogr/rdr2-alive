using System;

namespace OutfitMod;

internal static class RoeNames
{
	public static bool Enabled = true;

	public const string Neutralise = "NEUTRALISE THREATS";

	public const string Alive = "TAKE THEM ALIVE";

	public const string Capture = "CAPTURE BY ANY MEANS";

	public static string Of(int migrated)
	{
		return migrated switch
		{
			1 => "NEUTRALISE THREATS", 
			3 => "CAPTURE BY ANY MEANS", 
			_ => "TAKE THEM ALIVE", 
		};
	}

	public static string Label(int migrated)
	{
		return "ROE: " + Of(migrated);
	}

	public static string TieReason(int migrated)
	{
		return migrated switch
		{
			1 => "ROE NEUTRALISE THREATS: not tying him, the fight comes first", 
			3 => "ROE CAPTURE BY ANY MEANS: walking over to hogtie him now", 
			_ => "ROE TAKE THEM ALIVE: covering him, tie after the fight", 
		};
	}

	public static int ParseMode(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return -1;
		}
		string t = text.Trim().ToLowerInvariant();
		if (t.StartsWith("roe:"))
		{
			t = t.Substring(4).Trim();
		}
		int cut = t.IndexOf("  (9", StringComparison.Ordinal);
		if (cut >= 0)
		{
			t = t.Substring(0, cut).Trim();
		}
		switch (t)
		{
		case "take them alive":
		case "keep guns on them":
		case "roe_keep_guns_on":
			return 0;
		case "capture by any means":
		case "go straight for them":
		case "roe_go_straight":
			return 3;
		case "neutralise threats":
		case "ignore them, keep fighting":
		case "roe_ignore_keep_fighting":
			return 1;
		default:
			return -1;
		}
	}
}
