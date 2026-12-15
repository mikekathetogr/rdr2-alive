using System;

namespace NemesisSystem;

internal static class P4Bus
{
	private static Func<int> _renownTier;

	private static int _renownAt;

	private static Func<string> _rows;

	private static int _rowsAt;

	private static string _rowsLast = "";

	private static int _rowsPokeAt;

	private static Func<string, double> _standing;

	private static int _standingAt;

	private static Func<int, bool> _isCaptive;

	private static int _captiveAt;

	private static Func<int, string, string> _join;

	private static int _joinAt;

	private static Func<string, string, string> _gangCmd;

	private static int _gangCmdAt;

	private static Func<string> _gangPage;

	private static int _gangPageAt;

	private static bool Due(ref int at)
	{
		int tickCount = Environment.TickCount;
		if (at != 0 && tickCount - at < 0)
		{
			return false;
		}
		at = tickCount + 5000;
		if (at == 0)
		{
			at = 1;
		}
		return true;
	}

	private static object Get(string key)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData(key);
		}
		catch
		{
			return null;
		}
	}

	public static bool RenownTier(out int tier)
	{
		tier = 0;
		if (_renownTier == null && Due(ref _renownAt))
		{
			_renownTier = Get("OutfitMod.v1.RenownTier") as Func<int>;
		}
		if (_renownTier == null)
		{
			return false;
		}
		try
		{
			tier = _renownTier();
			return true;
		}
		catch
		{
			_renownTier = null;
			return false;
		}
	}

	public static void PokeRows()
	{
		int tickCount = Environment.TickCount;
		if (_rowsPokeAt == 0 || tickCount - _rowsPokeAt >= 0)
		{
			_rowsPokeAt = tickCount + 2000;
			if (_rowsPokeAt == 0)
			{
				_rowsPokeAt = 1;
			}
			Rows();
		}
	}

	public static string Rows()
	{
		if (_rows == null && Due(ref _rowsAt))
		{
			_rows = Get("OutfitMod.v1.DistrictRows") as Func<string>;
		}
		if (_rows == null)
		{
			return _rowsLast;
		}
		try
		{
			string text = _rows();
			if (!string.IsNullOrEmpty(text))
			{
				_rowsLast = text;
			}
		}
		catch
		{
			_rows = null;
		}
		return _rowsLast;
	}

	public static bool Standing(string gang, out double v)
	{
		v = 0.0;
		if (string.IsNullOrEmpty(gang))
		{
			return false;
		}
		if (_standing == null && Due(ref _standingAt))
		{
			_standing = Get("OutfitMod.v1.GangStanding") as Func<string, double>;
		}
		if (_standing == null)
		{
			return false;
		}
		try
		{
			v = _standing(gang);
			return true;
		}
		catch
		{
			_standing = null;
			return false;
		}
	}

	public static bool OutfitCaptive(int ped)
	{
		if (_isCaptive == null && Due(ref _captiveAt))
		{
			_isCaptive = (Get("HostageMod.v1.IsCaptive") ?? Get("OutfitMod.v1.IsCaptive")) as Func<int, bool>;
		}
		if (_isCaptive == null)
		{
			return false;
		}
		try
		{
			return _isCaptive(ped);
		}
		catch
		{
			_isCaptive = null;
			return false;
		}
	}

	public static Func<int, string, string> Join()
	{
		if (_join == null && Due(ref _joinAt))
		{
			_join = Get("OutfitMod.v1.JoinCrew") as Func<int, string, string>;
		}
		return _join;
	}

	public static void JoinFailed()
	{
		_join = null;
	}

	public static bool OutfitRunning()
	{
		if (_gangPage == null && Due(ref _gangPageAt))
		{
			_gangPage = Get("OutfitMod.v1.GangPage") as Func<string>;
		}
		return _gangPage != null;
	}

	public static string GangCmd(string cmd, string id)
	{
		if (_gangCmd == null)
		{
			_gangCmd = Get("OutfitMod.v1.GangCmd") as Func<string, string, string>;
		}
		if (_gangCmd == null)
		{
			return null;
		}
		try
		{
			return _gangCmd(cmd, id);
		}
		catch
		{
			_gangCmd = null;
			return null;
		}
	}
}
