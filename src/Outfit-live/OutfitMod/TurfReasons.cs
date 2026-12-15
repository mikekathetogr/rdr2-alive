using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class TurfReasons
{
	public static long Left(long startMin, long durMin, long nowMin)
	{
		if (startMin > 0)
		{
			return Math.Max(0L, startMin + durMin - nowMin);
		}
		return 0L;
	}

	public static string Span(long mins)
	{
		if (mins < 2880)
		{
			if (mins < 60)
			{
				return "<1h";
			}
			return mins / 60 + "h";
		}
		return mins / 1440 + "d";
	}

	public static string Ago(long startMin, long nowMin)
	{
		return Span(Math.Max(0L, nowMin - startMin)) + " ago";
	}

	public static CalmReason PushedOut(string gang, long wonMin, long nowMin, long durMin)
	{
		long i = Left(wonMin, durMin, nowMin);
		if (i <= 0)
		{
			return null;
		}
		return new CalmReason("pushed", "you pushed the " + gang + " out " + Ago(wonMin, nowMin) + " (" + Span(i) + " left)", i);
	}

	public static CalmReason Holding(string gang, string man, long takenMin, long nowMin, long durMin)
	{
		long i = Left(takenMin, durMin, nowMin);
		if (i <= 0)
		{
			return null;
		}
		return new CalmReason("holding", "you hold " + (string.IsNullOrEmpty(man) ? "one of their men" : (man + ", one of the " + gang)) + " (they wait " + Span(i) + " more)", i);
	}

	public static CalmReason Tribute(string gang, long paidMin, long nowMin, long durMin)
	{
		long i = Left(paidMin, durMin, nowMin);
		if (i <= 0)
		{
			return null;
		}
		return new CalmReason("tribute", "tribute paid to the " + gang + " " + Ago(paidMin, nowMin) + " (" + Span(i) + " left)", i);
	}

	public static CalmReason Family(string gang, long untilMin, long nowMin)
	{
		long i = Math.Max(0L, untilMin - nowMin);
		if (i <= 0)
		{
			return null;
		}
		return new CalmReason("family", "you warned their family (" + Span(i) + " left)", i);
	}

	public static CalmReason Best(IEnumerable<CalmReason> rs)
	{
		return (from r in (rs ?? new CalmReason[0]).Where((CalmReason r) => r != null).ToList()
			orderby r.LeftMin descending
			select r).FirstOrDefault();
	}

	public static string Stage(string nemStage, string ride, string pushScene)
	{
		if (!string.IsNullOrEmpty(ride) || pushScene == "ride")
		{
			return "RAID";
		}
		if (pushScene != null && pushScene.StartsWith("press"))
		{
			return "leaning";
		}
		string s = (nemStage ?? "").Trim().ToLowerInvariant();
		if (s.StartsWith("lean"))
		{
			return "leaning";
		}
		if (pushScene == "warn" || s.StartsWith("warn"))
		{
			return "warned";
		}
		if (pushScene == "look" || s.StartsWith("notic"))
		{
			return "noticed";
		}
		if (s.Length <= 0 || !(s != "-"))
		{
			return "quiet";
		}
		return s;
	}

	public static string Cell(string stage, CalmReason r, bool rivalHere)
	{
		if (r != null)
		{
			return stage + " - calm: " + Short(r);
		}
		if (!(stage == "quiet"))
		{
			return stage + " - no calm";
		}
		if (!rivalHere)
		{
			return "quiet - no rival here";
		}
		return "quiet - no calm, they can push";
	}

	public static string Short(CalmReason r)
	{
		if (r != null)
		{
			if (!(r.Kind == "pushed"))
			{
				if (!(r.Kind == "holding"))
				{
					if (!(r.Kind == "tribute"))
					{
						if (!(r.Kind == "family"))
						{
							return r.Text;
						}
						return "family warned, " + Span(r.LeftMin);
					}
					return "tribute, " + Span(r.LeftMin) + " left";
				}
				return "you hold their man, " + Span(r.LeftMin);
			}
			return "pushed out, " + Span(r.LeftMin) + " left";
		}
		return "";
	}

	public static bool HoldsScene(CalmReason r, string scene)
	{
		if (r != null)
		{
			if (scene != "ride")
			{
				if (!(r.Kind == "holding") && !(r.Kind == "tribute"))
				{
					return r.Kind == "family";
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public static bool WonCalm(long wonMin, long nowMin, int days)
	{
		return Left(wonMin, (long)days * 1440L, nowMin) > 0;
	}
}
