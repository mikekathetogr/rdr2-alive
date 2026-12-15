using System;

namespace NemesisSystem;

internal static class P4CalloutRules
{
	public static bool Walk(P4CalloutCfg c, bool callout, bool engaged, bool spotted, int standoffUntil, int waitedMs, float distM, bool leaderUp, bool playerUp)
	{
		if (c == null || !c.ComeToYou || !callout || engaged || spotted || standoffUntil >= 0)
		{
			return false;
		}
		if (!leaderUp || !playerUp)
		{
			return false;
		}
		if (waitedMs < c.AfterSec * 1000)
		{
			return false;
		}
		if (distM <= (float)c.MaxM)
		{
			return distM > (float)c.StopM;
		}
		return false;
	}

	public static bool ManMayWalk(bool dead, bool incapacitated, bool hogtied, bool ragdoll, bool writhe, bool yourCrew)
	{
		if (!dead && !incapacitated && !hogtied && !ragdoll && !writhe)
		{
			return !yourCrew;
		}
		return false;
	}

	public static P4CalloutCfg Parse(string[] lines)
	{
		P4CalloutCfg p4CalloutCfg = new P4CalloutCfg();
		if (lines == null)
		{
			return p4CalloutCfg;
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
				flag = text.StartsWith("[Callout]", StringComparison.OrdinalIgnoreCase);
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
				int result;
				if (text2 == "cometoyou")
				{
					int comeToYou;
					switch (text3)
					{
					default:
						comeToYou = ((!(text3 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						comeToYou = 0;
						break;
					}
					p4CalloutCfg.ComeToYou = (byte)comeToYou != 0;
				}
				else if (text2 == "aftersec" && int.TryParse(text3, out result))
				{
					p4CalloutCfg.AfterSec = ((result < 10) ? 10 : ((result > 420) ? 420 : result));
				}
				else if (text2 == "maxm" && int.TryParse(text3, out result))
				{
					p4CalloutCfg.MaxM = ((result < 40) ? 40 : ((result > 240) ? 240 : result));
				}
				else if (text2 == "stopm" && int.TryParse(text3, out result))
				{
					p4CalloutCfg.StopM = ((result < 4) ? 4 : ((result > 25) ? 25 : result));
				}
				else if (text2 == "mencome")
				{
					int menCome;
					switch (text3)
					{
					default:
						menCome = ((!(text3 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						menCome = 0;
						break;
					}
					p4CalloutCfg.MenCome = (byte)menCome != 0;
				}
			}
		}
		return p4CalloutCfg;
	}
}
