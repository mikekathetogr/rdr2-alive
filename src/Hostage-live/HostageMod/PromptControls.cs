using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using HostageMod.Api;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;

namespace HostageMod;

internal sealed class PromptControls : IDisposable
{
	private sealed class Circle
	{
		public string Id;

		public int Handle;

		public uint Ctrl;

		public string Text;

		public Action Action;

		public bool Visible;

		public bool Hold;

		public int HoldMs;

		public int Accrued;

		public bool Enabled;

		public int Page;

		public int Group;

		public int ShownAt;

		public bool NativeOn;

		public int ShowOrder;
	}

	private sealed class MoreItem
	{
		public string Label;

		public Action Action;

		public bool Enabled;
	}

	private sealed class Shown
	{
		public bool Visible;

		public string Text;

		public uint Ctrl;

		public int Group;

		public int Target;

		public Action Action;
	}

	private int _showSeq;

	private string _cycId;

	private int _huPed;

	private string _directCaption;

	private int _directCooldown;

	private int _cycAnchor;

	private int _cycDownAt;

	private bool _cycDown;

	private bool _cycNeedRelease;

	private bool _nemUiLogged;

	private uint _cycCtrl;

	private string _cycLogged;

	private readonly List<Circle> _cycList = new List<Circle>();

	private readonly Dictionary<int, KeyValuePair<int, bool>> _armedCache = new Dictionary<int, KeyValuePair<int, bool>>();

	private string _dupLogged;

	internal readonly PromptDraw Draw = new PromptDraw("Hostage");

	private int _curPage;

	private int _pager;

	private uint _pagerCtrl;

	private bool _pagerOn;

	private string _pagerText;

	private int _pagerAt;

	private static readonly string[] DefaultPage2Controls = new string[7] { "INPUT_INTERACT_OPTION1", "INPUT_INTERACT_OPTION2", "INPUT_CONTEXT_X", "INPUT_FRONTEND_ACCEPT", "INPUT_FRONTEND_CANCEL", "INPUT_DUCK", "INPUT_FRONTEND_RB" };

	private int _page2Count;

	internal int CircleAnchor;

	private int _lockGroup;

	private int _lockPed;

	private int _lockSince;

	private bool _lockLogged;

	private readonly HashSet<int> _lockFailed = new HashSet<int>();

	private bool _woundsMenuLogged;

	internal bool CarrySafe;

	internal bool VanillaDowned;

	private int _promptCreates;

	private int _promptToggles;

	private int _carrySafeFrames;

	private int _carrySafeLogAt;

	private int _carrySafePed;

	private readonly Dictionary<string, Circle> _circles = new Dictionary<string, Circle>();

	private readonly HashSet<string> _shownCircles = new HashSet<string>();

	private bool _carryHandsOffLogged;

	private Func<int, int> _recState;

	private Action<int> _recDo;

	private int _recLookup;

	private Func<int, int> _shState;

	private Action<int> _shDo;

	private int _shLookup = -100000;

	private static string _gpCircleLast;

	private static int _gpCircleLastAt;

	private int _carryEndAt;

	private int _hMoveLogPed;

	private uint _hCtrlA;

	private uint _hCtrlB;

	private string _huDecision;

	private int _stayHintPed;

	private int _stayHintAt;

	private int _huDecisionPed;

	private static Func<int, string[]> _oxItems;

	private static Action<int, int> _oxAct;

	private static int _oxAt;

	internal string CircleTitle;

	private int _cuffLootPed;

	private bool _cuffLootLaw;

	private int _vanillaDownedLogAt;

	private int _vanillaDownedPed;

	private int _vanillaDownedSince;

	private readonly GFallback _carrySafeFallback = new GFallback();

	private int _carrySafeActLogPed;

	private int _carrySafeGroupLogAt;

	private int _yieldLogPed;

	private string _yieldLogMode;

	private int _gnDownAt;

	private int _gnNextAt;

	private bool _gnFired;

	private readonly List<GInteractCore.Cand> _gnCands = new List<GInteractCore.Cand>();

	private int _cycP;

	private uint _cycPCtrl;

	private int _cycPHoldMs;

	private string _cycPText;

	private bool _cycPOn;

	private bool _cycPEnabled;

	private bool _cycShownTick;

	private readonly GFallback _cycFallback = new GFallback();

	private readonly HostageScript _s;

	// 0.6.142 tied rob: a hogtied man stood up first, then robbed after RobTiedStandMs.
	internal static bool RobTiedEnabled = true;

	internal static bool SkipTakenHostage0146 = true;

	private int _skipLog0146;

	internal static int RobTiedStandMs = 2500;

	private int _robTiedPed;

	private int _robTiedAt;

	private int _capture;

	private int _orders;

	private bool _registered;

	private bool _failed;

	private uint _primary;

	private uint _fallback;

	private uint _next;

	private bool _rawNextDown;

	private bool _rawPrevDown;

	private uint _prev;

	private uint _nextAlt;

	private uint _prevAlt;

	private uint _option;

	private int _holdMs;

	private int _lastFrame;

	private string _optionKey = "G";

	private TextElement _optText;

	private IntPtr _literal = IntPtr.Zero;

	private readonly Dictionary<string, IntPtr> _strings = new Dictionary<string, IntPtr>();

	private readonly Shown _capS = new Shown();

	private readonly Shown _ordS = new Shown();

	private readonly Shown _huS = new Shown();

	private int _handsUp;

	private uint _eKey;

	private TextElement _huText;

	private TextElement _ordText;

	private int _ownGroup;

	private int _ordHoldMs;

	private int _nextScan;

	private int _nextNearby;

	private int _nearbyPed;

	private int _ambientFailUntil;

	private int _ambientFails;

	private int _lastAmbientLog;

	private int _cooldownUntil;

	private bool _waitRelease;

	private bool _listOpen;

	private Hostage _listFor;

	private List<Menu.MenuRow> _items;

	private int _index;

	private int _listTimeoutAt;

	private HostageState _itemsState;

	private HostageOrder _itemsOrder;

	private int _huListPed;

	private bool _huClose;

	private bool _huShown;

	internal static string HoldUpTitle;

	internal static int HoldUpTitleAt;

	internal static string HandsUpLabel;

	private int _huVisibleSince;

	private bool _huFallbackLogged;

	private int _fndAt;

	private int _fndRes;

	private int _fndPlayer;

	private bool _fndValid;

	private int _cthLogAt;

	private int _cthLogPed;

	internal static int RdrfrPressedPed;

	internal static int RdrfrPressedAt;

	internal static int RdrfrActiveAt;

	internal static uint RdrfrCtrl;

	private int _rp;

	private int _rpPed;

	private int _rpGroup;

	private uint _rpCtrl;

	private int _rpShownAt;

	private bool _rpSawRelease;

	private int _rpMuted;

	private static readonly int[] _rdrfrMuteTypes = new int[4] { 3, 4, 7, 43 };

	internal static PromptControls Current;

	private bool IsLegacy => (Cfg.PromptStyle ?? "legacy").Trim().ToLowerInvariant() == "legacy";

	private bool CycleMode => (Cfg.LegacyLayout ?? "cycle") != "list";

	private Config Cfg => _s.Cfg;

	internal int DiagRp => _rp;

	internal int DiagRpPed => _rpPed;

	internal int DiagRpMuted => _rpMuted;

	internal int DiagRpGroup => _rpGroup;

	internal int DiagRpShownAt => _rpShownAt;

	internal bool DiagRpSawRelease => _rpSawRelease;

	private bool RobSeparate()
	{
		if (CycleMode)
		{
			return true;
		}
		string a = (string.IsNullOrWhiteSpace(Cfg.PromptRobControl) ? "INPUT_DYNAMIC_SCENARIO" : Cfg.PromptRobControl.Trim());
		string dc = (Cfg.PromptDisarmControl ?? "").Trim();
		return !string.Equals(a, dc, StringComparison.OrdinalIgnoreCase);
	}

	private bool ArmedAny(int ped)
	{
		int now = _s.Now;
		if (_armedCache.TryGetValue(ped, out var kv) && now - kv.Key < 1000)
		{
			return kv.Value;
		}
		bool armed = false;
		try
		{
			armed = N.HasWeaponInHand(ped);
			if (!armed)
			{
				uint best = N.BestWeapon(ped);
				armed = best != 0 && best != N.Hash("WEAPON_UNARMED");
			}
		}
		catch
		{
		}
		if (_armedCache.Count > 64)
		{
			_armedCache.Clear();
		}
		_armedCache[ped] = new KeyValuePair<int, bool>(now, armed);
		return armed;
	}

