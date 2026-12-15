using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4InterroLayout
{
	internal static bool Active;

	private static bool _on = false;

	private static bool _said;

	private static bool _remap;

	private static int _at = -1000000;

	private static int _brushes;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static float _row0;

	private static float _pitch;

	private static float _headerBottom;

	private static int _count;

	private static int _shift;

	private static readonly string[] _labels = new string[48];

	private static readonly float[] _ys = new float[48];

	private static int _nrec;

	private static string _last = "";

	private static bool _drew;

	[SpecialName]
	internal static string get_LastResult()
	{
		return _last;
	}

	[SpecialName]
	internal static bool get_Drew()
	{
		return _drew;
	}

	internal static bool On()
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
						_on = P4InterroLayoutRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[INTERRO-LAYOUT] settings read from nemesis_phase4.ini: layout fix " + (_on ? "on" : "OFF"));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_on = false;
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("interro layout ini", ex);
			}
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[INTERRO-LAYOUT] interrogation option rows " + (_on ? "spaced so they do not overlap" : "drawn as in 2.36 (fix OFF)") + " (" + (_on ? "on" : "OFF") + ")");
		}
		return _on;
	}

	internal static void Begin(NemesisMod.Convo c)
	{
		Active = false;
		_remap = false;
		_brushes = 0;
		_nrec = 0;
		_count = 0;
		_pitch = 0.036f;
		_headerBottom = 0.106f;
		_row0 = 0f;
		_shift = 0;
		if (c != null && c.Kind == ConvoKind.Interrogate && On())
		{
			Active = true;
			_count = ((c.Options != null) ? c.Options.Count : 0);
		}
	}

	internal static void End()
	{
		if (Active && _remap && _nrec > 0)
		{
			_drew = true;
			float rowH = P4InterroLayoutRules.SelectH(_pitch);
			string[] array = new string[_nrec];
			float[] array2 = new float[_nrec];
			for (int i = 0; i < _nrec; i++)
			{
				array[i] = _labels[i];
				array2[i] = _ys[i];
			}
			_last = P4InterroLayoutRules.Judge(array, array2, _nrec, _pitch, rowH);
			P4Log.Line("[INTERRO-LAYOUT-TEST] " + _last);
		}
		Active = false;
		_remap = false;
		_shift = 0;
	}

	internal static void ClearResult()
	{
		_last = "";
		_drew = false;
		_nrec = 0;
	}

	internal static bool Brush(ref float x, ref float y, ref float w, ref float h, ref int alpha)
	{
		if (!Active)
		{
			return false;
		}
		_brushes++;
		if (_brushes == 1)
		{
			_headerBottom = y + h;
			return false;
		}
		if (_brushes != 2)
		{
			return false;
		}
		P4InterroLayoutRules.Panel(y, h, _count, _headerBottom, 0.036f, out var newY, out var newH, out var row, out var usedPitch);
		_row0 = row;
		_pitch = usedPitch;
		_remap = true;
		y = newY;
		h = newH;
		return true;
	}

	internal static float Y(float y)
	{
		if (!Active || !_remap || _shift > 0)
		{
			return y;
		}
		return P4InterroLayoutRules.RemapY(y, _row0, _pitch, on: true);
	}

	internal static float SelH(float h)
	{
		if (!Active || !_remap)
		{
			return h;
		}
		return P4InterroLayoutRules.SelectH(_pitch);
	}

	internal static void EnterShift()
	{
		_shift++;
	}

	internal static void LeaveShift()
	{
		if (_shift > 0)
		{
			_shift--;
		}
	}

	internal static void Note(string text, float y)
	{
		if (!Active || !_remap || text == null || text.Length == 0 || y < _row0 - 0.01f || _nrec >= _labels.Length)
		{
			return;
		}
		for (int i = 0; i < _nrec; i++)
		{
			if (Math.Abs(_ys[i] - y) < _pitch * 0.45f)
			{
				if (_labels[i].Length < text.Length)
				{
					_labels[i] = text;
					_ys[i] = y;
				}
				return;
			}
		}
		_labels[_nrec] = text;
		_ys[_nrec] = y;
		_nrec++;
	}
}
