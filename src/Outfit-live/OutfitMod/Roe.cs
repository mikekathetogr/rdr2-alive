using System;

namespace OutfitMod;

public static class Roe
{
	public static bool Enabled = true;

	public static bool Reasons = true;

	public const string BusKey = "HostageMod.v1.SurrenderStatus";

	public const int Guns = 0;

	public const int Straight = 3;

	public const int Ignore = 1;

	public static string ModeName(int p)
	{
		p = CrewHostageRules.Migrate(p);
		if (RoeNames.Enabled)
		{
			return RoeNames.Of(p);
		}
		return p switch
		{
			1 => "Ignore them, keep fighting", 
			3 => "Go straight for them", 
			_ => "Keep guns on them", 
		};
	}

	public static string CurrentLabel(int p)
	{
		return "ROE: " + ModeName(p);
	}

	public static int NextPrio(int p, bool anyMeansOption)
	{
		return CrewHostageRules.Next(p, killAllOption: false, anyMeansOption);
	}

	public static string StayLabel(int p, bool anyMeansOption)
	{
		return CurrentLabel(p) + "  (9 = next: " + ModeName(NextPrio(p, anyMeansOption)) + ")";
	}

	public static string ConfirmSay(int p, bool anyMeansOption)
	{
		return CurrentLabel(p) + ". Next: " + ModeName(NextPrio(p, anyMeansOption)) + ".";
	}

	public static string Describe(int p)
	{
		p = CrewHostageRules.Migrate(p);
		return p switch
		{
			1 => "your men leave the men who gave up alone and fight the next enemy. Nobody covers or ties him.", 
			3 => "your men ignore the rest of the fight and go hogtie the man who has his hands up.", 
			_ => "your men keep their guns on the men who give up, tie them after the fight and patch them up.", 
		};
	}

	public static string Ack(int p)
	{
		return "ROE: " + ModeName(p) + " - " + Describe(p);
	}

	public static string Token(int p)
	{
		p = CrewHostageRules.Migrate(p);
		return p switch
		{
			1 => "roe_ignore_keep_fighting", 
			3 => "roe_go_straight", 
			_ => "roe_keep_guns_on", 
		};
	}

	public static bool MayHarmSurrendered(int prio, bool surrendered)
	{
		return false;
	}

	public static bool Ties(int prio)
	{
		return CrewHostageRules.CrewClaims(prio);
	}

	public static string TieReason(int prio)
	{
		int p = CrewHostageRules.Migrate(prio);
		if (RoeNames.Enabled)
		{
			return RoeNames.TieReason(p);
		}
		return p switch
		{
			1 => "ROE ignore them: not tying him, the fight comes first", 
			3 => "ROE go straight: walking over to hogtie him now", 
			_ => "ROE guns on them: covering him, tie after the fight", 
		};
	}

	public static string SparedWhy(int prio, string source, string who)
	{
		return "ROE " + ShortName(prio) + ": " + (string.IsNullOrEmpty(who) ? "your men" : who) + " will not shoot or punch him - he surrendered (" + (string.IsNullOrEmpty(source) ? "hands up" : source) + ")";
	}

	public static string ShortName(int p)
	{
		p = CrewHostageRules.Migrate(p);
		if (RoeNames.Enabled)
		{
			return RoeNames.Of(p);
		}
		return p switch
		{
			1 => "ignore them", 
			3 => "go straight", 
			_ => "guns on them", 
		};
	}

	public static bool TryParse(string raw, out bool yes, out int bar, out string phase, out string why)
	{
		yes = false;
		bar = 0;
		phase = "";
		why = "";
		if (string.IsNullOrEmpty(raw))
		{
			return false;
		}
		string[] p = raw.Split(new char[1] { ';' }, 4);
		if (p.Length < 3 || (p[0] != "yes" && p[0] != "no"))
		{
			return false;
		}
		yes = p[0] == "yes";
		if (!int.TryParse(p[1], out bar))
		{
			return false;
		}
		bar = Math.Max(0, Math.Min(100, bar));
		phase = p[2];
		why = ((p.Length > 3) ? p[3] : "");
		return true;
	}

	public static bool SaysYes(string raw)
	{
		bool y;
		int bar;
		string phase;
		string why;
		return TryParse(raw, out y, out bar, out phase, out why) && y;
	}

	public static string StateLine(int prio, string raw)
	{
		if (!TryParse(raw, out var y, out var bar, out var ph, out var why))
		{
			return "ROE " + ShortName(prio) + ": no surrender answer from Hostage (older Hostage or he is not a candidate)";
		}
		return "ROE " + ShortName(prio) + ": surrender " + (y ? "YES" : "NO") + " " + bar + "% (" + ph + ((why.Length > 0) ? (": " + why) : "") + ")" + (y ? " - spared by your men" : "");
	}

	public static string SetLog(int prio, string src)
	{
		return "[ROE] mode " + Token(prio) + " (" + src + "): " + ModeName(prio) + " - " + Describe(prio);
	}
}
