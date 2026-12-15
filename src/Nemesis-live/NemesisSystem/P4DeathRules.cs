using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4DeathRules
{
	public const int Idle = 0;

	public const int Wait = 1;

	public const int Dead = 2;

	public static int Step(P4DeathState s, bool looking, int now, int confirmMs)
	{
		if (!looking)
		{
			s.Seen = false;
			s.Confirmed = false;
			s.Said = false;
			return 0;
		}
		if (s.Confirmed)
		{
			return 2;
		}
		if (!s.Seen)
		{
			s.Seen = true;
			s.Since = now;
		}
		if (now - s.Since >= confirmMs)
		{
			s.Confirmed = true;
			return 2;
		}
		return 1;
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

	public static P4DeathCfg Parse(string[] lines)
	{
		P4DeathCfg p4DeathCfg = new P4DeathCfg();
		if (lines == null)
		{
			return p4DeathCfg;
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
				flag = text.StartsWith("[DeadNemesis]", StringComparison.OrdinalIgnoreCase);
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
				string text3 = text.Substring(num2 + 1).Trim();
				switch (text2)
				{
				case "enabled":
					p4DeathCfg.Enabled = B(text3, p4DeathCfg.Enabled);
					break;
				case "log":
					p4DeathCfg.Log = B(text3, p4DeathCfg.Log);
					break;
				case "confirmms":
				{
					if (int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						p4DeathCfg.ConfirmMs = ((result < 500) ? 500 : ((result > 10000) ? 10000 : result));
					}
					break;
				}
				}
			}
		}
		return p4DeathCfg;
	}
}
