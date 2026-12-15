namespace WoundsMod;

public static class PlayerKoRule0965
{
	public static bool Enabled = true;

	public const int DefaultMinSec = 10;

	public const int DefaultMaxSec = 25;

	public static int MinSec = 10;

	public static int MaxSec = 25;

	public static int ClampSec(int s)
	{
		if (s >= 2)
		{
			if (s <= 600)
			{
				return s;
			}
			return 600;
		}
		return 2;
	}

	public static void Range(bool on, int npcMin, int npcMax, int playerMin, int playerMax, out int lo, out int hi)
	{
		if (!on)
		{
			lo = ((npcMin < 2) ? 2 : npcMin);
			hi = ((npcMax < lo) ? lo : npcMax);
			return;
		}
		lo = ClampSec(playerMin);
		hi = ClampSec(playerMax);
		if (hi < lo)
		{
			hi = lo;
		}
	}

	public static int PickMs(int lo, int hi, double roll)
	{
		if (roll < 0.0)
		{
			roll = 0.0;
		}
		if (roll >= 1.0)
		{
			roll = 0.999999;
		}
		return (lo + (int)((double)(hi - lo + 1) * roll)) * 1000;
	}
}
