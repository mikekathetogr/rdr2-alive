namespace HostageMod;

public static class SurrenderGroupCore
{
	public static bool Enabled = true;

	public static int RecheckMs = 500;

	public const int Neutral = 3;

	public static bool ShouldMove(bool enabled, bool exists, bool dead, bool hostageOwned, uint cur, uint captive)
	{
		if (enabled && exists && !dead && !hostageOwned && captive != 0)
		{
			return cur != captive;
		}
		return false;
	}

	public static bool ShouldRestore(bool exists, bool dead, bool hostageOwned, uint cur, uint captive, uint orig)
	{
		if (exists && !dead && !hostageOwned && orig != 0 && cur == captive)
		{
			return captive != 0;
		}
		return false;
	}

	public static uint OriginalForTrack(uint remembered, uint current)
	{
		if (remembered == 0)
		{
			return current;
		}
		return remembered;
	}

	public static string MoveLog(int ped, uint from, uint to, string why)
	{
		return "[SURRENDERGRP] ped=" + ped + " group 0x" + from.ToString("X8") + " -> HOSTAGE_CAPTIVE 0x" + to.ToString("X8") + " (" + why + "): crew will not pick him as a target, shoot, punch or pistol-whip him; you still can";
	}

	public static string RestoreLog(int ped, uint to, string why)
	{
		return "[SURRENDERGRP] ped=" + ped + " back to group 0x" + to.ToString("X8") + " (" + why + ")";
	}
}
