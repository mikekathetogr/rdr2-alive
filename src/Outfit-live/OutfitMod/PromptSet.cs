using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using RDR2.Native;

namespace OutfitMod;

internal sealed class PromptSet : IPersonSink
{
	private sealed class Slot
	{
		public string Id;

		public int Handle;

		public uint Ctrl;

		public bool Hold;

		public int Page;

		public bool Visible;

		public bool Enabled;

		public bool NativeOn;

		public string Text;

		public Action Action;

		public int ShownAt;

		public int Accrued;

		public int Group;

		public int HoldMs;

		public Action Tap;

		public bool Down;

		public int LastShownAt;

		public bool InQ;

		public bool TapFires;

		public int TapCount;
	}

	private static readonly Dictionary<string, IntPtr> _strs = new Dictionary<string, IntPtr>();

	private static IntPtr _literal;

	private readonly Dictionary<string, Slot> _slots = new Dictionary<string, Slot>();

	private readonly HashSet<string> _shown = new HashSet<string>();

	private readonly int _group;

	private readonly string _name;

	private readonly Config _cfg;

	private int _graceLogAt = -100000;

	private int _lastFrame;

	private int _cooldownUntil;

	private uint _gateCtrl;

	private int _gateFree;

	private static readonly uint _ctxX = N.Hash2("INPUT_CONTEXT_X");

	private static readonly uint _reload = N.Hash2("INPUT_RELOAD");

	private static readonly uint _ctxA = N.Hash2("INPUT_CONTEXT_A");

	private static readonly uint _jump = N.Hash2("INPUT_JUMP");

	public static Func<bool> AtCounter;

	private int _lockGroup;

	private int _lockPed;

	private int _lockSince;

	private readonly HashSet<int> _lockFailed = new HashSet<int>();

	private readonly PromptDraw _draw;

	private int _curPage;

	private int _pager;

	private int _pagerAt;

	private uint _pagerCtrl;

	private bool _pagerOn;

	private string _pagerText;

	public string PagerMore = "More";

	public int TapMaxMs = 260;

	private static readonly uint QCtrl = N.Hash2("INPUT_PROMPT_PAGE_NEXT");

	private static readonly uint CoverCtrl = N.Hash2("INPUT_COVER");

	private static readonly HashSet<uint> QKeys = new HashSet<uint>
	{
		N.Hash2("INPUT_CONTEXT_X"),
		N.Hash2("INPUT_CONTEXT_A"),
		N.Hash2("INPUT_INTERACT_LOCKON_A"),
		N.Hash2("INPUT_OPEN_JOURNAL")
	};

	private static PromptSet _qOwner;

	private static int _qOwnerAt;

	private static int _zoneAt = int.MinValue;

	private static bool _zoneOk;

	private static string _zoneWhy = "";

	private static string _zoneLogged;

	private readonly List<string> _qOrder = new List<string>();

	private int _qP;

	private int _qIdx;

	private int _qInner;

	private int _qDownAt;

	private bool _qOn;

	private bool _qEnabled;

	private bool _qDown;

	private bool _qNeedRelease;

	private string _qText;

	private string _qCurId;

	private string _qNoLogged;

	private readonly List<Slot> _qItems = new List<Slot>();

	private string _qBase;

	private string _qBuilt;

	private int _qBuiltIdx = -1;

	private int _qBuiltN = -1;

	private static int _aimAt = int.MinValue;

	private static bool _aimOk;

	private static string _aimLogged;

