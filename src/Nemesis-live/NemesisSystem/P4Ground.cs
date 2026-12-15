using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4Ground
{
	private static bool _on = true;

	private static bool _said;

	private static int _cfgAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static int _depth;

	private static int _prev;

	private static string _key;

	[SpecialName]
	internal static bool get_On()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _cfgAt >= 20000)
		{
			_cfgAt = tickCount;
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
						_on = P4GroundRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[GROUNDDIR] settings read: ground notice by the previous value " + (_on ? "on" : "OFF"));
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
				P4Log.Err("grounddir ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[GROUNDDIR] ground notice direction from the previous value: " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	private static int Control(NemesisMod mod, District d, Gang g)
	{
		Dictionary<string, Dictionary<string, int>> controlMap = mod.ControlMap;
		int value = 0;
		if (controlMap != null && controlMap.TryGetValue(d.Key, out var value2))
		{
			value2?.TryGetValue(g.Id, out value);
		}
		return value;
	}

	internal static void Begin(NemesisMod mod, District d, Gang g)
	{
		if (_depth == 0)
		{
			_prev = 0;
			_key = null;
		}
		_depth++;
		if (mod != null && d != null && g != null && d.Key != null && g.Id != null)
		{
			_prev = Control(mod, d, g);
			_key = d.Key + "|" + g.Id;
		}
	}

	internal static void End()
	{
		if (_depth > 0)
		{
			_depth--;
		}
		if (_depth == 0)
		{
			_key = null;
		}
	}

	internal static string FixNotice(NemesisMod mod, string text)
	{
		if (_depth <= 0 || _key == null || mod == null || string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (!get_On())
		{
			return text;
		}
		int num = _key.LastIndexOf('|');
		if (num <= 0)
		{
			return text;
		}
		string key = _key.Substring(0, num);
		string key2 = _key.Substring(num + 1);
		Dictionary<string, Dictionary<string, int>> controlMap = mod.ControlMap;
		int value = 0;
		if (controlMap != null && controlMap.TryGetValue(key, out var value2))
		{
			value2?.TryGetValue(key2, out value);
		}
		string text2 = P4GroundRules.Rewrite(text, _prev, value);
		if (text2 == null)
		{
			return text;
		}
		P4Log.Line("[GROUNDDIR] notice said \"" + text + "\" but control went " + _prev + " -> " + value + " - shown as \"" + text2 + "\"");
		return text2;
	}
}
