using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

public static class ComingForYou07405
{
	public static bool Enabled = true;

	// 0.7.443 E-15 (Mike 23:3x): a 'rat' line is an informant Nemesis knows about, not a rider. It showed as 'Laramie Gang are out looking for you - just the one, on their way' and nobody ever came.
	public static bool SkipRat07443 = true;

	public static float CrewM = 40f;

	public static float PersonM = 15f;

	public static float CampM = 50f;

	public static float ArriveM = 25f;

	public static int CooldownMs = 180000;

	public const string Key = "Nemesis.v1.ComingForYou";

	public static string TestFeed;

	public static List<CfLine07405> Parse(string text)
	{
		List<CfLine07405> i = new List<CfLine07405>();
		HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(text))
		{
			return i;
		}
		string[] array = text.Split('\n');
		for (int k = 0; k < array.Length; k++)
		{
			string[] a = array[k].Trim('\r', ' ').Split('|');
			if (a.Length == 6 && !(a[0] != "CF") && !(a[1] != "1"))
			{
				string g = a[2].Trim();
				if (g.Length != 0 && seen.Add(g) && int.TryParse(a[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var d) && int.TryParse(a[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out var j))
				{
					i.Add(new CfLine07405
					{
						Gang = g,
						DistM = ((d < 0) ? (-1) : d),
						Size = ((j >= 0) ? j : 0),
						Source = (a[5] ?? "").Trim().ToLowerInvariant()
					});
				}
			}
		}
		return i;
	}

	public static string Messenger(CfCtx07405 c)
	{
		if (c == null)
		{
			return null;
		}
		if (c.CrewM >= 0f && c.CrewM <= CrewM && !string.IsNullOrEmpty(c.CrewName))
		{
			return "crew";
		}
		if (c.CampM >= 0f && c.CampM <= CampM)
		{
			return "camp";
		}
		if (c.PersonM >= 0f && c.PersonM <= PersonM)
		{
			return "person";
		}
		return null;
	}

	public static string Decide(CfLine07405 l, CfCtx07405 c, bool enabled, int now, int lastShownAt, bool headsUpRecently)
	{
		if (!enabled)
		{
			return "skip-off";
		}
		if (l == null)
		{
			return "skip-off";
		}
		if (l.Source == "letter")
		{
			return "skip-letter";
		}
		if (SkipRat07443 && l.Source == "rat")
		{
			return "skip-rat";
		}
		if (lastShownAt != 0 && now - lastShownAt < CooldownMs)
		{
			return "skip-cooldown";
		}
		if (l.DistM >= 0 && (float)l.DistM <= ArriveM)
		{
			return "skip-arrived";
		}
		if (headsUpRecently)
		{
			return "skip-headsup";
		}
		string i = Messenger(c);
		if (i != null)
		{
			return "show-" + i;
		}
		return "hold-alone";
	}

	public static string SizeWords(int n)
	{
		if (n > 0)
		{
			if (n != 1)
			{
				if (n > 3)
				{
					if (n > 6)
					{
						return "a whole crew of 'em";
					}
					return "a good bunch of 'em";
				}
				return "a few of 'em";
			}
			return "just the one";
		}
		return "can't say how many";
	}

	public static string DistWords(int d)
	{
		if (d >= 0)
		{
			if (d > 80)
			{
				if (d > 200)
				{
					return "headed this way";
				}
				return "not far off";
			}
			return "close";
		}
		return "on their way";
	}

	public static string Text(string kind, string crewName, string gangName, int size, int dist)
	{
		string g = (string.IsNullOrWhiteSpace(gangName) ? "Some men" : gangName.Trim());
		return kind switch
		{
			"crew" => (string.IsNullOrWhiteSpace(crewName) ? "One of your men" : crewName.Trim()) + ": Boss, " + g + " riding for us - " + SizeWords(size) + ", " + DistWords(dist) + ".", 
			"camp" => "Word from camp: " + g + " are out looking for you - " + SizeWords(size) + ", " + DistWords(dist) + ".", 
			"person" => "A local: Mister, " + g + " men were asking after you - " + SizeWords(size) + ".", 
			_ => null, 
		};
	}

	public static bool HasDigit(string s)
	{
		if (s == null)
		{
			return false;
		}
		foreach (char ch in s)
		{
			if (ch >= '0' && ch <= '9')
			{
				return true;
			}
		}
		return false;
	}

	public static float ClampM(float v, float lo, float hi)
	{
		if (!float.IsNaN(v))
		{
			if (!(v < lo))
			{
				if (!(v > hi))
				{
					return v;
				}
				return hi;
			}
			return lo;
		}
		return lo;
	}

	public static string CfgLine()
	{
		return "[CFWARN] coming-for-you warnings " + (Enabled ? "ON" : "OFF (= 0.7.404)") + ": crew " + CrewM.ToString("0", CultureInfo.InvariantCulture) + " m, camp " + CampM.ToString("0", CultureInfo.InvariantCulture) + " m, person " + PersonM.ToString("0", CultureInfo.InvariantCulture) + " m, arrived " + ArriveM.ToString("0", CultureInfo.InvariantCulture) + " m, cooldown " + CooldownMs / 1000 + " s; reads Nemesis.v1.ComingForYou (nothing happens while it is absent)";
	}
}
