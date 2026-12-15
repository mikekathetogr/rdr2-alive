using System;
using System.IO;
using RDR2;

namespace NemesisSystem;

internal static class P4Undo
{
	private static P4UndoCfg _cfg = new P4UndoCfg();

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static bool _said;

	internal static P4UndoCfg Cfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at < 20000)
		{
			return _cfg;
		}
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
					_cfg = P4UndoRules.Parse(File.ReadAllLines(_path));
					P4Log.Line("[UNDO] settings read from nemesis_phase4.ini: extend " + (_cfg.Extend ? "on" : "OFF") + ", window " + _cfg.WindowMinutes + " min");
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("undo ini", ex);
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[UNDO] Shift+F11 keeps a restore for " + _cfg.WindowMinutes + " minutes (" + (_cfg.Extend ? "on" : "OFF") + ")");
		}
		return _cfg;
	}

	internal static string Rewrite(string text)
	{
		P4UndoCfg p4UndoCfg = Cfg();
		return P4UndoRules.Rewrite(p4UndoCfg.Extend, p4UndoCfg.WindowMinutes, text);
	}

	internal static void Before(NemesisMod self)
	{
		P4UndoCfg p4UndoCfg = Cfg();
		if (self != null)
		{
			string undoPoint = self._undoPoint;
			bool flag = undoPoint != null && undoPoint.Length > 0;
			int undoUntil = self._undoUntil;
			int num = 0;
			try
			{
				num = Game.GameTime;
			}
			catch
			{
				num = Environment.TickCount;
			}
			bool flag2 = P4UndoRules.StillOpen(p4UndoCfg.Extend, num, undoUntil, p4UndoCfg.get_WindowMs(), flag);
			if (flag2 && flag && num > undoUntil)
			{
				self._undoUntil = P4UndoRules.BumpUntil(num, undoUntil);
			}
			P4Log.Line("[UNDO] Shift+F11: " + P4UndoRules.LogLine(flag, flag2, p4UndoCfg.Extend, p4UndoCfg.WindowMinutes));
		}
	}
}
