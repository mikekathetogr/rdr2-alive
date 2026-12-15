using System;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;

namespace OutfitMod;

internal static class Honor
{
	private static bool _broken;

	private static bool _logged;

	private static int _value = int.MinValue;

	private static int _next;

	[DllImport("ScriptHookRDR2.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "?getGlobalPtr@@YAPEA_KH@Z")]
	private static extern IntPtr getGlobalPtr(int id);

	public static int Get(Config cfg, int now)
	{
		if (_broken || cfg.HonorGlobal <= 0)
		{
			return int.MinValue;
		}
		if (now < _next && _value != int.MinValue)
		{
			return _value;
		}
		_next = now + 5000;
		if (!Read(cfg.HonorGlobal, out var raw))
		{
			_broken = true;
			Log.Info("honor: can't read the honor global (" + cfg.HonorGlobal + "); recruits ignore honor");
			return int.MinValue;
		}
		if (raw < -400 || raw > 400)
		{
			if (!_logged)
			{
				_logged = true;
				Log.Info("honor: global " + cfg.HonorGlobal + " holds " + raw + " (not honor on this game build?) - recruits ignore honor");
			}
			_value = int.MinValue;
			return _value;
		}
		int v = Math.Max(-100, Math.Min(100, raw * 100 / 320));
		if (v != _value)
		{
			Log.Info("honor: " + v + " (raw " + raw + ")");
		}
		_value = v;
		return v;
	}

	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	private static bool Read(int idx, out int raw)
	{
		raw = 0;
		try
		{
			IntPtr p = getGlobalPtr(idx);
			if (p == IntPtr.Zero)
			{
				return false;
			}
			raw = Marshal.ReadInt32(p);
			return true;
		}
		catch (Exception ex)
		{
			Log.Info("honor read: " + ex.GetType().Name + " " + ex.Message);
			return false;
		}
	}

	public static string Band(Config cfg, int h)
	{
		if (h != int.MinValue)
		{
			if (h > cfg.HonorLowAt)
			{
				if (h < cfg.HonorHighAt)
				{
					return "middling";
				}
				return "high";
			}
			return "low";
		}
		return "unknown";
	}
}
