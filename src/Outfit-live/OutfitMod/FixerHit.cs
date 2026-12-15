using System;

namespace OutfitMod;

internal static class FixerHit
{
	public const string Kind = "job";

	public const string Prefix = "fav:";

	public static bool KindOk(string kind)
	{
		if (!(kind == "justice") && !(kind == "beater"))
		{
			return kind == "hit";
		}
		return true;
	}

	public static bool TargetOk(bool enabled, string kind, string state, bool dealt, bool hasSpot, bool crewOn)
	{
		if (enabled && KindOk(kind) && state == "open" && !dealt && hasSpot)
		{
			return !crewOn;
		}
		return false;
	}

	public static string Key(string favourId)
	{
		if (!string.IsNullOrEmpty(favourId))
		{
			return "fav:" + favourId;
		}
		return null;
	}

	public static string FavourId(string key)
	{
		if (key == null || !key.StartsWith("fav:", StringComparison.Ordinal) || key.Length <= "fav:".Length)
		{
			return null;
		}
		return key.Substring("fav:".Length);
	}

	public static bool IsJob(SquadHitJob j)
	{
		if (j != null)
		{
			return j.Kind == "job";
		}
		return false;
	}

	public static string Name(string shortName, string asker)
	{
		return "Job: " + (string.IsNullOrEmpty(shortName) ? "a job" : shortName) + (string.IsNullOrEmpty(asker) ? "" : (" for " + asker));
	}

	public static string After(bool won, bool favourOpen)
	{
		if (favourOpen)
		{
			if (!won)
			{
				return "open";
			}
			return "complete";
		}
		return "gone";
	}
}
