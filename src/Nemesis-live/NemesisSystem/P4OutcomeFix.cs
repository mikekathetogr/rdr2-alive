using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4OutcomeFix
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _sweepAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	internal static int Refused;

	internal static int Fixed;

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
						_on = P4OutcomeRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[OUTCOME] settings read: true last outcome " + (_on ? "on" : "OFF"));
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
				P4Log.Err("outcome ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[OUTCOME] 'killed you' only for a man who really killed you " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	internal static bool Refuse(NemesisRecord rec, string outcome)
	{
		if (rec == null)
		{
			return false;
		}
		if (!P4OutcomeRules.Refuse(get_On(), outcome, rec.TimesKilledPlayer))
		{
			return false;
		}
		Refused++;
		P4Log.Line("[OUTCOME] " + rec.Name + ": 'killed you' refused - he never killed you (TimesKilledPlayer 0)");
		return true;
	}

	internal static int SweepRecord(NemesisRecord r)
	{
		if (r == null)
		{
			return 0;
		}
		string text = P4OutcomeRules.Correct(get_On(), r.LastOutcome, r.TimesKilledPlayer, r.IsAlive, r.KilledByPlayer);
		if ((object)text == r.LastOutcome)
		{
			return 0;
		}
		P4Log.Line("[OUTCOME] " + r.Name + ": stale last outcome 'killed you' (he never killed you) -> " + ((text == null) ? "cleared" : ("'" + text + "'")));
		r.LastOutcome = text;
		r.ArcStep = ((text != null) ? 1 : 0);
		Fixed++;
		return 1;
	}

	internal static void Tick(NemesisMod mod)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _sweepAt < 30000)
		{
			return;
		}
		_sweepAt = tickCount;
		if (mod == null || !get_On())
		{
			return;
		}
		int num = 0;
		List<NemesisRecord> roster = mod.Roster;
		if (roster == null)
		{
			return;
		}
		for (int i = 0; i < roster.Count; i++)
		{
			num += SweepRecord(roster[i]);
		}
		if (num <= 0)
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
