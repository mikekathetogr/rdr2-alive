using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using RDR2;
using RDR2.Native;

internal static class KatKeys
{
	public const int Rev = 1;

	public const string Version = "katkeys 1.0 (hub P1)";

	private const string TableKey = "KATHETO.KeyRef.v1";

	private const string RevKey = "KATHETO.KeyRef.v1.Rev";

	public static string Mod = "?";

	public static int Priority = 50;

	public static bool Enabled = true;

	public static int StaleMs = 300;

	public static int SwitchCooldownMs = 500;

	public static int TapMaxMs = 250;

	public static int ClashHoldMs = 600;

	public static int PreemptAfterMs = 150;

	public static bool LegacyText = false;

	public static Action<string> Log;

	public static Func<string, ulong> MakeVarString;

	public static Func<uint, string> KeyName;

	private static readonly Dictionary<int, uint> _rawCtrl = new Dictionary<int, uint>();

	private static Dictionary<uint, object[]> _table;

	private static readonly Dictionary<int, uint> _ctrlOf = new Dictionary<int, uint>();

	private static readonly Dictionary<int, bool> _hold = new Dictionary<int, bool>();

	private static readonly HashSet<int> _want = new HashSet<int>();

	private static readonly HashSet<int> _cycler = new HashSet<int>();

	private static readonly Dictionary<int, bool> _applied = new Dictionary<int, bool>();

	private static readonly Dictionary<int, string> _text = new Dictionary<int, string>();

	private static readonly Dictionary<int, string> _textShown = new Dictionary<int, string>();

	private static readonly Dictionary<int, int> _firedSeen = new Dictionary<int, int>();

	private static readonly List<int> _tmp = new List<int>();

	private static readonly List<int> _order = new List<int>();

	private static bool _revLogged;

	private static int _lastTick;

	private static readonly List<int> _tmpGone = new List<int>();

