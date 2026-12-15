using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

namespace NemesisSystem;

internal static class P4CrewSafe
{
	private static bool _skipTown = true;

	private static bool _idSafe = true;

	private static bool _favNo = true;

	private static bool _said;

	private static int _at = -1000000;

	private static int _sweepAt = -1000000;

	private static DateTime _stamp = DateTime.MinValue;

	private static string _path;

	private static readonly List<string> _cn = new List<string>();

	private static readonly List<int> _cp = new List<int>();

	private static readonly List<int> _tmp = new List<int>();

	private static readonly HashSet<string> _logged = new HashSet<string>();

	internal static int TownSkipped;

	internal static int TwinsUnbound;

	internal static int SceneUnbound;

	private static void Load()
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
					string[] lines = File.ReadAllLines(_path);
					_skipTown = P4CrewSafeRules.ParseKey(lines, "Town", "SkipCrewRecords", def: true);
					_idSafe = P4CrewSafeRules.ParseKey(lines, "NameCards", "OneIdentityCrewSafe", def: true);
					_favNo = P4CrewSafeRules.ParseKey(lines, "NameCards", "FavorsNoRecord", def: true);
					P4Log.Line("[CREWSAFE] settings read: Town.SkipCrewRecords " + (_skipTown ? "on" : "OFF") + ", NameCards.OneIdentityCrewSafe " + (_idSafe ? "on" : "OFF") + ", NameCards.FavorsNoRecord " + (_favNo ? "on" : "OFF"));
				}
			}
			else if (_stamp != DateTime.MinValue)
			{
				_stamp = DateTime.MinValue;
				_skipTown = true;
				_idSafe = true;
				_favNo = true;
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("crewsafe ini", ex);
		}
		if (!_said)
		{
			_said = true;
			P4Log.Line("[CREWSAFE] Town.SkipCrewRecords " + (_skipTown ? "on" : "OFF") + ", NameCards.OneIdentityCrewSafe " + (_idSafe ? "on" : "OFF") + ", NameCards.FavorsNoRecord " + (_favNo ? "on" : "OFF"));
		}
	}

	[SpecialName]
	internal static bool get_IdSafe()
	{
		Load();
		return _idSafe;
	}

	internal static void ReadCrew()
	{
		_cn.Clear();
		_cp.Clear();
		try
		{
			if (AppDomain.CurrentDomain.GetData("Outfit.v1.CrewHandles") is Func<string> func)
			{
				P4CrewSafeRules.ParseCrew(func(), _cn, _cp);
			}
		}
		catch
		{
		}
	}

	internal static bool IsMember(int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> func)
			{
				return func(ped);
			}
		}
		catch
		{
		}
		return false;
	}

	private static string Bus(string key, int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData(key) is Func<int, string> func)
			{
				return func(ped);
			}
		}
		catch
		{
		}
		return null;
	}

	internal static List<Acquaintance> HideCrew(NemesisMod self)
	{
		List<Acquaintance> list = null;
		try
		{
			Load();
			if (_skipTown)
			{
				ReadCrew();
				if (_cn.Count > 0 && self.People != null)
				{
					foreach (Acquaintance person in self.People)
					{
						if (person == null || person.Dead || person.Name == null)
						{
							continue;
						}
						bool flag = false;
						for (int i = 0; i < _cn.Count; i++)
						{
							if (string.Equals(_cn[i], person.Name, StringComparison.Ordinal) || string.Equals(_cn[i], person.FullName, StringComparison.Ordinal))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							if (list == null)
							{
								list = new List<Acquaintance>();
							}
							list.Add(person);
							person.Dead = true;
							TownSkipped++;
							if (_logged.Add("t|" + person.Name))
							{
								P4Log.Line("[CREWSAFE] town arrival skips " + person.Name + ": he is a living crew man (no twin spawned)");
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			P4Log.Err("crewsafe town", ex);
		}
		return list;
	}

	internal static void Restore(List<Acquaintance> hidden)
	{
		if (hidden == null)
		{
			return;
		}
		for (int i = 0; i < hidden.Count; i++)
		{
			try
			{
				hidden[i].Dead = false;
			}
			catch
			{
			}
		}
	}

	internal static void Tick(NemesisMod mod)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _sweepAt < 1000)
		{
			return;
		}
		_sweepAt = tickCount;
		if (mod == null)
		{
			return;
		}
		Load();
		if (!_idSafe && !_favNo)
		{
			return;
		}
		Dictionary<int, NemesisRecord> worldNemeses = mod._worldNemeses;
		if (worldNemeses == null)
		{
			return;
		}
		if (_idSafe)
		{
			ReadCrew();
		}
		else
		{
			_cn.Clear();
			_cp.Clear();
		}
		_tmp.Clear();
		foreach (KeyValuePair<int, NemesisRecord> item in worldNemeses)
		{
			_tmp.Add(item.Key);
		}
		for (int i = 0; i < _tmp.Count; i++)
		{
			int num = _tmp[i];
			if (!worldNemeses.TryGetValue(num, out var value) || value == null)
			{
				continue;
			}
			if (_idSafe && _cn.Count > 0 && !IsMember(num) && P4CrewSafeRules.IsCrewTwin(value.Name, num, _cn, _cp))
			{
				worldNemeses.Remove(num);
				TwinsUnbound++;
				P4Log.Line("[CREWSAFE] ped " + num + " carried " + value.Name + "'s record but " + value.Name + " is a living crew man (another ped) - twin unbound, crew man keeps the name");
			}
			else
			{
				if (!_favNo)
				{
					continue;
				}
				string text = Bus("Favors.v1.SceneKind", num);
				if (text != null)
				{
					string text2 = ((text == "mark") ? Bus("Favors.v1.MarkNameOf", num) : null);
					if (P4CrewSafeRules.UnbindSceneRecord(on: true, text, value.Name, text2))
					{
						worldNemeses.Remove(num);
						SceneUnbound++;
						P4Log.Line("[CREWSAFE] Favors " + text + " ped " + num + " had roster record '" + value.Name + "' - unbound" + ((text2 != null) ? (" (his name stays the contract name '" + text2 + "')") : ""));
					}
				}
			}
		}
		if (_idSafe && _cn.Count > 0 && mod._named != null)
		{
			_tmp.Clear();
			foreach (KeyValuePair<int, NemesisMod.Named> item2 in mod._named)
			{
				_tmp.Add(item2.Key);
			}
			for (int j = 0; j < _tmp.Count; j++)
			{
				int num2 = _tmp[j];
				if (mod._named.TryGetValue(num2, out var value2) && value2 != null && !IsMember(num2) && P4CrewSafeRules.IsCrewTwin(value2.Name, num2, _cn, _cp))
				{
					mod._named.Remove(num2);
					TwinsUnbound++;
					P4Log.Line("[CREWSAFE] ped " + num2 + " carried the name '" + value2.Name + "' of a living crew man (another ped) - stranger name dropped");
				}
			}
		}
		if (!_favNo || mod._named == null)
		{
			return;
		}
		_tmp.Clear();
		foreach (KeyValuePair<int, NemesisMod.Named> item3 in mod._named)
		{
			_tmp.Add(item3.Key);
		}
		for (int k = 0; k < _tmp.Count; k++)
		{
			int num3 = _tmp[k];
			if (!mod._named.TryGetValue(num3, out var value3) || value3 == null)
			{
				continue;
			}
			string text3 = Bus("Favors.v1.MarkNameOf", num3);
			if (!string.IsNullOrEmpty(text3) && !string.Equals(value3.Name, text3, StringComparison.Ordinal) && !(Bus("Favors.v1.SceneKind", num3) != "mark"))
			{
				if (_logged.Add("m|" + num3))
				{
					P4Log.Line("[CREWSAFE] Favors mark ped " + num3 + ": Nemesis name '" + value3.Name + "' -> contract name '" + text3 + "' (one name for his tag and everything that reads Nemesis' name)");
				}
				value3.Name = text3;
			}
		}
	}
}
