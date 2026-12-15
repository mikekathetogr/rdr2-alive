using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class RelLog
{
	public static string Key(string name, string district)
	{
		return ((name ?? "?").Trim() + "|" + (district ?? "?").Trim()).ToLowerInvariant();
	}

	public static RelRec Get(Dictionary<string, RelRec> all, string name, string district, bool create)
	{
		if (all == null)
		{
			return null;
		}
		string i = Key(name, district);
		if (all.TryGetValue(i, out var r) && r != null)
		{
			if (r.Lines == null)
			{
				r.Lines = new List<string>();
			}
			return r;
		}
		if (!create)
		{
			return null;
		}
		return all[i] = new RelRec
		{
			Key = i,
			Name = name,
			District = district
		};
	}

	public static void Add(RelRec r, string kind, double delta, string line, long day, string dateText, int maxLines = 8)
	{
		if (r != null)
		{
			switch (kind)
			{
			case "job":
				r.Jobs++;
				break;
			case "favor":
				r.Favors++;
				break;
			case "betrayal":
				r.Betrayals++;
				break;
			case "fail":
				r.Fails++;
				break;
			}
			r.Standing = Math.Max(-100.0, Math.Min(100.0, r.Standing + delta));
			if (day > 0)
			{
				r.LastDay = day;
			}
			if (r.Lines == null)
			{
				r.Lines = new List<string>();
			}
			r.Lines.Add((string.IsNullOrEmpty(dateText) ? "" : (dateText + ": ")) + line + ((delta != 0.0) ? (" (" + ((delta > 0.0) ? "+" : "") + delta.ToString("0.#", CultureInfo.InvariantCulture) + ")") : ""));
			while (r.Lines.Count > Math.Max(1, maxLines))
			{
				r.Lines.RemoveAt(0);
			}
		}
	}

	public static string Word(double s)
	{
		if (!(s <= -40.0))
		{
			if (!(s <= -10.0))
			{
				if (!(s < 10.0))
				{
					if (!(s < 40.0))
					{
						return "loyal";
					}
					return "friendly";
				}
				return "neutral";
			}
			return "wary of you";
		}
		return "hates you";
	}

	public static string Summary(RelRec r, string lastDate)
	{
		if (r != null)
		{
			return (r.Name ?? "?") + ": jobs " + r.Jobs + ", favors " + r.Favors + ", betrayals " + r.Betrayals + ((r.Fails > 0) ? (", let down " + r.Fails) : "") + ", standing " + ((r.Standing > 0.0) ? "+" : "") + Math.Round(r.Standing).ToString(CultureInfo.InvariantCulture) + " (" + Word(r.Standing) + ")" + (string.IsNullOrEmpty(lastDate) ? "" : (", last " + lastDate));
		}
		return "";
	}

	public static List<string> Recent(RelRec r, int n)
	{
		if (r?.Lines != null)
		{
			return r.Lines.Skip(Math.Max(0, r.Lines.Count - Math.Max(0, n))).Reverse().ToList();
		}
		return new List<string>();
	}

	public static string Greeting(RelRec r)
	{
		if (r == null || r.Jobs + r.Favors + r.Betrayals + r.Fails == 0)
		{
			return null;
		}
		if (r.Betrayals > 0 && r.Standing < 0.0)
		{
			return "I remember what you did. Don't make me regret this.";
		}
		if (r.Standing >= 40.0)
		{
			return "Good to see you again, friend.";
		}
		if (r.Jobs > 0)
		{
			return "You came through last time (" + r.Jobs + " job" + ((r.Jobs == 1) ? "" : "s") + ").";
		}
		return "Back again?";
	}

	public static List<RelRec> Top(Dictionary<string, RelRec> all, int n)
	{
		if (all != null)
		{
			return (from x in all.Values
				where x != null
				orderby x.LastDay descending, Math.Abs(x.Standing) descending
				select x).Take(Math.Max(0, n)).ToList();
		}
		return new List<RelRec>();
	}
}
