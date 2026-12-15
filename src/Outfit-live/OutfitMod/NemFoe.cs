namespace OutfitMod;

internal static class NemFoe
{
	public const uint RelCriminals = 1222652248u;

	public const string WhyNamed = "a Nemesis man with a record";

	public const string WhyCriminals = "Nemesis put him in rel_criminals - he drew on you";

	public const string WhyFirst = "he came at you before you hurt him";

	public static string Why(bool hasGang, bool lawman, bool crew, string nemId, uint rel, bool hostileFirst)
	{
		if (hasGang || lawman || crew)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(nemId))
		{
			return "a Nemesis man with a record (" + nemId + ")";
		}
		if (rel == 1222652248)
		{
			return "Nemesis put him in rel_criminals - he drew on you";
		}
		if (hostileFirst)
		{
			return "he came at you before you hurt him";
		}
		return null;
	}

	public static string KillFaction(string fac, bool foe)
	{
		if (string.IsNullOrEmpty(fac))
		{
			if (!foe)
			{
				return "no gang";
			}
			return "Nemesis enemy, no gang";
		}
		return fac;
	}

	public static string Kind(string kind, bool foe)
	{
		if (!foe || !(kind == "stranger"))
		{
			return kind;
		}
		return "nemesis";
	}

	public static string HeatSkipLine(int ped, string name, string why)
	{
		return "LAW no heat: you hurt a Nemesis enemy " + (string.IsNullOrEmpty(name) ? ("ped " + ped) : (name + " (ped " + ped + ")")) + " - " + why + ". Defending yourself, not a civilian: no heat, no law affinity loss";
	}

	public static string LedgerTag(bool foe)
	{
		if (!foe)
		{
			return "";
		}
		return " [Nemesis enemy]";
	}

	public static string CreditWhat(string why)
	{
		return "Nemesis enemy (" + why + ")";
	}

	public static string AlertKind(bool law, string what)
	{
		if (law)
		{
			return "law";
		}
		if (what != null && what.StartsWith("townsman"))
		{
			return "local";
		}
		if (what != null && (what.StartsWith("gang") || what.StartsWith("Nemesis enemy")))
		{
			return "gang";
		}
		return "local";
	}
}
