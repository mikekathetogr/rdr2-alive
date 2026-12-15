using System;

namespace OutfitMod;

internal static class TakeAlive
{
	public static int Chance(int men, double loyalty, int basePct, int perMan)
	{
		if (men > 0)
		{
			return Math.Max(10, Math.Min(80, basePct + perMan * men + (int)Math.Round((loyalty - 50.0) / 5.0)));
		}
		return 0;
	}

	public static bool Taken(int chance, int roll100)
	{
		return roll100 < chance;
	}

	public static string Why(bool enabled, bool hasHideout, bool hasGang)
	{
		if (!enabled)
		{
			return "take-alive is off (SquadHit.TakeAlive)";
		}
		if (!hasGang)
		{
			return "a job target has no gang man to take";
		}
		if (!hasHideout)
		{
			return "you need a hideout cellar to keep him";
		}
		return null;
	}

	public static int RankFor(int roll100)
	{
		if (roll100 >= 70)
		{
			return 2;
		}
		return 1;
	}
}