	private static uint Group(uint ctrl)
	{
		string text = null;
		try
		{
			if (KeyName != null)
			{
				text = KeyName(ctrl);
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(text) || text == "Key" || text.StartsWith(":"))
		{
			return ctrl;
		}
		uint num = 2166136261u;
		string text2 = "key:" + text.ToUpperInvariant();
		for (int i = 0; i < text2.Length; i++)
		{
			num ^= text2[i];
			num *= 16777619;
		}
		return num | 0x80000000u;
	}

	private static Dictionary<uint, object[]> Table()
	{
		if (_table != null)
		{
			return _table;
		}
		try
		{
			lock (typeof(AppDomain))
			{
				Dictionary<uint, object[]> dictionary = AppDomain.CurrentDomain.GetData("KATHETO.KeyRef.v1") as Dictionary<uint, object[]>;
				if (dictionary == null)
				{
					dictionary = new Dictionary<uint, object[]>();
					AppDomain.CurrentDomain.SetData("KATHETO.KeyRef.v1", dictionary);
					AppDomain.CurrentDomain.SetData("KATHETO.KeyRef.v1.Rev", 1);
				}
				object data = AppDomain.CurrentDomain.GetData("KATHETO.KeyRef.v1.Rev");
				if (data is int && (int)data != 1)
				{
					Enabled = false;
					if (!_revLogged)
					{
						_revLogged = true;
						Say("key referee OFF: table rev " + data?.ToString() + " != mine " + 1 + " (mixed mod builds)");
					}
				}
				_table = dictionary;
			}
		}
		catch
		{
			_table = new Dictionary<uint, object[]>();
		}
		return _table;
	}

	private static void Say(string s)
	{
		try
		{
			if (Log != null)
			{
				Log("[keyref " + Mod + "] " + s);
			}
		}
		catch
		{
		}
	}

	private static int Gt()
	{
		try
		{
			return Game.GameTime;
		}
		catch
		{
			return Environment.TickCount;
		}
	}

	private static int Age(int now, int then)
	{
		int num = now - then;
		if (num >= 0)
		{
			return num;
		}
		return int.MaxValue;
	}

	private static object[] Slot(uint ctrl)
	{
		Dictionary<uint, object[]> dictionary = Table();
		if (!dictionary.TryGetValue(ctrl, out var value))
		{
			value = (dictionary[ctrl] = new object[3]
			{
				new Dictionary<int, int[]>(),
				new int[10],
				new Dictionary<int, string>()
			});
		}
		return value;
	}

	public static string Holders(uint ctrl)
	{
		try
		{
			uint key = ((ctrl != 0) ? Group(ctrl) : 0u);
			if (!Table().TryGetValue(key, out var value))
			{
				return "no KATHETO claim on this key = the game's own prompt / control";
			}
			Dictionary<int, int[]> obj = (Dictionary<int, int[]>)value[0];
			Dictionary<int, string> dictionary = (Dictionary<int, string>)value[2];
			int[] array = (int[])value[1];
			int now = Gt();
			List<string> list = new List<string>();
			foreach (KeyValuePair<int, int[]> item in obj)
			{
				if (Age(now, item.Value[1]) <= StaleMs)
				{
					dictionary.TryGetValue(item.Key, out var value2);
					_text.TryGetValue(item.Key, out var value3);
					list.Add((value2 ?? "?") + " prompt " + item.Key + ((value3 != null) ? (" '" + value3 + "'") : "") + " prio " + item.Value[0] + ((array[0] == item.Key) ? " [HAS THE KEY]" : ""));
				}
			}
			if (list.Count == 0)
			{
				return "no fresh KATHETO claim on this key = the game's own prompt / control";
			}
			return string.Join("; ", list.ToArray());
		}
		catch (Exception ex)
		{
			return "holders ? (" + ex.Message + ")";
		}
	}

	public static void OnControl(int p, uint ctrl)
	{
		if (p != 0)
		{
			uint num = ((ctrl != 0) ? Group(ctrl) : 0u);
			if (_ctrlOf.TryGetValue(p, out var value) && value != num)
			{
				Drop(p, value);
			}
			_ctrlOf[p] = num;
			_rawCtrl[p] = ctrl;
		}
	}

	public static void OnHold(int p, bool hold)
	{
		if (p != 0)
		{
			_hold[p] = hold;
		}
	}

	public static void OnText(int p, string text)
	{
		if (p != 0 && text != null)
		{
			_text[p] = text;
		}
	}

	public static void SetCycler(int p, bool on)
	{
		if (p != 0)
		{
			if (on)
			{
				_cycler.Add(p);
			}
			else
			{
				_cycler.Remove(p);
			}
		}
	}

	public static void OnDelete(int p)
	{
		if (_ctrlOf.TryGetValue(p, out var value))
		{
			Drop(p, value);
		}
		_ctrlOf.Remove(p);
		_rawCtrl.Remove(p);
		_hold.Remove(p);
		_want.Remove(p);
		_cycler.Remove(p);
		_applied.Remove(p);
		_text.Remove(p);
		_textShown.Remove(p);
		_firedSeen.Remove(p);
	}

	public static bool Visible(int p, bool on)
	{
		if (!on)
		{
			_want.Remove(p);
			if (_ctrlOf.TryGetValue(p, out var value))
			{
				Drop(p, value);
			}
			_applied[p] = false;
			return false;
		}
		_want.Add(p);
		if (!Enabled)
		{
			_applied[p] = true;
			return true;
		}
		if (!_ctrlOf.TryGetValue(p, out var value2) || value2 == 0)
		{
			_applied[p] = true;
			return true;
		}
		int now = Gt();
		Claim(p, value2, now);
		bool flag = Eval(value2, now) == p;
		_applied[p] = flag;
		return flag;
	}

	public static bool MayFire(int p)
	{
		if (!Enabled || p == 0)
		{
			return true;
		}
		if (!_ctrlOf.TryGetValue(p, out var value) || value == 0)
		{
			return true;
		}
		bool value2;
		return !_applied.TryGetValue(p, out value2) || value2;
	}

	public static bool HoldDone(int p, bool native)
	{
		if (native)
		{
			return MayFire(p);
		}
		return false;
	}

	public static bool StandardDone(int p, bool native)
	{
		if (!Enabled || p == 0)
		{
			return native;
		}
		if (!_ctrlOf.TryGetValue(p, out var value) || value == 0)
		{
			return native;
		}
		if (!Table().TryGetValue(value, out var value2))
		{
			if (native)
			{
				return MayFire(p);
			}
			return false;
		}
		int[] array = (int[])value2[1];
		if (array[5] == 0)
		{
			if (native)
			{
				return MayFire(p);
			}
			return false;
		}
		int now = Gt();
		if (array[6] == p && Age(now, array[7]) <= StaleMs && (!_firedSeen.TryGetValue(p, out var value3) || value3 != array[7]))
		{
			_firedSeen[p] = array[7];
			return true;
		}
		return false;
	}

	public static bool Yield(int p)
	{
		if (!Enabled || p == 0)
		{
			return false;
		}
		if (!_ctrlOf.TryGetValue(p, out var value) || value == 0)
		{
			return false;
		}
		if (!Table().TryGetValue(value, out var value2))
		{
			return false;
		}
		int[] array = (int[])value2[1];
		if (array[5] == 0 || array[0] != p)
		{
			return false;
		}
		int now = Gt();
		Next(value, value2, now, "tap after last option");
		return array[0] != p;
	}

	public static bool InClash(int p)
	{
		if (!Enabled || p == 0 || !_ctrlOf.TryGetValue(p, out var value))
		{
			return false;
		}
		if (!Table().TryGetValue(value, out var value2))
		{
			return false;
		}
		return ((int[])value2[1])[5] != 0;
	}

	public static string Badge(int p)
	{
		if (!Enabled || !_ctrlOf.TryGetValue(p, out var value))
		{
			return "";
		}
		if (!Table().TryGetValue(value, out var value2))
		{
			return "";
		}
		if (((int[])value2[1])[5] == 0)
		{
			return "";
		}
		Ordered(value2);
		int num = _order.IndexOf(p);
		if (num >= 0)
		{
			return "  (" + (num + 1) + "/" + _order.Count + ")";
		}
		return "";
	}

	public static void Tick()
	{
		if (!Enabled)
		{
			return;
		}
		int num = Gt();
		if (num == _lastTick)
		{
			return;
		}
		_lastTick = num;
		_tmp.Clear();
		foreach (int item in _want)
		{
			_tmp.Add(item);
		}
		for (int i = 0; i < _tmp.Count; i++)
		{
			int num2 = _tmp[i];
			if (_ctrlOf.TryGetValue(num2, out var value) && value != 0)
			{
				Claim(num2, value, num);
			}
		}
		for (int j = 0; j < _tmp.Count; j++)
		{
			int num3 = _tmp[j];
			if (!_ctrlOf.TryGetValue(num3, out var value2) || value2 == 0)
			{
				continue;
			}
			bool flag = Eval(value2, num) == num3;
			if (!_applied.TryGetValue(num3, out var value3) || value3 != flag)
			{
				_applied[num3] = flag;
				try
				{
					Function.Call(8151896636996482542uL, num3, flag);
				}
				catch
				{
				}
			}
			if (flag)
			{
				Retext(num3);
			}
		}
	}

	private static void Claim(int p, uint c, int now)
	{
		object[] array = Slot(c);
		Dictionary<int, int[]> dictionary = (Dictionary<int, int[]>)array[0];
		if (!dictionary.TryGetValue(p, out var value))
		{
			_hold.TryGetValue(p, out var value2);
			_rawCtrl.TryGetValue(p, out var value3);
			value = new int[6]
			{
				Priority,
				now,
				now,
				value2 ? 1 : 0,
				_cycler.Contains(p) ? 1 : 0,
				(int)value3
			};
			dictionary[p] = value;
			((Dictionary<int, string>)array[2])[p] = Mod;
		}
		else
		{
			value[1] = now;
			value[4] = (_cycler.Contains(p) ? 1 : 0);
			if (_hold.TryGetValue(p, out var value4))
			{
				value[3] = (value4 ? 1 : 0);
			}
		}
	}

	private static void Drop(int p, uint c)
	{
		if (Table().TryGetValue(c, out var value))
		{
			((Dictionary<int, int[]>)value[0]).Remove(p);
			((Dictionary<int, string>)value[2]).Remove(p);
		}
	}

	private static void Ordered(object[] s)
	{
		Dictionary<int, int[]> dictionary = (Dictionary<int, int[]>)s[0];
		_order.Clear();
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			_order.Add(item.Key);
		}
		for (int i = 1; i < _order.Count; i++)
		{
			int num = _order[i];
			int num2 = i - 1;
			while (num2 >= 0 && Before(dictionary[num], num, dictionary[_order[num2]], _order[num2]))
			{
				_order[num2 + 1] = _order[num2];
				num2--;
			}
			_order[num2 + 1] = num;
		}
	}

