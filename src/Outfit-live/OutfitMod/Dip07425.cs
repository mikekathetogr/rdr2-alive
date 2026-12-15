using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace OutfitMod;

public static class Dip07425
{
	public enum Band
	{
		BloodEnemy,
		Hostile,
		Wary,
		Strangers,
		Tolerated,
		Friendly,
		Trusted,
		Allied
	}

	public const string Switch = "[Diplomacy] Tab";

	public static bool Tab = true;

	public static bool HideNumbers = true;

	public static double BloodBelow = -70.0;

	public static double HostileBelow = -40.0;

	public static double WaryBelow = -10.0;

	public static double ToleratedAt = 15.0;

	public static double FriendlyAt = 35.0;

	public static double TrustedAt = 60.0;

	public static readonly string[] Factions = new string[11]
	{
		"army", "odriscoll", "lemoyneraiders", "klan", "wapiti", "bronte", "murfree", "skinners", "laramie", "delobo",
		"nightfolk"
	};

	public static readonly string[] BandNames = new string[8] { "Blood enemy", "Hostile", "Wary", "Strangers", "Tolerated", "Friendly", "Trusted", "Allied" };

	private static readonly Regex RxParen = new Regex("\\s*\\((?:standing|respect|goodwill)\\s*[+-]?\\d+(?:[.,]\\d+)?\\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex RxDouble = new Regex("your standing with the (.+?) is -?\\d+(?:[.,]\\d+)? \\(the lower it is, the likelier\\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static string Name(Band b)
	{
		return BandNames[Math.Max(0, Math.Min(BandNames.Length - 1, (int)b))];
	}

	public static Band FromStanding(double s)
	{
		if (double.IsNaN(s))
		{
			s = 0.0;
		}
		if (s < BloodBelow)
		{
			return Band.BloodEnemy;
		}
		if (s < HostileBelow)
		{
			return Band.Hostile;
		}
		if (s < WaryBelow)
		{
			return Band.Wary;
		}
		if (s >= TrustedAt)
		{
			return Band.Trusted;
		}
		if (s >= FriendlyAt)
		{
			return Band.Friendly;
		}
		if (s >= ToleratedAt)
		{
			return Band.Tolerated;
		}
		return Band.Strangers;
	}

	public static int NotorietyLevel(int v)
	{
		if (v < 75)
		{
			if (v < 50)
			{
				if (v < 25)
				{
					return (v >= 10) ? 1 : 0;
				}
				return 2;
			}
			return 3;
		}
		return 4;
	}

	public static Band Judge(double standing, int notoriety, bool warWithYou, bool onSight, bool allied = false)
	{
		Band b = FromStanding(standing);
		int lv = NotorietyLevel(Math.Max(0, notoriety));
		if (lv >= 4)
		{
			b = Min(b, Band.BloodEnemy);
		}
		else
		{
			switch (lv)
			{
			case 3:
				b = Min(b, Band.Hostile);
				break;
			case 2:
				b = Min(b, Band.Wary);
				break;
			case 1:
				b = Min(b, Band.Tolerated);
				break;
			}
		}
		if (warWithYou || onSight)
		{
			b = Min(b, Band.Hostile);
		}
		if (allied && b >= Band.Trusted)
		{
			b = Band.Allied;
		}
		return b;
	}

	private static Band Min(Band a, Band b)
	{
		if (a >= b)
		{
			return b;
		}
		return a;
	}

	public static string BandLine(Band b)
	{
		return b switch
		{
			Band.BloodEnemy => "They want you dead. Nothing you offer will be heard.", 
			Band.Hostile => "Their men will shoot when they see you.", 
			Band.Wary => "They watch you with their hands near their guns.", 
			Band.Tolerated => "They let you pass and leave you be.", 
			Band.Friendly => "They talk to you, and might pass you word about their rivals.", 
			Band.Trusted => "They trust you. They would hear an offer of alliance.", 
			Band.Allied => "You ride together.", 
			_ => "They don't know you, or don't care.", 
		};
	}

	public static string NotorietyWords(int v, bool army)
	{
		switch (NotorietyLevel(v))
		{
		case 4:
			if (!army)
			{
				return "It is a blood feud. They will hunt you to the end.";
			}
			return "The Army treats you as an enemy of the state.";
		case 3:
			return "They are hunting you.";
		case 2:
			return "They want you. Your name is known to them.";
		case 1:
			return "They have noticed you.";
		default:
			return "They don't know your name.";
		}
	}

	public static string ArmyOrders(int notoriety, int reasonGate = 25)
	{
		if (notoriety >= reasonGate)
		{
			if (notoriety < 50)
			{
				return "Wanted";
			}
			return "Shoot on Sight";
		}
		if (notoriety < 10)
		{
			return "No Quarrel";
		}
		return "On Alert";
	}

	public static List<string> Offers(Band b, bool army)
	{
		List<string> L = new List<string>();
		if (b >= Band.Tolerated)
		{
			L.Add(army ? "Patrols leave you be." : "Their crews stop riding out to hit you.");
		}
		if (b >= Band.Friendly)
		{
			L.Add(army ? "They stop shooting on sight." : "They let a raid grudge go and leave you be near their hideouts.");
			L.Add(army ? "Word about outlaws, never further than a short ride from you." : "Word about a rival hideout, never further than a short ride from you.");
		}
		if (b >= Band.Trusted)
		{
			L.Add(army ? "The colonel and his officers would hear an offer of alliance." : "They send word when a rival rides on you, and they would hear an offer of alliance.");
		}
		if (L.Count == 0)
		{
			L.Add((b <= Band.Hostile) ? "Nothing. They want you gone." : "Nothing yet. They don't owe you anything.");
		}
		return L;
	}

	public static List<string> Wants(bool army, IList<string> rivals, Func<string, string> nameOf)
	{
		List<string> L = new List<string>();
		if (army)
		{
			L.Add("Keep the peace: no trouble the Army hears about.");
		}
		else
		{
			L.Add("Leave their men alive. Spare the ones who give up.");
		}
		L.Add("Pay ransoms for their men, and free their men when others hold them.");
		if (rivals != null && rivals.Count > 0)
		{
			List<string> names = new List<string>();
			foreach (string r in rivals)
			{
				names.Add("the " + (nameOf?.Invoke(r) ?? r));
			}
			L.Add("Hurt their enemies: " + Join(names) + ". Only what their side sees or hears about counts.");
		}
		L.Add("Killing, robbing or taking their men ruins it fast. Rebuilding is slow.");
		return L;
	}

	public static string Join(IList<string> n)
	{
		if (n == null || n.Count == 0)
		{
			return "";
		}
		if (n.Count == 1)
		{
			return n[0];
		}
		return string.Join(", ", new List<string>(n).GetRange(0, n.Count - 1)) + " and " + n[n.Count - 1];
	}

	public static string RelationWords(int v)
	{
		if (v > -60)
		{
			if (v > -30)
			{
				if (v < 40)
				{
					return null;
				}
				return "friendly terms";
			}
			return "no love lost";
		}
		return "bad blood";
	}

	public static string HideNum(string s)
	{
		if (!HideNumbers || string.IsNullOrEmpty(s))
		{
			return s;
		}
		if (s.IndexOf("standing", StringComparison.OrdinalIgnoreCase) < 0 && s.IndexOf("respect", StringComparison.OrdinalIgnoreCase) < 0 && s.IndexOf("goodwill", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return s;
		}
		s = RxDouble.Replace(s, "your standing with the $1 counted against you");
		return RxParen.Replace(s, "");
	}

	public static string RespectCell(int val, string word)
	{
		if (!HideNumbers)
		{
			return ((val > 0) ? "+" : "") + val + " " + word;
		}
		return word ?? "";
	}

	public static double Clamp(double v, double lo, double hi)
	{
		if (!double.IsNaN(v))
		{
			return Math.Max(lo, Math.Min(hi, v));
		}
		return lo;
	}

	public static bool CutsOk()
	{
		if (BloodBelow < HostileBelow && HostileBelow < WaryBelow && WaryBelow < ToleratedAt && ToleratedAt < FriendlyAt)
		{
			return FriendlyAt < TrustedAt;
		}
		return false;
	}

	public static void ResetCuts()
	{
		BloodBelow = -70.0;
		HostileBelow = -40.0;
		WaryBelow = -10.0;
		ToleratedAt = 15.0;
		FriendlyAt = 35.0;
		TrustedAt = 60.0;
	}

	public static string CfgLine()
	{
		return "[DIPLOMACY] cfg [Diplomacy] Tab=" + Tab + " HideNumbers=" + HideNumbers + " cuts blood<" + F(BloodBelow) + " hostile<" + F(HostileBelow) + " wary<" + F(WaryBelow) + " tolerated>=" + F(ToleratedAt) + " friendly>=" + F(FriendlyAt) + " trusted>=" + F(TrustedAt);
	}

	private static string F(double v)
	{
		return v.ToString("0.#", CultureInfo.InvariantCulture);
	}
}
