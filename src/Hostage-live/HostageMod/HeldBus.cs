using System;
using System.Collections.Generic;

namespace HostageMod;

internal static class HeldBus
{
	private static readonly object L = new object();

	private static Dictionary<int, string> _held = new Dictionary<int, string>();

	private static int _stamp;

	internal static int StaleMs = 1500;

	private static bool _reg;

	internal static void Register()
	{
		if (_reg)
		{
			return;
		}
		_reg = true;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Held", new Func<int, string>(Why));
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Held.Version", "hostage-held 1.0 (0.6.16)");
		}
		catch
		{
		}
	}

	internal static void Publish(Dictionary<int, string> d)
	{
		lock (L)
		{
			_held = d;
			_stamp = Environment.TickCount;
		}
	}

	public static string Why(int ped)
	{
		bool stale = false;
		lock (L)
		{
			if (ped == 0)
			{
				return null;
			}
			if (Environment.TickCount - _stamp <= StaleMs)
			{
				if (_held.TryGetValue(ped, out var w))
				{
					return w;
				}
			}
			else
			{
				stale = true;
			}
		}
		try
		{
			return KatHold.HeldByOtherThan(ped, (!stale) ? 1 : 0, story: false);
		}
		catch
		{
			return null;
		}
	}
}
