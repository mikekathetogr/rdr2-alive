using System.Collections.Generic;
using RDR2;
using RDR2.Math;

namespace HostageMod;

internal static class AimScan
{
	private static readonly List<int> _cand = new List<int>();

	private static int _nextRefresh;

	private static float _lastRange;

	public static string LastVia;

	public static int Find(int player, Vector3 ppos, float range, int now, bool useFreeAimNative)
	{
		LastVia = null;
		if (useFreeAimNative)
		{
			int num = 0;
			try
			{
				num = N.FreeAimEntity();
			}
			catch
			{
			}
			if (num == 0)
			{
				try
				{
					num = N.TargetEntity();
				}
				catch
				{
				}
			}
			if (num != 0)
			{
				LastVia = "free-aim native";
				return num;
			}
		}
		if (now >= _nextRefresh || now < _nextRefresh - 5000 || range > _lastRange)
		{
			Refresh(player, ppos, range + 5f, now);
		}
		int num2 = 0;
		float num3 = float.MaxValue;
		for (int i = 0; i < _cand.Count; i++)
		{
			int num4 = _cand[i];
			if (N.Exists(num4) && !N.IsDead(num4))
			{
				float num5 = HostageScript.DistTo(num4, ppos);
				if (!(num5 > range) && !(num5 >= num3) && N.IsAimingAt(num4))
				{
					num2 = num4;
					num3 = num5;
				}
			}
		}
		if (num2 != 0)
		{
			LastVia = "aim scan (IS_PLAYER_FREE_AIMING_AT_ENTITY/TARGETTING)";
		}
		return num2;
	}

	private static void Refresh(int player, Vector3 ppos, float r, int now)
	{
		_nextRefresh = now + 400;
		_lastRange = r - 5f;
		_cand.Clear();
		Ped[] allPeds;
		try
		{
			allPeds = World.GetAllPeds();
		}
		catch
		{
			return;
		}
		Ped[] array = allPeds;
		foreach (Ped ped in array)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle != 0 && handle != player && !(HostageScript.DistTo(handle, ppos) > r) && N.IsHuman(handle) && !N.IsPlayerPed(handle) && !N.IsDead(handle))
			{
				_cand.Add(handle);
				if (_cand.Count >= 32)
				{
					break;
				}
			}
		}
	}
}
