using System;
using System.Reflection;

namespace WoundsMod;

internal static class NemesisUi
{
	private static object _mod;

	private static int _nextFind;

	private static FieldInfo _convo;

	private static FieldInfo _tg;

	private static FieldInfo _menu;

	private static FieldInfo _ini;

	private static FieldInfo _bullet;

	private static FieldInfo _welcome;

	private static int _busyUntil;

	private static bool _last;

	private static bool _broken;

	public static int GraceMs = 800;

	public static string Why = "";

	private static object Mod(int now)
	{
		if (_mod != null || _broken || now < _nextFind)
		{
			return _mod;
		}
		_nextFind = now + 5000;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly a in assemblies)
		{
			Type t;
			try
			{
				t = a.GetType("NemesisSystem.OutfitTurf", throwOnError: false);
			}
			catch
			{
				continue;
			}
			if (!(t == null))
			{
				object i = null;
				try
				{
					i = t.GetProperty("Mod", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(null, null) ?? t.GetField("_mod", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(null);
				}
				catch
				{
				}
				if (i != null)
				{
					Type type = i.GetType();
					_convo = type.GetField("_convo", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					_tg = type.GetField("_tg", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					_menu = type.GetField("_menu", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					_ini = type.GetField("_iniPanel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					_bullet = type.GetField("_bulletImpact", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					_welcome = type.GetField("_welcome", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					_mod = i;
				}
			}
		}
		return _mod;
	}

	private static bool Flag(FieldInfo f, object mod, string prop)
	{
		if (f == null)
		{
			return false;
		}
		object o = f.GetValue(mod);
		if (o == null)
		{
			return false;
		}
		if (prop == null)
		{
			return true;
		}
		object v = o.GetType().GetProperty(prop, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(o, null);
		bool b = default(bool);
		int num;
		if (v is bool)
		{
			b = (bool)v;
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (b ? 1u : 0u)) != 0;
	}

	public static bool Busy(int now)
	{
		object i = Mod(now);
		if (i == null)
		{
			return now < _busyUntil;
		}
		bool busy = false;
		try
		{
			if (Flag(_convo, i, null))
			{
				busy = true;
				Why = "interrogation";
			}
			else if (Flag(_menu, i, "IsOpen"))
			{
				busy = true;
				Why = "menu";
			}
			else if (Flag(_tg, i, null))
			{
				busy = true;
				Why = "telegraph";
			}
			else if (Flag(_ini, i, "IsOpen"))
			{
				busy = true;
				Why = "settings";
			}
			else if (Flag(_bullet, i, "ViewerOpen"))
			{
				busy = true;
				Why = "x-ray";
			}
			else if (Flag(_welcome, i, "IsOpen"))
			{
				busy = true;
				Why = "welcome";
			}
		}
		catch
		{
			_broken = true;
			_mod = null;
			return false;
		}
		if (busy)
		{
			_busyUntil = now + GraceMs;
		}
		_last = busy;
		if (!busy)
		{
			return now < _busyUntil;
		}
		return true;
	}
}

