using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4AftermathRules
{
	public const float HardMaxM = 1000f;

	public const float MinCapM = 100f;

	public static bool TooFar(bool enabled, float maxM, float distM)
	{
		if (!enabled)
		{
			return false;
		}
		if (maxM > 1000f)
		{
			maxM = 1000f;
		}
		if (maxM < 100f)
		{
			maxM = 100f;
		}
		return distM > maxM;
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

	public static P4AftermathCfg Parse(string[] lines)
	{
		P4AftermathCfg p4AftermathCfg = new P4AftermathCfg();
		if (lines == null)
		{
			return p4AftermathCfg;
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
				flag = text.StartsWith("[Aftermath]", StringComparison.OrdinalIgnoreCase);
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
					string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
					float result;
					if (text2 == "enabled")
					{
						p4AftermathCfg.Enabled = !No(text3);
					}
					else if (text2 == "maxdistm" && float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						p4AftermathCfg.MaxDistM = ((result < 100f) ? 100f : ((result > 1000f) ? 1000f : result));
					}
				}
			}
		}
		return p4AftermathCfg;
	}
}
