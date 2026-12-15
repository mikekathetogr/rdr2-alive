using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class CrewFavour
{
	public static long TravelMin(double km, CrewJobCfg c)
	{
		return (long)Math.Max(c.MinMinutes, Math.Min(c.MaxMinutes, Math.Round(Math.Max(0.0, km) * c.MinPerKm)));
	}

	public static long ArriveAfter(long travel)
	{
		return SquadHit.ArriveAfter(travel);
	}

	public static int Risk(int qRisk, int guards, bool gang)
	{
		if (qRisk > 0)
		{
			return Math.Min(95, qRisk);
		}
		return Math.Max(5, Math.Min(80, guards * 12 + (gang ? 15 : 0) + 10));
	}

	public static int WinChance(int men, double avgLoyalty, int risk, bool near, CrewJobCfg c)
	{
		double w = (double)(c.WinBase + c.WinPerMan * Math.Max(0, men)) + (double)c.WinPerLoyalty10 * (avgLoyalty - 50.0) / 10.0 - c.RiskWeight * (double)Math.Max(0, Math.Min(95, risk)) + (double)(near ? c.NearBonus : 0);
		return (int)Math.Max(c.WinMin, Math.Min(c.WinMax, Math.Round(w)));
	}

	public static int HowMany(IList<int> loyaltiesRanked, int risk, CrewJobCfg c)
	{
		int have = Math.Min(c.MaxMen, loyaltiesRanked?.Count ?? 0);
		if (have < c.MinMen)
		{
			return 0;
		}
		for (int j = Math.Max(1, c.MinMen); j <= have; j++)
		{
			double sum = 0.0;
			for (int i = 0; i < j; i++)
			{
				sum += (double)loyaltiesRanked[i];
			}
			if (WinChance(j, sum / (double)j, risk, near: false, c) >= c.TargetWin)
			{
				return j;
			}
		}
		return have;
	}

	public static string Fate(bool won, int roll, int risk, CrewJobCfg c)
	{
		double i = 0.5 + (double)Math.Max(0, Math.Min(95, risk)) / 100.0;
		int d = (int)Math.Round((double)(won ? c.WinDeathPct : c.LossDeathPct) * i);
		int h = (int)Math.Round((double)(won ? c.WinHurtPct : c.LossHurtPct) * i);
		if (roll < d)
		{
			return "dead";
		}
		if (roll < d + h)
		{
			return "hurt";
		}
		return "ok";
	}

	public static int Thanks(bool won, int jobPay, int roll, CrewJobCfg c)
	{
		if (!won || jobPay > 0)
		{
			return 0;
		}
		return c.ThanksMin + Math.Max(0, c.ThanksMax - c.ThanksMin) * Math.Max(0, Math.Min(99, roll)) / 99;
	}

	public static string Why(bool enabled, bool busy, bool sendable, int ableAtCamp, long cooldownLeftMin, CrewJobCfg c)
	{
		if (!enabled)
		{
			return "crew favours are off (CrewFavour.Enabled=false)";
		}
		if (!sendable)
		{
			return "you have to do this one yourself";
		}
		if (busy)
		{
			return "your men are already out on a favour";
		}
		if (cooldownLeftMin > 0)
		{
			return "the boys need a rest: next in ~" + Math.Max(1L, (cooldownLeftMin + 59) / 60) + "h";
		}
		if (ableAtCamp < Math.Max(1, c.MinMen))
		{
			return "needs " + Math.Max(1, c.MinMen) + " man at camp (" + ableAtCamp + " there)";
		}
		return null;
	}

	public static bool Sendable(string kind)
	{
		if (kind != "join" && kind != "rent" && kind != "doctor")
		{
			return kind != "feed";
		}
		return false;
	}

	public static string Detail(int men, double km, int win, CrewJobCfg c)
	{
		return men + ((men == 1) ? " man" : " men") + ", ~" + Math.Max(1L, (TravelMin(km, c) + 59) / 60) + "h, win ~" + win + "%";
	}

	public static string What(IList<string> names, string asker)
	{
		return "sent " + Join(names) + " to see to it for " + (string.IsNullOrWhiteSpace(asker) ? "them" : asker.Trim());
	}

	public static string Result(IList<string> names, string title, bool won, int purse, IList<string> dead, IList<string> hurt, bool near)
	{
		string s = Join(names) + (won ? (" got the " + title + " done") : (" botched the " + title)) + (near ? " (you were there)" : "");
		if (purse > 0)
		{
			s = s + ", $" + purse + " to the Purse";
		}
		if (dead != null && dead.Count > 0)
		{
			s = s + "; dead: " + string.Join(", ", dead);
		}
		if (hurt != null && hurt.Count > 0)
		{
			s = s + "; hurt: " + string.Join(", ", hurt);
		}
		return s + ".";
	}

	public static string Join(IList<string> n)
	{
		if (n == null || n.Count == 0)
		{
			return "your men";
		}
		if (n.Count == 1)
		{
			return n[0];
		}
		List<string> head = new List<string>(n);
		head.RemoveAt(head.Count - 1);
		return string.Join(", ", head.ToArray()) + " and " + n[n.Count - 1];
	}
}
