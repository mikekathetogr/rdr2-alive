using RDR2.Native;

namespace TestBench;

internal static class DspN
{
	public static uint Model(int e)
	{
		try
		{
			return Function.Call<uint>(15741956411112870757uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0u;
		}
	}

	public static bool IsCuffed(int p)
	{
		try
		{
			return Function.Call<bool>(8423237306564019845uL, new InputArgument[1] { p });
		}
		catch
		{
			return false;
		}
	}

	public static void Uncuff(int p)
	{
		if (!N.Alive(p))
		{
			return;
		}
		try
		{
			Function.Call(16076435279705359098uL, p, false, false);
		}
		catch
		{
		}
		try
		{
			Function.Call(7440068821593357391uL, p);
		}
		catch
		{
		}
	}

	public static bool AimedAt(int pid, int ped)
	{
		try
		{
			return PLAYER.IS_PLAYER_FREE_AIMING_AT_ENTITY(pid, ped) || PLAYER.IS_PLAYER_TARGETTING_ENTITY(pid, ped, p2: false);
		}
		catch
		{
			return false;
		}
	}
}
