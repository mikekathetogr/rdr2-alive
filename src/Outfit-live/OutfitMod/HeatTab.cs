using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class HeatTab
{
	public const int Head = 0;

	public const int Body = 1;

	public const int Warn = 2;

	public const int Soft = 3;

	private static Dictionary<string, double> Pairs(string s)
	{
		Dictionary<string, double> D = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		string[] array = (s ?? "").Split(',');
		foreach (string p in array)
		{
			int c = p.IndexOf(':');
			if (c > 0 && double.TryParse(p.Substring(c + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
			{
				D[p.Substring(0, c).Trim()] = v;
			}
		}
		return D;
	}

	private static Dictionary<string, string> Kv(string row)
	{
		Dictionary<string, string> D = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string[] array = (row ?? "").Split(';');
		foreach (string p in array)
		{
			int e = p.IndexOf('=');
			if (e > 0)
			{
				D[p.Substring(0, e).Trim()] = p.Substring(e + 1).Trim();
			}
		}
		return D;
	}

	public static string Word(double grudge)
	{
		if (!(grudge >= 75.0))
		{
			if (!(grudge >= 50.0))
			{
				if (!(grudge >= 25.0))
				{
					if (!(grudge > 0.0))
					{
						return "no grudge";
					}
					return "remembers you";
				}
				return "sore";
			}
			return "out for you";
		}
		return "blood feud";
	}

	public static List<(string t, int kind)> Lines(string grudge, string tension, string alert, string squads, string revenge, string news, Func<string, string> name)
	{
		List<(string, int)> L = new List<(string, int)>();
		name = name ?? ((Func<string, string>)((string x) => x));
		Dictionary<string, double> g = Pairs(grudge);
		Dictionary<string, double> te = Pairs(tension);
		HashSet<string> al = new HashSet<string>(from x in (alert ?? "").Split(',')
			select x.Split(':')[0].Trim() into x
			where x.Length > 0
			select x, StringComparer.OrdinalIgnoreCase);
		L.Add(("Gangs and you", 0));
		double value;
		List<string> list = (from k in g.Keys.Union(te.Keys, StringComparer.OrdinalIgnoreCase)
			orderby (!g.TryGetValue(k, out value)) ? 0.0 : value descending
			select k).ToList();
		if (list.Count == 0)
		{
			L.Add(("  No gang holds anything against you yet.", 3));
		}
		foreach (string id in list)
		{
			g.TryGetValue(id, out var gv);
			te.TryGetValue(id, out var tv);
			L.Add(("  " + name(id) + ": grudge " + gv.ToString("0", CultureInfo.InvariantCulture) + " (" + Word(gv) + "), tension " + tv.ToString("0", CultureInfo.InvariantCulture) + (al.Contains(id) ? "  - HIGH ALERT" : ""), (!al.Contains(id) && !(gv >= 50.0)) ? 1 : 2));
		}
		List<Dictionary<string, string>> list2 = (from x in (squads ?? "").Split('\n')
			where x.Trim().Length > 0
			select x).Select(Kv).ToList();
		L.Add(("Hit squads", 0));
		if (list2.Count == 0)
		{
			L.Add(("  None coming that you know of.", 3));
		}
		foreach (Dictionary<string, string> item in list2)
		{
			item.TryGetValue("gang", out var gg2);
			item.TryGetValue("size", out var sz);
			item.TryGetValue("state", out var st2);
			item.TryGetValue("strikeDay", out var sd);
			item.TryGetValue("target", out var tg);
			L.Add(("  " + name(gg2 ?? "?") + ": " + (sz ?? "?") + " guns, " + (st2 ?? "?") + (string.IsNullOrEmpty(sd) ? "" : (", strike day " + sd)) + (string.IsNullOrEmpty(tg) ? "" : (" - target " + tg)), 2));
		}
		List<Dictionary<string, string>> rv = (from x in (revenge ?? "").Split('\n')
			where x.Trim().Length > 0
			select x).Select(Kv).ToList();
		if (rv.Count > 0)
		{
			L.Add(("Vendettas", 0));
			foreach (Dictionary<string, string> item2 in rv)
			{
				item2.TryGetValue("gang", out var gg);
				item2.TryGetValue("victim", out var vi);
				item2.TryGetValue("avenger", out var av);
				item2.TryGetValue("state", out var st);
				item2.TryGetValue("due", out var du);
				L.Add(("  " + (av ?? "someone") + " (" + name(gg ?? "?") + ") wants you for " + (vi ?? "?") + " - " + (st ?? "?") + (string.IsNullOrEmpty(du) ? "" : (", due day " + du)), 2));
			}
		}
		List<string> list3 = (from x in (news ?? "").Split('\n')
			where x.Trim().Length > 0
			select x).ToList();
		L.Add(("News", 0));
		if (list3.Count == 0)
		{
			L.Add(("  Nothing new.", 3));
		}
		foreach (string i in list3.Take(6))
		{
			L.Add(("  " + i.Trim(), 1));
		}
		return L;
	}
}
