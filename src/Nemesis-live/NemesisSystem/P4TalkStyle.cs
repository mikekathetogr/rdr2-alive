using System;
using System.IO;

namespace NemesisSystem;

internal static class P4TalkStyle
{
	internal static bool InConvo;

	private static bool _on = true;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static bool _said;

	private static bool _nobg = false;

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
						string[] lines = File.ReadAllLines(_path);
						_on = P4TalkStyleRules.Parse(lines);
						_nobg = P4TalkStyleRules.ParseNoBg(lines);
						P4Log.Line("[TALKSTYLE] settings read from nemesis_phase4.ini: grey style " + (_on ? "on" : "OFF") + ", no background " + (_nobg ? "on" : "OFF"));
					}
				}
				else if (_stamp != DateTime.MinValue)
				{
					_stamp = DateTime.MinValue;
					_on = true;
					_nobg = true;
				}
			}
			catch (Exception ex)
			{
				P4Log.Err("talkstyle ini", ex);
			}
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[TALKSTYLE] conversation menu " + ((_nobg && _on) ? "no grey background, text with a shadow" : "drawn grey, borderless, no number keys") + " (" + (_on ? "on" : "OFF") + ")");
		}
		return _on;
	}

	internal static bool NoBg()
	{
		On();
		if (_on)
		{
			return _nobg;
		}
		return false;
	}

	internal static void Box(float x, float y, float w, float h, int alpha)
	{
		if (!NoBg())
		{
			UiDraw.Rect(x, y, w, h, 46, 46, 46, P4TalkStyleRules.BoxAlpha(alpha));
		}
	}

	internal static void Sel(float x, float y, float w, float h)
	{
		if (!NoBg())
		{
			UiDraw.Rect(x, y, w, h, 105, 105, 105, 200);
		}
	}
}
