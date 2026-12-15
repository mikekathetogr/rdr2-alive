using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class ParleyTrade
{
	public static Dictionary<string, string> Kv(string row)
	{
		Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrEmpty(row))
		{
			return d;
		}
		string[] array = row.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0)
			{
				d[part.Substring(0, eq).Trim()] = part.Substring(eq + 1).Trim();
			}
		}
		return d;
	}

	private static int I(Dictionary<string, string> d, string k)
	{
		if (!d.TryGetValue(k, out var s) || !int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
		{
			return 0;
		}
		return v;
	}

	public static int MaxTier(int hisRank)
	{
		return Math.Max(2, Math.Min(4, 2 + Math.Max(0, hisRank)));
	}

	public static int Price(string kind, int tier, int hisRank, double standing, TradeCfg c)
	{
		double b = ((kind == "boss") ? c.BossDollars : ((kind == "lt") ? c.LtDollars : c.CaravanDollars));
		double t = ((kind == "caravan") ? 1.0 : (0.75 + 0.25 * (double)Math.Max(1, Math.Min(4, tier))));
		double r = 1.0 + (double)(c.RankStep * (float)Math.Max(0, Math.Min(3, hisRank)));
		double s = Math.Max(0.5, Math.Min(1.5, 1.0 - standing / (double)Math.Max(1f, c.StandingDiv)));
		return Math.Max(1, (int)Math.Round(b * t * r * s));
	}

	public static int LieChance(int bravery, int hisRank, double standing, bool handsUp, bool outnumbered, TradeCfg c)
	{
		double v = (double)(c.LieBase + ((bravery >= 2) ? c.LieBrave : ((bravery <= 0) ? (-c.LieCoward) : 0)) + c.LieRank * Math.Max(0, Math.Min(3, hisRank))) - standing / 5.0 - (double)(handsUp ? c.LieHandsUp : 0) - (double)(outnumbered ? c.LieOutnumbered : 0);
		return Math.Max(c.LieMin, Math.Min(c.LieMax, (int)Math.Round(v)));
	}

	public static bool Lies(int chance, int roll)
	{
		if (roll >= 0)
		{
			return roll < chance;
		}
		return false;
	}

	public static List<TradeLead> Leads(string gang, string hierarchy, string caravans, int hisRank, double standing, int purse, TradeCfg c, int maxLts = 2)
	{
		List<TradeLead> L = new List<TradeLead>();
		int maxT = MaxTier(hisRank);
		int lts = 0;
		bool boss = false;
		string[] array = (hierarchy ?? "").Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			Dictionary<string, string> d = Kv(array[i]);
			if (!d.TryGetValue("id", out var id) || string.IsNullOrEmpty(id))
			{
				continue;
			}
			string r;
			string role = (d.TryGetValue("role", out r) ? r : "");
			if ((role != "boss" && role != "lieutenant") || (role == "lieutenant" && lts >= maxLts))
			{
				continue;
			}
			if (role == "boss")
			{
				if (boss)
				{
					continue;
				}
				boss = true;
			}
			else
			{
				lts++;
			}
			string a;
			bool num = !d.TryGetValue("alive", out a) || a != "false";
			int known = I(d, "tier");
			string bn;
			string who = ((d.TryGetValue("believedName", out bn) && bn.Length > 0 && I(d, "believed") >= 2) ? bn : ((role == "boss") ? "their boss" : "a lieutenant"));
			TradeLead t2 = new TradeLead
			{
				Kind = ((role == "boss") ? "boss" : "lt"),
				TargetId = id,
				Role = role,
				Name = who,
				Tier = Math.Min(4, known + 1)
			};
			t2.Price = Price(t2.Kind, t2.Tier, hisRank, standing, c);
			t2.Label = "Where " + ((role == "boss") ? "the boss" : who) + " is";
			t2.Detail = "$" + t2.Price + "  -  " + TierWord(t2.Tier);
			if (!num)
			{
				t2.Why = "he's dead";
			}
			else if (known >= 4)
			{
				t2.Why = "you already know where he sleeps";
			}
			else if (t2.Tier > maxT)
			{
				t2.Why = "this man doesn't know more (tier " + maxT + ")";
			}
			else if (purse < t2.Price)
			{
				t2.Why = "you have $" + purse + ", it costs $" + t2.Price;
			}
			L.Add(t2);
		}
		int ci = 0;
		array = (caravans ?? "").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] f = array[i].Split(',');
			if (f.Length >= 5 && string.Equals(f[2], gang, StringComparison.OrdinalIgnoreCase))
			{
				if (ci++ >= 1)
				{
					break;
				}
				string route = f[3];
				string[] ft = route.Split(new string[1] { "->" }, StringSplitOptions.None);
				double prog = 0.0;
				double.TryParse(f[4], NumberStyles.Float, CultureInfo.InvariantCulture, out prog);
				TradeLead t = new TradeLead
				{
					Kind = "caravan",
					TargetId = f[0],
					Tier = 0
				};
				t.Price = Price("caravan", 0, hisRank, standing, c);
				t.Label = "When their wagon rolls";
				t.Detail = "$" + t.Price + "  -  a caravan time";
				t.CaravanText = CaravanTruth(f[1], (ft.Length == 2) ? ft[0] : route, (ft.Length == 2) ? ft[1] : "", prog);
				t.CaravanLie = CaravanLie((ft.Length == 2) ? ft[0] : route, (ft.Length == 2) ? ft[1] : "");
				if (purse < t.Price)
				{
					t.Why = "you have $" + purse + ", it costs $" + t.Price;
				}
				L.Add(t);
			}
		}
		return L;
	}

	public static string TierWord(int t)
	{
		if (t > 1)
		{
			return t switch
			{
				3 => "what he looks like", 
				2 => "his name", 
				_ => "where he sleeps, his guards", 
			};
		}
		return "where he drinks";
	}

	public static string CaravanTruth(string state, string from, string to, double prog)
	{
		string s = (state ?? "").ToLowerInvariant();
		if (s.Contains("sched") || s.Contains("wait") || prog <= 0.001)
		{
			return "their wagon leaves " + from + " for " + to + " next";
		}
		return "their wagon is on the road " + from + " to " + to + " now (about " + (int)Math.Round(Math.Max(0.0, Math.Min(1.0, prog)) * 100.0) + "% along)";
	}

	public static string CaravanLie(string from, string to)
	{
		return "their wagon goes " + (string.IsNullOrEmpty(to) ? "the other way" : (to + " to " + from)) + " at dawn";
	}
}