	public bool AnyVisible
	{
		get
		{
			foreach (Slot value in _slots.Values)
			{
				if (value.Visible)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool QListShowing
	{
		get
		{
			if (_qP != 0)
			{
				return _qOn;
			}
			return false;
		}
	}

	public int Purge(string text)
	{
		int i = 0;
		foreach (Slot s in _slots.Values.ToList())
		{
			if (s.Text == text)
			{
				Hide(s);
				Renew(s);
				i++;
			}
		}
		return i;
	}

	private void Renew(Slot s)
	{
		try
		{
			_draw.Forget(s.Handle);
			KatKeys.OnDelete(s.Handle);
			if (N.PromptValid(s.Handle))
			{
				N.PromptDelete(s.Handle);
			}
		}
		catch
		{
		}
		int h = N.PromptBegin();
		N.PromptControl(h, s.Ctrl);
		SetText(h, " ");
		if (s.Hold && s.HoldMs > 0)
		{
			N.PromptHoldMode(h, s.HoldMs);
		}
		else if (s.Hold)
		{
			if (_cfg.VanillaHoldTiming)
			{
				N.PromptStandardizedHold(h, N.Hash2(string.IsNullOrWhiteSpace(_cfg.HoldTimingType) ? "MEDIUM_TIMED_EVENT" : _cfg.HoldTimingType.Trim()));
			}
			else
			{
				N.PromptHoldMode(h, Math.Max(400, _cfg.HoldFallbackMs - 300));
			}
		}
		else
		{
			N.PromptStandardMode(h, releaseMode: false);
		}
		N.PromptPriority(h, 3);
		N.PromptTransport(h, 0);
		N.PromptEnd(h);
		N.PromptVisible(h, on: false);
		N.PromptEnabled(h, on: false);
		s.Handle = h;
		s.Group = _group;
		s.Text = null;
		s.NativeOn = false;
		s.Visible = false;
		s.Action = null;
		s.Tap = null;
	}

	internal static void TextOf(int prompt, string text)
	{
		SetText(prompt, text);
	}

	public PromptSet(string groupName, Config cfg)
	{
		_name = groupName;
		_cfg = cfg;
		_group = 0;
		_draw = new PromptDraw("Outfit/" + groupName)
		{
			Style = cfg.PromptStyle,
			Mode = cfg.PromptPlacement,
			CheckMs = cfg.PromptCheckMs
		};
		_pagerCtrl = Ctl(string.IsNullOrWhiteSpace(cfg.PromptPageControl) ? "INPUT_PROMPT_PAGE_NEXT" : cfg.PromptPageControl);
	}

	private void EnsurePager()
	{
		if (_pager == 0)
		{
			_pager = N.PromptBegin();
			N.PromptControl(_pager, _pagerCtrl);
			SetText(_pager, "More");
			N.PromptStandardMode(_pager, releaseMode: false);
			N.PromptEnd(_pager);
			N.PromptVisible(_pager, on: false);
			N.PromptEnabled(_pager, on: false);
		}
	}

	private void SetPager(bool on, string text)
	{
		if (on)
		{
			EnsurePager();
		}
		if (_pager == 0)
		{
			return;
		}
		if (on && text != _pagerText)
		{
			SetText(_pager, text);
			_pagerText = text;
			_draw.Text(_pager, text);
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
			_draw.Show(_pager, text ?? "More", _pagerCtrl);
		}
		else
		{
			_draw.Hide(_pager);
		}
	}

	private void NativeOff(Slot s)
	{
		if (s.NativeOn)
		{
			try
			{
				N.PromptEnabled(s.Handle, on: false);
				N.PromptVisible(s.Handle, on: false);
			}
			catch
			{
			}
			s.NativeOn = false;
			_draw.Hide(s.Handle);
		}
	}

	public static uint Ctl(string name)
	{
		if (!string.IsNullOrWhiteSpace(name))
		{
			return N.Hash2(name.Trim());
		}
		return 0u;
	}

	public void Register(string id, string control, bool hold, int page = 0, int holdMs = 0)
	{
		uint ctrl = Ctl(control);
		if (ctrl == 0)
		{
			ctrl = Ctl("INPUT_INTERACT_OPTION1");
		}
		int h = N.PromptBegin();
		N.PromptControl(h, ctrl);
		SetText(h, id);
		if (hold && holdMs > 0)
		{
			N.PromptHoldMode(h, holdMs);
		}
		else if (hold)
		{
			if (_cfg.VanillaHoldTiming)
			{
				N.PromptStandardizedHold(h, N.Hash2(string.IsNullOrWhiteSpace(_cfg.HoldTimingType) ? "MEDIUM_TIMED_EVENT" : _cfg.HoldTimingType.Trim()));
			}
			else
			{
				N.PromptHoldMode(h, Math.Max(400, _cfg.HoldFallbackMs - 300));
			}
		}
		else
		{
			N.PromptStandardMode(h, releaseMode: false);
		}
		N.PromptPriority(h, 3);
		N.PromptTransport(h, 0);
		N.PromptEnd(h);
		N.PromptVisible(h, on: false);
		N.PromptEnabled(h, on: false);
		_slots[id] = new Slot
		{
			Id = id,
			Handle = h,
			Ctrl = ctrl,
			Hold = hold,
			Page = page,
			Group = _group,
			HoldMs = holdMs,
			InQ = InQ(ctrl)
		};
		if (InQ(ctrl))
		{
			_qOrder.Add(id);
			Log.Info("Q list: " + _name + " '" + id + "' moved off " + PromptDraw.KeyOf(ctrl) + " onto Q");
		}
	}

	public string Summary()
	{
		StringBuilder sb = new StringBuilder(_name + ":");
		foreach (Slot s in _slots.Values)
		{
			sb.Append(' ').Append(s.Id).Append('=')
				.Append(s.Handle)
				.Append(N.PromptValid(s.Handle) ? "" : "(invalid)");
		}
		return sb.ToString();
	}

	public void Begin()
	{
		_shown.Clear();
	}

	public void Show(string id, string text, Action action, bool enabled = true)
	{
		if (!_slots.TryGetValue(id, out var s) || s.Handle == 0)
		{
			return;
		}
		_shown.Add(id);
		s.Action = action;
		s.LastShownAt = Environment.TickCount;
		if (s.Text != text)
		{
			SetText(s.Handle, text);
			s.Text = text;
			_draw.Text(s.Handle, text);
		}
		if (!s.Visible)
		{
			s.Visible = true;
			s.Enabled = enabled;
			s.Accrued = 0;
			s.ShownAt = Environment.TickCount;
		}
		else
		{
			if (s.Enabled == enabled)
			{
				return;
			}
			try
			{
				if (s.NativeOn)
				{
					N.PromptEnabled(s.Handle, enabled);
				}
			}
			catch
			{
			}
			s.Enabled = enabled;
			s.Accrued = 0;
		}
	}

	public void SetTapFires(string id)
	{
		if (_slots.TryGetValue(id, out var s) && s.Visible)
		{
			s.TapFires = true;
		}
	}

	public void SetTap(string id, Action tap, int count = 0)
	{
		if (_slots.TryGetValue(id, out var s) && s.Visible)
		{
			s.Tap = tap;
			s.TapCount = count;
		}
	}

	public void HideAll()
	{
		foreach (Slot s in _slots.Values)
		{
			Hide(s);
		}
		_shown.Clear();
		SetPager(on: false, null);
	}

	private void Hide(Slot s)
	{
		if (s.Visible)
		{
			NativeOff(s);
			s.Visible = false;
			s.Action = null;
			s.Accrued = 0;
			s.Tap = null;
			s.Down = false;
			s.TapCount = 0;
		}
	}

	private void Move(Slot s, int group)
	{
		if (s.Group == group)
		{
			return;
		}
		try
		{
			if (s.Group != 0)
			{
				N.PromptRemoveGroup(s.Handle, s.Group);
			}
			N.PromptSetGroupTab(s.Handle, group, s.Page);
			s.Group = group;
		}
		catch (Exception ex)
		{
			Log.Dbg(_name + ": group move failed " + ex.GetType().Name);
		}
	}

	public void End(int now, string title, int anchorPed)
	{
		foreach (Slot s5 in _slots.Values)
		{
			if (!s5.Visible || _shown.Contains(s5.Id))
			{
				continue;
			}
			if (_cfg.PromptHideGraceMs > 0 && Environment.TickCount - s5.LastShownAt < _cfg.PromptHideGraceMs)
			{
				s5.Action = null;
				s5.Tap = null;
				s5.Accrued = 0;
				s5.Down = false;
				if (Environment.TickCount - _graceLogAt > 30000)
				{
					_graceLogAt = Environment.TickCount;
					Log.Info("PROMPT " + _name + ": '" + s5.Id + "' kept drawn through a short drop (hide grace " + _cfg.PromptHideGraceMs + " ms, can't fire)");
				}
			}
			else
			{
				Hide(s5);
			}
		}
		int dt = ((_lastFrame != 0) ? (now - _lastFrame) : 0);
		_lastFrame = now;
		if (dt < 0 || dt > 250)
		{
			dt = 0;
		}
		if (!AnyVisible)
		{
			_lockGroup = 0;
			SetPager(on: false, null);
			QHide();
			_draw.Frame(now, 0, title);
			return;
		}
		bool page2 = false;
		foreach (Slot s4 in _slots.Values)
		{
			if (s4.Visible && s4.Page == 1 && !s4.InQ)
			{
				page2 = true;
			}
		}
		if (!page2)
		{
			_curPage = 0;
		}
		else if (!_cfg.QList && _pagerOn && now - _pagerAt > 250 && (N.DisabledJustPressed(_pagerCtrl) || Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, _pagerCtrl })))
		{
			_pagerAt = now;
			_curPage = ((_curPage == 0) ? 1 : 0);
			Log.Dbg(_name + ": page -> " + (_curPage + 1));
		}
		foreach (Slot s3 in _slots.Values)
		{
			bool want = s3.Visible && s3.Page == _curPage && !s3.InQ;
			if (want && !s3.NativeOn)
			{
				try
				{
					N.PromptRestart(s3.Handle);
					N.PromptEnabled(s3.Handle, s3.Enabled);
					N.PromptVisible(s3.Handle, on: true);
				}
				catch
				{
				}
				s3.NativeOn = true;
				s3.Accrued = 0;
				_draw.Show(s3.Handle, s3.Text ?? "", s3.Ctrl, s3.Hold);
			}
			else if (!want && s3.NativeOn)
			{
				NativeOff(s3);
			}
		}
		SetPager(page2 && !_cfg.QList, (_curPage == 0) ? (PagerMore ?? "More") : "Back");
		try
		{
			QTick(now, page2 && _cfg.QList);
		}
		catch (Exception ex5)
		{
			Log.Dbg(_name + ": Q list " + ex5.GetType().Name);
		}
		try
		{
			_draw.Frame(now, (anchorPed != 0 && N.Exists(anchorPed)) ? anchorPed : 0, string.IsNullOrEmpty(title) ? "Outfit" : title);
		}
		catch (Exception ex4)
		{
			Log.Dbg(_name + ": prompt frame failed " + ex4.GetType().Name);
		}
		if (now < _cooldownUntil)
		{
			if (AtCounter != null && AtCounter())
			{
				return;
			}
			{
				foreach (Slot s in _slots.Values)
				{
					if (s.Visible && s.Action != null && !s.InQ)
					{
						N.DisableControl(s.Ctrl);
					}
				}
				return;
			}
		}
		int num;
		if (_gateCtrl != 0)
		{
			if (!N.ControlPressed(_gateCtrl))
			{
				num = (N.DisabledPressed(_gateCtrl) ? 1 : 0);
				if (num == 0)
				{
					if (_gateFree == 0)
					{
						_gateFree = now;
					}
					goto IL_04f2;
				}
			}
			else
			{
				num = 1;
			}
			_gateFree = 0;
			goto IL_04f2;
		}
		goto IL_0517;
		IL_0517:
		foreach (Slot s2 in _slots.Values)
		{
			if (!s2.Visible || s2.Action == null || s2.InQ)
			{
				continue;
			}
			if (AtCounter == null || !AtCounter())
			{
				N.DisableControl(s2.Ctrl);
			}
			if (_gateCtrl != 0 && s2.Ctrl == _gateCtrl)
			{
				s2.Accrued = 0;
				continue;
			}
			if (s2.Page != _curPage || !s2.NativeOn)
			{
				s2.Accrued = 0;
				continue;
			}
			if (!KatKeys.MayFire(s2.Handle))
			{
				s2.Accrued = 0;
				s2.Down = false;
				continue;
			}
			bool clash = KatKeys.InClash(s2.Handle);
			if (!s2.Enabled)
			{
				if (s2.Tap == null || !s2.Hold || clash)
				{
					s2.Accrued = 0;
					continue;
				}
				if (N.ControlPressed(s2.Ctrl) || N.DisabledPressed(s2.Ctrl))
				{
					s2.Down = true;
					s2.Accrued += dt;
					continue;
				}
				if (s2.Down && s2.Accrued > 0 && s2.Accrued <= TapMaxMs)
				{
					Action t2 = s2.Tap;
					s2.Down = false;
					s2.Accrued = 0;
					_cooldownUntil = now + 200;
					try
					{
						t2();
						break;
					}
					catch (Exception ex)
					{
						Log.Error(_name + " tap '" + s2.Id + "': " + ex);
						break;
					}
				}
				s2.Down = false;
				s2.Accrued = 0;
				continue;
			}
			bool fired = false;
			string how = "game prompt";
			if (s2.Hold)
			{
				if (N.PromptHoldCompleted(s2.Handle))
				{
					fired = true;
				}
				else if (N.ControlPressed(s2.Ctrl) || N.DisabledPressed(s2.Ctrl))
				{
					s2.Down = true;
					s2.Accrued += dt;
					if (s2.Accrued >= ((s2.HoldMs > 0) ? s2.HoldMs : _cfg.HoldFallbackMs) + 80)
					{
						fired = true;
						how = "own timer";
					}
				}
				else
				{
					if (s2.Down && s2.Tap != null && !clash && s2.Accrued > 0 && s2.Accrued <= TapMaxMs)
					{
						Log.Dbg(_name + ": '" + s2.Id + "' tapped (" + s2.Accrued + " ms)");
						Action t = s2.Tap;
						s2.Down = false;
						s2.Accrued = 0;
						_cooldownUntil = now + 200;
						try
						{
							t();
							break;
						}
						catch (Exception ex3)
						{
							Log.Error(_name + " tap '" + s2.Id + "': " + ex3);
							break;
						}
					}
					s2.Down = false;
					s2.Accrued = 0;
				}
			}
			else if (Environment.TickCount - s2.ShownAt >= 300)
			{
				if (N.PromptStandardCompleted(s2.Handle))
				{
					fired = true;
				}
				else if (!clash && N.DisabledJustPressed(s2.Ctrl))
				{
					fired = true;
					how = "key";
				}
			}
			if (!fired)
			{
				continue;
			}
			Log.Dbg(_name + ": '" + s2.Id + "' (" + s2.Text + ") fired via " + how);
			Action a = s2.Action;
			HideAll();
			_cooldownUntil = now + 450;
			_gateCtrl = s2.Ctrl;
			_gateFree = 0;
			try
			{
				a?.Invoke();
				break;
			}
			catch (Exception ex2)
			{
				Log.Error(_name + " action '" + s2.Id + "': " + ex2);
				break;
			}
		}
		return;
		IL_04f2:
		if (num == 0 && now - _gateFree >= _cfg.PromptReleaseMs)
		{
			_gateCtrl = 0u;
			_gateFree = 0;
		}
		goto IL_0517;
	}

	public void Dispose()
	{
		foreach (Slot s in _slots.Values)
		{
			try
			{
				Hide(s);
				if (N.PromptValid(s.Handle))
				{
					N.PromptDelete(s.Handle);
				}
			}
			catch
			{
			}
		}
		_slots.Clear();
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

	private static IntPtr Str(string text)
	{
		if (_strs.TryGetValue(text, out var p))
		{
			return p;
		}
		if (_strs.Count > 600)
		{
			foreach (IntPtr value in _strs.Values)
			{
				_ = value;
			}
		}
		byte[] b = Encoding.UTF8.GetBytes(text + "\0");
		p = Marshal.AllocHGlobal(b.Length);
		Marshal.Copy(b, 0, p, b.Length);
		_strs[text] = p;
		return p;
	}

	private static void SetText(int prompt, string text)
	{
		if (prompt != 0)
		{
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
			ulong v = N.VarString(_literal, Str(text));
			if (v != 0L)
			{
				N.PromptText(prompt, v);
			}
		}
	}

	private bool InQ(uint ctrl)
	{
		if (_cfg.QList)
		{
			if (!QKeys.Contains(ctrl))
			{
				return CtrlWatch.IsProtected(ctrl);
			}
			return true;
		}
		return false;
	}

	private static bool ZoneOk(int now)
	{
		if (_zoneAt != int.MinValue && now - _zoneAt < 250 && now >= _zoneAt)
		{
			return _zoneOk;
		}
		_zoneAt = now;
		string why = "";
		try
		{
			int p = N.PlayerPed();
			if (p == 0)
			{
				why = "no player";
			}
			else if (N.IsOnMount(p))
			{
				why = "on a horse";
			}
			else if (Function.Call<bool>(6980527097275419528uL, new InputArgument[3] { p, false, false }))
			{
				why = "in cover";
			}
			else if (Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { p }))
			{
				why = "shooting";
			}
			else if (Function.Call<int>(6055009608815376567uL, new InputArgument[2] { p, 0 }) > 0)
			{
				why = "in a fight";
			}
		}
		catch (Exception ex)
		{
			why = "check failed " + ex.GetType().Name;
		}
		_zoneOk = why.Length == 0;
		_zoneWhy = why;
		string line = (_zoneOk ? "on" : ("off (" + why + ")"));
		if (line != _zoneLogged)
		{
			_zoneLogged = line;
			Log.Info("[Q-ZONE] " + line);
		}
		return _zoneOk;
	}

	private static bool AimOk(int now)
	{
		if (_aimAt != int.MinValue && now - _aimAt < 100 && now >= _aimAt)
		{
			return _aimOk;
		}
		_aimAt = now;
		try
		{
			_aimOk = N.IsFreeAiming() || N.IsTargettingAnything();
		}
		catch
		{
			_aimOk = false;
		}
		string line = (_aimOk ? "person list on (aiming)" : "person list off (not aiming - Q is cover)");
		if (line != _aimLogged)
		{
			_aimLogged = line;
			Log.Info("[Q-ZONE] " + line);
		}
		return _aimOk;
	}

	private void QTick(int now, bool pagerWanted)
	{
		List<Slot> items = _qItems;
		items.Clear();
		foreach (string id in _qOrder)
		{
			if (_slots.TryGetValue(id, out var s) && s.Visible && s.InQ)
			{
				items.Add(s);
			}
		}
		if (items.Count <= 0)
		{
			QHide();
			return;
		}
		if (!ZoneOk(now))
		{
			QHide();
			return;
		}
		if (_cfg.QListPersonNeedsAim && _name != "OUTFIT_PLACE" && !AimOk(now))
		{
			QHide();
			return;
		}
		if (_qOwner != null && _qOwner != this && now - _qOwnerAt < 300 && now >= _qOwnerAt)
		{
			string no = _name + " vs " + _qOwner._name;
			if (no != _qNoLogged)
			{
				_qNoLogged = no;
				Log.Info("[KEY-NO] Outfit " + _name + " Q list waits: " + _qOwner._name + " has Q this moment");
			}
			QHide();
			return;
		}
		_qOwner = this;
		_qOwnerAt = now;
		int j = items.Count + (pagerWanted ? 1 : 0);
		_qIdx = Math.Max(0, Math.Min(_qIdx, j - 1));
		if (_qCurId != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				if (items[i].Id == _qCurId)
				{
					_qIdx = i;
					break;
				}
			}
		}
		Slot cur = ((_qIdx < items.Count) ? items[_qIdx] : null);
		string baseText = ((cur != null) ? (cur.Text ?? cur.Id) : ((_curPage == 0) ? (PagerMore ?? "More") : "Back"));
		bool enabled = cur?.Enabled ?? true;
		if ((object)baseText != _qBase || _qIdx != _qBuiltIdx || j != _qBuiltN)
		{
			_qBase = baseText;
			_qBuiltIdx = _qIdx;
			_qBuiltN = j;
			_qBuilt = ((j > 1) ? (baseText + "  (" + (_qIdx + 1) + "/" + j + ")") : baseText);
		}
		string text = _qBuilt;
		QShow(text, enabled);
		N.DisableControlExempt(CoverCtrl, "q-zone");
		if (now < _cooldownUntil)
		{
			return;
		}
		bool pressed = (N.ControlPressed(QCtrl) || N.DisabledPressed(QCtrl)) && KatKeys.MayFire(_qP);
		if (_qNeedRelease)
		{
			if (!pressed)
			{
				_qNeedRelease = false;
			}
			return;
		}
		int holdMs = Math.Max(250, _cfg.QListHoldMs);
		if (pressed)
		{
			if (!_qDown)
			{
				_qDown = true;
				_qDownAt = now;
			}
			if (now - _qDownAt < holdMs)
			{
				return;
			}
			_qDown = false;
			_qNeedRelease = true;
			try
			{
				N.PromptRestart(_qP);
			}
			catch
			{
			}
			if (cur == null)
			{
				_curPage = ((_curPage == 0) ? 1 : 0);
				Log.Info("Q list: page -> " + (_curPage + 1));
				return;
			}
			if (cur.Enabled)
			{
				Log.Info("Q list: '" + cur.Id + "' (" + cur.Text + ") fired by holding Q (" + (_qIdx + 1) + "/" + j + ")");
				Action a = cur.Action;
				HideAll();
				QHide();
				_cooldownUntil = now + 450;
				_qCurId = null;
				_qIdx = 0;
				_qInner = 0;
				try
				{
					a?.Invoke();
					return;
				}
				catch (Exception ex)
				{
					Log.Error(_name + " Q action '" + cur.Id + "': " + ex);
					return;
				}
			}
			Log.Dbg("Q list: '" + cur.Id + "' is greyed - nothing done");
		}
		else
		{
			if (!_qDown)
			{
				return;
			}
			_qDown = false;
			if (cur != null && cur.Tap != null && _qInner < Math.Max(1, cur.TapCount) - 1)
			{
				_qInner++;
				try
				{
					cur.Tap();
				}
				catch (Exception ex2)
				{
					Log.Error(_name + " Q tap '" + cur.Id + "': " + ex2);
				}
				_cooldownUntil = now + 150;
				return;
			}
			if (cur != null && cur.TapFires && cur.Enabled && j == 1 && !KatKeys.InClash(_qP))
			{
				Log.Info("Q list: '" + cur.Id + "' (" + cur.Text + ") fired by tapping Q (the only entry)");
				Action ta = cur.Action;
				HideAll();
				QHide();
				_cooldownUntil = now + 450;
				_qCurId = null;
				_qIdx = 0;
				_qInner = 0;
				try
				{
					ta?.Invoke();
					return;
				}
				catch (Exception ex3)
				{
					Log.Error(_name + " Q tap-fire '" + cur.Id + "': " + ex3);
					return;
				}
			}
			_qInner = 0;
			if (_qIdx == j - 1 && KatKeys.Yield(_qP))
			{
				_qIdx = 0;
				_qCurId = ((items.Count > 0) ? items[0].Id : null);
			}
			else
			{
				_qIdx = (_qIdx + 1) % j;
				_qCurId = ((_qIdx < items.Count) ? items[_qIdx].Id : null);
			}
		}
	}

