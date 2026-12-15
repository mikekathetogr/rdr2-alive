using System;

namespace NemesisSystem;

internal static class P4HeldDriftRules
{
	public static bool Parse(string[] lines)
	{
		bool result = true;
		if (lines == null)
		{
			return result;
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
				flag = text.StartsWith("[Interrogation]", StringComparison.OrdinalIgnoreCase);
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
					text = text.Substring(0, num).Trim();
				}
				int num2 = text.IndexOf('=');
				if (num2 <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
				string text3 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
				if (text2 == "heldcaptivenodrift")
				{
					int num3;
					switch (text3)
					{
					default:
						num3 = ((!(text3 == "off")) ? 1 : 0);
						break;
					case "false":
					case "0":
					case "no":
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
				}
			}
		}
		return result;
	}

	public static bool Skip(bool on, string heldReason)
	{
		if (on)
		{
			return heldReason != null;
		}
		return false;
	}

	public static int ShownAimedAt(int saved, int now)
	{
		int num = now - saved;
		if (num < 0 || num > 1400)
		{
			return now - 1400;
		}
		return saved;
	}

	public static bool WouldArm(int saved, int now)
	{
		int num = now - saved;
		if (num >= 0)
		{
			return num > 1500;
		}
		return true;
	}

	public static int TestWindowMs(int graceMs)
	{
		int num = graceMs + 2000;
		if (num >= 15000)
		{
			return num;
		}
		return 15000;
	}

	public static string Judge(bool on, bool sameTalk, bool pedOk, bool gotAway, bool bolt, bool timerArmed, float terrorStart, float terrorNow, int wouldArmMs, int windowMs)
	{
		string text = "(drift timer " + (timerArmed ? "ARMED" : "off") + ", GotAway " + (gotAway ? "yes" : "no") + ", Bolt " + (bolt ? "yes" : "no") + ", fear " + terrorStart.ToString("0.0") + " -> " + terrorNow.ToString("0.0") + ", gun down for " + ((float)wouldArmMs / 1000f).ToString("0.0") + " s of " + ((float)windowMs / 1000f).ToString("0") + " s)";
		if (!on)
		{
			return "INFO: switch [Interrogation] HeldCaptiveNoDrift is OFF - this is the old 2.45 behaviour " + text + ((gotAway || timerArmed) ? "; the false 'got away' is what the switch removes" : "");
		}
		if (!pedOk)
		{
			return "FAIL: the tied man vanished or died during the test " + text;
		}
		if (!sameTalk)
		{
			return "FAIL: the questioning ended by itself before the window was over " + text;
		}
		if (gotAway || bolt)
		{
			return "FAIL: false escape - GotAway/Bolt set on a tied man " + text;
		}
		if (timerArmed)
		{
			return "FAIL: the drift timer was armed on a tied man " + text;
		}
		if (terrorNow < terrorStart - 1f)
		{
			return "FAIL: his fear dropped while the gun was down " + text;
		}
		if (wouldArmMs < windowMs - 3000)
		{
			return "INCONCLUSIVE: the gun was not down long enough (you aimed at him or he is calm) - lower it for the whole window and run again " + text;
		}
		return "PASS: tied man, gun down - no false escape, fear steady " + text;
	}
}
