using System;

namespace OutfitMod;

internal static class ParleyRecruit
{
	public static int MoodRoll(string seed, long day, int range)
	{
		if (range <= 0)
		{
			return 0;
		}
		uint h = 2166136261u;
		string text = seed + "|" + day;
		foreach (char ch in text)
		{
			h ^= ch;
			h *= 16777619;
		}
		return (int)(h % (uint)(2 * range + 1)) - range;
	}

	public static int Chance(int score, int need, int range)
	{
		if (range <= 0)
		{
			if (score < need)
			{
				return 0;
			}
			return 100;
		}
		int ok = 0;
		for (int r = -range; r <= range; r++)
		{
			if (score + r >= need)
			{
				ok++;
			}
		}
		return (int)Math.Round(100.0 * (double)ok / (double)(2 * range + 1));
	}

	public static string Hint(int score, int need, int range, bool showRoll)
	{
		if (!showRoll || range <= 0)
		{
			return "score " + score + " vs " + need;
		}
		return "score " + score + " +/-" + range + " mood vs " + need + " - " + Chance(score, need, range) + "% chance";
	}

	public static string Result(int score, int roll, int need, bool showRoll)
	{
		if (!showRoll)
		{
			return "score " + (score + roll) + " vs " + need;
		}
		return "score " + score + ((roll >= 0) ? " +" : " ") + roll + " mood = " + (score + roll) + " vs " + need;
	}

	public static bool Joins(int score, int roll, int need)
	{
		return score + roll >= need;
	}
}