	private static bool Before(int[] a, int ha, int[] b, int hb)
	{
		if (a[0] != b[0])
		{
			return a[0] > b[0];
		}
		if (a[2] != b[2])
		{
			return a[2] - b[2] < 0;
		}
		return ha < hb;
	}

	private static void Next(uint c, object[] s, int now, string why)
	{
		int[] array = (int[])s[1];
		Ordered(s);
		if (_order.Count >= 2)
		{
			int num = _order.IndexOf(array[0]);
			int num2 = _order[(num + 1) % _order.Count];
			if (num2 != array[0])
			{
				array[0] = num2;
				array[1] = now;
				((Dictionary<int, string>)s[2]).TryGetValue(num2, out var value);
				Say("key " + Name(c) + ": " + why + " -> " + (value ?? "?") + " prompt " + num2 + " (" + (_order.IndexOf(num2) + 1) + "/" + _order.Count + ")");
			}
		}
	}

	private static int Eval(uint c, int now)
	{
		object[] array = Slot(c);
		Dictionary<int, int[]> dictionary = (Dictionary<int, int[]>)array[0];
		int[] array2 = (int[])array[1];
		_tmpGone.Clear();
		foreach (KeyValuePair<int, int[]> item in dictionary)
		{
			if (Age(now, item.Value[1]) > StaleMs)
			{
				_tmpGone.Add(item.Key);
			}
		}
		for (int i = 0; i < _tmpGone.Count; i++)
		{
			dictionary.Remove(_tmpGone[i]);
			((Dictionary<int, string>)array[2]).Remove(_tmpGone[i]);
		}
		int count = dictionary.Count;
		if (count == 0)
		{
			array2[0] = 0;
			array2[5] = 0;
			array2[3] = 0;
			array2[9] = 0;
			return 0;
		}
		bool flag = count >= 2;
		if (flag && array2[5] == 0)
		{
			Ordered(array);
			Say("key " + Name(c) + ": " + count + " prompts want it - one shows, tap = next, hold = do it");
		}
		array2[5] = (flag ? 1 : 0);
		array2[9] = count;
		if (array2[0] == 0 || !dictionary.TryGetValue(array2[0], out var value))
		{
			Ordered(array);
			array2[0] = _order[0];
			array2[1] = now;
			value = dictionary[array2[0]];
		}
		else if (flag && Age(now, array2[1]) >= SwitchCooldownMs)
		{
			foreach (KeyValuePair<int, int[]> item2 in dictionary)
			{
				if (item2.Value[0] > value[0] && item2.Value[2] - array2[1] > 0 && Age(now, item2.Value[2]) >= PreemptAfterMs)
				{
					array2[0] = item2.Key;
					array2[1] = now;
					value = item2.Value;
					((Dictionary<int, string>)array[2]).TryGetValue(item2.Key, out var value2);
					Say("key " + Name(c) + ": " + (value2 ?? "?") + " (priority " + item2.Value[0] + ") takes it");
					break;
				}
			}
		}
		if (flag && array2[4] != now)
		{
			array2[4] = now;
			bool flag2 = false;
			try
			{
				foreach (KeyValuePair<int, int[]> item3 in dictionary)
				{
					uint num = (uint)item3.Value[5];
					if (num != 0 && (Function.Call<bool>(17555624867233159754uL, new InputArgument[2] { 0, num }) || Function.Call<bool>(16309926292945926941uL, new InputArgument[2] { 0, num })))
					{
						flag2 = true;
						break;
					}
				}
			}
			catch
			{
			}
			if (flag2 && array2[3] == 0)
			{
				array2[3] = 1;
				array2[2] = now;
				array2[8] = 0;
			}
			else if (flag2 && array2[3] == 1)
			{
				if (value[3] == 0 && array2[8] == 0 && Age(now, array2[2]) >= ClashHoldMs)
				{
					array2[6] = array2[0];
					array2[7] = now;
					array2[8] = 1;
					Say("key " + Name(c) + ": hold " + ClashHoldMs + " ms fires tap prompt " + array2[0]);
				}
			}
			else if (!flag2 && array2[3] == 1)
			{
				array2[3] = 0;
				if (array2[8] == 0 && Age(now, array2[2]) <= TapMaxMs && value[4] == 0)
				{
					Next(c, array, now, "tap");
				}
			}
		}
		else if (!flag)
		{
			array2[3] = 0;
		}
		return array2[0];
	}

