using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class TownAlert
{
	public const double Min = 0.0;

	public const double Max = 100.0;

	public const double DefaultDecay = 8.0;

	public const double DefaultPayoffExtra = 12.0;

	public const double KillLocal = 12.0;

	public const double KillLaw = 20.0;

	public const double KillGang = 6.0;

	public const double HoldUp = 8.0;

	public const double Execution = 14.0;

	public const double Robbery = 10.0;

	public const double WitnessCoef = 0.15;

	public const double WitnessCap = 8.0;

	public static double Clamp(double v)
	{
		if (!(v < 0.0))
		{
			if (!(v > 100.0))
			{
				return v;
			}
			return 100.0;
		}
		return 0.0;
	}

	public static double Raise(double now, double basePts, int witnesses, double coef = 0.15, double cap = 8.0)
	{
		double w = 1.0 + Math.Min(Math.Max(0.0, cap), Math.Max(0, witnesses)) * Math.Max(0.0, coef);
		return Clamp(now + Math.Max(0.0, basePts) * w);
	}

	public static double Day(double now, double decay, bool paidOff, double payoffExtra)
	{
		double d = Math.Max(0.0, decay) + (paidOff ? Math.Max(0.0, payoffExtra) : 0.0);
		return Clamp(now - d);
	}

	public static string Word(double v)
	{
		if (v < 20.0)
		{
			return "calm";
		}
		if (v < 40.0)
		{
			return "uneasy";
		}
		if (v < 60.0)
		{
			return "watchful";
		}
		if (v < 80.0)
		{
			return "tense";
		}
		return "on edge";
	}

	public static string Short(double v)
	{
		return "A" + ((int)Math.Round(Clamp(v))).ToString(CultureInfo.InvariantCulture);
	}

	public static string Line(string town, double v)
	{
		return (string.IsNullOrEmpty(town) ? "Town" : town) + " " + ((int)Math.Round(Clamp(v))).ToString(CultureInfo.InvariantCulture) + " (" + Word(v) + ")";
	}

	public static double ReportMult(double alert, double minMult = 0.4)
	{
		double t = Clamp(alert) / 100.0;
		double min = Math.Max(0.15, Math.Min(1.0, minMult));
		return 1.0 - t * (1.0 - min);
	}

	public static int LawmenWanted(double alert, double startAt = 40.0, double twoAt = 80.0, int cap = 2)
	{
		if (alert < startAt)
		{
			return 0;
		}
		if (alert >= twoAt)
		{
			return Math.Min(cap, 2);
		}
		return Math.Min(cap, 1);
	}

	public static string Ledger(IEnumerable<(string town, double v)> rows)
	{
		if (rows == null)
		{
			return "Town alert: all calm.";
		}
		List<string> parts = new List<string>();
		foreach (var r in rows)
		{
			if (!(r.v < 1.0))
			{
				parts.Add(Line(r.town, r.v));
			}
		}
		if (parts.Count == 0)
		{
			return "Town alert: all calm.";
		}
		return "Town alert: " + string.Join(", ", parts);
	}

	public static double CrimePts(string kind)
	{
		switch ((kind ?? "").ToLowerInvariant())
		{
		case "law":
		case "lawman":
			return 20.0;
		case "civilian":
		case "townsman":
		case "local":
			return 12.0;
		case "gang man":
		case "gang":
			return 6.0;
		case "holdup":
		case "captured":
		case "hostage":
			return 8.0;
		case "exec":
		case "execution":
			return 14.0;
		case "rob":
		case "robbery":
			return 10.0;
		default:
			return 6.0;
		}
	}
}
