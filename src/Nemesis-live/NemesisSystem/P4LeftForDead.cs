using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4LeftForDead
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly HashSet<string> _logged = new HashSet<string>();

	internal static int Rewritten;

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
						_on = P4LeftForDeadRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[LEFTFORDEAD] settings read: wording " + (_on ? "on" : "OFF"));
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
				P4Log.Err("leftfordead ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[LEFTFORDEAD] 'LEFT FOR DEAD' wording for men who cheated death " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	internal static void Apply(NemesisRecord n, List<HistoryEntry> lines)
	{
		if (n == null || lines == null || !P4LeftForDeadRules.Applies(get_On(), n.IsAlive, n.PresumedDead))
		{
			return;
		}
		for (int i = 0; i < lines.Count; i++)
		{
			HistoryEntry historyEntry = lines[i];
			if (historyEntry == null || historyEntry.Text == null)
			{
				continue;
			}
			string text = P4LeftForDeadRules.Fix(historyEntry.Text);
			if ((object)text != historyEntry.Text)
			{
				historyEntry.Text = text;
				Rewritten++;
				string item = n.Id ?? n.Name ?? "?";
				if (_logged.Count < 400 && _logged.Add(item))
				{
					P4Log.Line("[LEFTFORDEAD] " + n.Name + " (alive, presumed dead): detail page shows '" + text + "'");
				}
			}
		}
	}
}
