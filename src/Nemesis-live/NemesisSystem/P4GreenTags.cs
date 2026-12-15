using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4GreenTags
{
	internal static bool InCards;

	internal static readonly HashSet<string> CrewNames = new HashSet<string>(StringComparer.Ordinal);

	private static bool _name = true;

	private static bool _title;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static bool _said;

	[SpecialName]
	internal static bool get_NameOn()
	{
		Read();
		return _name;
	}

	[SpecialName]
	internal static bool get_TitleOn()
	{
		Read();
		return _title;
	}

	private static void Read()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _at < 20000)
		{
			return;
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
					P4GreenTagsRules.Parse(File.ReadAllLines(_path), out _name, out _title);
					P4Log.Line("[GREENTAGS] settings: green crew name " + (_name ? "on" : "OFF") + ", green 'Your gang' line " + (_title ? "on" : "off"));
				}
			}
			else if (_stamp != DateTime.MinValue)
			{
				_stamp = DateTime.MinValue;
				_name = true;
				_title = false;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("greentags ini", ex);
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[GREENTAGS] crew name cards: name green " + (_name ? "on" : "OFF") + ", 'Your gang' line green " + (_title ? "on" : "off"));
		}
	}

	internal static void Collect(NemesisMod self)
	{
		CrewNames.Clear();
		if (self == null)
		{
			return;
		}
		Dictionary<int, NemesisMod.Named> named = self._named;
		if (named == null)
		{
			return;
		}
		foreach (KeyValuePair<int, NemesisMod.Named> item in named)
		{
			NemesisMod.Named value = item.Value;
			if (value != null && value.Story && value.Name != null && value.Name.Length != 0 && P4CrewTagsRules.IsCrewNote(value.StoryNote))
			{
				CrewNames.Add(value.Name);
			}
		}
	}
}
