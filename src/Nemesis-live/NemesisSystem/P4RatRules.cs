using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4RatRules
{
	public static bool CrewHere(string rowId, string ratId, bool fix)
	{
		if (rowId == ratId)
		{
			return true;
		}
		if (!fix || rowId == null || ratId == null)
		{
			return false;
		}
		return ratId == "crew:" + rowId;
	}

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

	public static uint Hash(string s)
	{
		uint num = 2166136261u;
		if (s == null)
		{
			s = "";
		}
		for (int i = 0; i < s.Length; i++)
		{
			num ^= s[i];
			num *= 16777619;
		}
		return num;
	}

	public static float U01(string id, string what, uint seed)
	{
		return (float)(Hash(id + "|" + what + "|" + seed.ToString(CultureInfo.InvariantCulture)) % 100000) / 100000f;
	}

	public static float TurnBias(P4RatCfg c, string id)
	{
		return c.TurnBiasMin + (c.TurnBiasMax - c.TurnBiasMin) * U01(id, "turn", c.Seed);
	}

	public static float FindBias(P4RatCfg c, string id)
	{
		return c.FindBiasMin + (c.FindBiasMax - c.FindBiasMin) * U01(id, "find", c.Seed);
	}

	public static float TurnPct(P4RatCfg c, int loyalty, int smarts, float bias)
	{
		float num = (100f - C(loyalty, 0f, 100f)) / 100f;
		return C(c.TurnMaxPct * num * num * (1f + c.TurnSmarts * (C(smarts, 0f, 2f) - 1f)) * bias, 0f, 100f);
	}

	public static float FindPct(P4RatCfg c, int loyalty, int smarts, float bias)
	{
		float num = ((smarts >= 0) ? ((smarts > 2) ? 2 : smarts) : 0) switch
		{
			1 => c.FindAvg, 
			0 => c.FindDim, 
			_ => c.FindSharp, 
		};
		return C(c.FindMaxPct * num * bias * (1f - c.FindLoyalW * C(loyalty, 0f, 100f) / 100f), 0f, 100f);
	}

	public static bool Hit(float pct, float roll100)
	{
		return roll100 < pct;
	}

	public static int AccPct(P4RatCfg c, int smarts)
	{
		if (smarts > 0)
		{
			if (smarts != 1)
			{
				return c.AccSharp;
			}
			return c.AccAvg;
		}
		return c.AccDim;
	}

	public static float Pressure(int loyalty, bool knowsCamp, bool knowsRoute)
	{
		float num = (100f - C(loyalty, 0f, 100f)) / 100f;
		if (!knowsCamp && !knowsRoute)
		{
			num *= 0.5f;
		}
		return num;
	}

	public static float TensionAdd(P4RatCfg c, float pressure, float minutes)
	{
		if (!c.Enabled || !c.AttackPressure || pressure <= 0f || minutes <= 0f || c.AttackFreqMult <= 1f)
		{
			return 0f;
		}
		return c.TensionPerMin * (c.AttackFreqMult - 1f) * pressure * minutes;
	}

	public static float SizeTerm(P4RatCfg c, float pressure)
	{
		if (!c.Enabled || !c.AttackPressure || pressure <= 0f)
		{
			return 0f;
		}
		return c.WRat * pressure;
	}

	public static int LetterPct(P4RatCfg c, string key, int loyalty)
	{
		int num = key switch
		{
			"irelease" => c.ReleaseLetterPct, 
			"ithreat" => c.ThreatLetterPct, 
			"ibribe" => c.PayLetterPct, 
			_ => 0, 
		};
		float num2 = 0.5f + (100f - C(loyalty, 0f, 100f)) / 100f;
		return (int)C((float)num * num2, 0f, 100f);
	}

	public static string Kind(int roll4, bool feedsRival)
	{
		int num = roll4 & 3;
		if (num == 3 && !feedsRival)
		{
			num = 0;
		}
		return num switch
		{
			2 => "coming", 
			1 => "camp", 
			0 => "plan", 
			_ => "rival", 
		};
	}

	public static float FamilyCrackPct(P4RatCfg c, float terror, int loyalty, int smarts, bool tough)
	{
		float num = (float)c.FamilyBasePct + C(terror, 0f, 100f) * 0.5f + (100f - C(loyalty, 0f, 100f)) * 0.3f - (C(smarts, 0f, 2f) - 1f) * 15f;
		if (tough)
		{
			num *= 0.4f;
		}
		return C(num, 0f, 95f);
	}

	public static string FamilyOutcome(P4RatCfg c, float crackPct, float roll, float lieRoll, bool tough)
	{
		if (roll < crackPct)
		{
			return "crack";
		}
		if (!tough || !(lieRoll < (float)c.FamilyLiePct))
		{
			return "refuse";
		}
		return "lie";
	}

	public static string Letter(string from, string body)
	{
		return "A letter from " + from + ": " + body;
	}

	public static bool ChildModel(string modelName)
	{
		if (string.IsNullOrEmpty(modelName))
		{
			return false;
		}
		string text = modelName.ToLowerInvariant();
		if (!text.Contains("kid"))
		{
			return text.Contains("child");
		}
		return true;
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

	public static P4RatCfg Parse(string[] lines)
	{
		P4RatCfg p4RatCfg = new P4RatCfg();
		if (lines == null)
		{
			return p4RatCfg;
		}
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = ((lines[i] == null) ? "" : lines[i].Trim());
			if (text.Length == 0 || text[0] == ';' || text[0] == '#')
			{
				continue;
			}
			if (text[0] == '[')
			{
				flag = text.StartsWith("[Rats]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				int num2 = text.IndexOf('=');
				if (num2 <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
				string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
				switch (text2)
				{
				case "enabled":
					p4RatCfg.Enabled = !No(text3);
					break;
				case "crewrats":
					p4RatCfg.CrewRats = !No(text3);
					break;
				case "crewidfix":
					p4RatCfg.CrewIdFix = !No(text3);
					break;
				case "enemyrats":
					p4RatCfg.EnemyRats = !No(text3);
					break;
				case "letters":
					p4RatCfg.Letters = !No(text3);
					break;
				case "interroletters":
					p4RatCfg.InterroLetters = !No(text3);
					break;
				case "carryletter":
					p4RatCfg.CarryLetter = !No(text3);
					break;
				case "attackpressure":
					p4RatCfg.AttackPressure = !No(text3);
					break;
				case "isolationgate":
					p4RatCfg.IsolationGate = !No(text3);
					break;
				case "logrolls":
					p4RatCfg.LogRolls = !No(text3);
					break;
				case "intervalgamemin":
					In(text3, 30, 20160, ref p4RatCfg.IntervalGameMin);
					break;
				case "turnmaxpct":
					Fl(text3, 0f, 100f, ref p4RatCfg.TurnMaxPct);
					break;
				case "turnsmarts":
					Fl(text3, 0f, 1f, ref p4RatCfg.TurnSmarts);
					break;
				case "turnbiasmin":
					Fl(text3, 0f, 5f, ref p4RatCfg.TurnBiasMin);
					break;
				case "turnbiasmax":
					Fl(text3, 0f, 5f, ref p4RatCfg.TurnBiasMax);
					break;
				case "findmaxpct":
					Fl(text3, 0f, 100f, ref p4RatCfg.FindMaxPct);
					break;
				case "finddim":
					Fl(text3, 0f, 3f, ref p4RatCfg.FindDim);
					break;
				case "findavg":
					Fl(text3, 0f, 3f, ref p4RatCfg.FindAvg);
					break;
				case "findsharp":
					Fl(text3, 0f, 3f, ref p4RatCfg.FindSharp);
					break;
				case "findbiasmin":
					Fl(text3, 0f, 5f, ref p4RatCfg.FindBiasMin);
					break;
				case "findbiasmax":
					Fl(text3, 0f, 5f, ref p4RatCfg.FindBiasMax);
					break;
				case "findloyalw":
					Fl(text3, 0f, 1f, ref p4RatCfg.FindLoyalW);
					break;
				case "feedmikepct":
					In(text3, 0, 100, ref p4RatCfg.FeedMikePct);
					break;
				case "maxenemyrats":
					In(text3, 0, 200, ref p4RatCfg.MaxEnemyRats);
					break;
				case "maxcrewrats":
					In(text3, 0, 20, ref p4RatCfg.MaxCrewRats);
					break;
				case "payletterpct":
					In(text3, 0, 100, ref p4RatCfg.PayLetterPct);
					break;
				case "threatletterpct":
					In(text3, 0, 100, ref p4RatCfg.ThreatLetterPct);
					break;
				case "releaseletterpct":
					In(text3, 0, 100, ref p4RatCfg.ReleaseLetterPct);
					break;
				case "carrynormalpct":
					In(text3, 0, 100, ref p4RatCfg.CarryNormalPct);
					break;
				case "pressflippct":
					In(text3, 0, 100, ref p4RatCfg.PressFlipPct);
					break;
				case "accdim":
					In(text3, 0, 100, ref p4RatCfg.AccDim);
					break;
				case "accavg":
					In(text3, 0, 100, ref p4RatCfg.AccAvg);
					break;
				case "accsharp":
					In(text3, 0, 100, ref p4RatCfg.AccSharp);
					break;
				case "attackfreqmult":
					Fl(text3, 1f, 6f, ref p4RatCfg.AttackFreqMult);
					break;
				case "tensionpermin":
					Fl(text3, 0f, 20f, ref p4RatCfg.TensionPerMin);
					break;
				case "wrat":
					Fl(text3, 0f, 6f, ref p4RatCfg.WRat);
					break;
				case "personm":
					Fl(text3, 5f, 200f, ref p4RatCfg.PersonM);
					break;
				case "defermaxgamemin":
					In(text3, 60, 20160, ref p4RatCfg.DeferMaxGameMin);
					break;
				case "familythreat":
					p4RatCfg.FamilyThreat = !No(text3);
					break;
				case "familybasepct":
					In(text3, 0, 100, ref p4RatCfg.FamilyBasePct);
					break;
				case "familynotoriety":
					In(text3, 0, 40, ref p4RatCfg.FamilyNotoriety);
					break;
				case "familyliepct":
					In(text3, 0, 100, ref p4RatCfg.FamilyLiePct);
					break;
				case "seed":
				{
					if (uint.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						p4RatCfg.Seed = result;
					}
					break;
				}
				}
			}
		}
		if (p4RatCfg.TurnBiasMax < p4RatCfg.TurnBiasMin)
		{
			p4RatCfg.TurnBiasMax = p4RatCfg.TurnBiasMin;
		}
		if (p4RatCfg.FindBiasMax < p4RatCfg.FindBiasMin)
		{
			p4RatCfg.FindBiasMax = p4RatCfg.FindBiasMin;
		}
		return p4RatCfg;
	}
}
