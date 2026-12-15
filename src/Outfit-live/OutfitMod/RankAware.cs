using System.Collections.Generic;

namespace OutfitMod;

internal static class RankAware
{
	public static bool IsSoldier(int rank)
	{
		return rank <= 1;
	}

	public static bool IsLieutenant(int rank)
	{
		if (rank >= 2)
		{
			return rank <= 4;
		}
		return false;
	}

	public static bool IsBoss(int rank)
	{
		return rank >= 5;
	}

	public static bool Knows(int captiveRank, int targetRank)
	{
		if (IsSoldier(captiveRank))
		{
			return IsLieutenant(targetRank);
		}
		if (IsLieutenant(captiveRank))
		{
			return IsBoss(targetRank);
		}
		return false;
	}

	public static string Title(int rank)
	{
		if (IsBoss(rank))
		{
			return "the boss";
		}
		if (IsLieutenant(rank))
		{
			return "his lieutenant";
		}
		return "one of their men";
	}

	public static string Who(int rank, string name)
	{
		string t = Title(rank);
		if (string.IsNullOrEmpty(name))
		{
			return t;
		}
		return t + ", " + name;
	}

	public static string None(int captiveRank, string gangName)
	{
		string g = (string.IsNullOrEmpty(gangName) ? "his outfit" : gangName);
		if (IsSoldier(captiveRank))
		{
			return "he doesn't know where the lieutenants of the " + g + " are.";
		}
		if (IsLieutenant(captiveRank))
		{
			return "he doesn't know where the boss of the " + g + " is.";
		}
		return "nothing about any officer.";
	}

	public static RankCand Pick(int captiveRank, IEnumerable<RankCand> officers)
	{
		if (officers == null)
		{
			return null;
		}
		foreach (RankCand o in officers)
		{
			if (o != null && Knows(captiveRank, o.Rank))
			{
				return o;
			}
		}
		return null;
	}

	public static string FirstLead(string who, string place, bool exact)
	{
		string at = (string.IsNullOrEmpty(place) ? "somewhere out west" : place);
		if (exact)
		{
			return who + ": he marked the spot on your map.";
		}
		return who + " keeps to " + at + ". The area is on your map.";
	}

	public static string Deeper(string who, bool exact)
	{
		return who + (exact ? ": he marked the exact spot on your map." : ": he showed you more of the area on your map.");
	}
}
