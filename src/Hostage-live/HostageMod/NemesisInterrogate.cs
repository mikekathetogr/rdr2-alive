using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RDR2.Math;
using RDR2.Native;

namespace HostageMod;

internal static class NemesisInterrogate
{
	private struct KEYBDINPUT
	{
		public ushort wVk;

		public ushort wScan;

		public uint dwFlags;

		public uint time;

		public IntPtr dwExtraInfo;
	}

	private struct MOUSEINPUT
	{
		public int dx;

		public int dy;

		public uint mouseData;

		public uint dwFlags;

		public uint time;

		public IntPtr dwExtraInfo;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct InputUnion
	{
		[FieldOffset(0)]
		public MOUSEINPUT mi;

		[FieldOffset(0)]
		public KEYBDINPUT ki;
	}

	private struct INPUT
	{
		public uint type;

		public InputUnion u;
	}

	private const uint INPUT_KEYBOARD = 1u;

	private const uint KEYEVENTF_KEYUP = 2u;

	private const uint KEYEVENTF_SCANCODE = 8u;

	private const uint NemOwnCtrlFoot = 1980406895u;

	private const uint NemOwnCtrlMount = 1662638961u;

	private static bool _probed;

	private static bool _present;

	private static Keys _key = Keys.I;

	private static Keys _mods = Keys.None;

	private static string _status = "not checked";

	private static int _ownSeenAt = int.MinValue;

	private static int _pPed;

	private static int _pStart;

	private static int _pTries;

	private static string _pLast;

	private static int _openedPed;

	public static string Status => _status;

	public static bool Pending => _pPed != 0;

	public static int LastPed { get; private set; }

	public static int OpenedAt { get; private set; }

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint uCode, uint uMapType);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

	public static bool Present(Config cfg)
	{
		if (!_probed)
		{
			_probed = true;
			try
			{
				string dir = Path.GetDirectoryName(cfg.Path ?? "") ?? "";
				string dll = Path.Combine(dir, "NemesisMod.dll");
				_present = File.Exists(dll);
				string keyText = cfg.NemesisInterrogateKey;
				if (string.IsNullOrWhiteSpace(keyText))
				{
					keyText = ReadIniKey(Path.Combine(dir, "NemesisMod.ini"), "Keys", "Interrogate") ?? "I";
				}
				ParseKey(keyText);
				_status = (_present ? "enRAGE found" : ("enRAGE not found (" + dll + ")")) + ", key " + ((_mods != 0) ? (_mods.ToString() + "+") : "") + _key;
			}
			catch (Exception ex)
			{
				_present = false;
				_status = "probe failed: " + ex.Message;
			}
			Log.Info("interrogate circle: " + _status);
		}
		return _present;
	}

	private static string ReadIniKey(string path, string section, string key)
	{
		if (!File.Exists(path))
		{
			return null;
		}
		string cur = null;
		using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
		{
			using StreamReader r = new StreamReader(fs);
			string line;
			while ((line = r.ReadLine()) != null)
			{
				string t = line.Trim();
				if (t.StartsWith("[") && t.EndsWith("]"))
				{
					cur = t.Substring(1, t.Length - 2).Trim();
				}
				else if (!t.StartsWith(";") && cur != null && cur.Equals(section, StringComparison.OrdinalIgnoreCase))
				{
					int eq = t.IndexOf('=');
					if (eq > 0 && t.Substring(0, eq).Trim().Equals(key, StringComparison.OrdinalIgnoreCase))
					{
						return t.Substring(eq + 1).Trim();
					}
				}
			}
		}
		return null;
	}

