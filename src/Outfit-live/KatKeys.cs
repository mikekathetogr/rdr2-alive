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
		string j = null;
		try
		{
			if (KeyName != null)
			{
				j = KeyName(ctrl);
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(j) || j == "Key" || j.StartsWith(":"))
		{
			return ctrl;
		}
		uint h = 2166136261u;
		string t = "key:" + j.ToUpperInvariant();
		for (int i = 0; i < t.Length; i++)
		{
			h ^= t[i];
			h *= 16777619;
		}
		return h | 0x80000000u;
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
				Dictionary<uint, object[]> d = AppDomain.CurrentDomain.GetData("KATHETO.KeyRef.v1") as Dictionary<uint, object[]>;
				if (d == null)
				{
					d = new Dictionary<uint, object[]>();
					AppDomain.CurrentDomain.SetData("KATHETO.KeyRef.v1", d);
					AppDomain.CurrentDomain.SetData("KATHETO.KeyRef.v1.Rev", 1);
				}
				object r = AppDomain.CurrentDomain.GetData("KATHETO.KeyRef.v1.Rev");
				if (r is int && (int)r != 1)
				{
					Enabled = false;
					if (!_revLogged)
					{
						_revLogged = true;
						Say("key referee OFF: table rev " + r?.ToString() + " != mine " + 1 + " (mixed mod builds)");
					}
				}
				_table = d;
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
		int d = now - then;
		if (d >= 0)
		{
			return d;
		}
		return int.MaxValue;
	}

	private static object[] Slot(uint ctrl)
	{
		Dictionary<uint, object[]> t = Table();
		if (!t.TryGetValue(ctrl, out var s))
		{
			s = (t[ctrl] = new object[3]
			{
				new Dictionary<int, int[]>(),
				new int[10],
				new Dictionary<int, string>()
			});
		}
		return s;
	}

	public static void OnControl(int p, uint ctrl)
	{
		if (p != 0)
		{
			uint g = ((ctrl != 0) ? Group(ctrl) : 0u);
			if (_ctrlOf.TryGetValue(p, out var old) && old != g)
			{
				Drop(p, old);
			}
			_ctrlOf[p] = g;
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
		if (_ctrlOf.TryGetValue(p, out var c))
		{
			Drop(p, c);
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
			if (_ctrlOf.TryGetValue(p, out var c2))
			{
				Drop(p, c2);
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
		if (!_ctrlOf.TryGetValue(p, out var c) || c == 0)
		{
			_applied[p] = true;
			return true;
		}
		int now = Gt();
		Claim(p, c, now);
		bool vis = Eval(c, now) == p;
		_applied[p] = vis;
		return vis;
	}

	public static bool MayFire(int p)
	{
		if (!Enabled || p == 0)
		{
			return true;
		}
		if (!_ctrlOf.TryGetValue(p, out var c) || c == 0)
		{
			return true;
		}
		bool a;
		return !_applied.TryGetValue(p, out a) || a;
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
		if (!_ctrlOf.TryGetValue(p, out var c) || c == 0)
		{
			return native;
		}
		if (!Table().TryGetValue(c, out var s))
		{
			if (native)
			{
				return MayFire(p);
			}
			return false;
		}
		int[] st = (int[])s[1];
		if (st[5] == 0)
		{
			if (native)
			{
				return MayFire(p);
			}
			return false;
		}
		int now = Gt();
		if (st[6] == p && Age(now, st[7]) <= StaleMs && (!_firedSeen.TryGetValue(p, out var seen) || seen != st[7]))
		{
			_firedSeen[p] = st[7];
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
		if (!_ctrlOf.TryGetValue(p, out var c) || c == 0)
		{
			return false;
		}
		if (!Table().TryGetValue(c, out var s))
		{
			return false;
		}
		int[] st = (int[])s[1];
		if (st[5] == 0 || st[0] != p)
		{
			return false;
		}
		int now = Gt();
		Next(c, s, now, "tap after last option");
		return st[0] != p;
	}

	public static bool InClash(int p)
	{
		if (!Enabled || p == 0 || !_ctrlOf.TryGetValue(p, out var c))
		{
			return false;
		}
		if (!Table().TryGetValue(c, out var s))
		{
			return false;
		}
		return ((int[])s[1])[5] != 0;
	}

	public static string Badge(int p)
	{
		if (!Enabled || !_ctrlOf.TryGetValue(p, out var c))
		{
			return "";
		}
		if (!Table().TryGetValue(c, out var s))
		{
			return "";
		}
		if (((int[])s[1])[5] == 0)
		{
			return "";
		}
		Ordered(s);
		int i = _order.IndexOf(p);
		if (i >= 0)
		{
			return "  (" + (i + 1) + "/" + _order.Count + ")";
		}
		return "";
	}

	public static void Tick()
	{
		if (!Enabled)
		{
			return;
		}
		int now = Gt();
		if (now == _lastTick)
		{
			return;
		}
		_lastTick = now;
		_tmp.Clear();
		foreach (int p3 in _want)
		{
			_tmp.Add(p3);
		}
		for (int j = 0; j < _tmp.Count; j++)
		{
			int p2 = _tmp[j];
			if (_ctrlOf.TryGetValue(p2, out var c2) && c2 != 0)
			{
				Claim(p2, c2, now);
			}
		}
		for (int i = 0; i < _tmp.Count; i++)
		{
			int p = _tmp[i];
			if (!_ctrlOf.TryGetValue(p, out var c) || c == 0)
			{
				continue;
			}
			bool vis = Eval(c, now) == p;
			if (!_applied.TryGetValue(p, out var was) || was != vis)
			{
				_applied[p] = vis;
				try
				{
					Function.Call(8151896636996482542uL, p, vis);
				}
				catch
				{
				}
			}
			if (vis)
			{
				Retext(p);
			}
		}
	}

	private static void Claim(int p, uint c, int now)
	{
		object[] s = Slot(c);
		Dictionary<int, int[]> cl = (Dictionary<int, int[]>)s[0];
		if (!cl.TryGetValue(p, out var a))
		{
			_hold.TryGetValue(p, out var h);
			_rawCtrl.TryGetValue(p, out var rc);
			a = new int[6]
			{
				Priority,
				now,
				now,
				h ? 1 : 0,
				_cycler.Contains(p) ? 1 : 0,
				(int)rc
			};
			cl[p] = a;
			((Dictionary<int, string>)s[2])[p] = Mod;
		}
		else
		{
			a[1] = now;
			a[4] = (_cycler.Contains(p) ? 1 : 0);
			if (_hold.TryGetValue(p, out var h2))
			{
				a[3] = (h2 ? 1 : 0);
			}
		}
	}

	private static void Drop(int p, uint c)
	{
		if (Table().TryGetValue(c, out var s))
		{
			((Dictionary<int, int[]>)s[0]).Remove(p);
			((Dictionary<int, string>)s[2]).Remove(p);
		}
	}

	private static void Ordered(object[] s)
	{
		Dictionary<int, int[]> cl = (Dictionary<int, int[]>)s[0];
		_order.Clear();
		foreach (KeyValuePair<int, int[]> kv in cl)
		{
			_order.Add(kv.Key);
		}
		for (int i = 1; i < _order.Count; i++)
		{
			int k = _order[i];
			int j = i - 1;
			while (j >= 0 && Before(cl[k], k, cl[_order[j]], _order[j]))
			{
				_order[j + 1] = _order[j];
				j--;
			}
			_order[j + 1] = k;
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
		int[] st = (int[])s[1];
		Ordered(s);
		if (_order.Count >= 2)
		{
			int i = _order.IndexOf(st[0]);
			int k = _order[(i + 1) % _order.Count];
			if (k != st[0])
			{
				st[0] = k;
				st[1] = now;
				((Dictionary<int, string>)s[2]).TryGetValue(k, out var j);
				Say("key " + Name(c) + ": " + why + " -> " + (j ?? "?") + " prompt " + k + " (" + (_order.IndexOf(k) + 1) + "/" + _order.Count + ")");
			}
		}
	}

	private static int Eval(uint c, int now)
	{
		object[] s = Slot(c);
		Dictionary<int, int[]> cl = (Dictionary<int, int[]>)s[0];
		int[] st = (int[])s[1];
		_tmpGone.Clear();
		foreach (KeyValuePair<int, int[]> kv2 in cl)
		{
			if (Age(now, kv2.Value[1]) > StaleMs)
			{
				_tmpGone.Add(kv2.Key);
			}
		}
		for (int i = 0; i < _tmpGone.Count; i++)
		{
			cl.Remove(_tmpGone[i]);
			((Dictionary<int, string>)s[2]).Remove(_tmpGone[i]);
		}
		int count = cl.Count;
		if (count == 0)
		{
			st[0] = 0;
			st[5] = 0;
			st[3] = 0;
			st[9] = 0;
			return 0;
		}
		bool clash = count >= 2;
		if (clash && st[5] == 0)
		{
			Ordered(s);
			Say("key " + Name(c) + ": " + count + " prompts want it - one shows, tap = next, hold = do it");
		}
		st[5] = (clash ? 1 : 0);
		st[9] = count;
		if (st[0] == 0 || !cl.TryGetValue(st[0], out var sel))
		{
			Ordered(s);
			st[0] = _order[0];
			st[1] = now;
			sel = cl[st[0]];
		}
		else if (clash && Age(now, st[1]) >= SwitchCooldownMs)
		{
			foreach (KeyValuePair<int, int[]> kv in cl)
			{
				if (kv.Value[0] > sel[0] && kv.Value[2] - st[1] > 0 && Age(now, kv.Value[2]) >= PreemptAfterMs)
				{
					st[0] = kv.Key;
					st[1] = now;
					sel = kv.Value;
					((Dictionary<int, string>)s[2]).TryGetValue(kv.Key, out var j);
					Say("key " + Name(c) + ": " + (j ?? "?") + " (priority " + kv.Value[0] + ") takes it");
					break;
				}
			}
		}
		if (clash && st[4] != now)
		{
			st[4] = now;
			bool pressed = false;
			try
			{
				foreach (KeyValuePair<int, int[]> item in cl)
				{
					uint rc = (uint)item.Value[5];
					if (rc != 0 && (Function.Call<bool>(17555624867233159754uL, new InputArgument[2] { 0, rc }) || Function.Call<bool>(16309926292945926941uL, new InputArgument[2] { 0, rc })))
					{
						pressed = true;
						break;
					}
				}
			}
			catch
			{
			}
			if (pressed && st[3] == 0)
			{
				st[3] = 1;
				st[2] = now;
				st[8] = 0;
			}
			else if (pressed && st[3] == 1)
			{
				if (sel[3] == 0 && st[8] == 0 && Age(now, st[2]) >= ClashHoldMs)
				{
					st[6] = st[0];
					st[7] = now;
					st[8] = 1;
					Say("key " + Name(c) + ": hold " + ClashHoldMs + " ms fires tap prompt " + st[0]);
				}
			}
			else if (!pressed && st[3] == 1)
			{
				st[3] = 0;
				if (st[8] == 0 && Age(now, st[2]) <= TapMaxMs && sel[4] == 0)
				{
					Next(c, s, now, "tap");
				}
			}
		}
		else if (!clash)
		{
			st[3] = 0;
		}
		return st[0];
	}

	private static string Name(uint group)
	{
		foreach (KeyValuePair<int, uint> kv in _ctrlOf)
		{
			if (kv.Value == group && _rawCtrl.TryGetValue(kv.Key, out var rc) && KeyName != null)
			{
				try
				{
					return KeyName(rc) + " (0x" + rc.ToString("X8") + ")";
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
		if (MakeVarString == null || _cycler.Contains(p) || !_text.TryGetValue(p, out var t))
		{
			return;
		}
		string want = t + Badge(p);
		if (_textShown.TryGetValue(p, out var cur) && cur == want)
		{
			return;
		}
		if (cur == null && want == t)
		{
			_textShown[p] = want;
			return;
		}
		_textShown[p] = want;
		try
		{
			Function.Call(6759949783219178967uL, p, new InputArgument(MakeVarString(want)));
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
			bool inSec = false;
			string[] array = File.ReadAllLines(path);
			for (int l = 0; l < array.Length; l++)
			{
				string j = array[l].Trim();
				int sc = j.IndexOf(';');
				if (sc >= 0)
				{
					j = j.Substring(0, sc).Trim();
				}
				if (j.Length == 0)
				{
					continue;
				}
				if (j.StartsWith("["))
				{
					inSec = string.Equals(j, "[KeyRef]", StringComparison.OrdinalIgnoreCase);
				}
				else
				{
					if (!inSec)
					{
						continue;
					}
					int eq = j.IndexOf('=');
					if (eq > 0)
					{
						string i = j.Substring(0, eq).Trim().ToLowerInvariant();
						string v = j.Substring(eq + 1).Trim();
						int k;
						bool ok = int.TryParse(v, out k);
						if (i == "enabled")
						{
							Enabled = !v.Equals("false", StringComparison.OrdinalIgnoreCase) && !(v == "0");
						}
						else if (i == "legacytext")
						{
							LegacyText = v.Equals("true", StringComparison.OrdinalIgnoreCase) || v == "1";
						}
						else if (ok && i == "priority")
						{
							Priority = k;
						}
						else if (ok && i == "stalems")
						{
							StaleMs = Math.Max(50, k);
						}
						else if (ok && i == "switchcooldownms")
						{
							SwitchCooldownMs = Math.Max(0, k);
						}
						else if (ok && i == "tapmaxms")
						{
							TapMaxMs = Math.Max(50, k);
						}
						else if (ok && i == "clashholdms")
						{
							ClashHoldMs = Math.Max(TapMaxMs + 50, k);
						}
						else if (ok && i == "preemptafterms")
						{
							PreemptAfterMs = Math.Max(0, k);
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
			Dictionary<uint, int> d;
			lock (typeof(AppDomain))
			{
				d = AppDomain.CurrentDomain.GetData("KATHETO.PromptCtrls.v1") as Dictionary<uint, int>;
				if (d == null)
				{
					d = new Dictionary<uint, int>();
					AppDomain.CurrentDomain.SetData("KATHETO.PromptCtrls.v1", d);
				}
			}
			lock (d)
			{
				d[ctrl] = Environment.TickCount;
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
