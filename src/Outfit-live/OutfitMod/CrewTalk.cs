using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class CrewTalk
{
	public const int PraiseDelta = 2;

	public const int ScoldDelta = -2;

	public static string HealthBand(int hp, int max)
	{
		if (max <= 0 || hp <= 0)
		{
			return "in a bad way";
		}
		double p = (double)hp * 100.0 / (double)max;
		if (!(p >= 90.0))
		{
			if (!(p >= 60.0))
			{
				if (!(p >= 30.0))
				{
					return "in a bad way";
				}
				return "hurting";
			}
			return "a bit roughed up";
		}
		return "fit";
	}

	public static string Mood(int loyalty)
	{
		if (loyalty < 80)
		{
			if (loyalty < 60)
			{
				if (loyalty < 40)
				{
					if (loyalty < 20)
					{
						return "close to walking";
					}
					return "sour";
				}
				return "steady";
			}
			return "in good spirits";
		}
		return "would ride through fire for you";
	}

	public static string Doing(string name, int hp, int max, int loyalty)
	{
		return (name ?? "He") + ": " + HealthBand(hp, max) + ", " + Mood(loyalty) + ", loyalty " + loyalty;
	}

	public static bool CanNudge(long lastDay, long today)
	{
		return today > lastDay;
	}

	public static int Nudge(int loyalty, int delta)
	{
		return Math.Max(0, Math.Min(100, loyalty + delta));
	}

	public static string PraiseLine(string name, int before, int after)
	{
		return "You praise " + name + ". He stands a bit taller. Loyalty " + before + " -> " + after + ".";
	}

	public static string ScoldLine(string name, int before, int after)
	{
		return "You chew " + name + " out. He takes it. Loyalty " + before + " -> " + after + ".";
	}

	public static Dictionary<string, string> Parse(string q)
	{
		Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrEmpty(q))
		{
			return d;
		}
		string[] array = q.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0)
			{
				d[part.Substring(0, eq).Trim()] = part.Substring(eq + 1).Trim();
			}
		}
		return d;
	}

	public static string Zone(string part)
	{
		if (string.IsNullOrEmpty(part))
		{
			return "body";
		}
		string p = part.ToLowerInvariant();
		switch (p)
		{
		case "head":
			return "head";
		case "neck":
			return "neck";
		case "torso":
			return "chest";
		default:
			if (p.Contains("arm") || p.Contains("hand"))
			{
				return "arm";
			}
			if (p.Contains("thigh") || p.Contains("calf") || p.Contains("foot"))
			{
				return "leg";
			}
			return "body";
		}
	}

	private static bool Covered(string flags)
	{
		if (!flags.Contains("+bandaged") && !flags.Contains("+sealed"))
		{
			return flags.Contains("+tourniquet");
		}
		return true;
	}

	private static bool Bleeds(string type)
	{
		if (type != "Bruise" && type != "Concussion")
		{
			return type != "Fracture";
		}
		return false;
	}

	public static string WoundsLine(string q)
	{
		if (q == null)
		{
			return null;
		}
		Dictionary<string, string> d = Parse(q);
		if (d.Count == 0)
		{
			return "I'm fine, boss. Not a scratch.";
		}
		if (d.TryGetValue("state", out var v) && v == "dead")
		{
			return null;
		}
		string[] array = new string[4] { "ko", "unconscious", "lfd", "down" };
		foreach (string i in array)
		{
			if (d.TryGetValue(i, out v) && v == "1")
			{
				return null;
			}
		}
		double blood = 100.0;
		if (d.TryGetValue("blood", out v))
		{
			double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out blood);
		}
		List<string> zones = new List<string>();
		bool bleeding = false;
		int j = 0;
		if (d.TryGetValue("wounds", out v) && !string.IsNullOrEmpty(v))
		{
			array = v.Split('|');
			foreach (string w in array)
			{
				if (!string.IsNullOrEmpty(w))
				{
					int at = w.IndexOf('@');
					string type = ((at > 0) ? w.Substring(0, at) : w);
					string rest = ((at > 0) ? w.Substring(at + 1) : "");
					int plus = rest.IndexOf('+');
					string part = ((plus >= 0) ? rest.Substring(0, plus) : rest);
					string flags = ((plus >= 0) ? rest.Substring(plus) : "");
					j++;
					string z = Zone(part);
					if (!zones.Contains(z))
					{
						zones.Add(z);
					}
					if (Bleeds(type) && !Covered(flags))
					{
						bleeding = true;
					}
				}
			}
		}
		if (j == 0 && blood >= 95.0)
		{
			return "I'm fine, boss. Not a scratch.";
		}
		string where = ((zones.Count == 0) ? "" : ((zones.Count == 1) ? ("took one in the " + zones[0]) : ("hit in the " + string.Join(" and ", zones.Take(3)))));
		string lost = ((blood >= 90.0) ? "" : ((blood >= 75.0) ? "lost some blood" : ((blood >= 60.0) ? "lost a lot of blood" : "lost too much blood")));
		List<string> bits = new List<string>();
		if (where != "")
		{
			bits.Add(where);
		}
		if (bleeding)
		{
			bits.Add("still bleeding");
		}
		if (lost != "")
		{
			bits.Add(lost);
		}
		if (bits.Count == 0)
		{
			return "Just bruises. I'm fine.";
		}
		string s = string.Join(", ", bits);
		return char.ToUpperInvariant(s[0]) + s.Substring(1) + ".";
	}

	public static string GunsLine(string name, IList<string> labels)
	{
		if (labels != null && labels.Count != 0)
		{
			return name + ": \"" + string.Join(", ", labels) + ".\"";
		}
		return name + ": \"Nothing on me, boss. Hand me a gun.\"";
	}

	public static string DaysWith(long joinedMin, long nowMin)
	{
		long d = ((joinedMin > 0 && nowMin > joinedMin) ? ((nowMin - joinedMin) / 1440) : 0);
		if (d > 0)
		{
			if (d != 1)
			{
				return d + " days with you";
			}
			return "1 day with you";
		}
		return "joined today";
	}

	public static bool KeyOk(string c)
	{
		if (string.IsNullOrWhiteSpace(c))
		{
			return false;
		}
		string u = c.Trim().ToUpperInvariant();
		return Array.IndexOf(new string[13]
		{
			"INPUT_INTERACT_LOCKON_NEG", "INPUT_INTERACT_NEG", "INPUT_CONTEXT_B", "INPUT_INTERACT_LOCKON_POS", "INPUT_INTERACT_POS", "INPUT_CONTEXT_X", "INPUT_CONTEXT_Y", "INPUT_INTERACT_LOCKON_Y", "INPUT_INTERACT_LOCKON_ROB", "INPUT_INTERACT_LOCKON_TARGET_INFO",
			"INPUT_INTERACT_LOCKON_STUDY_BINOCULARS", "INPUT_COVER", "INPUT_OPEN_WHEEL_MENU"
		}, u) < 0;
	}
}
