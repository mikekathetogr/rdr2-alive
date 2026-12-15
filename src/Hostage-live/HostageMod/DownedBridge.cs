using System;

namespace HostageMod;

internal static class DownedBridge
{
	private static Func<bool> _isDowned;

	private static Action _giveUp;

	private static int _nextTry;

	public static bool PlayerDowned(int now)
	{
		if (_isDowned == null)
		{
			if (now < _nextTry && now >= _nextTry - 10000)
			{
				return false;
			}
			_nextTry = now + 3000;
			try
			{
				_isDowned = AppDomain.CurrentDomain.GetData("DownedMod.v1.IsDowned") as Func<bool>;
			}
			catch
			{
			}
			if (_isDowned == null)
			{
				return false;
			}
			Log.Info("Downed mod found: circles hide while you're down; K surrender will hand off to it.");
		}
		try
		{
			return _isDowned();
		}
		catch
		{
			_isDowned = null;
			return false;
		}
	}

	public static bool TryHandoffSurrender()
	{
		if (_giveUp == null)
		{
			try
			{
				_giveUp = (AppDomain.CurrentDomain.GetData("DownedMod.v1.GiveUp") as Action) ?? (AppDomain.CurrentDomain.GetData("DownedMod.v1.Surrender") as Action) ?? (AppDomain.CurrentDomain.GetData("DownedMod.v1.Plead") as Action);
			}
			catch
			{
			}
		}
		if (_giveUp == null)
		{
			return false;
		}
		try
		{
			_giveUp();
			return true;
		}
		catch
		{
			_giveUp = null;
			return false;
		}
	}
}