	private void QShow(string text, bool enabled)
	{
		try
		{
			if (_qP != 0 && !N.PromptValid(_qP))
			{
				_qP = 0;
				_qOn = false;
			}
			if (_qP == 0)
			{
				_qP = N.PromptBegin();
				N.PromptControl(_qP, QCtrl);
				SetText(_qP, text);
				N.PromptHoldMode(_qP, Math.Max(250, _cfg.QListHoldMs));
				N.PromptEnd(_qP);
				KatKeys.SetCycler(_qP, on: true);
				_qText = text;
				_qOn = false;
				_qEnabled = !enabled;
				Log.Info("Q list: native prompt " + _qP + " for " + _name + " (tap Q = next, hold Q = do it)");
			}
			if (text != _qText)
			{
				SetText(_qP, text);
				_qText = text;
				_draw.Text(_qP, text);
			}
			if (enabled != _qEnabled)
			{
				N.PromptEnabled(_qP, enabled);
				_qEnabled = enabled;
			}
			KatKeys.MarkInUse(QCtrl);
			if (!_qOn)
			{
				N.PromptRestart(_qP);
				N.PromptVisible(_qP, on: true);
				_qOn = true;
				_draw.Show(_qP, text, QCtrl, hold: true);
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("Q list show: " + ex.Message);
		}
	}

	private void QHide()
	{
		_qDown = false;
		if (_qP != 0)
		{
			try
			{
				N.PromptVisible(_qP, on: false);
			}
			catch
			{
			}
			try
			{
				if (N.PromptValid(_qP))
				{
					N.PromptDelete(_qP);
				}
			}
			catch
			{
			}
			_draw.Hide(_qP);
			_qP = 0;
		}
		_qOn = false;
		if (_qOwner == this)
		{
			_qOwner = null;
		}
	}

	public bool QNav(int step, int inner, bool fire, int now, string how)
	{
		if (!QListShowing)
		{
			return false;
		}
		List<Slot> items = _qItems;
		int j = Math.Max(1, _qBuiltN);
		if (_qIdx >= j)
		{
			_qIdx = 0;
		}
		Slot cur = ((_qIdx < items.Count) ? items[_qIdx] : null);
		if (step != 0)
		{
			_qIdx = ((_qIdx + step) % j + j) % j;
			_qInner = 0;
			_qCurId = ((_qIdx < items.Count) ? items[_qIdx].Id : null);
			Log.Dbg("Q list " + _name + ": " + how + " -> " + (_qIdx + 1) + "/" + j);
			return true;
		}
		if (inner != 0)
		{
			if (cur == null || cur.Tap == null)
			{
				return true;
			}
			int c = Math.Max(1, cur.TapCount);
			if (c <= 1)
			{
				return true;
			}
			int taps = ((inner > 0) ? 1 : (c - 1));
			for (int i = 0; i < taps; i++)
			{
				try
				{
					cur.Tap();
				}
				catch (Exception ex)
				{
					Log.Error(_name + " arrow tap '" + cur.Id + "': " + ex);
					break;
				}
			}
			_qInner = ((_qInner + ((inner > 0) ? 1 : (-1))) % c + c) % c;
			_cooldownUntil = Math.Max(_cooldownUntil, now + 120);
			return true;
		}
		if (!fire)
		{
			return true;
		}
		if (now < _cooldownUntil)
		{
			return true;
		}
		if (cur == null)
		{
			_curPage = ((_curPage == 0) ? 1 : 0);
			Log.Info("Q list: page -> " + (_curPage + 1) + " (" + how + ")");
			_qIdx = 0;
			_qCurId = null;
			return true;
		}
		if (!cur.Enabled || cur.Action == null)
		{
			Log.Dbg("Q list: '" + cur.Id + "' is greyed - " + how + " did nothing");
			return true;
		}
		Log.Info("Q list: '" + cur.Id + "' (" + cur.Text + ") fired by " + how + " (" + (_qIdx + 1) + "/" + j + ")");
		Action a = cur.Action;
		HideAll();
		QHide();
		_cooldownUntil = now + 450;
		_qCurId = null;
		_qIdx = 0;
		_qInner = 0;
		try
		{
			a();
		}
		catch (Exception ex2)
		{
			Log.Error(_name + " Q action '" + cur.Id + "': " + ex2);
		}
		return true;
	}
}
