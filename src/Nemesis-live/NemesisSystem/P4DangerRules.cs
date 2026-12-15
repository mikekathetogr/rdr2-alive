using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4DangerRules
{
	public static string Decide(bool alive, float dist, float radius, float hold, bool tracked, bool fightingYou, bool otherBlip)
	{
		if (!tracked)
		{
			if (!alive || fightingYou || otherBlip)
			{
				return "none";
			}
			if (!(dist <= radius))
			{
				return "none";
			}
			return "add";
		}
		if (!alive)
		{
			return "drop-dead";
		}
		if (fightingYou)
		{
			return "drop-fight";
		}
		if (otherBlip)
		{
			return "drop-other";
		}
		if (dist > radius + hold)
		{
			return "drop-far";
		}
		return "keep";
	}

	public static P4DangerCfg Parse(string[] lines)
	{
		P4DangerCfg p4DangerCfg = new P4DangerCfg();
		if (lines == null)
		{
			return p4DangerCfg;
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
				flag = text.StartsWith("[Danger]", StringComparison.OrdinalIgnoreCase);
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
				float result;
				switch (text2)
				{
				case "enabled":
				{
					int enabled;
					switch (text3)
					{
					default:
						enabled = ((!(text3 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						enabled = 0;
						break;
					}
					p4DangerCfg.Enabled = (byte)enabled != 0;
					break;
				}
				case "radiusm":
					if (float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						p4DangerCfg.RadiusM = ((result < 30f) ? 30f : ((result > 400f) ? 400f : result));
					}
					break;
				case "holdm":
					if (float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						p4DangerCfg.HoldM = ((result < 0f) ? 0f : ((result > 150f) ? 150f : result));
					}
					break;
				}
			}
		}
		return p4DangerCfg;
	}
}
