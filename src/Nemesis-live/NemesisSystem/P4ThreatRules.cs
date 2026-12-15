using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4ThreatRules
{
	private static float Cl01(float v)
	{
		if (!(v < 0f))
		{
			if (!(v > 1f))
			{
				return v;
			}
			return 1f;
		}
		return 0f;
	}

	private static int Rnd(float v)
	{
		return (int)Math.Floor(v + 0.5f);
	}

	public static P4ThreatOut Compute(P4ThreatCfg c, int crew, bool town, float aggrPoints, int rank, float strength, int war, int current, float rnd01, int fieldCap)
	{
		return Compute(c, crew, town, aggrPoints, rank, strength, war, current, rnd01, fieldCap, 0f);
	}

	public static P4ThreatOut Compute(P4ThreatCfg c, int crew, bool town, float aggrPoints, int rank, float strength, int war, int current, float rnd01, int fieldCap, float ratTerm)
	{
		P4ThreatOut p4ThreatOut = new P4ThreatOut();
		if (c == null)
		{
			c = new P4ThreatCfg();
		}
		if (current < 0)
		{
			current = 0;
		}
		p4ThreatOut.Current = current;
		int num = ((crew >= 0) ? ((crew > c.CrewCap) ? c.CrewCap : crew) : 0);
		p4ThreatOut.CrewTerm = c.WCrew * (float)num;
		p4ThreatOut.TownTerm = ((town && (crew > 0 || !c.TownNeedsCrew)) ? c.WTown : 0f);
		float num2 = ((c.AggrPerStep > 0f) ? (aggrPoints / c.AggrPerStep) : 0f);
		if (num2 > (float)c.AggrCap)
		{
			num2 = c.AggrCap;
		}
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		p4ThreatOut.AggrTerm = c.WAggr * num2;
		p4ThreatOut.RatTerm = ((ratTerm > 0f) ? ratTerm : 0f);
		p4ThreatOut.Base = p4ThreatOut.CrewTerm + p4ThreatOut.TownTerm + p4ThreatOut.AggrTerm + p4ThreatOut.RatTerm;
		p4ThreatOut.Mult = (1f + c.RankMult * (float)(((rank < 1) ? 1 : rank) - 1)) * (1f - c.ResMult / 2f + c.ResMult * Cl01(strength));
		p4ThreatOut.Score = p4ThreatOut.Base * p4ThreatOut.Mult;
		p4ThreatOut.Extra = ((!(p4ThreatOut.Score <= 0f)) ? ((int)Math.Floor(p4ThreatOut.Score * c.PerScore + Cl01(rnd01) * ((c.RandomMax < 0f) ? 0f : c.RandomMax))) : 0);
		int num3 = current + p4ThreatOut.Extra;
		if (war >= 0 && c.WarSquadMult > 1f)
		{
			p4ThreatOut.WarMult = 1f + (c.WarSquadMult - 1f) * (float)((war > 100) ? 100 : war) / 100f;
			num3 = Rnd((float)(num3 + 1) * p4ThreatOut.WarMult) - 1;
		}
		int num4 = c.MaxSquad - 1;
		string limit = "max squad " + c.MaxSquad;
		if (fieldCap >= 0 && fieldCap < num4)
		{
			num4 = fieldCap;
			limit = "gang field cap " + fieldCap;
		}
		if (num4 < current)
		{
			num4 = current;
		}
		if (num3 > num4)
		{
			num3 = num4;
			p4ThreatOut.Limit = limit;
		}
		if (num3 < current)
		{
			num3 = current;
		}
		p4ThreatOut.Followers = num3;
		p4ThreatOut.Squad = num3 + 1;
		return p4ThreatOut;
	}

	public static int Followers(P4ThreatCfg c, int crew, bool town, float aggr, int rank, float strength, int war, int current, float rnd01, int fieldCap)
	{
		return Compute(c, crew, town, aggr, rank, strength, war, current, rnd01, fieldCap).Followers;
	}

	public static float Score(P4ThreatCfg c, int crew, bool town, float aggr, int rank, float strength)
	{
		return Compute(c, crew, town, aggr, rank, strength, -1, 0, 0f, -1).Score;
	}

	public static int ParseWar(string v, string gang)
	{
		if (string.IsNullOrEmpty(v) || string.IsNullOrEmpty(gang))
		{
			return -1;
		}
		string[] array = v.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim().Split(';');
			if (array2.Length < 3)
			{
				continue;
			}
			switch (array2[0].Trim().ToLowerInvariant())
			{
			case "active":
			case "1":
			case "true":
				if (string.Equals(array2[1].Trim(), gang, StringComparison.OrdinalIgnoreCase) || string.Equals(array2[2].Trim(), gang, StringComparison.OrdinalIgnoreCase))
				{
					int result = 100;
					if (array2.Length > 3 && int.TryParse(array2[3].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
					{
						result = ((result2 >= 0) ? ((result2 > 100) ? 100 : result2) : 0);
					}
					return result;
				}
				break;
			}
		}
		return -1;
	}

	private static bool Off(string v)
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

	private static bool Fl(string v, float lo, float hi, ref float to)
	{
		if (float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			to = ((result < lo) ? lo : ((result > hi) ? hi : result));
			return true;
		}
		return false;
	}

	private static bool In(string v, int lo, int hi, ref int to)
	{
		if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			to = ((result < lo) ? lo : ((result > hi) ? hi : result));
			return true;
		}
		return false;
	}

	public static P4ThreatCfg Parse(string[] lines)
	{
		P4ThreatCfg p4ThreatCfg = new P4ThreatCfg();
		if (lines == null)
		{
			return p4ThreatCfg;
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
				flag = text.StartsWith("[CrewThreat]", StringComparison.OrdinalIgnoreCase);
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
				if (num2 > 0)
				{
					string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
					string v = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					switch (text2)
					{
					case "enabled":
						p4ThreatCfg.Enabled = !Off(v);
						break;
					case "usewar":
						p4ThreatCfg.UseWar = !Off(v);
						break;
					case "townneedscrew":
						p4ThreatCfg.TownNeedsCrew = !Off(v);
						break;
					case "crewradiusm":
						Fl(v, 10f, 150f, ref p4ThreatCfg.CrewRadiusM);
						break;
					case "wcrew":
						Fl(v, 0f, 5f, ref p4ThreatCfg.WCrew);
						break;
					case "wtown":
						Fl(v, 0f, 10f, ref p4ThreatCfg.WTown);
						break;
					case "waggr":
						Fl(v, 0f, 5f, ref p4ThreatCfg.WAggr);
						break;
					case "aggrperstep":
						Fl(v, 0.5f, 100f, ref p4ThreatCfg.AggrPerStep);
						break;
					case "rankmult":
						Fl(v, 0f, 1f, ref p4ThreatCfg.RankMult);
						break;
					case "resmult":
						Fl(v, 0f, 1f, ref p4ThreatCfg.ResMult);
						break;
					case "perscore":
						Fl(v, 0f, 3f, ref p4ThreatCfg.PerScore);
						break;
					case "randommax":
						Fl(v, 0f, 2f, ref p4ThreatCfg.RandomMax);
						break;
					case "warsquadmult":
						Fl(v, 1f, 4f, ref p4ThreatCfg.WarSquadMult);
						break;
					case "crewcap":
						In(v, 0, 12, ref p4ThreatCfg.CrewCap);
						break;
					case "aggrdays":
						In(v, 1, 30, ref p4ThreatCfg.AggrDays);
						break;
					case "aggrcap":
						In(v, 0, 10, ref p4ThreatCfg.AggrCap);
						break;
					case "maxsquad":
						In(v, 2, 14, ref p4ThreatCfg.MaxSquad);
						break;
					}
				}
			}
		}
		P4WarLinkRules.ParseInto(lines, out p4ThreatCfg.WarLinkFix, out p4ThreatCfg.WarLinkMirror, out p4ThreatCfg.WarMultFromGangWar2);
		return p4ThreatCfg;
	}
}
