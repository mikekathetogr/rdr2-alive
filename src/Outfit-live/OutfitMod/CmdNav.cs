using System.Collections.Generic;

namespace OutfitMod;

internal static class CmdNav
{
	public static int Move(int sel, int count, int dir)
	{
		if (count <= 0)
		{
			return 0;
		}
		int s = (sel + dir) % count;
		if (s >= 0)
		{
			return s;
		}
		return s + count;
	}

	public static int DigitAt(IList<int> digits, int sel)
	{
		if (digits != null && sel >= 0 && sel < digits.Count)
		{
			return digits[sel];
		}
		return -1;
	}

	public static string Foot(bool armed)
	{
		if (!armed)
		{
			return "Up/Down  Enter  -  F3 / Esc close  -  look freely";
		}
		return "Enter: fire  -  Esc: cancel";
	}

	public static string FootCycle(bool armed)
	{
		if (!armed)
		{
			return "Up/Down  Enter  -  Call / Send home: tap = next target, hold = go";
		}
		return Foot(armed: true);
	}
}
