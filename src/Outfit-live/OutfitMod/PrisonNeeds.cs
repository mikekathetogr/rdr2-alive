using System;

namespace OutfitMod;

internal static class PrisonNeeds
{
	public static int RollPct(int basePct, bool guarded, bool fed, bool cuffed)
	{
		if (guarded)
		{
			return 0;
		}
		int p = basePct * (fed ? 1 : 2);
		if (cuffed)
		{
			p /= 2;
		}
		return Math.Max(0, Math.Min(60, p));
	}

	public static bool Escapes(int pct, Func<int> roll100)
	{
		for (int i = 0; i < 4; i++)
		{
			if (roll100() < pct)
			{
				return true;
			}
		}
		return false;
	}
}
