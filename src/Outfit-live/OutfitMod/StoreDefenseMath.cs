using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace OutfitMod;

internal static class StoreDefenseMath
{
	public static StoreDefenseLiveDecision DecideLive(int defenders, int raiders, int raiderNerve, int dice, StoreDefenseTuning t = null)
	{
		if (t == null)
		{
			t = StoreDefenseTuning.Default;
		}
		if (defenders < 0)
		{
			defenders = 0;
		}
		if (raiders < 0)
		{
			raiders = 0;
		}
		if (raiders <= 0)
		{
			return StoreDefenseLiveDecision.Fight;
		}
		if (defenders <= raiders)
		{
			return StoreDefenseLiveDecision.Fight;
		}
		int nerve = raiderNerve;
		if (nerve < 0)
		{
			nerve = 0;
		}
		if (nerve > 100)
		{
			nerve = 100;
		}
		if (nerve >= t.BraveNerve)
		{
			return StoreDefenseLiveDecision.Fight;
		}
		int leave = t.LeaveBasePct + (defenders - raiders) * t.LeavePerExtraPct + (t.BraveNerve - nerve);
		if (leave < t.LeaveMinPct)
		{
			leave = t.LeaveMinPct;
		}
		if (leave > t.LeaveMaxPct)
		{
			leave = t.LeaveMaxPct;
		}
		int d = dice;
		if (d < 0)
		{
			d = 0;
		}
		if (d > 99)
		{
			d = 99;
		}
		if (d >= leave)
		{
			return StoreDefenseLiveDecision.Fight;
		}
		return StoreDefenseLiveDecision.BackOff;
	}

	public static double AwayScore(int defenderCount, double avgLoyalty, int raidStrength, int dice, StoreDefenseTuning t = null)
	{
		if (t == null)
		{
			t = StoreDefenseTuning.Default;
		}
		int num = ((defenderCount >= 0) ? defenderCount : 0);
		int raid = ((raidStrength >= 0) ? raidStrength : 0);
		double loy = avgLoyalty;
		if (loy < 0.0)
		{
			loy = 0.0;
		}
		if (loy > 100.0)
		{
			loy = 100.0;
		}
		int d = dice;
		if (d < 0)
		{
			d = 0;
		}
		if (d > 99)
		{
			d = 99;
		}
		return (double)num * (t.BasePerMan + loy / 100.0 * t.LoyaltyWeight) - (double)raid * t.RaidPerMan + (double)(d - 50) / 50.0 * t.DiceWeight;
	}

	public static StoreDefenseAwayResult ResolveAway(int defenderCount, double avgLoyalty, int raidStrength, int dice, StoreDefenseTuning t = null)
	{
		if (t == null)
		{
			t = StoreDefenseTuning.Default;
		}
		double score = AwayScore(defenderCount, avgLoyalty, raidStrength, dice, t);
		StoreDefenseOutcome o = ((defenderCount < 0 || defenderCount == 0) ? StoreDefenseOutcome.Overrun : ((!(score >= t.HeldMinScore)) ? ((!(score >= t.SkirmishMinScore)) ? StoreDefenseOutcome.Overrun : StoreDefenseOutcome.Skirmish) : StoreDefenseOutcome.Held));
		StoreDefenseAwayResult obj = new StoreDefenseAwayResult
		{
			Outcome = o,
			FreezeProtection = ShouldFreeze(o)
		};
		int loyaltyDip;
		switch (o)
		{
		default:
			loyaltyDip = t.OverrunLoyaltyDip;
			break;
		case StoreDefenseOutcome.Skirmish:
			loyaltyDip = t.SkirmishLoyaltyDip;
			break;
		case StoreDefenseOutcome.Held:
		case StoreDefenseOutcome.ScaredOff:
			loyaltyDip = 0;
			break;
		}
		obj.LoyaltyDip = loyaltyDip;
		obj.WoundCount = ((o != 0 && o != StoreDefenseOutcome.ScaredOff) ? 1 : 0);
		obj.Score = score;
		return obj;
	}

	public static bool ShouldFreeze(StoreDefenseOutcome o)
	{
		return o == StoreDefenseOutcome.Overrun;
	}

	public static long FreezeUntil(long gameMin, int days = 2)
	{
		if (days < 0)
		{
			days = 0;
		}
		return gameMin + (long)days * 1440L;
	}

	public static double AverageLoyalty(IEnumerable<int> loyalties)
	{
		if (loyalties == null)
		{
			return 50.0;
		}
		int i = 0;
		int sum = 0;
		foreach (int loyalty in loyalties)
		{
			int x = loyalty;
			if (x < 0)
			{
				x = 0;
			}
			if (x > 100)
			{
				x = 100;
			}
			sum += x;
			i++;
		}
		if (i == 0)
		{
			return 50.0;
		}
		return (double)sum / (double)i;
	}

	public static string ProtectionStatus(bool freeze)
	{
		if (!freeze)
		{
			return "Protection still pays.";
		}
		return "Storekeeper won't pay for 2 days.";
	}

	public static string OutcomeLabel(StoreDefenseOutcome o)
	{
		return o switch
		{
			StoreDefenseOutcome.Held => "Held", 
			StoreDefenseOutcome.ScaredOff => "Scared Off", 
			StoreDefenseOutcome.Skirmish => "Skirmish", 
			StoreDefenseOutcome.Overrun => "Overrun", 
			_ => o.ToString(), 
		};
	}

	public static string FormatNames(IList<string> names)
	{
		if (names == null || names.Count == 0)
		{
			return "";
		}
		List<string> clean = new List<string>();
		foreach (string j in names)
		{
			if (!string.IsNullOrWhiteSpace(j))
			{
				clean.Add(j.Trim());
			}
		}
		if (clean.Count == 0)
		{
			return "";
		}
		if (clean.Count == 1)
		{
			return clean[0];
		}
		if (clean.Count == 2)
		{
			return clean[0] + " and " + clean[1];
		}
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < clean.Count; i++)
		{
			if (i > 0)
			{
				sb.Append((i == clean.Count - 1) ? " and " : ", ");
			}
			sb.Append(clean[i]);
		}
		return sb.ToString();
	}

	public static string FormatReport(StoreDefenseReport r)
	{
		if (r == null)
		{
			return "Store defense: no report.";
		}
		string shop = (string.IsNullOrWhiteSpace(r.ShopName) ? "the store" : r.ShopName.Trim());
		string faction = (string.IsNullOrWhiteSpace(r.RaiderFaction) ? "raiders" : r.RaiderFaction.Trim());
		int i = ((r.DefenderNames != null) ? r.DefenderNames.Count : 0);
		string names = FormatNames(r.DefenderNames);
		string who = ((i == 0) ? "no defenders" : (i.ToString(CultureInfo.InvariantCulture) + " defender" + ((i == 1) ? "" : "s") + ((names.Length > 0) ? (" (" + names + ")") : "")));
		string extra = ((r.Outcome == StoreDefenseOutcome.ScaredOff) ? " No shots fired." : "");
		return "Store defense (" + (r.Away ? "away" : "in town") + ") at " + shop + ": " + who + " vs " + faction + ". Outcome: " + OutcomeLabel(r.Outcome) + "." + extra + " " + ProtectionStatus(r.FreezeProtection);
	}
}
