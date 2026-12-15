using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class OnePanel
{
	public static bool DrawOld(bool panelOpen, bool menuOpen, bool enabled)
	{
		if (panelOpen)
		{
			return !(enabled && menuOpen);
		}
		return false;
	}

	public static int TabFor(string section)
	{
		return section switch
		{
			"Gang" => 0, 
			"Turf" => 1, 
			"Districts" => 1, 
			"Leads" => 2, 
			"Reports" => 3, 
			"Ledger" => 4, 
			_ => -1, 
		};
	}

	public static List<string> Clean(IEnumerable<string> lines)
	{
		List<string> R = new List<string>();
		bool first = true;
		if (lines == null)
		{
			return R;
		}
		foreach (string l0 in lines)
		{
			if (first)
			{
				first = false;
				if (l0 != null && l0.StartsWith("OUTFIT  -  ", StringComparison.Ordinal))
				{
					continue;
				}
			}
			if (string.IsNullOrWhiteSpace(l0))
			{
				continue;
			}
			string i = l0.Trim();
			if (i.IndexOf("on the right", StringComparison.OrdinalIgnoreCase) < 0 && i.IndexOf("on the left", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (i.EndsWith("    (Ledger tab)", StringComparison.Ordinal))
				{
					i = i.Substring(0, i.Length - 14).TrimEnd();
				}
				R.Add(i);
			}
		}
		return R;
	}

	public static string Title(string section)
	{
		return section switch
		{
			"Ledger" => "Overview (ledger summary)", 
			"Leads" => "Overview (all leads)", 
			"Turf" => "Overview (here and your ground)", 
			"Gang" => "Overview (purse, renown, roster)", 
			_ => "Overview", 
		};
	}
}
