using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class SquadHit
{
	public static long TravelMin(double km, SquadHitCfg c)
	{
		return (long)Math.Max(c.MinMinutes, Math.Min(c.MaxMinutes, Math.Round(Math.Max(0.0, km) * c.MinPerKm)));
	}

	public static long ArriveAfter(long travel)
	{
		return Math.Max(1L, travel / 2);
	}

	public static int WinChance(int men, double avgLoyalty, int rivalShare, bool camp, bool near, SquadHitCfg c)
	{
		double w = (double)(c.WinBase + c.WinPerMan * Math.Max(0, men)) + (double)c.WinPerLoyalty10 * (avgLoyalty - 50.0) / 10.0 - (double)(c.WinPerShare10 * Math.Max(0, Math.Min(100, rivalShare))) / 10.0 - (double)(camp ? c.CampMinus : 0) + (double)(near ? c.NearBonus : 0);
		return (int)Math.Max(c.WinMin, Math.Min(c.WinMax, Math.Round(w)));
	}

	public static bool Won(int chance, int roll)
	{
		if (roll >= 0)
		{
			return roll < chance;
		}
		return false;
	}

	public static string Fate(bool won, int roll, SquadHitCfg c)
	{
		int d = (won ? c.WinDeathPct : c.LossDeathPct);
		int h = (won ? c.WinHurtPct : c.LossHurtPct);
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

	public static int Loot(bool won, int roll, bool camp, int menBack, SquadHitCfg c)
	{
		if (!won || menBack <= 0)
		{
			return 0;
		}
		int span = Math.Max(0, c.LootMax - c.LootMin);
		return c.LootMin + span * Math.Max(0, Math.Min(99, roll)) / 99 + (camp ? c.CampLootBonus : 0);
	}

	public static string Why(bool enabled, bool busy, int ableAtCamp, long cooldownLeftMin, bool hasTargets, SquadHitCfg c)
	{
		if (!enabled)
		{
			return "hit squads are off (SquadHit.Enabled=false)";
		}
		if (busy)
		{
			return "a squad is already out on a hit";
		}
		if (cooldownLeftMin > 0)
		{
			return "the boys need a rest: next hit in ~" + Math.Max(1L, (cooldownLeftMin + 59) / 60) + "h";
		}
		if (ableAtCamp < c.MinMen)
		{
			return "needs " + c.MinMen + " men of this squad at camp (" + ableAtCamp + " there)";
		}
		if (!hasTargets)
		{
			return "no rival town or known rival camp to hit";
		}
		return null;
	}

	public static List<string> Pick(IList<(string id, int loyalty, bool atCamp)> squad, SquadHitCfg c)
	{
		List<(string, int, bool)> i = new List<(string, int, bool)>();
		foreach (var k in squad)
		{
			if (k.atCamp && k.id != null)
			{
				i.Add(k);
			}
		}
		i.Sort(((string id, int loyalty, bool atCamp) a, (string id, int loyalty, bool atCamp) b) => (b.loyalty == a.loyalty) ? string.CompareOrdinal(a.id, b.id) : b.loyalty.CompareTo(a.loyalty));
		List<string> r = new List<string>();
		foreach (var j in i)
		{
			if (r.Count >= c.MaxMen)
			{
				break;
			}
			r.Add(j.Item1);
		}
		if (r.Count < c.MinMen)
		{
			return new List<string>();
		}
		return r;
	}

	public static string Label(string target, string gangName, int share, bool camp, double km, int win, SquadHitCfg c)
	{
		return "Hit " + target + " (" + (string.IsNullOrEmpty(gangName) ? "rivals" : gangName) + (camp ? ", their camp" : (", " + share + "%")) + ")";
	}

	public static string Detail(double km, int win, SquadHitCfg c)
	{
		return "~" + Math.Max(1L, (TravelMin(km, c) + 59) / 60) + "h, win ~" + win + "%";
	}

	public static string Result(string squad, string target, bool won, int loot, IList<string> dead, IList<string> hurt, bool near)
	{
		string s = squad + (won ? (" hit " + target + " and won") : (" hit " + target + " and were driven off")) + (near ? " (you were there)" : "");
		if (loot > 0)
		{
			s = s + ", $" + loot + " to the Purse";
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
}
