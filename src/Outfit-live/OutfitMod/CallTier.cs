using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

public static class CallTier
{
	public static bool Enabled = true;

	public static bool On;

	public const string WhyRiding = "already with you";

	public const string WhyPosted = "posted";

	public const string WhyEnroute = "riding to his post";

	public const string WhyComing = "already riding to you";

	public const string WhyRecover = "recovering from wounds";

	public const string WhyHeld = "held captive";

	public const string WhyNoModel = "not ready (no model yet)";

	public const string WhyFull = "the posse is full";

	public const string WhyNotSquad = "not in the squad";

	public static string Label(CallTierKind k)
	{
		return k switch
		{
			CallTierKind.All => "Call all", 
			CallTierKind.Squad => "Call squad", 
			_ => "Red alert", 
		};
	}

	public static bool TryKind(string s, out CallTierKind k)
	{
		k = CallTierKind.All;
		s = (s ?? "").Trim().ToLowerInvariant();
		switch (s)
		{
		case "squad":
			k = CallTierKind.Squad;
			return true;
		case "all":
		case "reserves":
			k = CallTierKind.All;
			return true;
		case "red":
		case "redalert":
		case "red-alert":
			k = CallTierKind.Red;
			return true;
		default:
			return false;
		}
	}

	public static string Judge(TierMan m, CallTierKind kind, string squad)
	{
		if (m == null)
		{
			return "missing";
		}
		if (kind == CallTierKind.Squad && (string.IsNullOrEmpty(squad) || m.Squad != squad))
		{
			return "not in the squad";
		}
		if (m.Riding)
		{
			return "already with you";
		}
		if (m.InPosse)
		{
			if (m.PosseMode == "post" && kind == CallTierKind.All)
			{
				return "posted";
			}
			return null;
		}
		if (!m.HasModel)
		{
			return "not ready (no model yet)";
		}
		switch (m.State)
		{
		case "home":
			return null;
		case "posted":
			if (kind != CallTierKind.All)
			{
				return null;
			}
			return "posted";
		case "enroute":
			if (kind != CallTierKind.All)
			{
				return null;
			}
			return "riding to his post";
		case "coming":
			return "already riding to you";
		case "recovering":
			return "recovering from wounds";
		case "held":
			return "held captive";
		case "posse":
			return "already with you";
		case "dead":
			return "dead";
		default:
			return "busy (" + (m.State ?? "?") + ")";
		}
	}

	public static TierPlan Make(IEnumerable<TierMan> men, CallTierKind kind, string squad, int slots)
	{
		TierPlan p = new TierPlan
		{
			Kind = kind,
			Squad = squad,
			Slots = Math.Max(0, slots)
		};
		List<TierMan> comers = new List<TierMan>();
		foreach (TierMan j in men ?? Enumerable.Empty<TierMan>())
		{
			if (j == null || j.State == "dead")
			{
				continue;
			}
			string why = Judge(j, kind, squad);
			if (why == null)
			{
				if (j.InPosse)
				{
					p.Back.Add(j);
				}
				else
				{
					comers.Add(j);
				}
			}
			else if (why != "not in the squad")
			{
				p.Out.Add(new KeyValuePair<TierMan, string>(j, why));
			}
		}
		foreach (TierMan i in comers.OrderByDescending((TierMan x) => x.Loyalty).ThenBy((TierMan x) => x.Name ?? "", StringComparer.Ordinal))
		{
			if (p.Pick.Count < p.Slots)
			{
				p.Pick.Add(i);
			}
			else
			{
				p.Out.Add(new KeyValuePair<TierMan, string>(i, "the posse is full"));
			}
		}
		return p;
	}

	private static string Group(IEnumerable<KeyValuePair<TierMan, string>> ex)
	{
		return string.Join(", ", from g in (from x in ex
				group x by x.Value).OrderBy((IGrouping<string, KeyValuePair<TierMan, string>> g) => g.Key, StringComparer.Ordinal)
			select g.Count() + " " + g.Key);
	}

	public static string Nobody(TierPlan p)
	{
		int posted = p.Out.Count((KeyValuePair<TierMan, string> x) => x.Value == "posted" || x.Value == "riding to his post");
		List<KeyValuePair<TierMan, string>> rest = p.Out.Where((KeyValuePair<TierMan, string> x) => x.Value != "posted" && x.Value != "riding to his post").ToList();
		string tail = ((rest.Count > 0) ? (" (" + Group(rest) + ")") : "");
		if (p.Kind == CallTierKind.All)
		{
			if (posted > 0)
			{
				return "All your free men are posted - use Red alert to bring them" + tail + ".";
			}
			if (rest.Count > 0)
			{
				return "Nobody free to call" + tail + ".";
			}
			return "You have no men to call.";
		}
		if (p.Kind == CallTierKind.Squad)
		{
			if (rest.Count > 0)
			{
				return "Nobody in " + (p.Squad ?? "the squad") + " can come" + tail + ".";
			}
			if (p.Squad != null)
			{
				return "Nobody is in " + p.Squad + ".";
			}
			return "You have no squad to call.";
		}
		if (rest.Count <= 0)
		{
			return "You have no men to call.";
		}
		return "Nobody left to call" + tail + ".";
	}

	public static string Done(TierPlan p, int n)
	{
		if (n <= 0)
		{
			return null;
		}
		if (p.Kind == CallTierKind.Red)
		{
			return "Red alert - everybody coming.";
		}
		if (p.Kind == CallTierKind.Squad)
		{
			if (n != 1)
			{
				return (p.Squad ?? "Squad") + ": " + n + " men riding to you.";
			}
			return null;
		}
		int stay = p.PostedStay;
		return "Call all: " + ((n == 1) ? "1 free man" : (n + " free men")) + " riding to you" + ((stay > 0) ? (", " + stay + " posted stay - Red alert brings them.") : ".");
	}

	public static string Describe(TierPlan p)
	{
		string head = Label(p.Kind) + ((p.Kind == CallTierKind.Squad) ? (" [" + (p.Squad ?? "none") + "]") : "") + ": slots " + p.Slots;
		string back = ((p.Back.Count == 0) ? "-" : string.Join(", ", p.Back.Select((TierMan m) => m.Name + " [out, " + (m.PosseMode ?? "?") + "]")));
		string pick = ((p.Pick.Count == 0) ? "-" : string.Join(", ", p.Pick.Select((TierMan m) => m.Name + " [" + m.State + "]")));
		string no = ((p.Out.Count == 0) ? "-" : string.Join(", ", p.Out.Select((KeyValuePair<TierMan, string> x) => x.Key.Name + " (" + x.Value + ")")));
		return head + " | pull back " + p.Back.Count + ": " + back + " | call " + p.Pick.Count + ": " + pick + " | not called: " + no;
	}

	public static bool SquadRowOn(int atCamp, int posted, bool full)
	{
		if (!full)
		{
			return atCamp + posted > 0;
		}
		return false;
	}

	public static string SquadLine(int atCamp, int posted, bool full)
	{
		if (full)
		{
			return "the posse is full";
		}
		int i = atCamp + posted;
		if (i <= 0)
		{
			return "nobody in the squad can come";
		}
		return "calling " + i + ((i == 1) ? " squad man" : " squad men");
	}

	public static string SquadWhy(bool full)
	{
		if (!full)
		{
			return "nobody in the squad can come (all with you, held, hurt or busy)";
		}
		return "the posse is full";
	}
}