	private static void ParseKey(string text)
	{
		_key = Keys.I;
		_mods = Keys.None;
		string[] array = (text ?? "").Split('+');
		for (int j = 0; j < array.Length; j++)
		{
			string p = array[j].Trim();
			if (p.Length != 0)
			{
				Keys i;
				if (p.Equals("Shift", StringComparison.OrdinalIgnoreCase))
				{
					_mods |= Keys.Shift;
				}
				else if (p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || p.Equals("Control", StringComparison.OrdinalIgnoreCase))
				{
					_mods |= Keys.Control;
				}
				else if (p.Equals("Alt", StringComparison.OrdinalIgnoreCase))
				{
					_mods |= Keys.Alt;
				}
				else if (Enum.TryParse<Keys>(p, ignoreCase: true, out i))
				{
					_key = i;
				}
			}
		}
	}

	public static bool NemesisShowsOwn(int player)
	{
		int now = Environment.TickCount;
		try
		{
			if (N.ControlActionInPrompt(N.IsOnMount(player) ? 1662638961u : 1980406895u))
			{
				if (_ownSeenAt == int.MinValue || now - _ownSeenAt > 1000)
				{
					Log.Dbg("interrogate circle: enRAGE's own Interrogate circle is up, ours hidden");
				}
				_ownSeenAt = now;
				return true;
			}
		}
		catch
		{
		}
		if (_ownSeenAt != int.MinValue)
		{
			return now - _ownSeenAt < 1000;
		}
		return false;
	}

	public unsafe static bool AimedAt(int ped)
	{
		int pid = N.PlayerId();
		if (PLAYER.IS_PLAYER_FREE_AIMING_AT_ENTITY(pid, ped) || PLAYER.IS_PLAYER_TARGETTING_ENTITY(pid, ped, p2: false))
		{
			return true;
		}
		int e = 0;
		if (PLAYER.GET_PLAYER_INTERACTION_TARGET_ENTITY(pid, &e, p2: false, p3: false) && e == ped)
		{
			return true;
		}
		return false;
	}

	public static bool AtMercy(int ped, int player)
	{
		if (!N.IsHogtied(ped) && !N.IsPedInWrithe(ped) && !N.IsRagdoll(ped))
		{
			if (N.IsBeingGrappled(ped))
			{
				return N.Grappler(ped) == player;
			}
			return false;
		}
		return true;
	}

