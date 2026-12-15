using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace NemesisSystem;

public static class TurfCap
{
	private static bool Enabled = true;

	private static int MaxRivals = 2;

	private static int EntryFloor = 5;

	private static int EntryShare = 3;

	private static int CreepDays = 7;

	private static int CreepPoints = 2;

	private static int CreepEven = 10;

	private static int SwingCap = 3;

	private static double ChallengeMult = 0.5;

	private static Func<string> _cfgSrc;

	private static int _nextCfg;

	private static int _firstTick;

	private static bool _loaded;

	private static bool _migrated;

	private static bool _dirty;

	private static long _lastCreepDay;

	private static readonly Dictionary<string, List<string>> _inc = new Dictionary<string, List<string>>();

	private static readonly Dictionary<string, Dictionary<string, int>> _snap = new Dictionary<string, Dictionary<string, int>>();

	private static readonly Dictionary<string, Dictionary<string, double>> _press = new Dictionary<string, Dictionary<string, double>>();

	private static readonly List<string> _swings = new List<string>();

	private static readonly object _lock = new object();

	private static bool _registered;

	private static readonly Random _rng = new Random();

	public static void RivalShift(string key, string winner, string loser, int pts)
	{
		if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(winner) || string.IsNullOrEmpty(loser) || pts <= 0)
		{
			return;
		}
		lock (_lock)
		{
			if (_swings.Count < 16)
			{
				_swings.Add(key + "|" + winner + "|" + loser + "|" + pts.ToString(CultureInfo.InvariantCulture));
			}
		}
	}

	internal static string IncumbentsText(string key)
	{
		if (!_inc.TryGetValue(key, out var value) || value == null)
		{
			return "";
		}
		return string.Join(",", value.ToArray());
	}

	internal static string TrendText(string key, Dictionary<string, int> c)
	{
		if (!_snap.TryGetValue(key, out var value) || value == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<string> list = new List<string>(c.Keys);
		List<string> list2 = new List<string>(value.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			if (!list.Contains(list2[i]))
			{
				list.Add(list2[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			int num = Hold(c, list[j]);
			int num2 = Hold(value, list[j]);
			if (num != num2)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(list[j]).Append(':').Append((num > num2) ? "+" : "")
					.Append((num - num2).ToString(CultureInfo.InvariantCulture));
			}
		}
		return stringBuilder.ToString();
	}

	internal static void Tick(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map, long gm)
	{
		try
		{
			if (!_registered)
			{
				_registered = true;
				AppDomain.CurrentDomain.SetData("NemesisMod.v1.Turf.RivalShift", new Action<string, string, string, int>(RivalShift));
			}
			if (_firstTick == 0)
			{
				_firstTick = Environment.TickCount | 1;
			}
			ReadCfg();
			if ((_cfgSrc == null && Environment.TickCount - _firstTick < 60000) || !Enabled)
			{
				return;
			}
			if (!_loaded)
			{
				Load();
			}
			if (!_migrated)
			{
				Migrate(mod, ds, map);
			}
			bool flag = false;
			foreach (District district in ds)
			{
				if (district != null && map.TryGetValue(district.Key, out var value) && value != null && Enforce(mod, district, value))
				{
					flag = true;
				}
			}
			if (Swings(mod, map))
			{
				flag = true;
			}
			long num = gm / 1440;
			if (_lastCreepDay == 0L)
			{
				_lastCreepDay = num;
				Snapshot(ds, map);
				_dirty = true;
			}
			else if (num - _lastCreepDay >= CreepDays)
			{
				_lastCreepDay = num;
				if (Creep(mod, ds, map))
				{
					flag = true;
				}
				Snapshot(ds, map);
				_dirty = true;
			}
			if (flag)
			{
				mod.SaveWorld();
			}
			if (_dirty)
			{
				Save();
			}
		}
		catch (Exception ex)
		{
			OutfitGang.Log("turfcap error: " + ex.GetType().Name + ": " + ex.Message);
		}
	}

	private static List<string> IncOf(string key)
	{
		if (!_inc.TryGetValue(key, out var value) || value == null)
		{
			value = new List<string>();
			_inc[key] = value;
		}
		return value;
	}

	private static bool Enforce(NemesisMod mod, District d, Dictionary<string, int> c)
	{
		bool result = false;
		List<string> list = IncOf(d.Key);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (!Rival(mod, list[num]))
			{
				list.RemoveAt(num);
				_dirty = true;
			}
		}
		List<string> list2 = new List<string>(c.Keys);
		for (int i = 0; i < list2.Count; i++)
		{
			string text = list2[i];
			int num2 = c[text];
			if (num2 <= 0 || !Rival(mod, text) || list.Contains(text))
			{
				continue;
			}
			if (list.Count < MaxRivals)
			{
				list.Add(text);
				_dirty = true;
				mod.GrudgeLog("TURFCAP " + d.Name + ": the " + NameOf(text) + " take a free slot (" + num2 + ")");
				continue;
			}
			c[text] = 0;
			result = true;
			if (!_press.TryGetValue(d.Key, out var value) || value == null)
			{
				value = new Dictionary<string, double>();
				_press[d.Key] = value;
			}
			value.TryGetValue(text, out var value2);
			value[text] = value2 + (double)num2;
			_dirty = true;
			string text2 = Weakest(list, c);
			int num3 = (int)Math.Round((double)num2 * ChallengeMult);
			if (text2 != null && num3 > 0)
			{
				c[text2] = Math.Max(0, Hold(c, text2) - num3);
			}
			mod.GrudgeLog("TURFCAP " + d.Name + ": the " + NameOf(text) + " (no slot, " + num2 + " taken back) press on the " + ((text2 != null) ? (NameOf(text2) + " -" + num3 + " -> " + Hold(c, text2)) : "nobody"));
		}
		if (list.Count >= MaxRivals)
		{
			string text3 = Weakest(list, c);
			string text4 = TopPressure(d.Key, mod);
			if (text3 != null && text4 != null && Hold(c, text3) < EntryFloor)
			{
				int num4 = Hold(c, text3);
				c[text3] = 0;
				list.Remove(text3);
				list.Add(text4);
				int val = Math.Max(0, 100 - Sum(c));
				c[text4] = Math.Min(100, num4 + Math.Min(val, EntryShare));
				_press[d.Key].Remove(text4);
				_dirty = true;
				result = true;
				mod.GrudgeLog("TURFCAP " + d.Name + ": the " + NameOf(text4) + " push the " + NameOf(text3) + " out (" + num4 + " < floor " + EntryFloor + ") and start at " + c[text4]);
				OutfitTurf.CapEvent("pushed|" + d.Key + "|" + Clean(d.Name) + "|" + text4 + "|" + Clean(NameOf(text4)) + "|" + text3 + "|" + Clean(NameOf(text3)));
			}
		}
		if (Sum(c) > 100)
		{
			Squeeze(c);
			result = true;
		}
		return result;
	}

	private static string Weakest(List<string> inc, Dictionary<string, int> c)
	{
		string result = null;
		int num = int.MaxValue;
		for (int i = 0; i < inc.Count; i++)
		{
			int num2 = Hold(c, inc[i]);
			if (num2 < num)
			{
				num = num2;
				result = inc[i];
			}
		}
		return result;
	}

	private static string TopPressure(string key, NemesisMod mod)
	{
		if (!_press.TryGetValue(key, out var value) || value == null)
		{
			return null;
		}
		string result = null;
		double num = 0.0;
		List<string> list = new List<string>(value.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			if (Rival(mod, list[i]) && value[list[i]] > num)
			{
				num = value[list[i]];
				result = list[i];
			}
		}
		return result;
	}

	private static void Migrate(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map)
	{
		_migrated = true;
		_dirty = true;
		try
		{
			string text = Path.Combine(Dir(), "world.json");
			string text2 = Path.Combine(Dir(), "world.json.pre-turfcap");
			if (File.Exists(text) && !File.Exists(text2))
			{
				File.Copy(text, text2);
			}
		}
		catch (Exception ex)
		{
			OutfitGang.Log("turfcap: world.json backup failed: " + ex.Message + " - migration skipped this session");
			_migrated = false;
			_dirty = false;
			return;
		}
		int num = 0;
		foreach (District district in ds)
		{
			if (district == null || !map.TryGetValue(district.Key, out var value) || value == null)
			{
				continue;
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>(value.Keys);
			for (int j = 0; j < list2.Count; j++)
			{
				if (value[list2[j]] > 0 && Rival(mod, list2[j]))
				{
					list.Add(list2[j]);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				for (int l = k + 1; l < list.Count; l++)
				{
					if (value[list[l]] > value[list[k]])
					{
						string value2 = list[k];
						list[k] = list[l];
						list[l] = value2;
					}
				}
			}
			List<string> list3 = IncOf(district.Key);
			list3.Clear();
			for (int m = 0; m < list.Count; m++)
			{
				if (m < MaxRivals)
				{
					list3.Add(list[m]);
					continue;
				}
				mod.GrudgeLog("TURFCAP migration " + district.Name + ": the " + NameOf(list[m]) + " (" + value[list[m]] + ") dropped - only the strongest " + MaxRivals + " rivals stay");
				value[list[m]] = 0;
				num++;
			}
		}
		mod.SaveWorld();
		OutfitGang.Log("turfcap: one-time migration done, " + num + " gang share(s) trimmed (backup enRAGE\\world.json.pre-turfcap)");
	}

	private static bool Creep(NemesisMod mod, District[] ds, Dictionary<string, Dictionary<string, int>> map)
	{
		bool result = false;
		District district = null;
		try
		{
			district = mod.CurrentDistrict;
		}
		catch
		{
		}
		foreach (District district2 in ds)
		{
			if (district2 == null || !map.TryGetValue(district2.Key, out var value) || value == null)
			{
				continue;
			}
			List<string> list = IncOf(district2.Key);
			if (list.Count < 2)
			{
				continue;
			}
			string text = list[0];
			string text2 = list[1];
			int num = Hold(value, text);
			int num2 = Hold(value, text2);
			if (num > 0 || num2 > 0)
			{
				double num3 = (double)(num + CreepEven) / (double)(num + num2 + 2 * CreepEven);
				string text3 = ((_rng.NextDouble() < num3) ? text : text2);
				string text4 = ((text3 == text) ? text2 : text);
				int num4 = Math.Min(CreepPoints, Hold(value, text4));
				if (num4 > 0)
				{
					value[text4] = Hold(value, text4) - num4;
					value[text3] = Hold(value, text3) + num4;
					result = true;
					bool flag = district != null && district.Key == district2.Key;
					mod.GrudgeLog("TURFCAP week " + district2.Name + ": the " + NameOf(text3) + " gain " + num4 + " on the " + NameOf(text4) + " (" + value[text3] + " / " + value[text4] + ")" + (flag ? " - you're there" : ""));
					OutfitTurf.CapEvent("creep|" + district2.Key + "|" + Clean(district2.Name) + "|" + text3 + "|" + Clean(NameOf(text3)) + "|" + text4 + "|" + Clean(NameOf(text4)) + "|" + num4.ToString(CultureInfo.InvariantCulture) + "|" + (flag ? "1" : "0"));
				}
			}
		}
		return result;
	}

	private static bool Swings(NemesisMod mod, Dictionary<string, Dictionary<string, int>> map)
	{
		List<string> list = null;
		lock (_lock)
		{
			if (_swings.Count > 0)
			{
				list = new List<string>(_swings);
				_swings.Clear();
			}
		}
		if (list == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list[i].Split('|');
			if (array.Length < 4 || !map.TryGetValue(array[0], out var value) || value == null)
			{
				continue;
			}
			List<string> list2 = IncOf(array[0]);
			if (list2.Contains(array[1]) && list2.Contains(array[2]))
			{
				int num = Math.Min(SwingCap, Math.Min(Int(array[3]), Hold(value, array[2])));
				if (num > 0)
				{
					value[array[2]] = Hold(value, array[2]) - num;
					value[array[1]] = Hold(value, array[1]) + num;
					result = true;
					mod.GrudgeLog("TURFCAP skirmish in " + array[0] + ": the " + NameOf(array[1]) + " beat the " + NameOf(array[2]) + " in the street, +" + num);
				}
			}
		}
		return result;
	}

	private static void Snapshot(District[] ds, Dictionary<string, Dictionary<string, int>> map)
	{
		_snap.Clear();
		for (int i = 0; i < ds.Length; i++)
		{
			if (ds[i] != null && map.TryGetValue(ds[i].Key, out var value) && value != null)
			{
				_snap[ds[i].Key] = new Dictionary<string, int>(value);
			}
		}
	}

	private static void ReadCfg()
	{
		int tickCount = Environment.TickCount;
		if (tickCount - _nextCfg < 0)
		{
			return;
		}
		_nextCfg = tickCount + ((_cfgSrc == null) ? 2000 : 10000);
		try
		{
			if (_cfgSrc == null)
			{
				_cfgSrc = AppDomain.CurrentDomain.GetData("OutfitMod.v1.TurfCapCfg") as Func<string>;
			}
			if (_cfgSrc == null)
			{
				return;
			}
			string text = _cfgSrc();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num <= 0)
				{
					continue;
				}
				string text2 = array[i].Substring(0, num).Trim();
				string text3 = array[i].Substring(num + 1).Trim();
				switch (text2)
				{
				case "Enabled":
					Enabled = text3 == "1" || text3.Equals("true", StringComparison.OrdinalIgnoreCase);
					break;
				case "MaxRivals":
					MaxRivals = Clamp(Int(text3), 1, 3);
					break;
				case "EntryFloor":
					EntryFloor = Clamp(Int(text3), 0, 50);
					break;
				case "EntryShare":
					EntryShare = Clamp(Int(text3), 0, 30);
					break;
				case "ChallengeMult":
				{
					if (double.TryParse(text3, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						ChallengeMult = Math.Max(0.0, Math.Min(2.0, result));
					}
					break;
				}
				case "CreepDays":
					CreepDays = Clamp(Int(text3), 1, 60);
					break;
				case "CreepPoints":
					CreepPoints = Clamp(Int(text3), 0, 20);
					break;
				case "CreepEven":
					CreepEven = Clamp(Int(text3), 0, 100);
					break;
				case "SwingCap":
					SwingCap = Clamp(Int(text3), 0, 10);
					break;
				}
			}
		}
		catch
		{
			_cfgSrc = null;
		}
	}

	private static string Dir()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE");
	}

	private static string StatePath()
	{
		return Path.Combine(Dir(), "outfit_turfcap.txt");
	}

	private static void Load()
	{
		_loaded = true;
		try
		{
			string path = StatePath();
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2[0] == "M" && array2.Length > 1)
				{
					_migrated = array2[1] == "1";
				}
				else if (array2[0] == "W" && array2.Length > 1)
				{
					if (long.TryParse(array2[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						_lastCreepDay = result;
					}
				}
				else
				{
					if (array2.Length < 3)
					{
						continue;
					}
					if (array2[0] == "I")
					{
						List<string> list = IncOf(array2[1]);
						list.Clear();
						string[] array3 = array2[2].Split(',');
						for (int j = 0; j < array3.Length; j++)
						{
							if (array3[j].Length > 0)
							{
								list.Add(array3[j]);
							}
						}
					}
					else
					{
						if (!(array2[0] == "S") && !(array2[0] == "P"))
						{
							continue;
						}
						string[] array4 = array2[2].Split(',');
						Dictionary<string, int> dictionary = new Dictionary<string, int>();
						Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
						for (int k = 0; k < array4.Length; k++)
						{
							int num = array4[k].IndexOf(':');
							if (num > 0)
							{
								string key = array4[k].Substring(0, num);
								string s = array4[k].Substring(num + 1);
								double result2;
								if (array2[0] == "S")
								{
									dictionary[key] = Int(s);
								}
								else if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result2))
								{
									dictionary2[key] = result2;
								}
							}
						}
						if (array2[0] == "S")
						{
							_snap[array2[1]] = dictionary;
						}
						else
						{
							_press[array2[1]] = dictionary2;
						}
					}
				}
			}
			OutfitGang.Log("turfcap: state loaded (" + _inc.Count + " districts, migrated=" + _migrated + ")");
		}
		catch (Exception ex)
		{
			OutfitGang.Log("turfcap: load failed: " + ex.Message);
		}
	}

	private static void Save()
	{
		_dirty = false;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("M|").Append(_migrated ? "1" : "0").Append("\r\n");
			stringBuilder.Append("W|").Append(_lastCreepDay.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
			List<string> list = new List<string>(_inc.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				stringBuilder.Append("I|").Append(list[i]).Append('|')
					.Append(string.Join(",", _inc[list[i]].ToArray()))
					.Append("\r\n");
			}
			list = new List<string>(_snap.Keys);
			for (int j = 0; j < list.Count; j++)
			{
				stringBuilder.Append("S|").Append(list[j]).Append('|');
				Dictionary<string, int> dictionary = _snap[list[j]];
				List<string> list2 = new List<string>(dictionary.Keys);
				for (int k = 0; k < list2.Count; k++)
				{
					if (k > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(list2[k]).Append(':').Append(dictionary[list2[k]].ToString(CultureInfo.InvariantCulture));
				}
				stringBuilder.Append("\r\n");
			}
			list = new List<string>(_press.Keys);
			for (int l = 0; l < list.Count; l++)
			{
				Dictionary<string, double> dictionary2 = _press[list[l]];
				if (dictionary2.Count == 0)
				{
					continue;
				}
				stringBuilder.Append("P|").Append(list[l]).Append('|');
				List<string> list3 = new List<string>(dictionary2.Keys);
				for (int m = 0; m < list3.Count; m++)
				{
					if (m > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(list3[m]).Append(':').Append(dictionary2[list3[m]].ToString("0.##", CultureInfo.InvariantCulture));
				}
				stringBuilder.Append("\r\n");
			}
			File.WriteAllText(StatePath(), stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			OutfitGang.Log("turfcap: save failed: " + ex.Message);
		}
	}

	private static bool Rival(NemesisMod mod, string id)
	{
		if (id == null || id == "vdl")
		{
			return false;
		}
		Gang gang = Gangs.ById(id);
		if (gang == null || gang.StoryOnly || gang.OrdersNotFeelings || gang == Gangs.Wapiti)
		{
			return false;
		}
		return !mod.IsDestroyed(gang);
	}

	private static string NameOf(string id)
	{
		Gang gang = Gangs.ById(id);
		string text = ((gang != null && !string.IsNullOrEmpty(gang.Name)) ? gang.Name : id);
		if (text.StartsWith("the ", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(4);
		}
		return text;
	}

	private static int Hold(Dictionary<string, int> c, string id)
	{
		if (id == null || !c.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value;
	}

	private static int Sum(Dictionary<string, int> c)
	{
		int num = 0;
		List<string> list = new List<string>(c.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			num += c[list[i]];
		}
		return num;
	}

	private static void Squeeze(Dictionary<string, int> c)
	{
		int num = Sum(c) - 100;
		int num2 = 0;
		while (num > 0 && num2++ < 40)
		{
			string text = null;
			int num3 = 0;
			List<string> list = new List<string>(c.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != "vdl" && c[list[i]] > num3)
				{
					num3 = c[list[i]];
					text = list[i];
				}
			}
			if (text != null)
			{
				int num4 = Math.Min(num, num3);
				c[text] -= num4;
				num -= num4;
				continue;
			}
			break;
		}
	}

	private static int Int(string s)
	{
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static int Clamp(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	private static string Clean(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
		}
		return "";
	}
}
