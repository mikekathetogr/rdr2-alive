using System;
using System.Collections.Generic;
using System.IO;

namespace NemesisSystem;

internal static class P4CrewTags
{
	private static bool _on = true;

	private static int _at = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static bool _said;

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
						_on = P4CrewTagsRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[CREWTAGS] settings read from nemesis_phase4.ini: crew identity " + (_on ? "on" : "OFF"));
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
				P4Log.Err("crewtags ini", ex);
			}
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[CREWTAGS] overhead tags prefer the crew name and say 'Your gang' (" + (_on ? "on" : "OFF") + ")");
		}
		return _on;
	}

	internal static void Apply(NemesisMod self)
	{
		if (self == null || !On())
		{
			return;
		}
		Dictionary<int, NemesisMod.Named> named = self._named;
		if (named == null || named.Count == 0)
		{
			return;
		}
		int[] array = new int[named.Count];
		int num = 0;
		foreach (KeyValuePair<int, NemesisMod.Named> item in named)
		{
			array[num] = item.Key;
			num++;
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = array[i];
			if (!named.TryGetValue(num2, out var value) || value == null)
			{
				continue;
			}
			bool flag = IsMember(num2);
			bool alreadyCrewStory = value.Story && P4CrewTagsRules.IsCrewNote(value.StoryNote);
			if (!P4CrewTagsRules.IsCrew(flag, alreadyCrewStory))
			{
				continue;
			}
			string text = null;
			if (flag)
			{
				text = ClaimedName(num2);
				if (text == null || text.Length == 0)
				{
					text = NameOf(num2);
				}
			}
			string text2 = P4CrewTagsRules.PreferName(text, value.Name);
			if (P4CrewTagsRules.NeedsWrite(text2, value.Name, value.Met, value.Story, value.StoryNote))
			{
				string name = value.Name;
				value.Name = text2;
				value.Title = "";
				value.Met = true;
				value.Story = true;
				value.StoryNote = "Your gang";
				named[num2] = value;
				if (name != text2)
				{
					P4Log.Line("[CREWTAGS] ped " + num2 + ": tag '" + name + "' -> '" + text2 + "' (Your gang)");
				}
			}
		}
	}

	private static bool IsMember(int ped)
	{
		try
		{
			object data = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember");
			if (data is Func<int, bool>)
			{
				return ((Func<int, bool>)data)(ped);
			}
		}
		catch
		{
		}
		return false;
	}

	private static string ClaimedName(int ped)
	{
		try
		{
			object data = AppDomain.CurrentDomain.GetData("OutfitMod.v1.ClaimedName");
			if (data is Func<int, string>)
			{
				return ((Func<int, string>)data)(ped);
			}
		}
		catch
		{
		}
		return null;
	}

	private static string NameOf(int ped)
	{
		try
		{
			object data = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NameOf");
			if (data is Func<int, string>)
			{
				return ((Func<int, string>)data)(ped);
			}
		}
		catch
		{
		}
		return null;
	}
}
