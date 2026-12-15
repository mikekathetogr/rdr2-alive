using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4SpotRules
{
	public static bool BlipsAllowed(P4SpotCfg c, int guards)
	{
		if (c.GuardGate)
		{
			return guards > 0;
		}
		return true;
	}

	public static float Radius(P4SpotCfg c, float baseM, bool intel)
	{
		if (!(c.IntelRange && intel))
		{
			return baseM;
		}
		return baseM * c.IntelMult;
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
			to = ((result < lo) ? lo : ((result > hi) ? hi : result));
		}
	}

	public static P4SpotCfg Parse(string[] lines)
	{
		P4SpotCfg p4SpotCfg = new P4SpotCfg();
		if (lines == null)
		{
			return p4SpotCfg;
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
				flag = text.StartsWith("[Spotting]", StringComparison.OrdinalIgnoreCase);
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
				case "guardgate":
					p4SpotCfg.GuardGate = !No(text3);
					break;
				case "intelrange":
					p4SpotCfg.IntelRange = !No(text3);
					break;
				case "ratblips":
					p4SpotCfg.RatBlips = !No(text3);
					break;
				case "crewratblips":
					p4SpotCfg.CrewRatBlips = !No(text3);
					break;
				case "guardm":
					Fl(text3, 10f, 200f, ref p4SpotCfg.GuardM);
					break;
				case "intelmult":
					Fl(text3, 1f, 4f, ref p4SpotCfg.IntelMult);
					break;
				case "ratm":
					Fl(text3, 10f, 300f, ref p4SpotCfg.RatM);
					break;
				case "ratholdm":
					Fl(text3, 0f, 100f, ref p4SpotCfg.RatHoldM);
					break;
				case "intelkeepgamemin":
				{
					if (int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						p4SpotCfg.IntelKeepGameMin = ((result < 60) ? 60 : ((result > 20160) ? 20160 : result));
					}
					break;
				}
				}
			}
		}
		return p4SpotCfg;
	}
}
