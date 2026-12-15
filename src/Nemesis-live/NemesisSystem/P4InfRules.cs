using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4InfRules
{
	public const string InfContract = "nemesis-informants 1.0 (2.63): lines IN|1|<name>|<gang name>|<Reporting / Gone quiet / Exposed / Gone / Dead> - words only, no numbers";

	public const string NewsContract = "nemesis-informant-news 1.0 (2.63): lines NW|1|<game minute>|<one words-only line for Reports> (exposure, betrayal), newest last, last 12";

	public const string LetterContract = "nemesis-rat-letters 1.0 (2.63): lines RL|1|<game minute>|<kind>|<from>|<gang id>|<place label or empty>|<x>|<y>|<z>|<text>, newest last, last 20 (x y z 0 when no place)";

	public const string TraitorContract = "nemesis-traitor 1.0 (2.63): lines TR|1|<crew name as YOUR GANG>|<ped handle>|<gang id>|<warned / fight>";

	private static float C(float v, float lo, float hi)
	{
		if (!(v < lo))
		{
			if (!(v > hi))
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	private static bool No(string v)
	{
		switch (v)
		{
		default:
			return v == "off";
		case "false":
		case "0":
		case "no":
			return true;
		}
	}

	private static void Fl(string v, float lo, float hi, ref float to)
	{
		if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			to = C(result, lo, hi);
		}
	}

	private static void In(string v, int lo, int hi, ref int to)
	{
		if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			to = ((result < lo) ? lo : ((result > hi) ? hi : result));
		}
	}

	public static P4InfCfg Parse(string[] lines)
	{
		P4InfCfg p4InfCfg = new P4InfCfg();
		if (lines == null)
		{
			return p4InfCfg;
		}
		int num = 0;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				num = (text.StartsWith("[Informants]", StringComparison.OrdinalIgnoreCase) ? 1 : (text.StartsWith("[Letters]", StringComparison.OrdinalIgnoreCase) ? 2 : 0));
			}
			else
			{
				if (num == 0)
				{
					continue;
				}
				int num2 = text.IndexOf(';');
				if (num2 >= 0)
				{
					text = text.Substring(0, num2);
				}
				int num3 = text.IndexOf('=');
				if (num3 <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num3).Trim().ToLowerInvariant();
				string v = text.Substring(num3 + 1).Trim().ToLowerInvariant();
				if (num == 2)
				{
					if (text2 == "storeratletters")
					{
						p4InfCfg.StoreRatLetters = !No(v);
					}
					else if (text2 == "keepletters")
					{
						In(v, 1, 20, ref p4InfCfg.KeepLetters);
					}
					continue;
				}
				switch (text2)
				{
				case "enabled":
					p4InfCfg.Enabled = !No(v);
					break;
				case "turnoption":
					p4InfCfg.TurnOption = !No(v);
					break;
				case "turnintalk":
					p4InfCfg.TurnInTalk = !No(v);
					break;
				case "turnininterro":
					p4InfCfg.TurnInInterro = !No(v);
					break;
				case "tellonturn":
					p4InfCfg.TellOnTurn = !No(v);
					break;
				case "bus":
					p4InfCfg.Bus = !No(v);
					break;
				case "flipbus":
					p4InfCfg.FlipBus = !No(v);
					break;
				case "turnstandins":
					p4InfCfg.TurnStandIns = !No(v);
					break;
				case "turnstandintalk":
					p4InfCfg.TurnStandInTalk = !No(v);
					break;
				case "turnbasepct":
					Fl(v, 0f, 100f, ref p4InfCfg.TurnBasePct);
					break;
				case "turndim":
					Fl(v, 0f, 3f, ref p4InfCfg.TurnDim);
					break;
				case "turnavg":
					Fl(v, 0f, 3f, ref p4InfCfg.TurnAvg);
					break;
				case "turnsharp":
					Fl(v, 0f, 3f, ref p4InfCfg.TurnSharp);
					break;
				case "turnterrorw":
					Fl(v, 0f, 1f, ref p4InfCfg.TurnTerrorW);
					break;
				case "turncappct":
					Fl(v, 0f, 95f, ref p4InfCfg.TurnCapPct);
					break;
				case "badrollmargin":
					In(v, 0, 100, ref p4InfCfg.BadRollMargin);
					break;
				case "seenfailnotoriety":
					In(v, 0, 40, ref p4InfCfg.SeenFailNotoriety);
					break;
				case "seenbadnotoriety":
					In(v, 0, 40, ref p4InfCfg.SeenBadNotoriety);
					break;
				case "quietgamedays":
					In(v, 1, 60, ref p4InfCfg.QuietGameDays);
					break;
				case "crewbetrayal":
					p4InfCfg.CrewBetrayal = !No(v);
					break;
				case "betrayreassert":
					p4InfCfg.BetrayReassert = !No(v);
					break;
				case "betraymaxloyalty":
					In(v, 0, 100, ref p4InfCfg.BetrayMaxLoyalty);
					break;
				case "betraychecks":
				case "betraycheckgamemin":
					In(v, 10, 1440, ref p4InfCfg.BetrayCheckGameMin);
					break;
				case "betraycooldowngamemin":
					In(v, 1440, 100800, ref p4InfCfg.BetrayCooldownGameMin);
					break;
				case "betraywarngamemin":
					In(v, 10, 1440, ref p4InfCfg.BetrayWarnGameMin);
					break;
				case "betraystrikewindowgamemin":
					In(v, 30, 2880, ref p4InfCfg.BetrayStrikeWindowGameMin);
					break;
				case "betraywarnsharppct":
					In(v, 0, 100, ref p4InfCfg.BetrayWarnSharpPct);
					break;
				case "betraymaxpct":
					Fl(v, 0f, 25f, ref p4InfCfg.BetrayMaxPct);
					break;
				case "betraynearm":
					Fl(v, 10f, 150f, ref p4InfCfg.BetrayNearM);
					break;
				}
			}
		}
		return p4InfCfg;
	}

	public static float SmartsMult(P4InfCfg c, int smarts)
	{
		if (smarts > 0)
		{
			if (smarts != 1)
			{
				return c.TurnSharp;
			}
			return c.TurnAvg;
		}
		return c.TurnDim;
	}

	public static float TurnPct(P4InfCfg c, int loyalty, int smarts, float bias, float terror)
	{
		float num = (100f - C(loyalty, 0f, 100f)) / 100f;
		return C(c.TurnBasePct * num * (float)Math.Sqrt(num) * SmartsMult(c, smarts) * C(bias, 0f, 5f) + C(terror, 0f, 100f) * c.TurnTerrorW, 0f, c.TurnCapPct);
	}

	public static string Word(float pct)
	{
		if (pct >= 60f)
		{
			return "he looks ready to deal";
		}
		if (pct >= 30f)
		{
			return "he might";
		}
		if (pct >= 10f)
		{
			return "a long shot";
		}
		return "he'll never do it";
	}

	public static string Outcome(float pct, float roll, int badMargin)
	{
		if (roll < pct)
		{
			return "yes";
		}
		if (!(roll >= pct + (float)badMargin))
		{
			return "no";
		}
		return "bad";
	}

	public static int SeenNotoriety(P4InfCfg c, string outcome, bool witness)
	{
		if (!witness || outcome == "yes")
		{
			return 0;
		}
		if (!(outcome == "bad"))
		{
			return c.SeenFailNotoriety;
		}
		return c.SeenBadNotoriety;
	}

	public static float BetrayPct(P4InfCfg c, int loyalty)
	{
		if (!c.CrewBetrayal || c.BetrayMaxLoyalty <= 0 || loyalty >= c.BetrayMaxLoyalty)
		{
			return 0f;
		}
		return C(c.BetrayMaxPct * ((float)c.BetrayMaxLoyalty - C(loyalty, 0f, 100f)) / (float)c.BetrayMaxLoyalty, 0f, 100f);
	}

	public static int WarnCount(int smarts, int roll100, int sharpPct)
	{
		if (smarts <= 0)
		{
			return 2;
		}
		if (smarts == 1)
		{
			return 1;
		}
		return (roll100 < sharpPct) ? 1 : 0;
	}

	public static string StandRow(bool switchOn, bool surfaceOn, bool hasRecord, bool knownGang, bool crew, bool child, bool conscious, bool dead)
	{
		if (!switchOn || !surfaceOn)
		{
			return "off";
		}
		if (hasRecord)
		{
			return "has a record";
		}
		if (!knownGang)
		{
			return "not a gang man";
		}
		if (crew)
		{
			return "crew";
		}
		if (child)
		{
			return "child";
		}
		if (dead)
		{
			return "dead";
		}
		if (!conscious)
		{
			return "unconscious";
		}
		return "";
	}

	public static bool CooledDown(long now, long last, int cooldown)
	{
		if (last > 0 && now - last < cooldown)
		{
			return now < last;
		}
		return true;
	}

	public static string State(bool informant, bool alive, long now, long lastWord, int quietDays)
	{
		if (!informant)
		{
			if (!alive)
			{
				return "exposed";
			}
			return "gone";
		}
		if (!alive)
		{
			return "dead";
		}
		if (lastWord > 0 && now - lastWord > (long)quietDays * 1440L)
		{
			return "quiet";
		}
		return "reporting";
	}

	public static string StateWord(string s)
	{
		return s switch
		{
			"reporting" => "Reporting", 
			"quiet" => "Gone quiet", 
			"exposed" => "Exposed", 
			"gone" => "Gone", 
			"dead" => "Dead", 
			_ => "Unknown", 
		};
	}

	public static bool Final(string s)
	{
		if (!(s == "exposed") && !(s == "gone"))
		{
			return s == "dead";
		}
		return true;
	}

	public static string NewsFor(string state, string name, string gang)
	{
		return state switch
		{
			"exposed" => "The " + gang + " found out " + name + " was talking to you.", 
			"gone" => name + " stopped writing. Word is he ran from the " + gang + ".", 
			"dead" => name + ", your man inside the " + gang + ", is dead.", 
			_ => null, 
		};
	}

	public static string BetrayLine(string name, string gang, string end)
	{
		string text = name + " sold you to the " + gang + " and turned his gun on you.";
		if (end == "dead")
		{
			return text + " He's dead.";
		}
		if (end == "taken")
		{
			return text + " You took him alive.";
		}
		return text + " He got away.";
	}

	public static string Clean(string s)
	{
		if (s != null)
		{
			return s.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
		}
		return "";
	}

	public static string Row(string name, string gang, string state)
	{
		return "IN|1|" + Clean(name) + "|" + Clean(gang) + "|" + StateWord(state);
	}

	public static bool HasDigit(string s)
	{
		if (s == null)
		{
			return false;
		}
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] >= '0' && s[i] <= '9')
			{
				return true;
			}
		}
		return false;
	}
}
