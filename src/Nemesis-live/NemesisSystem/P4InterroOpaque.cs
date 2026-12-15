using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4InterroOpaque
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static bool _inInterro;

	private static bool _active;

	private static bool _saidDraw;

	internal static bool InterroDrawn;

	internal static int SolidBrushes;

	internal static int OldBrushes;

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
						_on = P4InterroOpaqueRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[INTERRO-OPAQUE] settings read: solid interrogation background " + (_on ? "on" : "OFF"));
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
				P4Log.Err("interro opaque ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[INTERRO-OPAQUE] interrogation menu background " + (_on ? "solid, alpha 255 (on)" : "old 2.30 grey box, alpha 170 (OFF)") + " - kill switch [UI] InterrogateOpaqueBg");
			}
		}
		return _on;
	}

	internal static void Begin(NemesisMod.Convo c)
	{
		_inInterro = c != null && c.Kind == ConvoKind.Interrogate;
		_active = P4InterroOpaqueRules.Replace(get_On(), _inInterro);
		if (_inInterro)
		{
			InterroDrawn = true;
		}
	}

	internal static void End()
	{
		_inInterro = false;
		_active = false;
	}

	[SpecialName]
	internal static bool get_Active()
	{
		return _active;
	}

	internal static void NoteOtherBrush()
	{
		if (_inInterro)
		{
			OldBrushes++;
		}
	}

	internal static void DrawSolid(float x, float y, float w, float h)
	{
		UiDraw.Rect(x, y, w, h, 10, 10, 9, 255);
		SolidBrushes++;
		if (!_saidDraw)
		{
			_saidDraw = true;
			P4Log.Line("[INTERRO-OPAQUE] interrogation background drawn solid (alpha 255)");
		}
	}

	internal static void ClearResult()
	{
		InterroDrawn = false;
		SolidBrushes = 0;
		OldBrushes = 0;
	}
}
