using System;
using System.Globalization;

namespace OutfitMod;

internal static class LawPower
{
	public static (bool on, long aboveSince) Step(bool on, long aboveSince, int me, long brokenUntil, long gm, LawPowerCfg c)
	{
		if (brokenUntil > gm)
		{
			return (on: false, aboveSince: 0L);
		}
		if (on)
		{
			if (me >= c.OffPct)
			{
				return (on: true, aboveSince: aboveSince);
			}
			return (on: false, aboveSince: (me >= c.OnPct) ? gm : 0);
		}
		if (me < c.OnPct)
		{
			return (on: false, aboveSince: 0L);
		}
		long since = ((aboveSince > 0) ? aboveSince : gm);
		return (on: gm - since >= (long)Math.Round(c.HoldDays * 1440.0), aboveSince: since);
	}

	public static double HeatAfter(double heat, double add, bool lawman, bool on, double threshold, LawPowerCfg c)
	{
		if (!on || lawman)
		{
			return heat + add;
		}
		double cap = Math.Max(0.0, threshold * c.CapFrac);
		double next = heat + add * c.HeatMult;
		if (!(heat >= cap))
		{
			return Math.Min(next, cap);
		}
		return heat;
	}

	public static int DelayMs(int baseMs, bool on, LawPowerCfg c)
	{
		if (!on)
		{
			return baseMs;
		}
		return (int)Math.Round((double)baseMs * Math.Max(1.0, c.DelayMult));
	}

	public static int PayCost(int baseDollars, bool on, LawPowerCfg c)
	{
		if (!on)
		{
			return baseDollars;
		}
		return Math.Max(1, (int)Math.Round((double)baseDollars * c.PayMult, MidpointRounding.AwayFromZero));
	}

	public static double PayCooldownDays(double baseDays, bool on, LawPowerCfg c)
	{
		if (!on)
		{
			return baseDays;
		}
		return Math.Min(baseDays, Math.Max(0.0, c.PayCooldownDays));
	}

	public static string Reason(string town, bool on, long aboveSince, int me, long brokenUntil, string brokeWhy, long gm, LawPowerCfg c, bool turfOnline)
	{
		if (!turfOnline)
		{
			if (!on)
			{
				return null;
			}
			return "law: yours in " + town + " but turf data is not loaded - no effect right now";
		}
		if (brokenUntil > gm)
		{
			return "law: turned on you in " + town + " - " + (string.IsNullOrEmpty(brokeWhy) ? "you crossed it" : brokeWhy) + " (" + Left(brokenUntil - gm) + " left)";
		}
		if (on)
		{
			return "law: bought in " + town + " - you hold " + me + "% (needs " + c.OnPct + "%, lost under " + c.OffPct + "% or if you kill a lawman here)";
		}
		if (me >= c.OnPct)
		{
			long need = (long)Math.Round(c.HoldDays * 1440.0) - (gm - ((aboveSince > 0) ? aboveSince : gm));
			return "law: " + town + " comes round in " + Left(Math.Max(1L, need)) + " if you keep " + c.OnPct + "% (you hold " + me + "%)";
		}
		return null;
	}

	public static string Tag(bool on, long brokenUntil, long gm)
	{
		if (brokenUntil <= gm)
		{
			if (!on)
			{
				return null;
			}
			return "law bought";
		}
		return "law turned";
	}

	public static string Left(long min)
	{
		if (min < 1440)
		{
			if (min < 60)
			{
				return Math.Max(1L, min) + "m";
			}
			return min / 60 + "h";
		}
		return ((double)min / 1440.0).ToString("0.#", CultureInfo.InvariantCulture) + "d";
	}
}
