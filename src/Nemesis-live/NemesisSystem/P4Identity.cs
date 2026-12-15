using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace NemesisSystem;

internal static class P4Identity
{
	private static bool _on = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _sweepAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly Dictionary<NemesisRecord, List<int>> _byRec = new Dictionary<NemesisRecord, List<int>>();

	private static readonly List<int> _drop = new List<int>();

	internal static int Unbound;

	internal static int NamesDropped;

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
						_on = P4IdentityRules.Parse(File.ReadAllLines(_path));
						P4Log.Line("[IDENTITY] settings read: one man one identity " + (_on ? "on" : "OFF"));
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
				P4Log.Err("identity ini", ex);
			}
			if (!_said)
			{
				_said = true;
				P4Log.Line("[IDENTITY] one man, one identity (no duplicate record peds, no stale stranger name) " + (_on ? "on" : "OFF"));
			}
		}
		return _on;
	}

	internal static List<int> Plan(Dictionary<int, NemesisRecord> world, ICollection<int> namedHandles, Dictionary<int, float> dist, List<int> namesToDrop)
	{
		return Plan(world, namedHandles, dist, namesToDrop, null);
	}

	internal static List<int> Plan(Dictionary<int, NemesisRecord> world, ICollection<int> namedHandles, Dictionary<int, float> dist, List<int> namesToDrop, Dictionary<int, bool> crew)
	{
		List<int> list = new List<int>();
		_byRec.Clear();
		foreach (KeyValuePair<int, NemesisRecord> item in world)
		{
			if (item.Value != null && dist.ContainsKey(item.Key))
			{
				if (!_byRec.TryGetValue(item.Value, out var value))
				{
					value = new List<int>();
					_byRec[item.Value] = value;
				}
				value.Add(item.Key);
			}
		}
		foreach (KeyValuePair<NemesisRecord, List<int>> item2 in _byRec)
		{
			if (item2.Value.Count < 2)
			{
				continue;
			}
			int count = item2.Value.Count;
			int[] array = new int[count];
			float[] array2 = new float[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = item2.Value[i];
				array2[i] = dist[array[i]];
			}
			int num;
			if (crew != null)
			{
				bool[] array3 = new bool[count];
				for (int j = 0; j < count; j++)
				{
					array3[j] = crew.TryGetValue(array[j], out var value2) && value2;
				}
				num = P4CrewSafeRules.KeepCrewFirst(array, array2, array3, count);
			}
			else
			{
				num = P4IdentityRules.Keep(array, array2, count);
			}
			for (int k = 0; k < count; k++)
			{
				if (k != num)
				{
					list.Add(array[k]);
				}
			}
		}
		if (namesToDrop != null)
		{
			foreach (int namedHandle in namedHandles)
			{
				if (P4IdentityRules.DropStrangerName(on: true, world.ContainsKey(namedHandle), hasNamed: true) && !list.Contains(namedHandle))
				{
					namesToDrop.Add(namedHandle);
				}
			}
		}
		return list;
	}

	internal static void Tick(NemesisMod mod)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _sweepAt < 1000)
		{
			return;
		}
		_sweepAt = tickCount;
		if (mod == null || !get_On())
		{
			return;
		}
		Dictionary<int, NemesisRecord> worldNemeses = mod._worldNemeses;
		if (worldNemeses == null || worldNemeses.Count == 0)
		{
			return;
		}
		Vector3 position;
		try
		{
			position = Game.Player.Character.Position;
		}
		catch
		{
			return;
		}
		Dictionary<int, float> dictionary = new Dictionary<int, float>();
		foreach (KeyValuePair<int, NemesisRecord> item in worldNemeses)
		{
			try
			{
				if (ENTITY.DOES_ENTITY_EXIST(item.Key))
				{
					dictionary[item.Key] = (ENTITY.GET_ENTITY_COORDS(item.Key, alive: true, realCoords: true) - position).Length();
				}
			}
			catch
			{
			}
		}
		_drop.Clear();
		List<int> namedHandles = new List<int>(mod._named.Keys);
		Dictionary<int, bool> dictionary2 = null;
		if (P4CrewSafe.get_IdSafe())
		{
			dictionary2 = new Dictionary<int, bool>();
			foreach (KeyValuePair<int, NemesisRecord> item2 in worldNemeses)
			{
				dictionary2[item2.Key] = P4CrewSafe.IsMember(item2.Key);
			}
		}
		List<int> list = Plan(worldNemeses, namedHandles, dictionary, _drop, dictionary2);
		for (int i = 0; i < list.Count; i++)
		{
			worldNemeses.TryGetValue(list[i], out var value);
			worldNemeses.Remove(list[i]);
			Unbound++;
			P4Log.Line("[IDENTITY] " + ((value != null) ? value.Name : "?") + " was bound to two live men - ped " + list[i] + " unbound (no tag, no record); the nearer one keeps the name");
		}
		for (int j = 0; j < _drop.Count; j++)
		{
			if (mod._named.TryGetValue(_drop[j], out var value2))
			{
				worldNemeses.TryGetValue(_drop[j], out var value3);
				mod._named.Remove(_drop[j]);
				NamesDropped++;
				P4Log.Line("[IDENTITY] ped " + _drop[j] + " is " + ((value3 != null) ? value3.Name : "a record") + " - stale stranger name '" + ((value2 != null) ? value2.Name : "?") + "' dropped");
			}
		}
	}
}
