namespace OutfitMod;

internal static class PostGangRel
{
	public const int None = 0;

	public const int Respect = 1;

	public const int Like = 2;

	public const int Ignore = 3;

	public const int Dislike = 4;

	public const int Wanted = 5;

	public const int Hate = 6;

	public const int ToEachOther = 2;

	public const int ToPlayerDefault = 3;

	public static string GroupName(string gang)
	{
		return "OUTFIT_POST_" + (gang ?? "").ToUpperInvariant();
	}

	public static bool MayWrite(bool exists, bool dead, bool hostage, bool woundsDown)
	{
		if (exists && !dead && !hostage)
		{
			return !woundsDown;
		}
		return false;
	}

	public static bool NeedsApply(uint currentGroup, uint want)
	{
		if (want != 0)
		{
			return currentGroup != want;
		}
		return false;
	}

	public static bool ShouldApply(bool exists, bool dead, bool hostage, bool woundsDown, uint currentGroup, uint want)
	{
		if (MayWrite(exists, dead, hostage, woundsDown))
		{
			return NeedsApply(currentGroup, want);
		}
		return false;
	}

	public static uint ApplyOnce(bool exists, bool dead, bool hostage, bool woundsDown, uint current, uint want)
	{
		if (!ShouldApply(exists, dead, hostage, woundsDown, current, want))
		{
			return current;
		}
		return want;
	}

	public static bool SameGangSafe(uint groupA, uint groupB, int relAB, int relBA, int selfA, int selfB)
	{
		if (groupA == 0 || groupB == 0)
		{
			return false;
		}
		if (groupA == groupB)
		{
			if (selfA != 2)
			{
				return selfA == 1;
			}
			return true;
		}
		if (relAB == 2 || relAB == 1)
		{
			if (relBA != 2)
			{
				return relBA == 1;
			}
			return true;
		}
		return false;
	}

	public static bool PlayerSafe(int relToPlayer)
	{
		if (relToPlayer != 2 && relToPlayer != 1)
		{
			return relToPlayer == 3;
		}
		return true;
	}
}