	private void EnsureCircles()
	{
		if (_circles.Count > 0 || !_registered)
		{
			return;
		}
		if (_ownGroup == 0)
		{
			_ownGroup = (int)(Joaat("HOSTAGE_MOD_PROMPTS") & 0x7FFFFFFF);
		}
		Draw.Style = Cfg.PromptStyle;
		Draw.Mode = Cfg.PromptPlacement;
		Draw.CheckMs = Cfg.PromptCheckMs;
		_pagerCtrl = Ctl(string.IsNullOrWhiteSpace(Cfg.PromptPageControl) ? "INPUT_PROMPT_PAGE_NEXT" : Cfg.PromptPageControl.Trim());
		_pager = N.PromptBegin();
		N.PromptControl(_pager, _pagerCtrl);
		SetText(_pager, "More", registering: true);
		N.PromptStandardMode(_pager, releaseMode: false);
		N.PromptEnd(_pager);
		N.PromptVisible(_pager, on: false);
		N.PromptEnabled(_pager, on: false);
		AddCircle("tie", Cfg.PromptTieControl, Cfg.CaptureHoldMs, hold: true);
		AddCircle("shackle", Cfg.PromptTieControl, Cfg.CaptureHoldMs, hold: true);
		AddCircle("disarm", Cfg.PromptDisarmControl, 600, hold: true);
		AddCircle("cut", Cfg.PromptCutRopeControl, 400, hold: true);
		AddCircle("grab", Cfg.PromptGrabControl, 600, hold: true);
		AddCircle("follow", Cfg.PromptFollowControl, 0, hold: false);
		AddCircle("leadcamp", Cfg.PromptFollowControl, 0, hold: false);
		AddCircle("stop", Cfg.PromptStopControl, 0, hold: false);
		AddCircle("lie", Cfg.PromptLieControl, 500, hold: true);
		AddCircle("horse", Cfg.PromptHorseControl, 500, hold: true);
		AddCircle("letgo", Cfg.PromptLetGoControl, 0, hold: false);
		AddCircle("shoo", Cfg.PromptShooControl, 0, hold: false);
		AddCircle("rob", string.IsNullOrWhiteSpace(Cfg.PromptRobControl) ? "INPUT_DYNAMIC_SCENARIO" : Cfg.PromptRobControl, 700, hold: true);
		AddCircle("bodyrob", string.IsNullOrWhiteSpace(Cfg.PromptBodyRobControl) ? "INPUT_CONTEXT_Y" : Cfg.PromptBodyRobControl, 700, hold: true);
		AddCircle("rob_alt", Cfg.HurtAltControl, 700, hold: true);
		AddCircle("disarm_alt", Cfg.HurtAltControl, 600, hold: true);
		AddCircle("bodyint", string.IsNullOrWhiteSpace(Cfg.PromptInterrogateControl) ? "INPUT_INTERACT_OPTION1" : Cfg.PromptInterrogateControl, Cfg.PinPromptHoldMs, hold: true);
		if (Cfg.CuffsEnabled)
		{
			AddCircle("cuff", Cfg.PromptCuffControl, Cfg.CuffHoldMs, hold: true);
			AddCircle("cuff_alt", Cfg.HurtAltControl, Cfg.CuffHoldMs, hold: true);
			AddCircle("takecuffs", Cfg.PromptTakeCuffsControl, 600, hold: true);
		}
		AddCircle("recruit", "INPUT_INTERACT_LOCKON_A", 700, hold: true);
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.RecruitInCycle", CycleMode);
		}
		catch
		{
		}
		AddCircle("shoot", string.IsNullOrWhiteSpace(Cfg.PromptGrappleShootControl) ? "INPUT_MELEE_GRAPPLE_ATTACK" : Cfg.PromptGrappleShootControl, 600, hold: true);
		string[] p2 = (string.IsNullOrWhiteSpace(Cfg.PromptPage2Controls) ? DefaultPage2Controls : (from x in Cfg.PromptPage2Controls.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
			select x.Trim()).ToArray());
		if (Cfg.HFreeForWounds)
		{
			p2 = p2.Select((string x) => (!(x == "INPUT_INTERACT_OPTION2") && !(x == "INPUT_WHISTLE")) ? x : Cfg.HurtAltControl).ToArray();
		}
		_page2Count = 0;
		string[] array = p2;
		foreach (string c2 in array)
		{
			AddCircle("p2_" + _page2Count, c2, 600, hold: true, 1);
			_page2Count++;
		}
		Log.Info("Circle prompts registered (hold style " + (Cfg.VanillaHoldTiming ? Cfg.HoldTimingType : "ms") + "): " + string.Join(", ", _circles.Select((KeyValuePair<string, Circle> kv) => kv.Key + "=" + kv.Value.Handle + " valid=" + N.PromptValid(kv.Value.Handle))));
	}

	private void AddCircle(string id, string controlName, int holdMs, bool hold, int page = 0)
	{
		uint ctrl = Ctl(string.IsNullOrWhiteSpace(controlName) ? "INPUT_INTERACT_OPTION1" : controlName.Trim());
		if (ctrl == 0)
		{
			ctrl = Joaat("INPUT_INTERACT_OPTION1");
		}
		int handle = N.PromptBegin();
		N.PromptControl(handle, ctrl);
		SetText(handle, id, registering: true);
		if (hold && holdMs > 0)
		{
			if (Cfg.VanillaHoldTiming)
			{
				N.PromptStandardizedHold(handle, Joaat(string.IsNullOrWhiteSpace(Cfg.HoldTimingType) ? "MEDIUM_TIMED_EVENT" : Cfg.HoldTimingType.Trim()));
				holdMs = Math.Max(holdMs, Cfg.HoldFallbackMs);
			}
			else
			{
				N.PromptHoldMode(handle, holdMs);
			}
		}
		else
		{
			N.PromptStandardMode(handle, releaseMode: false);
		}
		N.PromptPriority(handle, 3);
		N.PromptTransport(handle, 0);
		N.PromptEnd(handle);
		N.PromptVisible(handle, on: false);
		N.PromptEnabled(handle, on: false);
		_circles[id] = new Circle
		{
			Id = id,
			Handle = handle,
			Ctrl = ctrl,
			Hold = (hold && holdMs > 0),
			HoldMs = holdMs,
			Page = page,
			Group = 0
		};
		_promptCreates++;
	}

	private bool AnyCircleVisible()
	{
		foreach (Circle value in _circles.Values)
		{
			if (value.Visible)
			{
				return true;
			}
		}
		return false;
	}

	private bool AnyCircleHeld()
	{
		foreach (Circle c in _circles.Values)
		{
			if (c.Visible && c.Ctrl != 0 && (N.ControlPressed(c.Ctrl) || N.DisabledPressed(c.Ctrl)))
			{
				return true;
			}
		}
		return false;
	}

	private void HideAllCircles()
	{
		foreach (Circle c in _circles.Values)
		{
			HideCircle(c);
		}
		_shownCircles.Clear();
		SetPager(on: false, null);
	}

	private void HideUnusedCircles()
	{
		foreach (Circle c in _circles.Values)
		{
			if (c.Visible && !_shownCircles.Contains(c.Id))
			{
				HideCircle(c);
			}
		}
	}

	internal void DisposeCircles()
	{
		foreach (Circle c in _circles.Values)
		{
			try
			{
				HideCircle(c);
				if (c.Handle != 0 && N.PromptValid(c.Handle))
				{
					N.PromptDelete(c.Handle);
				}
			}
			catch
			{
			}
		}
		_circles.Clear();
		try
		{
			SetPager(on: false, null);
			if (_pager != 0 && N.PromptValid(_pager))
			{
				N.PromptDelete(_pager);
			}
		}
		catch
		{
		}
		_pager = 0;
	}

	// 0.6.148 (Mike 22:13): next to a hostage the game's 'Pick up <gun>' never showed - the hostage panel owned the prompt
	// slot. Now while a weapon pickup lies within PickupYieldM of you, the hostage panel steps aside so the vanilla pickup
	// shows; step away from the gun (or pick it up) and the panel is back.
	internal static bool PickupYieldOn0148 = true;

	internal static float PickupYieldM0148 = 1.8f;

	private int _pyNext0148;

	private bool _pyNear0148;

	private static HashSet<int> _pyModels0148;

	private static readonly string[] PyModelNames0148 = new string[] { "w_revolver_cattleman01","w_revolver_schofield01","w_revolver_doubleaction01","w_revolver_lemat01","w_pistol_volcanic01","w_pistol_semiauto01","w_pistol_mauser01","w_pistol_m189902","w_repeater_carbine01","w_repeater_winchester01","w_repeater_henry01","w_repeater_evans01","w_rifle_varmint01","w_rifle_springfield01","w_rifle_boltaction01","w_rifle_carcano01","w_rifle_rollingblock01","w_shotgun_doublebarrel01","w_shotgun_pumpaction01","w_shotgun_sawed01","w_shotgun_repeating01","w_shotgun_semiauto01" };

	private bool PickupYield0148(int now, int player, Vector3 ppos)
	{
		if (!PickupYieldOn0148)
		{
			return false;
		}
		if (now < _pyNext0148)
		{
			return _pyNear0148;
		}
		_pyNext0148 = now + 300;
		bool near = false;
		bool hostageNear = false;
		foreach (Hostage hn in _s.List)
		{
			if (!hn.Finished && N.Exists(hn.Ped) && DistSq0148(N.Coords(hn.Ped), ppos) < 16f)
			{
				hostageNear = true;
				break;
			}
		}
		if (!hostageNear)
		{
			if (_pyNear0148)
			{
				Log.Info("[PICKUPYIELD2] no hostage near - normal (0.6.148)");
			}
			_pyNear0148 = false;
			return false;
		}
		if (_pyModels0148 == null)
		{
			_pyModels0148 = new HashSet<int>();
			foreach (string mn in PyModelNames0148)
			{
				_pyModels0148.Add((int)N.Hash(mn));
			}
		}
		try
		{
			float r2 = PickupYieldM0148 * PickupYieldM0148;
			foreach (Prop o in World.GetAllObjects())
			{
				if (o == null)
				{
					continue;
				}
				int h = o.Handle;
				if (h == 0)
				{
					continue;
				}
				Vector3 p = N.Coords(h);
				float dx = p.X - ppos.X;
				float dy = p.Y - ppos.Y;
				float dz = p.Z - ppos.Z;
				if (dx * dx + dy * dy + dz * dz > r2)
				{
					continue;
				}
				bool pk = false;
				try
				{
					pk = _pyModels0148.Contains((int)ENTITY.GET_ENTITY_MODEL(h));
				}
				catch
				{
				}
				bool attached = false;
				try
				{
					attached = ENTITY.IS_ENTITY_ATTACHED(h);
				}
				catch
				{
				}
				if (pk && !attached)
				{
					near = true;
					break;
				}
			}
		}
		catch
		{
		}
		if (near != _pyNear0148)
		{
			Log.Info("[PICKUPYIELD2] " + (near ? ("a dropped gun lies within " + PickupYieldM0148.ToString("0.0") + " m - hostage panel steps aside for the game's Pick up prompt") : "no pickup at your feet - hostage panel back") + " (0.6.148)");
		}
		_pyNear0148 = near;
		return near;
	}

	private static float DistSq0148(Vector3 a, Vector3 b)
	{
		float dx = a.X - b.X;
		float dy = a.Y - b.Y;
		float dz = a.Z - b.Z;
		return dx * dx + dy * dy + dz * dz;
	}

	private void HideCircle(Circle c)
	{
		if (c == null || !c.Visible)
		{
			return;
		}
		NativeOff(c);
		c.Visible = false;
		c.Action = null;
		c.Accrued = 0;
		if ((c.Id == "bodyrob" || c.Id == "bodyint") && c.Group != 0 && c.Group != _ownGroup && c.Group != 4931924)
		{
			try
			{
				N.PromptRemoveGroup(c.Handle, c.Group);
			}
			catch
			{
			}
			Log.Info("[PICKUPYIELD] " + c.Id + " left lock-on group g=" + c.Group);
			c.Group = 0;
		}
	}

	private void ShowCircle(string id, string text, Action action)
	{
		ShowCircle(id, text, action, enabled: true);
	}

	private void ShowCircle(string id, string text, Action action, bool enabled)
	{
		if (!_circles.TryGetValue(id, out var c) || c.Handle == 0)
		{
			return;
		}
		if (Cfg.HurtHIsWounds && CircleAnchor != 0 && IsHCtrl(c.Ctrl) && ((Cfg.HFreeForWounds && (id == "rob" || id == "disarm")) || HostageScript.WoundsHurtForH(CircleAnchor, Cfg.HurtBloodLossPct)))
		{
			string alt = ((id == "rob" || id == "disarm") ? (id + "_alt") : null);
			if (alt != null && _circles.TryGetValue(alt, out var ac) && ac.Handle != 0 && !_shownCircles.Contains(alt))
			{
				if (_hMoveLogPed != CircleAnchor)
				{
					_hMoveLogPed = CircleAnchor;
					Log.Info("MOD-35: ped " + CircleAnchor + " is hurt - '" + text + "' moved off H to " + Cfg.HurtAltControl + " (H = Wounds Check & treat)");
				}
				ShowCircle(alt, text, action, enabled);
			}
			return;
		}
		_shownCircles.Add(id);
		c.Action = action;
		c.ShowOrder = _showSeq++;
		if (c.Text != text)
		{
			SetText(c.Handle, text);
			c.Text = text;
			Draw.Text(c.Handle, text);
		}
		if (!c.Visible)
		{
			c.Visible = true;
			c.Enabled = enabled;
			c.Accrued = 0;
			c.ShownAt = _s.Now;
		}
		else
		{
			if (c.Enabled == enabled)
			{
				return;
			}
			try
			{
				if (c.NativeOn)
				{
					N.PromptEnabled(c.Handle, enabled);
				}
			}
			catch
			{
			}
			c.Enabled = enabled;
			c.Accrued = 0;
		}
	}

	private bool AnyOwnCircleVisible()
	{
		foreach (Circle value in _circles.Values)
		{
			if (value.Visible)
			{
				return true;
			}
		}
		return false;
	}

	internal int CircleTabs()
	{
		foreach (Circle c in _circles.Values)
		{
			if (c.Visible && c.Page == 1 && c.Group == _ownGroup)
			{
				return 2;
			}
		}
		return 1;
	}

	private void MoveCircle(Circle c, int group, int tab)
	{
		if (c.Group == group)
		{
			return;
		}
		try
		{
			if (c.Group != 0)
			{
				N.PromptRemoveGroup(c.Handle, c.Group);
			}
			N.PromptSetGroupTab(c.Handle, group, tab);
			c.Group = group;
		}
		catch (Exception ex)
		{
			Log.Dbg("circle group move failed: " + ex.GetType().Name);
		}
	}

	private void PlaceCircles(int now, int player)
	{
		_lockGroup = 0;
	}

	private void NativeOff(Circle c)
	{
		if (c.NativeOn)
		{
			try
			{
				N.PromptEnabled(c.Handle, on: false);
				N.PromptVisible(c.Handle, on: false);
			}
			catch
			{
			}
			c.NativeOn = false;
			Draw.Hide(c.Handle);
		}
	}

	private void CarrySafeOff(string why)
	{
		bool was = CarrySafe;
		CarrySafe = false;
		_carrySafeFallback.Reset();
		_carrySafeActLogPed = 0;
		int ped = _carrySafePed;
		_carrySafePed = 0;
		if (_circles.TryGetValue("tie", out var c) && c.Handle != 0)
		{
			if (c.NativeOn)
			{
				NativeOff(c);
			}
			if (c.Group != 0 && c.Group != _ownGroup)
			{
				try
				{
					N.PromptRemoveGroup(c.Handle, c.Group);
				}
				catch
				{
				}
				Log.Info("phase8e carry-safe: Take hostage left lock-on group g=" + c.Group + " ped=" + ped + " (" + why + ")");
				c.Group = 0;
			}
		}
		else if (was)
		{
			Log.Dbg("phase8e carry-safe off (" + why + ")");
		}
	}

	private bool CarryHandsOffNow(int player)
	{
		bool off = false;
		try
		{
			off = player != 0 && N.CarryHandsOff(0, player);
		}
		catch
		{
		}
		if (!off && _carrySafePed != 0)
		{
			try
			{
				off = N.CarryHandsOff(_carrySafePed, player);
			}
			catch
			{
			}
		}
		if (off)
		{
			if (CarrySafe || _carrySafePed != 0 || (_circles.TryGetValue("tie", out var t) && (t.NativeOn || (t.Group != 0 && t.Group != _ownGroup))))
			{
				CarrySafeOff("carried / dead / you carry");
			}
			if (AnyCircleVisible())
			{
				HideAllCircles();
			}
			if (!_carryHandsOffLogged)
			{
				_carryHandsOffLogged = true;
				Log.Info("phase8e: carry in progress - Hostage hands off (no prompts, no natives, no controls)");
			}
		}
		else
		{
			_carryHandsOffLogged = false;
		}
		return off;
	}

	private void SetPager(bool on, string text)
	{
		if (_pager == 0)
		{
			return;
		}
		if (on && text != _pagerText)
		{
			SetText(_pager, text);
			_pagerText = text;
			Draw.Text(_pager, text);
		}
		if (on == _pagerOn)
		{
			return;
		}
		try
		{
			if (on)
			{
				N.PromptRestart(_pager);
			}
			N.PromptEnabled(_pager, on);
			N.PromptVisible(_pager, on);
		}
		catch
		{
		}
		_pagerOn = on;
		if (on)
		{
			Draw.Show(_pager, text ?? "More", _pagerCtrl);
		}
		else
		{
			Draw.Hide(_pager);
		}
	}

	private void SyncCircles(int now)
	{
		if (CycleMode)
		{
			foreach (Circle c in _circles.Values)
			{
				if (c.NativeOn)
				{
					NativeOff(c);
				}
			}
			SetPager(on: false, null);
			return;
		}
		bool page2 = false;
		foreach (Circle c4 in _circles.Values)
		{
			if (c4.Visible && c4.Page == 1)
			{
				page2 = true;
				break;
			}
		}
		if (!page2)
		{
			_curPage = 0;
		}
		else if (_pagerOn && now - _pagerAt > 250 && (N.DisabledJustPressed(_pagerCtrl) || Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, _pagerCtrl })))
		{
			_pagerAt = now;
			_curPage = ((_curPage == 0) ? 1 : 0);
			Log.Dbg("circle page -> " + (_curPage + 1));
		}
		bool legacy = IsLegacy;
		HashSet<uint> keys = new HashSet<uint>();
		if (page2)
		{
			keys.Add(_pagerCtrl);
		}
		string dups = null;
		foreach (Circle c3 in (from x in _circles.Values
			where x.Visible && x.Page == _curPage
			orderby x.ShowOrder
			select x).ToList())
		{
			if (!keys.Add(c3.Ctrl))
			{
				dups = ((dups == null) ? "" : (dups + ", ")) + c3.Id + " (" + PromptDraw.KeyOf(c3.Ctrl) + ")";
				c3.Accrued = -1;
			}
			else if (c3.Accrued < 0)
			{
				c3.Accrued = 0;
			}
		}
		if (dups != _dupLogged)
		{
			_dupLogged = dups;
			if (dups != null)
			{
				Log.Info("key clash: left off " + dups + " (another action on this page already uses that key; set a different Prompt...Control in Hostage.ini)");
			}
		}
		foreach (Circle c2 in _circles.Values)
		{
			bool want = c2.Visible && c2.Page == _curPage && c2.Accrued >= 0;
			if (want && !c2.NativeOn)
			{
				try
				{
					if (!legacy)
					{
						N.PromptRestart(c2.Handle);
						N.PromptEnabled(c2.Handle, c2.Enabled);
						N.PromptVisible(c2.Handle, on: true);
					}
				}
				catch
				{
				}
				c2.NativeOn = true;
				c2.Accrued = 0;
				Draw.Show(c2.Handle, c2.Text ?? "", c2.Ctrl, c2.Hold);
			}
			else if (!want && c2.NativeOn)
			{
				NativeOff(c2);
			}
		}
		SetPager(page2, (_curPage == 0) ? "More" : "Back");
	}

	private void TickCycle(int now, int dt)
	{
		if (_cycCtrl == 0)
		{
			_cycCtrl = Ctl(string.IsNullOrWhiteSpace(Cfg.CycleControl) ? "INPUT_INTERACT_OPTION1" : Cfg.CycleControl.Trim());
			if (_cycCtrl == 0)
			{
				_cycCtrl = Joaat("INPUT_INTERACT_OPTION1");
			}
		}
		_cycList.Clear();
		Circle direct = null;
		foreach (Circle c2 in _circles.Values)
		{
			if (!c2.Visible || c2.Action == null || c2.Id == "pickup")
			{
				continue;
			}
			if (Cfg.DirectGrabKey && (c2.Id == "grab" || c2.Id == "letgo") && c2.Ctrl != 0 && c2.Ctrl != _cycCtrl)
			{
				if (c2.Enabled && (direct == null || c2.Id == "letgo"))
				{
					direct = c2;
				}
			}
			else if (!HandsUpOrdersCore.TieOnly(HandsUpOrdersCore.Enabled, CircleAnchor != 0 && CircleAnchor == _huPed) || !(c2.Id != "tie") || (c2.Id == "disarm" && N.HasWeaponInHand(CircleAnchor)))
			{
				_cycList.Add(c2);
			}
		}
		_directCaption = null;
		if (direct != null)
		{
			bool ePress = false;
			try
			{
				N.DisableControl(direct.Ctrl);
				ePress = N.DisabledJustPressed(direct.Ctrl) || Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, direct.Ctrl });
				if (!ePress && Cfg.DirectGrabAlsoContextY && direct.Ctrl == Joaat("INPUT_MELEE_GRAPPLE"))
				{
					uint cy = Joaat("INPUT_CONTEXT_Y");
					ePress = N.DisabledJustPressed(cy) || Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, cy });
				}
			}
			catch
			{
			}
			if (ePress && now >= _directCooldown)
			{
				_directCooldown = now + 600;
				Log.Info("direct key: '" + direct.Id + "' (" + direct.Text + ") fired by " + PromptDraw.KeyOf(direct.Ctrl));
				Action a = direct.Action;
				HideAllCircles();
				_waitRelease = true;
				_cooldownUntil = now + 350;
				_nextScan = now;
				_cycId = null;
				try
				{
					a?.Invoke();
					return;
				}
				catch (Exception ex)
				{
					Log.Error("direct '" + direct.Id + "': " + ex);
					return;
				}
			}
			string dk = PromptDraw.KeyOf(direct.Ctrl);
			_directCaption = (HideHCore.HideText(HideHCore.Enabled, dk) ? null : (dk + ": " + direct.Text));
		}
		if (_cycList.Count == 0)
		{
			_cycDown = false;
			if (!N.ControlPressed(_cycCtrl) && !N.DisabledPressed(_cycCtrl))
			{
				_cycNeedRelease = false;
			}
			GInteractNoneTick(now);
			return;
		}
		_cycList.Sort((Circle x, Circle y) => (x.Page == y.Page) ? x.ShowOrder.CompareTo(y.ShowOrder) : x.Page.CompareTo(y.Page));
		N.DisableControl(_cycCtrl);
		foreach (Circle c in _cycList)
		{
			if (c.Id == "shoot")
			{
				_ = c.Enabled;
			}
		}
		List<Circle> usable = _cycList.Where((Circle x) => x.Enabled).ToList();
		if (CircleAnchor != _cycAnchor)
		{
			_cycAnchor = CircleAnchor;
			_cycId = null;
		}
		int idx = usable.FindIndex((Circle x) => x.Id == _cycId);
		if (idx < 0)
		{
			idx = 0;
			_cycId = ((usable.Count > 0) ? usable[0].Id : null);
		}
		bool pressed = (N.ControlPressed(_cycCtrl) || N.DisabledPressed(_cycCtrl)) && KatKeys.MayFire(_cycP);
		if (_cycNeedRelease)
		{
			if (!pressed)
			{
				_cycNeedRelease = false;
			}
			pressed = false;
			_cycDown = false;
		}
		string key = PromptDraw.KeyOf(_cycCtrl);
		if (usable.Count == 0)
		{
			Circle g = _cycList[0];
			CycLineShow(HostageMenuCore.HideCycleList(HostageMenuCore.Enabled) ? "Orders" : (g.Text + "  (unavailable)"), enabled: false, Math.Max(Cfg.CycleHoldMs, 250));
			return;
		}
		Circle cur = usable[idx];
		int holdMs = Math.Max(Cfg.CycleHoldMs, 250);
		float prog = 0f;
		if (pressed)
		{
			if (!_cycDown)
			{
				_cycDown = true;
				_cycDownAt = now;
			}
			int held = now - _cycDownAt;
			prog = Math.Min(1f, (float)held / (float)holdMs);
			if (held >= holdMs)
			{
				_cycDown = false;
				_cycNeedRelease = true;
				CycLineRestart();
				int ap = CircleAnchor;
				int hu = HandsUpOrdersCore.OnHold(HandsUpOrdersCore.Enabled, ap != 0 && N.Exists(ap) && !N.IsDead(ap), ap != 0 && _s.Find(ap) != null, ap != 0 && ap == _huPed, ap != 0 && HostageScript.DistTo(ap, N.Coords(N.PlayerPed())) <= Cfg.TieDistance);
				if (hu != 0)
				{
					HideAllCircles();
					_waitRelease = true;
					_cooldownUntil = now + 350;
					_nextScan = now;
					_cycId = null;
					switch (hu)
					{
					case 3:
						Log.Info("0.6.69: hold " + key + " " + held + " ms on hostage ped " + ap + " opened his orders panel");
						_s.OpenHostageMenu(ap);
						return;
					case 2:
						Log.Info("0.6.69: hold " + key + " on hands-up ped " + ap + " at " + HostageScript.DistTo(ap, N.Coords(N.PlayerPed())).ToString("0.0") + " m - too far to tie (<= " + Cfg.TieDistance.ToString("0.0") + " m)");
						_s.Hint("Step closer to tie him.");
						return;
					}
					Log.Info("0.6.69: hold " + key + " " + held + " ms ties hands-up ped " + ap);
					try
					{
						_s.TakeSurrendered(ap, tie: true);
					}
					catch (Exception ex2)
					{
						Log.Error("hands-up tie: " + ex2);
					}
					Hostage th = null;
					try
					{
						th = _s.Find(ap);
					}
					catch
					{
					}
					if (th != null && th.State == HostageState.Bound)
					{
						_s.Hint(HandsUpOrdersCore.TiedText(th.Shown));
					}
					return;
				}
				if (HostageMenuCore.HoldOpensPanel(HostageMenuCore.Enabled))
				{
					Log.Info("cycle: hold " + key + " " + held + " ms opened the hostage menu (0.6.65)");
					_s.OpenHostageMenu(CircleAnchor);
					HideAllCircles();
					_waitRelease = true;
					_cooldownUntil = now + 350;
					return;
				}
				Log.Info("cycle: '" + cur.Id + "' (" + cur.Text + ") fired by holding " + key + " " + held + " ms (" + (idx + 1) + "/" + usable.Count + ")");
				Action a2 = cur.Action;
				HideAllCircles();
				_waitRelease = true;
				_cooldownUntil = now + 350;
				_nextScan = now;
				_cycId = null;
				try
				{
					a2?.Invoke();
					return;
				}
				catch (Exception ex3)
				{
					Log.Error("cycle '" + cur.Id + "': " + ex3);
					return;
				}
			}
		}
		else if (_cycDown)
		{
			_cycDown = false;
			if (!HostageMenuCore.HoldOpensPanel(HostageMenuCore.Enabled) && HandsUpOrdersCore.TapCycles(HandsUpOrdersCore.Enabled, CircleAnchor != 0 && _s.Find(CircleAnchor) != null))
			{
				if (idx == usable.Count - 1 && KatKeys.Yield(_cycP))
				{
					_cycId = usable[0].Id;
					Log.Dbg("cycle -> next mod's prompt on " + PromptDraw.KeyOf(_cycCtrl));
				}
				else if (usable.Count > 1)
				{
					idx = (idx + 1) % usable.Count;
					cur = usable[idx];
					_cycId = cur.Id;
					Log.Dbg("cycle -> " + cur.Id + " (" + (idx + 1) + "/" + usable.Count + ")");
				}
			}
		}
		string list = string.Join(",", usable.Select((Circle x) => x.Id));
		if (list != _cycLogged)
		{
			_cycLogged = list;
			if (HostageMenuCore.HideCycleList(HostageMenuCore.Enabled))
			{
				Log.Info("cycle actions: hold " + key + " " + holdMs + " ms opens the hostage menu (arrows + Enter, no numbers): " + string.Join(", ", usable.Select((Circle x) => x.Text)));
			}
			else
			{
				Log.Info("cycle actions (" + key + " tap = next, hold " + holdMs + " ms = do it): " + string.Join(", ", usable.Select((Circle x) => x.Text)) + ((_cycList.Count > usable.Count) ? (" | skipped greyed: " + string.Join(", ", from x in _cycList
					where !x.Enabled
					select x.Text)) : ""));
			}
		}
		bool huTracked = HandsUpOrdersCore.Enabled && CircleAnchor != 0 && _s.Find(CircleAnchor) != null;
		bool huUp = HandsUpOrdersCore.Enabled && CircleAnchor != 0 && CircleAnchor == _huPed;
		string caption = ((huTracked || huUp) ? HandsUpOrdersCore.Caption(huTracked, !huUp || HostageScript.DistTo(CircleAnchor, N.Coords(N.PlayerPed())) <= Cfg.TieDistance) : (HostageMenuCore.HideCycleList(HostageMenuCore.Enabled) ? "Orders" : (cur.Text + ((usable.Count > 1) ? ("  (" + (idx + 1) + "/" + usable.Count + ")") : "") + (KatKeys.InClash(_cycP) ? "  +" : "") + ((_directCaption != null) ? ("   -   " + _directCaption) : ""))));
		CycLineShow(caption, enabled: true, holdMs, prog);
	}

	private void ShowShackle(int ped)
	{
		if (!CycleMode || ped == 0)
		{
			return;
		}
		int now = _s.Now;
		if ((_shState == null || _shDo == null) && (_shLookup == 0 || now - _shLookup > 3000 || now < _shLookup))
		{
			_shLookup = now;
			try
			{
				_shState = AppDomain.CurrentDomain.GetData("OutfitMod.v1.ShackleState") as Func<int, int>;
				_shDo = AppDomain.CurrentDomain.GetData("OutfitMod.v1.Shackle") as Action<int>;
			}
			catch
			{
			}
		}
		if (_shState == null || _shDo == null)
		{
			return;
		}
		int st = 0;
		try
		{
			st = _shState(ped);
		}
		catch
		{
		}
		if (st != 0)
		{
			Action<int> go = _shDo;
			ShowCircle("shackle", (st == 1) ? "Shackle him" : "Shackle him (drop him first)", delegate
			{
				go(ped);
			}, st == 1);
		}
	}

	private void ShowLeadCamp(Hostage h, bool allowed, bool hideOwn = false)
	{
		if (!CycleMode || h == null)
		{
			return;
		}
		try
		{
			bool en;
			string label;
			if (_s.LcBeingLed(h.Ped) && PanelCrewEscortCore.Enabled)
			{
				if (_s.OfferTransportExtra(h.Ped, out var enH, out var labH, out var actH) && actH != null)
				{
					ShowCircle("leadcamp", labH, actH, enH && allowed);
				}
			}
			else if (!hideOwn && _s.LcOffer(h, out en, out label))
			{
				ShowCircle("leadcamp", label, delegate
				{
					_s.LeadToCamp(h);
				}, en && allowed);
			}
		}
		catch
		{
		}
	}

	private void ShowRecruit(int ped)
	{
		if (!CycleMode || ped == 0)
		{
			return;
		}
		int now = _s.Now;
		if ((_recState == null || _recDo == null) && now - _recLookup > 3000)
		{
			_recLookup = now;
			try
			{
				_recState = AppDomain.CurrentDomain.GetData("OutfitMod.v1.RecruitState") as Func<int, int>;
				_recDo = AppDomain.CurrentDomain.GetData("OutfitMod.v1.Recruit") as Action<int>;
			}
			catch
			{
			}
		}
		if (_recState == null || _recDo == null)
		{
			return;
		}
		int st = 0;
		try
		{
			st = _recState(ped);
		}
		catch
		{
		}
		if (st != 0)
		{
			Action<int> go = _recDo;
			ShowCircle("recruit", "Recruit", delegate
			{
				go(ped);
			}, st == 1);
		}
	}

	private static void BlockMelee()
	{
		N.DisableControl(Joaat("INPUT_MELEE_GRAPPLE_ATTACK"));
		N.DisableControl(Joaat("INPUT_MELEE_GRAPPLE_CHOKE"));
	}

	private void TickCircles(int now)
	{
		EnsureCircles();
		if (_circles.Count == 0)
		{
			return;
		}
		int dt = ((_lastFrame != 0) ? (now - _lastFrame) : 0);
		if (dt < 0 || dt > 250)
		{
			dt = 0;
		}
		if (WoundsBridge.MenuOpen())
		{
			if (AnyCircleVisible())
			{
				HideAllCircles();
			}
			if (!_woundsMenuLogged)
			{
				_woundsMenuLogged = true;
				Log.Dbg("Wounds menu open: Hostage circles hidden");
			}
			return;
		}
		_woundsMenuLogged = false;
		if (Cfg.HideForNemesisUi && NemesisUi.Busy(now))
		{
			if (AnyCircleVisible())
			{
				HideAllCircles();
			}
			_cycNeedRelease = true;
			_cycDown = false;
			if (!_nemUiLogged)
			{
				_nemUiLogged = true;
				Log.Info("Nemesis " + NemesisUi.Why + " open: Hostage circles hidden, G needs a release afterwards");
			}
			return;
		}
		_nemUiLogged = false;
		if (CarryHandsOffNow(N.PlayerPed()))
		{
			return;
		}
		PlaceCircles(now, N.PlayerPed());
		try
		{
			int pl = N.PlayerPed();
			if (pl != 0 && Cfg.VanillaPickupWins && TryHelpVanillaDowned(now, pl, N.Coords(pl)))
			{
				VanillaDowned = true;
				if (CarrySafe || _carrySafePed != 0)
				{
					CarrySafeOff("vanilla downed / no target");
				}
				HideUnusedCircles();
				return;
			}
		}
		catch
		{
		}
		VanillaDowned = false;
		if (CarrySafe)
		{
			SyncCarrySafeNative(now);
			TickCarrySafeInput(now, dt);
			return;
		}
		SyncCircles(now);
		if (CycleMode)
		{
			TickCycle(now, dt);
			return;
		}
		if (Cfg.BlockMeleeOnShootPrompt && _circles.TryGetValue("shoot", out var sh) && sh.Visible && sh.NativeOn && sh.Enabled)
		{
			BlockMelee();
		}
		foreach (Circle c in _circles.Values)
		{
			if (!c.Visible || c.Action == null)
			{
				continue;
			}
			if (c.Ctrl != 0 && !N.IsPickupControl(c.Ctrl))
			{
				N.DisableControl(c.Ctrl);
			}
			int page = _curPage;
			if (c.Page != page || !c.Enabled || !c.NativeOn || !KatKeys.MayFire(c.Handle))
			{
				c.Accrued = 0;
				continue;
			}
			bool fired = false;
			string how = "game prompt";
			if (c.Hold)
			{
				if (N.PromptHoldCompleted(c.Handle))
				{
					fired = true;
				}
				else if (N.ControlPressed(c.Ctrl) || N.DisabledPressed(c.Ctrl))
				{
					c.Accrued += dt;
					if (c.HoldMs > 0 && c.Accrued >= c.HoldMs + 80)
					{
						fired = true;
						how = "own timer";
					}
				}
				else
				{
					c.Accrued = 0;
				}
			}
			else if (now - c.ShownAt >= 300)
			{
				if (N.PromptStandardCompleted(c.Handle))
				{
					fired = true;
				}
				else if (N.DisabledJustPressed(c.Ctrl))
				{
					fired = true;
					how = "key";
				}
			}
			if (!fired)
			{
				continue;
			}
			Log.Dbg("circle '" + c.Id + "' (" + c.Text + ") fired via " + how + ", page " + page);
			Action a = c.Action;
			HideAllCircles();
			_waitRelease = true;
			_cooldownUntil = now + 350;
			_nextScan = now;
			try
			{
				a?.Invoke();
				break;
			}
			catch (Exception ex)
			{
				Log.Error("circle '" + c.Id + "': " + ex);
				break;
			}
		}
	}

	private bool IsHCtrl(uint ctrl)
	{
		if (_hCtrlA == 0)
		{
			_hCtrlA = Joaat("INPUT_INTERACT_OPTION2");
			_hCtrlB = Joaat("INPUT_WHISTLE");
		}
		if (ctrl != 0)
		{
			if (ctrl != _hCtrlA)
			{
				return ctrl == _hCtrlB;
			}
			return true;
		}
		return false;
	}

	private void EvaluateCircles(int now, int player)
	{
		EnsureCircles();
		Vector3 ppos = N.Coords(player);
		_shownCircles.Clear();
		_showSeq = 0;
		CircleTitle = null;
		CircleAnchor = 0;
		_huPed = 0;
		bool carrying = N.IsCarryingSomething(player);
		if (!carrying && Cfg.TieYourLassoCompat)
		{
			foreach (Hostage ch in _s.List)
			{
				if (!ch.Finished && N.Exists(ch.Ped) && N.IsPlayerCarryingOrPickingUp(ch.Ped, player))
				{
					carrying = true;
					break;
				}
			}
		}
		if (carrying)
		{
			_carryEndAt = now + 3000;
		}
		if (carrying || (Cfg.TieYourLassoCompat && now < _carryEndAt))
		{
			CarrySafeOff("you carry");
			HideUnusedCircles();
			return;
		}
		if (PickupYield0148(now, player, ppos))
		{
			HideUnusedCircles();
			return;
		}
		if (TryHelpVanillaDowned(now, player, ppos))
		{
			if (CarrySafe || _carrySafePed != 0)
			{
				CarrySafeOff("vanilla downed / no target");
			}
			HideUnusedCircles();
			return;
		}
		if (TryShowCarrySafe(now, player, ppos))
		{
			HideUnusedCircles();
			return;
		}
		if (CarrySafe || _carrySafePed != 0)
		{
			CarrySafeOff("no carry-safe target");
		}
		if (TryShowBodyStack(now, player, ppos))
		{
			HideUnusedCircles();
			return;
		}
		if (HasCuttableRopeNear(ppos))
		{
			ShowCircle("cut", "Cut rope", delegate
			{
				_s.TryCutRopeNearby();
			});
		}
		int aimed = AimedPed(player, ppos);
		HoldUp holdUpMgr = _s.HoldUpMgr;
		if (aimed != 0)
		{
			Hostage hostage = _s.Find(aimed);
			float dist = HostageScript.DistTo(aimed, ppos);
			if (hostage != null)
			{
				ShowHostageCircles(hostage, dist);
				HideUnusedCircles();
				return;
			}
			if (holdUpMgr != null && holdUpMgr.IsHandsUpStanding(aimed))
			{
				ShowHandsUpCircles(aimed, dist <= Cfg.TieDistance);
				HideUnusedCircles();
				return;
			}
		}
		int surrendered = holdUpMgr?.NearestSurrendered(ppos, Cfg.OrdersRadius) ?? 0;
		if (surrendered != 0 && !Carried(surrendered))
		{
			ShowHandsUpCircles(surrendered, HostageScript.DistTo(surrendered, ppos) <= Cfg.TieDistance);
			HideUnusedCircles();
			return;
		}
		Hostage nearest = NearestOrderable(ppos);
		if (nearest != null)
		{
			ShowHostageCircles(nearest, HostageScript.DistTo(nearest.Ped, ppos));
			HideUnusedCircles();
			return;
		}
		if (now >= _nextNearby)
		{
			_nextNearby = now + Cfg.NearbyScanIntervalMs;
			_nearbyPed = (_s.CanStartCaptureSilently() ? FindNearbyDowned(player, ppos) : 0);
			_cuffLootPed = _s.FindCuffLoot(ppos, out _cuffLootLaw);
		}
		if (_nearbyPed != 0 && N.Exists(_nearbyPed) && !N.IsDead(_nearbyPed) && _s.Find(_nearbyPed) == null && HostageScript.DistTo(_nearbyPed, ppos) <= Cfg.ProximityCaptureRadius && !Carried(_nearbyPed))
		{
			int ped = _nearbyPed;
			bool armedN = Cfg.BlockArmedCapture && N.HasWeaponInHand(ped);
			CircleAnchor = ped;
			CircleTitle = NemesisBridge.NameOf(ped) ?? "Stranger";
			if (armedN && Cfg.DisarmEnabled)
			{
				ShowCircle("disarm", "Disarm", delegate
				{
					_s.DisarmPed(ped);
				});
			}
			ShowCircle("tie", "Take hostage", delegate
			{
				_s.CaptureFromPrompt(ped, tieNow: false);
			}, !armedN);
			if (Cfg.CuffsEnabled)
			{
				if (!Cfg.HFreeForWounds)
				{
					ShowCircle("cuff", "Cuff", delegate
					{
						_s.CuffFresh(ped, downed: true);
					}, !armedN && _s.CuffCount > 0);
				}
				else if (!armedN)
				{
					ShowCircle("cuff_alt", "Cuff", delegate
					{
						_s.CuffFresh(ped, downed: true);
					}, _s.CuffCount > 0);
				}
			}
			HideUnusedCircles();
			return;
		}
		if (_cuffLootPed != 0 && N.Exists(_cuffLootPed) && N.IsDead(_cuffLootPed) && HostageScript.DistTo(_cuffLootPed, ppos) <= Cfg.CuffLootRadius && !Carried(_cuffLootPed))
		{
			int body = _cuffLootPed;
			CircleAnchor = body;
			CircleTitle = NemesisBridge.NameOf(body) ?? (_cuffLootLaw ? "Lawman" : "Body");
			ShowCircle("takecuffs", "Take cuffs", delegate
			{
				_s.TakeCuffsFrom(body);
				_cuffLootPed = 0;
			});
		}
		HideUnusedCircles();
	}

	private bool HasCuttableRopeNear(Vector3 ppos)
	{
		if (_s.FindCuttableRopePed(ppos, (Cfg.HangMaxHostageDistance != 0f) ? Cfg.HangMaxHostageDistance : 6f) != 0)
		{
			return true;
		}
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && h.RopeId != 0 && N.Exists(h.Ped) && HostageScript.DistTo(h.Ped, ppos) <= 6f)
			{
				return true;
			}
		}
		return false;
	}

	private Hostage NearestOrderable(Vector3 ppos)
	{
		if (GInteractCore.NoLockOn)
		{
			return GInteractPick(ppos);
		}
		Hostage best = null;
		float bestD = Cfg.OrdersRadius;
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && (h.State == HostageState.Surrendered || h.State == HostageState.Bound || h.State == HostageState.Hogtied || h.State == HostageState.Hanging || h.State == HostageState.Dead) && !h.HogtieWanted && !Carried(h.Ped))
			{
				float d = HostageScript.DistTo(h.Ped, ppos);
				if (d <= bestD)
				{
					bestD = d;
					best = h;
				}
			}
		}
		return best;
	}

	private void ShowHandsUpCircles(int ped, bool close)
	{
		CircleTitle = NemesisBridge.NameOf(ped) ?? "Stranger";
		CircleAnchor = ped;
		_huPed = ((_s.Find(ped) == null) ? ped : 0);
		float dist = HostageScript.DistTo(ped, N.Coords(N.PlayerPed()));
		bool armed = Cfg.BlockArmedCapture && N.HasWeaponInHand(ped);
		bool down = false;
		try
		{
			down = N.IsRagdoll(ped) || N.IsPedInWrithe(ped) || N.IsGettingUp(ped) || HoldUp.IsLying(ped);
		}
		catch
		{
		}
		bool cuffNear = dist <= Math.Max(Cfg.TieDistance, Cfg.CuffDistance);
		int pairs = _s.CuffCount;
		bool robbed = _s.WasRobbed(ped);
		bool gunAny = armed || ArmedAny(ped);
		if (gunAny && Cfg.DisarmEnabled)
		{
			ShowCircle("disarm", "Disarm", delegate
			{
				_s.DisarmPed(ped);
			});
		}
		string stayWhy = null;
		try
		{
			stayWhy = _s.HoldUpMgr?.StayReason(ped);
		}
		catch
		{
		}
		if (stayWhy != null && (ped != _stayHintPed || _s.Now - _stayHintAt > 4000))
		{
			_stayHintPed = ped;
			_stayHintAt = _s.Now;
			_s.Hint(stayWhy);
			Log.Info("[SURRENDERSTAY] prompt greyed for ped=" + ped + ": " + stayWhy);
		}
		ShowCircle("tie", close ? "Tie hands" : "Take hostage", delegate
		{
			_s.TakeSurrendered(ped, close);
			if (HostageMenuCore.StepCloserOnce(HostageMenuCore.StepCloserHint, close, ped))
			{
				_s.Hint("Step closer to tie him.");
				Log.Info("0.6.67 step-closer: took ped " + ped + " at " + HostageScript.DistTo(ped, N.Coords(N.PlayerPed())).ToString("0.0") + " m (tie needs <= " + Cfg.TieDistance.ToString("0.0") + " m)");
			}
		}, !armed && stayWhy == null);
		ShowShackle(ped);
		string cuffWhy = "off (CuffsEnabled=false)";
		if (Cfg.CuffsEnabled)
		{
			bool cuffOk = !armed && cuffNear && pairs > 0;
			cuffWhy = (cuffOk ? "offered" : ("greyed: " + (armed ? "he is armed " : "") + ((!cuffNear) ? ("too far " + dist.ToString("0.0") + "m > " + Math.Max(Cfg.TieDistance, Cfg.CuffDistance).ToString("0.0") + "m ") : "") + ((pairs <= 0) ? "no pairs left " : "")).Trim());
			bool cuffDowned = down;
			ShowCircle("cuff", "Cuff", delegate
			{
				Log.Info("CUFF: hands-up man ped=" + ped + " (" + (cuffDowned ? "lying" : "standing") + ", " + dist.ToString("0.0") + "m, pairs " + _s.CuffCount + ")");
				_s.CuffFresh(ped, cuffDowned);
			}, cuffOk);
		}
		if (Cfg.GrabEnabled)
		{
			ShowCircle("grab", "Grab and lead", delegate
			{
				_s.GrabHandsUp(ped);
			}, !armed && !down);
			ShowCircle("shoot", "Grapple and shoot", delegate
			{
				_s.GrabHandsUp(ped, armed: true);
			}, !armed && !down);
		}
		bool robOk = !robbed && (!gunAny || RobSeparate());
		if (robOk)
		{
			ShowCircle("rob", "Rob him", delegate
			{
				_s.RobHandsUp(ped);
			});
		}
		ShowRecruit(ped);
		ShowCircle("shoo", "Tell him to run", delegate
		{
			_s.ShooAway(ped);
		});
		string decision = "dist=" + dist.ToString("0.0") + " close(tie)=" + close + " armed=" + armed + " down=" + down + " pairs=" + pairs + " | tie=" + (armed ? "greyed (armed)" : ((stayWhy != null) ? ("greyed (not surrendered: " + stayWhy + ")") : (close ? "Tie hands" : "Take hostage"))) + " cuff=" + cuffWhy + " grab=" + ((!Cfg.GrabEnabled) ? "off" : (armed ? "greyed (armed)" : (down ? "greyed (he is on the ground)" : "offered"))) + " disarm=" + (gunAny ? "offered" : "hidden (no gun on him)") + " rob=" + (robbed ? "hidden (already robbed)" : ((!robOk) ? "hidden (armed, Disarm on that key - list layout)" : (gunAny ? "offered (own cycle entry, Disarm too)" : "offered"))) + " shoo=offered";
		string bucket = decision.Substring(decision.IndexOf('|'));
		if (ped != _huDecisionPed || bucket != _huDecision)
		{
			_huDecisionPed = ped;
			_huDecision = bucket;
			Log.Info("hands-up actions for ped=" + ped + " '" + CircleTitle + "': " + decision);
		}
		List<MoreItem> moreHu = new List<MoreItem>();
		AddOutfitExtras(moreHu, ped);
		if (moreHu.Count > 0)
		{
			SetMore(moreHu);
		}
	}

	private void AddOutfitExtras(List<MoreItem> more, int ped)
	{
		int now = Environment.TickCount;
		if (now - _oxAt > 2000 || now < _oxAt)
		{
			_oxAt = now;
			try
			{
				_oxItems = AppDomain.CurrentDomain.GetData("OutfitMod.v1.HandsUpExtras") as Func<int, string[]>;
				_oxAct = AppDomain.CurrentDomain.GetData("OutfitMod.v1.HandsUpExtraAct") as Action<int, int>;
			}
			catch
			{
				_oxItems = null;
				_oxAct = null;
			}
		}
		if (_oxItems == null || _oxAct == null || ped == 0)
		{
			return;
		}
		string[] items;
		try
		{
			items = _oxItems(ped);
		}
		catch (Exception ex)
		{
			Log.Dbg("outfit extras: " + ex.Message);
			_oxItems = null;
			return;
		}
		if (items == null)
		{
			return;
		}
		for (int i = 0; i < items.Length; i++)
		{
			string raw = items[i] ?? "";
			int bar = raw.LastIndexOf('|');
			string label = ((bar >= 0) ? raw.Substring(0, bar) : raw);
			bool on = bar < 0 || raw.Substring(bar + 1) != "0";
			int idx = i;
			Action<int, int> act = _oxAct;
			more.Add(new MoreItem
			{
				Label = label,
				Enabled = on,
				Action = delegate
				{
					try
					{
						act(ped, idx);
					}
					catch (Exception ex2)
					{
						Log.Error("outfit extra " + idx + ": " + ex2.Message);
					}
				}
			});
		}
	}

	private void AddCrewEscortExtras(List<MoreItem> more, int ped)
	{
		if (!PanelCrewEscortCore.Enabled || more == null)
		{
			return;
		}
		try
		{
			_s.ForEachOutfitExtra(ped, delegate(string label, bool on, Action act)
			{
				more.Add(new MoreItem
				{
					Label = label,
					Enabled = on,
					Action = act
				});
			});
		}
		catch
		{
		}
	}

	private void ShowHostageCircles(Hostage h, float dist)
	{
		if (_robTiedPed != 0 && Environment.TickCount - _robTiedAt >= RobTiedStandMs)
		{
			int rp = _robTiedPed;
			_robTiedPed = 0;
			Log.Info("[ROBTIED] stood up - rob now on ped " + rp);
			_s.RobHandsUp(rp);
		}
		CircleTitle = StateTitle(h);
		CircleAnchor = h.Ped;
		if (h.State == HostageState.Hanging || (h.State == HostageState.Dead && h.RopeId != 0))
		{
			ShowCircle("cut", "Cut rope", delegate
			{
				_s.CutHangRope(h);
			});
			if (h.State == HostageState.Dead && Cfg.CuffsEnabled && _s.BodyHasCuffs(h.Ped))
			{
				ShowCircle("takecuffs", "Take cuffs", delegate
				{
					_s.TakeCuffsFrom(h.Ped);
				});
			}
		}
		else if (h.State == HostageState.Dead)
		{
			if (Cfg.CuffsEnabled && _s.BodyHasCuffs(h.Ped))
			{
				ShowCircle("takecuffs", "Take cuffs", delegate
				{
					_s.TakeCuffsFrom(h.Ped);
				});
			}
		}
		else if (h.Grabbed)
		{
			ShowCircle("letgo", "Let go", delegate
			{
				_s.ReleaseGrab(h, "let go");
			});
			if (h.GrabMode == "shoot")
			{
				ShowCircle("shoot", "Shove forward", delegate
				{
					_s.ShoveFromRearGrapple(h);
				});
			}
		}
		else if (h.State == HostageState.Surrendered)
		{
			bool armedH = Cfg.BlockArmedCapture && N.HasWeaponInHand(h.Ped);
			ShowCircle("tie", "Tie hands", delegate
			{
				_s.Bind(h, _s.Now);
			}, !armedH);
			ShowShackle(h.Ped);
			ShowCuffCircle(h, !armedH);
			if (Cfg.GrabEnabled)
			{
				ShowCircle("grab", "Grab and lead", delegate
				{
					_s.StartGrab(h);
				}, !armedH);
				ShowCircle("shoot", "Grapple and shoot", delegate
				{
					_s.StartGrab(h, armed: true);
				}, !armedH);
			}
			ShowLeadCamp(h, !armedH);
			ShowCircle("shoo", "Tell him to run", delegate
			{
				_s.ShooAway(h.Ped);
			});
			bool gunH = ArmedAny(h.Ped);
			if (Cfg.DisarmEnabled && gunH)
			{
				ShowCircle("disarm", "Disarm", delegate
				{
					_s.Disarm(h);
				});
			}
			if (!_s.WasRobbed(h.Ped) && (!gunH || RobSeparate()))
			{
				ShowCircle("rob", "Rob him", delegate
				{
					_s.RobHandsUp(h.Ped);
				});
			}
			ShowRecruit(h.Ped);
			List<MoreItem> more = new List<MoreItem>();
			AddInterrogate(more, h);
			AddCrewEscortExtras(more, h.Ped);
			SetMore(more);
		}
		else if (h.State == HostageState.Bound)
		{
			ShowCircle("stop", "Stay put", delegate
			{
				_s.ApplyOrder(h, HostageOrder.Stop);
			});
			ShowShackle(h.Ped);
			ShowCircle("follow", "Walk prisoner behind you", delegate
			{
				_s.ApplyOrder(h, HostageOrder.Follow);
			});
			bool gpHideLie = GPanelCore.HideLieDown(GPanelCore.HideLieDownLeadCamp, tied: true);
			bool gpHideLead = GPanelCore.HideLeadCamp(GPanelCore.HideLieDownLeadCamp, tied: true);
			ShowLeadCamp(h, allowed: true, gpHideLead);
			if (!gpHideLie)
			{
				ShowCircle("lie", "Lie down", delegate
				{
					_s.ApplyOrder(h, HostageOrder.LieDown);
				});
			}
			try
			{
				string gpLine = GPanelCore.Line("G list", NemesisBridge.NameOf(h.Ped) ?? h.Label, h.Ped, gpHideLie, gpHideLead);
				if (GPanelCore.ShouldLog(_gpCircleLast, gpLine, _gpCircleLastAt, _s.Now))
				{
					_gpCircleLast = gpLine;
					_gpCircleLastAt = _s.Now;
					Log.Info(gpLine);
				}
			}
			catch
			{
			}
			ShowCircle("horse", "Get on horse", delegate
			{
				_s.ApplyOrder(h, HostageOrder.Mount);
			});
			if (Cfg.GrabEnabled && h.Order != HostageOrder.Mount)
			{
				ShowCircle("grab", "Grab and lead", delegate
				{
					_s.StartGrab(h);
				});
				ShowCircle("shoot", "Grapple and shoot", delegate
				{
					_s.StartGrab(h, armed: true);
				});
			}
			ShowCircle("shoo", "Release", delegate
			{
				_s.ReleaseOne(h, "prompt", flee: true);
			});
			ShowCuffCircle(h, h.Order != HostageOrder.Mount);
			if (Cfg.DisarmEnabled && ArmedAny(h.Ped))
			{
				ShowCircle("disarm", "Disarm", delegate
				{
					_s.Disarm(h);
				});
			}
			List<MoreItem> more2 = new List<MoreItem>();
			// 0.6.160 (Mike 13 Dec 12:59 #13 "I CANT BREAK THEM OUT OF THE KNEELING ANIMATION ONCE I ASK THEM TO GO INTO IT"): the
			// circle's More list had Kneel and Sit but no way back. A kneeling or sitting man gets "Stand up" first.
			if (h.Order == HostageOrder.Kneel || h.Order == HostageOrder.Sit)
			{
				more2.Add(new MoreItem
				{
					Label = "Stand up",
					Action = delegate
					{
						_s.ApplyOrder(h, HostageOrder.Stop);
					},
					Enabled = true
				});
			}
			more2.Add(new MoreItem
			{
				Label = "Kneel",
				Action = delegate
				{
					_s.ApplyOrder(h, HostageOrder.Kneel);
				},
				Enabled = true
			});
			more2.Add(new MoreItem
			{
				Label = "Sit",
				Action = delegate
				{
					_s.ApplyOrder(h, HostageOrder.Sit);
				},
				Enabled = true
			});
			more2.Add(new MoreItem
			{
				Label = "Walk ahead (gunpoint)",
				Action = delegate
				{
					_s.ApplyOrder(h, HostageOrder.WalkAhead);
				},
				Enabled = true
			});
			AddInterrogate(more2, h);
			if (RobTiedEnabled)
			{
				more2.Add(new MoreItem
				{
					Label = "Rob him",
					Action = delegate
					{
						Log.Info("[ROBTIED] rob tied standing ped " + h.Ped);
						_s.RobHandsUp(h.Ped);
					},
					Enabled = true
				});
			}
			if (HostageScript.ShowExecute0160)
			{
				more2.Add(new MoreItem
				{
					Label = "Execute: hang",
					Action = delegate
					{
						_s.TryHang(h);
					},
					Enabled = true
				});
			}
			if (HostageScript.ShowExecute0160)
			{
				more2.Add(new MoreItem
				{
					Label = "Execute: shoot",
					Action = delegate
					{
						_s.ArmShootExecution(h);
					},
					Enabled = true
				});
			}
			AddCrewEscortExtras(more2, h.Ped);
			ShowRecruit(h.Ped);
			SetMore(more2);
		}
		else if (h.State == HostageState.Hogtied)
		{
			ShowCircle("stop", "Stand up (hands tied)", delegate
			{
				_s.ApplyOrder(h, HostageOrder.Stop);
			});
			ShowCircle("cut", "Cut rope", delegate
			{
				_s.TryCutRopeNearby();
			});
			ShowCuffCircle(h, allowed: true);
			ShowRecruit(h.Ped);
			List<MoreItem> more3 = new List<MoreItem>();
			AddInterrogate(more3, h);
			if (RobTiedEnabled)
			{
				more3.Add(new MoreItem
				{
					Label = "Stand him up and rob him",
					Action = delegate
					{
						Log.Info("[ROBTIED] stand up + rob hogtied ped " + h.Ped);
						_s.ApplyOrder(h, HostageOrder.Stop);
						_robTiedPed = h.Ped;
						_robTiedAt = Environment.TickCount;
					},
					Enabled = true
				});
			}
			if (HostageScript.ShowExecute0160)
			{
				more3.Add(new MoreItem
				{
					Label = "Execute: hang",
					Action = delegate
					{
						_s.TryHang(h);
					},
					Enabled = true
				});
			}
			more3.Add(new MoreItem
			{
				Label = "Release (cut loose)",
				Action = delegate
				{
					_s.ReleaseOne(h, "prompt", flee: false);
				},
				Enabled = true
			});
			AddCrewEscortExtras(more3, h.Ped);
			SetMore(more3);
		}
	}

	private void ShowCuffCircle(Hostage h, bool allowed)
	{
		if (!Cfg.CuffsEnabled)
		{
			return;
		}
		if (h.MetalCuffs)
		{
			ShowCircle("cuff", "Uncuff", delegate
			{
				_s.UncuffHostage(h);
			}, allowed);
		}
		else
		{
			ShowCircle("cuff", "Cuff", delegate
			{
				_s.CuffHostage(h, "prompt");
			}, allowed && _s.CanCuff(h));
		}
	}

	private bool TryHelpVanillaDowned(int now, int player, Vector3 ppos)
	{
		if (!Cfg.VanillaPickupWins)
		{
			return false;
		}
		int ped = FindVanillaDownedPed(player, ppos);
		if (ped == 0)
		{
			_vanillaDownedPed = 0;
			_vanillaDownedSince = 0;
			return false;
		}
		if (Cfg.PromptDebounceMs > 0 && _vanillaDownedPed != 0 && _vanillaDownedPed != ped && _vanillaDownedSince != 0 && now - _vanillaDownedSince < Cfg.PromptDebounceMs && now >= _vanillaDownedSince)
		{
			return true;
		}
		if (_vanillaDownedPed != ped)
		{
			_vanillaDownedPed = ped;
			_vanillaDownedSince = now;
		}
		try
		{
			_s.HelpNativeCarry(ped);
		}
		catch
		{
		}
		if (now - _vanillaDownedLogAt >= 2000)
		{
			_vanillaDownedLogAt = now;
			int st = 0;
			try
			{
				st = N.CarriableState(ped);
			}
			catch
			{
			}
			Log.Info("vanilla-downed: ped=" + ped + " carriable=" + st + " - no Hostage circles, pick-up/hogtie left to vanilla");
		}
		return true;
	}

	private int FindVanillaDownedPed(int player, Vector3 ppos)
	{
		int aimed = AimedPed(player, ppos);
		if (aimed != 0 && IsVanillaDownedTarget(aimed, player, ppos))
		{
			return aimed;
		}
		if (_nearbyPed != 0 && N.Exists(_nearbyPed) && IsVanillaDownedTarget(_nearbyPed, player, ppos))
		{
			return _nearbyPed;
		}
		int down = 0;
		try
		{
			down = FindNearbyDowned(player, ppos);
		}
		catch
		{
		}
		if (down != 0 && IsVanillaDownedTarget(down, player, ppos))
		{
			return down;
		}
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && N.Exists(h.Ped) && !N.IsDead(h.Ped) && IsVanillaDownedTarget(h.Ped, player, ppos, h))
			{
				return h.Ped;
			}
		}
		return 0;
	}

	private bool IsVanillaDownedTarget(int ped, int player, Vector3 ppos, Hostage h = null)
	{
		if (ped == 0 || ped == player || !N.Exists(ped) || N.IsDead(ped) || !N.IsHuman(ped))
		{
			return false;
		}
		if (N.IsCarriedByAnyone(ped))
		{
			return false;
		}
		if (HostageScript.DistTo(ped, ppos) > Cfg.OrdersRadius + 0.5f)
		{
			return false;
		}
		if (h == null)
		{
			h = _s.Find(ped);
		}
		if (h != null && h.Grabbed)
		{
			return false;
		}
		if (h != null && !LieDownCore.TreatAsVanillaDowned(LieDownCore.Enabled, h.Order == HostageOrder.LieDown))
		{
			return false;
		}
		try
		{
			if (N.IsPlayerCarryingOrPickingUp(ped, player))
			{
				return false;
			}
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped))
			{
				return false;
			}
			if (h != null && h.State == HostageState.Hogtied)
			{
				return false;
			}
			if (N.IsPedInWrithe(ped) || N.IsRagdoll(ped))
			{
				return true;
			}
			int st = 0;
			try
			{
				st = N.CarriableState(ped);
			}
			catch
			{
			}
			if (st >= 3)
			{
				return true;
			}
			if (CantStandIsBody(ped))
			{
				return true;
			}
			if (Cfg.CarryUnconsciousPose)
			{
				bool lying = false;
				try
				{
					lying = !N.IsGettingUp(ped) && HoldUp.IsLying(ped);
				}
				catch
				{
				}
				if (lying)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool TryShowCarrySafe(int now, int player, Vector3 ppos)
	{
		int ped = FindCarrySafePed(player, ppos);
		// 0.6.146 (Mike 21:52): Raymond Jarrell, hogtied, was already Hostage 1 but 'Take hostage' kept coming back instead of
		// his hostage panel (Stand up / Cut rope / Interrogate...). A man who is already your hostage now gets his panel.
		if (ped != 0 && SkipTakenHostage0146)
		{
			Hostage taken = null;
			try
			{
				taken = _s.Find(ped);
			}
			catch
			{
			}
			if (taken != null && !taken.Finished)
			{
				if (_skipLog0146 != ped)
				{
					_skipLog0146 = ped;
					Log.Info("[TAKENPANEL] ped " + ped + " is already " + (taken.Shown ?? "your hostage") + " - Take hostage hidden, his hostage panel shows (0.6.146)");
				}
				ped = 0;
			}
		}
		if (ped == 0)
		{
			if (CarrySafe || _carrySafePed != 0)
			{
				CarrySafeOff("vanilla downed / no target");
			}
			return false;
		}
		CarrySafe = true;
		_carrySafePed = ped;
		_carrySafeFrames++;
		CircleAnchor = ped;
		CircleTitle = _s.Find(ped)?.Shown ?? NemesisBridge.NameOf(ped) ?? "Stranger";
		try
		{
			_s.HelpNativeCarry(ped);
		}
		catch
		{
		}
		ShowCircle("tie", "Take hostage", delegate
		{
			_s.TakeHogtiedAsHostage(ped);
		});
		if (now - _carrySafeLogAt >= 2000)
		{
			_carrySafeLogAt = now;
			Log.Info("carry-safe: ped=" + ped + " creates=" + _promptCreates + " toggles=" + _promptToggles + " frames=" + _carrySafeFrames + " (creates must stay flat)");
		}
		return true;
	}

	private int FindCarrySafePed(int player, Vector3 ppos)
	{
		int aimed = AimedPed(player, ppos);
		if (aimed != 0 && IsCarrySafeTarget(aimed, player, ppos))
		{
			return aimed;
		}
		Hostage nearest = null;
		float best = Cfg.OrdersRadius;
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && N.Exists(h.Ped) && !N.IsDead(h.Ped) && IsCarrySafeTarget(h.Ped, player, ppos, h))
			{
				float d = HostageScript.DistTo(h.Ped, ppos);
				if (d < best)
				{
					best = d;
					nearest = h;
				}
			}
		}
		if (nearest != null)
		{
			return nearest.Ped;
		}
		if (_nearbyPed != 0 && N.Exists(_nearbyPed) && IsCarrySafeTarget(_nearbyPed, player, ppos))
		{
			return _nearbyPed;
		}
		int down = 0;
		try
		{
			down = FindNearbyDowned(player, ppos);
		}
		catch
		{
		}
		if (down != 0 && IsCarrySafeTarget(down, player, ppos))
		{
			return down;
		}
		return 0;
	}

	private bool IsCarrySafeTarget(int ped, int player, Vector3 ppos, Hostage h = null)
	{
		if (ped == 0 || ped == player || !N.Exists(ped) || N.IsDead(ped) || !N.IsHuman(ped))
		{
			return false;
		}
		if (N.IsCarriedByAnyone(ped))
		{
			return false;
		}
		if (HostageScript.DistTo(ped, ppos) > Cfg.OrdersRadius + 0.5f)
		{
			return false;
		}
		if (h == null)
		{
			h = _s.Find(ped);
		}
		if (h != null && h.Grabbed)
		{
			return false;
		}
		try
		{
			if (N.IsPlayerCarryingOrPickingUp(ped, player))
			{
				return false;
			}
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped))
			{
				return HogtieTerminalCore.OfferTakeHostage(HogtieTerminalCore.Enabled, h != null);
			}
			if (h != null && h.State == HostageState.Hogtied)
			{
				return HogtieTerminalCore.OfferTakeHostage(HogtieTerminalCore.Enabled && h.VanillaHogtied, isOurHostage: true);
			}
			if (Cfg.CarrySafeOnlyWhenHogtied)
			{
				return false;
			}
			if (N.IsPedInWrithe(ped) || N.IsRagdoll(ped))
			{
				return true;
			}
			int st = 0;
			try
			{
				st = N.CarriableState(ped);
			}
			catch
			{
			}
			if (st >= 3)
			{
				return true;
			}
			if (CantStandIsBody(ped))
			{
				return true;
			}
			if (Cfg.CarryUnconsciousPose)
			{
				bool lying = false;
				try
				{
					lying = !N.IsGettingUp(ped) && HoldUp.IsLying(ped);
				}
				catch
				{
				}
				if (lying)
				{
					string q = "";
					try
					{
						q = HostageScript.WoundsQueryPublic(ped);
					}
					catch
					{
					}
					if (q.Length == 0 && h != null)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void SyncCarrySafeNative(int now)
	{
		if (!_circles.TryGetValue("tie", out var c) || c.Handle == 0)
		{
			return;
		}
		bool handsOff = false;
		try
		{
			handsOff = N.CarryHandsOff(_carrySafePed, N.PlayerPed());
		}
		catch
		{
		}
		if (!CarryRelease.TieNativeMayBeOn(c.Visible, handsOff))
		{
			if (handsOff)
			{
				CarrySafeOff("carried / dead");
				HideCircle(c);
			}
			else if (c.NativeOn)
			{
				NativeOff(c);
			}
			return;
		}
		if (!c.NativeOn)
		{
			try
			{
				N.PromptEnabled(c.Handle, on: true);
				N.PromptVisible(c.Handle, on: true);
			}
			catch
			{
			}
			c.NativeOn = true;
			c.Enabled = true;
			c.Accrued = 0;
			_promptToggles++;
			Log.Info("BUG-027 carry-safe: Take hostage native ON handle=" + c.Handle + " ped=" + _carrySafePed + " creates=" + _promptCreates + " toggles=" + _promptToggles);
		}
		JoinCarrySafeGroup(c, now);
		KatKeys.MarkInUse(c.Ctrl);
		if (GPromptRules.ShouldActivateGroup(Cfg.CarrySafeActivateGroup, c.NativeOn, c.Group, _ownGroup))
		{
			try
			{
				N.PromptSetActiveGroup(c.Group, string.IsNullOrEmpty(CircleTitle) ? " " : CircleTitle);
			}
			catch
			{
			}
			if (_carrySafeActLogPed != _carrySafePed)
			{
				_carrySafeActLogPed = _carrySafePed;
				Log.Info("0.6.54 carry-safe: lock-on group g=" + c.Group + " activated each frame for Take hostage ped=" + _carrySafePed);
			}
		}
		bool active = PromptDraw.IsActive(c.Handle);
		if (_carrySafeFallback.Tick(Cfg.GPromptTextFallback, c.NativeOn && c.Visible, active, KatKeys.MayFire(c.Handle), now, Cfg.PromptTextFallbackMs))
		{
			float prog = ((c.HoldMs > 0) ? Math.Max(0f, Math.Min(1f, (float)c.Accrued / (float)c.HoldMs)) : 0f);
			Draw.DrawSingle("Hold " + PromptDraw.KeyOf(c.Ctrl) + ": " + (c.Text ?? "Take hostage"), c.Enabled, prog, force: true);
		}
		if (_carrySafeFallback.JustOn)
		{
			Log.Info("0.6.54 carry-safe: Take hostage native prompt not active after " + Cfg.PromptTextFallbackMs + " ms - white fallback line ON ped=" + _carrySafePed);
		}
		else if (_carrySafeFallback.JustOff)
		{
			Log.Info("0.6.54 carry-safe: Take hostage native prompt active again - white fallback line OFF");
		}
	}

	private void JoinCarrySafeGroup(Circle c, int now)
	{
		if (c == null || c.Handle == 0 || _carrySafePed == 0)
		{
			return;
		}
		int g = 0;
		try
		{
			g = PromptDraw.TargetGroup(_carrySafePed);
		}
		catch
		{
		}
		if (g == 0)
		{
			if (now - _carrySafeGroupLogAt >= 2000)
			{
				_carrySafeGroupLogAt = now;
				Log.Info("BUG-027 carry-safe: Take hostage ON but no lock-on group yet ped=" + _carrySafePed);
			}
		}
		else
		{
			if (c.Group == g)
			{
				return;
			}
			try
			{
				if (c.Group != 0 && c.Group != g)
				{
					try
					{
						N.PromptRemoveGroup(c.Handle, c.Group);
					}
					catch
					{
					}
				}
				N.PromptSetGroupTab0(c.Handle, g);
				c.Group = g;
				Log.Info("BUG-027 carry-safe: Take hostage joined lock-on group g=" + g + " ped=" + _carrySafePed);
			}
			catch (Exception ex)
			{
				Log.Error("BUG-027 carry-safe group join: " + ex.Message);
			}
		}
	}

	private void TickCarrySafeInput(int now, int dt)
	{
		if (!_circles.TryGetValue("tie", out var c) || !c.Visible || c.Action == null || !CarrySafe || _carrySafePed == 0)
		{
			return;
		}
		if (!KatKeys.MayFire(c.Handle))
		{
			c.Accrued = 0;
			return;
		}
		bool fired = false;
		string how = "game prompt";
		if (c.Hold)
		{
			if (N.PromptHoldCompleted(c.Handle))
			{
				fired = true;
			}
			else if (N.ControlPressed(c.Ctrl) || N.DisabledPressed(c.Ctrl))
			{
				c.Accrued += dt;
				if (c.HoldMs > 0 && c.Accrued >= c.HoldMs + 80)
				{
					fired = true;
					how = "own timer";
				}
			}
			else
			{
				c.Accrued = 0;
			}
		}
		else if (N.PromptStandardCompleted(c.Handle) || N.DisabledJustPressed(c.Ctrl))
		{
			fired = true;
			how = "key";
		}
		if (!fired)
		{
			return;
		}
		Log.Info("carry-safe: 'Take hostage' fired via " + how + " ped=" + _carrySafePed);
		Action a = c.Action;
		HideAllCircles();
		CarrySafe = false;
		_waitRelease = true;
		_cooldownUntil = now + 350;
		_nextScan = now;
		try
		{
			a?.Invoke();
		}
		catch (Exception ex)
		{
			Log.Error("carry-safe Take hostage: " + ex);
		}
	}

	private bool TryShowBodyStack(int now, int player, Vector3 ppos)
	{
		if (player == 0)
		{
			return false;
		}
		int ped = PickBodyStackPed(player, ppos);
		if (ped == 0)
		{
			return false;
		}
		Hostage h = _s.Find(ped);
		if (h != null && h.Grabbed)
		{
			return false;
		}
		bool canCarry = !N.IsPlayerCarryingOrPickingUp(ped, player);
		try
		{
			if (N.IsCarryingSomething(player))
			{
				canCarry = false;
			}
		}
		catch
		{
		}
		CircleAnchor = ped;
		CircleTitle = h?.Shown ?? NemesisBridge.NameOf(ped) ?? "Stranger";
		bool outCold = false;
		try
		{
			outCold = N.TaskStatus(ped, 17943510727269112360uL) != 7 || (N.CarriableState(ped) >= 3 && !N.IsHogtied(ped) && !N.IsPedInWrithe(ped));
		}
		catch
		{
		}
		if (!outCold && Cfg.BodyStateGates && HostageScript.WoundsOut(ped, out var _))
		{
			outCold = true;
		}
		try
		{
			_s.WritheWithheldNote(ped, outCold);
		}
		catch
		{
		}
		if (!_s.WasRobbed(ped) && !outCold && Cfg.BodyRobPrompt)
		{
			ShowCircle("bodyrob", "Rob", delegate
			{
				_s.RobHandsUp(ped);
			});
		}
		bool canAsk = h != null || _s.CanStartCaptureSilently();
		if (!outCold)
		{
			ShowCircle("bodyint", "Interrogate", delegate
			{
				Hostage hostage = _s.Find(ped) ?? _s.TrackFromPrompt(ped);
				if (hostage != null)
				{
					_s.Interrogate(hostage, "body-stack");
				}
			}, canAsk);
		}
		try
		{
			_s.HelpNativeCarry(ped);
		}
		catch
		{
		}
		if (_shownCircles.Contains("bodyrob") || _shownCircles.Contains("bodyint"))
		{
			bool hog = false;
			bool rag = false;
			int cst = 0;
			try
			{
				hog = N.IsHogtied(ped);
			}
			catch
			{
			}
			try
			{
				rag = N.IsRagdoll(ped);
			}
			catch
			{
			}
			try
			{
				cst = N.CarriableState(ped);
			}
			catch
			{
			}
			bool vanillaPickUp = GPromptRules.VanillaPickUpOffered(canCarry, N.IsCarriedByAnyone(ped), hog, rag, cst);
			int lockGroup = 0;
			if (vanillaPickUp)
			{
				try
				{
					lockGroup = PromptDraw.TargetGroup(ped);
				}
				catch
				{
				}
			}
			string mode = GPromptRules.BodyStackGroup(Cfg.BodyStackYieldPickUp, vanillaPickUp, lockGroup, _ownGroup);
			if (mode == "shared")
			{
				JoinWoundsStack(ped);
				SetBodyPriorities();
			}
			else if (mode == "lockon")
			{
				JoinLockOnStack(ped, lockGroup, now);
				SetBodyPriorities();
			}
			else
			{
				string[] array = new string[2] { "bodyrob", "bodyint" };
				foreach (string id in array)
				{
					if (_circles.TryGetValue(id, out var c0))
					{
						HideCircle(c0);
						_shownCircles.Remove(id);
					}
				}
			}
			if (_yieldLogPed != ped || _yieldLogMode != mode)
			{
				_yieldLogPed = ped;
				_yieldLogMode = mode;
				Log.Info("[PICKUPYIELD] body stack ped=" + ped + " vanillaPickUp=" + (vanillaPickUp ? 1 : 0) + " (hogtied=" + (hog ? 1 : 0) + " ragdoll=" + (rag ? 1 : 0) + " carriable=" + cst + ") lockGroup=" + lockGroup + " -> " + mode);
			}
		}
		return true;
	}

	private void JoinLockOnStack(int ped, int group, int now)
	{
		bool any = false;
		string[] array = new string[2] { "bodyrob", "bodyint" };
		foreach (string id in array)
		{
			if (_circles.TryGetValue(id, out var c) && c.Handle != 0 && _shownCircles.Contains(id))
			{
				if (c.Group != group)
				{
					MoveCircle(c, group, 0);
				}
				any = true;
			}
		}
		if (!any || !GPromptRules.ShouldActivateGroup(cfgOn: true, nativeOn: true, group, _ownGroup))
		{
			return;
		}
		try
		{
			N.PromptSetActiveGroup(group, string.IsNullOrEmpty(CircleTitle) ? " " : CircleTitle);
		}
		catch
		{
		}
	}

	private int PickBodyStackPed(int player, Vector3 ppos)
	{
		int aimed = AimedPed(player, ppos);
		if (aimed != 0 && IsBodyStackTarget(aimed, player, ppos))
		{
			return aimed;
		}
		Hostage nearest = null;
		float best = Cfg.OrdersRadius;
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && N.Exists(h.Ped) && !N.IsDead(h.Ped) && IsBodyStackTarget(h.Ped, player, ppos, h))
			{
				float d = HostageScript.DistTo(h.Ped, ppos);
				if (d < best)
				{
					best = d;
					nearest = h;
				}
			}
		}
		if (nearest != null)
		{
			return nearest.Ped;
		}
		if (_nearbyPed != 0 && N.Exists(_nearbyPed) && IsBodyStackTarget(_nearbyPed, player, ppos))
		{
			return _nearbyPed;
		}
		int down = 0;
		try
		{
			down = FindNearbyDowned(player, ppos);
		}
		catch
		{
		}
		if (down != 0 && IsBodyStackTarget(down, player, ppos))
		{
			return down;
		}
		return 0;
	}

	private bool IsBodyStackTarget(int ped, int player, Vector3 ppos, Hostage h = null)
	{
		if (ped == 0 || ped == player || !N.Exists(ped) || N.IsDead(ped) || !N.IsHuman(ped))
		{
			return false;
		}
		if (N.IsCarriedByAnyone(ped))
		{
			return false;
		}
		if (HostageScript.DistTo(ped, ppos) > Math.Max(Cfg.ProximityCaptureRadius, 2.6f) && (h == null || !h.Grabbed))
		{
			return false;
		}
		if (h == null)
		{
			h = _s.Find(ped);
		}
		if (h != null && h.Grabbed)
		{
			return true;
		}
		if (h != null && (h.State == HostageState.Hogtied || h.Order == HostageOrder.LieDown))
		{
			return true;
		}
		try
		{
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped) || N.IsPedInWrithe(ped) || N.IsRagdoll(ped) || N.IsGettingUp(ped))
			{
				return true;
			}
			int st = 0;
			try
			{
				st = N.CarriableState(ped);
			}
			catch
			{
			}
			if (st >= 3)
			{
				return true;
			}
			if (CantStandIsBody(ped))
			{
				return true;
			}
			if (N.IsBeingGrappled(ped) && N.Grappler(ped) == player)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void JoinWoundsStack(int ped)
	{
		int group = 4931924;
		try
		{
			if (AppDomain.CurrentDomain.GetData("KATHETO.BodyStack.v1") is IDictionary d)
			{
				object g = d["group"];
				object p = d["ped"];
				if (g is int gi && gi != 0 && p is int pi && (pi == 0 || pi == ped))
				{
					group = gi;
				}
			}
		}
		catch
		{
		}
		bool any = false;
		string[] array = new string[3] { "bodyrob", "bodyint", "bodytie" };
		foreach (string id in array)
		{
			if (_circles.TryGetValue(id, out var c) && c.Handle != 0 && _shownCircles.Contains(id))
			{
				MoveCircle(c, group, 0);
				any = true;
			}
		}
		if (!any)
		{
			return;
		}
		try
		{
			N.PromptSetActiveGroup(group, " ");
		}
		catch
		{
		}
	}

	private void SetBodyPriorities()
	{
		try
		{
			if (_circles.TryGetValue("bodyrob", out var r) && r.Handle != 0)
			{
				N.PromptPriority(r.Handle, 3);
			}
			if (_circles.TryGetValue("bodyint", out var i) && i.Handle != 0)
			{
				N.PromptPriority(i.Handle, 2);
			}
			if (_circles.TryGetValue("bodytie", out var t) && t.Handle != 0)
			{
				N.PromptPriority(t.Handle, 4);
			}
		}
		catch
		{
		}
	}

	private void AddInterrogate(List<MoreItem> more, Hostage h)
	{
		if (Cfg.InterrogateCircle && NemesisInterrogate.Available(Cfg))
		{
			N.PlayerPed();
			bool ok = h != null && h.Ped != 0 && N.Exists(h.Ped) && !N.IsDead(h.Ped);
			more.Insert(0, new MoreItem
			{
				Label = "Interrogate",
				Action = delegate
				{
					_s.Interrogate(h, "prompt");
				},
				Enabled = ok
			});
		}
	}

	private static string StateTitle(Hostage h)
	{
		string i = NemesisBridge.NameOf(h.Ped);
		if (!string.IsNullOrEmpty(i))
		{
			return i;
		}
		return h.Label;
	}

	private void SetMore(List<MoreItem> items)
	{
		if (items != null && _lockGroup == 0)
		{
			int j = Math.Min(items.Count, _page2Count);
			for (int i = 0; i < j; i++)
			{
				MoreItem it = items[i];
				ShowCircle("p2_" + i, it.Label, it.Action, it.Enabled);
			}
			if (items.Count > _page2Count)
			{
				Log.Dbg("page 2 has " + items.Count + " items but only " + _page2Count + " slots");
			}
		}
	}

	private void GInteractFill(Vector3 ppos, float maxDist)
	{
		_gnCands.Clear();
		float heading = 0f;
		try
		{
			heading = N.Heading(N.PlayerPed());
		}
		catch
		{
		}
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && (h.State == HostageState.Surrendered || h.State == HostageState.Bound || h.State == HostageState.Hogtied || h.State == HostageState.Hanging || h.State == HostageState.Dead) && !h.HogtieWanted && h.Ped != 0 && N.Exists(h.Ped) && !Carried(h.Ped))
			{
				Vector3 vector = N.Coords(h.Ped);
				float dx = vector.X - ppos.X;
				float dy = vector.Y - ppos.Y;
				float dz = vector.Z - ppos.Z;
				float d = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
				if (!(d > maxDist))
				{
					_gnCands.Add(new GInteractCore.Cand
					{
						Id = h.Ped,
						Dist = d,
						AngleDeg = GInteractCore.AngleDeg(heading, dx, dy),
						Label = h.Label
					});
				}
			}
		}
	}

	private Hostage GInteractPick(Vector3 ppos)
	{
		float radius = GInteractCore.ClampRadius(GInteractCore.Radius);
		GInteractFill(ppos, radius);
		int i = GInteractCore.Pick(_gnCands, radius, GInteractCore.ClampFront(GInteractCore.FrontDeg), GInteractCore.CloseM);
		if (i < 0)
		{
			return null;
		}
		int ped = _gnCands[i].Id;
		foreach (Hostage h in _s.List)
		{
			if (!h.Finished && h.Ped == ped)
			{
				return h;
			}
		}
		return null;
	}

	private void GInteractNoneTick(int now)
	{
		if (!GInteractCore.NoLockOn || !GInteractCore.ShowReason)
		{
			return;
		}
		bool down = false;
		try
		{
			down = N.ControlPressed(_cycCtrl) || N.DisabledPressed(_cycCtrl);
		}
		catch
		{
		}
		if (!down)
		{
			_gnDownAt = 0;
			_gnFired = false;
		}
		else if (_gnDownAt == 0)
		{
			_gnDownAt = ((now == 0) ? 1 : now);
		}
		else
		{
			if (_gnFired || now - _gnDownAt < Math.Max(Cfg.CycleHoldMs, 250))
			{
				return;
			}
			_gnFired = true;
			if (GInteractCore.CooldownOver(now, _gnNextAt))
			{
				float radius = GInteractCore.ClampRadius(GInteractCore.Radius);
				string why = null;
				try
				{
					GInteractFill(N.Coords(N.PlayerPed()), GInteractCore.HintRange);
					why = GInteractCore.Reason(GInteractCore.NoLockOn, GInteractCore.ShowReason, _gnCands, radius, GInteractCore.HintRange);
				}
				catch
				{
				}
				if (why != null)
				{
					_gnNextAt = now + GInteractCore.ReasonCooldownMs;
					Log.Info("[GINTERACT] hold G, no orders on screen: " + why);
					_s.Hint(why);
				}
			}
		}
	}

	private void CycLineShow(string text, bool enabled, int holdMs, float progress = 0f)
	{
		_cycShownTick = true;
		try
		{
			if (_cycP != 0 && (_cycPCtrl != _cycCtrl || _cycPHoldMs != holdMs || !N.PromptValid(_cycP)))
			{
				CycLineDelete();
			}
			if (_cycP == 0)
			{
				_cycP = N.PromptBegin();
				N.PromptControl(_cycP, _cycCtrl);
				SetText(_cycP, text, registering: true);
				N.PromptHoldMode(_cycP, holdMs);
				N.PromptEnd(_cycP);
				KatKeys.SetCycler(_cycP, on: true);
				_cycPCtrl = _cycCtrl;
				_cycPHoldMs = holdMs;
				_cycPText = text;
				_cycPOn = false;
				_cycPEnabled = !enabled;
				Log.Info("hub P1: G list is a native prompt (handle " + _cycP + ", " + PromptDraw.KeyOf(_cycCtrl) + ", hold " + holdMs + " ms)");
			}
			if (text != _cycPText)
			{
				SetText(_cycP, text);
				_cycPText = text;
			}
			if (enabled != _cycPEnabled)
			{
				N.PromptEnabled(_cycP, enabled);
				_cycPEnabled = enabled;
			}
			KatKeys.MarkInUse(_cycCtrl);
			if (!_cycPOn)
			{
				N.PromptRestart(_cycP);
				N.PromptVisible(_cycP, on: true);
				_cycPOn = true;
			}
			if (_cycFallback.Tick(Cfg.GPromptTextFallback, _cycPOn, PromptDraw.IsActive(_cycP), KatKeys.MayFire(_cycP), _s.Now, Cfg.PromptTextFallbackMs))
			{
				Draw.DrawSingle("Hold " + PromptDraw.KeyOf(_cycCtrl) + ": " + text, enabled, progress, force: true);
			}
			if (_cycFallback.JustOn)
			{
				Log.Info("0.6.54 G list: native prompt not active after " + Cfg.PromptTextFallbackMs + " ms - white fallback line ON");
			}
			else if (_cycFallback.JustOff)
			{
				Log.Info("0.6.54 G list: native prompt active again - white fallback line OFF");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("cycle line: " + ex.Message);
		}
	}

	private void CycLineRestart()
	{
		try
		{
			if (_cycP != 0)
			{
				N.PromptRestart(_cycP);
			}
		}
		catch
		{
		}
	}

	internal void CycLineEnd()
	{
		if (!_cycShownTick && _cycP != 0)
		{
			CycLineDelete();
		}
		_cycShownTick = false;
	}

	private void CycLineDelete()
	{
		_cycFallback.Reset();
		try
		{
			if (_cycP != 0)
			{
				N.PromptVisible(_cycP, on: false);
				N.PromptDelete(_cycP);
			}
		}
		catch
		{
		}
		_cycP = 0;
		_cycPOn = false;
		_cycPText = null;
	}

	private string GroupTitle(int now)
	{
		if (!string.IsNullOrEmpty(HoldUpTitle) && now - HoldUpTitleAt >= 0 && now - HoldUpTitleAt < 250)
		{
			return HoldUpTitle;
		}
		return CircleTitle ?? "Hostage";
	}

	public PromptControls(HostageScript s)
	{
		_s = s;
		Current = this;
	}

	internal static uint Joaat(string s)
	{
		uint num = 0u;
		byte[] bytes = Encoding.UTF8.GetBytes(s.ToLowerInvariant());
		foreach (byte b in bytes)
		{
			num += b;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	private static uint Ctl(string name)
	{
		if (name != null && (name.Trim().Equals("None", StringComparison.OrdinalIgnoreCase) || name.Trim().Equals("off", StringComparison.OrdinalIgnoreCase)))
		{
			return 0u;
		}
		if (!string.IsNullOrWhiteSpace(name))
		{
			return Joaat(name.Trim());
		}
		return 0u;
	}

	private IntPtr Str(string text)
	{
		if (_strings.TryGetValue(text, out var value))
		{
			return value;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text + "\0");
		value = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, value, bytes.Length);
		_strings[text] = value;
		return value;
	}

	private void SetText(int prompt, string text, bool registering = false)
	{
		if (prompt == 0 || (!registering && !N.PromptValid(prompt)))
		{
			Log.Dbg("SetText: prompt " + prompt + " not valid, skipped");
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = " ";
		}
		if (text.Length > 90)
		{
			text = text.Substring(0, 90);
		}
		if (_literal == IntPtr.Zero)
		{
			_literal = Str("LITERAL_STRING");
		}
		ulong num = N.VarString(_literal, Str(text));
		if (num == 0L)
		{
			Log.Dbg("VAR_STRING returned null for '" + text + "'");
		}
		else
		{
			N.PromptText(prompt, num);
		}
	}

	private int Register(string text, int holdMs, uint ctrl)
	{
		int num = N.PromptBegin();
		N.PromptControl(num, ctrl);
		SetText(num, text, registering: true);
		N.PromptHoldMode(num, holdMs);
		N.PromptPriority(num, 3);
		N.PromptTransport(num, 1);
		N.PromptEnd(num);
		N.PromptVisible(num, on: false);
		N.PromptEnabled(num, on: false);
		return num;
	}

	private void EnsureRegistered()
	{
		if (_registered || _failed)
		{
			return;
		}
		try
		{
			_primary = Ctl(Cfg.PromptControl);
			if (_primary == 0 || _primary == Joaat("INPUT_CONTEXT_Y"))
			{
				if (_primary != 0)
				{
					Log.Info("PromptControl=INPUT_CONTEXT_Y (E) ignored: E is the game's Rob. Orders uses G.");
				}
				_primary = Joaat("INPUT_INTERACT_OPTION1");
			}
			_fallback = 0u;
			_next = Ctl(Cfg.OrderNextControl);
			_prev = Ctl(Cfg.OrderPrevControl);
			_nextAlt = Ctl(Cfg.OrderNextControlAlt);
			_prevAlt = Ctl(Cfg.OrderPrevControlAlt);
			if (_primary == 0)
			{
				_primary = Joaat("INPUT_INTERACT_OPTION1");
			}
			_option = Ctl(Cfg.OptionControl);
			if (_option == 0)
			{
				_option = Joaat("INPUT_INTERACT_OPTION1");
			}
			_optionKey = KeyName(Cfg.OptionControl);
			_literal = Str("LITERAL_STRING");
			_capture = Register("Take hostage", Cfg.CaptureHoldMs, _option);
			_orders = Register("Orders", Cfg.OrdersHoldMs, _primary);
			_capS.Ctrl = _option;
			_ordS.Ctrl = _primary;
			_eKey = Joaat("INPUT_CONTEXT_Y");
			_handsUp = N.PromptBegin();
			N.PromptControl(_handsUp, _eKey);
			SetText(_handsUp, "Hands Up", registering: true);
			N.PromptStandardMode(_handsUp, releaseMode: false);
			N.PromptPriority(_handsUp, 3);
			N.PromptTransport(_handsUp, 1);
			N.PromptEnd(_handsUp);
			N.PromptVisible(_handsUp, on: false);
			N.PromptEnabled(_handsUp, on: false);
			_huS.Ctrl = _eKey;
			_registered = true;
			Log.Info("Prompts registered: capture=" + _capture + " (valid=" + N.PromptValid(_capture) + ", " + Cfg.OptionControl + " 0x" + _option.ToString("X8") + ") orders=" + _orders + " (valid=" + N.PromptValid(_orders) + ", " + Cfg.PromptControl + " 0x" + _primary.ToString("X8") + ", fallback " + Cfg.PromptFallbackControl + ")");
		}
		catch (Exception ex)
		{
			_failed = true;
			Log.Error("Prompt registration failed, prompts off: " + ex);
		}
	}

	public void Tick(int now)
	{
		EnsureRegistered();
		if (!_registered)
		{
			return;
		}
		if (Cfg.UseCirclePrompts)
		{
			TickCircles(now);
		}
		int num = ((_lastFrame != 0) ? (now - _lastFrame) : 0);
		if (num < 0 || num > 250)
		{
			num = 0;
		}
		_lastFrame = now;
		try
		{
			UpdateHandsUp();
		}
		catch (Exception ex2)
		{
			Log.Dbg("hands-up prompt: " + ex2.Message);
		}
		if ((_listOpen || _huListPed != 0) && !WoundsBridge.MenuOpen())
		{
			ReadScroll(now);
		}
		if (_capS.Visible && N.PromptHoldCompleted(_capture))
		{
			Log.Dbg("capture prompt: hold completed (game prompt)");
			Fire(_capS, now);
			return;
		}
		if (_capS.Visible && !_waitRelease && KatKeys.MayFire(_capture))
		{
			if (N.ControlPressed(_capS.Ctrl))
			{
				_holdMs += num;
				if (_holdMs >= Cfg.CaptureHoldMs)
				{
					_holdMs = 0;
					Log.Dbg("capture prompt: hold completed (own timer)");
					Fire(_capS, now);
					return;
				}
			}
			else
			{
				_holdMs = 0;
			}
			if (PromptDraw.HubLegacyText && Cfg.ShowOptionText && !Cfg.UseCirclePrompts && !N.PromptIsActive(_capture))
			{
				DrawOptionText(_capS.Text);
			}
		}
		else
		{
			_holdMs = 0;
		}
		if (_ordS.Visible && N.PromptHoldCompleted(_orders))
		{
			_ordHoldMs = 0;
			Fire(_ordS, now);
			return;
		}
		if (_ordS.Visible && !_waitRelease && KatKeys.MayFire(_orders))
		{
			if (N.ControlPressed(_ordS.Ctrl) || N.DisabledPressed(_ordS.Ctrl))
			{
				_ordHoldMs += num;
				if (_ordHoldMs >= Cfg.OrdersHoldMs + 100)
				{
					_ordHoldMs = 0;
					Log.Dbg("orders prompt: hold completed (own timer)");
					Fire(_ordS, now);
					return;
				}
			}
			else
			{
				_ordHoldMs = 0;
			}
			if (PromptDraw.HubLegacyText && Cfg.ShowOptionText && !Cfg.UseCirclePrompts && !N.PromptIsActive(_orders))
			{
				try
				{
					string caption = "Hold G: " + (_ordS.Text ?? "Orders");
					if (_ordText == null)
					{
						_ordText = new TextElement(caption, new PointF(0f, 0f), 0.42f, Color.White, Alignment.Center, shadow: true, outline: true);
					}
					_ordText.Caption = caption;
					_ordText.Position = new PointF(960f, 907.19995f);
					_ordText.Draw();
				}
				catch
				{
				}
			}
		}
		else
		{
			_ordHoldMs = 0;
		}
		try
		{
			int entity = (AnyOwnCircleVisible() ? CircleAnchor : (_ordS.Visible ? _ordS.Target : (_capS.Visible ? _capS.Target : (_huS.Visible ? _huS.Target : 0))));
			int player = N.PlayerPed();
			if (entity != 0 && (!N.Exists(entity) || N.IsPlayerCarryingOrPickingUp(entity, player)))
			{
				HideAll();
				N.ReleasePlayerControl();
				entity = 0;
			}
			if (!CarrySafe && !VanillaDowned)
			{
				Draw.Frame(now, entity, GroupTitle(now));
			}
			else
			{
				foreach (Circle c in _circles.Values)
				{
					if (c.Handle != 0)
					{
						Draw.Hide(c.Handle);
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (_lastAmbientLog == 0 || now - _lastAmbientLog > 2000)
			{
				_lastAmbientLog = now;
				Log.Dbg("prompt frame failed (" + ex.GetType().Name + ": " + ex.Message + ")");
			}
		}
		if (now >= _nextScan || now < _nextScan - 5000)
		{
			_nextScan = now + Cfg.PromptScanIntervalMs;
			Evaluate(now);
		}
	}

	private void ReadScroll(int now)
	{
		if (_next != 0)
		{
			N.DisableControl(_next);
		}
		if (_prev != 0)
		{
			N.DisableControl(_prev);
		}
		if (_nextAlt != 0)
		{
			N.DisableControl(_nextAlt);
		}
		if (_prevAlt != 0)
		{
			N.DisableControl(_prevAlt);
		}
		bool rn = KatKeys.RawDown(Cfg.OrderNextKeyVk);
		bool rp = KatKeys.RawDown(Cfg.OrderPrevKeyVk);
		bool rnEdge = rn && !_rawNextDown;
		bool rpEdge = rp && !_rawPrevDown;
		_rawNextDown = rn;
		_rawPrevDown = rp;
		if (_items != null && _items.Count != 0)
		{
			bool flag = (_next != 0 && N.DisabledJustPressed(_next)) || (_nextAlt != 0 && N.DisabledJustPressed(_nextAlt)) || rnEdge;
			bool flag2 = (_prev != 0 && N.DisabledJustPressed(_prev)) || (_prevAlt != 0 && N.DisabledJustPressed(_prevAlt)) || rpEdge;
			if (flag != flag2)
			{
				_index = (_index + (flag ? 1 : (-1)) + _items.Count) % _items.Count;
				_listTimeoutAt = now + Cfg.OrderListTimeoutMs;
				ShowOrderItem();
			}
		}
	}

	private void Fire(Shown sh, int now)
	{
		Action action = sh.Action;
		HideAll();
		_waitRelease = true;
		_cooldownUntil = now + 350;
		_nextScan = now;
		if (action == null)
		{
			return;
		}
		try
		{
			action();
		}
		catch (Exception ex)
		{
			Log.Error("prompt action: " + ex);
		}
	}

	private void Evaluate(int now)
	{
		_huShown = false;
		EvaluateInner(now);
		if (!_huShown && _huListPed != 0)
		{
			_huListPed = 0;
			if (!_listOpen)
			{
				_items = null;
			}
		}
	}

	private void EvaluateInner(int now)
	{
		int num = N.PlayerPed();
		if (num == 0 || N.IsDead(num) || !N.IsOnFoot(num) || N.IsPedInWrithe(num) || N.IsIncapacitated(num) || N.IsFatallyInjured(num) || DownedBridge.PlayerDowned(now))
		{
			CloseList();
			HideAll();
			HideAllCircles();
			return;
		}
		if (_waitRelease)
		{
			if (N.ControlPressed(_primary) || (_fallback != 0 && N.ControlPressed(_fallback)) || N.ControlPressed(_option) || AnyCircleHeld())
			{
				HideAll();
				HideAllCircles();
				return;
			}
			_waitRelease = false;
		}
		if (now < _cooldownUntil)
		{
			HideAll();
			HideAllCircles();
			return;
		}
		if (Cfg.UseCirclePrompts)
		{
			Hide(_capture, _capS);
			Hide(_orders, _ordS);
			EvaluateCircles(now, num);
			return;
		}
		Vector3 vector = N.Coords(num);
		if (_listOpen)
		{
			Hostage listFor = _listFor;
			if (listFor == null || listFor.Finished || !N.Exists(listFor.Ped) || N.IsDead(listFor.Ped) || (listFor.State != HostageState.Surrendered && listFor.State != HostageState.Bound && listFor.State != HostageState.Hogtied) || !(HostageScript.DistTo(listFor.Ped, vector) <= Cfg.OrdersRadius + 2f) || now >= _listTimeoutAt || (N.IsFreeAiming() && !listFor.Grabbed && listFor.State != HostageState.Surrendered))
			{
				CloseList();
			}
			else
			{
				if (listFor.State != _itemsState || listFor.Order != _itemsOrder)
				{
					RebuildItems(keepSelection: true);
				}
				if (_items.Count != 0)
				{
					Hide(_capture, _capS);
					ShowOrderItem();
					return;
				}
				CloseList();
			}
		}
		int num2 = AimedPed(num, vector);
		HoldUp holdUpMgr = _s.HoldUpMgr;
		if (num2 != 0 && Carried(num2))
		{
			CloseList();
			HideAll();
			return;
		}
		if (num2 != 0)
		{
			Hostage hostage = _s.Find(num2);
			float num3 = HostageScript.DistTo(num2, vector);
			if (hostage != null)
			{
				if (hostage.State == HostageState.Surrendered && num3 <= Cfg.OrdersRadius + 1f)
				{
					if (!_listOpen || _listFor != hostage)
					{
						_listFor = hostage;
						_listOpen = true;
						_index = 0;
						RebuildItems(keepSelection: false);
					}
					_listTimeoutAt = now + Cfg.OrderListTimeoutMs;
					if (_items != null && _items.Count > 0)
					{
						Hide(_capture, _capS);
						ShowOrderItem();
						return;
					}
				}
				HideAll();
			}
			else if (holdUpMgr != null && holdUpMgr.IsHandsUpStanding(num2))
			{
				ShowHandsUpList(num2, num3 <= Cfg.TieDistance, num2);
			}
			else if (holdUpMgr == null && _s.CanStartCaptureSilently() && !N.IsDead(num2) && !N.IsFatallyInjured(num2))
			{
				bool close = num3 <= Cfg.TieDistance;
				int ped2 = num2;
				Show(_capture, _capS, close ? "Tie hands" : "Hold up", num2, delegate
				{
					_s.CaptureFromPrompt(ped2, close);
				}, allowFallback: false);
				Hide(_orders, _ordS);
			}
			else
			{
				HideAll();
			}
			return;
		}
		int num4 = holdUpMgr?.NearestSurrendered(vector, Cfg.OrdersRadius) ?? 0;
		if (num4 != 0 && Carried(num4))
		{
			num4 = 0;
		}
		if (num4 != 0)
		{
			ShowHandsUpList(num4, HostageScript.DistTo(num4, vector) <= Cfg.TieDistance, 0);
			return;
		}
		if (_huListPed != 0)
		{
			_huListPed = 0;
			_items = null;
		}
		Hostage hostage2 = null;
		float num5 = Cfg.OrdersRadius;
		foreach (Hostage item in _s.List)
		{
			if (!item.Finished && (item.State == HostageState.Surrendered || item.State == HostageState.Bound || item.State == HostageState.Hogtied) && !item.HogtieWanted)
			{
				float num6 = HostageScript.DistTo(item.Ped, vector);
				if (num6 <= num5)
				{
					num5 = num6;
					hostage2 = item;
				}
			}
		}
		if (hostage2 != null && Carried(hostage2.Ped))
		{
			HideAll();
			return;
		}
		if (hostage2 != null && hostage2.Grabbed)
		{
			Hostage hg = hostage2;
			if (hg.GrabMode == "shoot")
			{
				Show(_orders, _ordS, "Grapple orders", hg.Ped, delegate
				{
					OpenList(hg);
				}, allowFallback: true);
			}
			else
			{
				Show(_orders, _ordS, "Let go (" + hg.Shown + ")", hg.Ped, delegate
				{
					_s.ReleaseGrab(hg, "let go");
				}, allowFallback: true);
			}
			Hide(_capture, _capS);
			return;
		}
		Hostage ropeTarget = (from h in _s.List
			where !h.Finished && h.RopeId != 0 && (h.State == HostageState.Hanging || h.State == HostageState.Dead) && N.Exists(h.Ped) && HostageScript.DistTo(h.Ped, vector) <= Cfg.HangMaxHostageDistance
			orderby HostageScript.DistTo(h.Ped, vector)
			select h).FirstOrDefault();
		if (ropeTarget != null)
		{
			Show(_orders, _ordS, "Cut rope", ropeTarget.Ped, delegate
			{
				_s.CutHangRope(ropeTarget);
			}, allowFallback: true);
			Hide(_capture, _capS);
			return;
		}
		if (hostage2 != null)
		{
			Hostage hh = hostage2;
			Show(_orders, _ordS, "Orders (" + hh.Shown + ")", hh.Ped, delegate
			{
				OpenList(hh);
			}, allowFallback: true);
			Hide(_capture, _capS);
			return;
		}
		if (now >= _nextNearby)
		{
			_nextNearby = now + Cfg.NearbyScanIntervalMs;
			_nearbyPed = (_s.CanStartCaptureSilently() ? FindNearbyDowned(num, vector) : 0);
		}
		if (_nearbyPed != 0 && N.Exists(_nearbyPed) && !N.IsDead(_nearbyPed) && _s.Find(_nearbyPed) == null && HostageScript.DistTo(_nearbyPed, vector) <= Cfg.ProximityCaptureRadius && !Carried(_nearbyPed))
		{
			int ped = _nearbyPed;
			Show(_capture, _capS, "Take hostage", 0, delegate
			{
				_s.CaptureFromPrompt(ped, tieNow: false);
			}, allowFallback: false);
			Hide(_orders, _ordS);
		}
		else
		{
			HideAll();
		}
	}

	private bool Carried(int ped)
	{
		return N.IsPlayerCarryingOrPickingUp(ped, N.PlayerPed());
	}

	private int AimedPed(int player, Vector3 ppos)
	{
		try
		{
			if (!N.IsFreeAiming() && !N.IsTargettingAnything())
			{
				return 0;
			}
			int num = 0;
			try
			{
				num = AimScan.Find(player, ppos, Cfg.HoldUpRange, _s.Now, Cfg.UseFreeAimNative);
			}
			catch
			{
			}
			if (num == 0 || num == player || !N.Exists(num) || !N.IsPed(num) || !N.IsHuman(num) || N.IsPlayerPed(num))
			{
				return 0;
			}
			if (HostageScript.DistTo(num, ppos) > Cfg.HoldUpRange)
			{
				return 0;
			}
			if (Carried(num))
			{
				return 0;
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	private int FindNearbyDowned(int player, Vector3 ppos)
	{
		int ms = Cfg.DownedScanCacheMs;
		int t = Environment.TickCount;
		if (ms > 0 && _fndValid && player == _fndPlayer)
		{
			int age = t - _fndAt;
			if (age >= 0 && age < ms)
			{
				int c = _fndRes;
				if (c == 0)
				{
					return 0;
				}
				try
				{
					if (N.Exists(c) && !N.IsDead(c) && !(HostageScript.DistTo(c, ppos) > Cfg.ProximityCaptureRadius) && !Carried(c))
					{
						return c;
					}
				}
				catch
				{
				}
			}
		}
		int r = FindNearbyDownedScan(player, ppos);
		_fndValid = true;
		_fndAt = t;
		_fndRes = r;
		_fndPlayer = player;
		return r;
	}

	private bool CantStandIsBody(int ped)
	{
		bool cant = false;
		try
		{
			cant = HostageScript.WoundsCantStand(ped, out var _);
		}
		catch
		{
		}
		if (!cant || !CrewTieHandsCore.Enabled)
		{
			return cant;
		}
		bool standing = false;
		try
		{
			standing = _s.HoldUpMgr != null && _s.HoldUpMgr.IsStandingHandsUp(ped);
		}
		catch
		{
		}
		if (standing)
		{
			int now = Environment.TickCount;
			if (_cthLogPed != ped || CrewTieHandsCore.ShouldLog(_cthLogAt, now))
			{
				_cthLogPed = ped;
				_cthLogAt = ((now == 0) ? 1 : now);
				Log.Info(CrewTieHandsCore.StandLog(ped));
			}
		}
		return CrewTieHandsCore.CantStandMeansBody(cant, standing);
	}

	private int FindNearbyDownedScan(int player, Vector3 ppos)
	{
		int result = 0;
		float num = Cfg.ProximityCaptureRadius;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle == 0 || handle == player)
			{
				continue;
			}
			float num2 = HostageScript.DistTo(handle, ppos);
			if (!(num2 > num) && N.IsHuman(handle) && !N.IsPlayerPed(handle) && !N.IsDead(handle))
			{
				bool num3 = Cfg.AllowHogtiedCapture && (N.IsHogtied(handle) || N.IsBeingHogtied(handle));
				bool flag = Cfg.AllowDownedCapture && (N.IsPedInWrithe(handle) || N.IsRagdoll(handle) || N.IsGettingUp(handle) || CantStandIsBody(handle) || N.CarriableState(handle) >= 3);
				if ((num3 || flag) && !Carried(handle))
				{
					result = handle;
					num = num2;
				}
			}
		}
		return result;
	}

	private void OpenList(Hostage h)
	{
		if (h != null && !h.Finished && Carried(h.Ped))
		{
			_s.Hint("Put him down first.");
		}
		else if (h != null && !h.Finished)
		{
			_listFor = h;
			_listOpen = true;
			_index = 0;
			RebuildItems(keepSelection: false);
			if (_items.Count == 0)
			{
				CloseList();
				_s.Hint("No orders available.");
			}
			else
			{
				_listTimeoutAt = _s.Now + Cfg.OrderListTimeoutMs;
			}
		}
	}

	private void RebuildItems(bool keepSelection)
	{
		string cur = ((keepSelection && _items != null && _index < _items.Count) ? _items[_index].Label : null);
		_items = Menu.BuildItems(_s, _listFor);
		_itemsState = _listFor.State;
		_itemsOrder = _listFor.Order;
		_index = 0;
		if (cur != null)
		{
			int num = _items.FindIndex((Menu.MenuRow x) => x.Label == cur);
			if (num >= 0)
			{
				_index = num;
			}
		}
	}

	private void ShowOrderItem()
	{
		if (_items == null || _items.Count == 0)
		{
			return;
		}
		if (_index < 0 || _index >= _items.Count)
		{
			_index = 0;
		}
		Menu.MenuRow item = _items[_index];
		int target = 0;
		if (_listFor != null && _listFor.Ped != 0)
		{
			target = _listFor.Ped;
		}
		else if (_huListPed != 0)
		{
			target = _huListPed;
		}
		if (target != 0)
		{
			Action action = delegate
			{
				Action act = item.Act;
				CloseList();
				act?.Invoke();
			};
			Show(_orders, _ordS, item.Label + "   (" + (_index + 1) + "/" + _items.Count + ", scroll)", target, action, allowFallback: true);
		}
	}

	public void CloseList()
	{
		_listOpen = false;
		_listFor = null;
		_items = null;
		_huListPed = 0;
	}

	private void ShowHandsUpList(int ped, bool close, int target)
	{
		if (_huListPed != ped || _huClose != close || _items == null)
		{
			string cur = ((_huListPed == ped && _items != null && _index < _items.Count) ? _items[_index].Label : null);
			_listOpen = false;
			_listFor = null;
			_huListPed = ped;
			_huClose = close;
			_items = new List<Menu.MenuRow>();
			int p = ped;
			_items.Add(Menu.MenuRow.Of(close ? "Tie hands" : "Take hostage", delegate
			{
				_s.TakeSurrendered(p, close);
			}));
			if (Cfg.GrabEnabled)
			{
				_items.Add(Menu.MenuRow.Of("Grab and lead", delegate
				{
					_s.GrabHandsUp(p);
				}));
				_items.Add(Menu.MenuRow.Of("Grapple and shoot", delegate
				{
					_s.GrabHandsUp(p, armed: true);
				}));
			}
			if (!_s.WasRobbed(ped))
			{
				_items.Add(Menu.MenuRow.Of("Rob him", delegate
				{
					_s.RobHandsUp(p);
				}));
			}
			if (close && Cfg.DisarmEnabled)
			{
				_items.Add(Menu.MenuRow.Of("Disarm", delegate
				{
					_s.DisarmPed(p);
				}));
			}
			_items.Add(Menu.MenuRow.Of("Tell him to run", delegate
			{
				_s.ShooAway(p);
			}));
			_index = 0;
			if (cur != null)
			{
				int num = _items.FindIndex((Menu.MenuRow x) => x.Label == cur);
				if (num >= 0)
				{
					_index = num;
				}
			}
			Log.Dbg("hands-up list for ped " + ped + ": " + string.Join(", ", _items.Select((Menu.MenuRow x) => x.Label)));
		}
		if (_index >= _items.Count)
		{
			_index = 0;
		}
		Menu.MenuRow item = _items[_index];
		Action action = delegate
		{
			CloseList();
			item.Act();
		};
		Show(_orders, _ordS, item.Label + "   (" + (_index + 1) + "/" + _items.Count + ", scroll)", target, action, allowFallback: true);
		Hide(_capture, _capS);
		_huShown = true;
	}

	private void Show(int prompt, Shown sh, string text, int targetEntity, Action action, bool allowFallback)
	{
		if (sh.Visible && sh.Target != targetEntity)
		{
			Hide(prompt, sh);
		}
		sh.Action = action;
		sh.Target = targetEntity;
		if (!sh.Visible && prompt != _handsUp)
		{
			uint num = (allowFallback ? _primary : _option);
			if (num != sh.Ctrl)
			{
				N.PromptControl(prompt, num);
				sh.Ctrl = num;
			}
		}
		int num2 = 0;
		if (num2 != sh.Group)
		{
			if (sh.Group != 0)
			{
				N.PromptRemoveGroup(prompt, sh.Group);
			}
			if (num2 != 0)
			{
				N.PromptSetGroup(prompt, num2);
			}
			sh.Group = num2;
		}
		if (sh.Text != text)
		{
			SetText(prompt, text);
			sh.Text = text;
			Draw.Text(prompt, text);
		}
		if (sh.Visible)
		{
			return;
		}
		N.PromptRestart(prompt);
		N.PromptEnabled(prompt, on: true);
		N.PromptVisible(prompt, on: true);
		sh.Visible = true;
		Draw.Show(prompt, text, (prompt == _handsUp) ? _eKey : sh.Ctrl, prompt != _handsUp);
		_holdMs = 0;
		if (!Log.Debug)
		{
			return;
		}
		int num3 = 0;
		int num4 = -99;
		try
		{
			if (targetEntity != 0)
			{
				num3 = N.TargetPromptGroup(targetEntity);
				if (num3 != 0)
				{
					num4 = N.GroupActivePage(num3);
				}
			}
		}
		catch
		{
		}
		Log.Dbg("prompt SHOW '" + text + "' handle=" + prompt + " valid=" + N.PromptValid(prompt) + " ctrl=0x" + sh.Ctrl.ToString("X8") + " target=" + targetEntity + " joinedGroup=" + sh.Group + " targetGroup=" + num3 + " activePage=" + num4 + " gameUsesCtrl=" + N.ControlActionInPrompt(sh.Ctrl));
	}

	private void UpdateHandsUp()
	{
		int num = 0;
		HoldUp holdUpMgr = _s.HoldUpMgr;
		if (holdUpMgr != null && (Cfg.HoldUpPrompt || Cfg.RdrfrMode) && (N.IsFreeAiming() || (Cfg.RdrfrMode && N.IsTargettingAnything())))
		{
			num = holdUpMgr.HandsUpTarget;
		}
		if (Cfg.RdrfrMode)
		{
			if (_huS.Visible || _huS.Group != 0)
			{
				Hide(_handsUp, _huS);
			}
			RdrfrPromptTick(num, _s.Now);
			return;
		}
		if (num == 0)
		{
			HandsUpLabel = null;
			if (_huS.Visible || _huS.Group != 0)
			{
				Hide(_handsUp, _huS);
			}
			return;
		}
		bool visible = _huS.Visible;
		Show(_handsUp, _huS, string.IsNullOrEmpty(HandsUpLabel) ? "Hands Up" : HandsUpLabel, num, null, allowFallback: false);
		if (_huS.Ctrl != _eKey)
		{
			N.PromptControl(_handsUp, _eKey);
			_huS.Ctrl = _eKey;
		}
		int now = _s.Now;
		if (!visible)
		{
			_huVisibleSince = now;
		}
	}

	private void RdrfrMute(int ped, bool mute)
	{
		if (ped == 0)
		{
			return;
		}
		int[] rdrfrMuteTypes = _rdrfrMuteTypes;
		foreach (int t in rdrfrMuteTypes)
		{
			try
			{
				if (mute)
				{
					N.ModifyPedPrompt(ped, t, mute: true);
				}
				else
				{
					N.UnmutePedPrompt(ped, t);
				}
			}
			catch
			{
			}
		}
	}

	private void RdrfrClear(string why)
	{
		try
		{
			PromptDiag.Event("RDRFR_CLEAR", (_rpMuted != 0) ? _rpMuted : _rpPed, "why", why, "rpMuted", _rpMuted, "rp", _rp, "rpPed", _rpPed);
		}
		catch
		{
		}
		if (_rpMuted != 0)
		{
			try
			{
				if (N.Exists(_rpMuted))
				{
					RdrfrMute(_rpMuted, mute: false);
				}
			}
			catch
			{
			}
			Log.Dbg("rdrfr prompt: vanilla greet/insult/rob/melee restored on ped " + _rpMuted + " (" + why + ")");
			_rpMuted = 0;
		}
		if (_rp != 0)
		{
			try
			{
				if (N.PromptValid(_rp))
				{
					N.PromptDelete(_rp);
				}
			}
			catch
			{
			}
			Log.Dbg("rdrfr prompt: Hands Up! removed (" + why + ")");
			_rp = 0;
		}
		_rpPed = 0;
		_rpGroup = 0;
		_rpSawRelease = false;
	}

	internal static void HeldManDied(int ped)
	{
		try
		{
			PromptControls pc = Current;
			try
			{
				PromptDiag.Event("HELD_MAN_DIED", ped, "pc", pc != null, "rpMuted", pc?._rpMuted ?? 0, "match", pc != null && ped != 0 && pc._rpMuted == ped);
			}
			catch
			{
			}
			if (pc != null && ped != 0 && pc._rpMuted == ped)
			{
				pc.RdrfrClear("hands-up man died");
			}
		}
		catch
		{
		}
	}

	private void RdrfrPromptTick(int target, int now)
	{
		if (_rpMuted != 0)
		{
			bool mutedDead = false;
			try
			{
				mutedDead = N.Exists(_rpMuted) && N.IsDead(_rpMuted);
			}
			catch
			{
			}
			if (mutedDead)
			{
				RdrfrClear("muted man died");
			}
		}
		if (target != 0)
		{
			bool targetDead = false;
			try
			{
				targetDead = N.Exists(target) && N.IsDead(target);
			}
			catch
			{
			}
			if (targetDead)
			{
				if (_rp != 0 || _rpMuted != 0)
				{
					RdrfrClear("target dead");
				}
				return;
			}
		}
		if (target == 0 || !N.Exists(target))
		{
			if (_rp != 0 || _rpMuted != 0)
			{
				RdrfrClear("no target");
			}
			return;
		}
		int player = N.PlayerPed();
		bool mounted = false;
		try
		{
			mounted = N.IsOnMount(player);
		}
		catch
		{
		}
		uint ctrl = (mounted ? Joaat(string.IsNullOrWhiteSpace(Cfg.RdrfrMountedControl) ? "INPUT_INTERACT_OPTION2" : Cfg.RdrfrMountedControl.Trim()) : Joaat(string.IsNullOrWhiteSpace(Cfg.RdrfrRobControl) ? "INPUT_INTERACT_LOCKON_ROB" : Cfg.RdrfrRobControl.Trim()));
		int grp = 0;
		try
		{
			grp = N.TargetPromptGroup(target);
		}
		catch
		{
		}
		if (target != _rpPed || ctrl != _rpCtrl || grp != _rpGroup || _rp == 0 || !N.PromptValid(_rp))
		{
			if (_rpPed != target)
			{
				RdrfrClear("new target");
			}
			else if (_rp != 0)
			{
				try
				{
					N.PromptDelete(_rp);
				}
				catch
				{
				}
				_rp = 0;
			}
			_rp = N.PromptBegin();
			N.PromptControl(_rp, ctrl);
			SetText(_rp, "Hands Up!", registering: true);
			N.PromptStandardMode(_rp, releaseMode: false);
			if (grp != 0)
			{
				N.PromptSetGroupTab0(_rp, grp);
			}
			N.PromptPriority(_rp, 3);
			N.PromptAttr(_rp, 17, on: false);
			N.PromptAttr(_rp, 18, on: false);
			N.PromptEnd(_rp);
			N.PromptVisible(_rp, on: true);
			N.PromptEnabled(_rp, on: true);
			if (_rpPed != target)
			{
				_rpShownAt = now;
				_rpSawRelease = false;
			}
			_rpPed = target;
			_rpCtrl = ctrl;
			_rpGroup = grp;
			Log.Info("rdrfr prompt: 'Hands Up!' handle=" + _rp + " valid=" + N.PromptValid(_rp) + " ctrl=0x" + ctrl.ToString("X8") + (mounted ? " (mounted: H)" : " (E)") + " target=" + target + " joinedGroup=" + grp + " targetGroup=" + grp + ((grp == 0) ? " (NO target group yet - ambient group used)" : ""));
		}
		RdrfrMute(target, mute: true);
		_rpMuted = target;
		RdrfrActiveAt = now;
		RdrfrCtrl = ctrl;
		bool lockedOn = false;
		try
		{
			lockedOn = N.IsTargetting(target);
		}
		catch
		{
		}
		if (!lockedOn && grp != 0)
		{
			try
			{
				N.AmbientGroupThisFrame(target, 10f, grp, NemesisBridge.NameOf(target) ?? "Stranger");
			}
			catch
			{
			}
		}
		bool held = false;
		try
		{
			held = N.ControlPressed(ctrl) || N.DisabledPressed(ctrl);
		}
		catch
		{
		}
		if (!held)
		{
			_rpSawRelease = true;
		}
		bool fresh = _rpSawRelease && now - _rpShownAt >= Cfg.RdrfrArmMs;
		bool completed = false;
		bool edge = false;
		try
		{
			completed = N.PromptStandardCompleted(_rp);
		}
		catch
		{
		}
		if (!completed)
		{
			try
			{
				edge = held && (N.ControlJustPressed(ctrl) || N.DisabledJustPressed(ctrl));
			}
			catch
			{
			}
		}
		if (completed || edge)
		{
			try
			{
				PromptDiag.Event("PRESS_RAW", target, "completed", completed, "edge", edge, "held", held, "sawRelease", _rpSawRelease, "fresh", fresh, "sinceShown", now - _rpShownAt, "armMs", Cfg.RdrfrArmMs, "rp", _rp, "ctrl", "0x" + ctrl.ToString("X8"));
			}
			catch
			{
			}
			try
			{
				N.PromptRestart(_rp);
			}
			catch
			{
			}
			if (!fresh)
			{
				Log.Info("rdrfr prompt: ignored " + (completed ? "prompt completion" : "E edge") + " " + (now - _rpShownAt) + " ms after it showed (released since=" + _rpSawRelease + ", arm " + Cfg.RdrfrArmMs + " ms) - not a fresh press");
			}
			else
			{
				_rpSawRelease = false;
				RdrfrPressedPed = target;
				RdrfrPressedAt = now;
				Log.Info("rdrfr prompt: Hands Up! PRESSED on ped " + target + " via " + (completed ? "prompt" : "control edge") + " " + (now - _rpShownAt) + " ms after it showed");
			}
		}
	}

	private void Hide(int prompt, Shown sh)
	{
		if (sh.Group != 0)
		{
			try
			{
				N.PromptRemoveGroup(prompt, sh.Group);
			}
			catch
			{
			}
			sh.Group = 0;
		}
		if (sh.Visible)
		{
			Log.Dbg("prompt HIDE '" + sh.Text + "' handle=" + prompt);
			N.PromptVisible(prompt, on: false);
			N.PromptEnabled(prompt, on: false);
			N.PromptRestart(prompt);
			sh.Visible = false;
			Draw.Hide(prompt);
			sh.Action = null;
		}
	}

	private static string KeyName(string ctrl)
	{
		return (ctrl ?? "").Trim().ToUpperInvariant() switch
		{
			"INPUT_INTERACT_OPTION1" => "G", 
			"INPUT_CONTEXT_Y" => "E", 
			"INPUT_CONTEXT_X" => "R", 
			"INPUT_CONTEXT_B" => "F", 
			_ => ctrl, 
		};
	}

	private void DrawOptionText(string text)
	{
		try
		{
			if (!HideHCore.HideText(HideHCore.Enabled, _optionKey) && !HideHCore.HideText(HideHCore.Enabled, "Hold " + _optionKey + ": " + text))
			{
				string caption = "Hold " + _optionKey + ": " + text;
				if (_optText == null)
				{
					_optText = new TextElement(caption, new PointF(0f, 0f), 0.38f, Color.White, Alignment.Center, shadow: true, outline: true);
				}
				_optText.Caption = caption;
				_optText.Position = new PointF(Cfg.MeterX * 1920f, (Cfg.MeterY + 0.03f) * 1080f);
				_optText.Draw();
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("option text draw failed: " + ex.Message);
		}
	}

	public void HideAll()
	{
		if (_registered)
		{
			Hide(_capture, _capS);
			Hide(_orders, _ordS);
			HideAllCircles();
		}
	}

	public void Dispose()
	{
		CloseList();
		try
		{
			DisposeCircles();
		}
		catch
		{
		}
		if (_registered)
		{
			try
			{
				HideAll();
			}
			catch
			{
			}
			try
			{
				if (N.PromptValid(_capture))
				{
					N.PromptDelete(_capture);
				}
			}
			catch
			{
			}
			try
			{
				if (N.PromptValid(_orders))
				{
					N.PromptDelete(_orders);
				}
			}
			catch
			{
			}
			_registered = false;
		}
		foreach (IntPtr value in _strings.Values)
		{
			try
			{
				Marshal.FreeHGlobal(value);
			}
			catch
			{
			}
		}
		_strings.Clear();
		_literal = IntPtr.Zero;
		_failed = true;
	}
}
