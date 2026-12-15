using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class TownEcon
{
	public enum Loadout
	{
		Sidearm,
		LongGun,
		WellArmed
	}

	public const double Min = 0.0;

	public const double Max = 100.0;

	public const double Rest = 50.0;

	public const double DefaultDrift = 2.0;

	public const double HitDrop = 15.0;

	public const double LeanDrop = 8.0;

	public const double WarDrop = 6.0;

	public const double OwnedBump = 1.0;

	public const double PayBump = 0.5;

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

	public static double Of(double stored)
	{
		if (!(stored < 0.0))
		{
			return Clamp(stored);
		}
		return 50.0;
	}

	public static double Day(double now, double drift, bool storeHit, bool leaned, bool atWar, bool ownedWithDeals, bool paidOut)
	{
		double v = Of(now);
		double d = Math.Max(0.0, drift);
		if (v > 50.0)
		{
			v = Math.Max(50.0, v - d);
		}
		else if (v < 50.0)
		{
			v = Math.Min(50.0, v + d);
		}
		if (storeHit)
		{
			v -= 15.0;
		}
		if (leaned)
		{
			v -= 8.0;
		}
		if (atWar)
		{
			v -= 6.0;
		}
		if (ownedWithDeals)
		{
			v += 1.0;
		}
		if (paidOut)
		{
			v += 0.5;
		}
		return Clamp(v);
	}

	public static double Scale(double econ, double atZero = 0.5, double atFull = 1.5)
	{
		double t = Of(econ) / 100.0;
		return atZero + t * (atFull - atZero);
	}

	public static int ScaleCount(int baseN, double econ, int cap)
	{
		if (baseN <= 0)
		{
			return 0;
		}
		int i = (int)Math.Max(1.0, Math.Round((double)baseN * Scale(econ)));
		return Math.Max(1, Math.Min(Math.Max(1, cap), i));
	}

	public static Loadout Arms(double econ, double longAt = 35.0, double wellAt = 70.0)
	{
		double v = Of(econ);
		if (v >= wellAt)
		{
			return Loadout.WellArmed;
		}
		if (v >= longAt)
		{
			return Loadout.LongGun;
		}
		return Loadout.Sidearm;
	}

	public static int LongAmmo(Loadout a, int normal = 20, int rich = 40)
	{
		return a switch
		{
			Loadout.LongGun => Math.Max(0, normal), 
			Loadout.WellArmed => Math.Max(normal, rich), 
			_ => 0, 
		};
	}

	public static bool GivesLongGun(Loadout a)
	{
		return a != Loadout.Sidearm;
	}

	public static int ScalePay(int basePay, double econ)
	{
		if (basePay <= 0)
		{
			return 0;
		}
		return Math.Max(0, (int)Math.Round((double)basePay * Scale(econ)));
	}

	public static string Word(double econ)
	{
		double v = Of(econ);
		if (v < 25.0)
		{
			return "broke";
		}
		if (v < 40.0)
		{
			return "lean";
		}
		if (v < 60.0)
		{
			return "steady";
		}
		if (v < 80.0)
		{
			return "busy";
		}
		return "flush";
	}

	public static string Short(double econ)
	{
		return "E" + ((int)Math.Round(Of(econ))).ToString(CultureInfo.InvariantCulture);
	}

	public static string Line(string town, double econ)
	{
		return (string.IsNullOrEmpty(town) ? "Town" : town) + " " + Word(econ) + " (" + ((int)Math.Round(Of(econ))).ToString(CultureInfo.InvariantCulture) + ")";
	}

	public static string LedgerLine(IEnumerable<(string town, double v)> rows)
	{
		if (rows == null)
		{
			return "Town economy: steady.";
		}
		List<string> parts = new List<string>();
		foreach (var r in rows)
		{
			parts.Add(Line(r.town, r.v));
		}
		if (parts.Count != 0)
		{
			return "Town economy: " + string.Join(", ", parts);
		}
		return "Town economy: steady.";
	}
}
