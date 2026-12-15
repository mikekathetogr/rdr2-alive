using System;

namespace HostageMod;

internal sealed class FocusProbe
{
	public const int RecheckMs = 500;

	public const int NameCacheMs = 500;

	private readonly Func<IntPtr> _fg;

	private readonly Func<IntPtr, uint> _pidOf;

	private readonly Func<uint, string> _nameOf;

	private readonly uint _myPid;

	private IntPtr _hwnd = IntPtr.Zero;

	private bool _hwndOk = true;

	private int _hwndAt = int.MinValue;

	private uint _namePid;

	private string _name = "?";

	private int _nameAt = int.MinValue;

	public bool Was = true;

	public int BackAt = int.MinValue;

	public int PidReads;

	public int NameLookups;

	public int Calls;

	public FocusProbe(Func<IntPtr> fg, Func<IntPtr, uint> pidOf, Func<uint, string> nameOf, uint myPid)
	{
		_fg = fg;
		_pidOf = pidOf;
		_nameOf = nameOf;
		_myPid = myPid;
	}

	public bool Track(int now)
	{
		Calls++;
		bool ok;
		try
		{
			IntPtr w = _fg();
			if (w == IntPtr.Zero)
			{
				ok = false;
				_hwnd = IntPtr.Zero;
			}
			else if (w == _hwnd && _hwndAt != int.MinValue && now - _hwndAt < 500 && now >= _hwndAt)
			{
				ok = _hwndOk;
			}
			else
			{
				PidReads++;
				_hwnd = w;
				_hwndAt = now;
				ok = (_hwndOk = _pidOf(w) == _myPid);
			}
		}
		catch
		{
			ok = false;
			_hwnd = IntPtr.Zero;
		}
		if (ok && !Was)
		{
			BackAt = now;
		}
		Was = ok;
		return ok;
	}

	public string FrontName(int now)
	{
		try
		{
			IntPtr w = _fg();
			if (w == IntPtr.Zero)
			{
				return "none";
			}
			uint pid = _pidOf(w);
			if (pid == _myPid)
			{
				return "game";
			}
			if (pid == _namePid && _nameAt != int.MinValue && now - _nameAt < 500 && now >= _nameAt)
			{
				return _name;
			}
			NameLookups++;
			string i = null;
			try
			{
				i = _nameOf(pid);
			}
			catch
			{
			}
			_namePid = pid;
			_nameAt = now;
			_name = (string.IsNullOrEmpty(i) ? ("pid " + pid) : i);
			return _name;
		}
		catch
		{
			return "error";
		}
	}
}
