using System;

namespace OutfitMod;

public static class Ally07427
{
	public sealed class AllyRec
	{
		public string Gang;

		public long SinceMin;

		public long ProbationUntil;

		public double Loyalty = 50.0;

		public bool Review;
	}

	public enum Beat
	{
		Quiet,
		Betrayal,
		ProbationPassed,
		Favour,
		TributeDemand,
		Coalition
	}

	public static bool Alliances = true;

	public static bool ArmyAlliance = true;

	public static bool AllyLoyalty = true;

	public static bool AllyTurf = true;

	public static bool Storyteller = true;

	public static bool AllyRivalCost = true;

	public static int TributeGang = 250;

	public static int TributeArmy = 500;

	public static int ProbationDays = 7;

	public static int AnswerGameMin = 120;

	public static int OfferCooldownDays = 3;

	public static int StoryEveryDays = 3;

	public static double LoyaltyStart = 50.0;

	public static double BetrayBelow = 20.0;

	public static double LoyaltyDayUp = 2.0;

	public static double OathbreakDown = 40.0;

	public static double RivalAllyDown = 6.0;

	public static double TurfRivalUp = 3.0;

	public const float PlaceMaxM = 1500f;

	public static string OfferBlock(string g, Dip07425.Band b, bool army, bool allied, bool pending, int cash, bool armyOnReview, string rivalAlly, long cooldownLeft)
	{
		if (!Alliances)
		{
			return "alliances are switched off";
		}
		if (army && !ArmyAlliance)
		{
			return "the Army alliance is switched off";
		}
		if (allied)
		{
			return "you are already allied";
		}
		if (pending)
		{
			return "a rider is still out with your offer";
		}
		if (cooldownLeft > 0)
		{
			return "they turned you down not long ago";
		}
		if (b < Dip07425.Band.Trusted)
		{
			return "they don't trust you enough yet";
		}
		if (army && armyOnReview)
		{
			return "the Army won't deal while you have a bounty or a bad name with them";
		}
		if (rivalAlly != null)
		{
			return "you are allied with their enemies, the " + rivalAlly;
		}
		if (cash < (army ? TributeArmy : TributeGang))
		{
			return "you can't cover the tribute";
		}
		return null;
	}

	public static int AcceptPct(double standing, double trustedAt, double hiddenHurt)
	{
		double p = 40.0 + (standing - trustedAt) * 1.5 - hiddenHurt;
		return (int)Math.Max(5.0, Math.Min(85.0, Math.Round(p)));
	}

	public static bool OnProbation(AllyRec a, long gm)
	{
		if (a != null)
		{
			return gm < a.ProbationUntil;
		}
		return false;
	}

	public static bool ArmyReview(int bounty, int armyNotorietyLevel)
	{
		if (bounty <= 0)
		{
			return armyNotorietyLevel >= 2;
		}
		return true;
	}

	public static double LoyaltyHit(double standingDrop, bool probation)
	{
		if (!(standingDrop >= 0.0))
		{
			return (0.0 - standingDrop) * (double)(probation ? 4 : 2);
		}
		return 0.0;
	}

	public static bool Betrays(AllyRec a)
	{
		if (AllyLoyalty && a != null)
		{
			return a.Loyalty < BetrayBelow;
		}
		return false;
	}

	public static bool Breaks(AllyRec a, Dip07425.Band rawBand)
	{
		if (a != null)
		{
			if (rawBand >= Dip07425.Band.Friendly)
			{
				return Betrays(a);
			}
			return true;
		}
		return false;
	}

	public static int Strength(int ownedDistricts, int crew)
	{
		return Math.Max(0, Math.Min(10, ownedDistricts * 2 + crew / 2));
	}

	public static int BeatPct(int strength)
	{
		return Math.Min(60, 25 + 4 * strength);
	}

	public static Beat Pick(bool anyBetray, bool anyProbationDone, bool anyAllyWithNearRival, bool anyHostileGang, int strength, int roll100)
	{
		if (!Storyteller)
		{
			return Beat.Quiet;
		}
		if (anyBetray)
		{
			return Beat.Betrayal;
		}
		if (anyProbationDone)
		{
			return Beat.ProbationPassed;
		}
		if (roll100 >= BeatPct(strength))
		{
			return Beat.Quiet;
		}
		if (anyAllyWithNearRival && roll100 % 2 == 0)
		{
			return Beat.Favour;
		}
		if (anyHostileGang && strength >= 6)
		{
			if (roll100 % 3 != 0)
			{
				return Beat.TributeDemand;
			}
			return Beat.Coalition;
		}
		if (anyHostileGang && strength >= 3)
		{
			return Beat.TributeDemand;
		}
		if (!anyAllyWithNearRival)
		{
			return Beat.Quiet;
		}
		return Beat.Favour;
	}

	public static int TributeAsk(int strength)
	{
		return 100 + 25 * strength;
	}

	public static string Words(Beat b, string a, string r, string place)
	{
		return b switch
		{
			Beat.Betrayal => "The " + a + " have turned on you. Whatever you had with them is over.", 
			Beat.ProbationPassed => "The " + a + " have stopped watching you. They count you as one of their own now.", 
			Beat.Favour => "A rider from the " + a + ": \"The " + r + " have men out by " + place + ". Hurt them and we won't forget it.\"", 
			Beat.TributeDemand => "Word from the " + a + ": you've grown too big. They want tribute, or they'll treat it as war.", 
			Beat.Coalition => "Talk is the " + a + " and the " + r + " have been seen drinking together. They don't like how strong you've got.", 
			_ => "", 
		};
	}

	public static string OfferWords(string g, bool yes)
	{
		if (!yes)
		{
			return "The " + g + " sent your rider back with nothing. Not yet.";
		}
		return "The " + g + " sent your rider back with a yes. You're allied - on probation for a while.";
	}

	public static string CfgLine()
	{
		return "[DIPLOMACY] Alliances " + On(Alliances) + ", ArmyAlliance " + On(ArmyAlliance) + ", AllyLoyalty " + On(AllyLoyalty) + ", AllyTurf " + On(AllyTurf) + ", Storyteller " + On(Storyteller) + ", AllyRivalCost " + On(AllyRivalCost) + "; tribute $" + TributeGang + "/$" + TributeArmy + ", probation " + ProbationDays + " days, story every " + StoryEveryDays + " days";
	}

	private static string On(bool b)
	{
		if (!b)
		{
			return "off";
		}
		return "on";
	}
}
