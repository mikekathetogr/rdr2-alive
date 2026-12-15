using System;

namespace OutfitMod;

internal static class PostElig
{
	public const int DefaultMinShare = 3;

	public const float DefaultPerShare = 0.15f;

	public const int DefaultMaxPerTown = 5;

	public static bool NeverPosts(string gang)
	{
		switch (gang)
		{
		default:
			return gang == "lawmen";
		case "vdl":
		case "army":
		case "wapiti":
		case "law":
			return true;
		}
	}

	public static bool MayPost(string gang, int share, int minShare, bool banned)
	{
		if (string.IsNullOrEmpty(gang) || NeverPosts(gang))
		{
			return false;
		}
		if (share < minShare)
		{
			return false;
		}
		if (banned)
		{
			return false;
		}
		return true;
	}

	public static int Wanted(int share, double perShare, int maxPerTown)
	{
		if (share <= 0 || perShare <= 0.0 || maxPerTown <= 0)
		{
			return 0;
		}
		return Math.Min(Math.Max(1, (int)Math.Round((double)share * perShare)), maxPerTown);
	}
}