	public static bool WouldAccept(int ped, int player, out string why)
	{
		why = null;
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			why = "gone";
			return false;
		}
		Vector3 a = N.Coords(ped);
		Vector3 b = N.Coords(player);
		float d2 = (float)Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
		if (Math.Abs(a.Z - b.Z) > 6f)
		{
			why = "height";
			return false;
		}
		if (d2 <= 11.5f && AimedAt(ped))
		{
			why = "aimed/locked " + d2.ToString("0.0") + " m";
			return true;
		}
		if (d2 <= 2.6f && AtMercy(ped, player))
		{
			why = "at your mercy " + d2.ToString("0.0") + " m";
			return true;
		}
		why = ((d2 > 2.6f) ? ("not aimed at, " + d2.ToString("0.0") + " m") : "standing, not aimed at");
		return false;
	}

	private static INPUT Key(Keys k, bool up)
	{
		ushort vk = (ushort)k;
		ushort sc = (ushort)MapVirtualKey(vk, 0u);
		INPUT result = default(INPUT);
		result.type = 1u;
		result.u = new InputUnion
		{
			ki = new KEYBDINPUT
			{
				wVk = vk,
				wScan = sc,
				dwFlags = (up ? 2u : 0u)
			}
		};
		return result;
	}

	public static bool BusReady()
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("NemesisMod.v1.Interrogate") is Func<int, string>;
		}
		catch
		{
			return false;
		}
	}

	public static bool Available(Config cfg)
	{
		if (!BusReady())
		{
			return Present(cfg);
		}
		return true;
	}

	public static bool Start(int ped, Config cfg, out string why)
	{
		why = null;
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			why = "gone";
			return false;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Interrogate") is Func<int, string> fn)
			{
				string r = fn(ped);
				if (r == "ok")
				{
					return true;
				}
				why = (string.IsNullOrEmpty(r) ? "no reply" : r);
				return false;
			}
		}
		catch (Exception ex)
		{
			why = ex.Message;
			return false;
		}
		if (!Present(cfg))
		{
			why = Status;
			return false;
		}
		if (!PressKey(out why))
		{
			return false;
		}
		Log.Info("interrogate bus missing; pressed Nemesis key " + _key.ToString() + " for ped=" + ped);
		return true;
	}

	public static bool PressKey(out string why)
	{
		why = null;
		List<INPUT> list = new List<INPUT>();
		Keys[] mods = new Keys[3]
		{
			Keys.ShiftKey,
			Keys.ControlKey,
			Keys.Menu
		};
		Keys[] flags = new Keys[3]
		{
			Keys.Shift,
			Keys.Control,
			Keys.Alt
		};
		for (int j = 0; j < 3; j++)
		{
			if ((_mods & flags[j]) != 0)
			{
				list.Add(Key(mods[j], up: false));
			}
		}
		list.Add(Key(_key, up: false));
		list.Add(Key(_key, up: true));
		for (int i = 2; i >= 0; i--)
		{
			if ((_mods & flags[i]) != 0)
			{
				list.Add(Key(mods[i], up: true));
			}
		}
		INPUT[] arr = list.ToArray();
		uint sent = SendInput((uint)arr.Length, arr, Marshal.SizeOf(typeof(INPUT)));
		if (sent != arr.Length)
		{
			why = "SendInput sent " + sent + "/" + arr.Length + " (err " + Marshal.GetLastWin32Error() + ")";
			return false;
		}
		return true;
	}

	public static bool RecentlyOpened(int ped, int now)
	{
		if (ped != 0 && ped == _openedPed && now - OpenedAt >= 0)
		{
			return now - OpenedAt < 1200;
		}
		return false;
	}

	public static void Begin(int ped, int now, Config cfg)
	{
		_pPed = ped;
		LastPed = ped;
		_pStart = now;
		_pTries = 0;
		_pLast = null;
		Log.Info("interrogate request ped=" + ped + " (bus " + (BusReady() ? "ready" : "missing") + ", retry " + cfg.InterrogateRetryMs + " ms)");
	}

	private static bool Final(string r)
	{
		if (r == null)
		{
			return false;
		}
		switch (r)
		{
		default:
			return r.StartsWith("busy");
		case "gone":
		case "dead":
		case "no-handle":
		case "bad-handle":
		case "mission":
			return true;
		}
	}

	public static int Pump(int now, Config cfg, out string why)
	{
		why = null;
		int ped = _pPed;
		if (ped == 0)
		{
			return 0;
		}
		_pTries++;
		string r;
		if (!N.Exists(ped) || N.IsDead(ped))
		{
			r = "gone";
		}
		else
		{
			r = null;
			try
			{
				if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Interrogate") is Func<int, string> fn)
				{
					r = fn(ped) ?? "no reply";
				}
			}
			catch (Exception ex)
			{
				r = "error:" + ex.Message;
			}
			if (r == null)
			{
				_pPed = 0;
				if (!Present(cfg))
				{
					why = Status;
					return -1;
				}
				if (!PressKey(out why))
				{
					return -1;
				}
				why = "bus missing; pressed Nemesis key " + _key;
				return 1;
			}
		}
		if (r != _pLast || _pTries <= 3)
		{
			Log.Info("interrogate try #" + _pTries + " ped=" + ped + " +" + (now - _pStart) + " ms -> " + r);
		}
		_pLast = r;
		if (r == "ok" || r.StartsWith("ok"))
		{
			_pPed = 0;
			OpenedAt = now;
			_openedPed = ped;
			why = r + ", try " + _pTries;
			return 1;
		}
		if (Final(r) || now - _pStart >= cfg.InterrogateRetryMs || now < _pStart)
		{
			_pPed = 0;
			why = r + " after " + _pTries + " tries";
			return -1;
		}
		return 0;
	}
}
