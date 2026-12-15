using System;

namespace OutfitMod;

internal static class WaveMode
{
	public static (bool on, int cnt) Step(bool on, int cnt, int me, int enter, int exit, int hold)
	{
		if (!(on ? (me < exit) : (me >= enter)))
		{
			return (on: on, cnt: 0);
		}
		cnt++;
		if (cnt >= Math.Max(1, hold))
		{
			return (on: !on, cnt: 0);
		}
		return (on: on, cnt: cnt);
	}

	public static bool Blocks(bool on, string gang, bool foothold)
	{
		if (on && !string.IsNullOrEmpty(gang) && gang != "vdl")
		{
			return !foothold;
		}
		return false;
	}
}
