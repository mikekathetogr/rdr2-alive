using RDR2.Native;

namespace OutfitMod;

internal static class Aim
{
	public unsafe static bool At(int ped)
	{
		int pid = N.PlayerId();
		if (PLAYER.IS_PLAYER_FREE_AIMING_AT_ENTITY(pid, ped) || PLAYER.IS_PLAYER_TARGETTING_ENTITY(pid, ped, p2: false))
		{
			return true;
		}
		int e = 0;
		if (PLAYER.GET_PLAYER_INTERACTION_TARGET_ENTITY(pid, &e, p2: false, p3: false))
		{
			return e == ped;
		}
		return false;
	}

	public static bool Hard(int ped)
	{
		int pid = N.PlayerId();
		try
		{
			return PLAYER.IS_PLAYER_FREE_AIMING_AT_ENTITY(pid, ped) || PLAYER.IS_PLAYER_TARGETTING_ENTITY(pid, ped, p2: false);
		}
		catch
		{
			return false;
		}
	}

	public unsafe static int AimedPed()
	{
		int player = N.PlayerId();
		int e = 0;
		if (PLAYER.GET_PLAYER_INTERACTION_TARGET_ENTITY(player, &e, p2: false, p3: false) && e != 0 && N.IsPed(e))
		{
			return e;
		}
		e = N.FreeAimEntity();
		if (e != 0 && N.IsPed(e))
		{
			return e;
		}
		return 0;
	}
}
