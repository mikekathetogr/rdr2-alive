using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class LedgerMenu
{
	public static readonly string[] Pages = new string[8] { "Today", "Protection", "Payers, law and caps", "Events and employers", "Crew arrests and self-heal", "Town alert", "Town economy", "Last days" };

	public static List<string> Wrap(string line, int width)
	{
		List<string> L = new List<string>();
		if (string.IsNullOrWhiteSpace(line))
		{
			return L;
		}
		width = Math.Max(10, width);
		string s = line.Trim();
		bool first = true;
		while (s.Length > 0)
		{
			int w = (first ? width : (width - 2));
			if (s.Length <= w)
			{
				L.Add((first ? "" : "  ") + s);
				break;
			}
			int cut = s.LastIndexOf(' ', w);
			if (cut <= 0)
			{
				cut = w;
			}
			L.Add((first ? "" : "  ") + s.Substring(0, cut).TrimEnd());
			s = s.Substring(cut).TrimStart();
			first = false;
		}
		return L;
	}

	public static List<MenuItem> Rows(string page, IEnumerable<string> lines, int width)
	{
		List<MenuItem> R = new List<MenuItem>();
		int i = 0;
		if (width <= 0)
		{
			foreach (string ln in lines)
			{
				if (!string.IsNullOrWhiteSpace(ln))
				{
					MenuItem it = MenuItem.Row(page + ":" + i++, ln.Trim(), null, on: true, null, null);
					it.Full = ln.Trim();
					R.Add(it);
				}
			}
		}
		else
		{
			foreach (string line in lines)
			{
				foreach (string w in Wrap(line, width))
				{
					R.Add(MenuItem.Row(page + ":" + i++, w, null, on: true, null, null));
				}
			}
		}
		if (R.Count == 0)
		{
			R.Add(MenuItem.InfoRow(page + ":none", "Nothing to show yet", null));
		}
		return R;
	}
}
