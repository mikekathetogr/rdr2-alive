using System;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using Honor.Core;
using RDR2.Native;

namespace HonorMod;

internal static class N
{
	public const ulong PLAYER_PED_ID = 676232123644776160uL;

	public const ulong DOES_ENTITY_EXIST = 15288549665617679991uL;

	public const ulong IS_ENTITY_DEAD = 9032848150478474170uL;

	public const ulong GET_ENTITY_MODEL = 15741956411112870757uL;

	public const ulong GET_REL_GROUP = 9060627034653941508uL;

	public const ulong SOURCE_OF_DEATH = 10648961764697600652uL;

	public const ulong IS_PED_HOGTIED = 4225023839706616697uL;

	public const ulong IS_BEING_HOGTIED = 15299778380590375022uL;

	public const ulong GET_HASH_KEY = 18245216261115531191uL;

	[DllImport("ScriptHookRDR2.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "?getGlobalPtr@@YAPEA_KH@Z")]
	private static extern IntPtr getGlobalPtr(int id);

	public static int PlayerPed()
	{
		try
		{
			return Function.Call<int>(676232123644776160uL, Array.Empty<InputArgument>());
		}
		catch
		{
			return 0;
		}
	}

	public static bool Exists(int e)
	{
		if (e == 0)
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	public static bool IsDead(int e)
	{
		if (!Exists(e))
		{
			return true;
		}
		try
		{
			return Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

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

	public static uint RelGroup(int e)
	{
		try
		{
			return Function.Call<uint>(9060627034653941508uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0u;
		}
	}

	public static int SourceOfDeath(int e)
	{
		try
		{
			return Function.Call<int>(10648961764697600652uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0;
		}
	}

	public static bool IsHogtied(int e)
	{
		if (!Exists(e))
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(4225023839706616697uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	public static bool IsBeingHogtied(int e)
	{
		if (!Exists(e))
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(15299778380590375022uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	public static uint Hash(string s)
	{
		try
		{
			return Function.Call<uint>(18245216261115531191uL, new InputArgument[1] { s ?? "" });
		}
		catch
		{
			return Catalog.Joaat(s);
		}
	}

	public static bool YouHurt(int ped, int player)
	{
		if (ped == 0 || player == 0)
		{
			return false;
		}
		try
		{
			return ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(ped, player, p2: true, p3: true);
		}
		catch
		{
			return false;
		}
	}

	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	public static bool ReadHonor(int idx, out int raw)
	{
		raw = 0;
		if (idx <= 0)
		{
			return false;
		}
		try
		{
			IntPtr globalPtr = getGlobalPtr(idx);
			if (globalPtr == IntPtr.Zero)
			{
				return false;
			}
			raw = Marshal.ReadInt32(globalPtr);
			return true;
		}
		catch (Exception ex)
		{
			Log.Info("honor read: " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}

	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	public static bool WriteHonor(int idx, int raw)
	{
		if (idx <= 0)
		{
			return false;
		}
		try
		{
			IntPtr globalPtr = getGlobalPtr(idx);
			if (globalPtr == IntPtr.Zero)
			{
				return false;
			}
			Marshal.WriteInt32(globalPtr, raw);
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("honor write: " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}

	public static int Scaled(int raw)
	{
		if (raw < -400 || raw > 400)
		{
			return int.MinValue;
		}
		return Math.Max(-100, Math.Min(100, raw * 100 / 320));
	}
}
