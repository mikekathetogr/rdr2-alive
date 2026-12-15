using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4KillRules
{
	public static string Tier(P4KillInput k)
	{
		if (k.Named && k.Rank >= 4)
		{
			return "captain";
		}
		if (k.Named && k.Rank >= 2)
		{
			return "lieutenant";
		}
		if (k.Named)
		{
			return "named man";
		}
		return "gang man";
	}

	public static float Points(P4KillCfg c, P4KillInput k)
	{
		float num = c.Man;
		if (k.Named && k.Rank >= 4)
		{
			num = c.Captain;
		}
		else if (k.Named && k.Rank >= 2)
		{
			num = c.Lieutenant;
		}
		else if (k.Named)
		{
			num = c.Named;
		}
		if (k.InTown)
		{
			num *= c.TownMult;
		}
		if (k.EncounterSide)
		{
			num *= c.EncounterMult;
		}
		if (!(num < 0f))
		{
			return num;
		}
		return 0f;
	}

	public static float Apply(P4KillCfg c, float tension, float fireLevel, float add)
	{
		float num = fireLevel * c.CeilingMult;
		if (num > 100f)
		{
			num = 100f;
		}
		float num2 = tension + add;
		if (num2 > num)
		{
			num2 = ((num < tension) ? tension : num);
		}
		if (!(num2 > 100f))
		{
			return num2;
		}
		return 100f;
	}

	private static bool B(string v, bool d)
	{
		if (v == null)
		{
			return d;
		}
		v = v.Trim().ToLowerInvariant();
		switch (v)
		{
		case "true":
		case "1":
		case "yes":
		case "on":
			return true;
		case "false":
		case "0":
		case "no":
		case "off":
			return false;
		default:
			return d;
		}
	}

	private static float F(string v, float d, float lo, float hi)
	{
		if (v == null || !float.TryParse(v.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return d;
		}
		if (!(result < lo))
		{
			if (!(result > hi))
			{
				return result;
			}
			return hi;
		}
		return lo;
	}

	public static P4KillCfg Parse(string[] lines)
	{
		P4KillCfg p4KillCfg = new P4KillCfg();
		if (lines == null)
		{
			return p4KillCfg;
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
				flag = text.StartsWith("[TensionKill]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				int num = text.IndexOf('=');
				if (num > 0)
				{
					string text2 = text.Substring(0, num).Trim().ToLowerInvariant();
					string text3 = text.Substring(num + 1).Trim();
					int num2 = text3.IndexOf(';');
					if (num2 >= 0)
					{
						text3 = text3.Substring(0, num2).Trim();
					}
					switch (text2)
					{
					case "enabled":
						p4KillCfg.Enabled = B(text3, p4KillCfg.Enabled);
						break;
					case "log":
						p4KillCfg.Log = B(text3, p4KillCfg.Log);
						break;
					case "man":
						p4KillCfg.Man = F(text3, p4KillCfg.Man, 0f, 100f);
						break;
					case "named":
						p4KillCfg.Named = F(text3, p4KillCfg.Named, 0f, 100f);
						break;
					case "lieutenant":
						p4KillCfg.Lieutenant = F(text3, p4KillCfg.Lieutenant, 0f, 100f);
						break;
					case "captain":
						p4KillCfg.Captain = F(text3, p4KillCfg.Captain, 0f, 100f);
						break;
					case "townmult":
						p4KillCfg.TownMult = F(text3, p4KillCfg.TownMult, 0f, 5f);
						break;
					case "encountermult":
						p4KillCfg.EncounterMult = F(text3, p4KillCfg.EncounterMult, 0f, 5f);
						break;
					case "cappermin":
						p4KillCfg.CapPerMin = F(text3, p4KillCfg.CapPerMin, 0f, 100f);
						break;
					case "ceilingmult":
						p4KillCfg.CeilingMult = F(text3, p4KillCfg.CeilingMult, 0.5f, 1.5f);
						break;
					case "rangem":
						p4KillCfg.RangeM = F(text3, p4KillCfg.RangeM, 20f, 400f);
						break;
					}
				}
			}
		}
		return p4KillCfg;
	}
}
