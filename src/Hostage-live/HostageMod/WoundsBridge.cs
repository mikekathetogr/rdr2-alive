using System;

namespace HostageMod;

internal static class WoundsBridge
{
	private static Func<bool> _fn;

	private static Func<int, string> _query;

	private static Func<string, int, string, bool> _cmd;

	private static int _nextLookup;

	public static bool MenuOpen()
	{
		try
		{
			Ensure();
			return _fn != null && _fn();
		}
		catch
		{
			_fn = null;
			return false;
		}
	}

	public static bool Available()
	{
		try
		{
			Ensure();
			return _query != null;
		}
		catch
		{
			return false;
		}
	}

	public static bool HasForce()
	{
		try
		{
			return Available() && AppDomain.CurrentDomain.GetData("WoundsMod.v1.IsPosturing") is Func<int, bool>;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsPosturing(int ped)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("WoundsMod.v1.IsPosturing") is Func<int, bool> f && f(ped);
		}
		catch
		{
			return false;
		}
	}

	public static string Query(int ped)
	{
		try
		{
			Ensure();
			return (_query != null) ? (_query(ped) ?? "") : "";
		}
		catch
		{
			_query = null;
			return "";
		}
	}

	public static bool Command(string cmd, int ped, string arg)
	{
		try
		{
			Ensure();
			return _cmd != null && _cmd(cmd, ped, arg ?? "");
		}
		catch
		{
			_cmd = null;
			return false;
		}
	}

	private static void Ensure()
	{
		int now = Environment.TickCount;
		if (_fn != null || _query != null || _cmd != null || (now - _nextLookup < 0 && _nextLookup != 0))
		{
			return;
		}
		_nextLookup = now + 2000;
		try
		{
			if (_fn == null)
			{
				_fn = AppDomain.CurrentDomain.GetData("WoundsMod.v1.MenuOpen") as Func<bool>;
			}
			if (_query == null)
			{
				_query = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") as Func<int, string>;
			}
			if (_cmd == null)
			{
				_cmd = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Command") as Func<string, int, string, bool>;
			}
		}
		catch
		{
		}
	}
}
