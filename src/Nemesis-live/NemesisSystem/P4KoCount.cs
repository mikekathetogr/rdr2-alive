using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4KoCount
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _sweepAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly HashSet<object> _counted = new HashSet<object>();

	internal static int Counted;

	[SpecialName]
	internal static bool get_On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at >= 20000)
		{
			_at = tickCount;
			try
			{
				if (_path == null)
				{
					_path = Path.Combine(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games"), "Red Dead Redemption 2"), Path.Combine("enRAGE", "nemesis_phase4.ini"));
				}
				if (File.Exists(_path))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_path);
					if (lastWriteTimeUtc != _stamp)
					{
						_stamp = lastWriteTimeUtc;
						_on = P4KoRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[KOCOUNT] settings read: knock-outs counted everywhere " + (_on ? "on" : "OFF"));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_on = true;
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("kocount ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[KOCOUNT] knock-outs by you counted outside encounters " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	internal static bool CountOne(NemesisMod.Provocation p, bool countedByWorld)
	{
		if (p == null)
		{
			return false;
		}
		if (!P4KoRules.ShouldCount(get_On(), p.Record != null, p.KnockedOut, p.KoScored, countedByWorld, _counted.Contains(p)))
		{
			return false;
		}
		if (_counted.Count > 500)
		{
			_counted.Clear();
		}
		_counted.Add(p);
		p.Record.TimesKnockedOutByPlayer++;
		Counted++;
		P4Log.Line("[KOCOUNT] " + p.Record.Name + ": knocked out by you outside an encounter -> TimesKnockedOutByPlayer " + p.Record.TimesKnockedOutByPlayer);
		return true;
	}

	internal static void Tick(NemesisMod mod)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _sweepAt < 1000)
		{
			return;
		}
		_sweepAt = tickCount;
		if (mod == null || !get_On())
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<int, NemesisMod.Provocation> item in mod._provoked)
		{
			if (CountOne(item.Value, mod._knockedOutWorld.Contains(item.Key)))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			mod._rosterDirty = true;
		}
		catch
		{
		}
	}
}
