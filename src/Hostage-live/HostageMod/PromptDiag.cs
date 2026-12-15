using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using KathetoDiag;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;

namespace HostageMod;

internal static class PromptDiag
{
	private sealed class Trk
	{
		public int Ped;

		public int FirstSeen;

		public int LastHot;

		public int DeadAt;

		public bool EverMuted;

		public int MuteRan;

		public int MuteSkipDead;

		public int UnRan;

		public int UnSkip;

		public int LastMuteAt;

		public int LastUnAt;

		public string LastAction = "-";

		public readonly List<string> Frame = new List<string>();
	}

	internal static bool On;

	private const string Cat = "PROMPT";

	private static int _tglKey;

	private static bool _tglCtrl;

	private static bool _tglShift;

	private static bool _tglAlt;

	private static bool _tglWasDown;

	private static bool _tglNotify;

	private static string _tglName = "None";

	private static readonly int[] Types = new int[4] { 3, 4, 7, 43 };

	private static readonly string[] LootCtrls = new string[10] { "INPUT_LOOT", "INPUT_LOOT2", "INPUT_LOOT3", "INPUT_LOOT_ALIVE_COMPONENT", "INPUT_PICKUP", "INPUT_PICKUP_CARRIABLE", "INPUT_PICKUP_CARRIABLE2", "INPUT_INTERACT_LOCKON_ROB", "INPUT_INTERACT_LOCKON_POS", "INPUT_INTERACT_LOCKON_NEG" };

	private static uint[] _lootHashes;

	private static readonly Dictionary<int, Trk> _trk = new Dictionary<int, Trk>();

	private static int _lastSummary;

	private static int _lastHut;

	private static int _lastFree;

	private static int _lastLock;

	private const int WindowMs = 10000;

	private const ulong GET_PLAYER_UI_PROMPT_FOR_PED_IS_ENABLED = 16901752710496303548uL;

	private const ulong GET_PLAYER_UI_PROMPT_IS_DISABLED = 7355777885297383729uL;

	private const ulong UI_PROMPT_IS_CONTROL_ACTION_ACTIVE = 2009046912299164313uL;

	private const ulong UI_PROMPT_GET_GROUP_ID_FOR_TARGET_ENTITY = 13228927032456772840uL;

	private const ulong IS_PED_DEAD_OR_DYING = 3681656254872768568uL;

	private const ulong IS_ENTITY_DEAD = 9032848150478474170uL;

	private const ulong IS_PED_FATALLY_INJURED = 15580560283690424960uL;

	private const ulong GET_ENTITY_HEALTH = 9382835891496796407uL;

	private const ulong DOES_ENTITY_EXIST = 15288549665617679991uL;

	private const ulong IS_ENTITY_A_PED = 14952362603758374565uL;

	private const ulong GET_GAME_TIMER = 5721797954723116647uL;

	private const ulong GET_PLAYER_TARGET_ENTITY = 12566799832201078384uL;

	private const ulong GET_ENTITY_PLAYER_IS_FREE_AIMING_AT = 11998007294941138605uL;

	private const ulong IS_ENTITY_FULLY_LOOTED = 10224330696565479254uL;

	private const ulong GET_CARRIABLE_ENTITY_STATE = 7030473103003024859uL;

	private const ulong GET_IS_CARRIABLE_ENTITY = 923210621641150358uL;

	private const ulong FIND_ENTITY_LOOTING_PED = 17234605998734855944uL;

	private static int _mainTid = -1;

	private static int _lastG;

	private static uint _myPid;

	private static bool Active
	{
		get
		{
			if (On)
			{
				return DiagLog.Enabled;
			}
			return false;
		}
	}