	private static string Name(uint group)
	{
		foreach (KeyValuePair<int, uint> item in _ctrlOf)
		{
			if (item.Value == group && _rawCtrl.TryGetValue(item.Key, out var value) && KeyName != null)
			{
				try
				{
					return KeyName(value) + " (0x" + value.ToString("X8") + ")";
				}
				catch
				{
				}
			}
		}
		return "0x" + group.ToString("X8");
	}

	private static void Retext(int p)
	{
		if (MakeVarString == null || _cycler.Contains(p) || !_text.TryGetValue(p, out var value))
		{
			return;
		}
		string text = value + Badge(p);
		if (_textShown.TryGetValue(p, out var value2) && value2 == text)
		{
			return;
		}
		if (value2 == null && text == value)
		{
			_textShown[p] = text;
			return;
		}
		_textShown[p] = text;
		try
		{
			Function.Call(6759949783219178967uL, p, new InputArgument(MakeVarString(text)));
		}
		catch
		{
		}
	}

	public static void LoadIni(string path, string mod, int defaultPriority, Action<string> log, Func<string, ulong> varString, Func<uint, string> keyName)
	{
		KeyName = keyName;
		Mod = mod;
		Priority = defaultPriority;
		Log = log;
		MakeVarString = varString;
		try
		{
			if (!File.Exists(path))
			{
				return;
			}
			bool flag = false;
			string[] array = File.ReadAllLines(path);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				int num = text.IndexOf(';');
				if (num >= 0)
				{
					text = text.Substring(0, num).Trim();
				}
				if (text.Length == 0)
				{
					continue;
				}
				if (text.StartsWith("["))
				{
					flag = string.Equals(text, "[KeyRef]", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					int num2 = text.IndexOf('=');
					if (num2 > 0)
					{
						string text2 = text.Substring(0, num2).Trim().ToLowerInvariant();
						string text3 = text.Substring(num2 + 1).Trim();
						int result;
						bool flag2 = int.TryParse(text3, out result);
						if (text2 == "enabled")
						{
							Enabled = !text3.Equals("false", StringComparison.OrdinalIgnoreCase) && !(text3 == "0");
						}
						else if (text2 == "legacytext")
						{
							LegacyText = text3.Equals("true", StringComparison.OrdinalIgnoreCase) || text3 == "1";
						}
						else if (flag2 && text2 == "priority")
						{
							Priority = result;
						}
						else if (flag2 && text2 == "stalems")
						{
							StaleMs = Math.Max(50, result);
						}
						else if (flag2 && text2 == "switchcooldownms")
						{
							SwitchCooldownMs = Math.Max(0, result);
						}
						else if (flag2 && text2 == "tapmaxms")
						{
							TapMaxMs = Math.Max(50, result);
						}
						else if (flag2 && text2 == "clashholdms")
						{
							ClashHoldMs = Math.Max(TapMaxMs + 50, result);
						}
						else if (flag2 && text2 == "preemptafterms")
						{
							PreemptAfterMs = Math.Max(0, result);
						}
					}
				}
			}
		}
		catch
		{
		}
		Say("katkeys 1.0 (hub P1) on: priority=" + Priority + " stale=" + StaleMs + " cooldown=" + SwitchCooldownMs + " tap<=" + TapMaxMs + " clashHold=" + ClashHoldMs + " enabled=" + Enabled + " legacyText=" + LegacyText);
	}

	public static void MarkInUse(uint ctrl)
	{
		if (ctrl == 0)
		{
			return;
		}
		try
		{
			Dictionary<uint, int> dictionary;
			lock (typeof(AppDomain))
			{
				dictionary = AppDomain.CurrentDomain.GetData("KATHETO.PromptCtrls.v1") as Dictionary<uint, int>;
				if (dictionary == null)
				{
					dictionary = new Dictionary<uint, int>();
					AppDomain.CurrentDomain.SetData("KATHETO.PromptCtrls.v1", dictionary);
				}
			}
			lock (dictionary)
			{
				dictionary[ctrl] = Environment.TickCount;
			}
		}
		catch
		{
		}
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vk);

	public static bool RawDown(int vk)
	{
		if (vk <= 0)
		{
			return false;
		}
		try
		{
			return (GetAsyncKeyState(vk) & 0x8000) != 0;
		}
		catch
		{
			return false;
		}
	}
}
