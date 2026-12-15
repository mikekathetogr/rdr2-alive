using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4LetterRules
{
	public const int HardMaxCattle = 12;

	public const int HardMaxCut = 50;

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

	private static void In(string v, int lo, int hi, ref int x)
	{
		if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			x = ((result < lo) ? lo : ((result > hi) ? hi : result));
		}
	}

	public static P4LetterCfg Parse(string[] lines)
	{
		P4LetterCfg p4LetterCfg = new P4LetterCfg();
		if (lines == null)
		{
			return p4LetterCfg;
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
				num = (text.StartsWith("[LetterEvents]", StringComparison.OrdinalIgnoreCase) ? 1 : (text.StartsWith("[Intel]", StringComparison.OrdinalIgnoreCase) ? 2 : 0));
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
				string text3 = text.Substring(num3 + 1).Trim().ToLowerInvariant();
				if (num == 1)
				{
					switch (text2)
					{
					case "enabled":
						p4LetterCfg.Enabled = !No(text3);
						break;
					case "cattle":
						p4LetterCfg.Cattle = !No(text3);
						break;
					case "holdontimejump":
						p4LetterCfg.HoldOnTimeJump = !No(text3);
						break;
					case "join":
						p4LetterCfg.Join = !No(text3);
						break;
					case "lietraps":
						p4LetterCfg.LieTraps = !No(text3);
						break;
					case "mincattle":
						In(text3, 1, 12, ref p4LetterCfg.MinCattle);
						break;
					case "maxcattle":
						In(text3, 1, 12, ref p4LetterCfg.MaxCattle);
						break;
					case "cutpct":
						In(text3, 0, 50, ref p4LetterCfg.CutPct);
						break;
					case "jumpgamemin":
						In(text3, 10, 1440, ref p4LetterCfg.JumpGameMin);
						break;
					case "holdleadgamemin":
						In(text3, 5, 240, ref p4LetterCfg.HoldLeadGameMin);
						break;
					case "cleanupm":
					{
						if (float.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
						{
							p4LetterCfg.CleanupM = ((result < 150f) ? 150f : ((result > 1000f) ? 1000f : result));
						}
						break;
					}
					}
				}
				else
				{
					switch (text2)
					{
					case "enabled":
						p4LetterCfg.IntelEnabled = !No(text3);
						break;
					case "letterliechance":
						In(text3, 0, 100, ref p4LetterCfg.LetterLieChance);
						break;
					case "toldliechance":
						In(text3, 0, 75, ref p4LetterCfg.ToldLieChance);
						break;
					}
				}
			}
		}
		if (p4LetterCfg.MaxCattle < p4LetterCfg.MinCattle)
		{
			p4LetterCfg.MaxCattle = p4LetterCfg.MinCattle;
		}
		return p4LetterCfg;
	}

	public static bool Jumped(long prev, long now, int jumpMin)
	{
		if (prev > 0)
		{
			return now - prev >= jumpMin;
		}
		return false;
	}

	public static bool Hold(bool on, bool hold, bool known, string kind, bool alreadyHeld, long jumpFrom, long jumpTo, long windowEnd)
	{
		if (!on || !hold || !known || alreadyHeld)
		{
			return false;
		}
		switch (kind)
		{
		case null:
		case "habit":
		case "funeral":
			return false;
		default:
			if (jumpFrom <= 0 || jumpTo <= jumpFrom)
			{
				return false;
			}
			if (windowEnd >= jumpFrom)
			{
				return windowEnd <= jumpTo;
			}
			return false;
		}
	}

	public static bool IsCattle(string title)
	{
		if (title == null)
		{
			return false;
		}
		string text = title.ToLowerInvariant();
		if (!text.Contains("cattle") && !text.Contains("herd") && !text.Contains("rustl"))
		{
			return text.Contains("steers");
		}
		return true;
	}

	public static int CattleCount(int min, int max, int roll)
	{
		if (min < 1)
		{
			min = 1;
		}
		if (max > 12)
		{
			max = 12;
		}
		if (min > max)
		{
			min = max;
		}
		if (roll < 0)
		{
			roll = -roll;
		}
		return min + roll % (max - min + 1);
	}

	public static int Cut(int take, int pct)
	{
		if (take <= 0 || pct <= 0)
		{
			return 0;
		}
		if (pct > 50)
		{
			pct = 50;
		}
		return take * pct / 100;
	}

	public static bool LetterRight(bool on, int roll100, int letterLie, bool oldRight)
	{
		if (!on)
		{
			return oldRight;
		}
		return roll100 >= letterLie;
	}

	public static int ToldCap(bool on, int chance, int cap)
	{
		if (!on || chance <= cap)
		{
			return chance;
		}
		return cap;
	}

	public static string Outcome(string how, string gang, string title)
	{
		string text = (string.IsNullOrEmpty(gang) ? "the outfit" : ("the " + gang));
		string text2 = (string.IsNullOrEmpty(title) ? "their job" : title.TrimEnd('.'));
		return how switch
		{
			"joined" => "You rode with " + text + " and they pulled it off: " + text2 + ". They paid you a share.", 
			"joinedfail" => "You rode with " + text + ", but it went wrong: " + text2 + ".", 
			"backedoff" => "You stayed out of it. " + Cap(text) + " went on with it: " + text2 + ".", 
			"fought" => "You broke up " + text + "'s job: " + text2 + ".", 
			_ => "You were there when " + text + " tried to " + text2 + ".", 
		};
	}

	private static string Cap(string s)
	{
		if (s.Length != 0)
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1);
		}
		return s;
	}

	public static string Told(string who, string body)
	{
		return (string.IsNullOrEmpty(who) ? "Somebody" : who) + " told you: " + body;
	}
}
