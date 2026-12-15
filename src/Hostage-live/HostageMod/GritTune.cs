using System;

namespace HostageMod;

public static class GritTune
{
	public static bool Enabled = true;

	public const int BonusDefault = 5;

	public static int BonusIni = 5;

	public static int Bonus
	{
		get
		{
			if (!Enabled)
			{
				return 0;
			}
			return BonusIni;
		}
	}

	public static int ClampBonus(int b)
	{
		return Math.Max(0, Math.Min(20, b));
	}

	public static int Eff(int threshold)
	{
		return Math.Max(1, Math.Min(99, threshold + Bonus));
	}
}
