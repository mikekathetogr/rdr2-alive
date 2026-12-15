using System;

namespace HostageMod;

public static class DownedOverrideRule
{
	public static bool Enabled = true;

	public const float RangeM = 50f;

	public const float CrewRadiusM = 30f;

	public const int TickMs = 400;

	public static bool Outnumbered(int mine, int his)
	{
		return mine > his;
	}

	public static string Reason(string q)
	{
		if (string.IsNullOrEmpty(q))
		{
			return null;
		}
		string state = null;
		string lfd = null;
		string ko = null;
		string unc = null;
		string cant = null;
		string why = null;
		string wounds = null;
		string[] array = q.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0)
			{
				string i = part.Substring(0, eq);
				string v = part.Substring(eq + 1);
				switch (i)
				{
				case "state":
					state = v;
					break;
				case "lfd":
					lfd = v;
					break;
				case "ko":
					ko = v;
					break;
				case "unconscious":
					unc = v;
					break;
				case "cantstand":
					cant = v;
					break;
				case "cantstandwhy":
					why = v;
					break;
				case "wounds":
					wounds = v;
					break;
				}
			}
		}
		if (state == "dead" || lfd == "1" || ko == "1" || unc == "1")
		{
			return null;
		}
		if (cant == "1")
		{
			string w = why ?? "Wounds";
			if (w.StartsWith("unconscious", StringComparison.OrdinalIgnoreCase) || w.IndexOf("left for dead", StringComparison.OrdinalIgnoreCase) >= 0 || w.StartsWith("dying", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return "can't stand (" + w + ")";
		}
		string leg = BrokenLeg(wounds);
		if (leg != null)
		{
			return "broken leg bone (" + leg + ")";
		}
		return null;
	}

	public static string BrokenLeg(string wounds)
	{
		if (string.IsNullOrEmpty(wounds))
		{
			return null;
		}
		string[] array = wounds.Split('|');
		foreach (string wd in array)
		{
			int at = wd.IndexOf('@');
			if (at <= 0 || !wd.Substring(0, at).Equals("Fracture", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string rest = wd.Substring(at + 1);
			if (rest.IndexOf("+splinted", StringComparison.OrdinalIgnoreCase) < 0)
			{
				int plus = rest.IndexOf('+');
				string part = ((plus >= 0) ? rest.Substring(0, plus) : rest);
				if (part.EndsWith("Thigh", StringComparison.OrdinalIgnoreCase) || part.EndsWith("Calf", StringComparison.OrdinalIgnoreCase) || part.EndsWith("Foot", StringComparison.OrdinalIgnoreCase))
				{
					return "Fracture@" + part;
				}
			}
		}
		return null;
	}

	public static string Block(bool enabled, bool exists, bool human, bool dead, bool woundsOut, bool isPlayer, bool isCrew, bool story, bool outfitCaptive, bool surrendered, bool hogtied, bool heldHostage, bool carried, bool armed, bool friendlyToMike, string downReason, int mine, int his)
	{
		if (!enabled)
		{
			return "off";
		}
		if (!exists || !human || dead)
		{
			return "not a living man";
		}
		if (woundsOut)
		{
			return "out cold / left for dead (Wounds)";
		}
		if (isPlayer || isCrew)
		{
			return "one of yours";
		}
		if (friendlyToMike)
		{
			return "friendly";
		}
		if (surrendered)
		{
			return "already surrendered";
		}
		if (hogtied || heldHostage)
		{
			return "hogtied / held";
		}
		if (story)
		{
			return "story character";
		}
		if (outfitCaptive)
		{
			return "outfit captive";
		}
		if (carried)
		{
			return "carried";
		}
		if (!armed)
		{
			return "no gun to drop";
		}
		if (downReason == null)
		{
			return "not down";
		}
		if (!Outnumbered(mine, his))
		{
			return "not outnumbered";
		}
		return null;
	}

	public static string Line(int ped, string reason, int his, int mine)
	{
		return "[DOWNEDOVERRIDE] ped=" + ped + " reason=" + reason + " " + his + " v " + mine + ": gun dropped, surrendered, crew hold fire (adrenaline, fear, hate and grit do not matter)";
	}
}
