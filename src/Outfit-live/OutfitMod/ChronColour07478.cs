using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace OutfitMod;

// 0.7.478 (Mike 12 Dec 01:18 Q2 "chronicle could use some colour and idk character"): every Chronicle line was the same
// beige. Now each line takes a colour by what it is: deaths red, wounds orange, hostages / prisoners steel blue, money
// green, your own deeds gold, world news (army wagons, offers) grey. Runs of near-identical lines (e.g. three "Army wagon
// left Valentine for ..." in a row) fold into one line with "(+2 more like this)". The broken "?" arrow from the save
// ("Valentine ? Rhodes") reads "Valentine to Rhodes". Kill switch: Outfit.ini [Chronicle] Colour=false.
internal static class ChronColour07478
{
	public static bool On = true;

	private static readonly Regex Arrow = new Regex("(\\w) \\? (\\w)", RegexOptions.Compiled);

	public static string Clean(string s)
	{
		if (!On || string.IsNullOrEmpty(s))
		{
			return s;
		}
		return Arrow.Replace(s, "$1 to $2");
	}

	public static (int r, int g, int b) Colour(string kind, string text)
	{
		string t = text ?? "";
		if (t.StartsWith("You ", StringComparison.Ordinal) || t.StartsWith("You were", StringComparison.Ordinal) || t.Contains(" you "))
		{
			if (kind == "WOUND")
			{
				return (240, 140, 90);
			}
			return (240, 205, 110);
		}
		switch (kind)
		{
		case "DEATH":
			return (225, 95, 85);
		case "WOUND":
			return (230, 155, 95);
		case "HOSTAGE":
			return (130, 180, 225);
		case "LEDGER":
			return (140, 205, 125);
		case "WORLD":
			if (t.Contains("Army") || t.StartsWith("Scheduled", StringComparison.Ordinal))
			{
				return (160, 165, 180);
			}
			return (200, 195, 180);
		default:
			return (215, 205, 190);
		}
	}

	public static string FoldKey(ChronTab07384.Rec r)
	{
		string[] w = (r.Text ?? "").Split(' ');
		int n = Math.Min(w.Length, 5);
		return r.Kind + "|" + r.Place + "|" + string.Join(" ", w, 0, n);
	}

	// Adds folded, coloured rows for one day's records (already newest first).
	public static void AddRows(List<(string, float, int, int, int)> L, List<ChronTab07384.Rec> recs)
	{
		int i = 0;
		while (i < recs.Count)
		{
			ChronTab07384.Rec r = recs[i];
			string key = FoldKey(r);
			int j = i + 1;
			while (j < recs.Count && FoldKey(recs[j]) == key && recs[j].Day == r.Day)
			{
				j++;
			}
			int more = j - i - 1;
			var (cr, cg, cb) = Colour(r.Kind, r.Text);
			string line = r.Time + "  " + ((r.Place.Length > 0) ? (r.Place + ": ") : "") + Clean(r.Text) + ((more > 0) ? ("  (+" + more + " more like this)") : "");
			L.Add((line, 0.26f, cr, cg, cb));
			i = j;
		}
	}
}