using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

// 0.7.530 (Mike 13 Dec 01:07-01:09 Q3/Q4/Q5: "it needs to have subsections ffs that are colapsible", "why the fuck is it so
// bright", "same for all of this should have subsections collaspibles"). Every F2 list (all tabs and sub-pages) folds by its
// own section headers ("-- Crew --", "What they remember:", "History with them", ...). A header is a row you can pick:
// Enter opens or closes it, and it shows how many rows it hides. Rows above the first header always show. Lists of 12 rows
// or fewer are not folded. Sections start closed; what you open stays open until you close it. Identical lines in a
// section are merged into one with "(x3)". Panel text is a touch darker so only the selected row stands out.
// Kill switches: Outfit.ini FoldSections=false, DarkerHub=false.
internal static class MenuFold07530
{
	public static bool On = true;

	public static bool Darker = true;

	public static int MinRows = 12;

	private static readonly HashSet<string> _open = new HashSet<string>();

	public static bool IsHeader(MenuItem r)
	{
		if (r == null || r.Act != null || r.Sub != null || string.IsNullOrEmpty(r.Label) || r.Key == "back" || r.Key == "none")
		{
			return false;
		}
		string k = r.Key ?? "";
		string l = r.Label.Trim();
		if (k.Contains(":h:") || k.EndsWith(":h") || k.EndsWith("hdr"))
		{
			return true;
		}
		if (l.StartsWith("-- ") || l.StartsWith("== "))
		{
			return true;
		}
		if (l.StartsWith("History with them"))
		{
			return true;
		}
		return !r.Label.StartsWith(" ") && l.EndsWith(":") && l.Length <= 48;
	}

	private static string Title(string label)
	{
		string t = label.Trim().Trim('-', '=', ' ').TrimEnd(':').Trim();
		int p = t.IndexOf(" (", StringComparison.Ordinal);
		if (p > 0 && t.StartsWith("History with them"))
		{
			t = t.Substring(0, p);
		}
		int c = t.IndexOf(": ", StringComparison.Ordinal);
		if (c > 0 && t.StartsWith("History with them"))
		{
			t = t.Substring(0, c);
		}
		return t;
	}

	public static List<MenuItem> Apply(string scope, List<MenuItem> rows, Action refresh)
	{
		if (!On || rows == null || rows.Count <= MinRows)
		{
			return rows;
		}
		if (!rows.Any(IsHeader))
		{
			return rows;
		}
		MenuItem back = (rows[rows.Count - 1].Key == "back") ? rows[rows.Count - 1] : null;
		if (back != null)
		{
			rows = rows.GetRange(0, rows.Count - 1);
		}
		List<MenuItem> outRows = new List<MenuItem>(rows.Count + 1);
		int i = 0;
		while (i < rows.Count && !IsHeader(rows[i]))
		{
			outRows.Add(rows[i]);
			i++;
		}
		while (i < rows.Count)
		{
			MenuItem h = rows[i];
			i++;
			List<MenuItem> kids = new List<MenuItem>();
			while (i < rows.Count && !IsHeader(rows[i]))
			{
				kids.Add(rows[i]);
				i++;
			}
			kids = Merge(kids);
			string title = Title(h.Label);
			string extra = "";
			if (kids.Count == 0)
			{
				if (h.Label.Contains(": "))
				{
					outRows.Add(h);
				}
				continue;
			}
			string tag = (scope ?? "") + "|" + title;
			bool open = _open.Contains(tag);
			string lt = h.Label.Trim();
			int cut = lt.IndexOf(": ", StringComparison.Ordinal);
			if (cut > 0 && cut + 2 < lt.Length && !lt.EndsWith(":"))
			{
				extra = " - " + lt.Substring(cut + 2);
			}
			MenuItem hr = MenuItem.Row(h.Key ?? ("fold:" + title), (open ? "[-] " : "[+] ") + title + (open ? "" : (" (" + kids.Count + ")")) + extra, open ? "Enter: close" : "Enter: open", true, null, null);
			hr.Stay = true;
			hr.Full = h.Full ?? h.Label;
			hr.Act = delegate
			{
				if (!_open.Remove(tag))
				{
					_open.Add(tag);
				}
			};
			outRows.Add(hr);
			if (open)
			{
				outRows.AddRange(kids);
			}
		}
		if (back != null)
		{
			outRows.Add(back);
		}
		return outRows;
	}

	private static List<MenuItem> Merge(List<MenuItem> kids)
	{
		List<MenuItem> r = new List<MenuItem>(kids.Count);
		int j = 0;
		while (j < kids.Count)
		{
			MenuItem a = kids[j];
			int n = 1;
			while (j + n < kids.Count && a.Info && kids[j + n].Info && kids[j + n].Label == a.Label && kids[j + n].Detail == a.Detail)
			{
				n++;
			}
			if (n > 1)
			{
				MenuItem m = MenuItem.InfoRow(a.Key, a.Label + " (x" + n + ")", a.Detail);
				m.Full = a.Full;
				r.Add(m);
			}
			else
			{
				r.Add(a);
			}
			j += n;
		}
		return r;
	}
}
