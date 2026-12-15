using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class RatRules
{
	public const string Tag = "[RAT]";

	public static void Fix(CrewRatSave s)
	{
		if (s != null)
		{
			if (s.Cleared == null)
			{
				s.Cleared = new List<string>();
			}
			if (s.Clues == null)
			{
				s.Clues = new List<string>();
			}
			if (s.Accused == null)
			{
				s.Accused = new List<string>();
			}
			if (s.Confessed == null)
			{
				s.Confessed = new List<string>();
			}
			if (s.AskedMin == null)
			{
				s.AskedMin = new Dictionary<string, long>();
			}
			if (s.LowDays == null)
			{
				s.LowDays = new Dictionary<string, int>();
			}
			s.Cleared.RemoveAll((string x) => x == null);
			s.Accused.RemoveAll((string x) => x == null);
			s.Confessed.RemoveAll((string x) => x == null);
			while (s.Clues.Count > 8)
			{
				s.Clues.RemoveAt(0);
			}
		}
	}

	public static bool Active(CrewRatSave s)
	{
		if (s != null)
		{
			return !string.IsNullOrEmpty(s.RatId);
		}
		return false;
	}

	public static int TurnPct(RatMan m, int lowDays, bool unpaid, int below, int needDays, int basePct, int perPoint, int greedyPct, int turncoatPct, int unpaidPct, int cap)
	{
		if (m == null || m.Loyalty >= below || lowDays < needDays)
		{
			return 0;
		}
		if (string.Equals(m.Temper, "loyal", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		int p = basePct + perPoint * (below - Math.Max(0, m.Loyalty));
		if (string.Equals(m.Temper, "greedy", StringComparison.OrdinalIgnoreCase))
		{
			p += greedyPct;
		}
		if (string.Equals(m.Origin, "turncoat", StringComparison.OrdinalIgnoreCase))
		{
			p += turncoatPct;
		}
		if (unpaid)
		{
			p += unpaidPct;
		}
		return Math.Max(0, Math.Min(cap, p));
	}

	public static int NextLowDays(int prev, int loyalty, int below)
	{
		if (loyalty >= below)
		{
			return 0;
		}
		return Math.Min(99, Math.Max(0, prev) + 1);
	}

	public static string PickLeak(bool canPost, bool canCamp, bool canSkim, int roll100)
	{
		List<string> opts = new List<string>();
		if (canSkim)
		{
			opts.Add("skim");
		}
		if (canCamp)
		{
			opts.Add("camp");
		}
		if (canPost)
		{
			opts.Add("post");
		}
		if (opts.Count == 0)
		{
			return null;
		}
		return opts[Math.Abs(roll100) % opts.Count];
	}

	public static int SkimCents(int purseCents, int pct, int minDollars, int maxDollars)
	{
		if (purseCents < minDollars * 100 || pct <= 0)
		{
			return 0;
		}
		int c = (int)Math.Round((double)(purseCents * pct) / 100.0);
		c = Math.Max(minDollars * 100, Math.Min(maxDollars * 100, c));
		return Math.Min(c, purseCents);
	}

	public static List<RatMan> Suspects(IEnumerable<RatMan> men, CrewRatSave s)
	{
		List<string> cl = s?.Cleared ?? new List<string>();
		return (men ?? Enumerable.Empty<RatMan>()).Where((RatMan m) => m != null && !cl.Contains(m.Id)).ToList();
	}

	private static string StateWord(string st)
	{
		return st switch
		{
			"posse" => "rides with you", 
			"posted" => "holds a post", 
			"home" => "stays at camp", 
			_ => null, 
		};
	}

	public static RatClue Clue(RatMan rat, IList<RatMan> suspects, int pick, string gangName)
	{
		if (rat == null || suspects == null)
		{
			return null;
		}
		List<RatMan> inn = suspects.Where((RatMan m) => m != null && m.Id != rat.Id).ToList();
		if (inn.Count == 0)
		{
			return null;
		}
		List<RatClue> opts = new List<RatClue>();
		string sw = StateWord(rat.State);
		if (sw != null)
		{
			Add("It's one who " + sw + ".", (RatMan m) => m.State != rat.State);
		}
		if (rat.State == "posted" && !string.IsNullOrEmpty(rat.Place))
		{
			Add("Whoever it is, he's posted at " + rat.Place + ".", (RatMan m) => !(m.State == "posted") || !(m.Place == rat.Place));
		}
		if (!string.IsNullOrEmpty(rat.Temper))
		{
			Add("The one talking is the " + rat.Temper + " sort.", (RatMan m) => !string.Equals(m.Temper, rat.Temper, StringComparison.OrdinalIgnoreCase));
		}
		bool newRat = rat.DaysIn <= 7.0;
		Add(newRat ? "He hasn't been with you long." : "He's been with you a while - not one of the new faces.", (RatMan m) => m.DaysIn <= 7.0 != newRat);
		bool high = rat.Loyalty < 40;
		Add(high ? "He's been grumbling about you. Loudly." : "He keeps quiet. Smiles too much.", (RatMan m) => m.Loyalty < 40 != high);
		if (!string.IsNullOrEmpty(rat.Faction))
		{
			Add("He used to ride with the " + rat.Faction + ".", (RatMan m) => !string.Equals(m.Faction, rat.Faction, StringComparison.OrdinalIgnoreCase));
		}
		if (opts.Count == 0)
		{
			RatMan one = inn[Math.Abs(pick) % inn.Count];
			string[] why = new string[4]
			{
				"was with me every night this week",
				"hasn't been near a rival in a month",
				"drinks too much to keep a secret",
				"hates the " + (gangName ?? "other gangs") + " too much"
			};
			return new RatClue
			{
				Text = (one.Name ?? "One of yours") + " " + why[Math.Abs(pick) % why.Length] + ". It ain't him.",
				Clears = new List<string> { one.Id }
			};
		}
		return opts[Math.Abs(pick) % opts.Count];
		void Add(string text, Func<RatMan, bool> differs)
		{
			List<string> c = (from m in inn.Where(differs)
				select m.Id).ToList();
			if (c.Count > 0 && text != null)
			{
				opts.Add(new RatClue
				{
					Text = text,
					Clears = c
				});
			}
		}
	}

	public static string OnlyOneLeft(string name)
	{
		return "Everybody's saying it now. It's " + (name ?? "him") + ".";
	}

	public static int ConfessPct(bool isRat, bool beat, int clues, string temper, int questionBase, int beatBase, int perClue, int falsePct)
	{
		if (!isRat)
		{
			if (!beat || !string.Equals(temper, "coward", StringComparison.OrdinalIgnoreCase))
			{
				return 0;
			}
			return Math.Max(0, Math.Min(100, falsePct));
		}
		int p = (beat ? beatBase : questionBase) + perClue * Math.Max(0, clues);
		return Math.Max(0, Math.Min(95, p));
	}

	public static bool LooksGuilty(bool isRat, int roll100, int tellPct)
	{
		if (!isRat)
		{
			return roll100 < 100 - tellPct;
		}
		return roll100 < tellPct;
	}

	public static string AskLine(string name, bool beat, bool confessed, bool guiltyLook)
	{
		string i = name ?? "He";
		if (confessed)
		{
			if (!beat)
			{
				return i + " can't hold your eye: \"...I told them things. I needed the money.\"";
			}
			return i + " spits blood: \"Alright! Alright... I talked to them. I'm sorry.\"";
		}
		if (beat)
		{
			if (!guiltyLook)
			{
				return i + ", bleeding: \"I ain't no rat! Ask anybody!\"";
			}
			return i + " takes the beating and says nothing. His eyes keep going to the door.";
		}
		if (!guiltyLook)
		{
			return i + " looks you straight in the eye: \"I'd never.\"";
		}
		return i + ": \"Me? No.\" He won't look at you.";
	}

	public static RatVerdict Verdict(string kind, bool isRat, string name, int caughtLoy, int exileLoy, int wrongLoy, int wrongKillLoy, int forgiveRatLoy, int forgiveCrewLoss, bool goesStraight)
	{
		string i = name ?? "He";
		RatVerdict v = new RatVerdict();
		if (!(kind == "execute"))
		{
			if (kind == "exile")
			{
				v.Salty = true;
				if (isRat)
				{
					v.CrewDelta = exileLoy;
					v.Line = i + " was the rat. He's gone - and he'll hold a grudge.";
					v.Log = "confirmed rat exiled";
				}
				else
				{
					v.CrewDelta = -wrongLoy;
					v.Line = i + " was clean. You ran off an honest man. The crew trusts you less.";
					v.Log = "WRONG man exiled";
				}
			}
			else if (isRat)
			{
				v.HisDelta = forgiveRatLoy;
				v.CrewDelta = -forgiveCrewLoss;
				v.StaysRat = !goesStraight;
				v.Line = "You let " + i + " off. " + (goesStraight ? "Maybe he's learned." : "Time will tell.");
				v.Log = "rat forgiven, " + (goesStraight ? "goes straight" : "STILL a rat");
			}
			else
			{
				v.HisDelta = 3;
				v.Line = "You tell " + i + " it's square between you.";
				v.Log = "innocent forgiven";
			}
		}
		else if (isRat)
		{
			v.CrewDelta = caughtLoy;
			v.Line = i + " was the rat. The men saw what happens to rats.";
			v.Log = "confirmed rat executed";
		}
		else
		{
			v.CrewDelta = -wrongKillLoy;
			v.Line = i + " was clean. You killed an honest man - the men won't forget it.";
			v.Log = "WRONG man executed";
		}
		return v;
	}

	public static int Clamp(int loyalty)
	{
		return Math.Max(0, Math.Min(100, loyalty));
	}

	public static string Summary(bool active, int clues, int suspects, int caught, int wrong)
	{
		string t = ((!active) ? "No talk of a rat right now" : ((clues == 0) ? "Something feels off. No word yet." : ("Whispers heard: " + clues + ", suspects left: " + suspects)));
		if (caught > 0 || wrong > 0)
		{
			t = t + "   (rats caught " + caught + ", wrong men " + wrong + ")";
		}
		return t;
	}
}
