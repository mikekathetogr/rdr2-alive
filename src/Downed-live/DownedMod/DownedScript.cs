using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DownedMod.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;

namespace DownedMod;

public partial class DownedScript : Script
{
	private sealed class Calmed
	{
		public int Ped;

		public uint OrigGroup;

		public int BlockUntil;

		public int LastRecalm;

		public int Recalms;
	}

	private enum St
	{
		Normal,
		Down,
		Transition
	}

	private sealed class DownData
	{
		public int Since;

		public int KoAwakeSince;

		public int PoseAt;

		public int NextAnimCheck;

		public int StartHp;

		public string Cause;

		public string CurDict;

		public string CurAnim;

		public bool Crawling;

		public int CrawlSince;

		public bool Nudge;

		public bool NudgeDecided;

		public Vector3 LastPos;

		public int LastPosAt;

		public bool Treating;

		public int TreatEnd;

		public int TreatStart;

		public int Attempts;

		public int Needed = -1;

		public int Severity = -1;

		public int NextTreatHint;

		public List<int> Candidates = new List<int>();

		public int ThreatAt;

		public int Decider;

		public int Phase;

		public int PhaseAt;

		public int WindowEnd;

		public int NextOrder;

		public int NextCountdown;

		public int NextAloneHint;

		public Faction Faction;

		public int Temper;

		public Outcome Outcome;

		public uint Rel;

		public uint Model;

		public string Who = "";

		public bool Pleaded;

		public bool GaveUp;
	}

	private enum Kind
	{
		Jail,
		Rob,
		Prisoner,
		Doctor,
		Camp
	}

	private sealed class Trans
	{
		public Kind K;

		public string Cause;

		public int Phase;

		public int At;

		public int StartedAt;

		public Vec3 Origin;

		public Vec3 Dest;

		public float DestHeading;

		public bool NeedGround;

		public bool KeepSpot;

		public float RefZ;

		public float Tol;

		public bool Fixed;

		public string PlaceName = "";

		public int Hours;

		public string Message = "";

		public int Decider;

		public uint DeciderModel;

		public uint DeciderRel;

		public Vec3 DeciderPos;

		public List<uint> GuardModels = new List<uint>();

		public bool Clean;
	}

	private sealed class Prison
	{
		public Vec3 Camp;

		public bool Tied;

		public bool Spotted;

		public bool Working;

		public int WorkEnd;

		public int NextSpotCheck;

		public int NextAnimCheck;

		public int NextWorkHint;

		public int Since;
	}

	private enum HAction
	{
		None,
		Treat,
		Ropes,
		FirstAid
	}

	private const ulong NA_SET_REL_GROUPS = 13773674009954236333uL;

	private const ulong NA_GET_REL_GROUPS = 11415340851948334684uL;

	private const ulong NA_COMBAT_ATTR = 11490816196028522521uL;

	private const ulong NA_SHOOTING = 3774412487161016737uL;

	private const ulong NA_IN_MELEE = 5629670148008661337uL;

	private const ulong NA_FREE_AIMING_AT = 11998007294941138605uL;

	private readonly Dictionary<int, Calmed> _calmed = new Dictionary<int, Calmed>();

	private readonly Dictionary<uint, int> _groupOrig = new Dictionary<uint, int>();

	private uint _calmGroup;

	private uint _playerGroup;

	private bool _cfDowned;

	private int _cfStartAt;

	private int _graceUntil;

	private int _nextGuard;

	private int _nextScan;

	private int _aimAt;

	private int _aimPed;

	private object _lastHostageClearedAt;

	private bool _aggroBusUp;

	private bool _inOwnSweep;

	private bool _guardNew;

	internal Config Cfg;

	internal PersistentState State;

	private string _dir = ".";

	private bool _killed;

	private bool _init;

	private bool _wasLoading;

	private int _player;

	private int _frame;

	private int _errors;

	private St _st;

	private readonly Queue<KeyEventArgs> _keys = new Queue<KeyEventArgs>();

	private bool _weSetInvincible;

	private bool _weSetIgnore;

	private int _protectUntil;

	private int _nextIgnoreAssert;

	private bool _armed = true;

	private int _rearmAt;

	private int _ragdollSince;

	private bool _wasDead;

	private bool _pendingDoctor;

	private int _aliveSince;

	private Vector3 _lastAlivePos;

	private int _weakUntil;

	private int _nextHousekeep;

	private readonly HashSet<uint> _law = new HashSet<uint>();

	private readonly Dictionary<uint, int> _tempers = new Dictionary<uint, int>();

	private readonly Dictionary<uint, string> _relNames = new Dictionary<uint, string>();

	private uint _addReason;

	private int _courageIdx = 4;

	private uint _cTreat;

	private uint _cPlead;

	private uint _cMoveUpOnly;

	private uint _cMoveUD;

	private uint _cWhistle;

	private uint _cJump;

	private uint _cSprint;

	private uint _cEnter;

	private uint _cAttack;

	private uint _cAim;

	private uint _cMelee;

	private uint _cGrapple;

	private uint _cWheel;

	private uint _cNextW;

	private uint _cPrevW;

	private uint _cSelNextW;

	private uint _cSelPrevW;

	private uint _cReload;

	private uint _cMoveLR;

	private Func<int, string> _woundsQuery;

	private Func<string, int, string, bool> _woundsCmd;

	private int _nextWoundsTry;

	private bool _woundsLogged;

	private readonly HashSet<string> _badDicts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _requested = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private DownData _down;

	private DownData _execPending;

	private Trans _trans;

	private Prison _prison;

	private readonly List<int> _guards = new List<int>();

	private int _pH;

	private int _pG;

	private int _pW;

	private int _group;

	private PromptDraw _draw = new PromptDraw("Downed");

	private int _pU;

	private uint _cGiveUp;

	private int _holdStartU;

	private bool _waitReleaseU;

	private int _nextBleedLog;

	private bool _pReg;

	private bool _pFail;

	private bool _pNeedReset;

	private IntPtr _lit = IntPtr.Zero;

	private readonly Dictionary<string, IntPtr> _pStr = new Dictionary<string, IntPtr>();

	private readonly Dictionary<int, string> _pText = new Dictionary<int, string>();

	private readonly HashSet<int> _pVisible = new HashSet<int>();

	private readonly Dictionary<int, int> _pInGroup = new Dictionary<int, int>();

	private int _holdStartH;

	private int _holdStartG;

	private bool _waitReleaseH;

	private bool _waitReleaseG;

	private string _groupTitle = "Downed";

	private HAction _hAction;

	private volatile int _giveUpReqAt;

	private readonly List<int> _hubMe = new List<int>(1);

	private readonly PromptDraw _drawT = new PromptDraw("Downed-T");

	private readonly bool[] _debOn = new bool[5];

	private readonly int[] _debSince = new int[5];

	private readonly bool[] _debWant = new bool[5];

	private string _tText;

	private bool _tLogged;

	private const int DebH = 0;

	private const int DebG = 1;

	private const int DebW = 2;

	private const int DebU = 3;

	private const int DebT = 4;

	private Vec3 _placed;

	private int _placedUntil;

	private Vec3 _lastSafe;

	private bool _haveSafe;

	private int _nextSafeAt;

	private int _airSince;

	private int _nextGuardAt;

	private bool _frozenByUs;

	private int _unfreezeAt;

	private int _unfreezeHardAt;

	private bool _placedFixed;

	internal static int Now
	{
		get
		{
			try
			{
				return Game.GameTime;
			}
			catch
			{
				return 0;
			}
		}
	}

	private void AggroBusUp()
	{
		if (_aggroBusUp)
		{
			return;
		}
		_aggroBusUp = true;
		try
		{
			AppDomain.CurrentDomain.SetData("DownedMod.v1.Ceasefire", (Func<bool>)(() => _cfDowned));
			AppDomain.CurrentDomain.SetData("DownedMod.v1.AggroReset", (Func<string, int>)((string why) => AggroSweep(why, respawn: false, 0)));
			// 0.1.31 (Mike 12 Dec 21:56: "now i gave up, they kinda bugged out and left me"): when Hostage calls off a surrender
			// (21:55:35 "BROKEN") our ceasefire kept the Laramies' groups calm until you attacked 20 s later, so they wandered off.
			// Hostage now calls this to end our ceasefire at the same moment. Kill: Downed.ini [Downed] CeasefireEndBus=false.
			AppDomain.CurrentDomain.SetData("DownedMod.v1.CeasefireEnd", (Action<string>)delegate(string why)
			{
				if (Cfg.CeasefireEndBus0131)
				{
					EndCeasefire(why ?? "Hostage called it off");
				}
			});
			AppDomain.CurrentDomain.SetData("DownedMod.v1.Aggro.Version", "downed-aggro 1.0 (0.1.14)");
			_lastHostageClearedAt = AppDomain.CurrentDomain.GetData("HostageMod.v1.AggroClearedAt");
		}
		catch (Exception ex)
		{
			Log.Error("aggro bus: " + ex.Message);
		}
	}