	internal static void Init(string dir, bool startOn, Keys toggle, bool notify, int maxMb, int files)
	{
		try
		{
			On = true;
			_tglNotify = notify;
			_tglKey = (int)(toggle & Keys.KeyCode);
			_tglCtrl = (toggle & Keys.Control) != 0;
			_tglShift = (toggle & Keys.Shift) != 0;
			_tglAlt = (toggle & Keys.Alt) != 0;
			object tglName;
			if (_tglKey != 0)
			{
				string obj = (_tglCtrl ? "Ctrl+" : "");
				string obj2 = (_tglShift ? "Shift+" : "");
				string obj3 = (_tglAlt ? "Alt+" : "");
				Keys tglKey = (Keys)_tglKey;
				tglName = obj + obj2 + obj3 + tglKey;
			}
			else
			{
				tglName = "None";
			}
			_tglName = (string)tglName;
			DiagLog.Configure(dir, "HostageDiag", "Hostage", startOn, (long)Math.Max(1, maxMb) * 1024L * 1024, files);
			_lootHashes = new uint[LootCtrls.Length];
			for (int i = 0; i < LootCtrls.Length; i++)
			{
				_lootHashes[i] = PromptControls.Joaat(LootCtrls[i]);
			}
			Header("START");
		}
		catch
		{
		}
	}

	private static void Header(string why)
	{
		DiagLog.Write("PROMPT", 0, "HDR", "why", why, "build", "0.6.50.2-diag", "file", DiagLog.FilePath, "rotation", DiagLog.Files + "x" + DiagLog.MaxBytes / 1048576 + "MB", "toggle", _tglName, "note", "TEMPORARY logging only. format: <time> g=<GET_GAME_TIMER> [Mod/CATEGORY] ped= ev= key=value...");
		DiagLog.Write("PROMPT", 0, "HDR", "events", "CALL=modify/unmute call, EVT=event, FRAME=per-frame ped, PLAYER=per-frame player, SUM=1 s summary, HDR=header, LOG=Hostage.log tee");
		DiagLog.Write("PROMPT", 0, "HDR", "gameReads", "enT=_GET_PLAYER_UI_PROMPT_FOR_PED_IS_ENABLED(player,ped,T,mode) m0/m1/m2 (1=enabled); pdisT=_GET_PLAYER_UI_PROMPT_IS_DISABLED(player,T,mode) m0/m1/m2 (1=disabled); ctl=UI_PROMPT_IS_CONTROL_ACTION_ACTIVE per control (ctlOrder); grp=_UI_PROMPT_GET_GROUP_ID_FOR_TARGET_ENTITY; dod=IS_PED_DEAD_OR_DYING ed=IS_ENTITY_DEAD fi=IS_PED_FATALLY_INJURED hp=GET_ENTITY_HEALTH; fl=_IS_ENTITY_FULLY_LOOTED cs=GET_CARRIABLE_ENTITY_STATE ic=GET_IS_CARRIABLE_ENTITY lp=_FIND_ENTITY_LOOTING_PED");
		DiagLog.Write("PROMPT", 0, "HDR", "ownTracking", "calls Mran Mskip Uran Uskip ever last role rp* pressed* hut cur (Hostage fields, not game values). Types 3=PP_GREET 4=PP_INSULT 7=PP_ROB 43=PP_ILO_MELEE; Hostage uses mode 1 (PP_MODE_HIDE), last arg 1=mute 0=un-mute");
		string c = "";
		for (int i = 0; i < LootCtrls.Length; i++)
		{
			c = c + ((i == 0) ? "" : ",") + i + ":" + LootCtrls[i];
		}
		DiagLog.Write("PROMPT", 0, "HDR", "ctlOrder", c);
	}

