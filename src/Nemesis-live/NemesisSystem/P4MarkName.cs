using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4MarkName
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _busAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static Func<int, string> _bus;

	private static readonly HashSet<int> _logged = new HashSet<int>();

	private static readonly List<int> _tmp = new List<int>();

	private static NemesisMod.Named[] _sNamed = new NemesisMod.Named[8];

	private static string[] _sNamedName = new string[8];

	private static int _nNamed;

	private static NemesisRecord[] _sRec = new NemesisRecord[8];

	private static string[] _sRecName = new string[8];

	private static int _nRec;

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
						_on = P4MarkNameRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[MARKNAME] settings read from nemesis_phase4.ini: Favors mark name on the card " + (_on ? "on" : "OFF"));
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
				P4Log.Err("markname ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[MARKNAME] Favors mark name on the card " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	private static Func<int, string> Bus()
	{
		int tickCount = Environment.TickCount;
		if (_bus == null && tickCount - _busAt >= 5000)
		{
			_busAt = tickCount;
			try
			{
				_bus = AppDomain.CurrentDomain.GetData("Favors.v1.MarkNameOf") as Func<int, string>;
			}
			catch
			{
				_bus = null;
			}
		}
		return _bus;
	}

	private static void SaveNamed(NemesisMod.Named n)
	{
		if (_nNamed != _sNamed.Length)
		{
			_sNamed[_nNamed] = n;
			_sNamedName[_nNamed] = n.Name;
			_nNamed++;
		}
	}

	private static void SaveRec(NemesisRecord r)
	{
		if (_nRec != _sRec.Length)
		{
			_sRec[_nRec] = r;
			_sRecName[_nRec] = r.Name;
			_nRec++;
		}
	}

	internal static void Apply(NemesisMod self)
	{
		_nNamed = 0;
		_nRec = 0;
		if (self == null || !get_On())
		{
			return;
		}
		Func<int, string> func = Bus();
		if (func == null)
		{
			return;
		}
		_tmp.Clear();
		if (self._named != null)
		{
			foreach (KeyValuePair<int, NemesisMod.Named> item in self._named)
			{
				_tmp.Add(item.Key);
			}
		}
		if (self._worldNemeses != null)
		{
			foreach (KeyValuePair<int, NemesisRecord> worldNemese in self._worldNemeses)
			{
				_tmp.Add(worldNemese.Key);
			}
		}
		for (int i = 0; i < _tmp.Count; i++)
		{
			int num = _tmp[i];
			string text;
			try
			{
				text = P4MarkNameRules.Clean(func(num));
			}
			catch
			{
				text = null;
				_bus = null;
			}
			if (text == null)
			{
				continue;
			}
			NemesisMod.Named value = null;
			NemesisRecord nemesisRecord = null;
			if (self._named != null)
			{
				self._named.TryGetValue(num, out value);
			}
			try
			{
				nemesisRecord = self.RecordAt(num);
			}
			catch
			{
				nemesisRecord = null;
			}
			string text2 = ((nemesisRecord != null) ? nemesisRecord.Name : value?.Name);
			if (P4MarkNameRules.ShouldSwap(enabled: true, text, text2))
			{
				if (nemesisRecord != null && !AlreadySaved(nemesisRecord))
				{
					SaveRec(nemesisRecord);
					nemesisRecord.Name = text;
				}
				if (value != null && !AlreadySaved(value))
				{
					SaveNamed(value);
					value.Name = text;
				}
				if (_logged.Add(num))
				{
					P4Log.Line("[MARKNAME] ped " + num + " card says '" + text + "' (Nemesis had '" + (text2 ?? "-") + "') - Favors contract name");
				}
			}
		}
	}

	private static bool AlreadySaved(NemesisRecord r)
	{
		for (int i = 0; i < _nRec; i++)
		{
			if (_sRec[i] == r)
			{
				return true;
			}
		}
		return false;
	}

	private static bool AlreadySaved(NemesisMod.Named n)
	{
		for (int i = 0; i < _nNamed; i++)
		{
			if (_sNamed[i] == n)
			{
				return true;
			}
		}
		return false;
	}

	internal static void Restore()
	{
		for (int i = 0; i < _nNamed; i++)
		{
			try
			{
				_sNamed[i].Name = _sNamedName[i];
			}
			catch
			{
			}
			_sNamed[i] = null;
			_sNamedName[i] = null;
		}
		for (int j = 0; j < _nRec; j++)
		{
			try
			{
				_sRec[j].Name = _sRecName[j];
			}
			catch
			{
			}
			_sRec[j] = null;
			_sRecName[j] = null;
		}
		_nNamed = 0;
		_nRec = 0;
	}
}