	private void AggroBusDown()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("DownedMod.v1.Ceasefire", null);
			AppDomain.CurrentDomain.SetData("DownedMod.v1.AggroReset", null);
			AppDomain.CurrentDomain.SetData("DownedMod.v1.CeasefireEnd", null);
		}
		catch
		{
		}
	}

	private unsafe uint CalmGroup()
	{
		if (_calmGroup != 0)
		{
			return _calmGroup;
		}
		uint num = 0u;
		try
		{
			PED.ADD_RELATIONSHIP_GROUP("DOWNED_CALM", &num);
		}
		catch
		{
		}
		if (num == 0)
		{
			num = N.Hash("REL_CIVMALE");
		}
		_calmGroup = num;
		return num;
	}

	private static int GroupRel(uint a, uint b)
	{
		try
		{
			return Function.Call<int>(11415340851948334684uL, (InputArgument[])(object)new InputArgument[2]
			{
				(InputArgument)(a),
				(InputArgument)(b)
			});
		}
		catch
		{
			return 3;
		}
	}

	private static void SetGroupRel(int rel, uint a, uint b)
	{
		try
		{
			Function.Call(13773674009954236333uL, (InputArgument[])(object)new InputArgument[3]
			{
				(InputArgument)(rel),
				(InputArgument)(a),
				(InputArgument)(b)
			});
		}
		catch
		{
		}
	}

	private bool AggroExcluded(int h, int keepPed)
	{
		if (h == keepPed && keepPed != 0)
		{
			return true;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> func && func(h))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("HostageMod.v1.Held") is Func<int, string> func2 && func2(h) != null)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("HostageMod.v1.IsHandsUp") is Func<int, bool> func3 && func3(h))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void CalmPed(int h, int now, string why)
	{
		if (N.DeadNpc(h))
		{
			return;
		}
		Calmed value;
		bool flag = !_calmed.TryGetValue(h, out value);
		if (flag)
		{
			value = new Calmed
			{
				Ped = h
			};
			try
			{
				value.OrigGroup = N.RelGroup(h);
			}
			catch
			{
			}
			_calmed[h] = value;
		}
		try
		{
			N.KeepTask(h, on: false);
		}
		catch
		{
		}
		try
		{
			N.ClearTasks(h);
		}
		catch
		{
		}
		try
		{
			if (!N.DeadNpc(h))
			{
				Function.Call(11490816196028522521uL, (InputArgument[])(object)new InputArgument[3]
				{
					(InputArgument)(h),
					(InputArgument)(46),
					(InputArgument)(false)
				});
			}
		}
		catch
		{
		}
		try
		{
			if (N.RelGroup(h) != CalmGroup())
			{
				N.SetRelGroup(h, CalmGroup());
			}
		}
		catch
		{
		}
		if (Cfg.AggroCalmBlockMs > 0)
		{
			try
			{
				N.BlockEvents(h, on: true);
			}
			catch
			{
			}
			value.BlockUntil = now + Cfg.AggroCalmBlockMs;
		}
		value.LastRecalm = now;
		if (!flag)
		{
			value.Recalms++;
		}
	}

	private void NeutralGroup(uint g)
	{
		if (g != 0 && g != _playerGroup && g != _calmGroup && !_groupOrig.ContainsKey(g))
		{
			int num = GroupRel(g, _playerGroup);
			if (num >= 4)
			{
				_groupOrig[g] = num;
				SetGroupRel(Cfg.AggroNeutralRel, g, _playerGroup);
				SetGroupRel(Cfg.AggroNeutralRel, _playerGroup, g);
			}
		}
	}

	private void RestoreGroups(string why)
	{
		if (_groupOrig.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, int> item in _groupOrig)
		{
			SetGroupRel(item.Value, item.Key, _playerGroup);
			SetGroupRel(item.Value, _playerGroup, item.Key);
		}
		if (Cfg.AggroLog)
		{
			Log.Info("aggro: " + _groupOrig.Count + " group(s) back to their own relationship (" + why + ")");
		}
		_groupOrig.Clear();
	}

	internal int AggroSweep(string why, bool respawn, int keepPed)
	{
		return AggroSweep(why, respawn, keepPed, full: true);
	}

	internal int AggroSweep(string why, bool respawn, int keepPed, bool full)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		if (!Cfg.AggroEnabled)
		{
			return 0;
		}
		int num = N.PlayerPed();
		if (num == 0)
		{
			return 0;
		}
		_inOwnSweep = true;
		int now = Now;
		int num2 = 0;
		int count = _groupOrig.Count;
		try
		{
			AggroBusUp();
			_playerGroup = N.RelGroup(num);
			CalmGroup();
			SetGroupRel(Cfg.AggroCalmRel, _calmGroup, _playerGroup);
			SetGroupRel(Cfg.AggroCalmRel, _playerGroup, _calmGroup);
			HashSet<int> hashSet = new HashSet<int>();
			try
			{
				if (_down != null)
				{
					foreach (int candidate in _down.Candidates)
					{
						hashSet.Add(candidate);
					}
					if (_down.Decider != 0)
					{
						hashSet.Add(_down.Decider);
					}
				}
			}
			catch
			{
			}
			Vector3 b = N.Coords(num);
			Ped[] array;
			try
			{
				array = World.GetAllPeds();
			}
			catch
			{
				array = (Ped[])(object)new Ped[0];
			}
			int num3 = 0;
			Ped[] array2 = array;
			foreach (Ped val in array2)
			{
				if ((Entity)(object)val == (Entity)null || ++num3 > Cfg.AggroScanCap)
				{
					continue;
				}
				int handle = ((PoolObject)val).Handle;
				if (handle == 0 || handle == num || !N.Exists(handle) || N.IsDead(handle) || N.DeadNpc(handle) || !N.IsHuman(handle))
				{
					continue;
				}
				float num4 = Dist(N.Coords(handle), b);
				if (!(num4 > Cfg.AggroRadius))
				{
					bool flag = false;
					int num5 = 3;
					uint num6 = 0u;
					try
					{
						flag = N.InCombatWith(handle, num);
					}
					catch
					{
					}
					try
					{
						num5 = N.Relationship(handle, num);
					}
					catch
					{
					}
					try
					{
						num6 = N.RelGroup(handle);
					}
					catch
					{
					}
					bool flag2 = num5 >= 4 || (num6 != 0 && num6 != _calmGroup && GroupRel(num6, _playerGroup) >= 4);
					bool num7 = flag || hashSet.Contains(handle) || _calmed.ContainsKey(handle) || (full && flag2 && num4 <= Cfg.AggroHateRadius);
					if (flag2)
					{
						NeutralGroup(num6);
					}
					if (num7 && !AggroExcluded(handle, keepPed))
					{
						CalmPed(handle, now, why);
						num2++;
					}
				}
			}
			if (Cfg.AggroClearWanted)
			{
				try
				{
					N.ClearWantedLevel();
					N.ClearWantedScore();
				}
				catch
				{
				}
			}
			_guardNew = full || (_cfDowned && _guardNew);
			_cfDowned = true;
			_cfStartAt = now;
			_graceUntil = now + Cfg.AggroGraceMs;
			_nextGuard = now + Cfg.AggroGuardTickMs;
			_nextScan = now + Cfg.AggroGuardScanMs;
			_aimAt = 0;
			_aimPed = 0;
			try
			{
				AppDomain.CurrentDomain.SetData("DownedMod.v1.AggroClearedAt", now);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Log.Error("aggro sweep: " + ex.Message);
		}
		finally
		{
			_inOwnSweep = false;
		}
		Log.Info("AGGRO reset (" + why + (respawn ? ", respawn" : "") + "): calmed " + num2 + " ped(s), " + (_groupOrig.Count - count) + " hostile group(s) neutral for " + Cfg.AggroGraceMs / 1000 + " s, wanted cleared=" + Cfg.AggroClearWanted + ((keepPed != 0) ? (", decider " + keepPed + " keeps his task") : "") + " | ceasefire ON until you attack");
		return num2;
	}

	private void EndCeasefire(string why)
	{
		if (!_cfDowned)
		{
			return;
		}
		_cfDowned = false;
		RestoreGroups("ceasefire over");
		int num = 0;
		foreach (Calmed value in _calmed.Values)
		{
			try
			{
				if (N.Exists(value.Ped))
				{
					N.BlockEvents(value.Ped, on: false);
					if (!N.IsDead(value.Ped) && value.OrigGroup != 0 && value.OrigGroup != _calmGroup)
					{
						N.SetRelGroup(value.Ped, value.OrigGroup);
						num++;
					}
				}
			}
			catch
			{
			}
		}
		_calmed.Clear();
		Log.Info("aggro: ceasefire over - " + why + " (" + num + " calmed men back in their own groups; normal fights from here)");
	}

	private unsafe bool PlayerAttacked(int pl, int now)
	{
		try
		{
			if (Cfg.AggroShotEndsCeasefire && Function.Call<bool>(3774412487161016737uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(pl) }))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (Cfg.AggroMeleeEndsCeasefire && Function.Call<bool>(5629670148008661337uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(pl) }) && N.ControlPressed(N.Hash("INPUT_MELEE_ATTACK")))
			{
				return true;
			}
		}
		catch
		{
		}
		if (Cfg.AggroAimEndsCeasefire && _calmed.Count > 0)
		{
			int num = 0;
			try
			{
				if (!Function.Call<bool>(11998007294941138605uL, (InputArgument[])(object)new InputArgument[2]
				{
					(InputArgument)(N.PlayerId()),
					(InputArgument)(&num)
				}))
				{
					num = 0;
				}
			}
			catch
			{
				num = 0;
			}
			if (num != 0 && _calmed.ContainsKey(num))
			{
				if (_aimPed != num)
				{
					_aimPed = num;
					_aimAt = now;
				}
				else if (now - _aimAt >= Cfg.AggroAimBreakMs)
				{
					return true;
				}
			}
			else
			{
				_aimPed = 0;
			}
		}
		return false;
	}

	private void AggroTick(int now)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		if (!Cfg.AggroEnabled)
		{
			return;
		}
		AggroBusUp();
		int player = _player;
		if (player == 0)
		{
			return;
		}
		if (Cfg.AggroFollowHostageK && !_inOwnSweep)
		{
			object obj = null;
			try
			{
				obj = AppDomain.CurrentDomain.GetData("HostageMod.v1.AggroClearedAt");
			}
			catch
			{
			}
			if (obj != null && !obj.Equals(_lastHostageClearedAt))
			{
				_lastHostageClearedAt = obj;
				if (!_cfDowned || now - _cfStartAt > 2000)
				{
					AggroSweep("Hostage surrender / clear", respawn: false, 0, full: false);
				}
			}
		}
		if (!_cfDowned)
		{
			return;
		}
		if (PlayerAttacked(player, now))
		{
			EndCeasefire("you attacked");
		}
		else
		{
			if (now < _nextGuard)
			{
				return;
			}
			_nextGuard = now + Cfg.AggroGuardTickMs;
			bool flag = now < _graceUntil;
			if (!flag && _groupOrig.Count > 0 && Cfg.AggroRestoreGroupsAfterGrace)
			{
				RestoreGroups("window over, calmed men stay calm");
			}
			Vector3 b = N.Coords(player);
			List<int> list = null;
			foreach (Calmed value in _calmed.Values)
			{
				try
				{
					if (!N.Exists(value.Ped) || N.IsDead(value.Ped) || N.DeadNpc(value.Ped) || Dist(N.Coords(value.Ped), b) > Cfg.AggroReleaseDist)
					{
						(list ?? (list = new List<int>())).Add(value.Ped);
						if (N.Exists(value.Ped) && !N.IsDead(value.Ped) && value.OrigGroup != 0)
						{
							N.BlockEvents(value.Ped, on: false);
							N.SetRelGroup(value.Ped, value.OrigGroup);
						}
						continue;
					}
					if (value.BlockUntil != 0 && now >= value.BlockUntil)
					{
						N.BlockEvents(value.Ped, on: false);
						value.BlockUntil = 0;
					}
					if (N.InCombatWith(value.Ped, player))
					{
						CalmPed(value.Ped, now, "re-aggro");
						if (Cfg.AggroLog && value.Recalms <= 3)
						{
							Log.Info("aggro guard: ped " + value.Ped + " went for you again without cause - calmed (x" + value.Recalms + ")");
						}
					}
				}
				catch
				{
				}
			}
			if (list != null)
			{
				foreach (int item in list)
				{
					_calmed.Remove(item);
				}
			}
			if (!flag)
			{
				return;
			}
			if (Cfg.AggroLawDuringGrace && Cfg.AggroClearWanted)
			{
				try
				{
					N.ClearWantedLevel();
				}
				catch
				{
				}
			}
			if (!Cfg.AggroGuardNewPeds || !_guardNew || now < _nextScan)
			{
				return;
			}
			_nextScan = now + Cfg.AggroGuardScanMs;
			Ped[] array;
			try
			{
				array = World.GetAllPeds();
			}
			catch
			{
				array = (Ped[])(object)new Ped[0];
			}
			int num = 0;
			int num2 = 0;
			Ped[] array2 = array;
			foreach (Ped val in array2)
			{
				if ((Entity)(object)val == (Entity)null || ++num > Cfg.AggroScanCap)
				{
					continue;
				}
				int handle = ((PoolObject)val).Handle;
				if (handle != 0 && handle != player && !_calmed.ContainsKey(handle) && N.Exists(handle) && !N.IsDead(handle) && !N.DeadNpc(handle) && N.IsHuman(handle) && !(Dist(N.Coords(handle), b) > Cfg.AggroGuardRadius))
				{
					bool flag2 = false;
					try
					{
						flag2 = N.InCombatWith(handle, player);
					}
					catch
					{
					}
					if (flag2 && !AggroExcluded(handle, (_st == St.Down && _down != null) ? _down.Decider : 0))
					{
						CalmPed(handle, now, "new attacker in window");
						num2++;
					}
				}
			}
			if (num2 > 0 && Cfg.AggroLog)
			{
				Log.Info("aggro guard: " + num2 + " new attacker(s) inside the window calmed (" + (_graceUntil - now) / 1000 + " s left)");
			}
		}
	}

	private void AggroShutdown()
	{
		try
		{
			RestoreGroups("script unload");
		}
		catch
		{
		}
		foreach (Calmed value in _calmed.Values)
		{
			try
			{
				if (N.Exists(value.Ped))
				{
					N.BlockEvents(value.Ped, on: false);
					if (!N.IsDead(value.Ped) && value.OrigGroup != 0)
					{
						N.SetRelGroup(value.Ped, value.OrigGroup);
					}
				}
			}
			catch
			{
			}
		}
		_calmed.Clear();
		AggroBusDown();
	}

	private void ClearAggro(string why)
	{
		int keepPed = ((why.StartsWith("pleaded") && _st == St.Down && _down != null) ? _down.Decider : 0);
		try
		{
			AggroSweep(why, respawn: false, keepPed);
		}
		catch (Exception ex)
		{
			Log.Error("aggro sweep: " + ex.Message);
		}
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("HostageMod.v1.AggroClear") is Func<string, int> func))
			{
				Log.Info("aggro: Hostage AggroClear bus missing - " + why);
			}
			else
			{
				int num = func("Downed: " + why);
				Log.Info("AGGRO cleared (Hostage): " + num + " peds (Downed: " + why + ")");
			}
		}
		catch (Exception ex2)
		{
			Log.Error("aggro clear: " + ex2.Message);
		}
		try
		{
			_lastHostageClearedAt = AppDomain.CurrentDomain.GetData("HostageMod.v1.AggroClearedAt");
		}
		catch
		{
		}
	}

	private void CleanRespawn(int now, string cause)
	{
		Vec3 camp;
		float heading;
		string why;
		bool flag = ReadOutfitCamp(out camp, out heading, out why);
		if (flag)
		{
			StartTransition(now, Kind.Camp, cause + " (clean, camp)", 0);
			if (_trans != null)
			{
				_trans.Dest = CampOffset(camp, heading, 0f - Cfg.GiveUpCampBedDist, 0f);
				_trans.DestHeading = heading + 180f;
				_trans.PlaceName = "camp";
				_trans.NeedGround = true;
				_trans.KeepSpot = true;
				_trans.Hours = Cfg.CleanCampHours;
				_trans.Clean = true;
			}
		}
		else
		{
			StartTransition(now, Kind.Doctor, cause, 0);
			if (_trans != null)
			{
				_trans.Clean = true;
			}
		}
		string[] obj = new string[5] { "CLEAN respawn (", cause, ") -> ", null, null };
		string text;
		if (!flag)
		{
			text = "doctor (" + why + ")";
		}
		else
		{
			Vec3 vec = camp;
			text = "camp " + vec.ToString();
		}
		obj[3] = text;
		obj[4] = ((_trans == null) ? " - transition did not start!" : "");
		Log.Info(string.Concat(obj));
	}

	private void CleanStrip(Trans t)
	{
		int num = 0;
		int num2 = 0;
		if (Cfg.CleanTakeCash)
		{
			num = SafeCash();
			if (num > 0 && !N.TakeCash(num))
			{
				Log.Error("clean: could not take cash " + num);
			}
		}
		if (Cfg.CleanTakeValuables)
		{
			int num3 = 1;
			try
			{
				int num4 = Function.Call<int>(1428261904970051171uL, (InputArgument[])(object)new InputArgument[1] { (InputArgument)(_player) });
				if (num4 > 0)
				{
					num3 = num4;
				}
			}
			catch
			{
			}
			uint num5 = N.Hash("REMOVE_REASON_DEFAULT");
			string[] array = (Cfg.CleanValuables ?? "").Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length == 0)
				{
					continue;
				}
				uint num6 = N.Hash(text);
				try
				{
					int num7 = Function.Call<int>(16683567631077702622uL, (InputArgument[])(object)new InputArgument[3]
					{
						(InputArgument)(num3),
						(InputArgument)(num6),
						(InputArgument)(false)
					});
					if (num7 > 0)
					{
						bool flag = Function.Call<bool>(12976432436848844238uL, (InputArgument[])(object)new InputArgument[4]
						{
							(InputArgument)(num3),
							(InputArgument)(num6),
							(InputArgument)(num7),
							(InputArgument)(num5)
						});
						if (flag)
						{
							num2 += num7;
						}
						Log.Info("clean: valuables " + text + " x" + num7 + (flag ? " taken" : " remove FAILED"));
					}
				}
				catch (Exception ex)
				{
					Log.Error("clean valuable " + text + ": " + ex.Message);
				}
			}
		}
		SetWakeHealth(1f);
		WoundsCommand("heal");
		t.Message = ((t.K == Kind.Camp) ? "You wake up at camp. " : ("You wake up at the doctor's in " + t.PlaceName + ". ")) + Cfg.CleanMessage;
		Log.Info("CLEAN strip: cash " + Money.Dollars(num) + ", valuables " + num2 + " (guns never taken) -> " + ((t.K == Kind.Camp) ? "camp" : t.PlaceName));
	}

	private bool IsWoundsKoDown(DownData d)
	{
		if (d != null && d.Cause != null)
		{
			return d.Cause.StartsWith("knocked out (Wounds)", StringComparison.Ordinal);
		}
		return false;
	}

	private bool WoundsSaysBleeding()
	{
		try
		{
			WoundsInfo woundsInfo = QueryWounds();
			if (woundsInfo == null || !woundsInfo.Valid)
			{
				return true;
			}
			string text = woundsInfo.Raw ?? "";
			int num = text.IndexOf("wounds=", StringComparison.Ordinal);
			if (num < 0)
			{
				return false;
			}
			string text2 = text.Substring(num + 7);
			int num2 = text2.IndexOf(';');
			if (num2 >= 0)
			{
				text2 = text2.Substring(0, num2);
			}
			string[] array = text2.Split('|');
			foreach (string text3 in array)
			{
				if (text3.Length == 0)
				{
					continue;
				}
				switch (text3.Split('@')[0])
				{
				case "Bruise":
				case "Concussion":
				case "Fracture":
				case "Sprain":
					continue;
				}
				if (!text3.Contains("+bandaged") && !text3.Contains("+sealed") && !text3.Contains("+tourniquet"))
				{
					return true;
				}
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	public DownedScript()
	{
		_dir = ResolveDir(out var how);
		Log.FilePath = Path.Combine(_dir, "Downed.log");
		Log.Reset();
		Log.Info("---- session start, log=" + Log.FilePath + " (dir from " + how + ")");
		Cfg = Config.Load(Path.Combine(_dir, "Downed.ini"));
		try
		{
			KatKeys.LoadIni(Path.Combine(_dir, "Downed.ini"), "Downed", 90, Log.Info, PromptDraw.VarString, PromptDraw.KeyOf);
		}
		catch
		{
		}
		try
		{
			KatHold.LoadIni(Path.Combine(_dir, "Downed.ini"), 4, "Downed", Log.Info);
		}
		catch
		{
		}
		PromptDraw.HubLegacyText = KatKeys.LegacyText;
		if (!KatKeys.LegacyText)
		{
			Cfg.PromptStyle = "native";
		}
		Log.Debug = Cfg.DebugLog;
		Log.Info("Downed mod v" + typeof(DownedScript).Assembly.GetName().Version?.ToString() + " loading. Enabled=" + Cfg.Enabled + " ini=" + Cfg.Path + " found=" + Cfg.FileFound);
		Log.Info("config: " + Cfg.Summary());
		State = PersistentState.Load(Path.Combine(_dir, "Downed.state.ini"));
		if (!Cfg.DoctorAutoCharge && Cfg.DoctorForgiveDebtWhenOff && State != null && State.DebtCents > 0)
		{
			Log.Info("doctor: AutoCharge off - old debt " + Money.Dollars(State.DebtCents) + " forgiven (pay the doctor yourself)");
			State.DebtCents = 0;
			State.Save();
		}
		try
		{
			AppDomain.CurrentDomain.SetData("DownedMod.v1.State", (Func<string>)(() => _st.ToString().ToLowerInvariant() + ((_prison != null && _prison.Tied) ? ";tied" : "")));
			AppDomain.CurrentDomain.SetData("DownedMod.v1.IsDowned", (Func<bool>)(() => _st != 0 || (_prison != null && _prison.Tied)));
			AppDomain.CurrentDomain.SetData("DownedMod.v1.GiveUp", (Action)delegate
			{
				int now = Now;
				_giveUpReqAt = ((now == 0) ? 1 : now);
			});
		}
		catch (Exception ex)
		{
			Log.Error("AppDomain publish: " + ex.Message);
		}
		((Script)this).Tick += OnTick;
		((Script)this).KeyDown += OnKeyDown;
		((Script)this).Aborted += OnAborted;
	}

	private string ResolveDir(out string how)
	{
		try
		{
			string text = Path.Combine(Log.GameDir(), "scripts");
			if (Directory.Exists(text))
			{
				how = "game exe\\scripts";
				return text;
			}
		}
		catch
		{
		}
		try
		{
			string baseDirectory = ((Script)this).BaseDirectory;
			if (!string.IsNullOrEmpty(baseDirectory) && Directory.Exists(baseDirectory))
			{
				how = "Script.BaseDirectory";
				return baseDirectory;
			}
		}
		catch
		{
		}
		try
		{
			string codeBase = typeof(DownedScript).Assembly.CodeBase;
			if (!string.IsNullOrEmpty(codeBase))
			{
				string directoryName = Path.GetDirectoryName(new Uri(codeBase).LocalPath);
				if (Directory.Exists(directoryName))
				{
					how = "Assembly.CodeBase";
					return directoryName;
				}
			}
		}
		catch
		{
		}
		try
		{
			string text2 = Path.Combine(Directory.GetCurrentDirectory(), "scripts");
			if (Directory.Exists(text2))
			{
				how = "cwd\\scripts";
				return text2;
			}
		}
		catch
		{
		}
		how = "fallback .";
		return ".";
	}

	private void Hint(string msg)
	{
		try
		{
			string text = Cfg.HintsOnScreen ?? "auto";
			if (Cfg.ShowHints && (text == "always" || (text == "auto" && (_draw.LegacyOn || Cfg.PromptStyle == "legacy"))))
			{
				RDR2.UI.Screen.DisplaySubtitle(msg);
			}
		}
		catch
		{
		}
		Log.Dbg("hint: " + msg);
	}

	private static Vec3 V(Vector3 v)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Vec3(v.X, v.Y, v.Z);
	}

	private static float Dist(Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = a.Z - b.Z;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	internal static uint Joaat(string s)
	{
		uint num = 0u;
		byte[] bytes = Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant());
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

	private static uint Ctl(string name, string dflt)
	{
		return Joaat(string.IsNullOrWhiteSpace(name) ? dflt : name.Trim());
	}

	private void Init()
	{
		string[] array = (Cfg.LawRelGroups ?? "").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length > 0)
			{
				uint num = N.Hash(text);
				_law.Add(num);
				_relNames[num] = text;
			}
		}
		foreach (KeyValuePair<string, int> temper in Cfg.Tempers)
		{
			uint key = N.Hash(temper.Key);
			_tempers[key] = temper.Value;
			_relNames[key] = temper.Key;
		}
		_addReason = ((!string.IsNullOrWhiteSpace(Cfg.AddReason) && !(Cfg.AddReason.Trim() == "0")) ? N.Hash(Cfg.AddReason.Trim()) : 0u);
		try
		{
			_courageIdx = 3;
		}
		catch
		{
		}
		_cTreat = Ctl(Cfg.TreatControl, "INPUT_WHISTLE");
		_cPlead = Ctl(Cfg.PleadControl, "INPUT_INTERACT_OPTION1");
		_cGiveUp = Ctl(Cfg.GiveUpControl, "INPUT_CONTEXT_X");
		_cMoveUpOnly = Joaat("INPUT_MOVE_UP_ONLY");
		_cMoveUD = Joaat("INPUT_MOVE_UD");
		_cMoveLR = Joaat("INPUT_MOVE_LR");
		_cWhistle = Joaat("INPUT_WHISTLE");
		_cJump = Joaat("INPUT_JUMP");
		_cSprint = Joaat("INPUT_SPRINT");
		_cEnter = Joaat("INPUT_ENTER");
		_cAttack = Joaat("INPUT_ATTACK");
		_cAim = Joaat("INPUT_AIM");
		_cMelee = Joaat("INPUT_MELEE_ATTACK");
		_cGrapple = Joaat("INPUT_MELEE_GRAPPLE");
		_cWheel = Joaat("INPUT_OPEN_WHEEL_MENU");
		CtrlWatch.TabBlockAllowed = () => _st == St.Down || (_prison != null && _prison.Tied);
		_cNextW = Joaat("INPUT_NEXT_WEAPON");
		_cPrevW = Joaat("INPUT_PREV_WEAPON");
		_cSelNextW = Joaat("INPUT_SELECT_NEXT_WEAPON");
		_cSelPrevW = Joaat("INPUT_SELECT_PREV_WEAPON");
		_cReload = Joaat("INPUT_RELOAD");
		_init = true;
		Log.Info("init: law groups=" + _law.Count + " gang tempers=" + _tempers.Count + " addReason=0x" + _addReason.ToString("X8") + " courageAttr=" + _courageIdx + " treatCtl=0x" + _cTreat.ToString("X8") + " pleadCtl=0x" + _cPlead.ToString("X8"));
	}

	private void OnTick(object sender, EventArgs e)
	{
		long t = TickProf.Begin();
		try
		{
			OnTickInner(sender, e);
		}
		finally
		{
			TickProf.Lap(3);
			TickProf.End(t, "Downed");
		}
	}

	private void OnTickInner(object sender, EventArgs e)
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			KatKeys.Tick();
		}
		catch
		{
		}
		try
		{
			KatHold.Tick();
			HubHoldTick();
		}
		catch
		{
		}
		TickProf.Lap(0);
		if (_killed || !Cfg.Enabled)
		{
			return;
		}
		try
		{
			if (Game.IsLoading || N.LoadingScreen())
			{
				_wasLoading = true;
				return;
			}
			if (_wasLoading)
			{
				_wasLoading = false;
				OnGameLoaded();
			}
			if (!_init)
			{
				Init();
			}
			_frame++;
			int now = Now;
			while (_keys.Count > 0)
			{
				HandleKey(_keys.Dequeue(), now);
			}
			if (_killed)
			{
				return;
			}
			_player = N.PlayerPed();
			if (_player == 0 || !N.Exists(_player))
			{
				return;
			}
			TickProf.Lap(1);
			try
			{
				BountyWipeTick0132(now);
			}
			catch
			{
			}
			try
			{
				LawOwnerTick0135();
				LawLoopTick0134(now);
				RulesTick0136();
			}
			catch (Exception ex0134)
			{
				Log.Dbg("law loop: " + ex0134.Message);
			}
			TryWoundsBridge(now);
			TickProf.Lap(2);
			if (N.IsDead(_player))
			{
				OnPlayerDead(now);
				return;
			}
			if (_wasDead)
			{
				_wasDead = false;
				_aliveSince = now;
				Log.Info("player alive again (respawned)" + (_pendingDoctor ? ", doctor wake-up pending" : ""));
				if (Cfg.AggroOnRespawn && !_pendingDoctor)
				{
					AggroSweep("vanilla respawn", respawn: true, 0);
				}
			}
			_lastAlivePos = N.Coords(_player);
			try
			{
				AggroTick(now);
			}
			catch (Exception ex)
			{
				Log.Error("aggro tick: " + ex.Message);
			}
			if (_pendingDoctor && _st == St.Normal && now - _aliveSince >= Cfg.AfterDeathDelayMs)
			{
				bool flag = true;
				try
				{
					flag = N.FadedIn();
				}
				catch
				{
				}
				if (flag)
				{
					_pendingDoctor = false;
					if (!MissionBlocked())
					{
						if (Cfg.CleanEnabled && Cfg.CleanOnDeath)
						{
							CleanRespawn(now, "death");
						}
						else
						{
							StartTransition(now, Kind.Doctor, "death", 0);
						}
					}
				}
			}
			ExecTick(now);
			BledKillTick0130(now);
			switch (_st)
			{
			case St.Normal:
				NormalTick(now);
				break;
			case St.Down:
				DownTick(now);
				break;
			case St.Transition:
				TransitionTick(now);
				break;
			}
			PrisonTick(now);
			SafetyTick(now);
			FrameEffects(now);
			if (now >= _nextHousekeep)
			{
				_nextHousekeep = now + 1000;
				Housekeep(now);
			}
			PromptsTick(now);
			PromptGroupFrame();
			_errors = 0;
		}
		catch (Exception ex2)
		{
			OnError("tick", ex2);
		}
	}

	private void OnError(string where, Exception ex)
	{
		_errors++;
		Log.Error(where + " (#" + _errors + "): " + ex);
		if (_errors >= Cfg.MaxErrorsBeforeKill)
		{
			Log.Error("too many errors in a row, Downed turns itself off.");
			Kill("errors");
		}
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		// BugMark F12 note box open (Mike 13-14 Dec "THE F12 MENU SHOULD LOCK THE KEYBOARD UNTIL I FINISH THE REPORTS"): no keys.
		if (AppDomain.CurrentDomain.GetData("BugMark.v1.Typing") is bool bmT && bmT)
		{
			return;
		}
		try
		{
			if (_keys.Count < 32)
			{
				_keys.Enqueue(e);
			}
		}
		catch
		{
		}
	}

	private void HandleKey(KeyEventArgs e, int now)
	{
		if (!Cfg.KillSwitch.Matches(e.KeyCode, e.Control, e.Shift, e.Alt))
		{
			return;
		}
		bool flag = _st == St.Down || _down != null;
		Kill("kill switch");
		try
		{
			if (flag && _player != 0 && N.Exists(_player) && !N.IsDead(_player))
			{
				if (N.Health(_player) < Cfg.GetUpHealth)
				{
					N.SetHealth(_player, Cfg.GetUpHealth);
				}
				N.ClearTasksNow(_player);
				WoundsCommand("stabilize");
				Log.Info("kill switch: you were down -> stood up (hp " + N.Health(_player) + ", Wounds stabilized)");
			}
			else
			{
				Log.Info("kill switch: Downed off (you were not down)");
			}
		}
		catch (Exception ex)
		{
			Log.Error("kill switch get-up: " + ex.Message);
		}
		try
		{
			RDR2.UI.Screen.DisplaySubtitle("Downed mod OFF (kill switch). Reload scripts to turn it back on.");
		}
		catch
		{
		}
	}

	private void OnAborted(object sender, EventArgs e)
	{
		Log.Info("script aborted (reload / game exit), cleaning up");
		Cleanup("aborted", fadeIn: false);
		try
		{
			AggroShutdown();
		}
		catch
		{
		}
		Log.FlushNow();
	}

	private void Kill(string why)
	{
		Log.Info("KILL: " + why);
		Cleanup(why, fadeIn: true);
		_killed = true;
	}

	private void Cleanup(string why, bool fadeIn)
	{
		try
		{
			Unfreeze("cleanup: " + why);
		}
		catch
		{
		}
		try
		{
			if (fadeIn || _trans != null)
			{
				N.FadeIn(500);
			}
		}
		catch
		{
		}
		try
		{
			if (_down != null)
			{
				StopPose(immediate: true);
			}
		}
		catch
		{
		}
		try
		{
			ReleaseDecider();
		}
		catch
		{
		}
		_execPending = null;
		try
		{
			ReleaseGuards("cleanup");
		}
		catch
		{
		}
		try
		{
			if (_prison != null && _prison.Tied)
			{
				Untie(hint: false, null);
			}
		}
		catch
		{
		}
		_prison = null;
		try
		{
			if (_weSetInvincible)
			{
				N.SetPlayerInvincible(on: false);
				if (_player != 0)
				{
					N.SetInvincible(_player, on: false);
				}
			}
		}
		catch
		{
		}
		_weSetInvincible = false;
		try
		{
			if (_weSetIgnore)
			{
				N.EveryoneIgnorePlayer(on: false);
			}
		}
		catch
		{
		}
		_weSetIgnore = false;
		try
		{
			PromptsDispose();
		}
		catch
		{
		}
		_st = St.Normal;
		_down = null;
		_trans = null;
		_weakUntil = 0;
		Log.Info("cleanup done (" + why + ")");
	}

	private void OnGameLoaded()
	{
		Log.Info("game (re)loaded: resetting runtime state");
		_down = null;
		_trans = null;
		_prison = null;
		_execPending = null;
		_guards.Clear();
		_st = St.Normal;
		_weSetInvincible = false;
		_weSetIgnore = false;
		_pendingDoctor = false;
		_wasDead = false;
		_armed = true;
		_weakUntil = 0;
		try
		{
			PromptsDispose();
		}
		catch
		{
		}
	}

	private bool MissionBlocked()
	{
		if (!Cfg.DisableDuringMissions)
		{
			return false;
		}
		try
		{
			return Game.IsMissionActive;
		}
		catch
		{
			return false;
		}
	}

	private void OnPlayerDead(int now)
	{
		if (!_wasDead)
		{
			_wasDead = true;
			ClearAggro("you died");
			Log.Info("player died (state=" + _st.ToString() + "). Vanilla death flow runs; AfterVanillaDeath=" + Cfg.AfterVanillaDeath);
			if (_st != 0 || _prison != null || _execPending != null)
			{
				Cleanup("player died", fadeIn: false);
			}
			if (((Cfg.AfterVanillaDeath == "doctor" && Cfg.DoctorEnabled) || (Cfg.CleanEnabled && Cfg.CleanOnDeath)) && !MissionBlocked())
			{
				_pendingDoctor = true;
			}
		}
	}

	private void NormalTick(int now)
	{
		int num = N.Health(_player);
		if (!_armed && num >= Cfg.RearmHealth)
		{
			_armed = true;
			Log.Dbg("re-armed at hp=" + num);
		}
		bool flag = !_armed;
		if (now < _rearmAt || _execPending != null)
		{
			return;
		}
		if (N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player) || MissionBlocked())
		{
			_ragdollSince = 0;
		}
		else
		{
			if (Cfg.SkipIfAlreadyInvincible && !_weSetInvincible && N.PlayerInvincible())
			{
				return;
			}
			string text = null;
			bool flag2 = N.IsRagdoll(_player);
			if (flag2)
			{
				if (_ragdollSince == 0)
				{
					_ragdollSince = now;
				}
			}
			else
			{
				_ragdollSince = 0;
			}
			if (Cfg.SaveFromDeath && num <= Cfg.CriticalHealth)
			{
				text = "critical health";
			}
			else if (Cfg.DownOnWoundsBledOut && _bledKillAt0130 == 0 && WoundsSaysBledOut0130())
			{
				text = "bled out (Wounds)";
			}
			else if (Cfg.DownOnWoundsKo && WoundsSaysPlayerOut())
			{
				text = "knocked out (Wounds)";
			}
			else if (flag)
			{
				text = null;
			}
			else if (Cfg.DownOnLowHealth && num <= Cfg.DownedHealth)
			{
				text = "low health";
			}
			else if (Cfg.DownOnWrithe && N.IsInWrithe(_player))
			{
				text = "writhe";
			}
			else if (flag2 && Cfg.RagdollDownedMs > 0 && now - _ragdollSince >= Cfg.RagdollDownedMs && num <= Cfg.RagdollDownedHealth)
			{
				text = "stuck on the ground";
			}
			if (text != null)
			{
				EnterDown(now, text, num);
			}
		}
	}

	private void FrameEffects(int now)
	{
		if (_st == St.Down || _st == St.Transition || now < _protectUntil)
		{
			if (!_weSetInvincible)
			{
				N.SetPlayerInvincible(on: true);
				N.SetInvincible(_player, on: true);
				_weSetInvincible = true;
				Log.Dbg("protection ON");
			}
			int num = N.Health(_player);
			if (num > 0 && num < Cfg.FloorHealth)
			{
				N.SetHealth(_player, Cfg.FloorHealth);
			}
		}
		else if (_weSetInvincible)
		{
			N.SetPlayerInvincible(on: false);
			N.SetInvincible(_player, on: false);
			_weSetInvincible = false;
			Log.Dbg("protection OFF");
		}
		if ((_st == St.Down && Cfg.IgnoreWhileDowned) || _st == St.Transition || (_prison != null && _prison.Tied && !_prison.Spotted))
		{
			if (!_weSetIgnore || now >= _nextIgnoreAssert)
			{
				N.EveryoneIgnorePlayer(on: true);
				_weSetIgnore = true;
				_nextIgnoreAssert = now + 1000;
			}
		}
		else if (_weSetIgnore)
		{
			N.EveryoneIgnorePlayer(on: false);
			_weSetIgnore = false;
			Log.Dbg("ignore gate OFF");
		}
		if (_st == St.Down)
		{
			N.DisableControlExempt(_cJump, "downed-down");
			N.DisableControlExempt(_cSprint, "downed-down");
			N.DisableControlExempt(_cEnter, "downed-down");
			N.DisableControlExempt(_cAttack, "downed-down");
			N.DisableControlExempt(_cAim, "downed-down");
			N.DisableControlExempt(_cMelee, "downed-down");
			N.DisableControlExempt(_cGrapple, "downed-down");
			N.DisableControlExempt(_cMoveUD, "downed-down");
			N.DisableControlExempt(_cMoveLR, "downed-down");
			N.DisableControl(_cMoveUpOnly);
			N.DisableControlExempt(_cReload, "downed-down");
		}
		if (_prison != null && _prison.Tied)
		{
			N.DisableControlExempt(_cAttack, "downed-tied");
			N.DisableControlExempt(_cAim, "downed-tied");
			N.DisableControlExempt(_cMelee, "downed-tied");
			N.DisableControlExempt(_cGrapple, "downed-tied");
			N.DisableControlExempt(_cReload, "downed-tied");
			N.DisableControlExempt(_cEnter, "downed-tied");
		}
		if (now < _weakUntil && _st == St.Normal)
		{
			N.MaxMoveBlend(_player, 1f);
			N.DisableControlExempt(_cSprint, "downed-down");
		}
	}

	private void Housekeep(int now)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_guards.Count > 0 && (_prison == null || !_prison.Tied))
		{
			Vector3 b = N.Coords(_player);
			bool flag = true;
			foreach (int guard in _guards)
			{
				if (N.Exists(guard) && !N.IsDead(guard) && Dist(N.Coords(guard), b) < (float)Cfg.GuardCleanupDistance)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				ReleaseGuards("player far away");
			}
		}
		if (_prison != null && !_prison.Tied && _guards.Count == 0)
		{
			Log.Info("captivity over");
			_prison = null;
		}
		if (_st != 0 || !Cfg.DoctorAutoCharge || State.DebtCents <= 0 || !(Cfg.DebtCollectRadius > 0f))
		{
			return;
		}
		Place place = Places.Nearest(Cfg.Doctors, V(N.Coords(_player)));
		if (place == null || !(place.Pos.Dist2D(V(N.Coords(_player))) <= Cfg.DebtCollectRadius))
		{
			return;
		}
		int num = SafeCash();
		if (num > 0)
		{
			int num2 = Math.Min(num, State.DebtCents);
			if (N.TakeCash(num2))
			{
				State.DebtCents -= num2;
				State.Save();
				Hint("The doctor takes " + Money.Dollars(num2) + " you owed him." + ((State.DebtCents > 0) ? (" Still owed: " + Money.Dollars(State.DebtCents) + ".") : " Debt settled."));
				Log.Info("debt paid " + num2 + "c, left " + State.DebtCents + "c");
			}
		}
	}

	private int SafeCash()
	{
		try
		{
			return Math.Max(0, N.Cash());
		}
		catch (Exception ex)
		{
			Log.Error("cash read: " + ex.Message);
			return 0;
		}
	}

	private void TryWoundsBridge(int now)
	{
		if ((!Cfg.UseWoundsMod && !Cfg.HealWithWoundsMod) || (_woundsQuery != null && _woundsCmd != null) || now < _nextWoundsTry)
		{
			return;
		}
		_nextWoundsTry = now + 3000;
		try
		{
			_woundsQuery = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") as Func<int, string>;
			_woundsCmd = AppDomain.CurrentDomain.GetData("WoundsMod.v1.Command") as Func<string, int, string, bool>;
			if (_woundsQuery != null && !_woundsLogged)
			{
				_woundsLogged = true;
				Log.Info("Wounds mod bridge found (query=" + (_woundsQuery != null) + " cmd=" + (_woundsCmd != null) + ")");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("wounds bridge: " + ex.Message);
		}
	}

	private bool WoundsSaysAwake(int ped)
	{
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") is Func<int, string> func))
			{
				return true;
			}
			string text = func(ped) ?? "";
			return text != "unconscious" && text != "lfd" && text != "dead";
		}
		catch
		{
			return true;
		}
	}

	private bool WoundsSaysPlayerOut()
	{
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") is Func<int, string> func))
			{
				return false;
			}
			string text = func(_player) ?? "";
			return text == "unconscious" || text == "lfd";
		}
		catch
		{
			return false;
		}
	}

	private WoundsInfo QueryWounds()
	{
		if (!Cfg.UseWoundsMod || _woundsQuery == null)
		{
			return null;
		}
		try
		{
			return WoundsInfo.Parse(_woundsQuery(_player));
		}
		catch (Exception ex)
		{
			Log.Error("wounds query: " + ex.Message);
			return null;
		}
	}

	private void WoundsCommand(string cmd)
	{
		if (_woundsCmd == null)
		{
			return;
		}
		try
		{
			Log.Info("wounds command '" + cmd + "' -> " + _woundsCmd(cmd, _player, ""));
		}
		catch (Exception ex)
		{
			Log.Error("wounds command " + cmd + ": " + ex.Message);
		}
	}

	private bool DictReady(string dict)
	{
		if (string.IsNullOrEmpty(dict) || _badDicts.Contains(dict))
		{
			return false;
		}
		if (N.AnimDictLoaded(dict))
		{
			return true;
		}
		if (!_requested.Contains(dict))
		{
			_requested.Add(dict);
			if (!N.AnimDictExists(dict))
			{
				_badDicts.Add(dict);
				Log.Error("anim dict '" + dict + "' does not exist in this game build; that animation is skipped");
				return false;
			}
			N.RequestAnimDict(dict);
		}
		return false;
	}

	private void EnterDown(int now, string cause, int hp)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		DownData downData = new DownData
		{
			Since = now,
			Cause = cause,
			StartHp = hp,
			PoseAt = now + 1200,
			ThreatAt = now + Cfg.ThreatPickDelayMs
		};
		try
		{
			downData.Candidates = ScanThreats();
		}
		catch (Exception ex)
		{
			Log.Error("threat scan: " + ex.Message);
		}
		_down = downData;
		_st = St.Down;
		try
		{
			if (!_weSetInvincible)
			{
				N.SetPlayerInvincible(on: true);
				N.SetInvincible(_player, on: true);
				_weSetInvincible = true;
				Log.Dbg("protection ON (enter down)");
			}
			if (hp < Cfg.FloorHealth)
			{
				N.SetHealth(_player, Cfg.FloorHealth);
				Log.Info("caught at hp=" + hp + ", lifted to " + N.Health(_player));
			}
		}
		catch (Exception ex2)
		{
			Log.Error("enter-down protect: " + ex2.Message);
		}
		Log.Info("DOWN: cause=" + cause + " hp=" + hp + "/" + N.MaxHealth(_player) + " threats=" + downData.Candidates.Count + " pos=" + V(N.Coords(_player)).ToString() + ((_prison != null && _prison.Tied) ? " (tied prisoner)" : ""));
		if (Cfg.ForceDown && !N.IsRagdoll(_player) && !N.IsInWrithe(_player))
		{
			try
			{
				N.Ragdoll(_player, 1000, 2000);
			}
			catch (Exception ex3)
			{
				Log.Error("ragdoll: " + ex3.Message);
			}
		}
		string msg = "You're down.";
		Hint(msg);
	}

	private void ExitDown(int now, string reason, bool grace)
	{
		Log.Info("DOWN END: " + reason + " after " + ((_down != null) ? ((now - _down.Since) / 1000) : 0) + "s");
		StopPose(immediate: false);
		ReleaseDecider();
		_down = null;
		_st = St.Normal;
		_rearmAt = now + 3000;
		_armed = N.Health(_player) >= Cfg.RearmHealth;
		if (grace)
		{
			_protectUntil = now + Cfg.GetUpGraceMs;
		}
	}

	private void DownTick(int now)
	{
		DownData down = _down;
		if (down == null)
		{
			_st = St.Normal;
			return;
		}
		if (N.IsOnMount(_player) || N.IsInVehicle(_player))
		{
			ExitDown(now, "mounted / in a vehicle", grace: false);
			return;
		}
		int num = N.Health(_player);
		if (BledOutTick0130(now, down))
		{
			return;
		}
		if (Cfg.KoOneDown && IsWoundsKoDown(down) && now - down.Since < 120000)
		{
			if (WoundsSaysPlayerOut())
			{
				down.KoAwakeSince = 0;
			}
			else
			{
				if (down.KoAwakeSince == 0)
				{
					down.KoAwakeSince = now;
				}
				if (now - down.KoAwakeSince >= 400)
				{
					Hint("You come to.");
					ExitDown(now, "came to (Wounds: knockout over, hp=" + num + ")", grace: true);
					return;
				}
			}
		}
		else if (!down.Treating && num >= Cfg.RearmHealth && now - down.Since > 1500)
		{
			Hint("You find the strength to get up.");
			ExitDown(now, "healed by item/other mod (hp=" + num + ")", grace: true);
			return;
		}
		PoseTick(now, down);
		TreatTick(now, down, num);
		if (_down != null && _st == St.Down)
		{
			ThreatTick(now, down);
		}
	}

	private float ReadForward()
	{
		float val = Math.Max(N.DisabledNormal(_cMoveUpOnly), N.ControlNormal(_cMoveUpOnly));
		float val2 = 0f - Math.Min(N.DisabledNormal(_cMoveUD), N.ControlNormal(_cMoveUD));
		return Math.Max(val, val2);
	}

	private void PoseTick(int now, DownData d)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (now < d.PoseAt)
		{
			return;
		}
		if (N.IsRagdoll(_player))
		{
			if (now - d.Since < Cfg.ForcePoseAfterMs)
			{
				return;
			}
			Log.Dbg("still ragdolled after " + Cfg.ForcePoseAfterMs + "ms: forcing our pose");
			N.ClearTasksNow(_player);
		}
		if (d.Treating)
		{
			EnsureAnim(d, Cfg.TreatDict, Cfg.TreatAnim, now);
			d.Crawling = false;
			return;
		}
		float num = (Cfg.CrawlEnabled ? ReadForward() : 0f);
		bool flag = num > 0.25f;
		if (flag && !d.Crawling)
		{
			d.Crawling = true;
			d.CrawlSince = now;
			d.LastPos = N.Coords(_player);
			d.LastPosAt = now;
		}
		else if (!flag && d.Crawling)
		{
			d.Crawling = false;
		}
		if (!flag && Cfg.PoseMode == "none")
		{
			if (d.CurAnim != null)
			{
				StopPose(immediate: false);
			}
		}
		else if ((EnsureAnim(d, Cfg.CrawlDict, flag ? Cfg.CrawlMoveAnim : Cfg.CrawlIdleAnim, now) || flag) && flag)
		{
			Crawl(now, d, num);
		}
	}

	private bool EnsureAnim(DownData d, string dict, string anim, int now)
	{
		if (!DictReady(dict))
		{
			return false;
		}
		bool flag = d.CurDict == dict && d.CurAnim == anim;
		if (flag && now < d.NextAnimCheck)
		{
			return true;
		}
		if (!flag || !N.IsPlayingAnim(_player, dict, anim))
		{
			N.PlayAnim(_player, dict, anim, -1, Cfg.CrawlAnimFlags);
			if (!flag)
			{
				Log.Dbg("pose: " + dict + "/" + anim);
			}
			d.CurDict = dict;
			d.CurAnim = anim;
		}
		d.NextAnimCheck = now + 500;
		return true;
	}

	private void StopPose(bool immediate)
	{
		DownData down = _down;
		if (down == null)
		{
			return;
		}
		try
		{
			if (down.CurAnim != null)
			{
				N.StopAnim(_player, down.CurDict, down.CurAnim);
			}
			if (immediate)
			{
				N.ClearTasksNow(_player);
			}
			else
			{
				N.ClearTasks(_player);
			}
		}
		catch (Exception ex)
		{
			Log.Error("stop pose: " + ex.Message);
		}
		down.CurDict = (down.CurAnim = null);
	}

	private static float Wrap180(float a)
	{
		while (a > 180f)
		{
			a -= 360f;
		}
		while (a < -180f)
		{
			a += 360f;
		}
		return a;
	}

	private void Crawl(int now, DownData d, float fwd)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.016f;
		try
		{
			num = Math.Max(0.001f, Math.Min(0.1f, Game.FrameTime));
		}
		catch
		{
		}
		float num2 = N.Heading(_player);
		float num3 = Wrap180(N.CamYaw() - num2);
		float num4 = Cfg.CrawlTurnRateDeg * num;
		if (Math.Abs(num3) > 1f)
		{
			N.SetHeading(_player, num2 + Math.Max(0f - num4, Math.Min(num4, num3)));
		}
		Vector3 val = N.Coords(_player);
		if (!d.NudgeDecided)
		{
			if (Cfg.CrawlNudge == "always")
			{
				d.Nudge = true;
				d.NudgeDecided = true;
			}
			else if (Cfg.CrawlNudge == "never")
			{
				d.Nudge = false;
				d.NudgeDecided = true;
			}
			else if (now - d.CrawlSince >= 800 && now - d.LastPosAt >= 400)
			{
				float num5 = (float)Math.Sqrt((val.X - d.LastPos.X) * (val.X - d.LastPos.X) + (val.Y - d.LastPos.Y) * (val.Y - d.LastPos.Y));
				d.Nudge = num5 < 0.04f;
				d.NudgeDecided = true;
				Log.Info("crawl: anim moved " + num5.ToString("0.000") + "m in " + (now - d.LastPosAt) + "ms -> " + (d.Nudge ? "scripted movement (nudge) ON" : "root motion, no nudge"));
			}
			else if (now - d.LastPosAt >= 400 && now - d.CrawlSince < 800)
			{
				d.LastPos = val;
				d.LastPosAt = now;
			}
		}
		if (!d.Nudge)
		{
			return;
		}
		double num6 = (double)N.Heading(_player) * Math.PI / 180.0;
		float num7 = Cfg.CrawlNudgeSpeed * num * Math.Min(1f, fwd);
		float x = val.X + (float)(0.0 - Math.Sin(num6)) * num7;
		float y = val.Y + (float)Math.Cos(num6) * num7;
		float z = val.Z;
		if (N.GroundZ(x, y, val.Z + 1f, out var gz) && N.GroundZ(val.X, val.Y, val.Z + 1f, out var gz2))
		{
			if (Math.Abs(gz - gz2) > Cfg.CrawlMaxStep)
			{
				return;
			}
			z = val.Z + (gz - gz2);
		}
		N.SetCoordsNoOffset(_player, x, y, z);
	}

	private void OnTreatPrompt(int now)
	{
		DownData down = _down;
		if (down != null && !down.Treating && Cfg.SelfTreatEnabled)
		{
			int hp = N.Health(_player);
			if (down.Needed < 0)
			{
				WoundsInfo woundsInfo = QueryWounds();
				down.Severity = Treat.Severity(hp, Cfg.DownedHealth, woundsInfo);
				down.Needed = Treat.AttemptsNeeded(down.Severity, Cfg.Treat);
				Log.Info("self-treat assessment: severity=" + down.Severity + " attemptsNeeded=" + down.Needed + " hp=" + hp + ((woundsInfo != null && woundsInfo.Valid) ? (" wounds='" + woundsInfo.Raw + "' organScore=" + woundsInfo.OrganScore + " blood=" + woundsInfo.Blood) : " (no Wounds data, health only)"));
			}
			if (down.Needed == 0)
			{
				Hint("It's too bad to fix alone. Crawl to cover, plead, or hope someone finds you.");
				return;
			}
			down.Treating = true;
			down.TreatStart = now;
			down.TreatEnd = now + Treat.DurationMs(down.Severity, Cfg.Treat);
			down.NextTreatHint = 0;
			down.Crawling = false;
			Log.Info("self-treat attempt " + (down.Attempts + 1) + "/" + down.Needed + " for " + (down.TreatEnd - now) + "ms");
		}
	}

	private void TreatTick(int now, DownData d, int hp)
	{
		if (!d.Treating)
		{
			return;
		}
		if (Cfg.CrawlEnabled && ReadForward() > 0.5f)
		{
			d.Treating = false;
			Hint("You stop pressing on the wound.");
			Log.Dbg("treat cancelled by crawling");
			return;
		}
		if (now >= d.NextTreatHint)
		{
			d.NextTreatHint = now + 1000;
		}
		if (now >= d.TreatEnd)
		{
			d.Treating = false;
			d.Attempts++;
			if (d.Attempts >= d.Needed)
			{
				GetUp(now, d);
				return;
			}
			Hint("Your hands shake and the bleeding won't stop. " + d.Attempts + "/" + d.Needed);
			Log.Info("self-treat attempt " + d.Attempts + " failed (needs " + d.Needed + ")");
		}
	}

	private void GetUp(int now, DownData d)
	{
		if (N.Health(_player) < Cfg.GetUpHealth)
		{
			N.SetHealth(_player, Cfg.GetUpHealth);
		}
		if (Cfg.UseWoundsMod)
		{
			WoundsCommand("stabilize");
		}
		if (Cfg.KoOneDown && IsWoundsKoDown(d))
		{
			WoundsCommand("wake");
		}
		_weakUntil = now + Cfg.WeakSeconds * 1000;
		Hint("You drag yourself up. You're weak: walk, don't run.");
		ExitDown(now, "self-treated (severity " + d.Severity + ", " + d.Attempts + " tries)", grace: true);
	}

	private List<int> ScanThreats()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		List<KeyValuePair<float, int>> list = new List<KeyValuePair<float, int>>();
		Vector3 b = N.Coords(_player);
		Ped[] allPeds;
		try
		{
			allPeds = World.GetAllPeds();
		}
		catch (Exception ex)
		{
			Log.Error("GetAllPeds: " + ex.Message);
			return new List<int>();
		}
		int num = 0;
		Ped[] array = allPeds;
		foreach (Ped val in array)
		{
			if ((Entity)(object)val == (Entity)null || ++num > 400)
			{
				continue;
			}
			int handle = ((PoolObject)val).Handle;
			if (handle == 0 || handle == _player || !N.Exists(handle) || N.IsDead(handle) || !N.IsHuman(handle))
			{
				continue;
			}
			float num2 = Dist(N.Coords(handle), b);
			if (!(num2 > Cfg.ThreatRadius))
			{
				bool num3 = N.InCombatWith(handle, _player);
				int num4 = N.Relationship(handle, _player);
				if (num3 || (num4 == 5 && num2 <= Cfg.HateRadius))
				{
					list.Add(new KeyValuePair<float, int>(num2, handle));
				}
			}
		}
		return list.OrderBy(delegate(KeyValuePair<float, int> k)
		{
			KeyValuePair<float, int> keyValuePair2 = k;
			return keyValuePair2.Key;
		}).Select(delegate(KeyValuePair<float, int> k)
		{
			KeyValuePair<float, int> keyValuePair = k;
			return keyValuePair.Value;
		}).ToList();
	}

	private bool ValidDecider(int p)
	{
		if (p != 0 && N.Exists(p) && !N.IsDead(p) && !N.IsHogtied(p) && !N.IsInWrithe(p) && !N.IsFatallyInjured(p) && !N.IsFleeing(p))
		{
			if (!N.IsRagdoll(p))
			{
				return WoundsSaysAwake(p);
			}
			return false;
		}
		return false;
	}

	private void ThreatTick(int now, DownData d)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		if (d.Decider == 0)
		{
			if (now < d.ThreatAt)
			{
				return;
			}
			d.ThreatAt = now + 2000;
			if (!PickDecider(now, d) && Cfg.AloneBleedOut && (!Cfg.KoOneDown || !IsWoundsKoDown(d) || WoundsSaysBleeding()))
			{
				string why;
				int num = BleedOutMs(d, out why) - (now - d.Since);
				if (now >= _nextBleedLog)
				{
					_nextBleedLog = now + 10000;
					Log.Info("bleed-out: " + Math.Max(0, num / 1000) + "s left (" + why + ")");
				}
				if (num <= 0)
				{
					Log.Info("BLED OUT (" + why + ") -> doctor");
					Hint("Everything goes dark.");
					StartTransition(now, Kind.Doctor, "bled out", 0);
				}
				else if (now >= d.NextAloneHint)
				{
					d.NextAloneHint = now + 20000;
					Hint("Nobody's coming. You're bleeding out.");
				}
			}
			return;
		}
		int decider = d.Decider;
		if (!ValidDecider(decider))
		{
			Log.Info("decider " + decider + " gone (dead/fled/down); picking another");
			ReleaseDecider();
			d.ThreatAt = now + 1500;
			return;
		}
		float num2 = Dist(N.Coords(decider), N.Coords(_player));
		if (num2 > Cfg.LoseDeciderDistance)
		{
			Log.Info("decider " + decider + " too far (" + num2.ToString("0") + "m)");
			ReleaseDecider();
			d.ThreatAt = now + 1500;
		}
		else if (d.Phase == 1)
		{
			bool flag = num2 <= Cfg.StopDistance + 0.8f;
			if (flag || now - d.PhaseAt > Cfg.ApproachTimeoutMs)
			{
				d.Phase = 2;
				d.PhaseAt = now;
				d.WindowEnd = now + WindowFor(d.Outcome);
				if (d.GaveUp)
				{
					d.WindowEnd = now;
				}
				if (d.Outcome == Outcome.Execute || d.Outcome == Outcome.Arrest)
				{
					if (N.IsArmed(decider))
					{
						N.AimAt(decider, _player, -1);
					}
					else
					{
						N.TurnToFace(decider, _player, -1);
					}
				}
				else
				{
					N.TurnToFace(decider, _player, -1);
				}
				Log.Info("decider " + decider + " " + (flag ? "arrived" : ("timed out approaching (" + num2.ToString("0") + "m)")) + ", window " + (d.WindowEnd - now) + "ms for " + d.Outcome);
				Hint(WindowLine(d));
				d.NextCountdown = now + 2500;
			}
			else if (now >= d.NextOrder)
			{
				N.GoToEntity(decider, _player, Cfg.StopDistance, (num2 > 15f) ? 2f : 1f);
				d.NextOrder = now + 3000;
			}
		}
		else if (d.Phase == 2)
		{
			if (now >= d.NextCountdown && d.Outcome == Outcome.Execute && !d.Treating)
			{
				d.NextCountdown = now + 2000;
				Math.Max(0, (d.WindowEnd - now + 999) / 1000);
			}
			if (now >= d.WindowEnd)
			{
				Resolve(now, d);
			}
		}
	}

	private void ExecTick(int now)
	{
		DownData execPending = _execPending;
		if (execPending != null)
		{
			if (N.IsDead(_player) || now - execPending.PhaseAt > 6000)
			{
				_execPending = null;
			}
			else if (now - execPending.PhaseAt >= 1500)
			{
				Log.Info("execution: forcing death");
				N.SetHealth(_player, 0);
			}
		}
	}

	private bool PickDecider(int now, DownData d)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(d.Candidates);
		if (list.Count == 0 || !list.Any(ValidDecider))
		{
			try
			{
				foreach (int item in ScanThreats())
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			catch
			{
			}
		}
		foreach (int item2 in list)
		{
			if (ValidDecider(item2) && !(Dist(N.Coords(item2), N.Coords(_player)) > Cfg.ThreatRadius * 1.5f))
			{
				d.Decider = item2;
				d.Rel = N.RelGroup(item2);
				d.Model = N.Model(item2);
				int value;
				if (_law.Contains(d.Rel))
				{
					d.Faction = Faction.Law;
					value = 30;
				}
				else if (_tempers.TryGetValue(d.Rel, out value))
				{
					d.Faction = Faction.Gang;
				}
				else
				{
					d.Faction = Faction.Other;
					value = Cfg.Temper.OtherTemper;
				}
				_relNames.TryGetValue(d.Rel, out var value2);
				d.Who = FriendlyName(value2, d.Faction);
				int courage = 5;
				try
				{
					courage = N.AttributeRank(item2, _courageIdx);
				}
				catch
				{
				}
				int friendsDead = CountDeadFriends(d.Rel, N.Coords(_player));
				d.Temper = Decide.Temper(value, courage, friendsDead, d.Model, Cfg.Temper);
				d.Outcome = Decide.Pick(d.Faction, d.Temper, Cfg.Temper);
				Log.Info("decider " + item2 + ": rel=0x" + d.Rel.ToString("X8") + " (" + (value2 ?? "unknown") + ") faction=" + d.Faction.ToString() + " base=" + value + " courage=" + courage + " friendsDead=" + friendsDead + " model=0x" + d.Model.ToString("X8") + " -> temper=" + d.Temper + " outcome=" + d.Outcome);
				if (d.Outcome == Outcome.None)
				{
					d.Decider = 0;
					return false;
				}
				N.BlockEvents(item2, on: true);
				N.KeepTask(item2, on: true);
				N.GoToEntity(item2, _player, Cfg.StopDistance, 1f);
				d.Phase = 1;
				d.PhaseAt = now;
				d.NextOrder = now + 3000;
				Hint(ApproachLine(d));
				return true;
			}
		}
		return false;
	}

	private int CountDeadFriends(uint rel, Vector3 around)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped val in allPeds)
			{
				if ((Entity)(object)val == (Entity)null)
				{
					continue;
				}
				int handle = ((PoolObject)val).Handle;
				if (handle != 0 && N.Exists(handle) && N.IsDead(handle) && N.IsHuman(handle) && N.RelGroup(handle) == rel)
				{
					if (Dist(N.Coords(handle), around) <= 80f)
					{
						num++;
					}
					if (num >= 20)
					{
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("dead friends scan: " + ex.Message);
		}
		return num;
	}

	private static string FriendlyName(string rel, Faction f)
	{
		if (f == Faction.Law)
		{
			if (!(rel == "REL_PINKERTONS"))
			{
				if (!(rel == "REL_BOUNTY_HUNTER"))
				{
					return "lawman";
				}
				return "bounty hunter";
			}
			return "Pinkerton";
		}
		return rel switch
		{
			"REL_GANG_ODRISCOLL" => "O'Driscoll", 
			"REL_GANG_LEMOYNE_RAIDERS" => "Lemoyne Raider", 
			"REL_GANG_MURFREE_BROOD" => "Murfree", 
			"REL_GANG_SKINNER_BROTHERS" => "Skinner", 
			"REL_GANG_LARAMIE_GANG" => "Laramie", 
			"REL_GANG_CREOLE" => "Night Folk", 
			"REL_UNICRIMINALS" => "Del Lobo", 
			_ => "outlaw", 
		};
	}

	private int WindowFor(Outcome o)
	{
		return o switch
		{
			Outcome.Arrest => Cfg.ArrestWindowMs, 
			Outcome.Rob => Cfg.RobWindowMs, 
			Outcome.Prisoner => Cfg.PrisonerWindowMs, 
			_ => Cfg.ExecuteWindowMs, 
		};
	}

	private string ApproachLine(DownData d)
	{
		return d.Outcome switch
		{
			Outcome.Arrest => "A " + d.Who + " walks over to arrest you.", 
			Outcome.Rob => "The " + d.Who + " walks over, eyeing your pockets.", 
			Outcome.Prisoner => "The " + d.Who + " walks over with a rope.", 
			_ => "The " + d.Who + " walks over to finish you.", 
		};
	}

	private string WindowLine(DownData d)
	{
		return d.Outcome switch
		{
			Outcome.Arrest => "\"Don't move. You're under arrest.\"", 
			Outcome.Rob => "\"Let's see what you got.\"", 
			Outcome.Prisoner => "\"Tie him up. The boss'll want a word.\"", 
			_ => "He raises his gun.", 
		};
	}

	private void OnPleadPrompt(int now)
	{
		ClearAggro("pleaded / hands up while down");
		DownData down = _down;
		if (down == null || down.Decider == 0 || down.Phase < 1 || down.Phase > 2)
		{
			return;
		}
		if (down.Outcome == Outcome.Arrest)
		{
			down.GaveUp = true;
			if (down.Phase == 2)
			{
				down.WindowEnd = now;
			}
			Hint("You raise a shaking hand. \"Alright... alright.\"");
			Log.Info("player gave up to the law");
		}
		else if (!down.Pleaded)
		{
			down.Pleaded = true;
			int temper = down.Temper;
			Outcome outcome = down.Outcome;
			down.Temper = Math.Max(0, down.Temper - Cfg.Temper.PleadDrop);
			down.Outcome = Decide.Pick(down.Faction, down.Temper, Cfg.Temper);
			Log.Info("plead: temper " + temper + " -> " + down.Temper + ", outcome " + outcome.ToString() + " -> " + down.Outcome);
			if (down.Outcome == outcome)
			{
				Hint("\"Beg all you want.\"");
			}
			else if (down.Outcome == Outcome.Rob)
			{
				Hint("He spits. \"Fine. Empty your pockets and crawl home.\"");
			}
			else if (down.Outcome == Outcome.Prisoner)
			{
				Hint("He lowers the gun. \"You'll be worth more alive. Tie him.\"");
			}
			else
			{
				Hint("\"Shut up.\"");
			}
			if (down.Phase == 2)
			{
				down.WindowEnd = Math.Max(down.WindowEnd, now + Math.Min(WindowFor(down.Outcome), 6000));
			}
		}
	}

	private void OnGiveUp(int now)
	{
		ClearAggro("gave up");
		DownData down = _down;
		if (down == null || _st != St.Down)
		{
			return;
		}
		down.Treating = false;
		if (CrewPickup0135(now))
		{
			return;
		}
		if (Cfg.CleanEnabled && Cfg.CleanOnGiveUp && (down.Decider == 0 || down.Outcome != Outcome.Arrest))
		{
			Log.Info("GIVE UP -> clean respawn (decider " + down.Decider + ", outcome " + down.Outcome.ToString() + ")");
			Hint("You stop fighting it. Hands in your pockets, then black.");
			CleanRespawn(now, "gave up");
			return;
		}
		if (down.Decider == 0)
		{
			PickDecider(now, down);
		}
		Vec3 dest;
		float heading;
		string why;
		if (down.Decider != 0)
		{
			Outcome outcome = down.Outcome;
			if (down.Outcome == Outcome.Execute)
			{
				down.Outcome = Outcome.Prisoner;
			}
			down.GaveUp = true;
			if (down.Phase < 1)
			{
				down.Phase = 1;
				down.PhaseAt = now;
			}
			down.WindowEnd = now;
			Log.Info("GIVE UP: to " + down.Who + " (" + down.Faction.ToString() + ") outcome " + outcome.ToString() + " -> " + down.Outcome);
			Hint("You raise a shaking hand. \"Alright... alright.\"");
		}
		else if (TryOutfitRescue(out dest, out heading, out why))
		{
			string text = why;
			Vec3 vec = dest;
			Log.Info("GIVE UP: " + text + " -> camp " + vec.ToString());
			Hint("You stop fighting it. A familiar voice, then black.");
			StartTransition(now, Kind.Camp, "gave up (dragged to camp)", 0);
			if (_trans != null)
			{
				_trans.Dest = dest;
				_trans.DestHeading = heading;
				_trans.PlaceName = "camp";
				_trans.NeedGround = true;
				_trans.KeepSpot = true;
				_trans.Hours = Cfg.GiveUpCampHours;
				_trans.Message = "One of your men hauled you back to camp. You come to on your bedroll.";
			}
		}
		else
		{
			Log.Info("GIVE UP: nobody around, passing out -> doctor (" + why + ")");
			Hint("You stop fighting it and black out.");
			StartTransition(now, Kind.Doctor, "gave up (passed out)", 0);
		}
	}

	private int BleedOutMs(DownData d, out string why)
	{
		int num = Cfg.AloneBleedOutSeconds * 1000;
		why = "alone " + Cfg.AloneBleedOutSeconds + "s";
		WoundsInfo woundsInfo = QueryWounds();
		if (woundsInfo != null && woundsInfo.Valid)
		{
			string text = woundsInfo.Raw ?? "";
			if (woundsInfo.Blood <= 0.01f && Cfg.BloodZeroBleedOutSeconds * 1000 < num)
			{
				num = Cfg.BloodZeroBleedOutSeconds * 1000;
				why = "blood 0 -> " + Cfg.BloodZeroBleedOutSeconds + "s";
			}
			else if ((text.Contains("Heart@") || text.Contains("Aorta@")) && Cfg.LethalOrganBleedOutSeconds * 1000 < num)
			{
				num = Cfg.LethalOrganBleedOutSeconds * 1000;
				why = "heart/aorta wound -> " + Cfg.LethalOrganBleedOutSeconds + "s";
			}
		}
		return num;
	}

	private void Resolve(int now, DownData d)
	{
		Log.Info("RESOLVE: " + d.Outcome.ToString() + " by " + d.Who + " (temper " + d.Temper + ")");
		switch (d.Outcome)
		{
		case Outcome.Arrest:
			StartTransition(now, Kind.Jail, "arrested", 0);
			break;
		case Outcome.Rob:
			StartTransition(now, Kind.Rob, "robbed", 0);
			break;
		case Outcome.Prisoner:
			StartTransition(now, Kind.Prisoner, "taken prisoner", 0);
			break;
		case Outcome.Execute:
			if (Cfg.ExecutionOutcome == "death")
			{
				StopPose(immediate: false);
				_st = St.Normal;
				_down = null;
				_protectUntil = 0;
				N.BlockEvents(d.Decider, on: true);
				N.ShootAt(d.Decider, _player, 3000);
				d.Phase = 3;
				d.PhaseAt = now;
				_execPending = d;
			}
			else
			{
				if (N.IsArmed(d.Decider))
				{
					N.ShootAt(d.Decider, _player, 1200);
				}
				StartTransition(now, Kind.Doctor, "executed", 900);
			}
			break;
		default:
			ReleaseDecider();
			break;
		}
	}

	private void ReleaseDecider()
	{
		DownData downData = _down ?? _execPending;
		if (downData == null || downData.Decider == 0)
		{
			return;
		}
		int decider = downData.Decider;
		try
		{
			if (N.Exists(decider) && !N.IsDead(decider))
			{
				N.BlockEvents(decider, on: false);
				N.KeepTask(decider, on: false);
				N.ClearTasks(decider);
			}
		}
		catch
		{
		}
		downData.Decider = 0;
		downData.Phase = 0;
	}

	private void StartTransition(int now, Kind k, string cause, int preDelayMs)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Trans trans = new Trans
		{
			K = k,
			Cause = cause,
			Phase = 0,
			At = now + preDelayMs,
			StartedAt = now,
			Origin = V(N.Coords(_player))
		};
		DownData down = _down;
		if (down != null && down.Decider != 0 && N.Exists(down.Decider))
		{
			trans.Decider = down.Decider;
			trans.DeciderModel = down.Model;
			trans.DeciderRel = down.Rel;
			trans.DeciderPos = V(N.Coords(down.Decider));
			if (k == Kind.Prisoner)
			{
				trans.GuardModels.Add(down.Model);
				foreach (int candidate in down.Candidates)
				{
					if (candidate != down.Decider && N.Exists(candidate) && !N.IsDead(candidate) && N.RelGroup(candidate) == down.Rel)
					{
						uint item = N.Model(candidate);
						if (!trans.GuardModels.Contains(item))
						{
							trans.GuardModels.Add(item);
						}
					}
				}
			}
		}
		else
		{
			trans.DeciderPos = trans.Origin;
		}
		if (down != null)
		{
			down.Treating = false;
		}
		_trans = trans;
		_st = St.Transition;
		string[] obj = new string[8]
		{
			"TRANSITION start: ",
			k.ToString(),
			" (",
			cause,
			") from ",
			null,
			null,
			null
		};
		Vec3 origin = trans.Origin;
		obj[5] = origin.ToString();
		obj[6] = " preDelay=";
		obj[7] = preDelayMs.ToString();
		Log.Info(string.Concat(obj));
	}

	private void TransitionTick(int now)
	{
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		Trans trans = _trans;
		if (trans == null)
		{
			_st = St.Normal;
			return;
		}
		switch (trans.Phase)
		{
		case 0:
			if (now >= trans.At)
			{
				N.FadeOut(Cfg.FadeOutMs);
				trans.Phase = 1;
				trans.At = now;
			}
			return;
		case 1:
			if (N.FadedOut() || now - trans.At >= Cfg.FadeOutMs + 3000)
			{
				DoWork(now, trans);
				trans.Phase = 2;
				trans.At = now;
			}
			return;
		case 2:
		{
			N.RequestCollision(trans.Dest.X, trans.Dest.Y, trans.RefZ);
			bool flag = trans.K != Kind.Prisoner || trans.GuardModels.All((uint m) => N.ModelLoaded(m)) || now - trans.At > Cfg.LoadWaitMs + 4000;
			bool flag2 = CollisionReady() || now - trans.At >= Cfg.LoadWaitMs + Cfg.CollisionWaitMs;
			if (now - trans.At >= Cfg.LoadWaitMs && flag && flag2)
			{
				Arrive(now, trans);
				trans.Phase = 3;
				trans.At = now;
				N.FadeIn(Cfg.FadeInMs);
			}
			return;
		}
		}
		if (now - trans.At >= Cfg.FadeInMs)
		{
			if (trans.Message.Length > 0)
			{
				Hint(trans.Message);
			}
			SetWakeHealth(0f);
			Log.Info("TRANSITION done: " + trans.K.ToString() + " at " + trans.PlaceName + " " + V(N.Coords(_player)).ToString() + " hp=" + N.Health(_player) + " grace=" + Cfg.PostTransitionGraceMs + "ms");
			WoundsCommand("wake");
			_trans = null;
			_st = St.Normal;
			_protectUntil = now + Math.Max(Cfg.GetUpGraceMs, Cfg.PostTransitionGraceMs);
			LawAfterWake0134(now, trans.K.ToString());
			if (Cfg.AggroOnRespawn)
			{
				AggroSweep("woke at " + trans.PlaceName, respawn: true, 0);
			}
			_rearmAt = now + Math.Max(3000, Cfg.PostTransitionGraceMs);
			_armed = N.Health(_player) >= Cfg.RearmHealth;
		}
	}

	private void DoWork(int now, Trans t)
	{
		StopPose(immediate: true);
		if (t.K != Kind.Prisoner)
		{
			ReleaseDecider();
		}
		_down = null;
		if (_prison != null && _prison.Tied && t.K != Kind.Prisoner)
		{
			Untie(hint: false, null);
		}
		ReleaseGuards("new outcome");
		Vec3 origin = t.Origin;
		switch (t.K)
		{
		case Kind.Jail:
		{
			Place place2 = SafePlace0135(Cfg.Jails, origin, "jail") ?? new Place("the county", origin.X, origin.Y, origin.Z);
			t.Dest = place2.Pos;
			t.DestHeading = place2.Heading;
			t.PlaceName = place2.Name;
			int num2 = 0;
			try
			{
				num2 = Math.Max(0, N.Bounty());
			}
			catch (Exception ex)
			{
				Log.Error("GET_BOUNTY: " + ex.Message);
			}
			int num3 = Cfg.FineDollars * 100 + (int)((float)num2 * Cfg.FinePerBountyDollar);
			int cashCents2 = SafeCash();
			Money.Charge(cashCents2, num3, allowDebt: false, out var takeCents2, out var _);
			bool flag2 = takeCents2 <= 0 || N.TakeCash(takeCents2);
			int num4 = (t.Hours = Cfg.JailHours + ((takeCents2 < num3) ? Cfg.ExtraHoursIfBroke : 0));
			if (Cfg.ClearBounty)
			{
				try
				{
					N.ClearBounty();
				}
				catch (Exception ex2)
				{
					Log.Error("CLEAR_BOUNTY: " + ex2.Message);
				}
				try
				{
					N.SetBounty(0);
				}
				catch (Exception ex3)
				{
					Log.Error("SET_BOUNTY: " + ex3.Message);
				}
				try
				{
					N.ClearWantedScore();
				}
				catch (Exception ex4)
				{
					Log.Error("CLEAR_WANTED_SCORE: " + ex4.Message);
				}
				try
				{
					N.ClearWantedLevel();
				}
				catch (Exception ex5)
				{
					Log.Error("CLEAR_PLAYER_WANTED_LEVEL: " + ex5.Message);
				}
			}
			Log.Info("jail: " + place2.Name + " bounty=" + num2 + "c fine=" + num3 + "c cash=" + cashCents2 + "c took=" + takeCents2 + "c (ok=" + flag2 + ") hours=" + num4);
			t.Message = "Released from the " + place2.Name + " jail after " + num4 + " hours. Fine: " + Money.Dollars(takeCents2) + ((takeCents2 < num3) ? " (all you had; you worked off the rest)" : "") + ".";
			SetWakeHealth(0.5f);
			WoundsCommand("stabilize");
			break;
		}
		case Kind.Rob:
		{
			int cashCents3 = SafeCash();
			int num5 = Money.Percent(cashCents3, Cfg.RobPercent);
			bool flag3 = num5 <= 0 || N.TakeCash(num5);
			float num6 = Cfg.RobWakeMaxDist - Cfg.RobWakeMinDist;
			float dist = Cfg.RobWakeMinDist + ((num6 <= 0f) ? 0f : ((float)(Places.Mix(t.DeciderModel ^ (uint)t.Decider) % 1000) / 1000f * num6));
			t.Dest = Places.AwayFrom(origin, t.DeciderPos, dist);
			t.NeedGround = true;
			t.PlaceName = "roadside";
			t.Hours = Cfg.RobHours;
			if (t.Decider != 0 && N.Exists(t.Decider))
			{
				try
				{
					N.BlockEvents(t.Decider, on: false);
					N.KeepTask(t.Decider, on: false);
					N.ClearTasks(t.Decider);
					N.Wander(t.Decider);
				}
				catch
				{
				}
			}
			Log.Info("rob: cash=" + cashCents3 + "c took=" + num5 + "c (" + Cfg.RobPercent + "%, ok=" + flag3 + ") wake " + dist.ToString("0") + "m away");
			t.Message = "You come to, hours later. They took " + Money.Dollars(num5) + ".";
			SetWakeHealth(0f);
			WoundsCommand("stabilize");
			break;
		}
		case Kind.Prisoner:
		{
			Place place3 = null;
			if (Cfg.UseCampList && Cfg.Camps.Count > 0)
			{
				Place place4 = Places.Nearest(Cfg.Camps, origin);
				if (place4 != null && place4.Pos.Dist2D(origin) <= Cfg.CampListMaxDist)
				{
					place3 = place4;
				}
			}
			if (place3 != null)
			{
				t.Dest = place3.Pos;
				t.DestHeading = place3.Heading;
				t.PlaceName = place3.Name;
			}
			else
			{
				t.Dest = Places.OffsetPoint(origin, t.DeciderModel ^ (uint)t.Decider, Cfg.CampMinDist, Cfg.CampMaxDist);
				t.NeedGround = true;
				t.PlaceName = "their camp";
			}
			t.Hours = Cfg.CampHours;
			if (Cfg.SpawnGuards)
			{
				foreach (uint guardModel in t.GuardModels)
				{
					N.RequestModel(guardModel);
				}
			}
			if (t.Decider != 0 && N.Exists(t.Decider))
			{
				try
				{
					N.BlockEvents(t.Decider, on: false);
					N.KeepTask(t.Decider, on: false);
					N.ClearTasks(t.Decider);
				}
				catch
				{
				}
			}
			if (_down != null)
			{
				_down.Decider = 0;
			}
			string[] obj4 = new string[8] { "prisoner: camp=", t.PlaceName, " ", null, null, null, null, null };
			Vec3 dest2 = t.Dest;
			obj4[3] = dest2.ToString();
			obj4[4] = " weapons=";
			obj4[5] = "never taken";
			obj4[6] = " guardModels=";
			obj4[7] = t.GuardModels.Count.ToString();
			Log.Info(string.Concat(obj4));
			t.Message = "You wake up tied at " + t.PlaceName + ". Sneak off (crouch helps), or work the ropes loose when nobody's looking.";
			SetWakeHealth(0f);
			WoundsCommand("stabilize");
			break;
		}
		case Kind.Camp:
		{
			string[] obj = new string[10] { "camp wake: ", t.PlaceName, " ", null, null, null, null, null, null, null };
			Vec3 dest = t.Dest;
			obj[3] = dest.ToString();
			obj[4] = " h=";
			obj[5] = t.DestHeading.ToString("0");
			obj[6] = " hours=";
			obj[7] = t.Hours.ToString();
			obj[8] = " cause=";
			obj[9] = t.Cause;
			Log.Info(string.Concat(obj));
			SetWakeHealth(0f);
			WoundsCommand("stabilize");
			break;
		}
		default:
		{
			Place place = SafePlace0135(Cfg.Doctors, origin, "doctor") ?? new Place("the doctor", origin.X, origin.Y, origin.Z);
			t.Dest = place.Pos;
			t.DestHeading = place.Heading;
			t.PlaceName = place.Name;
			int num = Cfg.BillDollars * 100 + ((t.Cause == "executed") ? (Cfg.ExecutedExtraDollars * 100) : ((t.Cause == "bled out") ? (Cfg.BledOutExtraDollars * 100) : ((t.Cause == "death") ? (Cfg.DeathExtraDollars * 100) : 0)));
			int cashCents = SafeCash();
			int takeCents = 0;
			int debtCents = 0;
			bool flag = true;
			if (Cfg.DoctorAutoCharge)
			{
				Money.Charge(cashCents, num, Cfg.DoctorAllowDebt, out takeCents, out debtCents);
				flag = takeCents <= 0 || N.TakeCash(takeCents);
			}
			else
			{
				num = 0;
			}
			if (debtCents > 0)
			{
				State.DebtCents += debtCents;
				State.Save();
			}
			t.Hours = Cfg.DoctorHours;
			string text = ((t.Cause == "executed") ? ("They left you for dead. A passing wagon hauled you to the doctor in " + place.Name + ".") : ((t.Cause == "bled out") ? ("You passed out. Someone found you and brought you to the doctor in " + place.Name + ".") : ("You wake up at the doctor's in " + place.Name + ".")));
			t.Message = ((!Cfg.DoctorAutoCharge) ? text : (text + " Bill: " + Money.Dollars(num) + ((debtCents > 0) ? (" (paid " + Money.Dollars(takeCents) + ", you owe " + Money.Dollars(State.DebtCents) + ")") : "") + "."));
			Log.Info("doctor: " + place.Name + " cause=" + t.Cause + " bill=" + num + "c cash=" + cashCents + "c took=" + takeCents + "c (ok=" + flag + ") newDebt=" + debtCents + "c totalDebt=" + State.DebtCents + "c");
			SetWakeHealth(Cfg.WakeHealthFraction);
			if (Cfg.HealWithWoundsMod)
			{
				WoundsCommand("heal");
			}
			break;
		}
		}
		if (t.Clean)
		{
			CleanStrip(t);
		}
		PrepareDest(t);
		if (t.NeedGround)
		{
			N.SetHeading(_player, N.Heading(_player));
		}
		else
		{
			N.SetHeading(_player, t.DestHeading);
		}
		if (t.Hours > 0)
		{
			try
			{
				N.AddClock(t.Hours, 0);
			}
			catch (Exception ex6)
			{
				Log.Error("ADD_TO_CLOCK_TIME: " + ex6.Message);
			}
		}
	}

	private void SetWakeHealth(float fractionOfMax)
	{
		int num = Math.Max(1, N.MaxHealth(_player));
		int val = Math.Max(Cfg.GetUpHealth, (int)((float)num * fractionOfMax));
		val = Math.Min(val, num);
		if (N.Health(_player) < val)
		{
			N.SetHealth(_player, val);
		}
	}

	private void Arrive(int now, Trans t)
	{
		PlaceSafely(now, t);
		N.ClearTasksNow(_player);
		if (t.K != Kind.Prisoner)
		{
			return;
		}
		_prison = new Prison
		{
			Camp = t.Dest,
			Tied = true,
			Since = now
		};
		if (Cfg.UseEngineCuffs)
		{
			try
			{
				N.Handcuffs(_player, on: true);
			}
			catch (Exception ex)
			{
				Log.Error("handcuffs: " + ex.Message);
			}
		}
		if (Cfg.SpawnGuards)
		{
			SpawnGuards(t);
		}
	}

	private void SpawnGuards(Trans t)
	{
		if (t.GuardModels.Count == 0 || Cfg.Guards <= 0)
		{
			Log.Info("no guard models (captor unknown): camp has no guards");
			return;
		}
		uint num = Places.Mix(t.DeciderModel ^ 0x5EEDu);
		for (int i = 0; i < Cfg.Guards; i++)
		{
			uint num2 = t.GuardModels[i % t.GuardModels.Count];
			if (!N.ModelLoaded(num2))
			{
				Log.Error("guard model 0x" + num2.ToString("X8") + " not loaded; skipped");
				continue;
			}
			double num3 = ((double)(num % 360) + (double)i * (360.0 / (double)Cfg.Guards)) * Math.PI / 180.0;
			float num4 = (float)Math.Cos(num3);
			float num5 = (float)Math.Sin(num3);
			float x = t.Dest.X + num4 * Cfg.GuardDistance;
			float y = t.Dest.Y + num5 * Cfg.GuardDistance;
			float num6 = t.Dest.Z;
			if (N.GroundZ(x, y, num6 + 20f, out var gz) && Math.Abs(gz - num6) < 15f)
			{
				num6 = gz;
			}
			float heading = (float)(Math.Atan2(0f - num4, num5) * 180.0 / Math.PI);
			int num7 = N.CreatePed(num2, x, y, num6, heading);
			if (num7 == 0 || !N.Exists(num7))
			{
				Log.Error("CREATE_PED failed for guard " + i);
				continue;
			}
			N.RandomOutfit(num7);
			N.SetMission(num7);
			if (t.DeciderRel != 0)
			{
				N.SetRelGroup(num7, t.DeciderRel);
			}
			N.BlockEvents(num7, on: true);
			if (!string.IsNullOrWhiteSpace(Cfg.GuardWeapon))
			{
				try
				{
					N.GiveWeapon(num7, N.Hash(Cfg.GuardWeapon.Trim()), 40, _addReason);
				}
				catch (Exception ex)
				{
					Log.Error("guard weapon: " + ex.Message);
				}
			}
			N.Guard(num7);
			_guards.Add(num7);
			Log.Info("guard " + num7 + " model=0x" + num2.ToString("X8") + " at " + new Vec3(x, y, num6).ToString() + " heading=" + heading.ToString("0"));
		}
		foreach (uint guardModel in t.GuardModels)
		{
			N.ReleaseModel(guardModel);
		}
	}

	private void ReleaseGuards(string why)
	{
		if (_guards.Count == 0)
		{
			return;
		}
		foreach (int guard in _guards)
		{
			try
			{
				if (N.Exists(guard))
				{
					N.BlockEvents(guard, on: false);
					N.NoLongerNeeded(guard);
				}
			}
			catch
			{
			}
		}
		Log.Info("released " + _guards.Count + " guard(s): " + why);
		_guards.Clear();
	}

	private void PrisonTick(int now)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		Prison prison = _prison;
		if (prison == null || !prison.Tied || _st != 0)
		{
			return;
		}
		Vector3 val = N.Coords(_player);
		float num = V(val).Dist2D(prison.Camp);
		if (now >= prison.NextAnimCheck)
		{
			prison.NextAnimCheck = now + 600;
			if (DictReady(Cfg.TiedDict) && !N.IsPlayingAnim(_player, Cfg.TiedDict, Cfg.TiedAnim))
			{
				N.PlayAnim(_player, Cfg.TiedDict, Cfg.TiedAnim, -1, Cfg.TiedFlags);
			}
		}
		if (num >= Cfg.FreeDistance)
		{
			Untie(hint: true, "Out of sight, you saw the rope through on a sharp rock. You're free.");
			return;
		}
		if (prison.Working)
		{
			if (Cfg.CrawlEnabled && N.ControlNormal(_cMoveUpOnly) > 0.5f)
			{
				prison.Working = false;
				Hint("You stop working the ropes.");
			}
			else
			{
				if (now >= prison.WorkEnd)
				{
					Untie(hint: true, "The rope gives. Your hands are free.");
					return;
				}
				if (now >= prison.NextWorkHint)
				{
					prison.NextWorkHint = now + 1000;
				}
			}
		}
		if (prison.Spotted || now < prison.NextSpotCheck)
		{
			return;
		}
		prison.NextSpotCheck = now + 400;
		if (!(num > 4f) && !prison.Working)
		{
			return;
		}
		float num2 = Cfg.SpotDistance * (N.IsStealthy(_player) ? Cfg.StealthSpotFactor : 1f);
		foreach (int guard in _guards)
		{
			if (N.Exists(guard) && !N.IsDead(guard) && !N.IsHogtied(guard) && !N.IsInWrithe(guard))
			{
				float num3 = Dist(N.Coords(guard), val);
				if (num3 <= num2 && N.IsFacing(guard, _player, Cfg.SpotAngle) && N.ClearLos(guard, _player))
				{
					Spotted(now, guard, num3);
					break;
				}
			}
		}
	}

	private void OnWorkRopesPrompt(int now)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Prison prison = _prison;
		if (prison != null && prison.Tied && !prison.Working)
		{
			Vector3 pp = N.Coords(_player);
			int num = _guards.Count((int g) => N.Exists(g) && !N.IsDead(g) && Dist(N.Coords(g), pp) <= Cfg.EscapeNearGuardRadius);
			int num2 = Cfg.EscapeBaseMs + num * Cfg.EscapePerGuardMs;
			prison.Working = true;
			prison.WorkEnd = now + num2;
			prison.NextWorkHint = 0;
			Log.Info("working ropes: " + num2 + "ms (" + num + " guard(s) close)");
		}
	}

	private void Spotted(int now, int guard, float dist)
	{
		Prison prison = _prison;
		if (prison == null)
		{
			return;
		}
		prison.Spotted = true;
		prison.Working = false;
		Log.Info("SPOTTED by guard " + guard + " at " + dist.ToString("0.0") + "m");
		Hint("\"HEY! He's getting loose!\" Run!");
		foreach (int guard2 in _guards)
		{
			try
			{
				if (N.Exists(guard2) && !N.IsDead(guard2))
				{
					N.BlockEvents(guard2, on: false);
					N.Combat(guard2, _player);
				}
			}
			catch
			{
			}
		}
	}

	private void Untie(bool hint, string msg)
	{
		Prison prison = _prison;
		if (prison == null)
		{
			return;
		}
		prison.Tied = false;
		prison.Working = false;
		try
		{
			if (DictReady(Cfg.TiedDict))
			{
				N.StopAnim(_player, Cfg.TiedDict, Cfg.TiedAnim);
			}
		}
		catch
		{
		}
		try
		{
			if (Cfg.UseEngineCuffs)
			{
				N.Handcuffs(_player, on: false);
			}
		}
		catch
		{
		}
		Log.Info("untied" + ((msg != null) ? (": " + msg) : ""));
		if (hint && msg != null)
		{
			Hint(msg);
		}
	}

	private IntPtr PStr(string text)
	{
		if (_pStr.TryGetValue(text, out var value))
		{
			return value;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text + "\0");
		value = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, value, bytes.Length);
		_pStr[text] = value;
		return value;
	}

	private bool SetPromptText(int prompt, string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			text = " ";
		}
		if (text.Length > 90)
		{
			text = text.Substring(0, 90);
		}
		if (_lit == IntPtr.Zero)
		{
			_lit = PStr("LITERAL_STRING");
		}
		ulong num = N.VarString(_lit, PStr(text));
		if (num == 0L)
		{
			Log.Dbg("VAR_STRING returned null for '" + text + "'");
			return false;
		}
		N.PromptText(prompt, num);
		return true;
	}

	private void PSetText(int prompt, string text)
	{
		if (!_pText.TryGetValue(prompt, out var value) || !(value == text))
		{
			if (prompt == 0 || !N.PromptValid(prompt))
			{
				_pNeedReset = true;
			}
			else if (SetPromptText(prompt, text))
			{
				_pText[prompt] = text;
				_draw.Text(prompt, text);
			}
		}
	}

	private int PRegister(uint ctrl, string text, int holdMs, bool exactHold = false)
	{
		int num = N.PromptBegin();
		N.PromptControl(num, ctrl);
		if (SetPromptText(num, text))
		{
			_pText[num] = text;
		}
		if (holdMs > 0)
		{
			if (Cfg.VanillaHoldTiming && !exactHold)
			{
				N.PromptStandardizedHold(num, Joaat(string.IsNullOrWhiteSpace(Cfg.HoldTimingType) ? "MEDIUM_TIMED_EVENT" : Cfg.HoldTimingType.Trim()));
			}
			else
			{
				N.PromptHoldMode(num, holdMs);
			}
		}
		else
		{
			N.PromptStandardMode(num, releaseMode: false);
		}
		N.PromptPriority(num, 3);
		N.PromptEnd(num);
		N.PromptVisible(num, on: false);
		N.PromptEnabled(num, on: false);
		Log.Info("prompt created: '" + text + "' handle=" + num + " valid=" + N.PromptValid(num) + " ctrl=0x" + ctrl.ToString("X8") + ((holdMs > 0) ? (" hold " + holdMs + "ms") : " display"));
		return num;
	}

	private void PromptsRegister()
	{
		if (_pReg || _pFail)
		{
			return;
		}
		try
		{
			_lit = PStr("LITERAL_STRING");
			_group = (int)(Joaat("DOWNED_MOD_PROMPTS") & 0x7FFFFFFF);
			_pH = PRegister(_cTreat, "Patch yourself up", Cfg.TreatStartHoldMs);
			_pG = PRegister(_cPlead, "Plead for your life", Cfg.PleadHoldMs);
			_pW = PRegister(_cMoveUpOnly, "Crawl", 0);
			_pU = PRegister(_cGiveUp, "Give up", Cfg.GiveUpHoldMs, exactHold: true);
			_draw.Style = Cfg.PromptStyle;
			_draw.Mode = Cfg.PromptPlacement;
			_draw.CheckMs = Cfg.PromptCheckMs;
			_pReg = true;
			Log.Info("prompts registered, group=" + _group);
		}
		catch (Exception ex)
		{
			_pFail = true;
			Log.Error("prompt registration failed; prompts off, the keys still work through the own hold timer: " + ex);
		}
	}

	private void PromptsDispose()
	{
		int[] array = new int[4] { _pH, _pG, _pW, _pU };
		int[] array2 = array;
		foreach (int handle in array2)
		{
			_draw.Hide(handle);
		}
		array2 = array;
		foreach (int num in array2)
		{
			try
			{
				if (num != 0 && _pInGroup.TryGetValue(num, out var value) && value != 0)
				{
					N.PromptRemoveGroup(num, value);
				}
			}
			catch
			{
			}
			try
			{
				if (num != 0 && N.PromptValid(num))
				{
					N.PromptDelete(num);
				}
			}
			catch
			{
			}
		}
		_pInGroup.Clear();
		_pVisible.Clear();
		_pText.Clear();
		_pH = (_pG = (_pW = (_pU = 0)));
		_pReg = false;
		DebReset();
		foreach (KeyValuePair<string, IntPtr> item in _pStr)
		{
			try
			{
				Marshal.FreeHGlobal(item.Value);
			}
			catch
			{
			}
		}
		_pStr.Clear();
		_lit = IntPtr.Zero;
	}

	private void PShow(int p, bool on)
	{
		if (p == 0 || _pVisible.Contains(p) == on)
		{
			return;
		}
		if (on && !N.PromptValid(p))
		{
			_pNeedReset = true;
			return;
		}
		N.PromptEnabled(p, on);
		N.PromptVisible(p, on);
		_pText.TryGetValue(p, out var value);
		if (on)
		{
			N.PromptRestart(p);
			_pVisible.Add(p);
			uint ctrl = ((p == _pH) ? _cTreat : ((p == _pG) ? _cPlead : ((p == _pU) ? _cGiveUp : _cMoveUpOnly)));
			_draw.Show(p, value ?? "", ctrl, p != _pW);
		}
		else
		{
			_pVisible.Remove(p);
			_draw.Hide(p);
		}
		Log.Dbg("prompt " + (on ? "SHOW" : "HIDE") + " '" + value + "' handle=" + p);
	}

	private bool HoldFired(int prompt, uint ctrl, int holdMs, ref int holdStart, ref bool waitRelease, int now)
	{
		bool flag = N.ControlPressed(ctrl) || N.DisabledPressed(ctrl);
		if (waitRelease)
		{
			if (!flag)
			{
				waitRelease = false;
				if (prompt != 0)
				{
					N.PromptRestart(prompt);
				}
			}
			holdStart = 0;
			return false;
		}
		if (prompt != 0 && !KatKeys.MayFire(prompt))
		{
			flag = false;
		}
		bool flag2 = false;
		if (prompt != 0 && _pVisible.Contains(prompt) && N.PromptHoldCompleted(prompt))
		{
			flag2 = true;
		}
		if (flag)
		{
			if (holdStart == 0)
			{
				holdStart = now;
			}
			else if (now - holdStart >= ((prompt != 0 && Cfg.VanillaHoldTiming) ? Math.Max(holdMs, Cfg.HoldFallbackMs) : holdMs) + 150)
			{
				if (!flag2)
				{
					Log.Dbg("hold completed by own timer (prompt " + prompt + ")");
				}
				flag2 = true;
			}
		}
		else
		{
			holdStart = 0;
		}
		if (flag2)
		{
			waitRelease = true;
			holdStart = 0;
			if (prompt != 0)
			{
				N.PromptRestart(prompt);
			}
		}
		return flag2;
	}

	private bool GiveUpHeld()
	{
		if (N.ControlPressed(_cGiveUp) || N.DisabledPressed(_cGiveUp))
		{
			return true;
		}
		if (_cReload != 0 && (N.ControlPressed(_cReload) || N.DisabledPressed(_cReload)))
		{
			return true;
		}
		return N.KeyDown(82);
	}

	private bool GiveUpHoldFired(int prompt, int now)
	{
		int giveUpHoldMs = Cfg.GiveUpHoldMs;
		bool flag = GiveUpHeld();
		if (_waitReleaseU)
		{
			if (!flag)
			{
				_waitReleaseU = false;
				if (prompt != 0)
				{
					N.PromptRestart(prompt);
				}
			}
			_holdStartU = 0;
			return false;
		}
		if (prompt != 0 && !KatKeys.MayFire(prompt))
		{
			flag = false;
		}
		bool flag2 = false;
		if (prompt != 0 && _pVisible.Contains(prompt) && N.PromptHoldCompleted(prompt))
		{
			flag2 = true;
		}
		if (flag)
		{
			if (_holdStartU == 0)
			{
				_holdStartU = now;
				Log.Dbg("give-up hold started");
			}
			else if (now - _holdStartU >= giveUpHoldMs + 50)
			{
				if (!flag2)
				{
					Log.Dbg("give-up hold completed by own timer");
				}
				flag2 = true;
			}
		}
		else
		{
			_holdStartU = 0;
		}
		if (flag2)
		{
			_waitReleaseU = true;
			_holdStartU = 0;
			if (prompt != 0)
			{
				N.PromptRestart(prompt);
			}
		}
		return flag2;
	}

	private void PromptsTick(int now)
	{
		if (_pNeedReset)
		{
			_pNeedReset = false;
			PromptsDispose();
		}
		PromptsRegister();
		HAction hAction = HAction.None;
		string text = null;
		string text2 = null;
		bool flag = false;
		string text3 = "Crawl";
		bool flag2 = false;
		_groupTitle = "Downed";
		if (_st == St.Down && _down != null)
		{
			DownData down = _down;
			flag2 = Cfg.GiveUpEnabled && !down.GaveUp && (down.Decider == 0 || down.Outcome != Outcome.Arrest);
			if (_giveUpReqAt != 0)
			{
				int num = now - _giveUpReqAt;
				_giveUpReqAt = 0;
				if (num >= 0 && num < Cfg.GiveUpRequestMaxAgeMs)
				{
					if (flag2)
					{
						Log.Info("GIVE UP via K (Hostage hand-off)");
						OnGiveUp(now);
						flag2 = false;
					}
					else
					{
						Log.Info("K give-up refused: already gave up / a lawman is arresting you");
					}
				}
			}
			if (Cfg.SelfTreatEnabled && !down.Treating && down.Needed != 0)
			{
				hAction = HAction.Treat;
				text = ((down.Needed > 1) ? ("Patch yourself up (" + (down.Attempts + 1) + "/" + down.Needed + ")") : "Patch yourself up");
			}
			// 0.1.33 (Mike Q9: down with supplies on you, only Crawl or Give up). When Downed has no patch-up step to offer,
			// the hold button runs Wounds' one-button First aid instead (Wounds stays master of the body). Downed.ini [Downed] WoundsFirstAid=false.
			else if (Cfg.WoundsFirstAid0133 && !down.Treating && AppDomain.CurrentDomain.GetData("WoundsMod.v1.FirstAid") is Func<string>)
			{
				hAction = HAction.FirstAid;
				text = "First aid (treat your wounds)";
			}
			if (Cfg.PleadEnabled && down.Decider != 0 && (down.Phase == 1 || down.Phase == 2))
			{
				if (down.Outcome == Outcome.Arrest && !down.GaveUp)
				{
					text2 = "Give up";
				}
				else if ((down.Outcome == Outcome.Execute || down.Outcome == Outcome.Prisoner) && !down.Pleaded)
				{
					text2 = "Plead for your life";
				}
			}
			flag = Cfg.CrawlEnabled;
			text3 = (down.Treating ? "Stop and crawl" : "Crawl");
			_groupTitle = DownTitle(down, now);
		}
		else if (_st == St.Normal && _prison != null && _prison.Tied)
		{
			_groupTitle = "Tied up";
			if (!_prison.Working)
			{
				hAction = HAction.Ropes;
				text = "Work the ropes loose";
				_groupTitle = "Tied up";
			}
			else
			{
				_groupTitle = "Working the ropes loose  " + Math.Max(0, (_prison.WorkEnd - now + 999) / 1000) + "s";
				flag = Cfg.CrawlEnabled;
				text3 = "Stop working the ropes";
			}
		}
		_hAction = hAction;
		KeyCombo k = RawKeyFor(hAction);
		bool flag3 = hAction != 0 && k.Key != Keys.None;
		TLineFrame(flag3 ? text : null, k, now);
		if (!_pReg)
		{
			if (hAction != 0 && (flag3 ? HoldFiredRaw(k, Cfg.TreatStartHoldMs, ref _holdStartH, ref _waitReleaseH, now) : HoldFired(0, _cTreat, Cfg.TreatStartHoldMs, ref _holdStartH, ref _waitReleaseH, now)))
			{
				OnHAction(hAction, now);
			}
			if (text2 != null && HoldFired(0, _cPlead, Cfg.PleadHoldMs, ref _holdStartG, ref _waitReleaseG, now))
			{
				OnPleadPrompt(now);
			}
			if (flag2 && GiveUpHoldFired(0, now))
			{
				OnGiveUp(now);
			}
			return;
		}
		if (text != null && !flag3)
		{
			PSetText(_pH, text);
		}
		PShow(_pH, Deb(0, text != null && !flag3, now));
		if (text2 != null)
		{
			PSetText(_pG, text2);
		}
		PShow(_pG, Deb(1, text2 != null, now));
		if (flag)
		{
			PSetText(_pW, text3);
		}
		PShow(_pW, Deb(2, flag, now));
		PShow(_pU, Deb(3, flag2, now));
		if (flag2)
		{
			if (GiveUpHoldFired(_pU, now))
			{
				OnGiveUp(now);
			}
		}
		else
		{
			_holdStartU = 0;
		}
		if (hAction != HAction.None && flag3)
		{
			if (HoldFiredRaw(k, Cfg.TreatStartHoldMs, ref _holdStartH, ref _waitReleaseH, now))
			{
				OnHAction(hAction, now);
			}
		}
		else if (hAction != 0)
		{
			if (_cTreat == _cWhistle)
			{
				N.DisableControlExempt(_cWhistle, "h-hold-whistle");
			}
			if (HoldFired(_pH, _cTreat, Cfg.TreatStartHoldMs, ref _holdStartH, ref _waitReleaseH, now))
			{
				OnHAction(hAction, now);
			}
		}
		else
		{
			_holdStartH = 0;
		}
		if (text2 != null)
		{
			if (HoldFired(_pG, _cPlead, Cfg.PleadHoldMs, ref _holdStartG, ref _waitReleaseG, now))
			{
				OnPleadPrompt(now);
			}
		}
		else
		{
			_holdStartG = 0;
		}
	}

	private string DownTitle(DownData d, int now)
	{
		if (d.Treating)
		{
			return "Patching yourself up  " + Math.Max(0, (d.TreatEnd - now + 999) / 1000) + "s" + ((d.Needed > 1) ? ("  (" + (d.Attempts + 1) + "/" + d.Needed + ")") : "");
		}
		if (d.Decider != 0 && d.Phase == 2 && d.Outcome == Outcome.Execute)
		{
			return "He shoots in " + Math.Max(0, (d.WindowEnd - now + 999) / 1000) + "s";
		}
		if (d.Decider != 0 && d.Phase == 2)
		{
			return d.Outcome switch
			{
				Outcome.Arrest => "Under arrest", 
				Outcome.Rob => "Getting robbed", 
				Outcome.Prisoner => "They're tying you up", 
				_ => "Downed", 
			};
		}
		if (d.Decider != 0 && d.Phase == 1)
		{
			return d.Outcome switch
			{
				Outcome.Arrest => "A " + d.Who + " is coming to arrest you", 
				Outcome.Rob => "A " + d.Who + " is coming for your pockets", 
				Outcome.Prisoner => "A " + d.Who + " is coming with a rope", 
				_ => "A " + d.Who + " is coming to finish you", 
			};
		}
		if (d.Decider == 0 && Cfg.AloneBleedOut)
		{
			int num = Cfg.AloneBleedOutSeconds * 1000 - (now - d.Since);
			return "Downed - bleeding out  " + Math.Max(0, num / 1000) + "s";
		}
		return "Downed";
	}

	private void OnHAction(HAction h, int now)
	{
		Log.Dbg("action hold completed: " + h.ToString() + " (" + ((RawKeyFor(h).Key != 0) ? RawKeyFor(h).ToString() : "control") + ")");
		switch (h)
		{
		case HAction.Treat:
			OnTreatPrompt(now);
			break;
		case HAction.Ropes:
			OnWorkRopesPrompt(now);
			break;
		case HAction.FirstAid:
			try
			{
				string r0133 = (AppDomain.CurrentDomain.GetData("WoundsMod.v1.FirstAid") as Func<string>)?.Invoke() ?? "Wounds not loaded";
				Log.Info("[FIRSTAID] downed screen -> Wounds: " + r0133);
				if (r0133 == "no wounds to treat" || r0133 == "nothing")
				{
					Hint("Nothing you can treat.");
				}
			}
			catch (Exception ex0133)
			{
				Log.Info("[FIRSTAID] downed: " + ex0133.Message);
			}
			break;
		}
	}

	private void PromptGroupFrame()
	{
		if (_pReg)
		{
			_draw.Frame(Now, 0, _groupTitle);
		}
	}

	private void HubHoldTick()
	{
		_hubMe.Clear();
		if (Cfg.Enabled && !_killed && (_st != 0 || (_prison != null && _prison.Tied)))
		{
			int num = N.PlayerPed();
			if (num != 0)
			{
				_hubMe.Add(num);
			}
		}
		KatHold.Sync(_hubMe, 5);
	}

	private KeyCombo RawKeyFor(HAction h)
	{
		return h switch
		{
			HAction.Treat => Cfg.PatchKey, 
			HAction.Ropes => Cfg.RopesKey, 
			_ => default(KeyCombo), 
		};
	}

	private bool Deb(int slot, bool want, int now)
	{
		if (want != _debWant[slot])
		{
			_debWant[slot] = want;
			_debSince[slot] = now;
		}
		if (_debOn[slot] != want)
		{
			int num = (want ? Cfg.PromptShowDebounceMs : Cfg.PromptHideDebounceMs);
			if (num <= 0 || now - _debSince[slot] >= num || now < _debSince[slot])
			{
				_debOn[slot] = want;
			}
		}
		return _debOn[slot];
	}

	private void DebReset()
	{
		for (int i = 0; i < _debOn.Length; i++)
		{
			_debOn[i] = false;
			_debWant[i] = false;
			_debSince[i] = 0;
		}
		_tText = null;
	}

	private static bool RawHeld(KeyCombo k)
	{
		if (k.Key == Keys.None)
		{
			return false;
		}
		if (!N.KeyDown((int)k.Key))
		{
			return false;
		}
		if (k.Ctrl && !N.KeyDown(17))
		{
			return false;
		}
		if (k.Shift && !N.KeyDown(16))
		{
			return false;
		}
		if (k.Alt && !N.KeyDown(18))
		{
			return false;
		}
		return true;
	}

	private bool HoldFiredRaw(KeyCombo k, int holdMs, ref int holdStart, ref bool waitRelease, int now)
	{
		bool flag = RawHeld(k);
		if (waitRelease)
		{
			if (!flag)
			{
				waitRelease = false;
			}
			holdStart = 0;
			return false;
		}
		if (!flag)
		{
			holdStart = 0;
			return false;
		}
		if (holdStart == 0)
		{
			holdStart = now;
			return false;
		}
		if (now - holdStart < holdMs)
		{
			return false;
		}
		waitRelease = true;
		holdStart = 0;
		string[] obj = new string[5] { "T hold completed (", null, null, null, null };
		KeyCombo keyCombo = k;
		obj[1] = keyCombo.ToString();
		obj[2] = ", ";
		obj[3] = holdMs.ToString();
		obj[4] = " ms)";
		Log.Dbg(string.Concat(obj));
		return true;
	}

	private void TLineFrame(string text, KeyCombo k, int now)
	{
		bool flag = text != null && k.Key != Keys.None;
		if (text != null)
		{
			_tText = text;
		}
		if (Deb(4, flag, now) && _tText != null)
		{
			KeyCombo keyCombo;
			if (!_tLogged && Cfg.KeysLog)
			{
				_tLogged = true;
				string[] obj = new string[5] { "keys 0.1.15: '", _tText, "' on ", null, null };
				keyCombo = k;
				obj[3] = keyCombo.ToString();
				obj[4] = " (raw key; Wounds stays quiet while DownedMod.v1.IsDowned; H/whistle left alone)";
				Log.Info(string.Concat(obj));
			}
			float progress = 0f;
			if (flag && _holdStartH != 0 && Cfg.TreatStartHoldMs > 0)
			{
				progress = Math.Min(1f, Math.Max(0f, (float)(now - _holdStartH) / (float)Cfg.TreatStartHoldMs));
			}
			PromptDraw drawT = _drawT;
			keyCombo = k;
			drawT.DrawSingle("Hold " + keyCombo.ToString() + ": " + _tText, enabled: true, progress);
		}
	}

	private bool TryOutfitRescue(out Vec3 dest, out float heading, out string why)
	{
		dest = default(Vec3);
		heading = 0f;
		why = "no outfit rescue";
		try
		{
			if (!NearbyOutfitAlly(out var why2))
			{
				why = why2;
				return false;
			}
			if (!ReadOutfitCamp(out var camp, out var heading2, out var why3))
			{
				why = why2 + "; " + why3;
				return false;
			}
			dest = CampOffset(camp, heading2, 0f - Cfg.GiveUpCampBedDist, 0f);
			heading = heading2 + 180f;
			string text = why2;
			Vec3 vec = camp;
			why = text + "; camp at " + vec.ToString();
			return true;
		}
		catch (Exception ex)
		{
			why = "outfit rescue failed: " + ex.Message;
			Log.Error("outfit rescue: " + ex.Message);
			return false;
		}
	}

	private bool NearbyOutfitAlly(out string why)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		why = "no Outfit ally nearby";
		Func<int, bool> func = null;
		try
		{
			func = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
		}
		catch
		{
		}
		if (func == null)
		{
			why = "Outfit IsMember bus not published (Outfit not loaded?)";
			return false;
		}
		Ped[] allPeds;
		try
		{
			allPeds = World.GetAllPeds();
		}
		catch (Exception ex)
		{
			why = "GetAllPeds: " + ex.Message;
			return false;
		}
		Vector3 b = N.Coords(_player);
		float giveUpAllyRadius = Cfg.GiveUpAllyRadius;
		int num = 0;
		Ped[] array = allPeds;
		foreach (Ped val in array)
		{
			if ((Entity)(object)val == (Entity)null || ++num > 400)
			{
				continue;
			}
			int handle = ((PoolObject)val).Handle;
			if (handle == 0 || handle == _player || !N.Exists(handle) || N.IsDead(handle) || !N.IsHuman(handle))
			{
				continue;
			}
			float num2 = Dist(N.Coords(handle), b);
			if (!(num2 > giveUpAllyRadius))
			{
				bool flag = false;
				try
				{
					flag = func(handle);
				}
				catch
				{
					flag = false;
				}
				if (flag)
				{
					why = "Outfit man " + handle + " at " + num2.ToString("0") + "m";
					return true;
				}
			}
		}
		why = "no living Outfit man within " + giveUpAllyRadius.ToString("0") + "m";
		return false;
	}

	private static bool ReadOutfitCamp(out Vec3 camp, out float heading, out string why)
	{
		camp = default(Vec3);
		heading = 0f;
		why = "no camp";
		string text = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Outfit"), "outfit.json");
		if (!File.Exists(text))
		{
			why = "no outfit.json at " + text;
			return false;
		}
		string json;
		try
		{
			json = File.ReadAllText(text);
		}
		catch (Exception ex)
		{
			why = "could not read outfit.json: " + ex.Message;
			return false;
		}
		if (!JsonBool(json, "CampSet"))
		{
			why = "Outfit camp is not placed";
			return false;
		}
		if (!JsonFloat(json, "CampX", out var value) || !JsonFloat(json, "CampY", out var value2) || !JsonFloat(json, "CampZ", out var value3))
		{
			why = "outfit.json camp coordinates missing";
			return false;
		}
		JsonFloat(json, "CampH", out heading);
		camp = new Vec3(value, value2, value3);
		Vec3 vec = camp;
		why = "camp " + vec.ToString();
		return true;
	}

	private static Vec3 CampOffset(Vec3 c, float headingDeg, float fwd, float right)
	{
		double num = (double)headingDeg * Math.PI / 180.0;
		float num2 = (float)(0.0 - Math.Sin(num));
		float num3 = (float)Math.Cos(num);
		float num4 = (float)Math.Cos(num);
		float num5 = (float)Math.Sin(num);
		return new Vec3(c.X + num2 * fwd + num4 * right, c.Y + num3 * fwd + num5 * right, c.Z);
	}

	private static bool JsonBool(string json, string key)
	{
		Match match = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(true|false)", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			return string.Equals(match.Groups[1].Value, "true", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool JsonFloat(string json, string key, out float value)
	{
		value = 0f;
		Match match = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(-?\\d+(?:\\.\\d+)?(?:[eE][-+]?\\d+)?)");
		if (!match.Success)
		{
			return false;
		}
		return float.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
	}

	private static float D2(Vec3 a, Vec3 b)
	{
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	private void PrepareDest(Trans t)
	{
		t.RefZ = t.Dest.Z;
		t.Tol = 4f;
		t.Fixed = !t.NeedGround;
		if (t.KeepSpot)
		{
			t.NeedGround = true;
			t.Fixed = true;
			t.Tol = 6f;
		}
		else if (t.NeedGround)
		{
			t.RefZ = t.Origin.Z;
			t.Tol = 60f;
			for (int i = 1; i <= 3; i++)
			{
				try
				{
					if (N.ClosestRoadNode(t.Dest.X, t.Dest.Y, t.Origin.Z, i, out var nx, out var ny, out var nz))
					{
						Vec3 vec = new Vec3(nx, ny, nz);
						if (D2(vec, t.Dest) <= Cfg.RoadNodeMaxDist && Math.Abs(nz - t.Origin.Z) < 150f && nz > -100f)
						{
							string[] obj = new string[9]
							{
								"wake: road node #",
								i.ToString(),
								" ",
								null,
								null,
								null,
								null,
								null,
								null
							};
							Vec3 vec2 = vec;
							obj[3] = vec2.ToString();
							obj[4] = " (";
							obj[5] = D2(vec, t.Dest).ToString("0");
							obj[6] = "m from picked spot ";
							vec2 = t.Dest;
							obj[7] = vec2.ToString();
							obj[8] = ")";
							Log.Info(string.Concat(obj));
							t.Dest = vec;
							t.RefZ = nz;
							t.Tol = 6f;
							t.Fixed = true;
							break;
						}
					}
				}
				catch (Exception ex)
				{
					Log.Error("road node: " + ex.Message);
					break;
				}
			}
			if (!t.Fixed)
			{
				string[] obj2 = new string[7]
				{
					"wake: no road node within ",
					Cfg.RoadNodeMaxDist.ToString(),
					"m of ",
					null,
					null,
					null,
					null
				};
				Vec3 vec2 = t.Dest;
				obj2[3] = vec2.ToString();
				obj2[4] = ", will probe ground (ref Z ";
				obj2[5] = t.RefZ.ToString("0.0");
				obj2[6] = ")";
				Log.Info(string.Concat(obj2));
			}
		}
		N.RequestCollision(t.Dest.X, t.Dest.Y, t.RefZ);
		try
		{
			N.Freeze(_player, on: true);
			_frozenByUs = true;
			_unfreezeAt = 0;
		}
		catch (Exception ex2)
		{
			Log.Error("freeze: " + ex2.Message);
		}
		N.SetCoords(_player, t.Dest.X, t.Dest.Y, t.RefZ + 1f);
	}

	private bool CollisionReady()
	{
		try
		{
			return N.CollisionLoadedAround(_player);
		}
		catch
		{
			return true;
		}
	}

	private static bool FindSafeZ(float x, float y, float refZ, float tol, out float z)
	{
		z = refZ;
		bool flag = false;
		float num = 0f;
		float[] array = new float[4]
		{
			1000f,
			refZ + 50f,
			refZ + 10f,
			refZ + 3f
		};
		foreach (float z2 in array)
		{
			if (N.GroundZ(x, y, z2, out var gz) && gz > -500f && gz < 2000f && Math.Abs(gz - refZ) <= tol && (!flag || Math.Abs(gz - refZ) < Math.Abs(num - refZ)))
			{
				num = gz;
				flag = true;
			}
		}
		if (flag)
		{
			z = num;
		}
		return flag;
	}

	private static bool FindFloorZ(float x, float y, float refZ, out float z)
	{
		z = refZ;
		if (N.GroundZ(x, y, refZ + 0.9f, out var gz) && gz <= refZ + 0.5f && gz >= refZ - 1.5f)
		{
			z = gz;
			return true;
		}
		return false;
	}

	private void PlaceSafely(int now, Trans t)
	{
		bool flag = CollisionReady();
		Vec3 dest = t.Dest;
		_placedFixed = t.Fixed && !t.NeedGround;
		string text;
		float z3;
		Vec3 dest2;
		if (_placedFixed)
		{
			float gz;
			float z2;
			if (FindFloorZ(dest.X, dest.Y, t.RefZ, out var z))
			{
				dest = new Vec3(dest.X, dest.Y, z);
				text = "interior floor " + z.ToString("0.0") + " (ref " + t.RefZ.ToString("0.0") + ", probe from ref+0.9, collision " + (flag ? "loaded" : "NOT loaded") + ")";
			}
			else if (!N.GroundZ(dest.X, dest.Y, t.RefZ + 0.9f, out gz) && FindSafeZ(dest.X, dest.Y, t.RefZ, 2.5f, out z2))
			{
				dest = new Vec3(dest.X, dest.Y, z2);
				text = "outdoor ground " + z2.ToString("0.0") + " (configured Z " + t.RefZ.ToString("0.0") + " was under the surface)";
			}
			else
			{
				dest = new Vec3(dest.X, dest.Y, t.RefZ);
				text = "known point Z " + t.RefZ.ToString("0.0") + " (no floor right under it, roof probe skipped, collision " + (flag ? "loaded" : "NOT loaded") + ")";
			}
		}
		else if (FindSafeZ(dest.X, dest.Y, t.RefZ, t.Tol, out z3))
		{
			dest = new Vec3(dest.X, dest.Y, z3);
			text = "ground " + z3.ToString("0.0") + " (ref " + t.RefZ.ToString("0.0") + ", collision " + (flag ? "loaded" : "NOT loaded") + ")";
		}
		else if (t.Fixed)
		{
			dest = new Vec3(dest.X, dest.Y, t.RefZ);
			text = "known point Z " + t.RefZ.ToString("0.0") + " (no probe hit, collision " + (flag ? "loaded" : "NOT loaded") + ")";
		}
		else
		{
			dest = t.Origin;
			dest2 = t.Dest;
			string text2 = dest2.ToString();
			dest2 = t.Origin;
			text = "NO sensible ground near " + text2 + " -> back where you went down " + dest2.ToString();
		}
		N.SetCoords(_player, dest.X, dest.Y, dest.Z + 0.3f);
		t.Dest = dest;
		_placed = dest;
		_placedUntil = now + 15000;
		_unfreezeAt = now + 300;
		_unfreezeHardAt = now + 5000;
		dest2 = dest;
		Log.Info("wake placement: " + dest2.ToString() + " via " + text);
	}

	private void Replace(int now, Vec3 p, string why)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Vec3 vec = V(N.Coords(_player));
		string[] obj = new string[6] { "UNDER MAP: ", why, " at ", null, null, null };
		Vec3 vec2 = vec;
		obj[3] = vec2.ToString();
		obj[4] = " -> re-placing at ";
		vec2 = p;
		obj[5] = vec2.ToString();
		Log.Info(string.Concat(obj));
		N.RequestCollision(p.X, p.Y, p.Z);
		try
		{
			N.Freeze(_player, on: true);
			_frozenByUs = true;
		}
		catch
		{
		}
		float num = p.Z;
		float z2;
		if (_placedFixed && D2(p, _placed) < 0.5f && Math.Abs(p.Z - _placed.Z) < 0.5f)
		{
			if (FindFloorZ(p.X, p.Y, p.Z, out var z))
			{
				num = z;
			}
		}
		else if (FindSafeZ(p.X, p.Y, p.Z, 4f, out z2))
		{
			num = z2;
		}
		N.SetCoords(_player, p.X, p.Y, num + 0.3f);
		_unfreezeAt = now + 500;
		_unfreezeHardAt = now + 5000;
		_airSince = 0;
		_protectUntil = Math.Max(_protectUntil, now + 3000);
		_rearmAt = Math.Max(_rearmAt, now + 3000);
		SetWakeHealth(0f);
	}

	private void Unfreeze(string why)
	{
		if (_frozenByUs)
		{
			try
			{
				N.Freeze(_player, on: false);
			}
			catch
			{
			}
			_frozenByUs = false;
			_unfreezeAt = 0;
			Log.Dbg("unfrozen (" + why + ")");
		}
	}

	private void SafetyTick(int now)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_frozenByUs && _unfreezeAt != 0 && now >= _unfreezeAt && (CollisionReady() || now >= _unfreezeHardAt))
		{
			Unfreeze(CollisionReady() ? "collision loaded" : "collision timeout");
		}
		if (!Cfg.UnderMapGuard || _st == St.Transition || now < _nextGuardAt)
		{
			return;
		}
		_nextGuardAt = now + 200;
		Vec3 lastSafe = V(N.Coords(_player));
		if (_placedUntil > now && lastSafe.Z < _placed.Z - 8f)
		{
			Replace(now, _placed, "fell " + (_placed.Z - lastSafe.Z).ToString("0") + "m below the wake point");
			return;
		}
		if (N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player))
		{
			_airSince = 0;
			return;
		}
		if (!N.InAirOrFalling(_player))
		{
			_airSince = 0;
			if (now >= _nextSafeAt && !_frozenByUs && _st == St.Normal)
			{
				_nextSafeAt = now + 1000;
				if (N.GroundZ(lastSafe.X, lastSafe.Y, lastSafe.Z + 2f, out var gz) && Math.Abs(gz - lastSafe.Z) < 3f)
				{
					_lastSafe = lastSafe;
					_haveSafe = true;
				}
			}
			return;
		}
		if (_airSince == 0)
		{
			_airSince = now;
		}
		if (now - _airSince >= 2000 && !(N.VelZ(_player) > -12f) && (!N.GroundZ(lastSafe.X, lastSafe.Y, lastSafe.Z, out var gz2) || !(gz2 < lastSafe.Z)))
		{
			if (_haveSafe)
			{
				Replace(now, _lastSafe, "falling " + ((float)(now - _airSince) / 1000f).ToString("0.0") + "s with no ground below");
			}
			else if (_placedUntil != 0)
			{
				Replace(now, _placed, "falling with no ground below (no safe spot yet, using last wake point)");
			}
		}
	}
}