	private static int GameNow()
	{
		try
		{
			if (Thread.CurrentThread.ManagedThreadId != _mainTid)
			{
				return _lastG;
			}
			_lastG = Function.Call<int>(5721797954723116647uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		return _lastG;
	}

	private static Trk Get(int ped, int now)
	{
		if (!_trk.TryGetValue(ped, out var t))
		{
			t = new Trk
			{
				Ped = ped,
				FirstSeen = now,
				LastHot = now
			};
			_trk[ped] = t;
			DiagLog.Write("PROMPT", ped, "TRACK", "first", "seen");
		}
		return t;
	}

	private static int B(bool b)
	{
		return b ? 1 : 0;
	}

	private static bool Exists(int e)
	{
		try
		{
			return e != 0 && Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { e });
		}
		catch
		{
			return false;
		}
	}

	private static string Bool(Func<bool> f)
	{
		try
		{
			return f() ? "1" : "0";
		}
		catch
		{
			return "x";
		}
	}

	private static string PedEn(int player, int ped, int type)
	{
		if (!Exists(ped))
		{
			return "nx";
		}
		return Bool(() => Function.Call<bool>(16901752710496303548uL, new InputArgument[4] { player, ped, type, 0 })) + "/" + Bool(() => Function.Call<bool>(16901752710496303548uL, new InputArgument[4] { player, ped, type, 1 })) + "/" + Bool(() => Function.Call<bool>(16901752710496303548uL, new InputArgument[4] { player, ped, type, 2 }));
	}

	private static string PlayerDis(int player, int type)
	{
		return Bool(() => Function.Call<bool>(7355777885297383729uL, new InputArgument[3] { player, type, 0 })) + "/" + Bool(() => Function.Call<bool>(7355777885297383729uL, new InputArgument[3] { player, type, 1 })) + "/" + Bool(() => Function.Call<bool>(7355777885297383729uL, new InputArgument[3] { player, type, 2 }));
	}

	private static string Ctls()
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < _lootHashes.Length; i++)
		{
			uint h = _lootHashes[i];
			sb.Append(Bool(() => Function.Call<bool>(2009046912299164313uL, new InputArgument[1] { h })));
		}
		return sb.ToString();
	}

	private static string Life(int ped)
	{
		if (!Exists(ped))
		{
			return "ex=0";
		}
		return "ex=1 dod=" + Bool(() => Function.Call<bool>(3681656254872768568uL, new InputArgument[2] { ped, true })) + " ed=" + Bool(() => Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { ped })) + " fi=" + Bool(() => Function.Call<bool>(15580560283690424960uL, new InputArgument[1] { ped })) + " hp=" + SafeInt(() => Function.Call<int>(9382835891496796407uL, new InputArgument[1] { ped }));
	}

	private static string Loot(int ped)
	{
		if (!Exists(ped))
		{
			return "";
		}
		return "fl=" + Bool(() => Function.Call<bool>(10224330696565479254uL, new InputArgument[1] { ped })) + " cs=" + SafeInt(() => Function.Call<int>(7030473103003024859uL, new InputArgument[1] { ped })) + " ic=" + Bool(() => Function.Call<bool>(923210621641150358uL, new InputArgument[1] { ped })) + " lp=" + SafeInt(() => Function.Call<int>(17234605998734855944uL, new InputArgument[1] { ped }));
	}

	private static string SafeInt(Func<int> f)
	{
		try
		{
			return f().ToString();
		}
		catch
		{
			return "x";
		}
	}

	private unsafe static int OutEnt(ulong hash, int player)
	{
		try
		{
			int e = 0;
			return Function.Call<bool>(hash, new InputArgument[2]
			{
				player,
				new InputArgument((ulong)(long)(IntPtr)(&e))
			}) ? e : 0;
		}
		catch
		{
			return 0;
		}
	}

	internal static void OnMute(int ped, int type, bool mute, bool ran)
	{
		if (!On)
		{
			return;
		}
		try
		{
			int now = GameNow();
			int player = N.PlayerId();
			Trk t = Get(ped, now);
			t.LastHot = now;
			bool act = Active;
			string after = ((ran && act) ? PedEn(player, ped, type) : "-");
			if (ran)
			{
				if (mute)
				{
					t.EverMuted = true;
					t.MuteRan++;
					t.LastMuteAt = now;
				}
				else
				{
					t.UnRan++;
					t.LastUnAt = now;
				}
			}
			else
			{
				t.MuteSkipDead++;
			}
			t.LastAction = (mute ? "M" : "U(via Modify)") + type + (ran ? "ran" : "SKIP-dead") + "@" + now;
			if (act)
			{
				t.Frame.Add((mute ? "M" : "Um") + type + (ran ? ":ran" : ":SKIPdead"));
			}
			if (act)
			{
				DiagLog.WriteFields("PROMPT", ped, "CALL", "call=MODIFY native=0xA3DB37EDF9A74635 player=" + player + " type=" + type + " mode=1 last=" + (mute ? 1 : 0) + " ran=" + B(ran) + (ran ? "" : " skip=phase8e_DeadNpc_guard") + " afterEn" + type + "=" + after + " " + Life(ped));
			}
		}
		catch
		{
		}
	}

	internal static void OnUnmute(int ped, int type, bool ran)
	{
		if (!On)
		{
			return;
		}
		try
		{
			int now = GameNow();
			int player = N.PlayerId();
			Trk t = Get(ped, now);
			t.LastHot = now;
			bool act = Active;
			string after = ((ran && act) ? PedEn(player, ped, type) : "-");
			if (ran)
			{
				t.UnRan++;
				t.LastUnAt = now;
			}
			else
			{
				t.UnSkip++;
			}
			t.LastAction = "U" + type + (ran ? "ran" : "SKIP-noexist") + "@" + now;
			if (act)
			{
				t.Frame.Add("U" + type + (ran ? ":ran" : ":SKIPnoexist"));
			}
			if (act)
			{
				DiagLog.WriteFields("PROMPT", ped, "CALL", "call=UNMUTE native=0xA3DB37EDF9A74635 player=" + player + " type=" + type + " mode=1 last=0 ran=" + B(ran) + (ran ? "" : " skip=ped0_or_not_existing") + " afterEn" + type + "=" + after + " " + Life(ped));
			}
		}
		catch
		{
		}
	}

	internal static void Event(string ev, int ped, params object[] kv)
	{
		if (!Active)
		{
			return;
		}
		try
		{
			DiagLog.Write("PROMPT", ped, ev, kv);
		}
		catch
		{
		}
	}

	internal static void Tee(string level, string m)
	{
		if (!Active || m == null)
		{
			return;
		}
		try
		{
			if (m.IndexOf("rdrfr", StringComparison.OrdinalIgnoreCase) >= 0 || m.StartsWith("holdup", StringComparison.OrdinalIgnoreCase) || m.IndexOf("surrender", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("hands up", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("hands-up", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				DiagLog.Write("PROMPT", 0, "LOG", "level", level.Trim(), "msg", m);
			}
		}
		catch
		{
		}
	}

	internal static void Frame(HostageScript s)
	{
		if (!On)
		{
			return;
		}
		try
		{
			_mainTid = Thread.CurrentThread.ManagedThreadId;
			int now = (DiagLog.GameTime = GameNow());
			ToggleKeyPoll(now);
			if (!DiagLog.Enabled)
			{
				return;
			}
			int player = N.PlayerId();
			PromptControls pc = PromptControls.Current;
			HoldUp hu = s?.HoldUpMgr;
			int hut = 0;
			int cur = 0;
			try
			{
				if (hu != null)
				{
					hut = hu.HandsUpTarget;
					cur = hu.CurrentTarget;
				}
			}
			catch
			{
			}
			int free = OutEnt(11998007294941138605uL, player);
			int lockE = OutEnt(12566799832201078384uL, player);
			bool freePed = false;
			bool lockPed = false;
			try
			{
				freePed = free != 0 && Function.Call<bool>(14952362603758374565uL, new InputArgument[1] { free });
			}
			catch
			{
			}
			try
			{
				lockPed = lockE != 0 && Function.Call<bool>(14952362603758374565uL, new InputArgument[1] { lockE });
			}
			catch
			{
			}
			int pped = 0;
			try
			{
				pped = N.PlayerPed();
			}
			catch
			{
			}
			if (freePed && free == pped)
			{
				freePed = false;
			}
			if (lockPed && lockE == pped)
			{
				lockPed = false;
			}
			int rp = 0;
			int rpPed = 0;
			int rpMuted = 0;
			int rpGroup = 0;
			int shownAt = 0;
			bool saw = false;
			if (pc != null)
			{
				try
				{
					rp = pc.DiagRp;
					rpPed = pc.DiagRpPed;
					rpMuted = pc.DiagRpMuted;
					rpGroup = pc.DiagRpGroup;
					shownAt = pc.DiagRpShownAt;
					saw = pc.DiagRpSawRelease;
				}
				catch
				{
				}
			}
			int pressed = PromptControls.RdrfrPressedPed;
			int pressedAt = PromptControls.RdrfrPressedAt;
			if (hut != _lastHut || (freePed ? free : 0) != _lastFree || (lockPed ? lockE : 0) != _lastLock)
			{
				DiagLog.Write("PROMPT", (hut != 0) ? hut : (freePed ? free : (lockPed ? lockE : 0)), "AIM_CHANGE", "hutFrom", _lastHut, "hut", hut, "freeAimFrom", _lastFree, "freeAim", freePed ? free : 0, "lockOnFrom", _lastLock, "lockOn", lockPed ? lockE : 0);
				_lastHut = hut;
				_lastFree = (freePed ? free : 0);
				_lastLock = (lockPed ? lockE : 0);
			}
			int[] array = new int[7]
			{
				hut,
				cur,
				freePed ? free : 0,
				lockPed ? lockE : 0,
				rpPed,
				rpMuted,
				pressed
			};
			foreach (int p in array)
			{
				if (p != 0 && p != pped)
				{
					Get(p, now).LastHot = now;
				}
			}
			bool anyWindow = false;
			List<int> drop = new List<int>();
			foreach (Trk t in _trk.Values)
			{
				bool ex = Exists(t.Ped);
				bool dead = false;
				if (ex)
				{
					try
					{
						dead = Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { t.Ped }) || Function.Call<bool>(3681656254872768568uL, new InputArgument[2] { t.Ped, true });
					}
					catch
					{
					}
				}
				if (dead && t.DeadAt == 0)
				{
					t.DeadAt = now;
					DiagLog.WriteFields("PROMPT", t.Ped, "DEATH", "everMuted=" + B(t.EverMuted) + " M=" + t.MuteRan + " U=" + t.UnRan + " rpMuted=" + rpMuted + " " + Life(t.Ped));
				}
				if (now - t.LastHot > 10000 && (t.DeadAt == 0 || now - t.DeadAt > 10000) && t.Frame.Count <= 0)
				{
					if (!t.EverMuted && !ex)
					{
						drop.Add(t.Ped);
					}
					continue;
				}
				anyWindow = true;
				StringBuilder sb = new StringBuilder();
				sb.Append(Life(t.Ped));
				sb.Append(" calls=[").Append(string.Join(",", t.Frame)).Append(']');
				array = Types;
				foreach (int ty2 in array)
				{
					sb.Append(" en").Append(ty2).Append('=')
						.Append(PedEn(player, t.Ped, ty2));
				}
				sb.Append(" grp=").Append(ex ? SafeInt(() => Function.Call<int>(13228927032456772840uL, new InputArgument[1] { t.Ped })) : "nx");
				sb.Append(" role=").Append((t.Ped != hut && t.Ped != cur && (!freePed || t.Ped != free) && (!lockPed || t.Ped != lockE) && t.Ped != rpPed && t.Ped != rpMuted && t.Ped != pressed) ? "-" : "").Append((t.Ped == hut) ? "H" : "")
					.Append((t.Ped == cur) ? "C" : "")
					.Append((freePed && t.Ped == free) ? "A" : "")
					.Append((lockPed && t.Ped == lockE) ? "L" : "")
					.Append((t.Ped == rpPed) ? "P" : "")
					.Append((t.Ped == rpMuted) ? "M" : "")
					.Append((t.Ped == pressed) ? "X" : "");
				sb.Append(" sur=").Append((hu != null) ? Bool(() => hu.DiagIsSur(t.Ped)) : "x");
				sb.Append(" ever=").Append(B(t.EverMuted)).Append(" Mran=")
					.Append(t.MuteRan)
					.Append(" Mskip=")
					.Append(t.MuteSkipDead)
					.Append(" Uran=")
					.Append(t.UnRan)
					.Append(" Uskip=")
					.Append(t.UnSkip);
				sb.Append(" last=").Append(t.LastAction);
				if (t.DeadAt != 0)
				{
					sb.Append(" deadFor=").Append(now - t.DeadAt).Append(' ')
						.Append(Loot(t.Ped));
				}
				DiagLog.WriteFields("PROMPT", t.Ped, "FRAME", sb.ToString());
				t.Frame.Clear();
			}
			foreach (int d in drop)
			{
				_trk.Remove(d);
			}
			if (anyWindow)
			{
				StringBuilder pb = new StringBuilder();
				pb.Append("hut=").Append(hut).Append(" cur=")
					.Append(cur)
					.Append(" freeAim=")
					.Append(freePed ? free : 0)
					.Append(" lockOn=")
					.Append(lockPed ? lockE : 0);
				pb.Append(" rp=").Append(rp).Append(" rpPed=")
					.Append(rpPed)
					.Append(" rpMuted=")
					.Append(rpMuted)
					.Append(" rpGroup=")
					.Append(rpGroup)
					.Append(" shownAt=")
					.Append(shownAt)
					.Append(" sawRel=")
					.Append(B(saw))
					.Append(" pressedPed=")
					.Append(pressed)
					.Append(" pressedAt=")
					.Append(pressedAt)
					.Append(" activeAt=")
					.Append(PromptControls.RdrfrActiveAt);
				pb.Append(" ").Append((hu != null) ? SafeStr(() => hu.DiagCur()) : "hu=null").Append(" lastAimed=")
					.Append((hu != null) ? SafeInt(() => hu.DiagLastAimed) : "x")
					.Append(" surN=")
					.Append((hu != null) ? SafeInt(() => hu.DiagSurCount) : "x");
				array = Types;
				foreach (int ty in array)
				{
					pb.Append(" pdis").Append(ty).Append('=')
						.Append(PlayerDis(player, ty));
				}
				pb.Append(" ctl=").Append(Ctls()).Append(" deadSkips=")
					.Append(N.DeadSkips);
				DiagLog.WriteFields("PROMPT", 0, "PLAYER", pb.ToString());
			}
			if (now - _lastSummary >= 1000 || now < _lastSummary)
			{
				_lastSummary = now;
				Summary(player, pped);
			}
		}
		catch
		{
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vk);

	private static bool Down(int vk)
	{
		try
		{
			return (GetAsyncKeyState(vk) & 0x8000) != 0;
		}
		catch
		{
			return false;
		}
	}

	private static bool GameFocused()
	{
		try
		{
			if (_myPid == 0)
			{
				_myPid = (uint)Process.GetCurrentProcess().Id;
			}
			GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
			return pid == _myPid;
		}
		catch
		{
			return false;
		}
	}

	private static void ToggleKeyPoll(int now)
	{
		if (_tglKey == 0)
		{
			return;
		}
		bool down = Down(_tglKey) && (!_tglCtrl || Down(17)) && (!_tglShift || Down(16)) && (!_tglAlt || Down(18)) && GameFocused();
		if (down && !_tglWasDown)
		{
			bool on = !DiagLog.Enabled;
			if (on)
			{
				DiagLog.Enabled = true;
				Header("TOGGLE_ON");
				DiagLog.Write("PROMPT", 0, "LOGGING_ON", "key", _tglName);
			}
			else
			{
				DiagLog.Write("PROMPT", 0, "LOGGING_OFF", "key", _tglName);
				DiagLog.Enabled = false;
				foreach (Trk value in _trk.Values)
				{
					value.Frame.Clear();
				}
			}
			try
			{
				Log.Info("0.6.50.2-diag: diag logging " + (on ? "ON" : "OFF") + " (" + _tglName + ")");
			}
			catch
			{
			}
			if (_tglNotify)
			{
				try
				{
					RDR2.UI.Screen.DisplaySubtitle("Hostage diag log " + (on ? "ON" : "OFF") + "  (" + _tglName + ")");
				}
				catch
				{
				}
			}
		}
		_tglWasDown = down;
	}

	private static string SafeStr(Func<string> f)
	{
		try
		{
			return f();
		}
		catch
		{
			return "x";
		}
	}

	private static void Summary(int player, int pped)
	{
		try
		{
			StringBuilder sb = new StringBuilder();
			int[] types = Types;
			foreach (int ty3 in types)
			{
				sb.Append((sb.Length == 0) ? "" : " ").Append("pdisM1_").Append(ty3)
					.Append('=')
					.Append(Bool(() => Function.Call<bool>(7355777885297383729uL, new InputArgument[3] { player, ty3, 1 })));
			}
			sb.Append(" ctl=").Append(Ctls());
			int i = 0;
			int still = 0;
			List<string> parts = new List<string>();
			foreach (Trk t in _trk.Values)
			{
				if (!t.EverMuted)
				{
					continue;
				}
				i++;
				bool unmutedAfter = t.LastUnAt != 0 && t.LastUnAt - t.LastMuteAt >= 0;
				if (!unmutedAfter)
				{
					still++;
				}
				if (parts.Count >= 40)
				{
					continue;
				}
				string en = "";
				if (Exists(t.Ped))
				{
					types = Types;
					for (int j = 0; j < types.Length; j++)
					{
						int ty2 = types[j];
						en = en + ((en.Length == 0) ? "" : "|") + ty2 + ":" + Bool(() => Function.Call<bool>(16901752710496303548uL, new InputArgument[4] { player, t.Ped, ty2, 1 }));
					}
				}
				else
				{
					en = "nx";
				}
				parts.Add("m" + t.Ped + "=dead:" + ((t.DeadAt != 0) ? 1 : 0) + ",M:" + t.MuteRan + ",Ms:" + t.MuteSkipDead + ",U:" + t.UnRan + ",Us:" + t.UnSkip + ",unmutedAfterLastMute:" + B(unmutedAfter) + ",enM1:" + en);
			}
			sb.Append(" everMuted=").Append(i).Append(" notUnmuted=")
				.Append(still);
			if (parts.Count > 0)
			{
				sb.Append(' ').Append(string.Join(" ", parts));
			}
			try
			{
				if (pped != 0)
				{
					Vector3 pp = N.Coords(pped);
					int best = 0;
					float bd = 9f;
					Ped[] allPeds = World.GetAllPeds();
					foreach (Ped p in allPeds)
					{
						if (p == null)
						{
							continue;
						}
						int h = p.Handle;
						if (h == pped)
						{
							continue;
						}
						bool dead = false;
						try
						{
							dead = Function.Call<bool>(9032848150478474170uL, new InputArgument[1] { h });
						}
						catch
						{
						}
						if (dead)
						{
							Vector3 vector = N.Coords(h);
							float dx = vector.X - pp.X;
							float dy = vector.Y - pp.Y;
							float dz = vector.Z - pp.Z;
							float d2 = dx * dx + dy * dy + dz * dz;
							if (d2 < bd)
							{
								bd = d2;
								best = h;
							}
						}
					}
					if (best != 0)
					{
						sb.Append(" nearDead=").Append(best).Append(" nearD=")
							.Append(Math.Sqrt(bd).ToString("0.0", CultureInfo.InvariantCulture))
							.Append(" nearTracked=")
							.Append(B(_trk.ContainsKey(best)));
						types = Types;
						foreach (int ty in types)
						{
							sb.Append(" nearEn").Append(ty).Append('=')
								.Append(PedEn(player, best, ty));
						}
						sb.Append(' ').Append(Loot(best).Replace("fl=", "nearFl=").Replace("cs=", "nearCs=").Replace("ic=", "nearIc=")
							.Replace("lp=", "nearLp="));
					}
					else
					{
						sb.Append(" nearDead=0");
					}
				}
			}
			catch
			{
			}
			DiagLog.WriteFields("PROMPT", 0, "SUM", sb.ToString());
		}
		catch
		{
		}
	}
}
