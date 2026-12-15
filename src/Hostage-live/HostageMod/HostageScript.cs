using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using HostageMod.Api;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;

namespace HostageMod;

public partial class HostageScript : Script
{
	private sealed class PinPersist
	{
		public float Daze;

		public float Past;

		public float Threshold;

		public int LastPunchAt;

		public int EndedAt;

		public int ConcussN;

		public bool WasLocked;

		public string Traits;
	}

	private sealed class BeatState
	{
		public int LastHit;

		public int LastHealth;

		public bool FlagWas;

		public string Wounds;

		public int WoundsAt;
	}

	private sealed class HuvMan
	{
		public int Ped;

		public bool Issued;

		public bool Dropped;

		public int NextAt;
	}

	private sealed class Unhorsed
	{
		public int Until;

		public int At;

		public int Reapplies;

		public bool ForcedUp;
	}

	private sealed class LcLead
	{
		public int Ped;

		public string Name;

		public int StartedAt;

		public int ArrivedAt;

		public int NextHandAt;

		public bool LagWarned;

		public bool HintStep;

		public bool BusTried;

		public bool Riding;

		public bool GettingDown;

		public bool RideRefused;
	}

	private sealed class PvWatch
	{
		public int Ped;

		public string Id;

		public uint Model;

		public float X;

		public float Y;

		public float Z;

		public int At;

		public int NextAt;

		public bool Verified;
	}

	private enum SrState
	{
		Idle,
		Surrendered,
		Acting,
		Grace,
		NoMercy
	}

	private enum SrOutcome
	{
		None,
		Rob,
		Beat,
		Arrest,
		Execute,
		Gloat
	}

	private sealed class SrMan
	{
		public int Ped;

		public uint Group;

		public bool Law;

		public bool Regrouped;
	}

	private bool _cfOn;

	private bool _cfBusUp;

	private bool _cfDeadDone;

	private int _cfAt = int.MinValue;

	private readonly HashSet<int> _koLimpLogged = new HashSet<int>();

	private readonly Dictionary<string, int> _srStallSig = new Dictionary<string, int>();

	private uint _captiveRel;

	private int _captiveRelPlayerGroup;

	internal readonly HashSet<int> CrewTied = new HashSet<int>();

	private readonly Dictionary<int, (int crew, int at)> _crewHogPend = new Dictionary<int, (int, int)>();

	private const int CrewHogWaitMs = 15000;

	private readonly Dictionary<int, int> _crewHogTry = new Dictionary<int, int>();

	private readonly List<(int ped, int crew, int at)> _crewHogPendAt = new List<(int, int, int)>();

	private const ulong SET_PED_MAX_MOVE_BLEND_RATIO = 4841514138165184074uL;

	private const ulong IS_ENTITY_ATTACHED_TO_ENTITY = 1534104948450985278uL;

	private const ulong SET_PED_CONFIG_FLAG = 1807067481085428835uL;

	private const ulong SET_MODEL_AS_NO_LONGER_NEEDED = 5393464045162287002uL;

	private int _cuffs = -1;

	private string _cuffFile;

	private uint _cuffModel;

	private string _cuffModelName;

	private bool _cuffModelChecked;

	private bool _cuffModelBad;

	private readonly Dictionary<int, int> _cuffedBodies = new Dictionary<int, int>();

	private readonly HashSet<int> _lawChecked = new HashSet<int>();

	private readonly HashSet<int> _lawWithCuffs = new HashSet<int>();

	private HashSet<uint> _lawRel;

	private HashSet<uint> _lawModels;

	private int _nextBodyPurge;

	private static readonly object MetalLock = new object();

	private static readonly HashSet<int> MetalPeds = new HashSet<int>();

	internal static volatile int CuffCountShared;

	private bool _tuneOn;

	private bool _tuneRot;

	private float _tuneStep = 0.01f;

	private int _tuneBone;

	private int _tuneModel;

	private TextElement[] _tuneText;

	private static readonly string[] TuneBones = new string[6] { "MH_R_Wrist", "MH_L_Wrist", "SKEL_R_Hand", "SKEL_L_Hand", "PH_R_Hand", "SKEL_R_Forearm" };

	private static readonly string[] TuneModels = new string[6] { "p_handcuffs01x", "p_handcuffs02x", "p_cs_handcuffs01x", "p_cs_cuffs01x", "p_handcuffs_01x", "s_handcuffs01x" };

	private readonly Random _rngCuffs = new Random();

	private Hostage _lgTestFor;

	private int _lgTestAt;

	private int _lgTestJudgeAt;

	private int _lgTestSince;

	private bool _esHookInstalled;

	private bool _esStarted;

	private Vector3 _esStart;

	private int _esStartAt;

	private int _pinPed;

	private int _pinSince;

	private float _pinDaze;

	private float _pinThreshold;

	private bool _pinLocked;

	private bool _pinTalking;

	private int _pinLastPunchAt;

	private int _pinLastHealth;

	private string _pinWounds = "";

	private string _pinTraits = "mid";

	private float _pinBlood = 100f;

	private bool _pinHasConcuss;

	private bool _pinShock;

	private int _pinWoundsN;

	private bool _pinDrunk;

	private float _pinPast;

	private int _pinConcussN;

	private int _pinAsked;

	private int _pinIntPrompt;

	private int _pinLetGoPrompt;

	private int _pinTiePrompt;

	private int _pinKillPrompt;

	private bool _pinPromptsOn;

	private long _pinTimeSumTicks;

	private int _pinTimeN;

	private long _pinTimeMaxTicks;

	private int _pinTimeLogAt;

	private int _pinMaintainPed;

	private int _pinShockClass;

	private bool _pinPosturing;

	private int _pinBluntSeqSeen = -1;

	private float _pinWForce;

	private string _pinWKind = "";

	private bool _pinWHead;

	private int _pinWAge = int.MaxValue;

	private bool _pinWByPlayer;

	private int _pinWSeq = -1;

	private int _pinGrabLockPed;

	private int _pinResistLevel;

	private int[] _pinResistFlags = Array.Empty<int>();

	private readonly Dictionary<int, PinPersist> _pinMem = new Dictionary<int, PinPersist>();

	private static readonly CultureInfo PinInv = CultureInfo.InvariantCulture;

	private static readonly int[] PinHeadBones = new int[15]
	{
		21030, 21081, 14283, 14284, 14285, 14410, 14411, 14412, 14413, 14414,
		14415, 14416, 55120, 24745, 56200
	};

	private int _pinLastFrame;

	private bool _pinFlagWas;

	private int _pinConcussPed;

	private int _pinConcussAt;

	private int _pinKoPed;

	private int _pinColdPed;

	private int _pinColdSince;

	private bool _pinColdDropped;

	private readonly Dictionary<int, int> _writheSince = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _writheTries = new Dictionary<int, int>();

	private int _nextGetUpScan;

	private bool _repairDone;

	private int _repairAt;

	private static int _woundsLoaded = -1;

	private static readonly Dictionary<int, (int at, bool hurt)> _hurtCache = new Dictionary<int, (int, bool)>();

	private readonly Dictionary<int, int> _rolledAt = new Dictionary<int, int>();

	private int _nextHeldBus;

	private readonly Dictionary<int, BeatState> _beat = new Dictionary<int, BeatState>();

	private readonly Dictionary<int, float> _beatLocalFear = new Dictionary<int, float>();

	private Func<int, float, string, string> _nemBeat;

	private Func<int, string> _nemQuery;

	private int _nemLookAt;

	private readonly Dictionary<int, int> _hubCode = new Dictionary<int, int>();

	private static readonly Dictionary<int, int> _staleLog = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _hubResumeUntil = new Dictionary<int, int>();

	private readonly List<HuvMan> _huvCrew = new List<HuvMan>();

	private HoldUpVarCore.PV _huvPV;

	private HoldUpVarCore.CV _huvCV;

	private bool _huvShaken;

	private bool _huvKneel;

	private int _huvEnd;

	private int _huvAnimAt;

	private int _huvCrewTickAt;

	private Func<int, bool> _huvIsMember;

	private int _huvMemberAt = int.MinValue;

	internal Config Cfg;

	internal readonly List<Hostage> List = new List<Hostage>();

	internal bool ExternalBlock;

	private readonly Menu _menu;

	private PromptControls _prompts;

	internal HoldUp HoldUpMgr;

	private volatile bool _killRequested;

	private readonly Hanging _hanging;

	private readonly Random _rng = new Random();

	private uint _unarmed;

	private bool _killed;

	private bool _initDone;

	private int _nextLogic;

	private int _lastLogic;

	private int _nextAllyScan;

	private int _consecutiveErrors;

	private readonly Queue<Keys> _keyQueue = new Queue<Keys>();

	private uint[] _blockCtrls;

	private readonly Dictionary<string, int> _rl = new Dictionary<string, int>();

	private uint _ropeModel;

	private bool _ropeModelBad;

	private bool _ropeModelChecked;

	private int _robPed;

	private int _robAt;

	private bool _robVanilla;

	private int _robAnimUntil;

	private readonly HashSet<int> _robbed = new HashSet<int>();

	private Hostage _eGrabFor;

	private int _eGrabAt;

	private int _eLeadDownAt;

	private static uint _eGrapple;

	private bool _eLeadDone;

	private bool _physRopeBroken;

	private int _physRopeFails;

	private const string RearGrappleAttacker = "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker";

	private const string RearGrappleVictim = "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim";

	private const uint AimControl = 4165969743u;

	private const string RearShoveDictionary = "mech_grapple@pistol@_male@_ambient@_healthy@back@_streamed";

	private const int GrabConfigFlag = 301;

	private const int GrabGrappleFlag = 2;

	private const int GrabActionFlag = 23;

	private const uint GrabMotionState = 247561816u;

	private const string GrabThrowAction = "ACT_GRAPPLE_THROW_FRONT";

	private int _nextNoMelee;

	private readonly Dictionary<int, int> _playerMeleeUntil = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _fightSince = new Dictionary<int, int>();

	private readonly HashSet<int> _noMelee = new HashSet<int>();

	private static readonly int[] NoMeleeFlags = new int[3] { 213, 170, 54 };

	private const int PcfDisableMelee = 26;

	private static readonly int[] NoFightAttrs = new int[3] { 0, 5, 46 };

	private readonly Dictionary<int, int> _koAt = new Dictionary<int, int>();

	private readonly HashSet<int> _koSkipLogged = new HashSet<int>();

	private Hostage _interroH;

	private string _interroInfo;

	internal const string ArmedHint = "He's still armed - make him drop it / disarm him";

	private int _dsPed;

	private int _dsAt;

	private int _dsEndAt;

	private int _dsNextGuard;

	private int _dsAnimCheckAt;

	private bool _dsAnimStarted;

	private string _dsLabel;

	private static readonly string[] _gunList = new string[44]
	{
		"weapon_revolver_cattleman", "weapon_revolver_cattleman_mexican", "weapon_revolver_doubleaction", "weapon_revolver_doubleaction_gambler", "weapon_revolver_doubleaction_exotic", "weapon_revolver_schofield", "weapon_revolver_schofield_golden", "weapon_revolver_lemat", "weapon_revolver_navy", "weapon_pistol_volcanic",
		"weapon_pistol_m1899", "weapon_pistol_semiauto", "weapon_pistol_mauser", "weapon_repeater_carbine", "weapon_repeater_winchester", "weapon_repeater_henry", "weapon_repeater_evans", "weapon_rifle_varmint", "weapon_rifle_springfield", "weapon_rifle_boltaction",
		"weapon_rifle_elephant", "weapon_sniperrifle_rollingblock", "weapon_sniperrifle_carcano", "weapon_shotgun_doublebarrel", "weapon_shotgun_doublebarrel_exotic", "weapon_shotgun_sawedoff", "weapon_shotgun_pump", "weapon_shotgun_repeating", "weapon_shotgun_semiauto", "weapon_bow",
		"weapon_bow_improved", "weapon_melee_knife", "weapon_melee_knife_miner", "weapon_melee_knife_civil_war", "weapon_melee_knife_jawbone", "weapon_melee_machete", "weapon_melee_hatchet", "weapon_melee_cleaver", "weapon_thrown_throwing_knives", "weapon_thrown_tomahawk",
		"weapon_thrown_dynamite", "weapon_thrown_molotov", "weapon_melee_knife_vampire", "weapon_revolver_navy_crossover"
	};

	private static readonly string[] _weaponSlots = new string[16]
	{
		"SLOT_REVOLVER_CATTLEMAN", "SLOT_REVOLVER_DOUBLEACTION", "SLOT_REVOLVER_SCHOFIELD", "SLOT_REVOLVER_LEMAT", "SLOT_REVOLVER_NAVY", "SLOT_PISTOL_VOLCANIC", "SLOT_PISTOL_M1899", "SLOT_PISTOL_MAUSER", "SLOT_PISTOL_SEMIAUTO", "SLOT_SHOTGUN_SAWEDOFF",
		"SLOT_REPEATER", "SLOT_RIFLE", "SLOT_SHOTGUN", "SLOT_SNIPERRIFLE", "SLOT_BOW", "SLOT_KNIFE"
	};

	private readonly Dictionary<int, int> _riders = new Dictionary<int, int>();

	private readonly Dictionary<int, Unhorsed> _unhorsed = new Dictionary<int, Unhorsed>();

	private int _nextUnhorseScan;

	private bool _kneelBusUp;

	private readonly List<LcLead> _lcLeads = new List<LcLead>();

	private int _lcTickAt;

	private int _lcFileAt = int.MinValue;

	private DateTime _lcFileStamp = DateTime.MinValue;

	private bool _lcCampKnown;

	private float _lcX;

	private float _lcY;

	private float _lcZ;

	private bool _lcFileLogged;

	private Func<int, int> _lcShState;

	private Action<int> _lcShDo;

	private Func<int, bool> _lcIsCaptive;

	private int _lcApiAt = int.MinValue;

	private Func<float[]> _lcCampBus;

	private Func<int, int> _lcArrived;

	private int _lcBusAt = int.MinValue;

	private LeadCampCore.CampSource _lcSrcLogged = (LeadCampCore.CampSource)(-1);

	private int _lfKept;

	private const ulong TaskKnockedOut = 17943510727269112360uL;

	private readonly Dictionary<int, int> _lieFlowUntil = new Dictionary<int, int>();

	private int _lkAt;

	private readonly HashSet<int> _lkSaid = new HashSet<int>();

	private LooseHostageStore _persist;

	private string _persistPath;

	private bool _persistLoaded;

	private int _persistPlayerSeenAt;

	private int _persistLastSaveAt;

	private int _persistNextTry;

	private string _persistPendingId;

	private uint _persistPendingModel;

	private int _persistPendingSince;

	private readonly HashSet<string> _persistSpawned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _persistDespawnKeep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _persistForgotten = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private string _persistLastWritten;

	private Func<int, string[]> _oxItems;

	private Action<int, int> _oxAct;

	private int _oxAt;

	private int _persistCleanAt;

	private readonly HashSet<int> _persistCleanTest = new HashSet<int>();

	private readonly HashSet<int> _pcDupLook = new HashSet<int>();

	private string _persistCleanTestId;

	private LooseHostageRecord _persistCleanTestRec;

	private int _persistCleanTestUntil;

	private string _persistCleanTestResult = "";

	private readonly Dictionary<int, KeyValuePair<string, uint>> _persistCreatedByUs = new Dictionary<int, KeyValuePair<string, uint>>();

	private string _pcDupId;

	private LooseHostageRecord _pcDupRec;

	private int _pcDupLive;

	private int _pcDupA;

	private int _pcDupB;

	private int _pcDupAt;

	private readonly List<string> _pcDupPass = new List<string>();

	private readonly List<PvWatch> _pvWatch = new List<PvWatch>();

	private int _pawNextAt;

	private int _pawDragIdleSince;

	private bool _pawDragSet;

	private readonly PlayerAnimWatchCore.Stuck _pawStuck = new PlayerAnimWatchCore.Stuck();

	private bool _rawHookInstalled;

	private int _raPed;

	private int _raSpawnAt;

	private int _raNext;

	private int _raTries;

	private bool _raHookInstalled;

	private bool _robSpawnReq;

	private uint _robModel;

	private int _robWaitUntil;

	private Keys _robCombo = Keys.OemPeriod | Keys.Shift | Keys.Control;

	private string _rl8Name;

	private uint _rl8Model;

	private int _rl8Deadline;

	private int _rl8Settled;

	private int _rl8Tries;

	private int _rl8AskedAt;

	private readonly List<RobCarryCore.Carry> _rc = new List<RobCarryCore.Carry>();

	private int _rcNextTick;

	private const ulong NGetGuid = 9830792004758178441uL;

	private const ulong NAddItem = 14653888525029249677uL;

	private const ulong NItemCount = 16683567631077702622uL;

	private const ulong NRemoveItem = 12976432436848844238uL;

	private const ulong NHasWeapon = 10226742572059207868uL;

	private const ulong NSetCurWeapon = 12535367907453402124uL;

	private const ulong NDropsWhenDead = 5146179700877021608uL;

	private const ulong NLooter = 17234605998734855944uL;

	private const ulong NFullyLooted = 10224330696565479254uL;

	private const ulong NCashInc = 13561502708646966817uL;

	private const ulong NGoAimEntity = 12871679457162276423uL;

	private RobEndingCore.End _reEnd;

	private int _reStart;

	private int _reNextTask;

	private int _reUntil;

	private bool _reActive;

	private bool _reHookInstalled;

	private readonly Random _reRng = new Random();

	private const ulong NAimAt = 11192495582369525587uL;

	private const ulong NSetRel = 13773674009954236333uL;

	private const ulong NGetRel = 11415340851948334684uL;

	private const ulong NSetPedGroup = 14414461841627274642uL;

	private const ulong NShooting = 3774412487161016737uL;

	private const ulong NGoTo = 7640095384362883202uL;

	private const ulong NWander = 13518926983824632347uL;

	private const ulong NMelee = 2048242048576781881uL;

	private const ulong NFadeOut = 4667727739079408100uL;

	private const ulong NFadeIn = 7639579368401305079uL;

	private const ulong NCash = 865494595029008758uL;

	private const ulong NCashDec = 5074369816927824506uL;

	private const ulong NBounty = 6066641905145948182uL;

	private const ulong NBeingArrested = 14418338981102322548uL;


	private const string SrDict = "mech_busted@arrest";

	private const string SrClip = "hands_up_loop";

	private static readonly uint _srPid = (uint)Process.GetCurrentProcess().Id;

	private SrState _srState;

	private SrOutcome _srOutcome;

	private readonly List<SrMan> _srMen = new List<SrMan>();

	private readonly List<int> _srFoes = new List<int>();

	private readonly Dictionary<uint, int[]> _srRelOld = new Dictionary<uint, int[]>();

	private readonly HashSet<uint> _srBrokenGroups = new HashSet<uint>();

	private HashSet<uint> _srLawGroups;

	private uint _srPlayerGroup;

	private uint _srCiv;

	private int _srPrompt;

	private int _srLeader;

	private int _srStep;

	private bool _srPromptShown;

	private bool _srVanillaArrest;

	private bool _srNeutral;

	private bool _srFaded;

	private int _srDownSince;

	private int _srNextScan;

	private int _srCooldownUntil;

	private int _srUntil;

	private int _srReleasedAt;

	private int _srAimSince = -1;

	private int _srDecideAt;

	private int _srNeutralAt;

	private int _srNextAnim;

	private int _srNextRetask;

	private bool _srKeyWasDown;

	private bool _srMelee;

	private bool _srFromDown;

	private bool _srRagdollOff;

	private bool _srPlayerDownScan;

	private bool _srSoloHands;

	private int _srKeyLogAt;

	private int _srDebounceUntil;

	private int _srWatchAt;

	private int _srGetUpAt;

	private int _srBeganAt;

	private int _srRunSince;

	private int _srStepAt;

	private int _srKoEnd;

	private string _srLeaderName;

	private static bool _focusWas = true;

	private static int _focusBackAt = int.MinValue;

	private static int _ignLogAt = int.MinValue;

	internal static volatile int SrEvtAt = int.MinValue;

	internal static volatile int SrEvtLastRaw = int.MinValue;

	internal static volatile bool SrEvtPending;

	private int _srEvtSuppressUntil;

	private bool _srMustRelease;

	private static readonly FocusProbe _focus = new FocusProbe(GetForegroundWindow, delegate(IntPtr h)
	{
		GetWindowThreadProcessId(h, out var pid2);
		return pid2;
	}, delegate(uint pid)
	{
		using Process process = Process.GetProcessById((int)pid);
		return process.ProcessName;
	}, _srPid);

	private bool _srNeedRelease;

	private bool _srHoldNoted;

	private readonly Dictionary<int, uint> _sgOrig = new Dictionary<int, uint>();

	private readonly HashSet<uint> _sgNeutralGroups = new HashSet<uint>();

	private uint _sgNeutralFor;

	private bool _testRequested;

	private int _testPrompt;

	private int _testUntil;

	private int _testNextLog;

	private bool _testPressedLogged;

	private int _testDownAt;

	private static IntPtr _testLit;

	private static IntPtr _testTxt;

	private readonly HashSet<int> _writheArmed = new HashSet<int>();

	private readonly HashSet<int> _writheTied = new HashSet<int>();

	private readonly HashSet<int> _writheWithheldLogged = new HashSet<int>();

	internal int CuffCount
	{
		get
		{
			EnsureCuffs();
			return _cuffs;
		}
	}

	internal int ActiveCount => List.Count((Hostage h) => !h.Finished && h.State != HostageState.Dead);

	internal int Now => Game.GameTime;

	private string GrabVictimDict => Cfg.GrabClipDict + "victim";

	private string GrabAttackerDict => Cfg.GrabClipDict + "attacker";

	internal int LfKept => _lfKept;

	internal string LfSpeedName => LeadFollowCore.Name(LeadFollowCore.Effective(LeadFollowCore.SpeedRow, LeadFollowCore.Mode));

	private string Who
	{
		get
		{
			if (!string.IsNullOrEmpty(_srLeaderName))
			{
				return _srLeaderName;
			}
			return "He";
		}
	}

	private void AggroBusUp()
	{
		if (_cfBusUp)
		{
			return;
		}
		_cfBusUp = true;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.AggroClear", new Func<string, int>(AggroClear));
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Ceasefire", (Func<bool>)(() => _cfOn));
			AppDomain.CurrentDomain.SetData("HostageMod.v1.Aggro.Version", "hostage-aggro 1.0 (0.6.17)");
			Log.Info("aggro: bus up (HostageMod.v1.AggroClear / Ceasefire)");
		}
		catch (Exception ex)
		{
			Log.Info("aggro bus: " + ex.Message);
		}
	}

	internal int AggroClear(string why)
	{
		int j = 0;
		try
		{
			int pl = N.PlayerPed();
			if (pl == 0)
			{
				return 0;
			}
			IsLawGroup(0u);
			uint civ = ((_srCiv != 0) ? _srCiv : PromptDraw.Joaat("REL_CIVMALE"));
			Func<int, bool> isMember = null;
			try
			{
				isMember = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
			}
			catch
			{
			}
			bool downedResets = false;
			try
			{
				downedResets = AppDomain.CurrentDomain.GetData("DownedMod.v1.AggroReset") != null;
			}
			catch
			{
			}
			if (downedResets)
			{
				Log.Info("aggro: DownedMod.v1.AggroReset present - leaving relationship groups alone");
			}
			HashSet<int> keepTasks = new HashSet<int>(_srMen.Select((SrMan m) => m.Ped));
			Vector3 me = N.Coords(pl);
			float r2 = Cfg.AggroClearRadius * Cfg.AggroClearRadius;
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped p in allPeds)
			{
				if (p == null)
				{
					continue;
				}
				int h = p.Handle;
				if (h == 0 || h == pl || !N.IsHuman(h) || N.IsDead(h))
				{
					continue;
				}
				Vector3 vector = N.Coords(h);
				float dx = vector.X - me.X;
				float dy = vector.Y - me.Y;
				float dz = vector.Z - me.Z;
				if (dx * dx + dy * dy + dz * dz > r2)
				{
					continue;
				}
				try
				{
					if (isMember != null && isMember(h))
					{
						continue;
					}
				}
				catch
				{
				}
				Hostage host = Find(h);
				if (host != null && !host.Finished)
				{
					continue;
				}
				int rel = 3;
				try
				{
					rel = N.Relationship(h, pl);
				}
				catch
				{
				}
				bool combat = false;
				try
				{
					combat = N.IsInCombatWith(h, pl);
				}
				catch
				{
				}
				if (!combat && rel < 4)
				{
					continue;
				}
				try
				{
					if (!keepTasks.Contains(h))
					{
						N.KeepTask(h, on: false);
						N.ClearTasks(h);
					}
					if (N.RelGroup(h) != civ && !downedResets)
					{
						Function.Call(14414461841627274642uL, h, civ);
						foreach (SrMan i in _srMen)
						{
							if (i.Ped == h && !i.Regrouped)
							{
								i.Regrouped = true;
							}
						}
					}
					j++;
				}
				catch
				{
				}
			}
			try
			{
				LawClear0159("surrender ceasefire", settleBounty: false);
			}
			catch
			{
			}
			_cfOn = true;
			_cfAt = Environment.TickCount;
			try
			{
				AppDomain.CurrentDomain.SetData("HostageMod.v1.AggroClearedAt", _cfAt);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Log.Info("aggro clear failed: " + ex.Message);
		}
		Log.Info("AGGRO cleared: " + j + " peds (" + why + ")");
		return j;
	}

	// 0.6.145 (Mike 21:46): after he died the Laramie riders who killed him were still there and still at war; he respawned
	// next to them and was shot in the face 8 s later. Now for RespawnCalmMs after a respawn, anyone near you who is in combat
	// with you is calmed and sent off (same AggroClear the death already uses). Shooting or punching ends it at once.
	internal static bool RespawnCalm0145 = true;

	internal static int RespawnCalmMs0145 = 60000;

	private int _rcUntil0145;

	private int _rcNext0145;

	private void RespawnCalmTick0145(int now, int pl)
	{
		if (_rcUntil0145 == 0 || now < _rcNext0145)
		{
			return;
		}
		if (now > _rcUntil0145)
		{
			_rcUntil0145 = 0;
			Log.Info("[RESPAWNCALM] over");
			return;
		}
		_rcNext0145 = now + 1000;
		bool attacked = false;
		try
		{
			attacked = Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { pl }) || N.InMelee(pl);
		}
		catch
		{
		}
		if (attacked)
		{
			_rcUntil0145 = 0;
			Log.Info("[RESPAWNCALM] ended - you attacked");
			return;
		}
		int fighting = 0;
		try
		{
			Vector3 me = N.Coords(pl);
			foreach (Ped p in World.GetAllPeds())
			{
				if (p == null)
				{
					continue;
				}
				int h = p.Handle;
				if (h != 0 && h != pl && N.IsHuman(h) && !N.IsDead(h) && (N.Coords(h) - me).Length() < 150f && N.IsInCombatWith(h, pl))
				{
					fighting++;
				}
			}
		}
		catch
		{
		}
		if (fighting > 0)
		{
			int j = AggroClear("respawn calm");
			Log.Info("[RESPAWNCALM] " + fighting + " man/men in combat with you after respawn - calmed " + j);
		}
	}

	private void CeasefireTick(int now, int pl)
	{
		AggroBusUp();
		if (N.IsDead(pl))
		{
			if (!_cfDeadDone)
			{
				_cfDeadDone = true;
				AggroClear("you died");
			}
			return;
		}
		if (_cfDeadDone && RespawnCalm0145)
		{
			_rcUntil0145 = now + RespawnCalmMs0145;
			_rcNext0145 = now + 1500;
			Log.Info("[RESPAWNCALM] you are back - men near you who were fighting you are calmed for " + RespawnCalmMs0145 / 1000 + " s (0.6.145)");
		}
		_cfDeadDone = false;
		RespawnCalmTick0145(now, pl);
		if (!_cfOn || (now - _cfAt < 1500 && now >= _cfAt))
		{
			return;
		}
		bool attacked = false;
		try
		{
			attacked = Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { pl });
		}
		catch
		{
		}
		if (!attacked)
		{
			try
			{
				attacked = N.ControlJustPressed(PromptDraw.Joaat("INPUT_MELEE_ATTACK")) && N.InMelee(pl);
			}
			catch
			{
			}
		}
		if (!attacked)
		{
			try
			{
				attacked = Function.Call<bool>(15909556250171936727uL, new InputArgument[1] { pl }) || Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { pl });
			}
			catch
			{
			}
		}
		if (attacked)
		{
			EndCeasefire("you attacked");
		}
	}

	internal void EndCeasefire(string why)
	{
		if (_cfOn)
		{
			_cfOn = false;
			Log.Info("aggro: ceasefire over - " + why);
			// 0.6.152 (Mike 12 Dec 21:56: "now i gave up, they kinda bugged out and left me"): at 21:55:35 the surrender broke
			// and we said "4 men open fire", but Downed's ceasefire still held their groups calm until 21:55:55, so the Laramies
			// just wandered off. End Downed's ceasefire at the same moment. Kill: Hostage.ini [Surrender] DownedCeasefireSync=false.
			if (Cfg.DownedCeasefireSync06152)
			{
				try
				{
					if (AppDomain.CurrentDomain.GetData("DownedMod.v1.CeasefireEnd") is Action<string> end)
					{
						end("Hostage: " + why);
						Log.Info("aggro: told Downed to end its ceasefire too (0.6.152)");
					}
				}
				catch (Exception ex)
				{
					Log.Info("aggro: Downed ceasefire end failed: " + ex.Message);
				}
			}
		}
	}

	private static bool MoveInput()
	{
		try
		{
			uint lr = PromptDraw.Joaat("INPUT_MOVE_LR");
			uint ud = PromptDraw.Joaat("INPUT_MOVE_UD");
			float a = Math.Abs(Function.Call<float>(17022651722841437539uL, new InputArgument[2] { 0, lr })) + Math.Abs(Function.Call<float>(17022651722841437539uL, new InputArgument[2] { 0, ud }));
			float b = Math.Abs(Function.Call<float>(1289816700883198844uL, new InputArgument[2] { 0, lr })) + Math.Abs(Function.Call<float>(1289816700883198844uL, new InputArgument[2] { 0, ud }));
			return a > 0.2f || b > 0.2f;
		}
		catch
		{
			return false;
		}
	}

	private void GiveControlBack(int pl, string why)
	{
		try
		{
			StopHandsUp(pl);
		}
		catch
		{
		}
		try
		{
			Function.Call(1687984505842882311uL, pl);
		}
		catch
		{
		}
		try
		{
			RestorePlayerRagdoll(pl);
		}
		catch
		{
		}
		try
		{
			N.ReleasePlayerControl();
		}
		catch
		{
		}
		_srFromDown = false;
		_srGetUpAt = 0;
		Log.Info("surrender: control back (" + why + ")");
	}

	private string RobEverything(int pl, out int cashTaken)
	{
		cashTaken = 0;
		List<string> took = new List<string>();
		try
		{
			int cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
			if (cash > 0 && Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { cash }))
			{
				cashTaken = cash;
			}
		}
		catch
		{
		}
		if (Cfg.RobTakeValuables)
		{
			int inv = 1;
			try
			{
				int v = Function.Call<int>(1428261904970051171uL, new InputArgument[1] { pl });
				if (v > 0)
				{
					inv = v;
				}
			}
			catch
			{
			}
			uint reason = N.Hash("REMOVE_REASON_DEFAULT");
			int items = 0;
			string[] array = (Cfg.RobValuables ?? "").Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i].Trim();
				if (name.Length == 0)
				{
					continue;
				}
				try
				{
					uint h = N.Hash(name);
					int cnt = Function.Call<int>(16683567631077702622uL, new InputArgument[3] { inv, h, false });
					if (cnt > 0 && Function.Call<bool>(12976432436848844238uL, new InputArgument[4] { inv, h, cnt, reason }))
					{
						items += cnt;
					}
				}
				catch
				{
				}
			}
			if (items > 0)
			{
				took.Add(items + " valuables");
			}
		}
		return string.Join(", ", took);
	}

	private void KoLimpLog(int ped, int st)
	{
		if (_koLimpLogged.Count > 512)
		{
			_koLimpLogged.Clear();
		}
		if (_koLimpLogged.Add(ped))
		{
			string[] obj = new string[6]
			{
				"native-carry: KO limp so vanilla pick up can appear ped=",
				ped.ToString(),
				" wasState=",
				st.ToString(),
				" reason: Wounds body=",
				null
			};
			string wb = WoundsBody(ped);
			obj[5] = ((wb != null && wb.Length > 0) ? wb : "n/a (Wounds not answering)");
			Log.Info(string.Concat(obj));
		}
	}

	private unsafe uint CaptiveRel(int pl)
	{
		if (_captiveRel == 0)
		{
			uint g = 0u;
			try
			{
				PED.ADD_RELATIONSHIP_GROUP("HOSTAGE_CAPTIVE", &g);
			}
			catch
			{
			}
			_captiveRel = g;
			Log.Info("captive relationship group HOSTAGE_CAPTIVE = 0x" + g.ToString("X8") + " (to player " + Cfg.CaptiveRelToPlayer + ", player to him " + Cfg.PlayerRelToCaptive + "; never 0-2 = companion/respect/like)");
		}
		uint pg = 0u;
		try
		{
			pg = N.RelGroup(pl);
		}
		catch
		{
		}
		if (_captiveRel != 0 && pg != 0 && pg != (uint)_captiveRelPlayerGroup)
		{
			_captiveRelPlayerGroup = (int)pg;
			N.SetRel(Cfg.CaptiveRelToPlayer, _captiveRel, pg);
			N.SetRel(Cfg.PlayerRelToCaptive, pg, _captiveRel);
		}
		return _captiveRel;
	}

	internal void MakeCaptiveShootable(Hostage h, int ped, int pl)
	{
		if (h == null || ped == 0)
		{
			return;
		}
		uint g = CaptiveRel(pl);
		if (g != 0 && N.RelGroup(ped) != g)
		{
			N.SetRelGroup(ped, g);
			if (!h.CaptiveRelSet)
			{
				Log.Info(h.Label + ": into HOSTAGE_CAPTIVE (was 0x" + h.OriginalRelGroup.ToString("X8") + ") - shootable, not friendly");
			}
		}
		if (h.CaptiveRelSet)
		{
			return;
		}
		h.CaptiveRelSet = true;
		try
		{
			ENTITY.SET_ENTITY_CAN_BE_DAMAGED(ped, toggle: true);
		}
		catch
		{
		}
		try
		{
			ENTITY.SET_ENTITY_INVINCIBLE(ped, toggle: false);
		}
		catch
		{
		}
		try
		{
			PED.SET_PED_CAN_BE_TARGETTED(ped, toggle: true);
		}
		catch
		{
		}
		try
		{
			int rel = N.Relationship(ped, pl);
			Log.Info(h.Label + ": relToPlayer now " + rel + " (1 = respect was the bug)");
		}
		catch
		{
		}
	}

	internal void RestoreCaptiveRel(Hostage h)
	{
		if (h != null && h.Ped != 0 && !h.CaptiveRelSet)
		{
			SgRestore(h.Ped, "hostage released (hands-up hold)", force: true);
		}
		else
		{
			if (h == null || !h.CaptiveRelSet || h.Ped == 0 || !N.Exists(h.Ped))
			{
				return;
			}
			SgRestore(h.Ped, "hostage released", force: true);
			try
			{
				if (h.OriginalRelGroup != 0 && N.RelGroup(h.Ped) == _captiveRel)
				{
					N.SetRelGroup(h.Ped, h.OriginalRelGroup);
				}
			}
			catch
			{
			}
			h.CaptiveRelSet = false;
		}
	}

	internal bool CrewTieJobOpen(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (_crewHogPend.ContainsKey(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (N.Exists(ped) && N.IsBeingHogtied(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (HoldUpMgr != null && HoldUpMgr.HandsUpForCrew(ped) != 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private int LiveCrewMode()
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.CrewHostageMode") is Func<int> fn)
			{
				return fn();
			}
		}
		catch
		{
		}
		return 1;
	}

	internal void ApiCrewTie(int ped, int crew)
	{
		try
		{
			if (_killed || !Cfg.Enabled || !CrewHostagesCore.Enabled || ped == 0)
			{
				return;
			}
			int pl = N.PlayerPed();
			bool exists = N.Exists(ped);
			bool dead = exists && N.IsDead(ped);
			string state;
			bool wo = exists && WoundsOut(ped, out state);
			bool being = exists && N.IsBeingHogtied(ped);
			bool hog = exists && (N.IsHogtied(ped) || being);
			bool carried = exists && (N.IsPlayerCarryingOrPickingUp(ped, pl) || N.IsEntityAttached(ped));
			bool rag = exists && N.IsRagdoll(ped);
			int forCrew = ((HoldUpMgr != null) ? HoldUpMgr.HandsUpForCrew(ped) : 0);
			Hostage already = Find(ped);
			bool crewOk = crew != 0 && N.Exists(crew) && !N.IsDead(crew) && !WoundsOut(crew, out state);
			float cd = ((crewOk && exists) ? DistTo(ped, N.Coords(crew)) : 999f);
			int mode = LiveCrewMode();
			bool onList = exists && HoldUpMgr != null && HoldUpMgr.IsOnHandsUpList(ped);
			bool dcap = exists && HoldUpMgr != null && HoldUpMgr.IsDownCaptive(ped);
			CrewTieHandsCore.Plan cth = CrewTieHandsCore.Decide(CrewTieHandsCore.Enabled, exists, dead, wo, hog, being, carried, rag, forCrew != 0, onList, dcap, already != null, crewOk, cd, 2.5f, CrewHostagesCore.HogtieDowned, mode);
			string block = cth.Block;
			if (block != null)
			{
				Log.Info("[CREWHOSTAGE] tie refused ped=" + ped + " crew=" + crew + ": " + block);
				return;
			}
			if (cth.ViaOwnList || cth.DownCaptiveHog)
			{
				Log.Info(CrewTieHandsCore.AcceptLog(ped, crew, cth.Vanilla, cth.DownCaptiveHog));
			}
			if (cth.Vanilla)
			{
				StartCrewVanillaHog(ped, crew, already);
				return;
			}
			if (already != null)
			{
				Log.Info("[CREWHOSTAGE] ped=" + ped + " is already your hostage (" + already.State.ToString() + ") - no second tie");
				return;
			}
			if (CapturesBlocked(out var bw))
			{
				Log.Info("[CREWHOSTAGE] tie refused ped=" + ped + ": " + bw);
				return;
			}
			if (N.HasWeaponInHand(ped))
			{
				try
				{
					N.DropHeldWeapon(ped);
				}
				catch
				{
				}
				if (N.HasWeaponInHand(ped))
				{
					Log.Info("[CREWHOSTAGE] tie refused ped=" + ped + ": still has a gun in his hand");
					return;
				}
			}
			if (ActiveCount >= Cfg.MaxHostages)
			{
				Log.Info("[CREWHOSTAGE] tie refused ped=" + ped + ": you hold " + ActiveCount + "/" + Cfg.MaxHostages + " hostages");
				Hint("You can't handle more than " + Cfg.MaxHostages + " hostages.");
			}
			else
			{
				Hostage h = Track(ped, CaptureSource.HoldUp, HostageState.Surrendered);
				h.CrewCaptor = ((CrewHostagesCore.CrewSideArrest && crewOk) ? crew : 0);
				HoldUpMgr?.Forget(ped);
				CrewTied.Add(ped);
				Raise("captured", h, "crew");
				Bind(h, Now);
				Log.Info("[CREWHOSTAGE] TIED ped=" + ped + " (" + h.Label + ") by crew ped=" + crew + " - a normal tied hostage: hold G for his orders; state " + h.State);
			}
		}
		catch (Exception ex)
		{
			Log.Error("[CREWHOSTAGE] crewtie: " + ex.Message);
		}
	}

	private void StartCrewVanillaHog(int ped, int crew, Hostage already)
	{
		if (N.IsDead(ped))
		{
			Log.Info("[CREWHOSTAGE] vanilla hogtie skipped ped=" + ped + ": dead");
			return;
		}
		if (CapturesBlocked(out var bw))
		{
			Log.Info("[CREWHOSTAGE] vanilla hogtie refused ped=" + ped + ": " + bw);
			return;
		}
		if (ActiveCount >= Cfg.MaxHostages && already == null)
		{
			Log.Info("[CREWHOSTAGE] vanilla hogtie refused ped=" + ped + ": you hold " + ActiveCount + "/" + Cfg.MaxHostages + " hostages");
			Hint("You can't handle more than " + Cfg.MaxHostages + " hostages.");
			return;
		}
		if (N.IsHogtied(ped) && !N.IsBeingHogtied(ped))
		{
			ApiCrewHog(ped, crew);
			return;
		}
		try
		{
			N.TaskHogtieTarget(crew, ped);
		}
		catch (Exception ex)
		{
			Log.Info("[CREWHOSTAGE] vanilla hogtie task failed ped=" + ped + " crew=" + crew + ": " + ex.Message);
			return;
		}
		_crewHogPend[ped] = (crew, Now);
		_crewHogTry[ped] = 1;
		Log.Info("[CREWHOSTAGE] vanilla hogtie started ped=" + ped + " crew=" + crew + " (downed / unconscious surrendered man; no Bind)");
	}

	private void HogDiag(int ped, int crew, int attempt, float crewD)
	{
		try
		{
			bool rag = N.IsRagdoll(ped);
			bool wr = N.IsPedInWrithe(ped);
			bool inc = N.IsIncapacitated(ped);
			string state;
			bool wo = WoundsOut(ped, out state);
			bool cant = !wo && WoundsCantStand(ped, out state);
			bool being = N.IsBeingHogtied(ped);
			bool ko = N.TaskStatus(ped, 4804324860836235237uL) != 7;
			bool ca = crew != 0 && N.Exists(crew) && !N.IsDead(crew);
			bool cdn = ca && (N.IsRagdoll(crew) || N.IsPedInWrithe(crew) || WoundsOut(crew, out state));
			Log.Info(HogRetryCore.Diag(ped, crew, attempt, 1 + HogRetryCore.ClampRetries(HogRetryCore.MaxRetries), crewD, rag, wr, inc, wo, cant, being, ko, ca, cdn));
		}
		catch (Exception ex)
		{
			Log.Info("[HOGDIAG] ped=" + ped + " error: " + ex.Message);
		}
	}

	internal void CrewHogPendTick(int now)
	{
		if (_crewHogPend.Count == 0)
		{
			return;
		}
		List<int> done = null;
		foreach (KeyValuePair<int, (int, int)> kv in _crewHogPend)
		{
			int ped = kv.Key;
			int crew = kv.Value.Item1;
			int at = kv.Value.Item2;
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				Log.Info("[CREWHOSTAGE] vanilla hogtie dropped ped=" + ped + ": gone or dead - nothing written");
				(done ?? (done = new List<int>())).Add(ped);
				continue;
			}
			if (N.IsHogtied(ped) && !N.IsBeingHogtied(ped))
			{
				ApiCrewHog(ped, crew);
				(done ?? (done = new List<int>())).Add(ped);
				continue;
			}
			int at2;
			int attempts = ((!_crewHogTry.TryGetValue(ped, out at2)) ? 1 : at2);
			bool crewFit = false;
			float crewD = 999f;
			try
			{
				crewFit = crew != 0 && N.Exists(crew) && !N.IsDead(crew) && !WoundsOut(crew, out var _);
				if (crewFit)
				{
					crewD = DistTo(ped, N.Coords(crew));
					crewFit = crewD <= HogRetryCore.MaxCrewDistM;
				}
			}
			catch
			{
				crewFit = false;
			}
			HogRetryCore.Act act = HogRetryCore.Next(HogRetryCore.Enabled, attempts, now - at, crewFit);
			if (act == HogRetryCore.Act.Wait)
			{
				continue;
			}
			if (HogRetryCore.Enabled)
			{
				HogDiag(ped, crew, attempts, crewD);
			}
			if (act == HogRetryCore.Act.Retry)
			{
				try
				{
					N.TaskHogtieTarget(crew, ped);
				}
				catch (Exception ex)
				{
					Log.Info("[HOGRETRY] ped=" + ped + " task failed: " + ex.Message);
					(done ?? (done = new List<int>())).Add(ped);
					continue;
				}
				_crewHogTry[ped] = attempts + 1;
				_crewHogPendAt.Add((ped, crew, now));
				Log.Info(HogRetryCore.RetryLine(ped, crew, attempts + 1, 1 + HogRetryCore.ClampRetries(HogRetryCore.MaxRetries)));
				continue;
			}
			Log.Info("[CREWHOSTAGE] vanilla hogtie did not take ped=" + ped + " crew=" + crew + " in " + 15 + " s");
			if (HogRetryCore.Enabled)
			{
				Log.Info(HogRetryCore.GiveUpLine(ped, crew, attempts, crewFit ? "still not hogtied after the last attempt" : ("crew man is gone, down or farther than " + HogRetryCore.MaxCrewDistM.ToString("0") + " m")));
			}
			(done ?? (done = new List<int>())).Add(ped);
		}
		if (_crewHogPendAt.Count > 0)
		{
			foreach (var t in _crewHogPendAt)
			{
				_crewHogPend[t.ped] = (t.crew, t.at);
			}
			_crewHogPendAt.Clear();
		}
		if (done == null)
		{
			return;
		}
		foreach (int p in done)
		{
			_crewHogPend.Remove(p);
			_crewHogTry.Remove(p);
		}
	}

	internal void ApiCrewHog(int ped, int crew)
	{
		try
		{
			if (!_killed && Cfg.Enabled && CrewHostagesCore.Enabled && ped != 0)
			{
				int pl = N.PlayerPed();
				bool exists = N.Exists(ped);
				bool dead = exists && N.IsDead(ped);
				string state;
				bool wo = exists && WoundsOut(ped, out state);
				bool hog = exists && N.IsHogtied(ped);
				bool being = exists && N.IsBeingHogtied(ped);
				bool carried = exists && (N.IsPlayerCarryingOrPickingUp(ped, pl) || N.IsEntityAttached(ped));
				Hostage already = Find(ped);
				bool crewOk = crew != 0 && N.Exists(crew) && !N.IsDead(crew) && !WoundsOut(crew, out state);
				float cd = ((crewOk && exists) ? DistTo(ped, N.Coords(crew)) : 999f);
				string block = CrewHostagesCore.HogRegisterBlock(exists, dead, wo, hog, being, carried, already != null, crewOk, cd, 3.5f, CrewHostagesCore.HogtieDowned);
				string bw;
				if (block != null)
				{
					Log.Info("[CREWHOSTAGE] hogtie-register refused ped=" + ped + " crew=" + crew + ": " + block);
				}
				else if (CapturesBlocked(out bw))
				{
					Log.Info("[CREWHOSTAGE] hogtie-register refused ped=" + ped + ": " + bw);
				}
				else if (ActiveCount >= Cfg.MaxHostages && already == null)
				{
					Log.Info("[CREWHOSTAGE] hogtie-register refused ped=" + ped + ": you hold " + ActiveCount + "/" + Cfg.MaxHostages + " hostages");
					Hint("You can't handle more than " + Cfg.MaxHostages + " hostages.");
				}
				else
				{
					RegisterDownHostage(ped, already, hog: true);
					HoldUpMgr?.Forget(ped);
					Log.Info("[CREWHOSTAGE] HOGTIED ped=" + ped + " by crew ped=" + crew + " - registered only, rope stays on, no untie");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[CREWHOSTAGE] crewhog: " + ex.Message);
		}
	}

	internal static bool IsMetalCuffedShared(int ped)
	{
		lock (MetalLock)
		{
			return MetalPeds.Contains(ped);
		}
	}

	private static void MarkMetal(int ped, bool on)
	{
		lock (MetalLock)
		{
			if (on)
			{
				MetalPeds.Add(ped);
			}
			else
			{
				MetalPeds.Remove(ped);
			}
		}
	}

	private void EnsureCuffs()
	{
		if (_cuffs >= 0)
		{
			return;
		}
		_cuffs = Cfg.StartingCuffs;
		try
		{
			string dir = ((!string.IsNullOrWhiteSpace(Cfg.CuffSaveDir)) ? Cfg.CuffSaveDir.Trim() : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Hostage"));
			Directory.CreateDirectory(dir);
			_cuffFile = Path.Combine(dir, "cuffs.txt");
			if (File.Exists(_cuffFile) && int.TryParse(File.ReadAllText(_cuffFile).Trim(), out var i) && i >= 0)
			{
				_cuffs = Math.Min(99, i);
				Log.Info("CUFFS: " + _cuffs + " pair(s) carried (" + _cuffFile + ")");
			}
			else
			{
				Log.Info("CUFFS: no save yet, starting with " + _cuffs + " pair(s) (" + _cuffFile + ")");
				SaveCuffs();
			}
		}
		catch (Exception ex)
		{
			Log.Error("CUFFS: save file: " + ex.Message + " (count kept in memory only)");
		}
		CuffCountShared = _cuffs;
	}

	private void SaveCuffs()
	{
		CuffCountShared = _cuffs;
		if (_cuffFile == null)
		{
			return;
		}
		try
		{
			string text = _cuffFile + ".tmp";
			File.WriteAllText(text, _cuffs.ToString());
			if (File.Exists(_cuffFile))
			{
				File.Delete(_cuffFile);
			}
			File.Move(text, _cuffFile);
		}
		catch (Exception ex)
		{
			Log.Error("CUFFS: save: " + ex.Message);
		}
	}

	internal void AddCuffs(int n, string why)
	{
		EnsureCuffs();
		_cuffs = Math.Max(0, Math.Min(99, _cuffs + n));
		SaveCuffs();
		Log.Info("CUFFS: " + ((n >= 0) ? "+" : "") + n + " (" + why + ") -> " + _cuffs + " pair(s)");
	}

	internal bool CanCuff(Hostage h)
	{
		if (!Cfg.CuffsEnabled || h == null || h.Finished || h.MetalCuffs || CuffCount <= 0 || !N.Exists(h.Ped) || N.IsDead(h.Ped))
		{
			return false;
		}
		if (h.Grabbed || h.State == HostageState.Hanging || h.State == HostageState.Escaping || N.IsPlayerCarryingOrPickingUp(h.Ped, N.PlayerPed()))
		{
			return false;
		}
		if (h.State != HostageState.Surrendered && h.State != HostageState.Bound)
		{
			return h.State == HostageState.Hogtied;
		}
		return true;
	}

	internal void CuffFresh(int ped, bool downed)
	{
		if (!Cfg.CuffsEnabled || CuffCount <= 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			return;
		}
		if (downed)
		{
			CaptureFromPrompt(ped, tieNow: true);
			if (Find(ped) == null && HoldUpMgr != null && HoldUpMgr.IsSurrendered(ped))
			{
				Log.Info("CUFF: downed capture didn't take ped " + ped + ", taking him as a hands-up man instead");
				TakeSurrendered(ped, tie: true);
			}
		}
		else
		{
			TakeSurrendered(ped, tie: true);
		}
		Hostage h = Find(ped);
		if (h == null)
		{
			Log.Info("CUFF: couldn't take ped " + ped + " (" + (downed ? "downed" : "hands up") + "), no cuffs used");
		}
		else
		{
			CuffHostage(h, downed ? "downed" : "hands up");
		}
	}

	internal void CuffHostage(Hostage h, string how)
	{
		if (!CanCuff(h))
		{
			Log.Info("CUFF: refused for " + (h?.Label ?? "?") + " (state " + (h?.State.ToString() ?? "-") + ", pairs " + CuffCount + ")");
			return;
		}
		int now = Now;
		if (h.State == HostageState.Surrendered)
		{
			Bind(h, now);
			if (h.State != HostageState.Bound)
			{
				Log.Info("CUFF: " + h.Label + " couldn't be tied first, no cuffs used");
				return;
			}
		}
		h.MetalCuffs = true;
		h.CuffsStay = false;
		h.CuffRunner = CuffRunTemper(h);
		MarkMetal(h.Ped, on: true);
		AddCuffs(-1, "cuffed " + h.Label);
		DeleteWristRope(h, "metal cuffs");
		StripLassoObjects(h.Ped, "metal cuffs");
		h.NativeCuffed = true;
		h.CuffReapplyOff = false;
		h.CuffReapplies = 0;
		bool before = SafeIsCuffed(h.Ped);
		if (h.GettingUpUntil == 0 && h.State == HostageState.Bound)
		{
			N.CuffPed(h.Ped);
		}
		N.EnableHandcuffs(h.Ped, on: true);
		if (Cfg.CuffSetInCustodyFlag)
		{
			try
			{
				if (!N.DeadNpc(h.Ped))
				{
					Function.Call(1807067481085428835uL, h.Ped, 62, true);
				}
			}
			catch
			{
			}
		}
		bool after = SafeIsCuffed(h.Ped);
		h.CuffCheckAt = now + 1500;
		h.NextCuffPropTry = now;
		Log.Info("CUFF " + h.Label + " ped=" + h.Ped + " via " + how + " state=" + h.State.ToString() + " gettingUp=" + (h.GettingUpUntil != 0) + " IS_PED_CUFFED before=" + before + " after _CUFF_PED=" + after + " SET_ENABLE_HANDCUFFS=on nativeOnly=" + Cfg.UseNativeCuffOnly + " runner=" + h.CuffRunner + " pairsLeft=" + _cuffs);
		Raise("state", h, "cuffed");
		PersistNotifyShackled(h);
	}

	internal void RestoreMetalCuffs(Hostage h)
	{
		if (h != null && !h.MetalCuffs && N.Exists(h.Ped) && !N.IsDead(h.Ped))
		{
			h.MetalCuffs = true;
			h.CuffsStay = false;
			h.CuffRunner = false;
			MarkMetal(h.Ped, on: true);
			DeleteWristRope(h, "restore metal cuffs");
			StripLassoObjects(h.Ped, "restore metal cuffs");
			h.NativeCuffed = true;
			h.CuffReapplyOff = false;
			h.CuffReapplies = 0;
			N.CuffPed(h.Ped);
			N.EnableHandcuffs(h.Ped, on: true);
			h.CuffCheckAt = Now + 1500;
			h.NextCuffPropTry = Now;
			Log.Info("CUFF " + h.Label + " ped=" + h.Ped + " restored metal cuffs (no pair consumed)");
		}
	}

	internal void UncuffHostage(Hostage h)
	{
		if (h != null && h.MetalCuffs)
		{
			RemoveMetalCuffs(h, returnPair: true, "uncuffed");
			if (h.State == HostageState.Bound && N.Exists(h.Ped) && !N.IsDead(h.Ped))
			{
				N.CuffPed(h.Ped);
				N.EnableHandcuffs(h.Ped, on: true);
				h.NativeCuffed = true;
			}
			Raise("state", h, "uncuffed");
			PersistNotifyTied(h);
		}
	}

	private void RemoveMetalCuffs(Hostage h, bool returnPair, string why)
	{
		if (h == null || !h.MetalCuffs)
		{
			return;
		}
		h.MetalCuffs = false;
		MarkMetal(h.Ped, on: false);
		DeleteCuffProp(h.CuffProp);
		h.CuffProp = 0;
		h.CuffPropBone = -1;
		try
		{
			if (N.Exists(h.Ped) && !N.IsDead(h.Ped))
			{
				if (h.CuffRunner)
				{
					Function.Call(4841514138165184074uL, h.Ped, 3f);
				}
				if (Cfg.CuffSetInCustodyFlag && !N.DeadNpc(h.Ped))
				{
					Function.Call(1807067481085428835uL, h.Ped, 62, false);
				}
			}
		}
		catch
		{
		}
		if (returnPair && !h.CuffsStay)
		{
			AddCuffs(1, why + " " + h.Label);
		}
		else
		{
			Log.Info("CUFF: " + h.Label + " cuffs off (" + why + "), pair " + (h.CuffsStay ? "stays with him / lost" : "not returned"));
		}
		h.CuffsStay = false;
	}

	private static bool SafeIsCuffed(int ped)
	{
		try
		{
			return N.IsCuffed(ped);
		}
		catch
		{
			return false;
		}
	}

	private bool CuffRunTemper(Hostage h)
	{
		if (!Cfg.CuffedCanRun || string.IsNullOrWhiteSpace(Cfg.CuffRunTempers))
		{
			return false;
		}
		try
		{
			string t = NemesisBridge.Lookup(h.Ped, N.PlayerPed(), Now, Cfg)?.Temper;
			if (string.IsNullOrEmpty(t))
			{
				return false;
			}
			string[] array = Cfg.CuffRunTempers.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (string.Equals(array[i].Trim(), t, StringComparison.OrdinalIgnoreCase))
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

	private bool CuffedEscapeAllowed(Hostage h)
	{
		if (Cfg.CuffedCanRun)
		{
			return h.CuffRunner;
		}
		return false;
	}

	private void OnCuffedRun(Hostage h)
	{
		try
		{
			Function.Call(4841514138165184074uL, h.Ped, Cfg.CuffRunMoveRatio);
		}
		catch
		{
		}
		Log.Info("CUFF: " + h.Label + " runs for it still cuffed (temper runner), move ratio " + Cfg.CuffRunMoveRatio.ToString("0.0") + ", IS_PED_CUFFED=" + SafeIsCuffed(h.Ped));
	}

	private void OnCuffedRecaptured(Hostage h)
	{
		try
		{
			Function.Call(4841514138165184074uL, h.Ped, 3f);
		}
		catch
		{
		}
	}

	private void TickCuffs(Hostage h, int now)
	{
		if (!h.MetalCuffs)
		{
			return;
		}
		if (h.CuffCheckAt != 0 && now >= h.CuffCheckAt)
		{
			h.CuffCheckAt = 0;
			bool attached = h.CuffProp != 0 && N.Exists(h.CuffProp) && SafeAttached(h.CuffProp, h.Ped);
			Log.Info("CUFF check " + h.Label + ": IS_PED_CUFFED=" + SafeIsCuffed(h.Ped) + " prop=" + h.CuffProp + " (" + (_cuffModelName ?? "-") + ") bone=" + Cfg.CuffBone + " idx=" + h.CuffPropBone + " attached=" + attached + " mode=" + Cfg.CuffAttachMode + " state=" + h.State.ToString() + " order=" + h.Order);
		}
		if (Cfg.UseNativeCuffOnly)
		{
			return;
		}
		if (h.CuffProp != 0)
		{
			if (!N.Exists(h.CuffProp))
			{
				h.CuffProp = 0;
				h.NextCuffPropTry = now + 1000;
			}
			else if (Cfg.CuffAttachMode == "between")
			{
				PositionCuffsBetween(h, h.CuffProp);
			}
			else if (!SafeAttached(h.CuffProp, h.Ped))
			{
				AttachCuffs(h, h.CuffProp, "re-attach");
			}
		}
		else if (now >= h.NextCuffPropTry && !_cuffModelBad)
		{
			SpawnCuffProp(h, now);
		}
	}

	private static bool SafeAttached(int prop, int ped)
	{
		try
		{
			return Function.Call<bool>(1534104948450985278uL, new InputArgument[2] { prop, ped });
		}
		catch
		{
			return true;
		}
	}

	private bool CuffModelReady(int now, Hostage h)
	{
		if (!_cuffModelChecked)
		{
			_cuffModelChecked = true;
			string[] array = new string[2] { Cfg.CuffPropModel, Cfg.CuffPropFallback };
			foreach (string name in array)
			{
				if (!string.IsNullOrWhiteSpace(name))
				{
					uint i = N.Hash(name.Trim());
					if (N.ModelExists(i))
					{
						_cuffModel = i;
						_cuffModelName = name.Trim();
						break;
					}
					Log.Error("CUFF prop '" + name + "' isn't in the game files (IS_MODEL_IN_CDIMAGE/IS_MODEL_VALID)");
				}
			}
			if (_cuffModel == 0)
			{
				_cuffModelBad = true;
				Log.Error("CUFF: no cuffs model found, cuffs work without the prop (native only)");
				return false;
			}
			Log.Info("CUFF prop model: " + _cuffModelName + " (0x" + _cuffModel.ToString("X8") + ")");
		}
		if (N.ModelLoaded(_cuffModel))
		{
			h.CuffPropLoadDeadline = 0;
			return true;
		}
		if (h.CuffPropLoadDeadline == 0)
		{
			h.CuffPropLoadDeadline = now + 4000;
		}
		N.RequestModel(_cuffModel);
		if (now > h.CuffPropLoadDeadline)
		{
			Log.Error("CUFF prop model didn't load in 4 s, retrying in 20 s");
			h.CuffPropLoadDeadline = 0;
			h.NextCuffPropTry = now + 20000;
		}
		return false;
	}

	private void SpawnCuffProp(Hostage h, int now)
	{
		try
		{
			if (!CuffModelReady(now, h))
			{
				return;
			}
			Vector3 p = N.Coords(h.Ped);
			int obj = N.CreateObject(_cuffModel, new Vector3(p.X, p.Y, p.Z + 0.5f), dynamic: false);
			try
			{
				Function.Call(5393464045162287002uL, _cuffModel);
			}
			catch
			{
			}
			if (obj == 0)
			{
				Log.Error("CUFF: CREATE_OBJECT returned 0, retrying in 10 s");
				h.NextCuffPropTry = now + 10000;
				return;
			}
			N.SetMission(obj);
			N.Collision(obj, on: false);
			h.CuffProp = obj;
			if (Cfg.CuffAttachMode == "between")
			{
				PositionCuffsBetween(h, obj);
				Log.Info("CUFF prop " + obj + " (" + _cuffModelName + ") on " + h.Label + ", mode between hands");
			}
			else
			{
				AttachCuffs(h, obj, "spawn");
			}
		}
		catch (Exception ex)
		{
			Log.Error("CUFF prop: " + ex.Message);
			h.NextCuffPropTry = now + 20000;
		}
	}

	private void AttachCuffs(Hostage h, int obj, string why)
	{
		int idx = N.BoneIndexByName(h.Ped, string.IsNullOrWhiteSpace(Cfg.CuffBone) ? "SKEL_R_Hand" : Cfg.CuffBone.Trim());
		if (idx < 0)
		{
			idx = N.BoneIndex(h.Ped, 22798);
		}
		h.CuffPropBone = idx;
		if (idx < 0)
		{
			LogRl("cuff-bone", 30000, "CUFF: bone '" + Cfg.CuffBone + "' not found on " + h.Label + ", using between-hands placement");
			PositionCuffsBetween(h, obj);
			return;
		}
		N.AttachPropToBone(obj, h.Ped, idx, new Vector3(Cfg.CuffX, Cfg.CuffY, Cfg.CuffZ), new Vector3(Cfg.CuffRotX, Cfg.CuffRotY, Cfg.CuffRotZ));
		Log.Info("CUFF prop " + obj + " (" + _cuffModelName + ") " + why + " on " + h.Label + " bone " + Cfg.CuffBone + " idx " + idx + " off(" + Cfg.CuffX + "," + Cfg.CuffY + "," + Cfg.CuffZ + ") rot(" + Cfg.CuffRotX + "," + Cfg.CuffRotY + "," + Cfg.CuffRotZ + ") attached=" + SafeAttached(obj, h.Ped));
	}

	private static int WristBone(int ped, bool left)
	{
		int i = -1;
		try
		{
			i = N.BoneIndexByName(ped, left ? "MH_L_Wrist" : "MH_R_Wrist");
		}
		catch
		{
		}
		if (i < 0)
		{
			try
			{
				i = N.BoneIndex(ped, left ? 49600 : 29881);
			}
			catch
			{
			}
		}
		if (i < 0)
		{
			try
			{
				i = N.BoneIndexByName(ped, left ? "SKEL_L_Hand" : "SKEL_R_Hand");
			}
			catch
			{
			}
		}
		return i;
	}

	private void PositionCuffsBetween(Hostage h, int obj)
	{
		int i = WristBone(h.Ped, left: true);
		int r = WristBone(h.Ped, left: false);
		if (i >= 0 && r >= 0)
		{
			Vector3 a = N.WorldBonePosition(h.Ped, i);
			Vector3 b = N.WorldBonePosition(h.Ped, r);
			float num = N.Heading(h.Ped) * (float)Math.PI / 180f;
			float rx = (float)Math.Cos(num);
			float ry = (float)Math.Sin(num);
			float fx = 0f - (float)Math.Sin(num);
			float fy = (float)Math.Cos(num);
			Vector3 mid = new Vector3((a.X + b.X) * 0.5f + rx * Cfg.CuffX + fx * Cfg.CuffY, (a.Y + b.Y) * 0.5f + ry * Cfg.CuffX + fy * Cfg.CuffY, (a.Z + b.Z) * 0.5f + Cfg.CuffZ);
			N.MoveProp(obj, mid);
			float wx = b.X - a.X;
			float wy = b.Y - a.Y;
			float num2 = b.Z - a.Z;
			float horiz = (float)Math.Sqrt(wx * wx + wy * wy);
			float yaw = ((horiz > 0.005f) ? ((float)(Math.Atan2(0f - wx, wy) * 180.0 / Math.PI)) : (N.Heading(h.Ped) + 90f));
			float pitch = (float)(Math.Atan2(num2, Math.Max(horiz, 0.001f)) * 180.0 / Math.PI);
			N.RotateProp(obj, pitch + Cfg.CuffRotX, Cfg.CuffRotY, yaw + Cfg.CuffRotZ);
		}
	}

	private void CuffFrame(int now)
	{
		if (Cfg.UseNativeCuffOnly)
		{
			return;
		}
		if (Cfg.TieRopeProp && !Cfg.RopeProp)
		{
			foreach (Hostage h2 in List)
			{
				if (h2.Finished || h2.MetalCuffs || h2.WristRope == 0)
				{
					continue;
				}
				try
				{
					if (N.Exists(h2.WristRope) && N.Exists(h2.Ped))
					{
						if (SafeAttached(h2.WristRope, h2.Ped))
						{
							N.Detach(h2.WristRope);
						}
						PositionRopeBetween(h2, h2.WristRope);
					}
				}
				catch
				{
				}
			}
		}
		if (Cfg.CuffAttachMode != "between")
		{
			return;
		}
		foreach (Hostage h in List)
		{
			if (h.Finished || !h.MetalCuffs || h.CuffProp == 0)
			{
				continue;
			}
			try
			{
				if (N.Exists(h.CuffProp) && N.Exists(h.Ped))
				{
					if (SafeAttached(h.CuffProp, h.Ped))
					{
						N.Detach(h.CuffProp);
					}
					PositionCuffsBetween(h, h.CuffProp);
				}
			}
			catch
			{
			}
		}
	}

	internal bool CuffTuneKey(KeyEventArgs e)
	{
		Keys i = e.KeyCode;
		if (e.Control && e.Shift && i == Keys.F11)
		{
			_tuneOn = !_tuneOn;
			Log.Info("CUFF TUNE " + (_tuneOn ? "ON" : "OFF") + ": " + TuneState());
			return true;
		}
		if (!_tuneOn)
		{
			return false;
		}
		float st = _tuneStep * (_tuneRot ? 500f : 1f);
		bool moved = true;
		switch (i)
		{
		case Keys.NumPad4:
			if (_tuneRot)
			{
				Cfg.CuffRotX -= st;
			}
			else
			{
				Cfg.CuffX -= st;
			}
			break;
		case Keys.NumPad6:
			if (_tuneRot)
			{
				Cfg.CuffRotX += st;
			}
			else
			{
				Cfg.CuffX += st;
			}
			break;
		case Keys.NumPad2:
			if (_tuneRot)
			{
				Cfg.CuffRotY -= st;
			}
			else
			{
				Cfg.CuffY -= st;
			}
			break;
		case Keys.NumPad8:
			if (_tuneRot)
			{
				Cfg.CuffRotY += st;
			}
			else
			{
				Cfg.CuffY += st;
			}
			break;
		case Keys.NumPad3:
			if (_tuneRot)
			{
				Cfg.CuffRotZ -= st;
			}
			else
			{
				Cfg.CuffZ -= st;
			}
			break;
		case Keys.NumPad9:
			if (_tuneRot)
			{
				Cfg.CuffRotZ += st;
			}
			else
			{
				Cfg.CuffZ += st;
			}
			break;
		case Keys.NumPad5:
			_tuneRot = !_tuneRot;
			break;
		case Keys.NumPad7:
			_tuneStep = Math.Min(0.1f, _tuneStep * 2f);
			break;
		case Keys.NumPad1:
			_tuneStep = Math.Max(0.0025f, _tuneStep / 2f);
			break;
		case Keys.NumPad0:
			Cfg.CuffAttachMode = ((Cfg.CuffAttachMode == "between") ? "attach" : "between");
			break;
		case Keys.Decimal:
			_tuneBone = (_tuneBone + 1) % TuneBones.Length;
			Cfg.CuffBone = TuneBones[_tuneBone];
			break;
		case Keys.Divide:
			Cfg.UseNativeCuffOnly = !Cfg.UseNativeCuffOnly;
			break;
		case Keys.Multiply:
			NextTuneModel();
			break;
		case Keys.Return:
			SaveCuffTune();
			moved = false;
			break;
		default:
			return false;
		}
		if (moved)
		{
			ReapplyCuffProps();
			Log.Dbg("CUFF TUNE " + TuneState());
		}
		return true;
	}

	private void NextTuneModel()
	{
		for (int i = 0; i < TuneModels.Length; i++)
		{
			_tuneModel = (_tuneModel + 1) % TuneModels.Length;
			if (N.ModelExists(N.Hash(TuneModels[_tuneModel])))
			{
				Cfg.CuffPropModel = TuneModels[_tuneModel];
				_cuffModelChecked = false;
				_cuffModel = 0u;
				_cuffModelBad = false;
				foreach (Hostage h in List)
				{
					if (h.CuffProp != 0)
					{
						DeleteCuffProp(h.CuffProp);
						h.CuffProp = 0;
						h.NextCuffPropTry = 0;
					}
				}
				Log.Info("CUFF TUNE model -> " + Cfg.CuffPropModel);
				break;
			}
			Log.Info("CUFF TUNE model " + TuneModels[_tuneModel] + " isn't in the game files, skipped");
		}
	}

	private void ReapplyCuffProps()
	{
		foreach (Hostage h in List)
		{
			if (h.Finished || h.CuffProp == 0 || !N.Exists(h.CuffProp))
			{
				continue;
			}
			if (Cfg.UseNativeCuffOnly)
			{
				DeleteCuffProp(h.CuffProp);
				h.CuffProp = 0;
			}
			else if (Cfg.CuffAttachMode == "between")
			{
				try
				{
					N.Detach(h.CuffProp);
				}
				catch
				{
				}
				PositionCuffsBetween(h, h.CuffProp);
			}
			else
			{
				AttachCuffs(h, h.CuffProp, "tune");
			}
		}
	}

	private string TuneState()
	{
		return "mode=" + Cfg.CuffAttachMode + " bone=" + Cfg.CuffBone + " model=" + Cfg.CuffPropModel + " propOff=" + Cfg.UseNativeCuffOnly + " off(" + Cfg.CuffX.ToString("0.000") + "," + Cfg.CuffY.ToString("0.000") + "," + Cfg.CuffZ.ToString("0.000") + ") rot(" + Cfg.CuffRotX.ToString("0") + "," + Cfg.CuffRotY.ToString("0") + "," + Cfg.CuffRotZ.ToString("0") + ")";
	}

	private void CuffTuneDraw()
	{
		if (!_tuneOn)
		{
			return;
		}
		string[] lines = new string[4]
		{
			"CUFF TUNE (Ctrl+Shift+F11 off)  editing " + (_tuneRot ? ("ROTATION, step " + (_tuneStep * 500f).ToString("0.#") + " deg") : ("OFFSET, step " + _tuneStep.ToString("0.000") + " m")),
			TuneState(),
			"Num4/6 X  Num2/8 Y  Num3/9 Z  Num5 offset/rotation  Num7/1 step x2 / /2",
			"Num0 between/attach  Num. bone  Num* model  Num/ prop on/off  Enter save to Hostage.ini"
		};
		if (_tuneText == null)
		{
			_tuneText = new TextElement[lines.Length];
			for (int j = 0; j < lines.Length; j++)
			{
				_tuneText[j] = new TextElement("", new PointF(40f, 40f + 28f * (float)j), 0.34f, Color.Yellow, Alignment.Left, shadow: true, outline: true);
			}
		}
		for (int i = 0; i < lines.Length; i++)
		{
			_tuneText[i].Caption = lines[i];
			Gfx.Begin();
			_tuneText[i].Draw();
		}
	}

	private void SaveCuffTune()
	{
		try
		{
			CultureInfo ci = CultureInfo.InvariantCulture;
			Dictionary<string, string> vals = new Dictionary<string, string>
			{
				{ "AttachMode", Cfg.CuffAttachMode },
				{ "Bone", Cfg.CuffBone },
				{ "PropModel", Cfg.CuffPropModel },
				{
					"UseNativeCuffOnly",
					Cfg.UseNativeCuffOnly ? "true" : "false"
				},
				{
					"OffsetX",
					Cfg.CuffX.ToString("0.###", ci)
				},
				{
					"OffsetY",
					Cfg.CuffY.ToString("0.###", ci)
				},
				{
					"OffsetZ",
					Cfg.CuffZ.ToString("0.###", ci)
				},
				{
					"RotX",
					Cfg.CuffRotX.ToString("0.#", ci)
				},
				{
					"RotY",
					Cfg.CuffRotY.ToString("0.#", ci)
				},
				{
					"RotZ",
					Cfg.CuffRotZ.ToString("0.#", ci)
				}
			};
			Encoding enc = Encoding.GetEncoding(28591);
			string path = Cfg.Path;
			File.Copy(path, path + ".bak-cufftune", overwrite: true);
			List<string> lines = new List<string>(File.ReadAllLines(path, enc));
			int sec = lines.FindIndex((string x) => x.Trim().Equals("[Cuffs]", StringComparison.OrdinalIgnoreCase));
			if (sec < 0)
			{
				lines.Add("");
				lines.Add("[Cuffs]");
				sec = lines.Count - 1;
			}
			int end = lines.FindIndex(sec + 1, (string x) => x.TrimStart().StartsWith("["));
			if (end < 0)
			{
				end = lines.Count;
			}
			HashSet<string> done = new HashSet<string>();
			for (int i = sec + 1; i < end; i++)
			{
				string t = lines[i].TrimStart();
				if (t.StartsWith(";"))
				{
					continue;
				}
				int eq = t.IndexOf('=');
				if (eq > 0)
				{
					string key = t.Substring(0, eq).Trim();
					if (vals.TryGetValue(key, out var v))
					{
						lines[i] = key + " = " + v;
						done.Add(key);
					}
				}
			}
			int ins = end;
			foreach (KeyValuePair<string, string> kv in vals)
			{
				if (!done.Contains(kv.Key))
				{
					lines.Insert(ins++, kv.Key + " = " + kv.Value);
				}
			}
			File.WriteAllLines(path, lines, enc);
			Log.Info("CUFF TUNE saved to " + path + " [Cuffs]: " + TuneState() + " (old ini copied to .bak-cufftune)");
			try
			{
				RDR2.UI.Screen.DisplaySubtitle("Cuffs saved to Hostage.ini");
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Log.Error("CUFF TUNE save: " + ex.Message);
		}
	}

	private static void DeleteCuffProp(int obj)
	{
		if (obj == 0)
		{
			return;
		}
		try
		{
			if (N.Exists(obj))
			{
				N.Visible(obj, on: false);
				N.Detach(obj);
				N.SetMission(obj);
				N.DeleteObject(obj);
				if (N.Exists(obj))
				{
					N.DeleteEntity(obj);
				}
			}
		}
		catch
		{
		}
	}

	private void OnCuffedDied(Hostage h)
	{
		if (h.MetalCuffs)
		{
			int prop = h.CuffProp;
			h.MetalCuffs = false;
			h.CuffProp = 0;
			MarkMetal(h.Ped, on: false);
			if (Cfg.CuffsFromBodies && !h.CuffsStay)
			{
				_cuffedBodies[h.Ped] = prop;
				Log.Info("CUFF: " + h.Label + " died in cuffs; take them back off the body (prop " + prop + " stays on him)");
			}
			else
			{
				DeleteCuffProp(prop);
				Log.Info("CUFF: " + h.Label + " died in cuffs; pair lost");
			}
			h.CuffsStay = false;
		}
	}

	private void CuffBodiesTick(int now)
	{
		if (now < _nextBodyPurge)
		{
			return;
		}
		_nextBodyPurge = now + 2000;
		if (_cuffedBodies.Count > 0)
		{
			List<int> gone = null;
			foreach (KeyValuePair<int, int> kv in _cuffedBodies)
			{
				if (!N.Exists(kv.Key))
				{
					(gone ?? (gone = new List<int>())).Add(kv.Key);
				}
			}
			if (gone != null)
			{
				foreach (int ped in gone)
				{
					DeleteCuffProp(_cuffedBodies[ped]);
					_cuffedBodies.Remove(ped);
					Log.Info("CUFF: body " + ped + " despawned with a pair still on it (lost)");
				}
			}
		}
		if (_lawChecked.Count > 400)
		{
			_lawChecked.RemoveWhere((int p) => !N.Exists(p));
			_lawWithCuffs.RemoveWhere((int p) => !N.Exists(p));
		}
	}

	internal bool BodyHasCuffs(int ped)
	{
		return _cuffedBodies.ContainsKey(ped);
	}

	internal bool IsLawmanPublic06154(int ped)
	{
		return IsLawman(ped);
	}

	private bool IsLawman(int ped)
	{
		if (_lawRel == null)
		{
			_lawRel = new HashSet<uint>();
			string[] array = (Cfg.LawRelGroups ?? "").Split(',');
			foreach (string s2 in array)
			{
				if (s2.Trim().Length > 0)
				{
					_lawRel.Add(N.Hash(s2.Trim()));
				}
			}
			_lawModels = new HashSet<uint>();
			array = (Cfg.LawModels ?? "").Split(',');
			foreach (string s in array)
			{
				if (s.Trim().Length > 0)
				{
					_lawModels.Add(N.Hash(s.Trim()));
				}
			}
		}
		try
		{
			return _lawRel.Contains(N.RelGroup(ped)) || _lawModels.Contains(N.Model(ped));
		}
		catch
		{
			return false;
		}
	}

	internal int FindCuffLoot(Vector3 ppos, out bool law)
	{
		law = false;
		if (!Cfg.CuffsEnabled)
		{
			return 0;
		}
		int best = 0;
		float bestD = Cfg.CuffLootRadius;
		if (Cfg.CuffsFromBodies)
		{
			foreach (int ped in _cuffedBodies.Keys)
			{
				if (N.Exists(ped))
				{
					float d2 = DistTo(ped, ppos);
					if (d2 <= bestD)
					{
						bestD = d2;
						best = ped;
					}
				}
			}
		}
		if (Cfg.LootCuffsFromLaw)
		{
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped p in allPeds)
			{
				if (p == null)
				{
					continue;
				}
				int h = p.Handle;
				if (h == 0 || _cuffedBodies.ContainsKey(h) || !N.IsDead(h) || !N.IsHuman(h))
				{
					continue;
				}
				float d = DistTo(h, ppos);
				if (d > bestD)
				{
					continue;
				}
				if (!_lawChecked.Contains(h))
				{
					_lawChecked.Add(h);
					if (IsLawman(h) && _rngCuffs.Next(100) < Cfg.LawCuffChancePercent)
					{
						_lawWithCuffs.Add(h);
						Log.Info("CUFF: dead lawman " + h + " carries a pair");
					}
				}
				if (_lawWithCuffs.Contains(h))
				{
					bestD = d;
					best = h;
					law = true;
				}
			}
		}
		return best;
	}

	internal void TakeCuffsFrom(int ped)
	{
		if (_cuffedBodies.TryGetValue(ped, out var prop))
		{
			_cuffedBodies.Remove(ped);
			DeleteCuffProp(prop);
			try
			{
				if (N.Exists(ped))
				{
					N.EnableHandcuffs(ped, on: false);
					N.UncuffPed(ped);
				}
			}
			catch
			{
			}
			AddCuffs(1, "took them off a body");
		}
		else if (_lawWithCuffs.Remove(ped))
		{
			AddCuffs(1, "dead lawman " + ped);
		}
	}

	private void CuffsShutdown()
	{
		foreach (int value in _cuffedBodies.Values)
		{
			DeleteCuffProp(value);
		}
		_cuffedBodies.Clear();
		lock (MetalLock)
		{
			MetalPeds.Clear();
		}
	}

	internal void ApiKeepCuffs(int ped)
	{
		Hostage h = Find(ped);
		if (h != null && h.MetalCuffs)
		{
			h.CuffsStay = true;
			Log.Info("CUFF: " + h.Label + " keeps his cuffs (taken by another mod, e.g. Outfit cellar)");
		}
	}

	private void EscortLetGoTick(int player, int now)
	{
		if (player == 0)
		{
			return;
		}
		Hostage g = null;
		foreach (Hostage h in List)
		{
			if (!h.Finished && h.Grabbed)
			{
				g = h;
				break;
			}
		}
		if (g != null && EscortLetGoCore.Enabled)
		{
			bool press = false;
			try
			{
				uint e = ((_eGrapple != 0) ? _eGrapple : (_eGrapple = PromptControls.Joaat("INPUT_MELEE_GRAPPLE")));
				press = N.ControlJustPressed(e) || N.DisabledJustPressed(e);
			}
			catch
			{
			}
			if (EscortLetGoCore.ShouldRelease(enabled: true, g.Grabbed, g.GrabMode, press, now, g.GrabAt, EscortLetGoCore.MinHoldMs))
			{
				Log.Info(EscortLetGoCore.Log(g.Label, now - g.GrabAt, simulated: false));
				_eGrabFor = null;
				_eLeadDone = true;
				ReleaseGrab(g, "E pressed again");
				return;
			}
		}
		EscortLetGoTest(player, now, g);
	}

	private void EscortLetGoTest(int player, int now, Hostage grabbed)
	{
		if (!EscortLetGoCore.TestKick && _lgTestFor == null)
		{
			return;
		}
		try
		{
			if (_lgTestFor == null)
			{
				if (grabbed != null || HoldUpMgr == null)
				{
					return;
				}
				int ped = HoldUpMgr.NearestSurrendered(N.Coords(player), 8f);
				if (ped == 0)
				{
					_lgTestSince = 0;
				}
				else if (_lgTestSince == 0)
				{
					_lgTestSince = now;
				}
				else if (now - _lgTestSince >= 1500)
				{
					GrabHandsUp(ped);
					Hostage h = Find(ped);
					if (h == null || !h.Grabbed)
					{
						Log.Info("[LETGO-TEST] could not grab ped " + ped + " (hands-up man) - press Enter again and keep aiming at him");
						_lgTestSince = 0;
						return;
					}
					_lgTestFor = h;
					_lgTestAt = now + 3000;
					_lgTestJudgeAt = 0;
					Log.Info("[LETGO-TEST] grabbed ped=" + ped + " (" + h.Label + "); a simulated E press follows in " + 3 + " s (" + (EscortLetGoCore.Enabled ? "EscortLetGo on" : "EscortLetGo OFF - expect FAIL") + ")");
				}
				return;
			}
			Hostage t = _lgTestFor;
			if (_lgTestJudgeAt == 0)
			{
				if (now >= _lgTestAt)
				{
					if (EscortLetGoCore.ShouldRelease(EscortLetGoCore.Enabled, t.Grabbed, t.GrabMode, freshPress: true, now, t.GrabAt, EscortLetGoCore.MinHoldMs))
					{
						Log.Info(EscortLetGoCore.Log(t.Label, now - t.GrabAt, simulated: true));
						ReleaseGrab(t, "E pressed again (test)");
					}
					_lgTestJudgeAt = now + 1500;
				}
			}
			else if (now >= _lgTestJudgeAt)
			{
				bool pass = EscortLetGoCore.TestPass(t.Grabbed);
				Log.Info("[LETGO-TEST] " + (pass ? "PASS" : "FAIL") + " " + t.Label + " is " + (t.Grabbed ? "STILL grabbed" : "released") + " " + 1.5.ToString("0.0", CultureInfo.InvariantCulture) + " s after the E press");
				if (t.Grabbed)
				{
					ReleaseGrab(t, "letgo test cleanup");
				}
				_lgTestFor = null;
				_lgTestSince = 0;
				EscortLetGoCore.TestKick = false;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("letgo test: " + ex.Message);
			_lgTestFor = null;
		}
	}

	private float EscortRunCap(Hostage h)
	{
		float cap = EscortRunCore.Cap(EscortRunCore.Enabled, LeadFollowCore.SpeedRow, LeadFollowCore.Mode, h != null && h.Order == HostageOrder.Follow);
		if (EscortRunCore.Lifted(cap) && h != null)
		{
			try
			{
				LogRl("escortrun-" + h.Ped, 15000, EscortRunCore.Log(h.Label, cap));
			}
			catch
			{
			}
		}
		return cap;
	}

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private void EscortSpeedInstallHook()
	{
		if (_esHookInstalled)
		{
			return;
		}
		_esHookInstalled = true;
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.EscortSpeedHook", new Func<string, string>(EscortSpeedHook));
		}
		catch
		{
		}
		try
		{
			Log.Info(EscortSpeedCore.Status() + " (TESTBENCH-HOOK HostageMod.v1.EscortSpeedHook: start / status / judge / selftest)");
		}
		catch
		{
		}
	}

	private string EscortSpeedMen(int pl)
	{
		string s = "";
		Vector3 p = Vector3.Zero;
		try
		{
			p = N.Coords(pl);
		}
		catch
		{
		}
		foreach (Hostage h in List)
		{
			if (h != null && !h.Finished && h.Ped != 0 && h.State == HostageState.Bound && N.Exists(h.Ped))
			{
				float d = -1f;
				float sp = -1f;
				try
				{
					d = DistTo(h.Ped, p);
				}
				catch
				{
				}
				try
				{
					sp = N.Speed(h.Ped);
				}
				catch
				{
				}
				float cap = EscortRunCore.Cap(EscortRunCore.Enabled, LeadFollowCore.SpeedRow, LeadFollowCore.Mode, h.Order == HostageOrder.Follow);
				s = s + " | " + h.Label + " ped=" + h.Ped + " order=" + h.Order.ToString() + " dist=" + F1(d) + " m speed=" + F1(sp) + " m/s cap=" + F1(cap);
			}
		}
		if (s.Length != 0)
		{
			return s;
		}
		return " | no tied man tracked";
	}

	internal string EscortSpeedHook(string cmd)
	{
		string c = (cmd ?? "").Trim().ToLowerInvariant();
		int pl = 0;
		try
		{
			pl = N.PlayerPed();
		}
		catch
		{
		}
		string r;
		switch (c)
		{
		case "selftest":
		{
			bool ok = LeadFollowCore.ParseName("walk") == 0 && LeadFollowCore.ParseName(" RUN ") == 2 && LeadFollowCore.ParseName("sprint") == 3 && LeadFollowCore.ParseName("x") == -1 && EscortRunCore.Cap(enabled: true, speedRow: true, 2, onFollow: true) == 2f && EscortRunCore.Cap(enabled: true, speedRow: true, 3, onFollow: true) == 3f && EscortRunCore.Cap(enabled: true, speedRow: true, 0, onFollow: true) == 1f && LeadFollowCore.Next(2) == 0;
			r = "[ESCORTSPEED-TEST] " + (ok ? "PASS" : "FAIL") + " ini names / cap lift on run+sprint / walk cap 1.0 / panel cycle (no ped touched)";
			break;
		}
		case "start":
			_esStarted = pl != 0;
			try
			{
				_esStart = N.Coords(pl);
			}
			catch
			{
				_esStarted = false;
			}
			_esStartAt = Now;
			r = "[ESCORTSPEED-TEST] START " + EscortSpeedCore.Status() + EscortSpeedMen(pl) + " - now run about " + F1(40f) + " m away with him following, then judge";
			break;
		case "judge":
		{
			if (!_esStarted)
			{
				r = "[ESCORTSPEED-TEST] INFO judge before start - nothing measured";
				break;
			}
			float walked = 0f;
			try
			{
				walked = DistTo(pl, _esStart);
			}
			catch
			{
			}
			float best = -1f;
			bool anyFollow = false;
			Vector3 p = Vector3.Zero;
			try
			{
				p = N.Coords(pl);
			}
			catch
			{
			}
			foreach (Hostage h in List)
			{
				if (h != null && !h.Finished && h.Ped != 0 && h.State == HostageState.Bound && h.Order == HostageOrder.Follow && N.Exists(h.Ped))
				{
					anyFollow = true;
					float d = DistTo(h.Ped, p);
					if (best < 0f || d < best)
					{
						best = d;
					}
				}
			}
			string verdict = EscortSpeedCore.Judge(walked, anyFollow, best, Cfg.FollowDistance);
			r = "[ESCORTSPEED-TEST] " + verdict + " you walked " + F1(walked) + " m from start in " + (Now - _esStartAt) / 1000 + " s; nearest tied man on Follow " + (anyFollow ? (F1(best) + " m") : "none") + "; " + EscortSpeedCore.Status() + EscortSpeedMen(pl);
			break;
		}
		default:
			r = "[ESCORTSPEED-TEST] STATUS " + EscortSpeedCore.Status() + EscortSpeedMen(pl) + " (read-only)";
			break;
		}
		try
		{
			Log.Info(r);
		}
		catch
		{
		}
		return r;
	}

	private void PinTick(int now)
	{
		if (!Cfg.PinEnabled)
		{
			return;
		}
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		bool grappling = false;
		int target = 0;
		try
		{
			grappling = N.IsGrappling(pl);
		}
		catch
		{
		}
		if (grappling)
		{
			try
			{
				target = N.MeleeTarget(pl);
			}
			catch
			{
			}
			if (target == 0 || target == pl || !N.Exists(target) || N.IsDead(target) || !N.IsHuman(target))
			{
				target = 0;
			}
		}
		if (!grappling && _pinPed != 0 && !_pinTalking && Cfg.PinReleaseWhenDown && PinManDown(_pinPed, out var downWhy))
		{
			Log.Info("pin released ped=" + _pinPed + ": " + downWhy + " - vanilla pick up / hogtie / lasso");
			EndPin("he's down - left to vanilla", now);
			TickPinPersist(now);
			return;
		}
		if (grappling && target != 0 && Cfg.PinReleaseOutCold && PinOutCold(target, out var coldWhy))
		{
			if (_pinPed == target || _pinGrabLockPed == target)
			{
				Log.Info("pin released ped=" + target + " while held: " + coldWhy + " - grab lock off, vanilla carry / hogtie");
				int ko = _pinKoPed;
				EndPin("out cold - left to vanilla", now);
				_pinKoPed = ko;
				_pinColdSince = now;
				_pinColdPed = target;
			}
			if (_pinColdPed != target)
			{
				_pinColdPed = target;
				_pinColdSince = now;
			}
			if (Cfg.PinOutColdDropMs > 0 && now - _pinColdSince >= Cfg.PinOutColdDropMs && !_pinColdDropped)
			{
				_pinColdDropped = true;
				try
				{
					N.ClearTasks(pl);
				}
				catch
				{
				}
				Log.Info("pin: let go of out-cold ped=" + target + " after " + Cfg.PinOutColdDropMs + " ms (no holding a limp body)");
			}
			TickPinPersist(now);
			return;
		}
		if (!grappling || target != _pinColdPed)
		{
			_pinColdDropped = false;
			if (!grappling)
			{
				_pinColdPed = 0;
			}
		}
		if (target == 0 && _pinLocked && _pinPed != 0 && N.Exists(_pinPed) && !N.IsDead(_pinPed))
		{
			target = _pinPed;
		}
		if (target == 0)
		{
			if (_pinPed != 0)
			{
				EndPin("no target", now);
			}
			TickPinPersist(now);
			return;
		}
		TickPinPersist(now);
		Stopwatch sw = (Cfg.PinLogTiming ? Stopwatch.StartNew() : null);
		try
		{
			if (target != _pinPed)
			{
				BeginPinOn(target, now);
			}
			DecayAndPunches(target, pl, now);
			if (grappling && target == _pinPed && !_pinPosturing)
			{
				if (_pinLocked)
				{
					GrabLockOn(target);
				}
				else
				{
					BreakResistOn(target);
				}
			}
			else if (_pinGrabLockPed != 0)
			{
				GrabLockOff("not held");
			}
			if (_pinLocked && !_pinPosturing)
			{
				HoldDown(target, now);
				if (_pinTalking)
				{
					PinTalkTick(target, now);
				}
			}
		}
		catch (Exception ex)
		{
			LogRl("pin-err", 8000, "pin: " + ex.Message);
		}
		if (sw == null)
		{
			return;
		}
		sw.Stop();
		_pinTimeSumTicks += sw.ElapsedTicks;
		_pinTimeN++;
		if (sw.ElapsedTicks > _pinTimeMaxTicks)
		{
			_pinTimeMaxTicks = sw.ElapsedTicks;
		}
		if (now - _pinTimeLogAt > 5000 && _pinTimeN > 0)
		{
			_pinTimeLogAt = now;
			double tickMs = 1000.0 / (double)Stopwatch.Frequency;
			double avg = (double)_pinTimeSumTicks * tickMs / (double)_pinTimeN;
			double max = (double)_pinTimeMaxTicks * tickMs;
			if (max >= (double)Cfg.PinTimingWarnMs || avg >= (double)Cfg.PinTimingWarnMs * 0.5)
			{
				Log.Info("pin timing: avg " + avg.ToString("0.000") + " ms, max " + max.ToString("0.000") + " ms over " + _pinTimeN + " ticks (budget " + Cfg.PinTimingWarnMs.ToString("0.00") + " ms)");
			}
			_pinTimeSumTicks = 0L;
			_pinTimeN = 0;
			_pinTimeMaxTicks = 0L;
		}
	}

	private void BeginPinOn(int ped, int now)
	{
		_pinPed = ped;
		_pinSince = now;
		_pinDaze = 0f;
		_pinPast = 0f;
		_pinLocked = false;
		_pinTalking = false;
		_pinLastPunchAt = 0;
		_pinConcussN = 0;
		_pinAsked = 0;
		_pinPromptsOn = false;
		_pinLastHealth = 0;
		_pinResistLevel = 0;
		CachePinTraits(ped);
		_pinBluntSeqSeen = _pinWSeq;
		_pinThreshold = PinLockThreshold();
		string resume = "";
		if (RestorePin(ped, now))
		{
			resume = " resume daze=" + Pf(_pinDaze, "0.00") + (_pinLocked ? " LOCKED" : "");
		}
		Log.Info("pin: watching ped " + ped + " lock=" + Pf(_pinThreshold, "0.00") + " heavy=" + Pf(PinHeavyThreshold(), "0.00") + " trait=" + _pinTraits + " blood=" + Pf(_pinBlood, "0") + " shock=" + _pinShockClass + " concuss=" + _pinHasConcuss + " wounds=" + _pinWoundsN + resume + (WoundsBridge.Available() ? "" : " (Wounds not found: flat force)"));
	}

	private void CachePinTraits(int ped)
	{
		_pinWounds = WoundsBridge.Query(ped) ?? "";
		_pinBlood = 100f;
		_pinHasConcuss = false;
		_pinShock = false;
		_pinWoundsN = 0;
		_pinDrunk = false;
		_pinTraits = "mid";
		_pinShockClass = 0;
		_pinPosturing = false;
		_pinWAge = int.MaxValue;
		_pinWForce = 0f;
		_pinWKind = "";
		_pinWHead = false;
		_pinWByPlayer = false;
		_pinWSeq = -1;
		string q = _pinWounds;
		if (q.Length > 0)
		{
			string[] array = q.Split(';');
			foreach (string part in array)
			{
				int eq = part.IndexOf('=');
				if (eq <= 0)
				{
					continue;
				}
				string i = part.Substring(0, eq);
				string v = part.Substring(eq + 1);
				switch (i)
				{
				case "blood":
					float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out _pinBlood);
					continue;
				case "wounds":
					if (!string.IsNullOrEmpty(v))
					{
						_pinWoundsN = v.Split('|').Length;
						_pinHasConcuss = v.IndexOf("Concussion", StringComparison.OrdinalIgnoreCase) >= 0;
					}
					continue;
				case "state":
					if (v.IndexOf("shock", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						_pinShock = true;
						continue;
					}
					break;
				}
				if (i == "shock")
				{
					int.TryParse(v, out _pinShockClass);
					_pinShock = _pinShockClass > 0;
				}
				else if (i == "concuss" && v == "1")
				{
					_pinHasConcuss = true;
				}
				else if (i == "posturing" && v == "1")
				{
					_pinPosturing = true;
				}
				else if (i == "lastblunt")
				{
					string[] f = v.Split(',');
					if (f.Length >= 6)
					{
						float.TryParse(f[0], NumberStyles.Float, CultureInfo.InvariantCulture, out _pinWForce);
						_pinWKind = f[1];
						_pinWHead = f[2] == "1";
						int.TryParse(f[3], out _pinWAge);
						_pinWByPlayer = f[4] == "1";
						int.TryParse(f[5], out _pinWSeq);
					}
				}
			}
		}
		try
		{
			string nq = ((AppDomain.CurrentDomain.GetData("NemesisMod.v1.Query") is Func<int, string> fn) ? (fn(ped) ?? "") : "");
			if (nq.IndexOf("brave", StringComparison.OrdinalIgnoreCase) >= 0 || nq.IndexOf("nerve=high", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				_pinTraits = "brave";
			}
			else if (nq.IndexOf("coward", StringComparison.OrdinalIgnoreCase) >= 0 || nq.IndexOf("nerve=low", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				_pinTraits = "coward";
			}
		}
		catch
		{
		}
	}

	private float PinToughness()
	{
		float t = Cfg.DazeToughMid;
		if (_pinTraits == "brave")
		{
			t = Cfg.DazeToughBrave;
		}
		else if (_pinTraits == "coward")
		{
			t = Cfg.DazeToughCoward;
		}
		t += Cfg.DazeToughBlood * (Math.Max(0f, Math.Min(100f, _pinBlood)) / 100f - 0.7f);
		if (t < Cfg.DazeToughMin)
		{
			t = Cfg.DazeToughMin;
		}
		if (t > Cfg.DazeToughMax)
		{
			t = Cfg.DazeToughMax;
		}
		return t;
	}

	private float PinLockThreshold()
	{
		float bas = ((Cfg.DazeLockThreshold > 0f) ? Cfg.DazeLockThreshold : Cfg.DazeThresholdBase);
		return Math.Max(1f, bas * PinToughness());
	}

	private float PinHeavyThreshold()
	{
		return Math.Max(PinLockThreshold(), Cfg.DazeThresholdBase * PinToughness());
	}

	private void DecayAndPunches(int ped, int pl, int now)
	{
		if (_pinLastPunchAt != 0 && now - _pinLastPunchAt > 250 && !_pinLocked)
		{
			Math.Min(0.25f, (float)(now - _pinLastPunchAt) / 1000f);
		}
		bool heldNow = false;
		try
		{
			heldNow = N.IsGrappling(pl) && N.MeleeTarget(pl) == ped;
		}
		catch
		{
		}
		if (!_pinLocked && _pinDaze > 0f && _pinLastPunchAt != 0 && now - _pinLastPunchAt > Cfg.DazeDecayGraceMs && (Cfg.DazeDecayWhileHeld || !heldNow))
		{
			int dtMs = ((_pinLastFrame != 0) ? (now - _pinLastFrame) : 16);
			if (dtMs < 0 || dtMs > 250)
			{
				dtMs = 16;
			}
			_pinDaze = Math.Max(0f, _pinDaze - Cfg.DazeDecayPerSec * ((float)dtMs / 1000f));
		}
		_pinLastFrame = now;
		bool punched = false;
		bool flag = false;
		try
		{
			flag = N.HasBeenDamagedBy(ped, pl);
		}
		catch
		{
		}
		bool num = Cfg.PinUseWoundsForce && WoundsBridge.HasForce();
		bool newWoundsHit = false;
		if (num && (flag || now - _pinLastPunchAt > 120))
		{
			CachePinTraits(ped);
			newWoundsHit = _pinWSeq >= 0 && _pinWSeq != _pinBluntSeqSeen && (_pinWByPlayer || flag) && _pinWAge <= Cfg.PinHitFreshMs;
		}
		bool num2;
		if (!num)
		{
			if (!flag)
			{
				goto IL_018c;
			}
			num2 = !_pinFlagWas;
		}
		else
		{
			num2 = newWoundsHit;
		}
		if (num2)
		{
			punched = true;
		}
		goto IL_018c;
		IL_018c:
		_pinFlagWas = flag;
		if (punched && _pinLastPunchAt != 0 && now - _pinLastPunchAt >= 0 && now - _pinLastPunchAt < Cfg.PinPunchMinGapMs)
		{
			punched = false;
		}
		if (newWoundsHit)
		{
			_pinBluntSeqSeen = _pinWSeq;
		}
		if (punched)
		{
			ApplyPunch(ped, pl, now, 0);
		}
		if (flag)
		{
			try
			{
				N.ClearLastDamage(ped);
			}
			catch
			{
			}
			try
			{
				ENTITY.CLEAR_ENTITY_LAST_DAMAGE_ENTITY(ped);
			}
			catch
			{
			}
		}
		if (!_pinLocked || Cfg.PinKeepHealthMin <= 0 || !(_pinPast < Cfg.PinConcussKillDaze) || (Cfg.PinSkipKeepHealthWithWounds && WoundsBridge.Available()))
		{
			return;
		}
		int health = 0;
		try
		{
			health = N.Health(ped);
		}
		catch
		{
		}
		if (health > 0 && health < Cfg.PinKeepHealthMin)
		{
			try
			{
				N.SetHealth(ped, Cfg.PinKeepHealthMin, 0);
			}
			catch
			{
			}
		}
	}

	private void ApplyPunch(int ped, int pl, int now, int dmg)
	{
		_pinLastPunchAt = now;
		float force = 1f;
		bool head = false;
		bool fromWounds = Cfg.PinUseWoundsForce && _pinWSeq >= 0 && _pinWAge <= Cfg.PinHitFreshMs && _pinWForce > 0f;
		int bone = 0;
		if (fromWounds)
		{
			float forceRef = ((_pinWKind != "gunblow" && Cfg.DazeMeleeForceRef > 0f) ? Cfg.DazeMeleeForceRef : Cfg.DazeForceRef);
			force = _pinWForce / Math.Max(0.5f, forceRef);
			if (_pinWKind == "gunblow")
			{
				force *= Cfg.DazeGunBlowMult;
			}
			force = Math.Max(Cfg.DazeForceMin, Math.Min(Cfg.DazeForceMax, force));
			head = _pinWHead;
		}
		try
		{
			bone = N.LastDamageBone(ped);
		}
		catch
		{
		}
		if (!head && bone != 0)
		{
			head = IsPinHeadBone(bone);
		}
		float loc = (head ? Cfg.DazeHeadMult : Cfg.DazeBodyMult);
		bool onGround = false;
		try
		{
			onGround = N.IsRagdoll(ped) || N.IsPedInWrithe(ped) || N.IsHogtied(ped) || _pinLocked;
		}
		catch
		{
		}
		float ground = (onGround ? Cfg.DazeGroundBonus : 1f);
		float wounds = 1f + ((_pinBlood < 100f) ? (Cfg.DazeBloodPerMissing10 * ((100f - _pinBlood) / 10f)) : 0f);
		if (_pinHasConcuss)
		{
			wounds += Cfg.DazeConcussBonus;
		}
		if (_pinShockClass > 0)
		{
			wounds *= 1f + Cfg.DazeShockPerClass * (float)_pinShockClass;
		}
		else if (_pinShock)
		{
			wounds *= Cfg.DazeShockMult;
		}
		wounds += Cfg.DazeWoundAdd * (float)_pinWoundsN;
		if (_pinDrunk)
		{
			wounds *= Cfg.DazeDrunkMult;
		}
		float add = Cfg.DazeBaseAdd * force * loc * ground * wounds;
		try
		{
			BeatHit(ped, pl, now, force, head, onGround, "pinned");
		}
		catch
		{
		}
		_pinDaze += add;
		if (!_pinLocked)
		{
			_pinThreshold = PinLockThreshold();
		}
		if (Cfg.PinLogPunches)
		{
			Log.Info("pin punch ped=" + ped + " src=" + (fromWounds ? ("wounds " + _pinWKind + " " + Pf(_pinWForce, "0.00")) : "flag") + " head=" + head + " bone=" + bone + " ground=" + onGround + " force=" + Pf(force, "0.00") + " wounds=x" + Pf(wounds, "0.00") + " (blood " + Pf(_pinBlood, "0") + " shock " + _pinShockClass + " concuss " + _pinHasConcuss + ") add=" + Pf(add, "0.00") + " daze=" + Pf(_pinDaze, "0.00") + " lock=" + Pf(_pinThreshold, "0.00") + " heavy=" + Pf(PinHeavyThreshold(), "0.00") + " trait=" + _pinTraits);
		}
		if (Cfg.PinGrabLock && !_pinLocked && _pinDaze >= _pinThreshold)
		{
			_pinLocked = true;
			_pinPast = 0f;
			Log.Info("pin LOCKED ped=" + ped + " after daze " + Pf(_pinDaze, "0.00") + " (lock " + Pf(_pinThreshold, "0.00") + ", no limp)");
			Hint((NemesisBridge.NameOf(ped) ?? "He") + " can't break free.");
			HoldDown(ped, now);
		}
		if (!_pinLocked || !(_pinDaze >= PinHeavyThreshold()))
		{
			return;
		}
		_pinPast += add;
		if (Cfg.PinConcussEnabled && (head || !Cfg.PinConcussHeadOnly) && _pinPast >= Cfg.PinConcussEveryDaze * (float)(_pinConcussN + 1))
		{
			_pinConcussN++;
			_pinHasConcuss = true;
			if (ped != _pinConcussPed || now - _pinConcussAt >= Cfg.PinConcussMinGapMs || now < _pinConcussAt)
			{
				_pinConcussPed = ped;
				_pinConcussAt = now;
				WoundsBridge.Command("wound", ped, "Concussion@Head");
			}
			Log.Info("pin concussion #" + _pinConcussN + " ped=" + ped + " past=" + Pf(_pinPast, "0.00"));
		}
		if (!Cfg.PinConcussEnabled || !(_pinPast >= Cfg.PinConcussKoDaze))
		{
			return;
		}
		bool already = false;
		try
		{
			already = N.CarriableState(ped) >= 3 || KatHold.AboveMe(ped, 1) != null;
		}
		catch
		{
		}
		if (Cfg.PinKoOnce && (_pinKoPed == ped || already))
		{
			return;
		}
		_pinKoPed = ped;
		try
		{
			if (!N.DeadNpc(ped))
			{
				Function.Call(17943510727269112360uL, ped, 0f, !Cfg.PinKoOnce);
			}
		}
		catch
		{
		}
		Log.Info("pin KO ped=" + ped + (Cfg.PinKoOnce ? " (once, not permanent)" : ""));
	}

	private void HoldDown(int ped, int now)
	{
		_pinMaintainPed = ped;
		try
		{
			N.BlockEvents(ped, on: true);
			N.FleeAttributesOff(ped);
			N.KeepTask(ped, on: true);
		}
		catch
		{
		}
	}

	internal void StartPinTalk(Hostage h, string why)
	{
		if (h != null && h.Ped != 0)
		{
			if (_pinPed != h.Ped)
			{
				BeginPinOn(h.Ped, Now);
			}
			_pinLocked = true;
			_pinTalking = true;
			HoldDown(h.Ped, Now);
			ShowPinPrompts(on: true);
			Log.Info("pin talk start " + h.Label + " (" + why + ") trait=" + _pinTraits + " daze=" + Pf(_pinDaze, "0.00") + "/" + Pf(_pinThreshold, "0.00"));
		}
	}

	private float TalkNeed()
	{
		if (_pinTraits == "brave")
		{
			return Cfg.PinTalkBrave;
		}
		if (_pinTraits == "coward")
		{
			return Cfg.PinTalkCoward;
		}
		return Cfg.PinTalkMid;
	}

	private bool WillTalk(int bit)
	{
		if (_pinDaze >= _pinThreshold * TalkNeed())
		{
			return true;
		}
		if (_pinLocked && _pinTraits == "coward")
		{
			return true;
		}
		return false;
	}

	private bool MaybeLie()
	{
		if (Cfg.PinLieChance > 0)
		{
			return new Random(Now ^ _pinPed).Next(100) < Cfg.PinLieChance;
		}
		return false;
	}

	private void PinTalkTick(int ped, int now)
	{
		HoldDown(ped, now);
		ShowPinPrompts(on: true);
		if (_pinIntPrompt != 0 && N.PromptHoldCompleted(_pinIntPrompt))
		{
			PinOpenNemesis(ped);
		}
		else if (_pinLetGoPrompt != 0 && N.PromptHoldCompleted(_pinLetGoPrompt))
		{
			PinLetGo(ped);
		}
		else if (_pinTiePrompt != 0 && N.PromptHoldCompleted(_pinTiePrompt))
		{
			PinTie(ped);
		}
		else if (_pinKillPrompt != 0 && N.PromptHoldCompleted(_pinKillPrompt))
		{
			PinKill(ped);
		}
	}

	private void PinOpenNemesis(int ped)
	{
		if (!NemesisInterrogate.Pending && !NemesisInterrogate.RecentlyOpened(ped, Environment.TickCount))
		{
			Hostage h = Find(ped) ?? Track(ped, CaptureSource.HoldUp, HostageState.Surrendered);
			try
			{
				(AppDomain.CurrentDomain.GetData("OutfitMod.v1.MarkTalked") as Action<int>)?.Invoke(ped);
			}
			catch
			{
			}
			if (h != null)
			{
				Interrogate(h, "pin");
			}
		}
	}

	private void Fingerprint(int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Fingerprint") is Action<int> fp)
			{
				fp(ped);
			}
			else
			{
				(AppDomain.CurrentDomain.GetData("NemesisMod.v1.Post.Bind") as Action<int, string>)?.Invoke(ped, "pin-name");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("pin fingerprint: " + ex.Message);
		}
	}

	private void PinLetGo(int ped)
	{
		Hostage h = Find(ped);
		Hint(((h != null) ? h.Shown : "He") + " will remember this.");
		Log.Info("pin let go ped=" + ped);
		ShowPinPrompts(on: false);
		_pinTalking = false;
		_pinLocked = false;
		if (h != null)
		{
			ReleaseOne(h, "pin let go", flee: true);
		}
		EndPin("let go", Now);
	}

	private void PinTie(int ped)
	{
		Hostage h = Find(ped) ?? Track(ped, CaptureSource.HoldUp, HostageState.Surrendered);
		Log.Info("pin tie ped=" + ped);
		ShowPinPrompts(on: false);
		_pinTalking = false;
		Bind(h, Now);
		EndPin("tied", Now);
	}

	private void PinKill(int ped)
	{
		Log.Info("pin kill ped=" + ped);
		ShowPinPrompts(on: false);
		try
		{
			N.SetHealth(ped, 0, N.PlayerPed());
		}
		catch
		{
		}
		EndPin("killed", Now);
	}

	private void ShowPinPrompts(bool on)
	{
		if (on == _pinPromptsOn && on)
		{
			return;
		}
		try
		{
			if (on && _pinIntPrompt == 0)
			{
				_pinIntPrompt = MakePinPrompt("Interrogate", string.IsNullOrWhiteSpace(Cfg.PromptInterrogateControl) ? Cfg.PinPromptAskName : Cfg.PromptInterrogateControl);
				_pinLetGoPrompt = MakePinPrompt("Let him go", Cfg.PinPromptLetGo);
				_pinTiePrompt = MakePinPrompt("Tie him", Cfg.PinPromptTie);
				_pinKillPrompt = MakePinPrompt("Kill him", Cfg.PinPromptKill);
			}
			int[] array = new int[4] { _pinIntPrompt, _pinLetGoPrompt, _pinTiePrompt, _pinKillPrompt };
			foreach (int p in array)
			{
				if (p != 0)
				{
					N.PromptVisible(p, on);
					N.PromptEnabled(p, on);
				}
			}
			_pinPromptsOn = on;
		}
		catch (Exception ex)
		{
			LogRl("pin-prompt", 8000, "pin prompts: " + ex.Message);
		}
	}

	private int MakePinPrompt(string text, string ctrlName)
	{
		uint ctrl = PromptDraw.Joaat(string.IsNullOrWhiteSpace(ctrlName) ? "INPUT_CONTEXT_X" : ctrlName.Trim());
		int p = N.PromptBegin();
		N.PromptControl(p, ctrl);
		N.PromptText(p, PromptDraw.VarString(text));
		if (Cfg.VanillaHoldTiming)
		{
			N.PromptStandardizedHold(p, PromptDraw.Joaat("MEDIUM_TIMED_EVENT"));
		}
		else
		{
			N.PromptHoldMode(p, Cfg.PinPromptHoldMs);
		}
		N.PromptPriority(p, 2);
		N.PromptEnd(p);
		N.PromptVisible(p, on: false);
		N.PromptEnabled(p, on: false);
		return p;
	}

	private bool PinOutCold(int ped, out string why)
	{
		why = null;
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				return false;
			}
			if (WoundsOut(ped, out var bs))
			{
				why = "Wounds: " + bs;
				return true;
			}
			if (ped == _pinKoPed)
			{
				why = "pin KO";
				return true;
			}
			if (N.CarriableState(ped) >= 3)
			{
				why = "knocked out / carriable";
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private bool PinManDown(int ped, out string why)
	{
		why = null;
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				return false;
			}
			if (N.CarriableState(ped) >= 3)
			{
				why = "knocked out / carriable";
				return true;
			}
			if (N.IsHogtied(ped))
			{
				why = "hogtied";
				return true;
			}
			string above = KatHold.AboveMe(ped, 1);
			if (above != null)
			{
				why = "held above me: " + above;
				return true;
			}
			if (WoundsCantStand(ped, out var w))
			{
				why = "Wounds: " + w;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void ReleaseHoldDown(int ped, string why)
	{
		try
		{
			if (N.Exists(ped) && !N.IsDead(ped))
			{
				N.BlockEvents(ped, on: false);
				N.KeepTask(ped, on: false);
				N.SetLassoHogtieFlag(ped, 0, value: true);
				Log.Info("pin hold-down released ped=" + ped + " (" + why + "): events + task lock off, lasso on");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("pin release: " + ex.Message);
		}
	}

	private void EndPin(string why, int now)
	{
		if (_pinPed == 0 && !_pinLocked && !_pinTalking)
		{
			GrabLockOff("pin end: " + why);
			return;
		}
		ShowPinPrompts(on: false);
		GrabLockOff("pin end: " + why);
		Log.Dbg("pin end " + why + " ped=" + _pinPed + " daze=" + Pf(_pinDaze, "0.00"));
		StashPin(why, now);
		int held = ((_pinMaintainPed != 0) ? _pinMaintainPed : _pinPed);
		if (held != 0 && why != "tied" && why != "killed" && Find(held) == null)
		{
			ReleaseHoldDown(held, why);
		}
		_pinKoPed = 0;
		_pinPed = 0;
		_pinLocked = false;
		_pinTalking = false;
		_pinDaze = 0f;
		_pinPast = 0f;
		_pinMaintainPed = 0;
		_pinResistLevel = 0;
	}

	private void GrabLockOn(int ped)
	{
		if (!Cfg.PinGrabLock || ped == 0 || (_pinGrabLockPed == ped && _pinResistLevel == 3))
		{
			return;
		}
		if (_pinGrabLockPed != 0 && _pinGrabLockPed != ped)
		{
			GrabLockOff("switch");
		}
		try
		{
			ApplyResistFlags(ped, Cfg.PinGrabLockFlagList);
			_pinGrabLockPed = ped;
			_pinResistLevel = 3;
			Log.Info("pin GRAB LOCK on ped=" + ped + " (flags " + string.Join(",", Cfg.PinGrabLockFlagList) + ") daze=" + Pf(_pinDaze, "0.00") + "/" + Pf(_pinThreshold, "0.00"));
		}
		catch (Exception ex)
		{
			LogRl("pin-lock", 8000, "grab lock: " + ex.Message);
		}
	}

	private void GrabLockOff(string why)
	{
		int ped = _pinGrabLockPed;
		if (ped == 0)
		{
			return;
		}
		_pinGrabLockPed = 0;
		_pinResistLevel = 0;
		int[] was = _pinResistFlags;
		_pinResistFlags = Array.Empty<int>();
		try
		{
			if (!N.Exists(ped))
			{
				return;
			}
			bool grabbedHostage = Find(ped)?.Grabbed ?? false;
			int[] array = ((was != null && was.Length != 0) ? was : Cfg.PinGrabLockFlagList);
			foreach (int f in array)
			{
				if (!grabbedHostage || f != 23)
				{
					N.ActionDisable(ped, f, on: false);
				}
			}
			Log.Info("pin grab lock off ped=" + ped + " (" + why + ")");
		}
		catch (Exception ex)
		{
			LogRl("pin-lock", 8000, "grab unlock: " + ex.Message);
		}
	}

	private static string Pf(float v, string fmt)
	{
		return v.ToString(fmt, PinInv);
	}

	private static bool IsPinHeadBone(int bone)
	{
		if (bone == 0)
		{
			return false;
		}
		for (int i = 0; i < PinHeadBones.Length; i++)
		{
			if (PinHeadBones[i] == bone)
			{
				return true;
			}
		}
		return false;
	}

	private void StashPin(string why, int now)
	{
		int ped = _pinPed;
		if (ped != 0)
		{
			if (why != "no target")
			{
				_pinMem.Remove(ped);
				return;
			}
			if (_pinDaze <= 0.01f && !_pinLocked)
			{
				_pinMem.Remove(ped);
				return;
			}
			if (Cfg.PinDazePersistMs <= 0)
			{
				_pinMem.Remove(ped);
				return;
			}
			_pinMem[ped] = new PinPersist
			{
				Daze = _pinDaze,
				Past = _pinPast,
				Threshold = _pinThreshold,
				LastPunchAt = _pinLastPunchAt,
				EndedAt = now,
				ConcussN = _pinConcussN,
				WasLocked = _pinLocked,
				Traits = _pinTraits
			};
			Log.Info("pin persist ped=" + ped + " daze=" + Pf(_pinDaze, "0.00") + "/" + Pf(_pinThreshold, "0.00") + " for " + Cfg.PinDazePersistMs + " ms");
		}
	}

	private bool RestorePin(int ped, int now)
	{
		if (!_pinMem.TryGetValue(ped, out var i))
		{
			return false;
		}
		_pinMem.Remove(ped);
		int gap = now - i.EndedAt;
		float daze = PersistDazeNow(i, now);
		if (daze <= 0.01f)
		{
			return false;
		}
		_pinDaze = daze;
		_pinPast = i.Past;
		_pinLastPunchAt = i.LastPunchAt;
		_pinConcussN = i.ConcussN;
		if (i.Threshold > 1f)
		{
			_pinThreshold = i.Threshold;
		}
		if (daze >= _pinThreshold)
		{
			_pinLocked = true;
			_pinPast = (i.WasLocked ? i.Past : 0f);
		}
		Log.Info("pin resume ped=" + ped + " daze=" + Pf(_pinDaze, "0.00") + "/" + Pf(_pinThreshold, "0.00") + " after " + gap + " ms");
		return true;
	}

	private float PersistDazeNow(PinPersist m, int now)
	{
		if (m == null)
		{
			return 0f;
		}
		int age = now - m.EndedAt;
		if (age < 0)
		{
			age = 0;
		}
		int hold = Math.Max(0, Cfg.PinDazePersistMs);
		if (age <= hold)
		{
			return m.Daze;
		}
		float dt = (float)(age - hold) / 1000f;
		return Math.Max(0f, m.Daze - Cfg.DazeDecayPerSec * dt);
	}

	private void TickPinPersist(int now)
	{
		if (_pinMem.Count == 0)
		{
			return;
		}
		List<int> dead = new List<int>();
		foreach (KeyValuePair<int, PinPersist> kv in _pinMem)
		{
			int ped = kv.Key;
			if (ped != _pinPed)
			{
				bool gone = false;
				try
				{
					gone = !N.Exists(ped) || N.IsDead(ped);
				}
				catch
				{
					gone = true;
				}
				if (gone || PersistDazeNow(kv.Value, now) <= 0.01f)
				{
					dead.Add(ped);
				}
			}
		}
		for (int i = 0; i < dead.Count; i++)
		{
			_pinMem.Remove(dead[i]);
		}
	}

	private float BreakResistScale()
	{
		float i = Cfg.PinBreakResistMid;
		if (_pinTraits == "brave")
		{
			i = Cfg.PinBreakResistBrave;
		}
		else if (_pinTraits == "coward")
		{
			i = Cfg.PinBreakResistCoward;
		}
		float hurt = 1f;
		hurt -= Cfg.PinBreakResistBlood * (Math.Max(0f, Math.Min(100f, 100f - _pinBlood)) / 100f);
		if (_pinShockClass > 0)
		{
			hurt -= Cfg.PinBreakResistShock * (float)_pinShockClass;
		}
		else if (_pinShock)
		{
			hurt -= Cfg.PinBreakResistShock;
		}
		if (_pinHasConcuss)
		{
			hurt -= Cfg.PinBreakResistConcuss;
		}
		if (hurt < 0.35f)
		{
			hurt = 0.35f;
		}
		if (hurt > 1.5f)
		{
			hurt = 1.5f;
		}
		return Math.Max(0.2f, i * hurt);
	}

	private void BreakResistOn(int ped)
	{
		if (!Cfg.PinBreakResist || !Cfg.PinGrabLock || ped == 0)
		{
			return;
		}
		float den = Math.Max(1f, _pinThreshold);
		float frac = _pinDaze / den;
		float scale = BreakResistScale();
		float start = Cfg.PinBreakResistAt * scale;
		float full = Cfg.PinBreakResistFull * scale;
		if (full < start)
		{
			full = start;
		}
		int level = 0;
		int[] flags = Array.Empty<int>();
		if (frac >= full && Cfg.PinBreakResistMidFlagList != null && Cfg.PinBreakResistMidFlagList.Length != 0)
		{
			level = 2;
			flags = Cfg.PinBreakResistMidFlagList;
		}
		else if (frac >= start && Cfg.PinBreakResistFlagList != null && Cfg.PinBreakResistFlagList.Length != 0)
		{
			level = 1;
			flags = Cfg.PinBreakResistFlagList;
		}
		if (level == 0)
		{
			if (_pinGrabLockPed == ped)
			{
				GrabLockOff("resist dropped");
			}
		}
		else
		{
			if (_pinGrabLockPed == ped && _pinResistLevel == level)
			{
				return;
			}
			try
			{
				ApplyResistFlags(ped, flags);
				_pinGrabLockPed = ped;
				int pinResistLevel = _pinResistLevel;
				_pinResistLevel = level;
				if (pinResistLevel != level)
				{
					Log.Info("pin break resist " + ((level == 2) ? "mid" : "early") + " ped=" + ped + " frac=" + Pf(frac, "0.00") + " flags=" + string.Join(",", flags) + " daze=" + Pf(_pinDaze, "0.00") + "/" + Pf(_pinThreshold, "0.00"));
				}
			}
			catch (Exception ex)
			{
				LogRl("pin-lock", 8000, "break resist: " + ex.Message);
			}
		}
	}

	private void ApplyResistFlags(int ped, int[] want)
	{
		if (want == null)
		{
			want = Array.Empty<int>();
		}
		int[] had = _pinResistFlags ?? Array.Empty<int>();
		bool grabbedHostage = Find(ped)?.Grabbed ?? false;
		foreach (int f2 in had)
		{
			if (!ContainsFlag(want, f2) && (!grabbedHostage || f2 != 23))
			{
				try
				{
					N.ActionDisable(ped, f2, on: false);
				}
				catch
				{
				}
			}
		}
		foreach (int f in want)
		{
			if (!ContainsFlag(had, f))
			{
				try
				{
					N.ActionDisable(ped, f, on: true);
				}
				catch
				{
				}
			}
		}
		_pinResistFlags = want;
	}

	private static bool ContainsFlag(int[] list, int f)
	{
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Length; i++)
		{
			if (list[i] == f)
			{
				return true;
			}
		}
		return false;
	}

	private static string WoundsQuery(int ped)
	{
		try
		{
			return (AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") is Func<int, string> q) ? (q(ped) ?? "") : "";
		}
		catch
		{
			return "";
		}
	}

	internal static string WoundsQueryPublic(int ped)
	{
		return WoundsQuery(ped);
	}

	private static bool WoundsLoaded()
	{
		if (_woundsLoaded < 0)
		{
			_woundsLoaded = 0;
			try
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					if (assemblies[i].GetName().Name.Equals("Wounds", StringComparison.OrdinalIgnoreCase))
					{
						_woundsLoaded = 1;
						break;
					}
				}
			}
			catch
			{
			}
		}
		if (_woundsLoaded != 1)
		{
			return AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") != null;
		}
		return true;
	}

	internal static string QValPublic(string t, string key)
	{
		return QVal(t, key);
	}

	private static string QVal(string t, string key)
	{
		int i = t.IndexOf(";" + key + "=", StringComparison.Ordinal);
		if (i < 0 && t.StartsWith(key + "=", StringComparison.Ordinal))
		{
			i = -1;
		}
		else if (i < 0)
		{
			return null;
		}
		int s = ((i >= 0) ? (i + 1) : 0) + key.Length + 1;
		int e = t.IndexOf(';', s);
		if (e >= 0)
		{
			return t.Substring(s, e - s);
		}
		return t.Substring(s);
	}

	internal static bool WoundsHurtForH(int ped, float bloodLossPct)
	{
		if (ped == 0)
		{
			return false;
		}
		int now = Environment.TickCount;
		if (_hurtCache.TryGetValue(ped, out (int, bool) c) && now - c.Item1 < 500 && now >= c.Item1)
		{
			return c.Item2;
		}
		bool hurt = false;
		try
		{
			string t = WoundsQuery(ped);
			if (t.Length > 0 && QVal(t, "state") != "dead")
			{
				string value = QVal(t, "wounds");
				float blood = 100f;
				float.TryParse(QVal(t, "blood") ?? "100", NumberStyles.Float, CultureInfo.InvariantCulture, out blood);
				hurt = !string.IsNullOrEmpty(value) || 100f - blood >= bloodLossPct || QVal(t, "down") == "1" || QVal(t, "cantstand") == "1" || QVal(t, "unconscious") == "1";
			}
		}
		catch
		{
		}
		if (_hurtCache.Count > 256)
		{
			_hurtCache.Clear();
		}
		_hurtCache[ped] = (now, hurt);
		return hurt;
	}

	internal static string WoundsBody(int ped)
	{
		try
		{
			return (AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") is Func<int, string> f) ? (f(ped) ?? "") : "";
		}
		catch
		{
			return "";
		}
	}

	internal static bool WoundsOut(int ped, out string state)
	{
		state = WoundsBody(ped);
		if (!(state == "unconscious") && !(state == "lfd"))
		{
			return state == "dead";
		}
		return true;
	}

	internal static bool WoundsCantStand(int ped, out string why)
	{
		why = null;
		if (WoundsOut(ped, out var bs))
		{
			why = "Wounds body: " + bs;
			return true;
		}
		string t = WoundsQuery(ped);
		if (t.Length == 0)
		{
			return false;
		}
		if (QVal(t, "state") == "dead")
		{
			why = "dead";
			return true;
		}
		if (QVal(t, "lfd") == "1")
		{
			why = "left for dead (unconscious)";
			return true;
		}
		if (QVal(t, "ko") == "1")
		{
			why = QVal(t, "kowhy") ?? "knocked out";
			return true;
		}
		if (QVal(t, "cantstand") == "1")
		{
			why = QVal(t, "cantstandwhy") ?? "Wounds";
			return true;
		}
		if (QVal(t, "unconscious") == "1")
		{
			why = "unconscious";
			return true;
		}
		if (QVal(t, "down") == "1")
		{
			why = "down";
			return true;
		}
		return false;
	}

	internal bool HealthyBruiseOnly(int ped, out string why)
	{
		why = "";
		try
		{
			string t = WoundsQuery(ped);
			if (t.Length == 0 && WoundsLoaded())
			{
				why = "no Wounds record (unhurt) - gets up like vanilla";
				return true;
			}
			if (QVal(t, "organic") == "1")
			{
				if (WoundsCantStand(ped, out var cw))
				{
					why = "Wounds organic: can't stand (" + cw + ")";
					return false;
				}
				string wl = QVal(t, "wounds") ?? "";
				why = "organic, can stand" + ((wl.Length > 0) ? (" (" + wl + ")") : ", no wounds");
				return true;
			}
			int hp = N.Health(ped);
			int max = Math.Max(1, N.MaxHealth(ped));
			if ((float)hp / (float)max < Cfg.StandUpMinHealth)
			{
				why = "health " + hp + "/" + max;
				return false;
			}
			if (QVal(t, "state") == "dead")
			{
				why = "Wounds: dead";
				return false;
			}
			string[] array = (QVal(t, "wounds") ?? "").Split('|');
			foreach (string w in array)
			{
				if (w.Length != 0 && !w.StartsWith("Bruise", StringComparison.OrdinalIgnoreCase))
				{
					why = "Wounds: " + w;
					return false;
				}
			}
			why = "hp " + hp + "/" + max + ((t.Length > 0) ? ", bruises only" : ", no wounds");
			return true;
		}
		catch (Exception ex)
		{
			why = ex.GetType().Name;
			return false;
		}
	}

	private void GetUpGuard(int now)
	{
		if (!Cfg.GetUpGuard || now < _nextGetUpScan)
		{
			return;
		}
		_nextGetUpScan = now + 250;
		int player = N.PlayerPed();
		if (player == 0)
		{
			return;
		}
		Vector3 pp = N.Coords(player);
		HashSet<int> seen = new HashSet<int>();
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped p in allPeds)
		{
			if (p == null)
			{
				continue;
			}
			int ped = p.Handle;
			if (ped == 0 || ped == player || DistTo(ped, pp) > 40f || !N.IsHuman(ped) || N.IsPlayerPed(ped) || N.IsDead(ped))
			{
				continue;
			}
			bool writhe = false;
			bool rag = false;
			bool getting = false;
			bool falling = false;
			try
			{
				writhe = N.IsPedInWrithe(ped);
				rag = N.IsRagdoll(ped);
				getting = N.IsGettingUp(ped);
				falling = N.IsFalling(ped);
			}
			catch
			{
			}
			if (writhe || rag)
			{
				_rolledAt[ped] = now;
			}
			try
			{
				if (DistTo(ped, pp) <= 2.5f)
				{
					_rolledAt[ped] = Math.Max(_rolledAt.TryGetValue(ped, out var pr) ? pr : 0, now - 1);
				}
			}
			catch
			{
			}
			int rolled;
			bool everRolled = _rolledAt.TryGetValue(ped, out rolled) && now - rolled < 30000;
			bool lying = false;
			if (!writhe && everRolled && Cfg.GetUpGuardAny)
			{
				try
				{
					lying = HoldUpLying(ped) && !Function.Call<bool>(6317224474499895619uL, new InputArgument[1] { ped });
				}
				catch
				{
				}
			}
			if (!writhe && (!(Cfg.GetUpGuardAny && everRolled) || !(rag || lying || getting)))
			{
				continue;
			}
			bool headDown = false;
			try
			{
				headDown = HoldUpLying(ped);
			}
			catch
			{
			}
			if ((falling && !headDown) || N.IsHogtied(ped) || N.IsPlayerCarryingOrPickingUp(ped, player) || N.IsCarriedByAnyone(ped) || N.IsOnMount(ped))
			{
				continue;
			}
			Hostage h = Find(ped);
			if ((h != null && (h.FallState != 0 || h.Order == HostageOrder.LieDown || h.State == HostageState.Hanging || h.State == HostageState.Hogtied)) || IsTreatmentAnimPlaying(ped))
			{
				continue;
			}
			seen.Add(ped);
			if (!_writheSince.TryGetValue(ped, out var since))
			{
				_writheSince[ped] = now;
				continue;
			}
			try
			{
				if (rag && N.Speed(ped) > 1f && now - since < Cfg.GetUpMovingMaxMs)
				{
					continue;
				}
			}
			catch
			{
			}
			if (now - since < Math.Max(Cfg.GetUpAfterMs, 4000))
			{
				continue;
			}
			int tr;
			int tries = (_writheTries.TryGetValue(ped, out tr) ? tr : 0);
			if (tries >= Cfg.GetUpTries || (getting && now - since < Cfg.GetUpGettingWaitMs))
			{
				continue;
			}
			if (WoundsCantStand(ped, out var cantW))
			{
				if (tries == 0)
				{
					_writheTries[ped] = 99;
					Log.Info("get-up guard: ped " + ped + " down, Wounds says can't stand (" + cantW + "), left down");
				}
				continue;
			}
			if (Cfg.GetUpWhenWoundsAwake && (tries == 99 || !HealthyBruiseOnly(ped, out var _)))
			{
				if (now - since >= Cfg.GetUpAwakeSettleMs && tries != 1 && !rag && !getting && (writhe || lying))
				{
					N.ClearTasks(ped);
					_writheTries[ped] = 1;
					_writheSince[ped] = now;
					Log.Info("get-up guard: ped " + ped + ((h != null) ? (" (" + h.Label + ")") : "") + " Wounds says can stand after wake (was " + ((tries == 99) ? "left down" : "hurt") + "): one soft clear");
				}
				continue;
			}
			if (!HealthyBruiseOnly(ped, out var why))
			{
				if (tries == 0)
				{
					_writheTries[ped] = 99;
					Log.Info("get-up guard: ped " + ped + ((h != null) ? (" (" + h.Label + ")") : "") + " down (writhe=" + writhe + " ragdoll=" + rag + " lying=" + lying + "), really hurt (" + why + "), left down");
				}
				continue;
			}
			_writheTries[ped] = 99;
			_writheSince[ped] = now;
			if ((writhe || (lying && Cfg.GetUpLyingUnhurt)) && !rag && !getting)
			{
				N.ClearTasks(ped);
				Log.Info("get-up guard: ped " + ped + ((h != null) ? (" (" + h.Label + ")") : "") + " stuck " + (writhe ? "writhing" : "lying") + " but not hurt (" + why + "): one soft clear, the game's own get-up stands him");
			}
			else
			{
				Log.Info("get-up guard: ped " + ped + ((h != null) ? (" (" + h.Label + ")") : "") + " down (ragdoll=" + rag + " gettingUp=" + getting + " lying=" + lying + "), not hurt (" + why + ") - left to get up on his own");
			}
		}
		if (_writheSince.Count > 0)
		{
			List<int> gone = new List<int>();
			foreach (int k in _writheSince.Keys)
			{
				if (!seen.Contains(k))
				{
					gone.Add(k);
				}
			}
			foreach (int j in gone)
			{
				if (_writheTries.TryGetValue(j, out var t) && t > 0 && t < 99)
				{
					Log.Info("get-up guard: ped " + j + " is up (after " + t + " tr" + ((t == 1) ? "y" : "ies") + ")");
				}
				_writheSince.Remove(j);
				_writheTries.Remove(j);
			}
		}
		if (_rolledAt.Count <= 300)
		{
			return;
		}
		List<int> old = new List<int>();
		foreach (KeyValuePair<int, int> kv in _rolledAt)
		{
			if (now - kv.Value > 30000)
			{
				old.Add(kv.Key);
			}
		}
		foreach (int i in old)
		{
			_rolledAt.Remove(i);
		}
	}

	private static bool HoldUpLying(int ped)
	{
		int bi = N.BoneIndex(ped, 21030);
		if (bi < 0)
		{
			return false;
		}
		Vector3 head = N.WorldBonePosition(ped, bi);
		Vector3 root = N.Coords(ped);
		if (head != Vector3.Zero)
		{
			return head.Z - root.Z < 0.35f;
		}
		return false;
	}

	private void RepairCattlemanOnce(int now)
	{
		if (_repairDone || !Cfg.RepairCattleman)
		{
			return;
		}
		if (_repairAt == 0)
		{
			_repairAt = now + 8000;
		}
		else
		{
			if (now < _repairAt)
			{
				return;
			}
			_repairDone = true;
			try
			{
				string obj = ((!string.IsNullOrWhiteSpace(Cfg.CuffSaveDir)) ? Cfg.CuffSaveDir.Trim() : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Hostage"));
				Directory.CreateDirectory(obj);
				string flag = Path.Combine(obj, "repair-cattleman-0350.done");
				if (File.Exists(flag))
				{
					return;
				}
				int player = N.PlayerPed();
				if (player == 0 || N.IsDead(player))
				{
					_repairDone = false;
					_repairAt = now + 5000;
					return;
				}
				uint w = N.Hash("WEAPON_REVOLVER_CATTLEMAN");
				bool before = N.HasWeapon(player, w);
				N.GiveWeapon(player, w, 50);
				N.AddAmmo(player, w, 50);
				bool after = N.HasWeapon(player, w);
				File.WriteAllText(flag, DateTime.Now.ToString("s") + " before=" + before + " after=" + after);
				Log.Info("REPAIR: Cattleman Revolver + 50 ammo given once (had one before=" + before + ", has now=" + after + "), flag " + flag);
				try
				{
					RDR2.UI.Screen.DisplaySubtitle("Hostage mod: your Cattleman Revolver is back (+50 ammo).");
				}
				catch
				{
				}
			}
			catch (Exception ex)
			{
				Log.Error("REPAIR cattleman: " + ex.Message);
			}
		}
	}

	private void HeldBusTick(int now)
	{
		if (now < _nextHeldBus && _nextHeldBus - now < 1000)
		{
			return;
		}
		_nextHeldBus = now + Cfg.HeldBusEveryMs;
		HeldBus.Register();
		HeldBus.StaleMs = Math.Max(500, Cfg.HeldBusEveryMs * 6);
		int pl = N.PlayerPed();
		Dictionary<int, string> d = new Dictionary<int, string>();
		foreach (Hostage h2 in List)
		{
			if (!h2.Finished && h2.Ped != 0 && h2.State != HostageState.Dead && h2.State != HostageState.Escaping && N.Exists(h2.Ped) && !N.IsDead(h2.Ped))
			{
				d[h2.Ped] = "your captive (" + h2.State.ToString() + ")";
			}
		}
		if (_pinPed != 0 && _pinLocked)
		{
			d[_pinPed] = "pinned by you";
		}
		if (HoldUpMgr != null && pl != 0)
		{
			HoldUpMgr.FillHeld(d, pl, now);
		}
		try
		{
			HuvFillHeld(d);
		}
		catch
		{
		}
		HeldBus.Publish(d);
		try
		{
			CaptiveLedger0159.Register();
			if (CaptiveLedger0159.Tell == null)
			{
				CaptiveLedger0159.Tell = delegate(string s0159)
				{
					Hint(s0159);
				};
			}
			Dictionary<int, string> mine0159 = new Dictionary<int, string>();
			foreach (KeyValuePair<int, string> kv0159 in d)
			{
				if (kv0159.Value != null && kv0159.Value.StartsWith("your captive"))
				{
					mine0159[kv0159.Key] = kv0159.Value;
				}
			}
			CaptiveLedger0159.Tick(mine0159, delegate(int p0159)
			{
				try
				{
					return (AppDomain.CurrentDomain.GetData("NemesisMod.v1.NameOf") as Func<int, string>)?.Invoke(p0159);
				}
				catch
				{
					return null;
				}
			});
		}
		catch
		{
		}
		Dictionary<int, string> claim = d;
		if (HogtieTerminalCore.Enabled)
		{
			claim = new Dictionary<int, string>(d);
			foreach (Hostage h in List)
			{
				if (!h.Finished && h.Ped != 0 && claim.ContainsKey(h.Ped))
				{
					bool hog = false;
					try
					{
						hog = N.IsHogtied(h.Ped);
					}
					catch
					{
					}
					if (!HogtieTerminalCore.ClaimRestraint(on: true, hog, h.VanillaHogtied))
					{
						claim.Remove(h.Ped);
					}
				}
			}
		}
		// 0.6.160 (Mike 14 Dec 02:22 "one of my guys is disappeared on the ground": injured held-up man Jonah Mims, ped 9606915,
		// was still "down and held" at 02:16:46, but his hold had been let go at 02:16:45 when vanilla took his body - the game
		// deleted him at 02:16:55, leaving only blood). Every live captive on the list keeps a hold, so the game never despawns
		// him; a higher claim (carry, Wounds) still wins. Kill switch: Hostage.ini [Restraint] KeepCaptiveBody=false.
		try
		{
			ProtectTied0160();
			CaptiveOwnerTick0160();
		}
		catch
		{
		}
		if (KeepCaptiveBody0160)
		{
			foreach (Hostage hk in List)
			{
				try
				{
					if (!hk.Finished && hk.Ped != 0 && !claim.ContainsKey(hk.Ped) && N.Exists(hk.Ped) && !N.IsDead(hk.Ped))
					{
						if (claim == d)
						{
							claim = new Dictionary<int, string>(d);
						}
						claim[hk.Ped] = "your captive (body kept)";
					}
				}
				catch
				{
				}
			}
		}
		try
		{
			HubHoldSync(claim);
		}
		catch
		{
		}
	}

	private void BeatTick(int now)
	{
		if (!Cfg.BeatEnabled)
		{
			return;
		}
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		Vector3 pp = N.Coords(pl);
		List<int> cands = new List<int>();
		foreach (Hostage h in List)
		{
			if (!h.Finished && h.Ped != 0 && h.State != HostageState.Dead)
			{
				cands.Add(h.Ped);
			}
		}
		if (HoldUpMgr != null)
		{
			foreach (int p in HoldUpMgr.SurrenderedPeds())
			{
				if (!cands.Contains(p))
				{
					cands.Add(p);
				}
			}
		}
		foreach (int ped in cands)
		{
			if (ped == _pinPed && _pinPed != 0)
			{
				continue;
			}
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				_beat.Remove(ped);
				continue;
			}
			if (DistTo(ped, pp) > Cfg.BeatReachM)
			{
				if (_beat.TryGetValue(ped, out var f))
				{
					f.LastHealth = SafeHealth(ped);
					f.FlagWas = false;
				}
				continue;
			}
			if (!_beat.TryGetValue(ped, out var st))
			{
				st = new BeatState
				{
					LastHealth = SafeHealth(ped)
				};
				_beat[ped] = st;
			}
			int health = SafeHealth(ped);
			bool flag = N.HasBeenDamagedBy(ped, pl);
			bool drop = st.LastHealth > 0 && health > 0 && health < st.LastHealth - 1;
			bool num = (flag && !st.FlagWas) || drop;
			st.FlagWas = flag;
			int dmg = (drop ? (st.LastHealth - health) : 0);
			st.LastHealth = health;
			if (!num || !PlayerMelee(pl) || (st.LastHit != 0 && now - st.LastHit >= 0 && now - st.LastHit < Cfg.PinPunchMinGapMs))
			{
				continue;
			}
			st.LastHit = now;
			if (flag)
			{
				try
				{
					N.ClearLastDamage(ped);
				}
				catch
				{
				}
				st.FlagWas = false;
			}
			float force = 1f;
			if (dmg > 0)
			{
				force = (((float)dmg >= Cfg.DazeRefDamage * 1.25f) ? Cfg.DazeHeavyMult : ((!((float)dmg < Cfg.DazeRefDamage * 0.7f)) ? Math.Max(0.5f, (float)dmg / Math.Max(1f, Cfg.DazeRefDamage)) : Cfg.DazeLightMult));
			}
			bool head = false;
			try
			{
				int bone = N.LastDamageBone(ped);
				head = bone == 21030 || bone == 21081 || bone == 14410 || bone == 14411 || bone == 55120 || bone == 24745;
			}
			catch
			{
			}
			bool ground = false;
			try
			{
				ground = N.IsRagdoll(ped) || N.IsPedInWrithe(ped) || N.IsHogtied(ped);
			}
			catch
			{
			}
			BeatHit(ped, pl, now, force, head, ground, (Find(ped) != null) ? "captive" : "hands up");
		}
	}

	private int SafeHealth(int ped)
	{
		try
		{
			return N.Health(ped);
		}
		catch
		{
			return 0;
		}
	}

	private bool PlayerMelee(int pl)
	{
		try
		{
			uint w = N.CurrentWeapon(pl);
			if (w == _unarmed || N.IsMeleeWeapon(w))
			{
				return true;
			}
			return Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { pl }) || Function.Call<bool>(15909556250171936727uL, new InputArgument[1] { pl });
		}
		catch
		{
			return false;
		}
	}

	internal void BeatHit(int ped, int pl, int now, float force, bool head, bool ground, string how)
	{
		if (!Cfg.BeatEnabled || ped == 0)
		{
			return;
		}
		if (now - _nemLookAt > 5000 || now < _nemLookAt)
		{
			_nemLookAt = now;
			_nemBeat = AppDomain.CurrentDomain.GetData("NemesisMod.v1.Beat") as Func<int, float, string, string>;
			_nemQuery = AppDomain.CurrentDomain.GetData("NemesisMod.v1.Query") as Func<int, string>;
		}
		float gain = 1f;
		float fearNow = -1f;
		string name = null;
		try
		{
			string q = ((_nemQuery != null) ? _nemQuery(ped) : null);
			if (!string.IsNullOrEmpty(q))
			{
				gain = KvF(q, "feargain", 1f);
				fearNow = KvF(q, "fear", -1f);
				name = KvS(q, "name");
			}
		}
		catch
		{
		}
		if (fearNow < 0f)
		{
			_beatLocalFear.TryGetValue(ped, out fearNow);
		}
		_beat.TryGetValue(ped, out var st);
		if (st == null)
		{
			st = new BeatState();
			_beat[ped] = st;
		}
		if (st.Wounds == null || now - st.WoundsAt > Cfg.BeatWoundsCacheMs || now < st.WoundsAt)
		{
			st.Wounds = WoundsBridge.Query(ped) ?? "";
			st.WoundsAt = now;
		}
		float blood = 100f;
		bool concussed = false;
		bool shock = false;
		int nWounds = 0;
		string[] array = st.Wounds.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0)
			{
				string i = part.Substring(0, eq);
				string v = part.Substring(eq + 1);
				if (i == "blood")
				{
					float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out blood);
				}
				else if (i == "wounds" && v.Length > 0)
				{
					nWounds = v.Split('|').Length;
					concussed = v.IndexOf("Concussion", StringComparison.OrdinalIgnoreCase) >= 0;
				}
				else if (i == "state" && v.IndexOf("shock", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					shock = true;
				}
			}
		}
		float loc = (head ? Cfg.BeatHeadMult : Cfg.BeatBodyMult);
		float grd = (ground ? Cfg.BeatGroundMult : 1f);
		float wounds = 1f + Cfg.BeatBloodPerMissing10 * Math.Max(0f, 100f - blood) / 10f + Cfg.BeatWoundAdd * (float)nWounds + (concussed ? Cfg.BeatConcussBonus : 0f) + (shock ? Cfg.BeatShockBonus : 0f);
		float nerve = Math.Max(Cfg.BeatNerveMin, 1f + Cfg.BeatNerveWeight * (gain - 1f));
		float dimin = Math.Max(Cfg.BeatDiminishFloor, 1f - Cfg.BeatDiminish * Math.Max(0f, fearNow) / 100f);
		float add = Cfg.BeatFearBase * force * loc * grd * wounds * nerve * dimin;
		string reply = null;
		try
		{
			if (_nemBeat != null)
			{
				reply = _nemBeat(ped, add, "BEATEN (" + how + (head ? ", head" : ", body") + ")");
			}
		}
		catch
		{
		}
		int fear;
		if (!string.IsNullOrEmpty(reply))
		{
			fear = (int)KvF(reply, "fear", Math.Max(0f, fearNow) + add);
			name = KvS(reply, "name") ?? name;
		}
		else
		{
			fear = (int)Math.Min(100f, Math.Max(0f, fearNow) + add);
		}
		_beatLocalFear[ped] = fear;
		if (string.IsNullOrEmpty(name))
		{
			name = NemesisBridge.NameOf(ped) ?? "He";
		}
		Log.Info("BEAT ped=" + ped + " " + name + " (" + how + ") force=" + force.ToString("0.00") + " head=" + head + " ground=" + ground + " loc=" + loc.ToString("0.00") + " wounds=" + wounds.ToString("0.00") + " nerve=" + nerve.ToString("0.00") + " (feargain " + gain.ToString("0.00") + ") dimin=" + dimin.ToString("0.00") + " add=" + add.ToString("0.0") + " -> fear " + fear + ((reply == null) ? " (Nemesis API missing: local only)" : ""));
		string word = ((fear >= Cfg.BeatBrokenAt) ? "is broken" : ((fear >= Cfg.BeatTerrifiedAt) ? "is terrified" : "is shaken"));
		Hint(name + " " + word + " (fear " + fear + ")");
	}

	private static float KvF(string s, string k, float d)
	{
		string v = KvS(s, k);
		if (v == null || !float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
		{
			return d;
		}
		return f;
	}

	private static string KvS(string s, string k)
	{
		if (string.IsNullOrEmpty(s))
		{
			return null;
		}
		string[] array = s.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0 && string.Equals(part.Substring(0, eq).Trim(), k, StringComparison.OrdinalIgnoreCase))
			{
				return part.Substring(eq + 1).Trim();
			}
		}
		return null;
	}

	private void HubHoldSync(Dictionary<int, string> held)
	{
		Dictionary<int, int> res = KatHold.Sync(held.Keys, 1);
		foreach (KeyValuePair<int, int> kv3 in res)
		{
			if (!_hubCode.TryGetValue(kv3.Key, out var was) || was != kv3.Value)
			{
				_hubCode[kv3.Key] = kv3.Value;
				if (kv3.Value == 2)
				{
					Log.Info("hub: ped " + kv3.Key + " stays your captive, but " + (KatHold.AboveMe(kv3.Key, 1) ?? "a higher claim") + " has his body - no orders / get-up until it lets go");
				}
				else if (kv3.Value == -1)
				{
					Log.Info("hub: ped " + kv3.Key + " is a story character - Hostage does not claim him");
				}
			}
		}
		if (_hubCode.Count <= 64)
		{
			return;
		}
		Dictionary<int, int> keep = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> kv2 in res)
		{
			keep[kv2.Key] = kv2.Value;
		}
		_hubCode.Clear();
		foreach (KeyValuePair<int, int> kv in keep)
		{
			_hubCode[kv.Key] = kv.Value;
		}
	}

	private static string HubAbove(int ped)
	{
		string above = null;
		try
		{
			above = KatHold.AboveMe(ped, 1);
		}
		catch
		{
			return null;
		}
		if (above == null)
		{
			return null;
		}
		try
		{
			if (above.IndexOf("Wounds", StringComparison.OrdinalIgnoreCase) >= 0 && RunawayGuard.WoundsClaimStale(WoundsBody(ped), WoundsQueryPublic(ped), N.IsRagdoll(ped), N.IsUpright(ped), out var why))
			{
				if (!_staleLog.TryGetValue(ped, out var at) || Environment.TickCount - at > 3000)
				{
					_staleLog[ped] = Environment.TickCount;
					Log.Info("0.6.55 runaway: ped " + ped + " - hub says '" + above + "' but " + why + " - stale claim ignored, Hostage keeps control");
				}
				return null;
			}
		}
		catch
		{
		}
		return above;
	}

	private void HubResume(int ped, int myIntent, int byMod, int byIntent)
	{
		if (myIntent != 1)
		{
			return;
		}
		int now = Now;
		Hostage h = null;
		foreach (Hostage x in List)
		{
			if (x != null && x.Ped == ped && !x.Finished)
			{
				h = x;
				break;
			}
		}
		string by = KatHold.ModLabel(byMod) + " (" + KatHold.IntentLabel(byIntent) + ")";
		if (h == null)
		{
			Log.Info("hub resume: ped " + ped + " - " + by + " let go, not one of my captives (hands-up / pinned men stay with their own logic)");
		}
		else
		{
			if (N.IsDead(h.Ped) || h.State == HostageState.Dead || h.State == HostageState.Escaping || h.State == HostageState.Hanging)
			{
				return;
			}
			if (h.FallState == 3 || h.Downed)
			{
				_hubResumeUntil[ped] = now + KatHold.ResumeWindowMs;
				Log.Info(h.Label + ": hub resume - " + by + " let go; cuffed get-up as soon as he can stand (no extra wait), then back to " + h.OrderBeforeFall);
				return;
			}
			if (h.FallState != 0 || h.Grabbed || h.GettingUpUntil != 0 || h.MountHorse != 0)
			{
				Log.Info(h.Label + ": hub resume - " + by + " let go; he is busy (fall / grab / get-up / horse), his own upkeep carries on");
				return;
			}
			if (h.State != HostageState.Bound)
			{
				Log.Info(h.Label + ": hub resume - " + by + " let go; state " + h.State.ToString() + ", nothing to re-give");
				return;
			}
			try
			{
				if (N.IsRagdoll(h.Ped) || N.IsHogtied(h.Ped) || N.IsBeingGrappled(h.Ped) || N.IsOnMount(h.Ped) || N.IsPlayerCarryingOrPickingUp(h.Ped, N.PlayerPed()))
				{
					return;
				}
			}
			catch
			{
				return;
			}
			HostageOrder o = ((h.Order == HostageOrder.None || h.Order == HostageOrder.Mount || h.Order == HostageOrder.LieDown) ? HostageOrder.Stop : h.Order);
			h.Order = HostageOrder.None;
			ApplyOrder(h, o, silent: true);
			SoftOverlayAfterGetUp(h, now);
			Log.Info(h.Label + ": hub resume - " + by + " let go; order " + o.ToString() + " given again once, tied pose re-applied");
		}
	}

	private bool HubResumeFast(Hostage h, int now)
	{
		if (h == null || !_hubResumeUntil.TryGetValue(h.Ped, out var until))
		{
			return false;
		}
		if (now - until > 0)
		{
			_hubResumeUntil.Remove(h.Ped);
			return false;
		}
		return true;
	}

	private void EnterVanillaHogtie(Hostage h, int player, int now)
	{
		if (h == null || h.Finished)
		{
			return;
		}
		if (h.Grabbed)
		{
			h.Grabbed = false;
			try
			{
				EndGrabVisuals(h, player);
			}
			catch
			{
			}
			if (PlayerAnimWatchCore.Enabled)
			{
				try
				{
					ClearDragFlags(player, 0);
				}
				catch
				{
				}
			}
		}
		try
		{
			DeleteWristRope(h, "vanilla hogtie");
		}
		catch
		{
		}
		h.OverlayForceAt = 0;
		h.OverlayMisses = 0;
		h.GettingUpUntil = 0;
		h.CuffReapplyOff = true;
		h.HogtieWanted = false;
		h.PreferNativeHogtieRope = true;
		h.LieKoAt = 0;
		string was = h.State.ToString() + "/" + h.Order;
		h.VanillaHogtied = true;
		h.State = HostageState.Hogtied;
		h.Order = HostageOrder.LieDown;
		Log.Info("[HOGTIE] " + h.Label + " ped=" + h.Ped + " vanilla hogtie (was " + was + "): Hostage lets go - no re-cuff, no get-up, no Take hostage, KatHold released; back under Hostage only after the vanilla hogtie ends");
		try
		{
			Raise("state", h, "hogtied");
		}
		catch
		{
		}
	}

	private void RegisterDownHostage(int ped, Hostage h, bool hog)
	{
		if (h == null && !hog)
		{
			bool ko = false;
			string why = null;
			try
			{
				ko = WoundsCantStand(ped, out why) || N.IsDead(ped);
			}
			catch
			{
			}
			if (ko)
			{
				Hint("He's out cold - hogtie him first (vanilla), then hold G to take him.");
				Log.Info("[HOGTIE] Take hostage on limp ped " + ped + " refused: out cold (" + (why ?? "?") + ") - nothing written to a knocked-out body");
				return;
			}
		}
		if (h == null)
		{
			h = Track(ped, hog ? CaptureSource.Hogtie : CaptureSource.Downed, HostageState.Hogtied);
			if (h == null)
			{
				return;
			}
			try
			{
				Raise("captured", h, hog ? "hogtie" : "downed");
			}
			catch
			{
			}
		}
		h.VanillaHogtied = true;
		h.HogtieWanted = false;
		h.CuffReapplyOff = true;
		h.GettingUpUntil = 0;
		h.LieKoAt = 0;
		h.State = HostageState.Hogtied;
		h.Order = HostageOrder.LieDown;
		Log.Info("[HOGTIE] Take hostage on ped " + ped + " (" + (hog ? "hogtied" : "limp") + "): registered as " + h.Label + " only - he stays " + (hog ? "hogtied" : "down") + ", no get-up / re-cuff / untie / hands-up");
		Hint(h.Shown + " is your hostage - still " + (hog ? "hogtied" : "down") + ". Carry him to camp.");
		try
		{
			Raise("state", h, "hogtied");
		}
		catch
		{
		}
	}

	private static void HuvLog(string m)
	{
		try
		{
			Log.Info("[HOLDUPVAR] " + m);
		}
		catch
		{
		}
	}

	private bool HuvIsMember(int ped)
	{
		int now = Environment.TickCount;
		if (_huvIsMember == null && now - _huvMemberAt > 5000)
		{
			_huvMemberAt = now;
			try
			{
				_huvIsMember = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
			}
			catch
			{
			}
		}
		try
		{
			return _huvIsMember != null && _huvIsMember(ped);
		}
		catch
		{
			return false;
		}
	}

	private void HuvBegin(int now, int pl, string temper, bool law)
	{
		_huvPV = HoldUpVarCore.PV.None;
		_huvCV = HoldUpVarCore.CV.None;
		_huvShaken = false;
		_huvKneel = false;
		_huvEnd = 0;
		HuvCrewRelease("new hold-up");
		if (!HoldUpVarCore.Enabled)
		{
			return;
		}
		int i;
		if (_srOutcome == SrOutcome.Rob && !law)
		{
			int[] w = HoldUpVarCore.PlayerWeights(temper);
			int sum = w.Sum();
			_huvPV = HoldUpVarCore.PickPlayer(temper, (sum > 0) ? _rng.Next(sum) : 0, out i);
			HuvLog("YOU: " + _huvPV.ToString() + " (" + HoldUpVarCore.Label(_huvPV) + ") weights cleanout/cashonly/robbeat/tie/held=" + string.Join("/", w) + " temper=" + (string.IsNullOrEmpty(temper) ? "?" : temper));
		}
		if (law)
		{
			HuvLog("lawmen - your men are left alone (arrest / fine unchanged)");
		}
		else
		{
			if (!HoldUpVarCore.Crew)
			{
				return;
			}
			List<int> found = new List<int>();
			try
			{
				Vector3 me = N.Coords(pl);
				float r2 = HoldUpVarCore.CrewRadius * HoldUpVarCore.CrewRadius;
				Ped[] allPeds = World.GetAllPeds();
				for (i = 0; i < allPeds.Length; i++)
				{
					Ped p = allPeds[i];
					if (p == null)
					{
						continue;
					}
					int h = p.Handle;
					if (h == 0 || h == pl)
					{
						continue;
					}
					Vector3 vector = N.Coords(h);
					float dx = vector.X - me.X;
					float dy = vector.Y - me.Y;
					float dz = vector.Z - me.Z;
					if (dx * dx + dy * dy + dz * dz > r2 || !N.IsHuman(h) || N.IsDead(h) || _srMen.Any((SrMan m) => m.Ped == h) || !HuvIsMember(h) || WoundsOut(h, out var _))
					{
						continue;
					}
					try
					{
						if (KatHold.AboveMe(h, 1) != null)
						{
							continue;
						}
					}
					catch
					{
					}
					found.Add(h);
					if (found.Count >= Math.Max(1, HoldUpVarCore.CrewMax))
					{
						break;
					}
				}
			}
			catch (Exception ex)
			{
				HuvLog("crew scan failed: " + ex.Message);
			}
			int[] cw = HoldUpVarCore.CrewWeights(temper);
			int csum = cw.Sum();
			_huvCV = HoldUpVarCore.PickCrew(temper, (csum > 0) ? _rng.Next(csum) : 0, found.Count, law, out i);
			if (_huvCV == HoldUpVarCore.CV.None)
			{
				HuvLog("no crew men within " + HoldUpVarCore.CrewRadius.ToString("0") + " m");
				return;
			}
			foreach (int h2 in found)
			{
				_huvCrew.Add(new HuvMan
				{
					Ped = h2
				});
			}
			HuvLog("CREW: " + found.Count + " men " + _huvCV.ToString() + " (" + HoldUpVarCore.Label(_huvCV) + ") weights surrender/disarm/shakedown=" + string.Join("/", cw) + " peds [" + string.Join(",", found) + "]");
			HuvCrewTick(now, pl, force: true);
		}
	}

	private void HuvCrewTick(int now, int pl, bool force = false)
	{
		if (_huvCrew.Count == 0 || (!force && now - _huvCrewTickAt < 500))
		{
			return;
		}
		_huvCrewTickAt = now;
		int face = ((_srLeader != 0 && N.Exists(_srLeader)) ? _srLeader : pl);
		foreach (HuvMan i in _huvCrew)
		{
			if (!N.Exists(i.Ped) || N.IsDead(i.Ped))
			{
				continue;
			}
			try
			{
				if (N.IsOnMount(i.Ped))
				{
					if (now - i.NextAt >= 0)
					{
						N.DismountAnimal(i.Ped);
						i.NextAt = now + 2500;
					}
					continue;
				}
				bool fighting = false;
				bool moving = false;
				try
				{
					fighting = Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { i.Ped }) || N.IsInCombatWith(i.Ped, face);
				}
				catch
				{
				}
				try
				{
					moving = N.Speed(i.Ped) > 1.2f;
				}
				catch
				{
				}
				if (i.Issued && ((!fighting && !moving) || now - i.NextAt < 0))
				{
					continue;
				}
				if (_huvCV == HoldUpVarCore.CV.Disarm && !i.Dropped)
				{
					i.Dropped = true;
					bool had = N.HasWeaponInHand(i.Ped);
					if (had)
					{
						N.DropHeldWeapon(i.Ped);
					}
					HuvLog("DISARM crew ped " + i.Ped + (had ? ": dropped the gun in his hand (on the ground, vanilla pick-up)" : ": nothing in his hand"));
				}
				N.ClearTasks(i.Ped);
				if (N.HasWeaponInHand(i.Ped))
				{
					N.SetUnarmed(i.Ped, 2725352035u);
				}
				N.BlockEvents(i.Ped, on: true);
				N.HandsUp(i.Ped, -1, face);
				N.KeepTask(i.Ped, on: true);
				if (!i.Issued)
				{
					HuvLog("crew ped " + i.Ped + " hands up (" + HoldUpVarCore.Label(_huvCV) + ")");
				}
				i.Issued = true;
				i.NextAt = now + 1500;
			}
			catch (Exception ex)
			{
				LogRl("huv-crew", 5000, "[HOLDUPVAR] crew ped " + i.Ped + ": " + ex.Message);
			}
		}
	}

	private void HuvCrewRelease(string why)
	{
		if (_huvCrew.Count == 0)
		{
			return;
		}
		int j = 0;
		foreach (HuvMan i in _huvCrew)
		{
			if (N.Exists(i.Ped) && !N.IsDead(i.Ped))
			{
				try
				{
					N.KeepTask(i.Ped, on: false);
					N.BlockEvents(i.Ped, on: false);
					N.ClearTasks(i.Ped);
					j++;
				}
				catch
				{
				}
			}
		}
		_huvCrew.Clear();
		HuvLog("CREW released (" + why + ") - " + j + " men back to you");
	}

	private void HuvFillHeld(Dictionary<int, string> d)
	{
		foreach (HuvMan i in _huvCrew)
		{
			if (i.Ped != 0 && !d.ContainsKey(i.Ped) && N.Exists(i.Ped) && !N.IsDead(i.Ped))
			{
				d[i.Ped] = "held up by rivals (hold-up)";
			}
		}
	}

	private bool HuvHoldsPlayer()
	{
		if (HoldUpVarCore.Enabled)
		{
			return HoldUpVarCore.HoldsPlayer(_huvPV, _srStep);
		}
		return false;
	}

	private bool HuvHoldBreakable()
	{
		return _huvPV == HoldUpVarCore.PV.HeldBrief;
	}

	private string HuvTakeAll(int pl, out int take)
	{
		bool carry = RobCarryCore.Enabled;
		string goods = (carry ? RobCarryTake(pl, _srLeader, out take) : RobEverything(pl, out take));
		Log.Info("surrender: ROBBED cash took=" + take + " goods=[" + goods + "]" + (carry ? " (robber carries it)" : ""));
		return goods;
	}

	private int HuvTakePart(int pl)
	{
		int cash = 0;
		int take = 0;
		try
		{
			cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		take = HoldUpVarCore.PartCash(cash, HoldUpVarCore.CashOnlyPercent);
		if (take > 0)
		{
			bool ok = false;
			try
			{
				ok = Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { take });
			}
			catch
			{
			}
			if (!ok)
			{
				HuvLog("could not take $" + HoldUpVarCore.Dollars(take) + " (cash call failed) - you keep it");
				return 0;
			}
			if (RobCarryCore.Enabled)
			{
				RcAddCash(_srLeader, take, "part of your cash");
			}
		}
		HuvLog("TOOK part of your cash: $" + HoldUpVarCore.Dollars(take) + " of $" + HoldUpVarCore.Dollars(cash) + " (" + HoldUpVarCore.CashOnlyPercent + "%) - guns and valuables stay with you");
		return take;
	}

	private string HuvShakeDown(int pl)
	{
		if (_huvShaken || _huvCV != HoldUpVarCore.CV.ShakeDown || _huvCrew.Count == 0)
		{
			return "";
		}
		_huvShaken = true;
		int cash = 0;
		try
		{
			cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		List<HuvMan> men = _huvCrew.Where((HuvMan m) => N.Exists(m.Ped) && !N.IsDead(m.Ped)).ToList();
		List<int> pockets = HoldUpVarCore.Pockets(men.Count, cash, (int lo, int hi) => _rng.Next(lo, hi));
		int total = pockets.Sum();
		if (total <= 0)
		{
			HuvLog("SHAKEDOWN " + men.Count + " men: no money left to take");
			return "";
		}
		bool ok = false;
		try
		{
			ok = Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { total });
		}
		catch
		{
		}
		if (!ok)
		{
			HuvLog("SHAKEDOWN: cash call failed - nothing taken");
			return "";
		}
		if (RobCarryCore.Enabled)
		{
			RcAddCash(_srLeader, total, "your men's pockets");
		}
		for (int i = 0; i < men.Count; i++)
		{
			HuvLog("SHAKEDOWN crew ped " + men[i].Ped + ": $" + HoldUpVarCore.Dollars(pockets[i]));
		}
		HuvLog("SHAKEDOWN total $" + HoldUpVarCore.Dollars(total) + " from " + men.Count + " men" + (RobCarryCore.Enabled ? (" - carried by robber ped " + _srLeader) : " (RobCarry off: gone)"));
		return "$" + HoldUpVarCore.Dollars(total) + " off your men";
	}

	private static string HuvMoney(int cents)
	{
		return "$" + HoldUpVarCore.Dollars(cents);
	}

	private bool HuvRobStep(int now, int pl)
	{
		if (!HoldUpVarCore.Enabled)
		{
			return false;
		}
		switch (_huvPV)
		{
		case HoldUpVarCore.PV.CashOnly:
		{
			string crew3 = HuvShakeDown(pl);
			int take3 = HuvTakePart(pl);
			Hint(((take3 > 0) ? (Who + " took " + HuvMoney(take3) + " and let you go") : (Who + " found no cash and let you go")) + ((crew3.Length > 0) ? (", plus " + crew3) : "") + "." + ((take3 > 0 || crew3.Length > 0) ? " Kill him and loot his body to get it back." : ""));
			HuvLog("DONE " + _huvPV);
			Release(now, pl, "robbed and let go");
			return true;
		}
		case HoldUpVarCore.PV.RobBeat:
		{
			string crew2 = HuvShakeDown(pl);
			int take2;
			string goods = HuvTakeAll(pl, out take2);
			Hint(Who + " cleaned you out" + ((take2 > 0) ? (" (" + HuvMoney(take2) + ((goods.Length > 0) ? (", " + goods) : "") + ")") : ((goods.Length > 0) ? (" (" + goods + ")") : "")) + ((crew2.Length > 0) ? (" and took " + crew2) : "") + ". Now he's going to rough you up.");
			_srOutcome = SrOutcome.Beat;
			_srStep = 1;
			_srStepAt = now;
			try
			{
				Function.Call(2048242048576781881uL, _srLeader, pl, 0u, 0f, 1f, false, 0);
			}
			catch (Exception ex)
			{
				HuvLog("melee task failed: " + ex.Message);
			}
			HuvLog("ROBBED, now the beating (existing beat / knock-out)");
			return true;
		}
		case HoldUpVarCore.PV.TieLeave:
		{
			string crew = HuvShakeDown(pl);
			int take = HuvTakePart(pl);
			StopHandsUp(pl);
			HuvKneel(pl, first: true);
			_srStep = 3;
			_srStepAt = now;
			_huvEnd = now + HoldUpVarCore.TieMs;
			foreach (SrMan i in _srMen)
			{
				if (N.Exists(i.Ped) && !N.IsDead(i.Ped))
				{
					try
					{
						N.KeepTask(i.Ped, on: false);
						N.ClearTasks(i.Ped);
						N.BlockEvents(i.Ped, on: true);
						Function.Call(13518926983824632347uL, i.Ped, 10f, 10);
					}
					catch
					{
					}
				}
			}
			Hint(Who + ((take > 0) ? (" took " + HuvMoney(take)) : " found no cash") + ((crew.Length > 0) ? (" and " + crew) : "") + ", tied you up and left you on your knees." + ((take > 0 || crew.Length > 0) ? " Kill him and loot his body to get it back." : ""));
			HuvLog("TIED on your knees for " + HoldUpVarCore.TieMs + " ms - they walk off");
			return true;
		}
		case HoldUpVarCore.PV.HeldBrief:
			StopHandsUp(pl);
			HuvKneel(pl, first: true);
			_srStep = 4;
			_srStepAt = now;
			_huvEnd = now + HoldUpVarCore.HeldMs;
			try
			{
				N.KeepTask(_srLeader, on: false);
				N.ClearTasks(_srLeader);
				Function.Call(11192495582369525587uL, _srLeader, pl, -1, false, 0);
				N.KeepTask(_srLeader, on: true);
			}
			catch
			{
			}
			Hint(Who + " keeps you on your knees at gunpoint. Don't move.");
			HuvLog("HELD on your knees at gunpoint for " + HoldUpVarCore.HeldMs + " ms (firing / drawing / aiming breaks it)");
			return true;
		default:
			return false;
		}
	}

	private void HuvPhaseTick(int now, int pl)
	{
		if (_srStep != 3 && _srStep != 4)
		{
			return;
		}
		HuvKneel(pl, first: false);
		if (now - _huvEnd >= 0)
		{
			if (_srStep == 3)
			{
				HuvStopKneel(pl);
				Hint("You work the rope loose.");
				HuvLog("DONE TieLeave - rope worked loose");
				Release(now, pl, "tied and left");
				return;
			}
			if (_srLeader == 0 || !N.Exists(_srLeader) || N.IsDead(_srLeader))
			{
				HuvStopKneel(pl);
				Hint("The man holding you is down. Get up.");
				HuvLog("DONE HeldBrief - the man holding you is down, nothing taken");
				Release(now, pl, "the man holding you is down");
				return;
			}
			string crew = HuvShakeDown(pl);
			int take;
			string goods = HuvTakeAll(pl, out take);
			HuvStopKneel(pl);
			Hint((take > 0 || goods.Length > 0 || crew.Length > 0) ? (Who + " let you up and cleaned you out (" + ((take > 0) ? HuvMoney(take) : "") + ((take > 0 && goods.Length > 0) ? ", " : "") + goods + ((crew.Length > 0) ? (((take > 0 || goods.Length > 0) ? ", " : "") + crew) : "") + "). Kill him and loot his body to get it back.") : (Who + " let you up. You had nothing worth taking."));
			HuvLog("DONE HeldBrief");
			Release(now, pl, "held, then robbed");
		}
	}

	private void HuvKneel(int pl, bool first)
	{
		if (first)
		{
			_huvKneel = true;
			_huvAnimAt = 0;
		}
		if (!_huvKneel)
		{
			return;
		}
		int now = Environment.TickCount;
		if (!first && now - _huvAnimAt < 400)
		{
			return;
		}
		_huvAnimAt = now;
		try
		{
			if (!N.IsRagdoll(pl) && N.IsOnFoot(pl) && !N.PlayingAnim(pl, HoldUpVarCore.KneelDict, HoldUpVarCore.KneelClip))
			{
				if (!N.AnimDictLoaded(HoldUpVarCore.KneelDict))
				{
					N.RequestAnimDict(HoldUpVarCore.KneelDict);
				}
				else
				{
					N.PlayAnim(pl, HoldUpVarCore.KneelDict, HoldUpVarCore.KneelClip, -1, 1, null);
				}
			}
		}
		catch (Exception ex)
		{
			LogRl("huv-kneel", 5000, "[HOLDUPVAR] kneel: " + ex.Message);
		}
	}

	private void HuvStopKneel(int pl)
	{
		if (!_huvKneel)
		{
			return;
		}
		_huvKneel = false;
		try
		{
			if (N.PlayingAnim(pl, HoldUpVarCore.KneelDict, HoldUpVarCore.KneelClip))
			{
				N.StopAnim(pl, HoldUpVarCore.KneelDict, HoldUpVarCore.KneelClip);
			}
		}
		catch
		{
		}
	}

	private void HuvEnd(int pl, string why)
	{
		try
		{
			HuvStopKneel(pl);
		}
		catch
		{
		}
		HuvCrewRelease(why);
		if (_huvPV != 0)
		{
			HuvLog("hold-up over (" + why + ")");
		}
		_huvPV = HoldUpVarCore.PV.None;
		_huvCV = HoldUpVarCore.CV.None;
	}

	public HostageScript()
	{
		string how;
		string path = ResolveDir(out how);
		Log.FilePath = Path.Combine(path, "Hostage.log");
		Log.Reset();
		Log.Info("---- session start, log=" + Log.FilePath + " (dir from " + how + ")");
		Cfg = Config.Load(Path.Combine(path, "Hostage.ini"));
		try
		{
			if (Cfg.PromptDiag)
			{
				PromptDiag.Init(path, startOn: true, Cfg.DiagToggleKey, Cfg.DiagToggleNotify, Cfg.DiagMaxFileMB, Cfg.DiagFiles);
				Log.Info("diag log ON toggle=" + Cfg.DiagToggleKey.ToString() + " -> " + Path.Combine(path, "HostageDiag.log") + " (" + Cfg.DiagFiles + " x " + Cfg.DiagMaxFileMB + " MB rotation)");
			}
			else
			{
				Log.Info("diag log OFF (set [Diag] PromptDiag=true in Hostage.ini to enable)");
			}
		}
		catch
		{
		}
		try
		{
			KatKeys.LoadIni(Path.Combine(path, "Hostage.ini"), "Hostage", 60, Log.Info, PromptDraw.VarString, PromptDraw.KeyOf);
		}
		catch
		{
		}
		try
		{
			KatHold.LoadIni(Path.Combine(path, "Hostage.ini"), 1, "Hostage", Log.Info);
		}
		catch
		{
		}
		try
		{
			KatHold.OnResume(HubResume);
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
		Log.Info("Hostage mod v" + typeof(HostageScript).Assembly.GetName().Version?.ToString() + " loading. Enabled=" + Cfg.Enabled + " ini=" + Cfg.Path);
		if (!string.IsNullOrWhiteSpace(Cfg.DragForciblyInput) && string.Equals((Cfg.PromptGrabControl ?? "").Trim(), Cfg.DragForciblyInput.Trim(), StringComparison.OrdinalIgnoreCase))
		{
			Log.Info("Grab: PromptGrabControl matched DragForciblyInput (" + Cfg.DragForciblyInput + "); moving Grab and lead to INPUT_MELEE_GRAPPLE so both mods don't share a key.");
			Cfg.PromptGrabControl = "INPUT_MELEE_GRAPPLE";
		}
		if (!Cfg.UsePrompts)
		{
			Keys[] source = new Keys[12]
			{
				Keys.F3,
				Keys.F5,
				Keys.F7,
				Keys.F8,
				Keys.F9,
				Keys.F10,
				Keys.F11,
				Keys.Insert,
				Keys.End,
				Keys.X,
				Keys.Y,
				Keys.Q
			};
			Keys[] array = new Keys[2] { Cfg.CaptureKey, Cfg.MenuKey };
			for (int i = 0; i < array.Length; i++)
			{
				Keys value = array[i];
				if (source.Contains(value))
				{
					Log.Error("Key " + value.ToString() + " is used by another mod on this setup. Change it in Hostage.ini [Keys].");
				}
			}
		}
		if ((Cfg.KillSwitchCombo & Keys.KeyCode) == Keys.K && (Cfg.KillSwitchCombo & Keys.Control) != 0 && (Cfg.KillSwitchCombo & Keys.Shift) != 0)
		{
			Log.Error("KillSwitch Ctrl+Shift+K is TLIML's. Pick another combo in Hostage.ini [Controls].");
		}
		_menu = new Menu(this);
		if (Cfg.HoldUpEnabled)
		{
			try
			{
				HoldUpMgr = new HoldUp(this);
			}
			catch (Exception ex)
			{
				Log.Error("HoldUp init failed, vanilla hold-up only: " + ex);
				HoldUpMgr = null;
			}
		}
		if (Cfg.UsePrompts)
		{
			_prompts = new PromptControls(this);
		}
		Log.Info("Controls: hold-up=" + (Cfg.HoldUpEnabled ? Cfg.HoldUpControl : "off") + " options=" + Cfg.OptionControl + " " + (Cfg.UsePrompts ? ("game prompts (orders " + Cfg.PromptControl + ")") : ("keys Capture=" + Cfg.CaptureKey.ToString() + " Menu=" + Cfg.MenuKey)) + ", kill switch " + Cfg.KillSwitchCombo);
		_hanging = new Hanging(this);
		Runtime.Instance = this;
		HostageApi.MaxHostages = Cfg.MaxHostages;
		TickProf.CapMax = Cfg.MaxHostages;
		TickProf.Active = () => ActiveCount;
		TraitBus.Register(HoldUpMgr);
		HostageApi.HandlesProvider = () => (from h in List
			where !h.Finished && h.State != HostageState.Dead
			select h.Ped).ToArray();
		HostageApi.StateProvider = (int ped) => Find(ped)?.State ?? HostageState.None;
		HostageApi.OrderProvider = (int ped) => Find(ped)?.Order ?? HostageOrder.None;
		Bus.Install();
		KneelBusUp();
		try
		{
			EnsureCuffs();
		}
		catch (Exception exC)
		{
			Log.Error("cuffs init: " + exC.Message);
		}
		try
		{
			PersistInit();
		}
		catch (Exception exP)
		{
			Log.Error("persist init: " + exP.Message);
		}
		HostageApi.IsRunning = Cfg.Enabled;
		base.Tick += OnTick;
		base.KeyDown += OnKeyDown;
		base.Aborted += OnAborted;
	}

	internal Hostage Find(int ped)
	{
		foreach (Hostage item in List)
		{
			if (!item.Finished && item.Ped == ped)
			{
				return item;
			}
		}
		return null;
	}

	internal void Hint(string msg)
	{
		try
		{
			if (Cfg.ShowHints)
			{
				RDR2.UI.Screen.DisplaySubtitle(msg);
			}
		}
		catch
		{
		}
		Log.Dbg("hint: " + msg);
	}

	private static float Dist(Vector3 a, Vector3 b)
	{
		float num4 = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = a.Z - b.Z;
		return (float)Math.Sqrt(num4 * num4 + num2 * num2 + num3 * num3);
	}

	internal static float DistTo(int ped, Vector3 p)
	{
		return Dist(N.Coords(ped), p);
	}

	internal void Raise(string kind, Hostage h, string detail, int killer = 0, uint weapon = 0u)
	{
		Log.Info(kind + " " + ((h != null) ? (h.Label + " ped=" + h.Ped + " state=" + h.State.ToString() + " order=" + h.Order) : "") + " detail=" + detail);
		HostageEventArgs e = new HostageEventArgs
		{
			PedHandle = (h?.Ped ?? 0),
			State = (h?.State ?? HostageState.None),
			Source = (h?.Source ?? CaptureSource.Api),
			Detail = detail,
			KillerHandle = killer,
			WeaponHash = weapon,
			GameTimeMs = SafeNow()
		};
		HostageApi.Raise(kind, e);
	}

	internal void RaisePed(string kind, int ped, string how)
	{
		Hostage h = ((ped != 0) ? Find(ped) : null);
		if (h != null)
		{
			Raise(kind, h, how ?? "");
			return;
		}
		Log.Info(kind + " ped=" + ped + " detail=" + how);
		HostageApi.Raise(kind, new HostageEventArgs
		{
			PedHandle = ped,
			Detail = (how ?? ""),
			GameTimeMs = SafeNow()
		});
	}

	private int SafeNow()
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

	private bool CapturesBlocked(out string why)
	{
		why = null;
		if (ExternalBlock)
		{
			why = "Captures are blocked by another mod right now.";
			return true;
		}
		if (Cfg.BlockNewCapturesDuringMissions)
		{
			bool flag = false;
			try
			{
				flag = Game.IsMissionActive;
			}
			catch
			{
			}
			if (flag)
			{
				why = "Not during a story mission.";
				return true;
			}
		}
		return false;
	}

	private string ResolveDir(out string how)
	{
		try
		{
			string baseDirectory = base.BaseDirectory;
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
			string codeBase = typeof(HostageScript).Assembly.CodeBase;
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
			string text = Path.Combine(Directory.GetCurrentDirectory(), "scripts");
			if (Directory.Exists(text))
			{
				how = "cwd\\scripts";
				return text;
			}
		}
		catch
		{
		}
		try
		{
			string directoryName2 = Path.GetDirectoryName(typeof(HostageScript).Assembly.Location);
			if (!string.IsNullOrEmpty(directoryName2))
			{
				how = "Assembly.Location (shadow copy?)";
				return directoryName2;
			}
		}
		catch
		{
		}
		how = "fallback .";
		return ".";
	}

	private void OnTick(object sender, EventArgs e)
	{
		long t0 = TickProf.Begin();
		try
		{
			try
			{
				KatKeys.Tick();
			}
			catch
			{
			}
			try
			{
				N.HideHTick();
			}
			catch
			{
			}
			try
			{
				KatHold.Tick();
			}
			catch
			{
			}
			try
			{
				PlayerAnimWatchTick(Now);
			}
			catch (Exception exAw)
			{
				LogRl("animwatch-err", 10000, "[ANIMWATCH] tick: " + exAw.Message);
			}
			OnTickBody(sender, e);
		}
		finally
		{
			try
			{
				_prompts?.CycLineEnd();
			}
			catch
			{
			}
			try
			{
				PromptDiag.Frame(this);
			}
			catch
			{
			}
			TickProf.End(t0, "Hostage");
		}
	}

	private void OnTickBody(object sender, EventArgs e)
	{
		if (_killed || !Cfg.Enabled)
		{
			return;
		}
		try
		{
			if (Game.IsLoading || N.LoadingScreen())
			{
				return;
			}
			if (!_initDone)
			{
				_unarmed = N.Hash("WEAPON_UNARMED");
				_initDone = true;
			}
			if (_killRequested)
			{
				_killRequested = false;
				KillSwitch("key combo");
				return;
			}
			long ts = TickProf.Begin();
			TestCircleTick(Now);
			TestRobberTick(Now);
			LockOnTick(Now);
			ProcessApiQueue();
			while (_keyQueue.Count > 0)
			{
				HandleKey(_keyQueue.Dequeue());
			}
			int now = Now;
			ts = TickProf.Sec(0, ts);
			if (HoldUpMgr != null)
			{
				try
				{
					HoldUpMgr.Tick(now);
				}
				catch (Exception ex)
				{
					OnError("holdup", ex);
				}
				try
				{
					HoldUpMgr.CrewTick(now);
				}
				catch (Exception exCh)
				{
					LogRl("ch-err", 10000, "[CREWHOLDUP] tick: " + exCh.Message);
				}
				try
				{
					HoldUpMgr.DownedOverrideTick(now);
				}
				catch (Exception exDo)
				{
					LogRl("do-err", 10000, "[DOWNEDOVERRIDE] tick: " + exDo.Message);
				}
				try
				{
					HoldUpMgr.EventsTick(now);
				}
				catch (Exception exEv)
				{
					LogRl("ev-err", 10000, "[EVENT] tick: " + exEv.Message);
				}
				try
				{
					HoldUpMgr.AnimLogTick(now);
				}
				catch (Exception exAl)
				{
					LogRl("al-err", 10000, "[ANIMLOG] tick: " + exAl.Message);
				}
				try
				{
					HoldUpMgr.AssessTick(now);
				}
				catch (Exception exAs)
				{
					LogRl("as-err", 10000, "[ASSESS] tick: " + exAs.Message);
				}
				try
				{
					HoldUpMgr.PersonalityTick(now);
				}
				catch (Exception exPs)
				{
					LogRl("ps-err", 10000, "[PERSONALITY] tick: " + exPs.Message);
				}
				try
				{
					HoldUpMgr.RetreatTick0160(now);
				}
				catch (Exception exRt)
				{
					LogRl("rt-err", 10000, "[RETREAT] tick: " + exRt.Message);
				}
			}
			ts = TickProf.Sec(1, ts);
			if (_prompts != null)
			{
				_prompts.Tick(now);
			}
			ts = TickProf.Sec(2, ts);
			BlockForeignDragInput();
			PerFrameHostageGuard(now);
			try
			{
				GetUpGuard(now);
			}
			catch (Exception exG)
			{
				LogRl("getup-err", 10000, "get-up guard: " + exG.Message);
			}
			try
			{
				RestrainedMeleeGuard(now);
			}
			catch (Exception exM)
			{
				LogRl("nomelee-err", 10000, "restrained no-melee: " + exM.Message);
			}
			RepairCattlemanOnce(now);
			ts = TickProf.Sec(3, ts);
			try
			{
				CuffFrame(now);
			}
			catch
			{
			}
			ts = TickProf.Sec(4, ts);
			try
			{
				DisarmTick(now);
			}
			catch (Exception exD)
			{
				Log.Error("disarm tick: " + exD.Message);
				_dsPed = 0;
			}
			ts = TickProf.Sec(5, ts);
			try
			{
				UnhorseTick(now);
			}
			catch (Exception exU)
			{
				Log.Error("unhorse tick: " + exU.Message);
			}
			ts = TickProf.Sec(6, ts);
			try
			{
				RobTick(now);
			}
			catch (Exception ex2)
			{
				Log.Error("rob tick: " + ex2.Message);
			}
			ts = TickProf.Sec(7, ts);
			try
			{
				SurrenderTick(now);
			}
			catch (Exception ex4)
			{
				LogRl("surrender-err", 5000, "surrender tick: " + ex4);
			}
			try
			{
				RobCarryTick(now);
			}
			catch (Exception exRc)
			{
				LogRl("robcarry-err", 5000, "[ROBCARRY] tick: " + exRc.Message);
			}
			ts = TickProf.Sec(8, ts);
			try
			{
				PinTick(now);
			}
			catch (Exception ex5)
			{
				LogRl("pin-err", 5000, "pin tick: " + ex5);
			}
			ts = TickProf.Sec(9, ts);
			try
			{
				HeldBusTick(now);
			}
			catch (Exception exH)
			{
				LogRl("heldbus-err", 10000, "held bus: " + exH.Message);
			}
			ts = TickProf.Sec(10, ts);
			try
			{
				BeatTick(now);
			}
			catch (Exception exB)
			{
				LogRl("beat-err", 10000, "beat-down: " + exB.Message);
			}
			ts = TickProf.Sec(11, ts);
			try
			{
				InterrogatePump(now);
			}
			catch (Exception ex6)
			{
				LogRl("interro-err", 5000, "interrogate pump: " + ex6);
			}
			ts = TickProf.Sec(12, ts);
			try
			{
				PickupRetryTick(now);
			}
			catch
			{
			}
			ts = TickProf.Sec(13, ts);
			if (now >= _nextLogic || now < _lastLogic)
			{
				int num = ((_lastLogic == 0) ? Cfg.LogicIntervalMs : (now - _lastLogic));
				if (num < 0 || num > 2000)
				{
					num = Cfg.LogicIntervalMs;
				}
				_lastLogic = now;
				_nextLogic = now + Cfg.LogicIntervalMs;
				Logic(now, num);
			}
			TickProf.Sec(14, ts);
			_consecutiveErrors = 0;
		}
		catch (Exception ex3)
		{
			OnError("tick", ex3);
		}
		finally
		{
			try
			{
				if (!_killed && Cfg.Enabled && !Game.IsLoading && !N.LoadingScreen())
				{
					long td = TickProf.Begin();
					Gfx.Begin();
					if (_menu != null && _menu.Open)
					{
						_menu.Tick(Now);
						_menu.Draw();
					}
					try
					{
						CuffTuneDraw();
					}
					catch
					{
					}
					TickProf.Sec(15, td);
				}
			}
			catch (Exception exUi)
			{
				OnError("draw", exUi);
			}
		}
	}

	private void OnError(string where, Exception ex)
	{
		_consecutiveErrors++;
		Log.Error(where + ": " + ex);
		if (_consecutiveErrors >= Cfg.MaxErrorsBeforeKill)
		{
			Log.Error("Too many consecutive errors, engaging kill switch.");
			KillSwitch("errors");
		}
	}

	private void ProcessApiQueue()
	{
		Action[] array = null;
		lock (HostageApi.Lock)
		{
			if (HostageApi.Pending.Count > 0)
			{
				array = HostageApi.Pending.ToArray();
				HostageApi.Pending.Clear();
			}
		}
		if (array == null)
		{
			return;
		}
		Action[] array2 = array;
		foreach (Action action in array2)
		{
			try
			{
				action();
			}
			catch (Exception ex)
			{
				Log.Error("API command failed: " + ex);
			}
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
			if (Cfg.Enabled && e.KeyCode == (Cfg.SurrenderKey & Keys.KeyCode) && !e.Control && !e.Shift && !e.Alt)
			{
				int t = Environment.TickCount;
				int last = SrEvtLastRaw;
				SrEvtLastRaw = t;
				if (last == int.MinValue || t - last > 400 || t < last)
				{
					SrEvtAt = t;
					SrEvtPending = true;
				}
			}
		}
		catch
		{
		}
		if (!_killed && Cfg.Enabled)
		{
			if (e.KeyData == Cfg.KillSwitchCombo)
			{
				_killRequested = true;
			}
			else if (e.KeyData == Cfg.TestCircleCombo)
			{
				TestCircleKey(e);
			}
			else if (e.KeyData == Cfg.SpawnRobberCombo)
			{
				TestRobberKey(e);
			}
			else if ((!Cfg.CuffTuneKeys || !CuffTuneKey(e)) && !Cfg.UsePrompts && !e.Control && !e.Alt && _keyQueue.Count < 16)
			{
				_keyQueue.Enqueue(e.KeyCode);
			}
		}
	}

	private void HandleKey(Keys k)
	{
		try
		{
			if (!_menu.Open || !_menu.HandleKey(k))
			{
				if (k == Cfg.CaptureKey)
				{
					OnCaptureKey();
				}
				else if (k == Cfg.MenuKey)
				{
					_menu.Toggle();
				}
			}
		}
		catch (Exception ex)
		{
			OnError("key " + k, ex);
		}
	}

	private void Logic(int now, int dt)
	{
		int num = N.PlayerPed();
		if (num == 0 || !N.Exists(num))
		{
			return;
		}
		try
		{
			PersistTick(num, now);
		}
		catch (Exception exP)
		{
			Log.Error("persist tick: " + exP.Message);
		}
		if (N.IsDead(num))
		{
			if (Cfg.ReleaseAllOnPlayerDeath && ActiveCount > 0)
			{
				ReleaseAll("player_died", flee: true, includeBodies: false);
			}
			if (_menu.Open)
			{
				_menu.Close();
			}
			return;
		}
		CheckArmedRearGrab(num);
		CuffBodiesTick(now);
		if (List.Count == 0)
		{
			return;
		}
		try
		{
			LeadCampTick(num, now);
		}
		catch (Exception exLc)
		{
			LogRl("lc-err", 10000, "[LEADCAMP] tick: " + exLc.Message);
		}
		if (Cfg.EscapeEnabled && Cfg.AlliesTriggerEscape && now >= _nextAllyScan && List.Any((Hostage h) => !h.Finished && (h.State == HostageState.Bound || h.State == HostageState.Surrendered)))
		{
			_nextAllyScan = now + Cfg.AllyScanIntervalMs;
			ScanAllies();
		}
		Vector3 ppos = N.Coords(num);
		Vector3 camPos = N.CamCoord();
		Vector3 camFwd = CamForward();
		Hostage[] array = List.ToArray();
		foreach (Hostage hostage in array)
		{
			if (hostage.Finished)
			{
				continue;
			}
			try
			{
				Update(hostage, num, ppos, camPos, camFwd, now, dt);
			}
			catch (Exception ex)
			{
				Log.Error("update " + hostage.Label + ": " + ex);
				_consecutiveErrors++;
				if (_consecutiveErrors >= Cfg.MaxErrorsBeforeKill)
				{
					KillSwitch("errors");
					return;
				}
			}
		}
		List.RemoveAll((Hostage h) => h.Finished);
		if (_menu.Open && _menu.Selected != null && _menu.Selected.Finished)
		{
			_menu.Reselect();
		}
	}

	private static Vector3 CamForward()
	{
		Vector3 vector = N.CamRot();
		double num = (double)vector.X * Math.PI / 180.0;
		double num2 = (double)vector.Z * Math.PI / 180.0;
		return new Vector3((float)((0.0 - Math.Sin(num2)) * Math.Cos(num)), (float)(Math.Cos(num2) * Math.Cos(num)), (float)Math.Sin(num));
	}

	private void Update(Hostage h, int player, Vector3 ppos, Vector3 camPos, Vector3 camFwd, int now, int dt)
	{
		if (!N.Exists(h.Ped))
		{
			if (h.Grabbed)
			{
				N.StopAnim(player, (h.GrabMode == "shoot") ? "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker" : GrabAttackerDict, "idle");
				N.StopAnim(player, GrabAttackerDict, "walk_fwd");
				if (PlayerAnimWatchCore.Enabled)
				{
					N.StopAnim(player, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker", "walk_fwd");
					ClearDragFlags(player, 0);
				}
				h.Grabbed = false;
			}
			ClearHostageBlip(h);
			if (h.MetalCuffs)
			{
				RemoveMetalCuffs(h, returnPair: false, "despawned");
			}
			if (h.WristRope != 0 || h.PhysRope != 0)
			{
				DeleteWristRope(h, "despawned");
			}
			if (h.State != HostageState.Dead)
			{
				PersistOnDespawn(h);
				Raise("released", h, "despawned");
			}
			_hanging.Cleanup(h);
			h.Finished = true;
			return;
		}
		if (h.State == HostageState.Dead)
		{
			if (false)
			{
				if (now >= h.DownCuffAt)
				{
					h.DownCuffAt = now + 1000;
					try
					{
						if (h.NativeCuffed)
						{
							N.EnableHandcuffs(h.Ped, on: true);
						}
					}
					catch
					{
					}
				}
				if (h.WristRope != 0 && N.Exists(h.WristRope))
				{
					PositionWristRope(h, h.WristRope);
				}
			}
			else
			{
				if (h.WristRope != 0 || h.PhysRope != 0)
				{
					DeleteWristRope(h, "dead body cleanup");
				}
				if (h.RopeId != 0 && (now - h.DeadAt > Cfg.HangBodySeconds * 1000 || DistTo(h.Ped, ppos) > Cfg.HangCleanupDistance))
				{
					_hanging.Cleanup(h);
				}
				if (h.RopeId == 0 && h.AnchorObj == 0)
				{
					Forget(h);
					h.Finished = true;
				}
			}
			return;
		}
		if (h.Grabbed && (N.IsDead(h.Ped) || (h.State != HostageState.Surrendered && h.State != HostageState.Bound)))
		{
			h.Grabbed = false;
			EndGrabVisuals(h, player);
			if (PlayerAnimWatchCore.Enabled)
			{
				ClearDragFlags(player, 0);
			}
			Log.Info(h.Label + ": GRAB end (dead / state " + h.State.ToString() + ")");
		}
		if (N.IsDead(h.Ped))
		{
			ClearHostageBlip(h);
			h.DiedTied = h.NativeCuffed || h.WristRope != 0 || h.State == HostageState.Bound || h.State == HostageState.Escaping;
			try
			{
				if (h.NativeCuffed)
				{
					N.EnableHandcuffs(h.Ped, on: false);
					N.UncuffPed(h.Ped);
				}
			}
			catch
			{
			}
			DeletePhysRope(h, "died");
			DeleteWristRope(h, "died");
			if (h.DiedTied)
			{
				Log.Info(h.Label + ": died tied - cuffs / rope off, the body is vanilla (pick up / loot)");
			}
			OnCuffedDied(h);
			OnHostageDied(h, player, now);
			return;
		}
		bool hogNow = false;
		bool hogBeing = false;
		try
		{
			hogNow = N.IsHogtied(h.Ped);
			hogBeing = N.IsBeingHogtied(h.Ped);
		}
		catch
		{
		}
		if (HogtieTerminalCore.HandsOffWhileTying(HogtieTerminalCore.Enabled, hogBeing, dead: false))
		{
			return;
		}
		if (HogtieTerminalCore.GoTerminal(HogtieTerminalCore.Enabled, h.State == HostageState.Hogtied, hogNow, hogBeing, dead: false))
		{
			EnterVanillaHogtie(h, player, now);
			return;
		}
		TickCuffs(h, now);
		if (N.IsPlayerCarryingOrPickingUp(h.Ped, player))
		{
			if (h.WristRope != 0 || h.PhysRope != 0)
			{
				DeleteWristRope(h, "carried");
			}
			StripLassoObjects(h.Ped, "carried");
			if (N.HasWeaponInHand(h.Ped))
			{
				N.DropHeldWeapon(h.Ped);
			}
			return;
		}
		if (Cfg.YieldToWoundsCollapse && WoundsSinking(h, now))
		{
			if (h.WoundsSinking)
			{
				return;
			}
			h.WoundsSinking = true;
			if (h.Grabbed)
			{
				h.Grabbed = false;
				EndGrabVisuals(h, player);
				if (PlayerAnimWatchCore.Enabled)
				{
					ClearDragFlags(player, 0);
				}
			}
			DeletePhysRope(h, "Wounds collapse");
			StopOverlay(h, "Wounds collapse");
			try
			{
				N.KeepTask(h.Ped, on: false);
			}
			catch
			{
			}
			Log.Info(h.Label + ": Wounds staged collapse (class III bleed-out) - standing lock released, he bends, stumbles, kneels and goes down");
			return;
		}
		if (h.WoundsSinking)
		{
			h.WoundsSinking = false;
			Log.Info(h.Label + ": Wounds collapse sequence over - normal handling again");
		}
		if (N.HasRealWeaponInHand(h.Ped, out var heldW) && (heldW != h.DropFailHash || h.DropFails < 3))
		{
			N.DropHeldWeapon(h.Ped);
			uint after = 0u;
			bool still = N.HasRealWeaponInHand(h.Ped, out after);
			if (still && after == heldW)
			{
				if (h.DropFailHash != heldW)
				{
					h.DropFailHash = heldW;
					h.DropFails = 0;
				}
				h.DropFails++;
			}
			LogRl("drop-hand-" + h.Ped, 2000, h.Label + ": dropped a weapon still in his hand (0x" + heldW.ToString("X8") + (still ? (", still held 0x" + after.ToString("X8") + " try " + h.DropFails) : "") + ")");
		}
		if (h.MapBlip == 0 && (h.State == HostageState.Surrendered || h.State == HostageState.Bound || h.State == HostageState.Hogtied))
		{
			h.MapBlip = N.AddHostageBlip(h.Ped);
		}
		SyncWristRope(h, now);
		SyncPhysRope(h, now);
		UpdateDisarm(h, player, now);
		WalkIntoNudge(h, player, ppos, now);
		RunawayFleeGuard(h, now);
		if (h.ShoveUntil != 0)
		{
			if (now < h.ShoveUntil && RunawayShoveKeep(h, now))
			{
				return;
			}
			h.ShoveUntil = 0;
			h.ShoveStartAt = 0;
			h.ShoveEndedAt = ((now == 0) ? 1 : now);
			h.BumpReissues = 0;
			try
			{
				N.ReleasePlayerControl();
			}
			catch
			{
			}
			if (N.Exists(h.Ped) && !N.IsDead(h.Ped))
			{
				if (h.State == HostageState.Bound)
				{
					if (h.NativeCuffed && !N.IsCuffed(h.Ped))
					{
						Recuff(h, "after shove");
					}
					if (LieDownCore.RestoreLieDownNotStop(LieDownCore.Enabled, h.Order == HostageOrder.LieDown))
					{
						KeepLieDownStay(h, now);
					}
					else if (LeadFollowCore.RestoreFollowNotStop(LeadFollowCore.KeepFollowOnBump, h.Order == HostageOrder.Follow))
					{
						ApplyOrder(h, HostageOrder.Follow, silent: true);
						h.OverlayForceAt = now;
						LcLog(LeadFollowCore.BumpLog(h.Label, "Follow"));
					}
					else
					{
						ApplyOrder(h, HostageOrder.Stop, silent: true);
						h.OverlayForceAt = now;
					}
				}
				else
				{
					N.HandsUp(h.Ped, -1, player);
				}
			}
		}
		if (h.State == HostageState.Surrendered && SurrenderGroupCore.Enabled && now - h.SgAt >= 0)
		{
			h.SgAt = now + SurrenderGroupCore.RecheckMs;
			try
			{
				HoldUpMgr.SgForHostage(h.Ped, "tracked hands-up man");
			}
			catch
			{
			}
		}
		float num = DistTo(h.Ped, ppos);
		bool flag = N.IsAimingAt(h.Ped);
		switch (h.State)
		{
		case HostageState.Surrendered:
			if (!GrabMaintenance(h, now, player, num))
			{
				if (Cfg.AutoTieOnApproach && num <= Cfg.TieDistance)
				{
					Bind(h, now);
				}
				else
				{
					EscapeCheck(h, dt, num, camPos, camFwd, flag);
				}
			}
			break;
		case HostageState.Bound:
			if (N.IsPedInWrithe(h.Ped) || N.IsFatallyInjured(h.Ped) || N.IsIncapacitated(h.Ped))
			{
				KeepTiedWhileDown(h, now, N.IsPedInWrithe(h.Ped) ? "writhing" : (N.IsFatallyInjured(h.Ped) ? "fatally injured" : "incapacitated"));
				break;
			}
			TickGetUp(h, now);
			if (GrabMaintenance(h, now, player, num) || FallMaintenance(h, now))
			{
				break;
			}
			LockRestraint(h, now, num, flag, player);
			if (h.State != HostageState.Bound)
			{
				break;
			}
			if (h.Order == HostageOrder.LieDown)
			{
				KeepLyingDown(h, now);
				break;
			}
			PendingAnim(h, now);
			MaintainOverlay(h, now);
			MountMaintenance(h, now);
			if (h.Order != HostageOrder.Mount || !N.IsOnMount(h.Ped))
			{
				EscapeCheck(h, dt, num, camPos, camFwd, flag);
			}
			break;
		case HostageState.Hogtied:
			if (h.HogtieWanted)
			{
				if (now >= h.VerifyHogtieAt)
				{
					VerifyHogtie(h, now);
				}
			}
			else
			{
				if (N.IsHogtied(h.Ped) || N.IsBeingHogtied(h.Ped) || N.IsRagdoll(h.Ped) || StillCarriedOrTied(h.Ped))
				{
					break;
				}
				if (HogtieTerminalCore.ReleaseOnExit(HogtieTerminalCore.Enabled, h.VanillaHogtied))
				{
					Log.Info("[HOGTIE] " + h.Label + " ped=" + h.Ped + " out of the vanilla hogtie (cut loose / broke free) - Hostage lets him go like the base game, no re-tie");
					bool downNow = false;
					try
					{
						downNow = WoundsCantStand(h.Ped, out var _);
					}
					catch
					{
					}
					if (!downNow)
					{
						Unrestrain(h, flee: false);
					}
					Raise("released", h, "hogtie_ended");
					PersistForget(h, "hogtie_ended");
					h.Finished = true;
				}
				else
				{
					if (h.VanillaHogtied)
					{
						h.VanillaHogtied = false;
						h.CuffReapplyOff = false;
						Log.Info("[HOGTIE] " + h.Label + " ped=" + h.Ped + " out of the vanilla hogtie - Hostage handles him again (ResumeAsHostage)");
					}
					if (flag || num <= Cfg.EscapeSafeDistance || h.MetalCuffs)
					{
						Log.Info(h.Label + ": came out of the hogtie " + (h.MetalCuffs ? "(still in metal cuffs)" : "next to you") + ", hands tied instead of escaping");
						Bind(h, now);
					}
					else
					{
						StartEscape(h, player, "broke_free");
					}
				}
			}
			break;
		case HostageState.Escaping:
			LockRestraint(h, now, num, flag, player);
			MaintainOverlay(h, now);
			if (num <= Cfg.EscapeSafeDistance)
			{
				Log.Info(h.Label + ": caught (within " + Cfg.EscapeSafeDistance + " m)");
				Recapture(h, player);
			}
			else if (num > Cfg.EscapeLostDistance)
			{
				Raise("escaped", h, h.EscapeReason ?? "escaped");
				if (h.MetalCuffs)
				{
					h.CuffsStay = true;
				}
				Unrestrain(h, flee: false);
				Raise("released", h, "escaped");
				PersistForget(h, "escaped");
				h.Finished = true;
				Hint(h.Shown + " got away.");
			}
			else
			{
				if (flag && num <= Cfg.HoldUpRange)
				{
					h.AimMs += dt;
				}
				else
				{
					h.AimMs = 0f;
				}
				if (h.AimMs >= Cfg.RecaptureAimSeconds * 1000f)
				{
					Recapture(h, player);
				}
			}
			break;
		case HostageState.Hanging:
			_hanging.Update(h, player, now);
			break;
		}
	}

	private static bool StillCarriedOrTied(int ped)
	{
		int num = N.CarriableState(ped);
		if (num != 0 && num != 10)
		{
			return num != 11;
		}
		return false;
	}

	private void OnCaptureKey()
	{
		int num = N.PlayerPed();
		if (N.IsDead(num))
		{
			return;
		}
		Vector3 vector = N.Coords(num);
		foreach (Hostage item in List)
		{
			if (!item.Finished && item.State == HostageState.Surrendered && DistTo(item.Ped, vector) <= Cfg.TieDistance)
			{
				Bind(item, Now);
				return;
			}
		}
		if (CapturesBlocked(out var why))
		{
			Hint(why);
			return;
		}
		int num2 = PickTarget(num, vector);
		if (num2 == 0)
		{
			Hint("Aim at someone, or stand over a hogtied or downed man.");
			return;
		}
		Hostage hostage = Find(num2);
		string reason;
		if (hostage != null)
		{
			_menu.OpenFor(hostage);
		}
		else if (ActiveCount >= Cfg.MaxHostages)
		{
			Hint("You can't handle more than " + Cfg.MaxHostages + " hostages.");
		}
		else if (!TryCaptureFresh(num2, num, vector, fromApi: false, out reason))
		{
			Hint(reason);
		}
	}

	private int PickTarget(int player, Vector3 ppos)
	{
		try
		{
			int num = AimScan.Find(player, ppos, Cfg.HoldUpRange, Now, Cfg.UseFreeAimNative);
			if (num != 0 && num != player && N.IsPed(num) && N.IsHuman(num))
			{
				return num;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("aim pick failed: " + ex.Message);
		}
		int result = 0;
		float num2 = Cfg.ProximityCaptureRadius;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle != 0 && handle != player)
			{
				float num3 = DistTo(handle, ppos);
				if (!(num3 > num2) && N.IsHuman(handle) && !N.IsPlayerPed(handle) && !N.IsDead(handle))
				{
					result = handle;
					num2 = num3;
				}
			}
		}
		return result;
	}

	private bool TryCaptureFresh(int ped, int player, Vector3 ppos, bool fromApi, out string reason)
	{
		reason = null;
		if (!N.Exists(ped) || !N.IsPed(ped) || !N.IsHuman(ped) || N.IsPlayerPed(ped))
		{
			reason = "Not a valid target.";
			return false;
		}
		if (N.IsDead(ped))
		{
			reason = "He's dead.";
			return false;
		}
		if (N.IsOnMount(ped))
		{
			reason = "Get him off his horse first.";
			return false;
		}
		if (N.IsPlayerCarryingOrPickingUp(ped, player))
		{
			reason = "Put him down first.";
			return false;
		}
		if (Cfg.BlockArmedCapture && N.HasWeaponInHand(ped) && !N.IsHogtied(ped) && !N.IsPedInWrithe(ped))
		{
			reason = "He's still armed - make him drop it / disarm him";
			return false;
		}
		if (N.IsHogtied(ped) || N.IsBeingHogtied(ped))
		{
			if (!Cfg.AllowHogtiedCapture && !fromApi)
			{
				reason = "Hogtied capture is disabled in Hostage.ini.";
				return false;
			}
			Hostage hostage = Track(ped, CaptureSource.Hogtie, HostageState.Hogtied);
			if (Cfg.HogtieNeverEscapes)
			{
				N.SetHogtieEscapeTimer(ped, -1f);
			}
			Raise("captured", hostage, "hogtie");
			Hint(hostage.Shown + " taken (hogtied). " + MenuHint());
			return true;
		}
		if (N.IsPedInWrithe(ped) || (Cfg.DownedAcceptInjuredRagdoll && N.IsRagdoll(ped) && N.Health(ped) > 0))
		{
			if (!Cfg.AllowDownedCapture && !fromApi)
			{
				reason = "Downed capture is disabled in Hostage.ini.";
				return false;
			}
			if (N.IsFatallyInjured(ped))
			{
				reason = "He's too far gone.";
				return false;
			}
			Hostage hostage2 = Track(ped, CaptureSource.Downed, HostageState.Hogtied);
			StartDownedHogtie(hostage2, Now);
			Raise("captured", hostage2, "downed");
			Hint(hostage2.Shown + ": tying him up where he lies.");
			return true;
		}
		if (!fromApi)
		{
			if (!N.IsAimingAt(ped))
			{
				reason = "Hold him up first: aim your gun at him.";
				return false;
			}
			if (DistTo(ped, ppos) > Cfg.HoldUpRange)
			{
				reason = "Too far. Get closer.";
				return false;
			}
			if (Cfg.RequireSurrender)
			{
				bool num = N.IsInCombatWith(ped, player);
				bool flag = N.IsIntimidated(ped);
				if (num && !flag && (!HandsUpCombat0135.Enabled || HoldUpMgr == null || !HoldUpMgr.IsSurrendered(ped)))
				{
					reason = "He won't give up. Wound him or hogtie him.";
					return false;
				}
			}
		}
		Hostage hostage3 = Track(ped, fromApi ? CaptureSource.Api : CaptureSource.HoldUp, HostageState.Surrendered);
		N.ClearTasks(ped);
		N.HandsUp(ped, -1, player);
		Raise("captured", hostage3, fromApi ? "api" : "holdup");
		Hint(hostage3.Shown + " has his hands up. " + TieHint());
		return true;
	}

	private string MenuHint()
	{
		if (!Cfg.UsePrompts)
		{
			return "Press " + Cfg.MenuKey.ToString() + " for orders.";
		}
		return "";
	}

	private string TieHint()
	{
		if (!Cfg.UsePrompts)
		{
			return "Walk up and press " + Cfg.CaptureKey.ToString() + " to tie his hands.";
		}
		return "";
	}

	internal bool CanStartCaptureSilently()
	{
		string why;
		if (!_killed && ActiveCount < Cfg.MaxHostages)
		{
			return !CapturesBlocked(out why);
		}
		return false;
	}

	internal bool HoldUpAllowed()
	{
		string why;
		if (!_killed && Cfg.Enabled)
		{
			return !CapturesBlocked(out why);
		}
		return false;
	}

	internal void TakeSurrendered(int ped, bool tie)
	{
		if (_killed || !N.Exists(ped) || N.IsDead(ped))
		{
			return;
		}
		int num = N.PlayerPed();
		if (N.IsDead(num))
		{
			return;
		}
		Hostage hostage = Find(ped);
		if (hostage != null)
		{
			if (tie && hostage.State == HostageState.Surrendered)
			{
				Bind(hostage, Now);
			}
			return;
		}
		if (CapturesBlocked(out var why))
		{
			Hint(why);
			return;
		}
		if (Cfg.BlockArmedCapture && N.HasWeaponInHand(ped))
		{
			Hint("He's still armed - make him drop it / disarm him");
			return;
		}
		if (ActiveCount >= Cfg.MaxHostages)
		{
			Hint("You can't handle more than " + Cfg.MaxHostages + " hostages.");
			return;
		}
		bool flag = N.IsIntimidated(ped);
		Hostage hostage2 = Track(ped, CaptureSource.HoldUp, HostageState.Surrendered);
		if (!flag)
		{
			N.HandsUp(ped, -1, num);
		}
		if (HoldUpMgr != null)
		{
			HoldUpMgr.Forget(ped);
		}
		Raise("captured", hostage2, "holdup");
		Log.Info("TakeSurrendered ped=" + ped + " tie=" + tie + " intimidated=" + flag);
		if (tie && DistTo(ped, N.Coords(num)) <= Cfg.TieDistance + 0.5f)
		{
			Bind(hostage2, Now);
		}
		else
		{
			Hint(hostage2.Shown + " is your hostage. " + TieHint());
		}
	}

	internal void TakeHogtiedAsHostage(int ped)
	{
		if (_killed || ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			return;
		}
		int player = N.PlayerPed();
		if (N.IsDead(player))
		{
			return;
		}
		if (N.IsPlayerCarryingOrPickingUp(ped, player) || N.IsCarryingSomething(player))
		{
			Hint("Put him down first.");
			N.ReleasePlayerControl();
			return;
		}
		Hostage h = Find(ped);
		bool hog = false;
		try
		{
			hog = N.IsHogtied(ped) || N.IsBeingHogtied(ped) || (h != null && h.State == HostageState.Hogtied);
		}
		catch
		{
		}
		if (HogtieTerminalCore.RegisterOnly(HogtieTerminalCore.Enabled))
		{
			RegisterDownHostage(ped, h, hog);
			return;
		}
		if (h == null)
		{
			CaptureFromPrompt(ped, tieNow: false);
			h = Find(ped);
		}
		if (h == null || (!hog && h.State != HostageState.Hogtied))
		{
			return;
		}
		Bind(h, Now);
		if (!Cfg.GrabEnabled || h.GettingUpUntil != 0 || h.State != HostageState.Bound || N.IsHogtied(h.Ped))
		{
			return;
		}
		try
		{
			StartGrab(h);
		}
		catch
		{
		}
	}

	internal void CaptureFromPrompt(int ped, bool tieNow)
	{
		if (_killed || !N.Exists(ped))
		{
			return;
		}
		int num = N.PlayerPed();
		if (N.IsDead(num))
		{
			return;
		}
		if (N.IsPlayerCarryingOrPickingUp(ped, num))
		{
			Hint("Put him down first.");
			N.ReleasePlayerControl();
			return;
		}
		if (Cfg.BlockArmedCapture && N.HasWeaponInHand(ped))
		{
			Hint("He's still armed - make him drop it / disarm him");
			return;
		}
		Hostage hostage = Find(ped);
		if (hostage != null)
		{
			if (hostage.State == HostageState.Surrendered)
			{
				Bind(hostage, Now);
			}
			return;
		}
		if (CapturesBlocked(out var why))
		{
			Hint(why);
			return;
		}
		if (ActiveCount >= Cfg.MaxHostages)
		{
			Hint("You can't handle more than " + Cfg.MaxHostages + " hostages.");
			return;
		}
		if (!TryCaptureFresh(ped, num, N.Coords(num), fromApi: false, out var reason))
		{
			Hint(reason);
			return;
		}
		Hostage hostage2 = Find(ped);
		if (tieNow && hostage2 != null && hostage2.State == HostageState.Surrendered && DistTo(ped, N.Coords(num)) <= Cfg.TieDistance + 0.5f)
		{
			Bind(hostage2, Now);
		}
	}

	private Hostage Track(int ped, CaptureSource src, HostageState state)
	{
		Hostage hostage = new Hostage
		{
			Ped = ped,
			Source = src,
			State = state,
			Order = HostageOrder.None,
			CapturedAt = Now
		};
		HashSet<int> used = new HashSet<int>();
		foreach (Hostage x in List)
		{
			if (!x.Finished)
			{
				used.Add(x.Index);
			}
		}
		int i = MaxHostagesRules.NextIndex(used, Cfg.MaxHostages);
		if (i != 0)
		{
			hostage.Index = i;
		}
		else
		{
			hostage.Index = List.Count + 1;
		}
		hostage.OriginalRelGroup = SurrenderGroupCore.OriginalForTrack(SgOriginal(ped), N.RelGroup(ped));
		if (!N.IsMissionEntity(ped) || N.BelongsToThisScript(ped))
		{
			N.SetMission(ped);
			hostage.WeOwnPersistence = true;
		}
		N.BlockEvents(ped, on: true);
		N.KeepTask(ped, on: true);
		PersistEnsureId(hostage);
		List.Add(hostage);
		return hostage;
	}

	private void StartDownedHogtie(Hostage h, int now)
	{
		if (Cfg.PauseWritheBleedout)
		{
			N.PauseWritheBleedout(h.Ped, on: true);
		}
		StopOverlay(h, "downed restrain");
		DeleteWristRope(h, "downed restrain");
		StripLassoObjects(h.Ped, "downed restrain");
		N.EnableHandcuffs(h.Ped, on: true);
		N.CuffPed(h.Ped);
		h.NativeCuffed = true;
		N.BlockEvents(h.Ped, on: true);
		N.FleeAttributesOff(h.Ped);
		h.PreferNativeHogtieRope = false;
		h.HogtieWanted = false;
		h.State = HostageState.Bound;
		h.Order = HostageOrder.LieDown;
		h.VerifyHogtieAt = 0;
	}

	private void VerifyHogtie(Hostage h, int now)
	{
		if (N.IsHogtied(h.Ped))
		{
			h.HogtieWanted = false;
			h.HogtieRetries = 0;
			if (Cfg.HogtieNeverEscapes)
			{
				N.SetHogtieEscapeTimer(h.Ped, -1f);
			}
			h.Order = HostageOrder.LieDown;
			Raise("state", h, "hogtied");
		}
		else if (h.HogtieRetries < 1 && !N.IsFatallyInjured(h.Ped))
		{
			h.HogtieRetries++;
			N.ClearTasksNow(h.Ped);
			N.KnockOutAndHogtie(h.Ped, 0f, 1);
			h.VerifyHogtieAt = now + Cfg.DownedHogtieVerifyMs;
			if (Cfg.PinClearLassoGround)
			{
				N.ClearGroundAnchor(h.Ped);
			}
			Log.Info(h.Label + ": hogtie didn't stick, retrying once.");
		}
		else
		{
			Log.Info(h.Label + ": hogtie failed twice, letting him go (another mod may own his state).");
			Hint("Couldn't tie him. Try the lasso.");
			Unrestrain(h, flee: false);
			Raise("released", h, "hogtie_failed");
			PersistForget(h, "hogtie_failed");
			h.Finished = true;
		}
	}

	internal void Bind(Hostage h, int now)
	{
		if (h == null || N.IsPlayerCarryingOrPickingUp(h.Ped, N.PlayerPed()))
		{
			Hint("Put him down first.");
			N.ReleasePlayerControl();
			return;
		}
		int num;
		if (h.State != HostageState.Hogtied)
		{
			num = (N.IsHogtied(h.Ped) ? 1 : 0);
			if (num == 0)
			{
				N.ClearTasks(h.Ped);
				goto IL_006e;
			}
		}
		else
		{
			num = 1;
		}
		h.PreferNativeHogtieRope = true;
		DeleteWristRope(h, "native hogtie transition");
		N.ClearTasksNow(h.Ped);
		goto IL_006e;
		IL_006e:
		if (_unarmed != 0)
		{
			N.SetUnarmed(h.Ped, _unarmed);
		}
		N.BlockEvents(h.Ped, on: true);
		N.KeepTask(h.Ped, on: true);
		N.FleeAttributesOff(h.Ped);
		PacifyBound(h, forceClear: true);
		string tiedMode = Cfg.TiedMode;
		if (tiedMode == "overlay" || tiedMode == "both")
		{
			ChooseOverlay(h);
		}
		h.State = HostageState.Bound;
		h.HogtieWanted = false;
		h.FallState = 0;
		h.CuffReapplyOff = false;
		h.CuffReapplies = 0;
		h.MountHorse = 0;
		bool flag = ((num != 0) ? (Cfg.GetUpAnim && StartGetUp(h, now)) : (Cfg.ArrestAnim && StartArrest(h, now)));
		if (tiedMode == "native" || tiedMode == "both")
		{
			h.NativeCuffed = true;
			if (!flag)
			{
				N.CuffPed(h.Ped);
				N.EnableHandcuffs(h.Ped, on: true);
			}
		}
		h.NextOverlayCheck = (flag ? h.GettingUpUntil : (now + 300));
		if (flag)
		{
			h.Order = HostageOrder.Stop;
		}
		else
		{
			ApplyOrder(h, HostageOrder.Stop, silent: true);
		}
		Hint(h.Shown + "'s hands are tied. " + MenuHint());
		Raise("state", h, "bound");
		PersistNotifyTied(h);
	}

	internal int ArrestCaptor(Hostage h)
	{
		int pl = N.PlayerPed();
		if (h == null)
		{
			return pl;
		}
		string state;
		int c = CrewHostagesCore.CrewCaptorFor(CrewHostagesCore.CrewSideArrest, h.CrewCaptor, pl, h.CrewCaptor != 0 && N.Exists(h.CrewCaptor), h.CrewCaptor != 0 && N.Exists(h.CrewCaptor) && N.IsDead(h.CrewCaptor), h.CrewCaptor != 0 && N.Exists(h.CrewCaptor) && WoundsOut(h.CrewCaptor, out state));
		if (c == 0)
		{
			return pl;
		}
		return c;
	}

	internal bool CrewArrestBusy(int ped)
	{
		Hostage h = Find(ped);
		if (h != null && h.CrewCaptor != 0)
		{
			return h.GettingUpUntil != 0;
		}
		return false;
	}

	private bool StartArrest(Hostage h, int now)
	{
		int pl0 = N.PlayerPed();
		int num = ArrestCaptor(h);
		bool crewSide = num != pl0;
		string text = null;
		if (!string.IsNullOrEmpty(Cfg.ArrestDict) && N.AnimDictExists(Cfg.ArrestDict))
		{
			text = Cfg.ArrestDict;
		}
		else if (!string.IsNullOrEmpty(Cfg.ArrestDictFallback) && N.AnimDictExists(Cfg.ArrestDictFallback))
		{
			text = Cfg.ArrestDictFallback;
		}
		if (text == null)
		{
			Log.Info(h.Label + ": no arrest anim dict exists (" + Cfg.ArrestDict + "), tying without the animation.");
			N.TurnToFace(num, h.Ped, 800);
			return false;
		}
		Vector3 arrestStartPos = N.Coords(h.Ped);
		Vector3 vector = N.Coords(num);
		double num2;
		for (num2 = Math.Atan2(0f - (vector.X - arrestStartPos.X), vector.Y - arrestStartPos.Y) * 180.0 / Math.PI - (double)N.Heading(h.Ped); num2 > 180.0; num2 -= 360.0)
		{
		}
		for (; num2 < -180.0; num2 += 360.0)
		{
		}
		string text2 = ((Math.Abs(num2) <= 45.0) ? "front" : ((Math.Abs(num2) >= 135.0) ? "back" : ((num2 > 0.0) ? "left" : "right")));
		string text3 = Cfg.ArrestClipFormat ?? "arrest_enter_from_{side}_aiming_v1_{who}";
		N.RequestAnimDict(text);
		h.GetUpDict = text;
		h.GetUpName = text3.Replace("{side}", text2).Replace("{who}", "vic");
		h.GetUpPlayerName = text3.Replace("{side}", text2).Replace("{who}", "att");
		h.GetUpLenMs = Cfg.ArrestMs;
		h.GetUpLoadDeadline = now + 1500;
		h.GettingUpUntil = now + Cfg.ArrestMs + 1500;
		h.ArrestPending = true;
		h.ArrestStartPos = arrestStartPos;
		Log.Info(h.Label + ": standing arrest from " + text2 + " (rel " + num2.ToString("0") + " deg): " + text + " / " + h.GetUpPlayerName + " + " + h.GetUpName);
		h.ArrestTask = 0;
		if (crewSide)
		{
			Log.Info("[CREWHOSTAGE] crew-side arrest: clips play on crew ped " + num + ", not on you (no teleport, no capture animation on you; vanilla TASK_ARREST_PED skipped - it wants a player or law captor)");
		}
		if (Cfg.ArrestMethod == "task" && !N.IsOnMount(num) && !crewSide)
		{
			try
			{
				N.ArrestPed(num, h.Ped);
				h.ArrestTask = 1;
				h.ArrestTaskAt = now;
				h.ArrestTaskSeenAt = 0;
				h.GettingUpUntil = now + Cfg.ArrestTaskMaxMs + 500;
				Log.Info(h.Label + ": vanilla TASK_ARREST_PED issued (player " + num + " -> " + h.Ped + "), clip pair fallback if it hasn't started in " + Cfg.ArrestTaskStartMs + " ms");
			}
			catch (Exception ex)
			{
				Log.Error("TASK_ARREST_PED failed: " + ex.Message);
				h.ArrestTask = 0;
			}
		}
		TickGetUp(h, now);
		return true;
	}

	private void FinishArrestTask(Hostage h, int now)
	{
		h.ArrestTask = 0;
		h.GetUpDict = null;
		h.ArrestPending = false;
		h.GetUpPlayerName = null;
		h.GettingUpUntil = now;
	}

	private void PlayArrestPair(Hostage h)
	{
		int num = ArrestCaptor(h);
		bool flag = num != 0 && !N.IsOnMount(num);
		if (num != N.PlayerPed())
		{
			Log.Info(h.Label + ": arrest pair on crew ped " + num + " (you are not moved)");
		}
		Vector3 vector = N.Coords(h.Ped);
		float heading = N.Heading(h.Ped);
		string text = Cfg.ArrestAlign ?? "scene";
		bool snapScene = true;
		if (flag)
		{
			try
			{
				float snapD = (N.Coords(num) - vector).Length();
				snapScene = ArrestSnapCore.UseScene(ArrestSnapCore.Enabled, snapD, ArrestSnapCore.MaxM);
				Log.Info(ArrestSnapCore.Log(num, h.Ped, snapD, snapScene, ArrestSnapCore.Enabled));
			}
			catch
			{
			}
		}
		if (text == "scene" && flag && snapScene)
		{
			try
			{
				N.PlayAnim(h.Ped, h.GetUpDict, h.GetUpName, -1, 0, null);
				N.PlayAnimAt(num, h.GetUpDict, h.GetUpPlayerName, vector, heading, -1, 260);
				Log.Info(h.Label + ": arrest pair kept victim in place at (" + vector.X.ToString("0.00") + ", " + vector.Y.ToString("0.00") + ", " + vector.Z.ToString("0.00") + " h=" + heading.ToString("0") + "), player was " + DistTo(num, vector).ToString("0.00") + " m away");
				return;
			}
			catch (Exception ex)
			{
				Log.Error("arrest scene play failed, plain clips: " + ex.Message);
			}
		}
		if ((text == "scene" || text == "face") && flag)
		{
			Vector3 vector2 = N.Coords(num);
			float num2 = (float)(Math.Atan2(0f - (vector2.X - vector.X), vector2.Y - vector.Y) * 180.0 / Math.PI);
			N.SetHeading(num, num2 + 180f);
		}
		N.PlayAnim(h.Ped, h.GetUpDict, h.GetUpName, -1, 0, null);
		if (flag)
		{
			N.PlayAnim(num, h.GetUpDict, h.GetUpPlayerName, -1, 0, null);
		}
		Log.Info(h.Label + ": arrest pair played unaligned (ArrestAlign=" + text + ")");
	}

	private bool StartGetUp(Hostage h, int now)
	{
		h.GetUpPlayerName = null;
		h.GetUpLenMs = Cfg.GetUpMs;
		h.ArrestPending = false;
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(Cfg.GetUpDict) && N.AnimDictExists(Cfg.GetUpDict))
		{
			text = Cfg.GetUpDict;
			text2 = Cfg.GetUpName;
		}
		else if (!string.IsNullOrEmpty(Cfg.GetUpDictFallback) && N.AnimDictExists(Cfg.GetUpDictFallback))
		{
			text = Cfg.GetUpDictFallback;
			text2 = Cfg.GetUpNameFallback;
		}
		if (text == null)
		{
			Log.Info(h.Label + ": no get-up anim dict exists (" + Cfg.GetUpDict + ", " + Cfg.GetUpDictFallback + "), standing him up directly.");
			return false;
		}
		N.RequestAnimDict(text);
		h.GetUpDict = text;
		h.GetUpName = text2;
		h.GetUpLoadDeadline = now + 1500;
		h.GettingUpUntil = now + Cfg.GetUpMs + 1500;
		Log.Dbg(h.Label + ": get-up " + text + "/" + text2);
		TickGetUp(h, now);
		return true;
	}

	private void TickGetUp(Hostage h, int now)
	{
		if (h.GettingUpUntil == 0)
		{
			return;
		}
		if (h.ArrestTask != 0)
		{
			int num = N.PlayerPed();
			bool flag = false;
			try
			{
				flag = N.IsArrestingAny(num);
			}
			catch
			{
			}
			bool flag2 = N.IsCuffed(h.Ped);
			if (h.ArrestTask == 1)
			{
				if (flag)
				{
					h.ArrestTask = 2;
					h.ArrestTaskSeenAt = now;
					Log.Info(h.Label + ": vanilla arrest running (" + (now - h.ArrestTaskAt) + " ms after issue)");
					return;
				}
				if (flag2)
				{
					Log.Info(h.Label + ": vanilla arrest cuffed him straight away (clearing the queued TASK_ARREST_PED off the player)");
					try
					{
						N.ClearTasks(num);
					}
					catch
					{
					}
					FinishArrestTask(h, now);
				}
				else
				{
					if (now - h.ArrestTaskAt <= Cfg.ArrestTaskStartMs)
					{
						return;
					}
					Log.Info(h.Label + ": vanilla TASK_ARREST_PED didn't start in " + Cfg.ArrestTaskStartMs + " ms (arresting=False cuffed=False): aligned clip pair instead");
					h.ArrestTask = 0;
					try
					{
						N.ClearTasks(num);
					}
					catch
					{
					}
					h.GettingUpUntil = now + Cfg.ArrestMs + 1500;
					h.GetUpLoadDeadline = now + 1500;
				}
			}
			else if (!flag)
			{
				Log.Info(h.Label + ": vanilla arrest finished after " + (now - h.ArrestTaskAt) + " ms, cuffed by game=" + flag2 + ", dist=" + DistTo(h.Ped, N.Coords(num)).ToString("0.0"));
				if (flag2)
				{
					try
					{
						N.ClearTasks(num);
					}
					catch
					{
					}
				}
				FinishArrestTask(h, now);
			}
			else
			{
				if (now - h.ArrestTaskAt <= Cfg.ArrestTaskMaxMs)
				{
					return;
				}
				Log.Info(h.Label + ": vanilla arrest still running after " + Cfg.ArrestTaskMaxMs + " ms, stopping it and cuffing");
				N.ClearTasks(num);
				FinishArrestTask(h, now);
			}
		}
		if (h.GetUpPlayerName != null && h.GetUpDict == null && now < h.GettingUpUntil && N.IsFleeing(h.Ped))
		{
			LogRl("arrest-flee-" + h.Ped, 1500, h.Label + ": tried to leave during the tie (fleeing=" + N.IsFleeing(h.Ped) + "), held in place");
			N.ClearTasks(h.Ped);
			N.StandStill(h.Ped, -1);
			N.TurnToFace(h.Ped, ArrestCaptor(h), 500);
		}
		if (h.GetUpDict != null)
		{
			if (N.AnimDictLoaded(h.GetUpDict))
			{
				if (h.ArrestPending && h.GetUpPlayerName != null)
				{
					PlayArrestPair(h);
				}
				else
				{
					N.PlayAnim(h.Ped, h.GetUpDict, h.GetUpName, -1, 0, null);
					if (h.GetUpPlayerName != null)
					{
						int num2 = ArrestCaptor(h);
						if (num2 != 0 && !N.IsOnMount(num2))
						{
							N.PlayAnim(num2, h.GetUpDict, h.GetUpPlayerName, -1, 0, null);
						}
					}
				}
				h.ArrestPending = false;
				h.GetUpDict = null;
				h.GettingUpUntil = now + ((h.GetUpLenMs > 0) ? h.GetUpLenMs : Cfg.GetUpMs);
				h.NextOverlayCheck = h.GettingUpUntil;
			}
			else
			{
				if (now <= h.GetUpLoadDeadline)
				{
					N.RequestAnimDict(h.GetUpDict);
					return;
				}
				Log.Info(h.Label + ": get-up anim didn't load, standing him up directly.");
				h.GetUpDict = null;
				h.GettingUpUntil = now;
			}
		}
		if (now >= h.GettingUpUntil)
		{
			h.GettingUpUntil = 0;
			h.CrewCaptor = 0;
			if (h.NativeCuffed)
			{
				Recuff(h, "get-up/arrest done");
			}
			h.NextOverlayCheck = now;
			SoftOverlayAfterGetUp(h, now);
			HostageOrder order = ((!h.HasOrderAfterGetUp) ? HostageOrder.Stop : h.OrderAfterGetUp);
			h.HasOrderAfterGetUp = false;
			ApplyOrder(h, order, silent: true);
			MaintainOverlay(h, now);
		}
	}

	internal void PacifyBound(Hostage h, bool forceClear = false)
	{
		if (h == null || h.Ped == 0 || !N.Exists(h.Ped))
		{
			return;
		}
		int ped = h.Ped;
		int pl = N.PlayerPed();
		try
		{
			N.BlockEvents(ped, on: true);
			N.FleeAttributesOff(ped);
			N.ClearCombat(ped);
			if ((forceClear || N.IsFleeing(ped) || N.IsInCombatWith(ped, pl)) && !h.Grabbed)
			{
				N.ClearTasksNow(ped);
			}
			N.KeepTask(ped, on: true);
			try
			{
				MakeCaptiveShootable(h, ped, pl);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			LogRl("pacify-bound", 8000, "pacify bound " + h.Label + ": " + ex.Message);
		}
	}

	private bool ReissueFollowIfNeeded(Hostage h)
	{
		if (h == null || h.Order != HostageOrder.Follow || h.Ped == 0)
		{
			return false;
		}
		int pl = N.PlayerPed();
		bool running = false;
		try
		{
			running = N.TaskRunning(h.Ped, 3479844549214047358uL);
		}
		catch
		{
		}
		if (running && !N.IsFleeing(h.Ped))
		{
			return false;
		}
		PacifyBound(h, forceClear: true);
		try
		{
			N.FollowOffset(h.Ped, pl, new Vector3(0f, 0f - Cfg.FollowDistance, 0f), LeadFollowCore.MoveSpeed(LeadFollowCore.SpeedRow, LeadFollowCore.Mode), 0.5f, LeadFollowCore.WalkOnly(LeadFollowCore.SpeedRow, LeadFollowCore.Mode));
			N.KeepTask(h.Ped, on: true);
		}
		catch
		{
		}
		Log.Dbg(h.Label + ": follow re-issued after fear/combat cancel (task running=" + running + ")");
		return true;
	}

	private void LockRestraint(Hostage h, int now, float dist, bool aimedAt, int player)
	{
		if (now < h.NextRestraintCheck)
		{
			return;
		}
		h.NextRestraintCheck = now + Cfg.RestraintCheckMs;
		N.BlockEvents(h.Ped, on: true);
		N.FleeAttributesOff(h.Ped);
		if (h.Order == HostageOrder.LieDown && h.LieKoAt != 0 && now >= h.LieKoAt && !N.IsRagdoll(h.Ped))
		{
			h.LieKoAt = 0;
			try
			{
				if (!N.DeadNpc(h.Ped) && !LieFlowHold(h, now))
				{
					Function.Call(17943510727269112360uL, h.Ped, 0f, !LieDownCore.KnockOutLimpForCarry(LieDownCore.Enabled));
				}
			}
			catch
			{
			}
			if (LieDownStayOn(h))
			{
				ArmLieDownCarry(h, now);
			}
			Log.Info(h.Label + ": lying down held (knocked-out pose, no rope" + (LieDownCore.Enabled ? ", vanilla pick-up/hogtie armed" : "") + ") instead of the ragdoll/get-up loop");
		}
		if (h.GettingUpUntil != 0)
		{
			return;
		}
		if (h.NativeCuffed && h.MountHorse == 0 && h.FallState == 0 && !h.CuffReapplyOff && !N.IsOnMount(h.Ped) && !N.IsRagdoll(h.Ped) && !N.IsCuffed(h.Ped))
		{
			if (now - h.CuffWindowStart > 30000)
			{
				h.CuffWindowStart = now;
				h.CuffReapplies = 0;
			}
			if (++h.CuffReapplies > 3)
			{
				h.CuffReapplyOff = true;
				Log.Info(h.Label + ": cuffs keep dropping (3x in 30 s): stopped re-applying them (overlay keeps his hands back)");
			}
			else
			{
				N.CuffPed(h.Ped);
				N.EnableHandcuffs(h.Ped, on: true);
				Log.Info(h.Label + ": cuffs were dropped, re-applied (" + h.CuffReapplies + "/3)");
			}
		}
		if (h.State != HostageState.Bound || (!N.IsFleeing(h.Ped) && !N.IsInCombatWith(h.Ped, player)))
		{
			return;
		}
		if (Cfg.EscapeEnabled && Cfg.TiedCanEscape && N.IsFleeing(h.Ped) && !aimedAt && dist > Cfg.EscapeSafeDistance)
		{
			StartEscape(h, player, "fled");
			return;
		}
		PacifyBound(h, forceClear: true);
		if (h.Order == HostageOrder.Follow)
		{
			ReissueFollowIfNeeded(h);
		}
		else
		{
			ApplyOrder(h, (h.Order == HostageOrder.None) ? HostageOrder.Stop : h.Order, silent: true);
		}
	}

	private void PerFrameHostageGuard(int now)
	{
		if (List.Count == 0)
		{
			return;
		}
		int num = N.PlayerPed();
		if (num == 0)
		{
			return;
		}
		Vector3 p = N.Coords(num);
		bool flag = false;
		foreach (Hostage item in List)
		{
			if (item.Finished || (item.State != HostageState.Bound && item.State != HostageState.Hogtied && item.State != HostageState.Escaping) || !N.Exists(item.Ped))
			{
				continue;
			}
			if (item.State == HostageState.Escaping)
			{
				N.MaxMoveBlend(item.Ped, Cfg.EscapeMaxMoveBlend);
			}
			else if (item.State == HostageState.Bound && !item.Grabbed && item.FallState == 0 && item.MountHorse == 0 && item.GettingUpUntil == 0 && item.Order != HostageOrder.LieDown)
			{
				N.MaxMoveBlend(item.Ped, EscortRunCap(item));
				int nowF = Now;
				if ((N.IsFleeing(item.Ped) || N.IsInCombatWith(item.Ped, num)) && nowF - item.LastFleeCancel > 800)
				{
					item.LastFleeCancel = nowF;
					item.FleeCancels++;
					PacifyBound(item, forceClear: true);
					if (item.Order == HostageOrder.Follow)
					{
						ReissueFollowIfNeeded(item);
					}
					else
					{
						ApplyOrder(item, (item.Order == HostageOrder.None) ? HostageOrder.Stop : item.Order, silent: true);
					}
					if (item.FleeCancels == 1 || item.FleeCancels % 20 == 0)
					{
						Log.Info(item.Label + ": fear/combat on a bound man cleared (" + item.FleeCancels + "); follow re-issued only if the task was not running");
					}
				}
				TiedHoldGuard(item, num, nowF);
			}
			if (!flag && DistTo(item.Ped, p) <= Cfg.BlockRobRadius && !N.IsDead(item.Ped) && !WoundsOut(item.Ped, out var _))
			{
				flag = true;
			}
		}
		if (flag)
		{
			DisableRobControls();
		}
		try
		{
			EscortLetGoTick(num, now);
		}
		catch (Exception exG)
		{
			LogRl("letgo-err", 10000, "E let go: " + exG.Message);
		}
		try
		{
			EGrabFallbackTick(num, now);
		}
		catch (Exception exE)
		{
			LogRl("egrab-err", 10000, "E grab fallback: " + exE.Message);
		}
		try
		{
			HoldELeadTick(num, now);
		}
		catch (Exception exL)
		{
			LogRl("elead-err", 10000, "hold E lead: " + exL.Message);
		}
	}

	private void TiedHoldGuard(Hostage h, int player, int now)
	{
		if (Cfg.TiedRelGuard && _captiveRel != 0 && h.CaptiveRelSet && now - h.TiedRelCheckAt >= Cfg.TiedRelCheckMs)
		{
			h.TiedRelCheckAt = now;
			uint g = 0u;
			try
			{
				g = N.RelGroup(h.Ped);
			}
			catch
			{
			}
			if (g != 0 && g != _captiveRel)
			{
				PacifyBound(h);
				if (h.Order != HostageOrder.Follow && h.Order != HostageOrder.WalkAhead)
				{
					ApplyOrder(h, (h.Order == HostageOrder.None) ? HostageOrder.Stop : h.Order, silent: true);
				}
				LogRl("tiedrel-" + h.Ped, 2000, h.Label + ": another script moved him to group 0x" + g.ToString("X8") + " (rel to you " + SafeRel(h.Ped, player) + ") - back in HOSTAGE_CAPTIVE, order " + h.Order.ToString() + " re-applied");
			}
			if (Cfg.TiedDisarm)
			{
				try
				{
					if (N.HasWeaponInHand(h.Ped))
					{
						N.SetUnarmed(h.Ped, PromptControls.Joaat("WEAPON_UNARMED"));
						LogRl("tieddisarm-" + h.Ped, 5000, h.Label + ": weapon in his tied hands - holstered");
					}
				}
				catch
				{
				}
			}
		}
		if (!Cfg.TiedWalkGuard || h.Grabbed || h.FallState != 0 || h.GettingUpUntil != 0 || now < h.ShoveUntil || (Cfg.PushNoHitBack && h.PushSeenAt != 0 && now - h.PushSeenAt < Cfg.PushNoHitBackMs) || h.Order == HostageOrder.Follow || h.Order == HostageOrder.WalkAhead || h.Order == HostageOrder.Mount || h.Order == HostageOrder.LieDown)
		{
			return;
		}
		try
		{
			if (N.IsRagdoll(h.Ped) || N.IsHogtied(h.Ped) || N.IsBeingGrappled(h.Ped) || N.IsOnMount(h.Ped) || N.IsPlayerCarryingOrPickingUp(h.Ped, player))
			{
				return;
			}
			N.MaxMoveBlend(h.Ped, Cfg.TiedWalkMaxBlend);
			N.DesiredMoveBlend(h.Ped, Cfg.TiedWalkMaxBlend);
		}
		catch
		{
			return;
		}
		if (Cfg.CarryUnconsciousPose)
		{
			bool down = false;
			try
			{
				down = HoldUp.IsLying(h.Ped) || WoundsCantStand(h.Ped, out var _);
			}
			catch
			{
			}
			if (down)
			{
				return;
			}
		}
		if (now - h.TiedWalkBlockAt < Cfg.TiedWalkRelockMs)
		{
			return;
		}
		float spd = 0f;
		try
		{
			spd = N.Speed(h.Ped);
		}
		catch
		{
			return;
		}
		if (spd <= Cfg.TiedWalkSpeed)
		{
			return;
		}
		h.TiedWalkBlockAt = now;
		HostageOrder o = ((h.Order == HostageOrder.None) ? HostageOrder.Stop : h.Order);
		if (h.TiedPlantAt != 0 && now - h.TiedPlantAt < Cfg.TiedWalkPlantGraceMs)
		{
			PacifyBound(h);
			try
			{
				N.KeepTask(h.Ped, on: true);
			}
			catch
			{
			}
			LogRl("tiedwalk-soft-" + h.Ped, 5000, "TIED WALK (soft/grace) " + h.Label + " speed " + spd.ToString("0.00") + " - flee cut, order NOT re-applied");
		}
		else
		{
			PacifyBound(h);
			ApplyOrder(h, o, silent: true);
			Log.Info("TIED WALK RE-PLANT " + h.Label + " speed " + spd.ToString("0.00") + " order " + o.ToString() + " after grace - one re-apply (held men never walk)");
		}
	}

	private static string SafeRel(int ped, int player)
	{
		try
		{
			return N.Relationship(ped, player).ToString();
		}
		catch
		{
			return "?";
		}
	}

	private void HoldELeadTick(int player, int now)
	{
		if (!Cfg.HoldELead || !Cfg.GrabEnabled || player == 0)
		{
			return;
		}
		uint e = ((_eGrapple != 0) ? _eGrapple : (_eGrapple = PromptControls.Joaat("INPUT_MELEE_GRAPPLE")));
		bool down = false;
		try
		{
			down = N.ControlPressed(e) || N.DisabledPressed(e);
		}
		catch
		{
		}
		if (!down)
		{
			_eLeadDownAt = 0;
			_eLeadDone = false;
		}
		else if (_eLeadDownAt == 0)
		{
			_eLeadDownAt = now;
			Vector3 p0 = N.Coords(player);
			_eLeadDone = !List.Any((Hostage x) => !x.Finished && (x.State == HostageState.Surrendered || x.State == HostageState.Bound) && DistTo(x.Ped, p0) <= Cfg.HoldELeadRange) && (HoldUpMgr == null || HoldUpMgr.NearestSurrendered(p0, Cfg.HoldELeadRange) == 0);
		}
		else
		{
			if (_eLeadDone || now - _eLeadDownAt < Cfg.HoldELeadMs)
			{
				return;
			}
			_eLeadDone = true;
			if (List.Any((Hostage x) => !x.Finished && x.Grabbed))
			{
				return;
			}
			try
			{
				if (N.IsOnMount(player) || N.IsGrappling(player))
				{
					Log.Info("hold E: the game's grab is on - left to vanilla");
					return;
				}
			}
			catch
			{
				return;
			}
			Vector3 pp = N.Coords(player);
			float num = N.Heading(player) * (float)Math.PI / 180f;
			float fx = 0f - (float)Math.Sin(num);
			float fy = (float)Math.Cos(num);
			int best = 0;
			float bestD = Cfg.HoldELeadRange;
			List<int> cands = new List<int>();
			foreach (Hostage h in List)
			{
				if (!h.Finished && (h.State == HostageState.Surrendered || h.State == HostageState.Bound))
				{
					cands.Add(h.Ped);
				}
			}
			int hu = ((HoldUpMgr != null) ? HoldUpMgr.NearestSurrendered(pp, Cfg.HoldELeadRange) : 0);
			if (hu != 0)
			{
				cands.Add(hu);
			}
			foreach (int ped in cands)
			{
				if (ped == 0 || !N.Exists(ped) || N.IsDead(ped) || WoundsOut(ped, out var _))
				{
					continue;
				}
				try
				{
					if (N.IsRagdoll(ped) || N.IsHogtied(ped) || N.IsOnMount(ped) || N.IsBeingGrappled(ped))
					{
						continue;
					}
					goto IL_0298;
				}
				catch
				{
				}
				continue;
				IL_0298:
				float d = DistTo(ped, pp);
				if (!(d > bestD))
				{
					Vector3 vector = N.Coords(ped);
					float dx = vector.X - pp.X;
					float dy = vector.Y - pp.Y;
					float len = (float)Math.Sqrt(dx * dx + dy * dy);
					if (!(len > 0.01f) || !((dx * fx + dy * fy) / len < Cfg.EGrabFallbackFacing))
					{
						best = ped;
						bestD = d;
					}
				}
			}
			if (best != 0)
			{
				Hostage tracked = Find(best);
				Log.Info("hold E: Grab and lead ped " + best + ((tracked != null) ? (" (" + tracked.Label + ")") : " (hands up)"));
				if (tracked != null)
				{
					StartGrab(tracked);
				}
				else
				{
					GrabHandsUp(best);
				}
			}
		}
	}

	private void EGrabFallbackTick(int player, int now)
	{
		if (!Cfg.EGrabFallback || player == 0)
		{
			return;
		}
		if (_eGrabFor != null)
		{
			Hostage h = _eGrabFor;
			if (now < _eGrabAt)
			{
				return;
			}
			_eGrabFor = null;
			if (!h.Finished && !h.Grabbed && h.State == HostageState.Bound && N.Exists(h.Ped))
			{
				bool vanilla = false;
				try
				{
					vanilla = N.IsGrappling(player) || N.IsBeingGrappled(h.Ped) || N.IsPlayerCarryingOrPickingUp(h.Ped, player);
				}
				catch
				{
				}
				if (vanilla)
				{
					Log.Info("E grab: vanilla took " + h.Label + " - nothing added");
					return;
				}
				Log.Info("E grab: vanilla grapple did not take tied " + h.Label + " in " + Cfg.EGrabFallbackMs + " ms - native escort grab");
				StartGrab(h);
			}
			return;
		}
		uint e = ((_eGrapple != 0) ? _eGrapple : (_eGrapple = PromptControls.Joaat("INPUT_MELEE_GRAPPLE")));
		bool press = false;
		try
		{
			press = N.ControlJustPressed(e) || N.DisabledJustPressed(e);
		}
		catch
		{
		}
		if (!press || List.Any((Hostage x) => !x.Finished && x.Grabbed))
		{
			return;
		}
		try
		{
			if (N.IsOnMount(player) || N.IsGrappling(player))
			{
				return;
			}
		}
		catch
		{
			return;
		}
		Vector3 pp = N.Coords(player);
		float num = N.Heading(player) * (float)Math.PI / 180f;
		float fx = 0f - (float)Math.Sin(num);
		float fy = (float)Math.Cos(num);
		Hostage best = null;
		float bestD = Cfg.EGrabFallbackM;
		foreach (Hostage h2 in List)
		{
			if (h2.Finished || h2.State != HostageState.Bound || h2.FallState != 0 || h2.GettingUpUntil != 0 || !N.Exists(h2.Ped))
			{
				continue;
			}
			try
			{
				if (N.IsRagdoll(h2.Ped) || N.IsHogtied(h2.Ped) || N.IsOnMount(h2.Ped))
				{
					continue;
				}
				goto IL_0254;
			}
			catch
			{
			}
			continue;
			IL_0254:
			float d = DistTo(h2.Ped, pp);
			if (!(d > bestD))
			{
				Vector3 vector = N.Coords(h2.Ped);
				float dx = vector.X - pp.X;
				float dy = vector.Y - pp.Y;
				float len = (float)Math.Sqrt(dx * dx + dy * dy);
				if (!(len > 0.01f) || !((dx * fx + dy * fy) / len < Cfg.EGrabFallbackFacing))
				{
					best = h2;
					bestD = d;
				}
			}
		}
		if (best != null)
		{
			_eGrabFor = best;
			_eGrabAt = now + Cfg.EGrabFallbackMs;
		}
	}

	internal void DisableRobControls()
	{
		if (_blockCtrls == null)
		{
			_blockCtrls = (from x in (Cfg.BlockControlsNearHostage ?? "").Split(',')
				select x.Trim() into x
				where x.Length > 0
				select N.Hash(x)).ToArray();
		}
		uint[] blockCtrls = _blockCtrls;
		bool rdrfrUp = PromptControls.RdrfrCtrl != 0 && Now - PromptControls.RdrfrActiveAt < 300;
		for (int i = 0; i < blockCtrls.Length; i++)
		{
			if (!rdrfrUp || blockCtrls[i] != PromptControls.RdrfrCtrl)
			{
				N.DisableControl(blockCtrls[i]);
			}
		}
	}

	private void ChooseOverlay(Hostage h)
	{
		h.OverlayWanted = false;
		h.OverlaySuspended = false;
		h.OverlayLastApply = 0;
		h.OverlayMisses = 0;
		h.OverlayAppliesInWindow = 0;
		if (!string.IsNullOrEmpty(Cfg.TiedAnimDict) && N.AnimDictExists(Cfg.TiedAnimDict))
		{
			h.OverlayDict = Cfg.TiedAnimDict;
			h.OverlayName = Cfg.TiedAnimName;
			h.OverlayWanted = true;
		}
		else if (!string.IsNullOrEmpty(Cfg.TiedAnimDictFallback) && N.AnimDictExists(Cfg.TiedAnimDictFallback))
		{
			h.OverlayDict = Cfg.TiedAnimDictFallback;
			h.OverlayName = Cfg.TiedAnimNameFallback;
			h.OverlayWanted = true;
		}
		else
		{
			Log.Error("No tied-hands anim dict exists (" + Cfg.TiedAnimDict + ", " + Cfg.TiedAnimDictFallback + "); overlay disabled.");
		}
		if (h.OverlayWanted)
		{
			N.RequestAnimDict(h.OverlayDict);
		}
	}

	private bool IsTreatmentAnimPlaying(int ped)
	{
		if (ped == 0 || string.IsNullOrWhiteSpace(Cfg.OverlayPauseDicts))
		{
			return false;
		}
		string[] parts = Cfg.OverlayPauseDicts.Split(',');
		for (int i = 0; i < parts.Length; i++)
		{
			string dict = parts[i].Trim();
			if (dict.Length == 0)
			{
				continue;
			}
			try
			{
				if (N.AnimDictLoaded(dict) && (N.IsPlayingAnim(ped, dict, "revive") || N.IsPlayingAnim(ped, dict, "idle_a") || N.IsPlayingAnim(ped, dict, "quick_stimulant_inject_rhand") || N.IsPlayingAnim(ped, dict, "idle")))
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private bool OverlayAllowedNow(Hostage h)
	{
		if (!h.OverlayWanted)
		{
			return false;
		}
		if (IsTreatmentAnimPlaying(h.Ped))
		{
			return false;
		}
		if (h.FallState != 0 || h.MountHorse != 0)
		{
			return false;
		}
		if (h.State == HostageState.Escaping)
		{
			return true;
		}
		if (h.State != HostageState.Bound)
		{
			return false;
		}
		if (h.Order != HostageOrder.Stop && h.Order != HostageOrder.Follow)
		{
			return h.Order == HostageOrder.WalkAhead;
		}
		return true;
	}

	private int OverlayFlags()
	{
		return Cfg.TiedAnimFlags | 1 | 8 | 0x10;
	}

	internal void LogRlPublic(string key, int ms, string msg)
	{
		LogRl(key, ms, msg);
	}

	private void LogRl(string key, int ms, string msg)
	{
		int now = Now;
		if (!_rl.TryGetValue(key, out var value) || now - value >= ms)
		{
			_rl[key] = now;
			Log.Info(msg);
		}
	}

	private void MaintainOverlay(Hostage h, int now)
	{
		bool flag = h.OverlayForceAt != 0 && now >= h.OverlayForceAt;
		if (!flag && now < h.NextOverlayCheck)
		{
			return;
		}
		h.NextOverlayCheck = now + Cfg.TiedOverlayRecheckMs;
		if (h.GettingUpUntil != 0)
		{
			return;
		}
		if (!OverlayAllowedNow(h))
		{
			h.OverlayForceAt = 0;
			h.OverlayMisses = 0;
		}
		else
		{
			if (N.IsRagdoll(h.Ped) || N.IsOnMount(h.Ped))
			{
				return;
			}
			if (!N.AnimDictLoaded(h.OverlayDict))
			{
				N.RequestAnimDict(h.OverlayDict);
				return;
			}
			if (N.IsPlayingAnim(h.Ped, h.OverlayDict, h.OverlayName))
			{
				h.OverlayMisses = 0;
				h.OverlayForceAt = 0;
				return;
			}
			string reason;
			if (flag)
			{
				if (h.OverlayLastApply != 0 && now - h.OverlayLastApply < 1500)
				{
					h.OverlayForceAt = 0;
					return;
				}
				reason = "order/get-up";
				h.OverlayForceAt = 0;
			}
			else
			{
				if (h.OverlaySuspended)
				{
					return;
				}
				if (!Cfg.TiedOverlayPeriodicRepair && h.OverlayLastApply != 0 && h.OverlayDict != null && h.OverlayDict.IndexOf("handcuffed", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					h.OverlayMisses = 0;
					return;
				}
				h.OverlayMisses++;
				if (h.OverlayLastApply != 0 && (h.OverlayMisses < Cfg.TiedOverlayMissesNeeded || now - h.OverlayLastApply < Cfg.TiedOverlayReapplyMs))
				{
					return;
				}
				reason = ((h.OverlayLastApply == 0) ? "first" : ("not playing for " + h.OverlayMisses + " checks"));
				if (now - h.OverlayWindowStart > 60000)
				{
					h.OverlayWindowStart = now;
					h.OverlayAppliesInWindow = 0;
				}
				if (++h.OverlayAppliesInWindow > 4)
				{
					h.OverlaySuspended = true;
					Log.Info(h.Label + ": overlay re-applied 4x in a minute but IS_ENTITY_PLAYING_ANIM keeps saying no: periodic re-apply OFF for him (order changes still apply it once)");
					return;
				}
			}
			ApplyOverlay(h, now, reason);
		}
	}

	private void SoftOverlayAfterGetUp(Hostage h, int now)
	{
		h.OverlayForceAt = now + Math.Max(300, Cfg.GetUpOverlayDelayMs);
		h.OverlaySoft = true;
	}

	private void ApplyOverlay(Hostage h, int now, string reason)
	{
		bool overlaySoft = h.OverlaySoft;
		h.OverlaySoft = false;
		if (overlaySoft && string.IsNullOrEmpty(Cfg.TiedAnimFilter))
		{
			N.PlayAnimBlend(h.Ped, h.OverlayDict, h.OverlayName, -1, OverlayFlags(), Cfg.GetUpOverlayBlendIn, -4f);
			reason = reason + ", soft blend " + Cfg.GetUpOverlayBlendIn.ToString("0.0");
		}
		else
		{
			N.PlayAnim(h.Ped, h.OverlayDict, h.OverlayName, -1, OverlayFlags(), Cfg.TiedAnimFilter);
		}
		h.OverlayLastApply = now;
		h.OverlayMisses = 0;
		LogRl("ovl-apply-" + h.Ped, 3000, h.Label + ": overlay APPLY (" + reason + ") " + h.OverlayDict + "/" + h.OverlayName + " flags=" + OverlayFlags() + " order=" + h.Order.ToString() + " cuffed=" + N.IsCuffed(h.Ped));
	}

	private void StopOverlay(Hostage h, string reason)
	{
		h.OverlayForceAt = 0;
		h.OverlayMisses = 0;
		if (h.OverlayDict != null && N.IsPlayingAnim(h.Ped, h.OverlayDict, h.OverlayName))
		{
			N.StopAnim(h.Ped, h.OverlayDict, h.OverlayName);
			LogRl("ovl-stop-" + h.Ped, 2000, h.Label + ": overlay STOP (" + reason + ")");
		}
	}

	private bool RopeWanted(Hostage h)
	{
		if (h.MetalCuffs || (!Cfg.RopeProp && !Cfg.TieRopeProp) || _ropeModelBad || h.PreferNativeHogtieRope || h.GettingUpUntil != 0 || N.IsHogtied(h.Ped) || N.IsBeingHogtied(h.Ped) || N.IsPlayerCarryingOrPickingUp(h.Ped, N.PlayerPed()) || h.Order == HostageOrder.LieDown)
		{
			return false;
		}
		if (h.State != HostageState.Bound)
		{
			return h.State == HostageState.Escaping;
		}
		return true;
	}

	private void SyncWristRope(Hostage h, int now)
	{
		if (!RopeWanted(h))
		{
			if (h.WristRope != 0)
			{
				DeleteWristRope(h, "state " + h.State);
			}
		}
		else if (h.WristRope != 0)
		{
			if (!N.Exists(h.WristRope))
			{
				h.WristRope = 0;
				h.NextRopeTry = now + 1000;
			}
			else
			{
				PositionWristRope(h, h.WristRope);
			}
		}
		else
		{
			if (now < h.NextRopeTry)
			{
				return;
			}
			try
			{
				if (!_ropeModelChecked)
				{
					_ropeModelChecked = true;
					_ropeModel = N.Hash(Cfg.RopePropModel);
					if (!N.ModelExists(_ropeModel))
					{
						_ropeModelBad = true;
						Log.Error("RopeProp model '" + Cfg.RopePropModel + "' isn't in the game files (IS_MODEL_IN_CDIMAGE/IS_MODEL_VALID): wrist rope off.");
						return;
					}
				}
				if (!N.ModelLoaded(_ropeModel))
				{
					if (h.RopeLoadDeadline == 0)
					{
						h.RopeLoadDeadline = now + 4000;
					}
					N.RequestModel(_ropeModel);
					if (now > h.RopeLoadDeadline)
					{
						Log.Error("RopeProp model didn't load in 4 s, retrying in 30 s");
						h.RopeLoadDeadline = 0;
						h.NextRopeTry = now + 30000;
					}
					return;
				}
				h.RopeLoadDeadline = 0;
				int num = N.BoneIndexByName(h.Ped, Cfg.RopePropBone);
				if (num < 0)
				{
					num = N.BoneIndex(h.Ped, 22798);
				}
				if (num < 0)
				{
					LogRl("rope-bone", 30000, "RopeProp: bone '" + Cfg.RopePropBone + "' not found on " + h.Label);
					h.NextRopeTry = now + 30000;
					return;
				}
				Vector3 vector = N.Coords(h.Ped);
				int num2 = N.CreateObject(_ropeModel, new Vector3(vector.X, vector.Y, vector.Z + 0.5f), dynamic: false);
				if (num2 == 0)
				{
					LogRl("rope-create", 30000, "RopeProp: CREATE_OBJECT returned 0");
					h.NextRopeTry = now + 10000;
					return;
				}
				N.SetMission(num2);
				N.Collision(num2, on: false);
				PositionWristRope(h, num2);
				h.WristRope = num2;
				Log.Info(h.Label + ": wrist rope ON (" + Cfg.RopePropModel + " on " + Cfg.RopePropBone + " idx " + num + ", obj " + num2 + ")");
			}
			catch (Exception ex)
			{
				Log.Error("wrist rope: " + ex.Message);
				h.NextRopeTry = now + 30000;
			}
		}
	}

	private void PositionWristRope(Hostage h, int rope)
	{
		if (Cfg.TieRopeProp && !Cfg.RopeProp)
		{
			PositionRopeBetween(h, rope);
			return;
		}
		int leftIndex = N.BoneIndexByName(h.Ped, "SKEL_L_Hand");
		int rightIndex = N.BoneIndexByName(h.Ped, "SKEL_R_Hand");
		if (leftIndex >= 0 && rightIndex >= 0)
		{
			Vector3 left = N.WorldBonePosition(h.Ped, leftIndex);
			Vector3 right = N.WorldBonePosition(h.Ped, rightIndex);
			N.MoveProp(rope, new Vector3((left.X + right.X) * 0.5f + Cfg.RopePropX, (left.Y + right.Y) * 0.5f + Cfg.RopePropY, (left.Z + right.Z) * 0.5f + Cfg.RopePropZ));
			float wristX = right.X - left.X;
			float wristY = right.Y - left.Y;
			float heading = ((wristX * wristX + wristY * wristY > 0.0001f) ? ((float)(Math.Atan2(0f - wristX, wristY) * 180.0 / Math.PI)) : (N.Heading(h.Ped) + 90f));
			N.RotateProp(rope, 90f + Cfg.RopePropRotX, Cfg.RopePropRotY, heading + Cfg.RopePropRotZ);
		}
	}

	private void PositionRopeBetween(Hostage h, int rope)
	{
		int i = WristBone(h.Ped, left: true);
		int r = WristBone(h.Ped, left: false);
		if (i >= 0 && r >= 0)
		{
			Vector3 a = N.WorldBonePosition(h.Ped, i);
			Vector3 b = N.WorldBonePosition(h.Ped, r);
			float num = N.Heading(h.Ped) * (float)Math.PI / 180f;
			float rx = (float)Math.Cos(num);
			float ry = (float)Math.Sin(num);
			float fx = 0f - (float)Math.Sin(num);
			float fy = (float)Math.Cos(num);
			N.MoveProp(rope, new Vector3((a.X + b.X) * 0.5f + rx * Cfg.RopePropX + fx * Cfg.RopePropY, (a.Y + b.Y) * 0.5f + ry * Cfg.RopePropX + fy * Cfg.RopePropY, (a.Z + b.Z) * 0.5f + Cfg.RopePropZ));
			float wx = b.X - a.X;
			float wy = b.Y - a.Y;
			float num2 = b.Z - a.Z;
			float horiz = (float)Math.Sqrt(wx * wx + wy * wy);
			float yaw = ((horiz > 0.005f) ? ((float)(Math.Atan2(0f - wx, wy) * 180.0 / Math.PI)) : (N.Heading(h.Ped) + 90f));
			float pitch = (float)(Math.Atan2(num2, Math.Max(horiz, 0.001f)) * 180.0 / Math.PI);
			N.RotateProp(rope, 90f + pitch + Cfg.RopePropRotX, Cfg.RopePropRotY, yaw + Cfg.RopePropRotZ);
		}
	}

	private void DeleteWristRope(Hostage h, string why)
	{
		DeletePhysRope(h, why);
		if (h.WristRope == 0)
		{
			return;
		}
		int wristRope = h.WristRope;
		h.WristRope = 0;
		try
		{
			if (N.Exists(wristRope))
			{
				N.Visible(wristRope, on: false);
				N.Detach(wristRope);
				N.SetMission(wristRope);
				N.DeleteObject(wristRope);
				if (N.Exists(wristRope))
				{
					N.DeleteEntity(wristRope);
				}
			}
			Log.Info(h.Label + (N.Exists(wristRope) ? ": wrist rope hidden" : ": wrist rope removed") + " (" + why + ")");
		}
		catch (Exception ex)
		{
			Log.Error("delete wrist rope: " + ex.Message);
		}
	}

	private bool PhysRopeWanted(Hostage h)
	{
		if (!Cfg.HorizontalWristRope || _physRopeBroken || h.MetalCuffs || h.PreferNativeHogtieRope || h.GettingUpUntil != 0 || h.FallState != 0 || (h.Order == HostageOrder.LieDown && !HogtieTerminalCore.KeepRopeLyingDown(HogtieTerminalCore.Enabled)))
		{
			return false;
		}
		if (h.State != HostageState.Bound && h.State != HostageState.Escaping)
		{
			return false;
		}
		try
		{
			if (N.IsHogtied(h.Ped) || N.IsBeingHogtied(h.Ped) || N.IsPlayerCarryingOrPickingUp(h.Ped, N.PlayerPed()) || N.IsRagdoll(h.Ped) || N.IsFalling(h.Ped) || N.IsGettingUp(h.Ped))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private static string WristBoneName(int ped, bool left)
	{
		string[] array = ((!left) ? new string[2] { "MH_R_Wrist", "SKEL_R_Hand" } : new string[2] { "MH_L_Wrist", "SKEL_L_Hand" });
		foreach (string i in array)
		{
			try
			{
				if (N.BoneIndexByName(ped, i) >= 0)
				{
					return i;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private float WristGap(Hostage h, out Vector3 mid)
	{
		mid = N.Coords(h.Ped);
		int i = WristBone(h.Ped, left: true);
		int r = WristBone(h.Ped, left: false);
		if (i < 0 || r < 0)
		{
			return -1f;
		}
		Vector3 a = N.WorldBonePosition(h.Ped, i);
		Vector3 b = N.WorldBonePosition(h.Ped, r);
		mid = new Vector3((a.X + b.X) * 0.5f, (a.Y + b.Y) * 0.5f, (a.Z + b.Z) * 0.5f);
		float num = b.X - a.X;
		float dy = b.Y - a.Y;
		float dz = b.Z - a.Z;
		return (float)Math.Sqrt(num * num + dy * dy + dz * dz);
	}

	private void SyncPhysRope(Hostage h, int now)
	{
		if (!PhysRopeWanted(h))
		{
			if (h.PhysRope != 0)
			{
				DeletePhysRope(h, "not standing tied (state " + h.State.ToString() + ")");
			}
			return;
		}
		try
		{
			if (h.PhysRope != 0)
			{
				if (!N.RopeExists(h.PhysRope) || N.RopeBroken(h.PhysRope))
				{
					DeletePhysRope(h, "rope gone/broken");
					h.PhysRopeNextTry = now + 2000;
				}
				else
				{
					if (now < h.PhysRopeCheckAt)
					{
						return;
					}
					h.PhysRopeCheckAt = now + 250;
					Vector3 mid2;
					float gap = WristGap(h, out mid2);
					if (gap > 0f)
					{
						float want = Math.Max(Cfg.WristRopeMinLength, Math.Min(Cfg.WristRopeMaxLength, gap));
						if (Math.Abs(want - h.PhysRopeLen) > 0.015f)
						{
							N.RopeForceLength(h.PhysRope, want);
							h.PhysRopeLen = want;
						}
					}
				}
			}
			else
			{
				if (now < h.PhysRopeNextTry)
				{
					return;
				}
				h.PhysRopeNextTry = now + 3000;
				string lb = WristBoneName(h.Ped, left: true);
				string rb = WristBoneName(h.Ped, left: false);
				if (lb == null || rb == null)
				{
					LogRl("physrope-bone", 30000, h.Label + ": horizontal wrist rope: no wrist/hand bones");
					h.PhysRopeNextTry = now + 30000;
					return;
				}
				Vector3 mid;
				float g = WristGap(h, out mid);
				float len = Math.Max(Cfg.WristRopeMinLength, Math.Min(Cfg.WristRopeMaxLength, (g > 0f) ? g : 0.2f));
				int rope = N.AddWristRope(mid, len, Cfg.WristRopeType);
				if (rope == 0)
				{
					if (++_physRopeFails >= 5)
					{
						_physRopeBroken = true;
						Log.Error("horizontal wrist rope: ADD_ROPE returned 0 five times - off until reload");
					}
					else
					{
						LogRl("physrope-add", 10000, "horizontal wrist rope: ADD_ROPE returned 0");
					}
					return;
				}
				N.AttachRopeBones(rope, h.Ped, h.Ped, lb, rb);
				N.ActivateRopePhysics(rope);
				if (!string.IsNullOrEmpty(Cfg.WristRopeModel))
				{
					try
					{
						N.RopeWindingAbility(rope, Cfg.WristRopeModel, len);
					}
					catch
					{
					}
				}
				h.PhysRope = rope;
				h.PhysRopeLen = len;
				h.PhysRopeCheckAt = now + 250;
				_physRopeFails = 0;
				int vc = -1;
				try
				{
					vc = N.RopeVertexCount(rope);
				}
				catch
				{
				}
				Log.Info(h.Label + ": horizontal wrist rope ON (rope " + rope + ", type " + Cfg.WristRopeType + ", " + lb + " <-> " + rb + ", gap " + g.ToString("0.000") + " m, length " + len.ToString("0.000") + " m, vertices " + vc + ")");
			}
		}
		catch (Exception ex)
		{
			Log.Error("horizontal wrist rope: " + ex.Message);
			DeletePhysRope(h, "error");
			h.PhysRopeNextTry = now + 30000;
		}
	}

	private bool WoundsSinking(Hostage h, int now)
	{
		if (now < h.SinkPollAt)
		{
			return h.SinkCached;
		}
		h.SinkPollAt = now + 200;
		h.SinkCached = false;
		try
		{
			string t = WoundsQuery(h.Ped);
			h.SinkCached = t.Length > 0 && QVal(t, "sinking") == "1";
		}
		catch
		{
		}
		return h.SinkCached;
	}

	private void DeletePhysRope(Hostage h, string why)
	{
		if (h.PhysRope == 0)
		{
			return;
		}
		int rope = h.PhysRope;
		h.PhysRope = 0;
		h.PhysRopeLen = 0f;
		try
		{
			if (N.RopeExists(rope))
			{
				try
				{
					if (N.Exists(h.Ped))
					{
						N.DetachRopeFromEntity(rope, h.Ped);
					}
				}
				catch
				{
				}
				N.DeleteRope(rope);
			}
			Log.Info(h.Label + ": horizontal wrist rope removed (" + why + ")");
		}
		catch (Exception ex)
		{
			Log.Error("delete horizontal wrist rope: " + ex.Message);
		}
	}

	private void KeepTiedWhileDown(Hostage h, int now, string why)
	{
		if (h.FallState != 3)
		{
			HandOffDowned(h, now, why);
		}
		if (Cfg.FallKeepCuffs && h.NativeCuffed && now >= h.FallCuffAt)
		{
			h.FallCuffAt = now + 400;
			if (!N.IsCuffed(h.Ped))
			{
				N.EnableHandcuffs(h.Ped, on: true);
				LogRl("downcuff-" + h.Ped, 5000, h.Label + ": cuff flag re-asserted while down (" + why + ")");
			}
		}
	}

	private string DownedReason(Hostage h, bool hardOnly = false)
	{
		try
		{
			if (N.IsInjured(h.Ped))
			{
				return "IS_PED_INJURED";
			}
			if (N.IsPedInWrithe(h.Ped) && !HealthyBruiseOnly(h.Ped, out var _))
			{
				return "writhing";
			}
			if (N.IsIncapacitated(h.Ped))
			{
				return "incapacitated";
			}
			if (N.IsFatallyInjured(h.Ped))
			{
				return "fatally injured";
			}
			if (WoundsCantStand(h.Ped, out var cantWhy))
			{
				return "Wounds: can't stand (" + cantWhy + ")";
			}
			string hubWhy = HubAbove(h.Ped);
			if (hubWhy != null)
			{
				return "hub: " + hubWhy;
			}
			if (hardOnly)
			{
				return null;
			}
			int hp = N.Health(h.Ped);
			if (hp > 0 && hp <= Cfg.FallDownedHealth)
			{
				return "health " + hp + " <= " + Cfg.FallDownedHealth;
			}
			if (AppDomain.CurrentDomain.GetData("WoundsMod.v1.Query") is Func<int, string> q)
			{
				string text = q(h.Ped) ?? "";
				if (text.Contains("state=dead"))
				{
					return "Wounds: dead";
				}
				int i = text.IndexOf("blood=");
				if (i >= 0)
				{
					int j = text.IndexOf(';', i);
					if (float.TryParse((j > i) ? text.Substring(i + 6, j - i - 6) : text.Substring(i + 6), NumberStyles.Float, CultureInfo.InvariantCulture, out var blood) && blood < Cfg.FallDownedBlood)
					{
						return "Wounds: blood " + blood.ToString("0") + " < " + Cfg.FallDownedBlood.ToString("0");
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private void HandOffDowned(Hostage h, int now, string why)
	{
		if (h.FallState != 3)
		{
			if (h.FallState == 0)
			{
				h.OrderBeforeFall = ((h.Order == HostageOrder.None || h.Order == HostageOrder.Mount) ? HostageOrder.Stop : h.Order);
			}
			h.FallState = 3;
			h.Downed = true;
			h.DownedSince = now;
			h.DownedClearAt = 0;
			h.PendingAnimDict = null;
			h.GettingUpUntil = 0;
			h.GetUpDict = null;
			StopOverlay(h, "downed");
			if (Cfg.FallKeepCuffs && h.NativeCuffed)
			{
				N.EnableHandcuffs(h.Ped, on: true);
				h.FallCuffAt = now + 150;
			}
			Log.Info(h.Label + ": DOWNED (" + why + "): left to PDOR / Wounds, no forced get-up; hands stay tied" + ((Cfg.FallKeepCuffs && h.NativeCuffed) ? " (cuff flag kept)" : ""));
			Raise("state", h, "downed");
		}
	}

	private bool FallMaintenance(Hostage h, int now)
	{
		if (!Cfg.FallRecovery)
		{
			return false;
		}
		if (h.GettingUpUntil != 0 && h.FallState == 0)
		{
			return false;
		}
		if (h.MountHorse != 0 || N.IsOnMount(h.Ped))
		{
			return false;
		}
		bool flag = N.IsRagdoll(h.Ped) || N.IsFalling(h.Ped);
		if (Cfg.FallKeepCuffs && h.NativeCuffed && h.FallState != 0 && now >= h.FallCuffAt && !N.IsDead(h.Ped))
		{
			h.FallCuffAt = now + 400;
			if (!N.IsCuffed(h.Ped))
			{
				N.EnableHandcuffs(h.Ped, on: true);
				if (!flag && h.FallState != 3)
				{
					N.CuffPed(h.Ped);
				}
			}
		}
		switch (h.FallState)
		{
		case 3:
		{
			if (N.IsDead(h.Ped))
			{
				return true;
			}
			if (flag || DownedReason(h, hardOnly: true) != null || N.IsGettingUp(h.Ped))
			{
				h.DownedClearAt = 0;
				return true;
			}
			float headH = 1f;
			try
			{
				headH = N.BoneCoords(h.Ped, 21030).Z - N.BoneCoords(h.Ped, 56200).Z;
			}
			catch
			{
			}
			if (headH < Cfg.FallLyingHeadHeight && DownedReason(h) != null)
			{
				h.DownedClearAt = 0;
				return true;
			}
			if (h.DownedClearAt == 0)
			{
				if (!HubResumeFast(h, now))
				{
					h.DownedClearAt = now + Cfg.FallDownedRecoverMs;
					return true;
				}
				_hubResumeUntil.Remove(h.Ped);
				h.DownedClearAt = now;
			}
			if (now < h.DownedClearAt)
			{
				return true;
			}
			h.Downed = false;
			h.DownedClearAt = 0;
			h.FallState = 2;
			h.FallAt = now;
			h.FallCheckAt = now;
			if (h.NativeCuffed && Cfg.FallKeepCuffs && !N.IsCuffed(h.Ped))
			{
				Recuff(h, "recovered from downed");
			}
			h.OverlayForceAt = now + 400;
			Log.Info(h.Label + ": no longer downed (" + (now - h.DownedSince) + " ms), cuffed get-up / back to hostage upkeep");
			return true;
		}
		case 0:
			if (!flag)
			{
				return false;
			}
			if (h.Order == HostageOrder.LieDown)
			{
				return false;
			}
			h.FallState = 1;
			h.FallAt = now;
			h.FallRecoveryAttempted = false;
			h.FallTries = 0;
			h.FallNextTry = 0;
			h.OrderBeforeFall = ((h.Order == HostageOrder.None || h.Order == HostageOrder.Mount) ? HostageOrder.Stop : h.Order);
			h.PendingAnimDict = null;
			StopOverlay(h, "ragdoll");
			if (h.NativeCuffed && Cfg.FallKeepCuffs)
			{
				N.EnableHandcuffs(h.Ped, on: true);
				h.FallCuffAt = now + 150;
			}
			Log.Info(h.Label + ": knocked over / shot (ragdoll), " + ((h.NativeCuffed && Cfg.FallKeepCuffs) ? "cuffs KEPT through the fall" : "restraints kept") + "; previous order " + h.OrderBeforeFall);
			return true;
		case 1:
		{
			string text = DownedReason(h);
			if (text != null)
			{
				HandOffDowned(h, now, text);
				return true;
			}
			if (flag)
			{
				int unhorsedUntil = UnhorsedUntil(h.Ped);
				int wait = Math.Min(Cfg.FallRecoverWaitMs, Cfg.FallMaxRagdollMs);
				bool settled = !N.IsFalling(h.Ped) && !N.IsGettingUp(h.Ped);
				_ = h.FallAt;
				Math.Max(wait, 1500);
				float fspd = 1f;
				try
				{
					fspd = N.Speed(h.Ped);
				}
				catch
				{
				}
				if (h.FallTries == 0 && now - h.FallAt >= Math.Max(8000, wait) && now >= unhorsedUntil && settled && fspd < 0.2f && !WoundsCantStand(h.Ped, out var _))
				{
					h.FallRecoveryAttempted = true;
					h.FallTries = 99;
					Log.Info(h.Label + ": ragdoll still not over after " + (now - h.FallAt) + " ms and he isn't hurt - one short ragdoll so the game's own get-up plays (no snap)");
					try
					{
						N.ClearTasks(h.Ped);
						N.SetToRagdoll(h.Ped, 100, 300);
					}
					catch
					{
					}
				}
				return true;
			}
			h.FallState = 2;
			h.FallCheckAt = now + 450;
			return true;
		}
		case 2:
		{
			string text2 = DownedReason(h, hardOnly: true);
			if (text2 != null)
			{
				HandOffDowned(h, now, text2);
				return true;
			}
			if (flag)
			{
				h.FallState = 1;
				return true;
			}
			if (now < h.FallCheckAt)
			{
				return true;
			}
			if (N.IsGettingUp(h.Ped) && now - h.FallAt < 12000)
			{
				h.FallCheckAt = now + 300;
				return true;
			}
			float num = 1f;
			try
			{
				num = N.BoneCoords(h.Ped, 21030).Z - N.BoneCoords(h.Ped, 56200).Z;
			}
			catch
			{
			}
			if (num < Cfg.FallLyingHeadHeight)
			{
				string text3 = DownedReason(h);
				if (text3 != null)
				{
					HandOffDowned(h, now, text3 + ", lying after fall");
					return true;
				}
			}
			h.FallState = 0;
			HostageOrder orderBeforeFall = h.OrderBeforeFall;
			if (num < Cfg.FallLyingHeadHeight)
			{
				Log.Info(h.Label + ": still on the ground after the fall (head " + num.ToString("0.00") + " m over pelvis), cuffed get-up clip");
				h.Order = HostageOrder.Stop;
				h.OrderAfterGetUp = orderBeforeFall;
				h.HasOrderAfterGetUp = true;
				if (!Cfg.GetUpAnim || !StartGetUpClip(h, now, Cfg.FallGetUpName))
				{
					N.ClearTasks(h.Ped);
					Recuff(h, "fall, no get-up clip");
					h.HasOrderAfterGetUp = false;
					h.Order = HostageOrder.None;
					ApplyOrder(h, orderBeforeFall, silent: true);
					SoftOverlayAfterGetUp(h, now);
				}
			}
			else
			{
				Log.Info(h.Label + ": back on his feet after the fall (" + (now - h.FallAt) + " ms)");
				Recuff(h, "after fall");
				h.Order = HostageOrder.None;
				ApplyOrder(h, orderBeforeFall, silent: true);
				SoftOverlayAfterGetUp(h, now);
			}
			return true;
		}
		default:
			return false;
		}
	}

	private bool StartGetUpClip(Hostage h, int now, string clip)
	{
		if (string.IsNullOrEmpty(Cfg.GetUpDict) || !N.AnimDictExists(Cfg.GetUpDict))
		{
			return StartGetUp(h, now);
		}
		h.GetUpPlayerName = null;
		h.GetUpLenMs = Cfg.GetUpMs;
		h.ArrestPending = false;
		N.RequestAnimDict(Cfg.GetUpDict);
		h.GetUpDict = Cfg.GetUpDict;
		h.GetUpName = (string.IsNullOrEmpty(clip) ? Cfg.GetUpName : clip);
		h.GetUpLoadDeadline = now + 1500;
		h.GettingUpUntil = now + Cfg.GetUpMs + 1500;
		TickGetUp(h, now);
		return true;
	}

	private readonly Dictionary<int, int> _kneelHoldAt0160 = new Dictionary<int, int>();

	internal static bool KneelHold0160 = true;

	private void PendingAnim(Hostage h, int now)
	{
		// 0.6.160 (Mike 14 Dec 02:21 "the kneel animation is not continuous, they dont stay kneeling, they get back up"): a man
		// ordered to kneel (or sit) keeps that pose until you order him up - if another task stood him up, the pose is
		// played again (checked every 2 s). Kill switch: Hostage.ini [Restraint] KneelHold=false.
		if (KneelHold0160 && h.PendingAnimDict == null && h.GettingUpUntil == 0 && (h.Order == HostageOrder.Kneel || h.Order == HostageOrder.Sit) && h.State == HostageState.Bound)
		{
			if (!_kneelHoldAt0160.TryGetValue(h.Ped, out var at) || now - at >= 2000 || now < at)
			{
				_kneelHoldAt0160[h.Ped] = now;
				string kd = ((h.Order == HostageOrder.Kneel) ? Cfg.KneelDict : Cfg.SitDict);
				string ka = ((h.Order == HostageOrder.Kneel) ? Cfg.KneelAnim : Cfg.SitAnim);
				bool playing = true;
				try
				{
					playing = N.IsPlayingAnim(h.Ped, kd, ka) || N.IsDead(h.Ped) || N.IsOnMount(h.Ped);
				}
				catch
				{
				}
				if (!playing)
				{
					if (_kneelHoldAt0160.Count > 200)
					{
						_kneelHoldAt0160.Clear();
					}
					Log.Info(h.Label + ": [KNEELHOLD] stood up on his own - " + h.Order.ToString().ToLowerInvariant() + " pose played again");
					QueueFullBodyAnim(h, kd, ka);
					return;
				}
			}
		}
		if (h.PendingAnimDict != null)
		{
			if (N.AnimDictLoaded(h.PendingAnimDict))
			{
				N.PlayAnim(h.Ped, h.PendingAnimDict, h.PendingAnimName, -1, h.PendingAnimFlags, null);
				h.PendingAnimDict = null;
			}
			else if (now > h.PendingAnimDeadline)
			{
				Log.Error("Anim dict didn't load in time: " + h.PendingAnimDict);
				h.PendingAnimDict = null;
				N.StandStill(h.Ped, -1);
			}
			else
			{
				N.RequestAnimDict(h.PendingAnimDict);
			}
		}
	}

	private void QueueFullBodyAnim(Hostage h, string dict, string name)
	{
		if (string.IsNullOrEmpty(dict) || !N.AnimDictExists(dict))
		{
			Log.Error("Anim dict missing: " + dict);
			N.StandStill(h.Ped, -1);
			return;
		}
		N.RequestAnimDict(dict);
		h.PendingAnimDict = dict;
		h.PendingAnimName = name;
		h.PendingAnimFlags = 1;
		h.PendingAnimDeadline = Now + 3000;
		PendingAnim(h, Now);
	}

	internal void ApplyOrder(Hostage h, HostageOrder order, bool silent = false)
	{
		int num = N.PlayerPed();
		int now = Now;
		if (h == null || N.IsPlayerCarryingOrPickingUp(h.Ped, num))
		{
			if (!silent)
			{
				Hint("Put him down first.");
			}
			N.ReleasePlayerControl();
		}
		else
		{
			if (h.State == HostageState.Hogtied && order == HostageOrder.LieDown)
			{
				return;
			}
			if (HogtieTerminalCore.BlockOrder(HogtieTerminalCore.Enabled, h.VanillaHogtied, order == HostageOrder.LieDown))
			{
				if (!silent)
				{
					Hint(h.Shown + " stays hogtied. Carry him (vanilla) - cut him loose first if you want him walking.");
				}
				Log.Info("[HOGTIE] " + h.Label + ": order " + order.ToString() + " ignored - he is hogtied (no untie, no get-up)");
				return;
			}
			if (h.State == HostageState.Surrendered && order != 0)
			{
				Bind(h, now);
				if (order == HostageOrder.Stop)
				{
					return;
				}
			}
			if (h.State == HostageState.Hogtied && order != HostageOrder.LieDown)
			{
				Bind(h, now);
				if (order == HostageOrder.Stop)
				{
					return;
				}
			}
			if (h.FallState == 1 && h.FallTries >= Cfg.GetUpTries)
			{
				h.FallTries = 0;
				h.FallNextTry = 0;
				h.OrderBeforeFall = ((order == HostageOrder.None || order == HostageOrder.Mount || order == HostageOrder.LieDown) ? HostageOrder.Stop : order);
				Log.Info(h.Label + ": order " + order.ToString() + " while on the ground - get-up tries reset");
			}
			if (h.GettingUpUntil != 0)
			{
				h.OrderAfterGetUp = order;
				h.HasOrderAfterGetUp = true;
			}
			else
			{
				if (h.State != HostageState.Bound && (h.State != HostageState.Hogtied || order != HostageOrder.LieDown))
				{
					return;
				}
				if (N.IsOnMount(h.Ped) && order != HostageOrder.Mount)
				{
					N.DismountAnimal(h.Ped);
					h.OrderAfterDismount = order;
					h.MountCheckAt = now + 500;
					h.Order = HostageOrder.Mount;
					return;
				}
				if (h.MountHorse != 0 && order != HostageOrder.Mount)
				{
					EndMountAttempt(h, "order " + order, recuff: true);
				}
				if (h.Order == HostageOrder.Kneel)
				{
					N.StopAnim(h.Ped, Cfg.KneelDict, Cfg.KneelAnim);
				}
				if (h.Order == HostageOrder.Sit)
				{
					N.StopAnim(h.Ped, Cfg.SitDict, Cfg.SitAnim);
				}
				h.PendingAnimDict = null;
				if (order != HostageOrder.Kneel)
				{
					h.ExecutionArmed = false;
				}
				switch (order)
				{
				case HostageOrder.Stop:
					N.StandStill(h.Ped, -1);
					break;
				case HostageOrder.Follow:
					PacifyBound(h, forceClear: true);
					N.FollowOffset(h.Ped, num, new Vector3(0f, 0f - Cfg.FollowDistance, 0f), LeadFollowCore.MoveSpeed(LeadFollowCore.SpeedRow, LeadFollowCore.Mode), 0.5f, LeadFollowCore.WalkOnly(LeadFollowCore.SpeedRow, LeadFollowCore.Mode));
					N.KeepTask(h.Ped, on: true);
					break;
				case HostageOrder.WalkAhead:
					if (!silent || !h.WalkAheadTarget.HasValue)
					{
						Vector3 look = CamForward();
						float horizontal = (float)Math.Sqrt(look.X * look.X + look.Y * look.Y);
						float radians = N.Heading(num) * (float)Math.PI / 180f;
						float x = ((horizontal > 0.01f) ? (look.X / horizontal) : (0f - (float)Math.Sin(radians)));
						float y = ((horizontal > 0.01f) ? (look.Y / horizontal) : ((float)Math.Cos(radians)));
						Vector3 origin = N.Coords(h.Ped);
						float distance = Math.Max(1f, Cfg.WalkAheadLook);
						h.WalkAheadTarget = new Vector3(origin.X + x * distance, origin.Y + y * distance, origin.Z);
						h.WalkAheadHeading = (float)(Math.Atan2(0f - x, y) * 180.0 / Math.PI);
					}
					N.NavTo(h.Ped, h.WalkAheadTarget.Value, 1f, 0.5f, h.WalkAheadHeading);
					break;
				case HostageOrder.Kneel:
					StopOverlay(h, "kneel");
					QueueFullBodyAnim(h, Cfg.KneelDict, Cfg.KneelAnim);
					break;
				case HostageOrder.Sit:
					StopOverlay(h, "sit");
					QueueFullBodyAnim(h, Cfg.SitDict, Cfg.SitAnim);
					break;
				case HostageOrder.LieDown:
					StopOverlay(h, "lie down");
					if (!HogtieTerminalCore.KeepRopeLyingDown(HogtieTerminalCore.Enabled))
					{
						DeleteWristRope(h, "lie down");
					}
					else
					{
						Log.Info(h.Label + ": lie down - hands stay tied (wrist rope kept, cuffs kept)");
					}
					StripLassoObjects(h.Ped, "lie down");
					if (!h.NativeCuffed)
					{
						N.EnableHandcuffs(h.Ped, on: true);
						N.CuffPed(h.Ped);
						h.NativeCuffed = true;
					}
					N.ClearTasks(h.Ped);
					N.BlockEvents(h.Ped, on: true);
					if (!LieFlowDrop(h, Now))
					{
						N.SetToRagdoll(h.Ped, 1200, 1800);
						h.LieKoAt = Now + 1500;
					}
					h.PreferNativeHogtieRope = false;
					h.HogtieWanted = false;
					h.State = HostageState.Bound;
					h.Order = HostageOrder.LieDown;
					if (!silent)
					{
						Hint(h.Shown + " is down, hands tied.");
					}
					Raise("state", h, "order:LieDown");
					return;
				case HostageOrder.Mount:
					if (!StartMount(h, num, now))
					{
						return;
					}
					break;
				}
				h.Order = order;
				if (order == HostageOrder.Stop || order == HostageOrder.Follow || order == HostageOrder.WalkAhead)
				{
					h.OverlayForceAt = now + 400;
				}
				if (!silent && order != HostageOrder.Stop)
				{
					Hint(h.Shown + ": " + OrderText(order));
				}
				Raise("state", h, "order:" + order);
			}
		}
	}

	private void CheckArmedRearGrab(int player)
	{
		if (!Cfg.GrabEnabled || !N.IsGrappling(player) || N.GrappleStyle(player) != N.Hash("GS_FACE_TO_BACK") || !N.IsGrappleSidearm(N.CurrentWeapon(player)) || List.Any((Hostage h) => h.Grabbed))
		{
			return;
		}
		int target = N.MeleeTarget(player);
		if (target == 0 || target == player || !N.Exists(target) || N.IsDead(target) || !N.IsHuman(target) || !N.IsBeingGrappled(target))
		{
			return;
		}
		Hostage h2 = Find(target);
		if (h2 == null)
		{
			if (ActiveCount >= Cfg.MaxHostages || CapturesBlocked(out var _))
			{
				return;
			}
			h2 = Track(target, CaptureSource.HoldUp, HostageState.Surrendered);
			HoldUpMgr?.Forget(target);
			Raise("captured", h2, "rear_grapple");
		}
		StartGrab(h2, armed: true);
	}

	internal void StartGrab(Hostage h, bool armed = false)
	{
		if (h == null || h.Finished || h.Grabbed)
		{
			return;
		}
		if (!Cfg.GrabEnabled)
		{
			Hint("Grab is off in Hostage.ini [Grab].");
			return;
		}
		int num = N.PlayerPed();
		int now = Now;
		if (num == 0 || N.IsOnMount(num) || N.IsOnMount(h.Ped))
		{
			Hint("Get off the horse first.");
			return;
		}
		if (Cfg.BlockArmedCapture && N.HasWeaponInHand(h.Ped))
		{
			Hint("He's still armed - make him drop it / disarm him");
			return;
		}
		if (h.State != HostageState.Surrendered && h.State != HostageState.Bound)
		{
			Hint("You can only grab a man standing with his hands up or tied.");
			return;
		}
		if (h.GettingUpUntil != 0 || h.FallState != 0)
		{
			Hint("Wait a moment.");
			return;
		}
		if (List.Any((Hostage other) => other != h && other.Grabbed))
		{
			Hint("Let go of your current hostage first.");
			return;
		}
		if (armed && !N.IsGrappleSidearm(N.CurrentWeapon(num)))
		{
			Hint("Draw a pistol or revolver first.");
			return;
		}
		bool num2 = h.State == HostageState.Bound;
		h.GrabPrior = h.State;
		h.GrabPriorOrder = ((h.Order == HostageOrder.None) ? HostageOrder.Stop : h.Order);
		if (h.Order == HostageOrder.Kneel)
		{
			N.StopAnim(h.Ped, Cfg.KneelDict, Cfg.KneelAnim);
		}
		if (h.Order == HostageOrder.Sit)
		{
			N.StopAnim(h.Ped, Cfg.SitDict, Cfg.SitAnim);
		}
		if (h.MountHorse != 0)
		{
			EndMountAttempt(h, "grabbed", recuff: true);
		}
		h.PendingAnimDict = null;
		h.GrabWasCuffed = false;
		if (num2 && h.NativeCuffed && !N.IsCuffed(h.Ped))
		{
			Recuff(h, "grab start");
		}
		h.GrabMode = (armed ? "shoot" : "escort");
		h.Grabbed = true;
		h.GrabVanilla = false;
		h.GrabScripted = false;
		h.GrabAttached = false;
		h.GrabWalkClip = false;
		h.GrabAt = now;
		h.GrabLastSeen = now;
		h.GrabNextRefresh = 0;
		h.GrabClipAt = 0;
		h.GrabCuffCheckAt = 0;
		h.GrabOverlayAt = 0;
		N.RequestAnimDict(GrabVictimDict);
		N.RequestAnimDict(GrabAttackerDict);
		N.BlockEvents(h.Ped, on: true);
		if (armed)
		{
			StartRearGrapple(h, num);
			Hint("Rear grapple. Aim to use your sidearm.");
		}
		else
		{
			StartNativeDrag(h, num);
			Hint(EscortLetGoCore.GrabHint(h.Shown, EscortLetGoCore.Enabled));
		}
		Raise("state", h, "grabbed");
	}

	private void StartRearGrapple(Hostage h, int player)
	{
		h.RearGrappleAiming = false;
		N.RequestAnimDict("mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker");
		N.RequestAnimDict("mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim");
		N.RequestAnimDict("mech_grapple@pistol@_male@_ambient@_healthy@back@_streamed");
		N.ClearTasks(h.Ped);
		N.SetHeading(h.Ped, N.Heading(player));
		N.AttachToBone(h.Ped, player, 0, new Vector3(0f, Cfg.RearGrappleForwardM, 0f), Vector3.Zero);
		h.GrabReattachAt = Now;
		h.GrabReattachN = 0;
		h.GrabAttached = true;
		h.GrabScripted = true;
		Log.Info(h.Label + ": armed rear grapple started");
	}

	private void MaintainRearGrapple(Hostage h, int player, int now)
	{
		if (!N.IsGrappleSidearm(N.CurrentWeapon(player)))
		{
			ReleaseGrab(h, "rear grapple interrupted");
			return;
		}
		if (N.IsRagdoll(h.Ped) || N.IsRagdoll(player))
		{
			if (now - h.GrabLastSeen > 400)
			{
				ReleaseGrab(h, "rear grapple interrupted");
			}
			return;
		}
		h.GrabLastSeen = now;
		if (!N.IsAttachedTo(h.Ped, player))
		{
			if (now - h.GrabAt >= 0 && now - h.GrabAt < Cfg.RearGrappleAttachGraceMs)
			{
				if (now - h.GrabReattachAt < Cfg.RearGrappleReattachEveryMs && now >= h.GrabReattachAt)
				{
					return;
				}
				h.GrabReattachAt = now;
				h.GrabReattachN++;
				try
				{
					if (N.IsEntityAttachedToAnything(h.Ped))
					{
						N.Detach(h.Ped);
					}
				}
				catch
				{
				}
				N.SetHeading(h.Ped, N.Heading(player));
				N.AttachToBone(h.Ped, player, 0, new Vector3(0f, Cfg.RearGrappleForwardM, 0f), Vector3.Zero);
				Log.Info(h.Label + ": rear grapple re-attach #" + h.GrabReattachN + " (" + (now - h.GrabAt) + " ms in; cuffed=" + N.IsCuffed(h.Ped) + " ragdoll=" + N.IsRagdoll(h.Ped) + ")");
			}
			else
			{
				ReleaseGrab(h, "rear grapple attachment lost after " + h.GrabReattachN + " re-attach tries");
			}
		}
		else if (!N.AnimDictLoaded("mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker") || !N.AnimDictLoaded("mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim"))
		{
			if (now - h.GrabAt > 4000)
			{
				ReleaseGrab(h, "rear grapple clips did not load");
			}
		}
		else
		{
			bool aiming = N.ControlPressed(4165969743u) || N.DisabledPressed(4165969743u);
			bool walking = !aiming && N.Speed(player) > (h.GrabWalkClip ? 0.22f : 0.42f);
			if (h.GrabClipAt == 0 || aiming != h.RearGrappleAiming || walking != h.GrabWalkClip)
			{
				string oldClip = (h.GrabWalkClip ? "walk_fwd" : "idle");
				string clip = (walking ? "walk_fwd" : "idle");
				N.StopAnim(player, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker", oldClip);
				N.StopAnim(h.Ped, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim", oldClip);
				N.PlayAnim(player, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker", clip, -1, aiming ? 134298649 : 25, aiming ? "norightarm_filter" : null);
				N.PlayAnim(h.Ped, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim", clip, -1, 1, null);
				h.RearGrappleAiming = aiming;
				h.GrabWalkClip = walking;
				h.GrabClipAt = now;
			}
			if (h.GrabPrior == HostageState.Bound && h.NativeCuffed && !N.IsCuffed(h.Ped))
			{
				Recuff(h, "armed rear grapple");
			}
		}
	}

	private void PrepareDragPeds(Hostage h, int player)
	{
		N.HolsterForDrag(player);
		StopOverlay(h, "native drag");
		N.ClearTasks(h.Ped);
		if (N.HasWeaponInHand(h.Ped) || N.IsArmed(h.Ped))
		{
			N.DropHeldWeapon(h.Ped);
		}
		if (PlayerAnimWatchCore.Enabled)
		{
			_pawDragSet = true;
		}
		int[] array = new int[2] { player, h.Ped };
		foreach (int ped in array)
		{
			N.SetPedConfigFlag(ped, 301, value: true);
			N.ClearGrappleFlag(ped, 2);
			N.ActionDisable(ped, 23, on: false);
		}
	}

	private void StartNativeDrag(Hostage h, int player)
	{
		uint style = N.Hash(Cfg.GrabEscortStyle);
		uint animation = N.Hash(Cfg.GrabEscortAnim);
		try
		{
			PrepareDragPeds(h, player);
			N.SetGrappleAnim(player, animation);
			N.SetGrappleStyle(player, style);
			N.SetGrappleAnim(h.Ped, animation);
			N.SetGrappleStyle(h.Ped, style);
			N.IntoGrappleStyled(player, h.Ped);
			N.ForceMotionState(player, 247561816u);
			N.ForceMotionState(h.Ped, 247561816u);
			N.RefreshPedAnimation(player);
			N.RefreshPedAnimation(h.Ped);
			N.ActionDisable(h.Ped, 23, on: true);
			N.RequestAnimDict(GrabVictimDict);
			N.RequestAnimDict(GrabAttackerDict);
			Log.Info(h.Label + ": escort hold requested (style " + Cfg.GrabEscortStyle + " / " + Cfg.GrabEscortAnim + ")");
		}
		catch (Exception ex)
		{
			Log.Error("native drag: " + ex.Message);
			StartScriptedEscort(h, player, "native drag setup failed");
		}
	}

	private void StartScriptedEscort(Hostage h, int player, string why)
	{
		try
		{
			Log.Info(h.Label + ": scripted escort hold (" + why + ")");
			N.HolsterForDrag(player);
			N.ClearTasks(h.Ped);
			N.RequestAnimDict(GrabVictimDict);
			N.RequestAnimDict(GrabAttackerDict);
			N.AttachToBone(h.Ped, player, 0, new Vector3(Cfg.GrabHoldX, Cfg.GrabHoldY, 0f), Vector3.Zero);
			h.GrabAttached = true;
			h.GrabScripted = true;
			h.GrabVanilla = false;
			h.GrabWalkClip = false;
			h.GrabClipAt = 0;
			if (h.GrabPrior == HostageState.Bound && h.NativeCuffed && !N.IsCuffed(h.Ped))
			{
				Recuff(h, "scripted escort");
			}
		}
		catch (Exception ex)
		{
			Log.Error("scripted escort: " + ex.Message);
			ReleaseGrab(h, "scripted escort setup failed");
		}
	}

	private void MaintainScriptedEscort(Hostage h, int player, int now)
	{
		if (N.IsRagdoll(h.Ped) || N.IsRagdoll(player) || N.IsDead(player))
		{
			ReleaseGrab(h, "scripted escort interrupted");
			return;
		}
		if (!N.IsAttachedTo(h.Ped, player))
		{
			try
			{
				N.AttachToBone(h.Ped, player, 0, new Vector3(Cfg.GrabHoldX, Cfg.GrabHoldY, 0f), Vector3.Zero);
				h.GrabAttached = true;
			}
			catch
			{
				ReleaseGrab(h, "scripted escort attachment lost");
				return;
			}
		}
		if (!N.AnimDictLoaded(GrabAttackerDict) || !N.AnimDictLoaded(GrabVictimDict))
		{
			N.RequestAnimDict(GrabVictimDict);
			N.RequestAnimDict(GrabAttackerDict);
			if (now - h.GrabAt > 4000)
			{
				ReleaseGrab(h, "scripted escort clips did not load");
			}
			return;
		}
		bool walking = N.Speed(player) > (h.GrabWalkClip ? 0.22f : 0.42f);
		if (h.GrabClipAt == 0 || walking != h.GrabWalkClip)
		{
			string oldClip = (h.GrabWalkClip ? "walk_fwd" : "idle");
			string clip = (walking ? "walk_fwd" : "idle");
			N.StopAnim(player, GrabAttackerDict, oldClip);
			N.StopAnim(h.Ped, GrabVictimDict, oldClip);
			N.PlayAnim(player, GrabAttackerDict, clip, -1, 25, null);
			N.PlayAnim(h.Ped, GrabVictimDict, clip, -1, 1, null);
			h.GrabWalkClip = walking;
			h.GrabClipAt = now;
		}
		if (h.GrabPrior == HostageState.Bound && h.NativeCuffed && !N.IsCuffed(h.Ped))
		{
			Recuff(h, "scripted escort");
		}
	}

	private void RestrainedMeleeGuard(int now)
	{
		if (!Cfg.RestrainedNoMelee || now < _nextNoMelee)
		{
			return;
		}
		_nextNoMelee = now + 150;
		int player = N.PlayerPed();
		HashSet<int> want = new HashSet<int>();
		foreach (Hostage h in List)
		{
			if (h.Finished || !N.Exists(h.Ped) || N.IsDead(h.Ped) || h.State == HostageState.Hanging)
			{
				continue;
			}
			bool restrained = h.State == HostageState.Bound || h.State == HostageState.Hogtied || h.NativeCuffed || h.MetalCuffs;
			bool hogtied = false;
			bool rag = false;
			try
			{
				hogtied = N.IsHogtied(h.Ped) || N.IsBeingHogtied(h.Ped);
				restrained = restrained || hogtied || N.IsCuffed(h.Ped);
				rag = N.IsRagdoll(h.Ped);
			}
			catch
			{
			}
			if (!restrained)
			{
				continue;
			}
			bool downNow = hogtied || rag;
			try
			{
				downNow = downNow || N.IsPedInWrithe(h.Ped) || HoldUpLying(h.Ped);
			}
			catch
			{
			}
			if (downNow && !h.Grabbed)
			{
				try
				{
					N.ActionDisable(h.Ped, 23, on: false);
				}
				catch
				{
				}
				if (_noMelee.Contains(h.Ped))
				{
					LogRl("nomelee-down-" + h.Ped, 5000, "restrained no-melee: " + h.Label + " is down - melee flags off so you can kick/stomp him");
				}
				continue;
			}
			want.Add(h.Ped);
			try
			{
				N.SetPedConfigFlag(h.Ped, 26, value: false);
			}
			catch
			{
			}
			int[] noMeleeFlags = NoMeleeFlags;
			foreach (int f2 in noMeleeFlags)
			{
				N.SetPedConfigFlag(h.Ped, f2, value: true);
			}
			noMeleeFlags = NoFightAttrs;
			foreach (int a2 in noMeleeFlags)
			{
				try
				{
					N.CombatAttr(h.Ped, a2, on: false);
				}
				catch
				{
				}
			}
			if (_noMelee.Add(h.Ped))
			{
				Log.Info("restrained no-melee: " + h.Label + " can't melee/disarm/rob now");
			}
			bool fighting = false;
			try
			{
				fighting = N.IsInCombatWith(h.Ped, player) || Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { h.Ped }) || Function.Call<bool>(5213464110014277518uL, new InputArgument[2] { h.Ped, player });
			}
			catch
			{
			}
			if (rag || h.GettingUpUntil != 0 || h.WoundsSinking)
			{
				continue;
			}
			if (Cfg.PushNoHitBack)
			{
				bool youPush = false;
				try
				{
					youPush = Function.Call<bool>(15909556250171936727uL, new InputArgument[1] { player }) && Function.Call<int>(1775519886837546297uL, new InputArgument[1] { player }) == h.Ped;
				}
				catch
				{
				}
				if (youPush)
				{
					h.PushSeenAt = now;
				}
				if (now < h.ShoveUntil || (h.PushSeenAt != 0 && now - h.PushSeenAt < Cfg.PushNoHitBackMs))
				{
					continue;
				}
			}
			if (Cfg.TiedHitBackBlock && !h.Grabbed && now - h.HitBackClearAt >= Cfg.TiedHitBackClearMs)
			{
				bool heSwings = false;
				try
				{
					heSwings = !N.IsBeingGrappled(h.Ped) && Function.Call<int>(1775519886837546297uL, new InputArgument[1] { h.Ped }) == player && Function.Call<bool>(15909556250171936727uL, new InputArgument[1] { h.Ped });
				}
				catch
				{
				}
				if (heSwings)
				{
					h.HitBackClearAt = now;
					try
					{
						N.ClearTasksNow(h.Ped);
						N.BlockEvents(h.Ped, on: true);
						N.ClearCombat(h.Ped);
						noMeleeFlags = NoFightAttrs;
						foreach (int a in noMeleeFlags)
						{
							try
							{
								N.CombatAttr(h.Ped, a, on: false);
							}
							catch
							{
							}
						}
						if (h.NativeCuffed)
						{
							Recuff(h, "hit-back clear");
						}
						HostageOrder ho = h.Order;
						if (ho == HostageOrder.None || ho == HostageOrder.LieDown || ho == HostageOrder.Mount)
						{
							ho = HostageOrder.Stop;
						}
						ApplyOrder(h, ho, silent: true);
						h.OverlayForceAt = now + 200;
					}
					catch
					{
					}
					LogRl("hitback-" + h.Ped, 1000, "TIED HIT-BACK blocked: " + h.Label + " swung at you - tasks wiped, combat off, order re-applied");
					continue;
				}
			}
			if (now < h.ShoveUntil)
			{
				continue;
			}
			bool playerMelee = false;
			try
			{
				playerMelee = h.Grabbed || N.IsBeingGrappled(h.Ped) || N.Grappler(h.Ped) == player || N.IsGrappling(player) || Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { player }) || Function.Call<bool>(15909556250171936727uL, new InputArgument[1] { player });
			}
			catch
			{
			}
			if (playerMelee)
			{
				_playerMeleeUntil[h.Ped] = now + 3000;
				_fightSince.Remove(h.Ped);
				continue;
			}
			if (_playerMeleeUntil.TryGetValue(h.Ped, out var pmu) && now < pmu)
			{
				_fightSince.Remove(h.Ped);
				continue;
			}
			if (!fighting)
			{
				_fightSince.Remove(h.Ped);
			}
			else if (!_fightSince.ContainsKey(h.Ped))
			{
				_fightSince[h.Ped] = now;
			}
			if (fighting && now - _fightSince[h.Ped] < 1200)
			{
				continue;
			}
			if (!hogtied && h.FallState == 0)
			{
				try
				{
					N.BlockEvents(h.Ped, on: true);
				}
				catch
				{
				}
			}
			if (!fighting || hogtied || now < h.CombatClearAt)
			{
				continue;
			}
			h.CombatClearAt = now + 3000;
			_fightSince.Remove(h.Ped);
			try
			{
				N.ClearTasks(h.Ped);
				N.BlockEvents(h.Ped, on: true);
				if (h.NativeCuffed)
				{
					Recuff(h, "no-melee combat clear");
				}
				HostageOrder o = h.Order;
				if (o == HostageOrder.None || o == HostageOrder.LieDown || o == HostageOrder.Mount)
				{
					o = HostageOrder.Stop;
				}
				if (!h.Grabbed)
				{
					ApplyOrder(h, o, silent: true);
				}
				h.OverlayForceAt = now + 200;
				LogRl("nomelee-clear-" + h.Ped, 1000, "restrained no-melee: " + h.Label + " was in combat/melee with the player while tied - tasks cleared, events blocked, order " + o.ToString() + " re-applied");
			}
			catch (Exception ex)
			{
				LogRl("nomelee-clear-err", 5000, "restrained no-melee clear: " + ex.Message);
			}
		}
		List<int> drop = new List<int>();
		foreach (int p2 in _noMelee)
		{
			if (!want.Contains(p2))
			{
				drop.Add(p2);
			}
		}
		foreach (int p in drop)
		{
			_noMelee.Remove(p);
			try
			{
				if (N.Exists(p))
				{
					int[] noMeleeFlags = NoMeleeFlags;
					foreach (int f in noMeleeFlags)
					{
						N.SetPedConfigFlag(p, f, value: false);
					}
					N.SetPedConfigFlag(p, 26, value: false);
				}
			}
			catch
			{
			}
		}
	}

	private void BlockForeignDragInput()
	{
		if (!Cfg.BlockDragForciblyInput || string.IsNullOrWhiteSpace(Cfg.DragForciblyInput))
		{
			return;
		}
		bool needed = false;
		for (int j = 0; j < List.Count; j++)
		{
			Hostage h2 = List[j];
			if (!h2.Finished && h2.Grabbed)
			{
				needed = true;
				break;
			}
		}
		if (!needed)
		{
			int player = N.PlayerPed();
			if (player != 0)
			{
				Vector3 ppos = N.Coords(player);
				float radius = ((Cfg.OrdersRadius > 0f) ? Cfg.OrdersRadius : 3f);
				for (int i = 0; i < List.Count; i++)
				{
					Hostage h = List[i];
					if (!h.Finished && (h.State == HostageState.Surrendered || h.State == HostageState.Bound) && DistTo(h.Ped, ppos) <= radius)
					{
						needed = true;
						break;
					}
				}
				if (!needed && HoldUpMgr != null && HoldUpMgr.NearestSurrendered(ppos, radius) != 0)
				{
					needed = true;
				}
			}
		}
		if (!needed)
		{
			return;
		}
		try
		{
			N.DisableControlExempt(N.Hash(Cfg.DragForciblyInput.Trim()), "grab-hostage");
		}
		catch
		{
		}
	}

	private void ClearDragFlags(int player, int ped)
	{
		try
		{
			if (player != 0)
			{
				_pawDragSet = false;
				N.SetPedConfigFlag(player, 301, value: false);
				N.ClearGrappleFlag(player, 2);
				N.ActionDisable(player, 23, on: false);
			}
			if (ped != 0 && N.Exists(ped))
			{
				N.SetPedConfigFlag(ped, 301, value: false);
				N.ClearGrappleFlag(ped, 2);
				N.ActionDisable(ped, 23, on: false);
			}
		}
		catch
		{
		}
	}

	private bool GrabMaintenance(Hostage h, int now, int player, float dist)
	{
		if (!h.Grabbed)
		{
			return false;
		}
		if (N.IsDead(player) || N.IsOnMount(player) || dist > 8f)
		{
			ReleaseGrab(h, "hold interrupted");
			return true;
		}
		if (h.GrabMode == "shoot")
		{
			MaintainRearGrapple(h, player, now);
			return true;
		}
		if (Cfg.GrabNoSprint)
		{
			N.DisableControlExempt(2415687126u, "grab-hostage");
		}
		BlockForeignDragInput();
		if (h.GrabScripted)
		{
			MaintainScriptedEscort(h, player, now);
			return true;
		}
		if ((N.IsGrappling(player) || N.IsBeingGrappled(h.Ped) || N.Grappler(h.Ped) == player) && (N.GrappleStyle(player) == N.Hash(Cfg.GrabEscortStyle) || N.GrappleStyle(h.Ped) == N.Hash(Cfg.GrabEscortStyle)))
		{
			if (!h.GrabVanilla)
			{
				h.GrabVanilla = true;
				Log.Info(h.Label + ": escort hold verified");
			}
			h.GrabLastSeen = now;
			if (h.GrabPrior == HostageState.Bound && h.NativeCuffed && !N.IsCuffed(h.Ped))
			{
				Recuff(h, "escort hold");
			}
			return true;
		}
		if (!h.GrabVanilla && now - h.GrabAt >= Cfg.GrabVerifyMs)
		{
			StartScriptedEscort(h, player, "native hold did not start (style=0x" + N.GrappleStyle(player).ToString("X8") + ")");
			return true;
		}
		if (h.GrabVanilla && now - h.GrabLastSeen > 700)
		{
			Log.Info(h.Label + ": escort hold ended");
			ReleaseGrab(h, "escort hold ended");
		}
		return true;
	}

	private void EndGrabVisuals(Hostage h, int pl)
	{
		try
		{
			if (h.GrabAttached)
			{
				N.Detach(h.Ped);
				h.GrabAttached = false;
			}
			if (h.GrabMode == "shoot")
			{
				N.StopAnim(h.Ped, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim", "idle");
				N.StopAnim(h.Ped, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@victim", "walk_fwd");
				N.StopAnim(pl, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker", "walk_fwd");
				N.StopAnim(pl, "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker", "idle");
				h.RearGrappleAiming = false;
			}
			N.StopAnim(h.Ped, GrabVictimDict, "walk_fwd");
			N.StopAnim(h.Ped, GrabVictimDict, "idle");
			N.StopAnim(pl, GrabAttackerDict, "walk_fwd");
			N.StopAnim(pl, GrabAttackerDict, "idle");
			if (h.GrabMode == "escort" && (N.IsBeingGrappled(h.Ped) || N.Grappler(h.Ped) == pl || N.IsGrappling(pl)))
			{
				N.ClearTasks(pl);
				N.ClearTasks(h.Ped);
			}
		}
		catch (Exception ex)
		{
			Log.Error("grab cleanup: " + ex.Message);
		}
	}

	private void WalkIntoNudge(Hostage h, int player, Vector3 ppos, int now)
	{
		if (!Cfg.WalkIntoNudge || h.Grabbed || h.ShoveUntil != 0 || (h.State != HostageState.Bound && h.State != HostageState.Surrendered) || LieDownCore.SkipWalkIntoNudge(LieDownCore.Enabled, h.Order == HostageOrder.LieDown))
		{
			return;
		}
		try
		{
			if (N.IsRagdoll(h.Ped) || N.IsHogtied(h.Ped) || N.IsOnMount(h.Ped) || N.IsOnMount(player) || h.GettingUpUntil != 0 || h.FallState != 0)
			{
				return;
			}
			float d = DistTo(h.Ped, ppos);
			if (d > Cfg.NudgeDistance || N.Speed(player) < 0.25f)
			{
				return;
			}
			Vector3 vector = N.Coords(h.Ped);
			float dx = vector.X - ppos.X;
			float dy = vector.Y - ppos.Y;
			float len = (float)Math.Sqrt(dx * dx + dy * dy);
			if (len < 0.01f)
			{
				return;
			}
			float num = N.Heading(player) * (float)Math.PI / 180f;
			float fx = 0f - (float)Math.Sin(num);
			float fy = (float)Math.Cos(num);
			if (!((dx * fx + dy * fy) / len < 0.5f))
			{
				h.ShoveUntil = now + Cfg.NudgeWindowMs;
				N.BlockEvents(h.Ped, on: false);
				N.KeepTask(h.Ped, on: false);
				N.SetPedConfigFlag(h.Ped, 26, value: false);
				if (h.State == HostageState.Bound)
				{
					StopOverlay(h, "walk-into nudge");
				}
				LogRl("nudge-" + h.Ped, 3000, h.Label + ": you walked into him (" + d.ToString("0.00") + " m) - task lock/overlay released " + Cfg.NudgeWindowMs + " ms so the vanilla bump/hand push plays");
			}
		}
		catch
		{
		}
	}

	internal void ShoveFromRearGrapple(Hostage h)
	{
		if (h != null && h.Grabbed && !(h.GrabMode != "shoot") && N.Exists(h.Ped) && !N.IsDead(h.Ped))
		{
			if (!N.AnimDictLoaded("mech_grapple@pistol@_male@_ambient@_healthy@back@_streamed"))
			{
				N.RequestAnimDict("mech_grapple@pistol@_male@_ambient@_healthy@back@_streamed");
				return;
			}
			int ped = N.PlayerPed();
			h.ShoveUntil = Now + 1150;
			ReleaseGrab(h, "shoved forward from rear grapple");
			N.PlayAnim(ped, "mech_grapple@pistol@_male@_ambient@_healthy@back@_streamed", "throw_fwd_att", 1150, 0, null);
			N.PlayAnim(h.Ped, "mech_grapple@pistol@_male@_ambient@_healthy@back@_streamed", "throw_fwd_vic", 1150, 0, null);
			Log.Info(h.Label + ": paired forward shove (no ragdoll launch)");
		}
	}

	internal void ReleaseGrab(Hostage h, string why)
	{
		if (h == null || !h.Grabbed)
		{
			return;
		}
		int num = N.PlayerPed();
		h.Grabbed = false;
		bool num2 = h.GrabScripted && !h.GrabAttached;
		if (h.GrabMode == "escort" && !h.GrabScripted)
		{
			try
			{
				if (num != 0 && (h.GrabVanilla || N.IsGrappling(num) || N.Grappler(h.Ped) == num))
				{
					N.SetGrappleAction(num, N.Hash("ACT_GRAPPLE_THROW_FRONT"));
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("escort release action: " + ex.Message);
			}
		}
		EndGrabVisuals(h, num);
		ClearDragFlags(num, h.Ped);
		if (num2)
		{
			N.ClearTasks(h.Ped);
		}
		Log.Info(h.Label + ": GRAB end (" + why + "), back to " + h.GrabPrior.ToString() + "/" + h.GrabPriorOrder);
		if (!N.Exists(h.Ped) || N.IsDead(h.Ped))
		{
			return;
		}
		if (h.GrabPrior == HostageState.Bound)
		{
			h.State = HostageState.Bound;
			if (h.NativeCuffed && !N.IsCuffed(h.Ped))
			{
				Recuff(h, "grab released");
			}
			if (h.ShoveUntil > Now)
			{
				return;
			}
			if (N.IsRagdoll(h.Ped))
			{
				h.Order = h.GrabPriorOrder;
				return;
			}
			h.Order = HostageOrder.None;
			ApplyOrder(h, HostageOrder.Stop, silent: true);
			h.OverlayForceAt = Now + 300;
		}
		else
		{
			h.State = HostageState.Surrendered;
			if (h.ShoveUntil > Now)
			{
				return;
			}
			N.HandsUp(h.Ped, -1, num);
		}
		Hint(h.Shown + ": let go.");
		Raise("state", h, "grab_released");
		PersistNotifyPlaced(h);
	}

	internal void GrabHandsUp(int ped, bool armed = false)
	{
		TakeSurrendered(ped, tie: false);
		Hostage hostage = Find(ped);
		if (hostage != null)
		{
			StartGrab(hostage, armed);
		}
		else
		{
			Log.Info("grab: couldn't take ped " + ped + " as a hostage first");
		}
	}

	internal void ShooAway(int ped)
	{
		Hostage hostage = Find(ped);
		if (hostage != null)
		{
			if (hostage.Grabbed)
			{
				ReleaseGrab(hostage, "told to run");
			}
			if (HoldUpMgr != null)
			{
				HoldUpMgr.MarkBusy(ped, 8000);
			}
			ReleaseOne(hostage, "told_to_run", flee: true);
			N.ReleasePlayerControl();
			Hint(hostage.Shown + " runs for it.");
			Log.Info("hands-up ped " + ped + " told to run (hostage released)");
			RaisePed("letgo", ped, "told_to_run");
			return;
		}
		if (HoldUpMgr != null)
		{
			HoldUpMgr.MarkBusy(ped, 8000);
			HoldUpMgr.Forget(ped);
		}
		if (N.Exists(ped) && !N.IsDead(ped))
		{
			N.BlockEvents(ped, on: false);
			N.KeepTask(ped, on: false);
			N.ClearTasks(ped);
			N.SmartFlee(ped, N.PlayerPed(), 150f);
			N.ReleasePlayerControl();
			Hint("He runs for it.");
			Log.Info("hands-up ped " + ped + " told to run (TASK_SMART_FLEE_PED)");
			RaisePed("letgo", ped, "told_to_run");
		}
	}

	internal void RobHandsUp(int ped)
	{
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			return;
		}
		if (_robbed.Contains(ped))
		{
			Hint("You already robbed him.");
		}
		else
		{
			if (_robPed != 0)
			{
				return;
			}
			int ped2 = N.PlayerPed();
			_robPed = ped;
			_robAt = Now;
			_robVanilla = false;
			_robAnimUntil = 0;
			try
			{
				N.RequestAnimDict(Cfg.DisarmDict);
			}
			catch
			{
			}
			try
			{
				if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict))
				{
					N.RequestAnimDict(Cfg.HandsUpAnimDict);
				}
			}
			catch
			{
			}
			if (HoldUpMgr != null)
			{
				HoldUpMgr.MarkBusy(ped, 10000);
			}
			try
			{
				N.RobPed(ped2, ped);
				Log.Info("rob: vanilla TASK_ROB_PED issued on ped " + ped);
			}
			catch (Exception ex)
			{
				Log.Error("TASK_ROB_PED: " + ex.Message);
			}
			PlantRobVictim(ped, aggressive: true);
		}
	}

	private void RobTick(int now)
	{
		if (_robPed == 0)
		{
			return;
		}
		int robPed = _robPed;
		if (!N.Exists(robPed) || N.IsDead(robPed))
		{
			RestoreRobMove(robPed);
			_robPed = 0;
			return;
		}
		PlantRobVictim(robPed, !_robVanilla);
		bool flag = false;
		try
		{
			flag = N.IsBeingRobbed(robPed);
		}
		catch
		{
		}
		if (flag)
		{
			if (!_robVanilla)
			{
				_robVanilla = true;
				Log.Info("rob: vanilla robbery running on ped " + robPed);
			}
		}
		else if (_robVanilla)
		{
			_robPed = 0;
			_robbed.Add(robPed);
			Log.Info("rob: vanilla robbery finished on ped " + robPed);
			KeepHandsUpAfterRob(robPed);
		}
		else if (_robAnimUntil != 0)
		{
			if (now >= _robAnimUntil)
			{
				_robAnimUntil = 0;
				_robPed = 0;
				_robbed.Add(robPed);
				int cents = Cfg.RobMinCents + _rng.Next(Math.Max(1, Cfg.RobMaxCents - Cfg.RobMinCents + 1));
				try
				{
					N.AddCash(cents);
					Hint("You took $" + cents / 100 + "." + (cents % 100).ToString("00") + " off him.");
					Log.Info("rob: scripted rob done on ped " + robPed + " (" + Cfg.DisarmDict + "/" + Cfg.DisarmClip + "), gave $" + ((double)cents / 100.0).ToString("0.00"));
				}
				catch (Exception ex)
				{
					Log.Error("rob cash: " + ex.Message);
					Hint("He had nothing on him.");
				}
				try
				{
					N.StopAnim(N.PlayerPed(), Cfg.DisarmDict, Cfg.DisarmClip);
				}
				catch
				{
				}
				KeepHandsUpAfterRob(robPed);
			}
		}
		else
		{
			if (now - _robAt < 1200)
			{
				return;
			}
			int pl = N.PlayerPed();
			bool played = false;
			try
			{
				if (N.AnimDictLoaded(Cfg.DisarmDict))
				{
					N.PlayAnim(pl, Cfg.DisarmDict, Cfg.DisarmClip, Cfg.RobAnimMs, 1, null);
					played = true;
				}
			}
			catch
			{
			}
			_robAnimUntil = now + ((!played) ? 1 : Cfg.RobAnimMs);
			Log.Info("rob: vanilla TASK_ROB_PED didn't start in 1.2 s on ped " + robPed + ", scripted rob" + (played ? (" - " + Cfg.DisarmDict + "/" + Cfg.DisarmClip + " " + Cfg.RobAnimMs + " ms on you") : " (clip not loaded, no anim)"));
		}
	}

	private void PlantRobVictim(int ped, bool aggressive)
	{
		try
		{
			if (ped == 0 || !N.Exists(ped) || N.IsDead(ped) || N.IsRagdoll(ped) || N.IsPedInWrithe(ped) || N.IsGettingUp(ped))
			{
				return;
			}
			N.BlockEvents(ped, on: true);
			N.KeepTask(ped, on: true);
			N.FleeAttributesOff(ped);
			N.MaxMoveBlend(ped, 0f);
			N.DesiredMoveBlend(ped, 0f);
			bool loop = false;
			try
			{
				if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
				{
					loop = N.IsPlayingAnim(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName);
				}
			}
			catch
			{
			}
			float spd = 0f;
			try
			{
				spd = N.Speed(ped);
			}
			catch
			{
			}
			if (aggressive && (!loop || !(spd <= 0.15f)) && !loop)
			{
				try
				{
					N.ClearTasks(ped);
				}
				catch
				{
				}
				try
				{
					N.StandStill(ped, -1);
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
				{
					N.PlayAnim(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
				}
				else
				{
					N.HandsUpFlags(ped, Cfg.HandsUpTaskMs, N.PlayerPed(), 1);
				}
				N.KeepTask(ped, on: true);
			}
		}
		catch
		{
		}
	}

	private static void RestoreRobMove(int ped)
	{
		try
		{
			if (ped != 0 && N.Exists(ped))
			{
				N.MaxMoveBlend(ped, 3f);
			}
		}
		catch
		{
		}
	}

	private void KeepHandsUpAfterRob(int ped)
	{
		RestoreRobMove(ped);
		try
		{
			N.ReleasePlayerControl();
		}
		catch
		{
		}
		Hostage hostage = Find(ped);
		if (hostage != null && hostage.State == HostageState.Surrendered)
		{
			N.HandsUp(hostage.Ped, -1, N.PlayerPed());
		}
		else
		{
			if (hostage != null || HoldUpMgr == null || !HoldUpMgr.IsSurrendered(ped))
			{
				return;
			}
			if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
			{
				try
				{
					N.StandStill(ped, -1);
				}
				catch
				{
				}
				N.PlayAnim(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
				N.KeepTask(ped, on: true);
			}
			else
			{
				N.HandsUpFlags(ped, Cfg.HandsUpTaskMs, N.PlayerPed(), 1);
			}
		}
	}

	internal bool WasRobbed(int ped)
	{
		return _robbed.Contains(ped);
	}

	private int FindHorse(Hostage h, int player, out int seat, out string why)
	{
		seat = Cfg.MountSeat;
		why = null;
		Vector3 vector = N.Coords(h.Ped);
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		if (N.IsOnMount(player))
		{
			list.Add(new KeyValuePair<int, string>(N.GetMount(player), "your mount"));
		}
		int num = N.ActiveHorse();
		if (num != 0)
		{
			list.Add(new KeyValuePair<int, string>(num, "your horse"));
		}
		int num2 = 0;
		try
		{
			num2 = N.LastMount(player);
		}
		catch
		{
		}
		if (num2 != 0)
		{
			list.Add(new KeyValuePair<int, string>(num2, "your last mount"));
		}
		string text = null;
		foreach (KeyValuePair<int, string> item in list)
		{
			string text2 = HorseUsable(item.Key, player, vector, Math.Min(Cfg.HorseMaxDistance, Cfg.PlayerHorsePreferDistance), ref seat);
			if (text2 == null)
			{
				why = item.Value + " (within " + Cfg.PlayerHorsePreferDistance.ToString("0") + " m, preferred)";
				return item.Key;
			}
			if (text == null)
			{
				text = item.Value + ": " + text2;
			}
		}
		int num3 = 0;
		float num4 = float.MaxValue;
		int num5 = seat;
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (handle == 0 || handle == h.Ped || N.IsHuman(handle) || !N.IsHorseModel(N.Model(handle)))
				{
					continue;
				}
				float num6 = DistTo(handle, vector);
				if (!(num6 > Cfg.HorseSearchRadius) && !(num6 >= num4))
				{
					int seat2 = Cfg.MountSeat;
					if (HorseUsable(handle, player, vector, Cfg.HorseSearchRadius, ref seat2) == null)
					{
						num3 = handle;
						num4 = num6;
						num5 = seat2;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("horse scan: " + ex.Message);
		}
		if (num3 != 0)
		{
			seat = num5;
			bool mine = list.Any((KeyValuePair<int, string> kv) => kv.Key == num3);
			why = "nearest free horse (" + num4.ToString("0.0") + " m" + (mine ? ", yours" : ", not yours") + ", model 0x" + N.Model(num3).ToString("X8") + ")";
			return num3;
		}
		why = (text ?? "no horse of yours") + "; no free horse within " + Cfg.HorseSearchRadius.ToString("0") + " m";
		return 0;
	}

	private string HorseUsable(int horse, int player, Vector3 from, float maxDist, ref int seat)
	{
		if (horse == 0 || !N.Exists(horse))
		{
			return "doesn't exist";
		}
		if (N.IsDead(horse))
		{
			return "dead";
		}
		float num = DistTo(horse, from);
		if (num > maxDist)
		{
			return "too far (" + num.ToString("0") + " m)";
		}
		int num2 = 0;
		try
		{
			num2 = N.RiderOf(horse);
		}
		catch
		{
		}
		if (num2 != 0 && num2 != player)
		{
			return "someone else is riding it";
		}
		int num3 = Cfg.MountSeat;
		if (num3 == -1 && num2 == player)
		{
			num3 = 0;
		}
		bool flag = true;
		try
		{
			flag = N.MountSeatFree(horse, num3);
		}
		catch
		{
		}
		if (!flag)
		{
			return "seat " + num3 + " taken";
		}
		seat = num3;
		return null;
	}

	private bool StartMount(Hostage h, int player, int now)
	{
		int seat;
		string why;
		int num = FindHorse(h, player, out seat, out why);
		if (num == 0)
		{
			Log.Info(h.Label + ": mount refused: " + why);
			Hint(h.Shown + ": no horse he can get on (" + why + ").");
			return false;
		}
		StopOverlay(h, "mount");
		h.NoCuffOnMount = false;
		if (h.NativeCuffed && !Cfg.MountKeepCuffs)
		{
			N.EnableHandcuffs(h.Ped, on: false);
			N.UncuffPed(h.Ped);
			h.MountCuffLifted = true;
		}
		else
		{
			h.MountCuffLifted = false;
		}
		N.ClearTasks(h.Ped);
		if (h.NativeCuffed && Cfg.MountKeepCuffs)
		{
			N.EnableHandcuffs(h.Ped, on: true);
		}
		N.MountAnimal(h.Ped, num, Cfg.MountWarpMs, seat);
		h.MountHorse = num;
		h.MountSeatUsed = seat;
		h.MountStartedAt = now;
		h.MountFallbackAt = now + Cfg.MountFallbackMs;
		h.MountWarped = false;
		h.MountWasSeated = false;
		h.MountSeatedAt = 0;
		h.MountRecuffed = false;
		h.MountCheckAt = now + 250;
		h.OrderAfterDismount = HostageOrder.None;
		Log.Info(h.Label + ": mount -> " + why + " horse=" + num + " seat=" + seat + " dist=" + DistTo(num, N.Coords(h.Ped)).ToString("0.0") + " rider=" + SafeRider(num) + " (TASK_MOUNT_ANIMAL, cuffs " + ((h.NativeCuffed && Cfg.MountKeepCuffs) ? "KEPT" : "lifted") + ", warp fallback in " + Cfg.MountFallbackMs + " ms)");
		return true;
	}

	private static int SafeRider(int horse)
	{
		try
		{
			return N.RiderOf(horse);
		}
		catch
		{
			return -1;
		}
	}

	private void EndMountAttempt(Hostage h, string reason, bool recuff)
	{
		Log.Info(h.Label + ": mount attempt ended (" + reason + ")");
		h.MountHorse = 0;
		h.MountCheckAt = ((h.OrderAfterDismount != 0) ? h.MountCheckAt : 0);
		if (recuff && h.MountCuffLifted && !N.IsOnMount(h.Ped))
		{
			Recuff(h, "mount ended");
		}
		h.MountCuffLifted = false;
	}

	private void Recuff(Hostage h, string why)
	{
		if (h.NativeCuffed)
		{
			N.CuffPed(h.Ped);
			N.EnableHandcuffs(h.Ped, on: true);
			Log.Info(h.Label + ": cuffs on (" + why + ")");
		}
	}

	private void MountMaintenance(Hostage h, int now)
	{
		if (h.MountCheckAt == 0 || now < h.MountCheckAt)
		{
			return;
		}
		h.MountCheckAt = now + 250;
		if (h.OrderAfterDismount != 0)
		{
			if (N.IsOnFoot(h.Ped) && !N.IsOnMount(h.Ped))
			{
				HostageOrder orderAfterDismount = h.OrderAfterDismount;
				h.OrderAfterDismount = HostageOrder.None;
				h.MountCheckAt = 0;
				h.MountHorse = 0;
				h.MountCuffLifted = false;
				Recuff(h, "dismounted");
				h.Order = HostageOrder.Stop;
				ApplyOrder(h, orderAfterDismount);
				h.OverlayForceAt = now + 300;
			}
		}
		else if (h.Order != HostageOrder.Mount || h.MountHorse == 0)
		{
			h.MountCheckAt = 0;
		}
		else if (!N.Exists(h.MountHorse) || N.IsDead(h.MountHorse))
		{
			Hint(h.Shown + ": the horse is gone.");
			EndMountAttempt(h, "horse gone/dead", recuff: true);
			h.Order = HostageOrder.None;
			ApplyOrder(h, HostageOrder.Stop, silent: true);
		}
		else if (N.IsOnMount(h.Ped))
		{
			if (!h.MountWasSeated)
			{
				h.MountWasSeated = true;
				h.MountSeatedAt = now;
				Log.Info(h.Label + ": seated on horse " + h.MountHorse + " after " + (now - h.MountStartedAt) + " ms" + (h.MountWarped ? " (warped)" : ""));
			}
			if (Cfg.MountKeepCuffs)
			{
				if (h.NativeCuffed && !h.MountRecuffed)
				{
					h.MountRecuffed = true;
					Recuff(h, "seated, re-applied straight away");
					h.MountCuffLifted = false;
				}
			}
			else if (h.MountCuffLifted && !h.NoCuffOnMount && now - h.MountSeatedAt > 1000)
			{
				Recuff(h, "seated");
				h.MountCuffLifted = false;
			}
		}
		else if (h.MountWasSeated)
		{
			if (Cfg.MountKeepCuffs)
			{
				if (!h.NoCuffOnMount && now - h.MountSeatedAt < 4000)
				{
					h.NoCuffOnMount = true;
					Log.Info(h.Label + ": came off the horse right after seating: re-seating once, cuffs stay on");
					h.MountWasSeated = false;
					h.MountRecuffed = false;
					h.MountWarped = false;
					h.MountStartedAt = now;
					h.MountFallbackAt = now + 300;
				}
				else
				{
					Log.Info(h.Label + ": off the horse (thrown / knocked off), back to standing tied");
					EndMountAttempt(h, "came off the horse", recuff: true);
					Recuff(h, "off the horse");
					h.Order = HostageOrder.None;
					ApplyOrder(h, HostageOrder.Stop, silent: true);
				}
			}
			else if (!h.NoCuffOnMount && !h.MountCuffLifted && now - h.MountSeatedAt < 4000)
			{
				h.NoCuffOnMount = true;
				Log.Info(h.Label + ": fell off the horse right after the cuffs went on: riding without the cuff flag from now on, re-seating");
				N.EnableHandcuffs(h.Ped, on: false);
				N.UncuffPed(h.Ped);
				h.MountCuffLifted = true;
				h.MountWasSeated = false;
				h.MountWarped = false;
				h.MountStartedAt = now;
				h.MountFallbackAt = now + 500;
			}
			else
			{
				Log.Info(h.Label + ": off the horse (thrown / knocked off), back to standing tied");
				EndMountAttempt(h, "came off the horse", recuff: true);
				h.Order = HostageOrder.None;
				ApplyOrder(h, HostageOrder.Stop, silent: true);
			}
		}
		else if (!h.MountWarped && now >= h.MountFallbackAt)
		{
			h.MountWarped = true;
			Log.Info(h.Label + ": TASK_MOUNT_ANIMAL didn't seat him in " + (now - h.MountStartedAt) + " ms (ragdoll=" + N.IsRagdoll(h.Ped) + " cuffed=" + N.IsCuffed(h.Ped) + " dist=" + DistTo(h.MountHorse, N.Coords(h.Ped)).ToString("0.0") + " seatFree=" + SeatFreeSafe(h.MountHorse, h.MountSeatUsed) + "), SET_PED_ONTO_MOUNT seat " + h.MountSeatUsed);
			N.ClearTasksNow(h.Ped);
			N.SetOntoMount(h.Ped, h.MountHorse, h.MountSeatUsed);
			if (h.NativeCuffed && Cfg.MountKeepCuffs)
			{
				Recuff(h, "warped onto horse " + h.MountHorse);
				h.MountRecuffed = true;
			}
		}
		else if (h.MountWarped && now >= h.MountFallbackAt + 2000)
		{
			Log.Info(h.Label + ": mount FAILED: still not on horse " + h.MountHorse + " after the warp (seat " + h.MountSeatUsed + ", seatFree=" + SeatFreeSafe(h.MountHorse, h.MountSeatUsed) + ", rider=" + SafeRider(h.MountHorse) + "). Try MountSeat = -1 in Hostage.ini if no one rides that horse.");
			Hint(h.Shown + " couldn't get on the horse.");
			EndMountAttempt(h, "failed", recuff: true);
			Recuff(h, "mount failed");
			h.Order = HostageOrder.None;
			ApplyOrder(h, HostageOrder.Stop, silent: true);
		}
	}

	private static bool SeatFreeSafe(int horse, int seat)
	{
		try
		{
			return N.MountSeatFree(horse, seat);
		}
		catch
		{
			return false;
		}
	}

	private static string OrderText(HostageOrder o)
	{
		return o switch
		{
			HostageOrder.Follow => "following you.", 
			HostageOrder.WalkAhead => "walking ahead. He walks in the direction you gave him.", 
			HostageOrder.Kneel => "on his knees.", 
			HostageOrder.Sit => "sitting down.", 
			HostageOrder.Mount => "getting on the horse.", 
			HostageOrder.LieDown => "lying down.", 
			_ => "staying put.", 
		};
	}

	internal void OpenHostageMenu(int ped)
	{
		Hostage h = null;
		try
		{
			if (ped != 0)
			{
				h = Find(ped);
			}
		}
		catch
		{
		}
		_menu.OpenFor(h);
		if (_menu.Open)
		{
			Log.Info("hostage menu opened" + ((h != null) ? (" for " + h.Label) : ""));
		}
	}

	internal Hostage TrackFromPrompt(int ped)
	{
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			return null;
		}
		Hostage h = Find(ped);
		if (h != null)
		{
			return h;
		}
		if (!CanStartCaptureSilently())
		{
			return null;
		}
		return Track(ped, CaptureSource.HoldUp, HostageState.Surrendered);
	}

	internal void HelpNativeCarry(int ped)
	{
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			return;
		}
		int pl = N.PlayerPed();
		try
		{
			if (pl != 0 && (N.IsPlayerCarryingOrPickingUp(ped, pl) || N.IsCarryingSomething(pl)))
			{
				return;
			}
			if (Cfg.PinClearLassoGround)
			{
				N.ClearGroundAnchor(ped);
			}
			int st = 0;
			try
			{
				st = N.CarriableState(ped);
			}
			catch
			{
			}
			bool cant = false;
			string why;
			try
			{
				cant = WoundsCantStand(ped, out why);
			}
			catch
			{
			}
			bool lying = false;
			try
			{
				lying = HoldUp.IsLying(ped);
			}
			catch
			{
			}
			bool rag = false;
			bool writhe = false;
			try
			{
				rag = N.IsRagdoll(ped);
				writhe = N.IsPedInWrithe(ped);
			}
			catch
			{
			}
			if (Cfg.BodyStateGates)
			{
				string bs = null;
				try
				{
					bs = WoundsBody(ped);
				}
				catch
				{
				}
				Hostage lieH = null;
				try
				{
					lieH = Find(ped);
				}
				catch
				{
				}
				if (LieDownCore.SkipVanillaGetUp(LieDownCore.Enabled, lieH != null && lieH.Order == HostageOrder.LieDown))
				{
					ArmLieDownCarry(lieH, Environment.TickCount);
					if (_koSkipLogged.Add(-ped))
					{
						if (_koSkipLogged.Count > 256)
						{
							_koSkipLogged.Clear();
						}
						Log.Info("native-carry: ped " + ped + " is a lie-down captive (Wounds '" + (string.IsNullOrEmpty(bs) ? "awake" : bs) + "') - stay down, vanilla pick-up/hogtie armed");
					}
					return;
				}
				if (bs != "unconscious" && bs != "lfd")
				{
					WritheArm(ped, bs, cant, lying, rag, writhe);
					if (_koSkipLogged.Add(-ped))
					{
						if (_koSkipLogged.Count > 256)
						{
							_koSkipLogged.Clear();
						}
						Log.Info("native-carry: ped " + ped + " is '" + (string.IsNullOrEmpty(bs) ? "no Wounds answer" : bs) + "' per Wounds - no hogtie flag / task clear / KO from Hostage, vanilla gets him up");
					}
					return;
				}
			}
			if (Cfg.CarryAllowHogtieFlag && (cant || rag || writhe || lying))
			{
				try
				{
					N.SetLassoHogtieFlag(ped, 0, value: true);
				}
				catch
				{
				}
			}
			if (WoundsOut(ped, out why))
			{
				return;
			}
			if (Cfg.CarryRespectHold)
			{
				string holder = null;
				try
				{
					holder = KatHold.HeldByOther(ped);
				}
				catch
				{
				}
				if (holder != null)
				{
					if (_koSkipLogged.Add(ped))
					{
						if (_koSkipLogged.Count > 256)
						{
							_koSkipLogged.Clear();
						}
						Log.Info("native-carry: ped " + ped + " held by " + holder + " - no task clear / KO from Hostage");
					}
					return;
				}
			}
			if (st >= 3 || N.IsHogtied(ped) || N.IsBeingHogtied(ped) || (!(cant || rag || writhe) && !(Cfg.CarryUnconsciousPose && lying)))
			{
				return;
			}
			try
			{
				N.KeepTask(ped, on: false);
				N.ClearTasks(ped);
			}
			catch
			{
			}
			if (!cant && !rag && !writhe)
			{
				return;
			}
			int nowKo = Environment.TickCount;
			if (_koAt.TryGetValue(ped, out var lastKo) && nowKo - lastKo < Cfg.CarryKoRetryMs && nowKo >= lastKo)
			{
				return;
			}
			if (_koAt.Count > 256)
			{
				_koAt.Clear();
			}
			_koAt[ped] = nowKo;
			try
			{
				if (!N.DeadNpc(ped))
				{
					Function.Call(17943510727269112360uL, ped, 0f, false);
				}
			}
			catch
			{
			}
			KoLimpLog(ped, st);
		}
		catch (Exception ex)
		{
			Log.Dbg("native-carry help: " + ex.Message);
		}
	}

	internal void VanillaPickup(int ped)
	{
		HelpNativeCarry(ped);
	}

	private void PickupRetryTick(int now)
	{
	}

	internal void Interrogate(Hostage h, string info)
	{
		if (h == null || h.Ped == 0)
		{
			return;
		}
		if (Cfg.BodyStateGates && WoundsOut(h.Ped, out var bsI) && bsI != "dead")
		{
			Log.Info("interrogate " + (info ?? "?") + " ped=" + h.Ped + " refused: Wounds says " + bsI);
			Hint((NemesisBridge.NameOf(h.Ped) ?? "He") + " is out cold.");
			return;
		}
		int t0 = Environment.TickCount;
		if (!NemesisInterrogate.Pending || NemesisInterrogate.LastPed != h.Ped)
		{
			if (NemesisInterrogate.RecentlyOpened(h.Ped, t0))
			{
				Log.Info("interrogate " + (info ?? "?") + " ped=" + h.Ped + " ignored: menu opened " + (t0 - NemesisInterrogate.OpenedAt) + " ms ago (double fire)");
			}
			else
			{
				_interroH = h;
				_interroInfo = info ?? "?";
				NemesisInterrogate.Begin(h.Ped, Environment.TickCount, Cfg);
				InterrogatePump(Environment.TickCount);
			}
		}
	}

	private void InterrogatePump(int now)
	{
		if (!NemesisInterrogate.Pending)
		{
			return;
		}
		string why;
		int r = NemesisInterrogate.Pump(now, Cfg, out why);
		if (r == 0)
		{
			return;
		}
		Hostage h = _interroH;
		int ped = NemesisInterrogate.LastPed;
		if (r > 0)
		{
			Log.Info("interrogate " + _interroInfo + " ped=" + ped + " -> Nemesis menu (" + why + ")");
			if (h != null)
			{
				Raise("interrogated", h, _interroInfo);
			}
		}
		else
		{
			Hint("The interrogation menu didn't start" + (string.IsNullOrEmpty(why) ? "." : (" (" + why + ").")));
			Log.Info("interrogate " + _interroInfo + " ped=" + ped + " failed: " + (why ?? "?"));
		}
		_interroH = null;
	}

	internal void ArmShootExecution(Hostage h)
	{
		if (h.State == HostageState.Hogtied)
		{
			h.ExecutionArmed = true;
			Hint("He's tied on the ground. Do it.");
		}
		else
		{
			ApplyOrder(h, HostageOrder.Kneel, silent: true);
			h.ExecutionArmed = true;
			Hint(h.Shown + " is on his knees. Do it.");
		}
	}

	internal void CutHangRope(Hostage h)
	{
		_hanging.Cut(h);
	}

	internal void KeepLyingDown(Hostage h, int now)
	{
		KeepLieDownStay(h, now);
	}

	internal void StripLassoObjects(int ped, string why)
	{
		if (ped == 0 || !N.Exists(ped) || (Cfg.TieYourLassoCompat && why != "cut rope" && why != "metal cuffs"))
		{
			return;
		}
		int removed = 0;
		try
		{
			Vector3 pos = N.Coords(ped);
			string[] array = new string[11]
			{
				"p_cs_lasso01x", "p_lasso02x", "p_cs_nooselasso01x", "p_cs_noose01xb", "p_cs_rope01xb", "p_cs_rope05x", "p_cs_rope06x", "s_ropenoir01x", "p_ropehandyhanger01x", "p_cs_lemoinerope01x",
				"s_hangingtree_ropes01x"
			};
			for (int j = 0; j < array.Length; j++)
			{
				uint model = N.Hash(array[j]);
				for (int i = 0; i < 4; i++)
				{
					int obj = N.ClosestObjectOfType(pos, 4f, model);
					if (obj == 0 || !N.Exists(obj))
					{
						break;
					}
					bool attached = false;
					try
					{
						attached = N.IsAttachedTo(obj, ped) || N.IsAttachedTo(ped, obj);
					}
					catch
					{
					}
					if (!attached && DistTo(obj, pos) > 3.5f)
					{
						break;
					}
					try
					{
						N.Detach(obj);
					}
					catch
					{
					}
					try
					{
						N.DeleteObject(obj);
					}
					catch
					{
						try
						{
							N.DeleteEntity(obj);
						}
						catch
						{
						}
					}
					removed++;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("strip lasso: " + ex.Message);
		}
		if (removed > 0)
		{
			Log.Info("stripped " + removed + " lasso/rope object(s) off ped " + ped + " (" + why + ")");
		}
	}

	internal bool TryCutRopeNearby()
	{
		int player = N.PlayerPed();
		if (player == 0 || N.IsDead(player) || N.IsOnMount(player))
		{
			Hint("Get off the horse and stand by the rope.");
			return false;
		}
		Vector3 ppos = N.Coords(player);
		Hostage hang = (from h in List
			where !h.Finished && h.RopeId != 0 && (h.State == HostageState.Hanging || h.State == HostageState.Dead) && N.Exists(h.Ped) && DistTo(h.Ped, ppos) <= Cfg.HangMaxHostageDistance
			orderby DistTo(h.Ped, ppos)
			select h).FirstOrDefault();
		if (hang != null)
		{
			CutHangRope(hang);
			return true;
		}
		int target = 0;
		float best = 4f;
		foreach (Hostage h3 in List)
		{
			if (!h3.Finished && N.Exists(h3.Ped))
			{
				float d2 = DistTo(h3.Ped, ppos);
				if (d2 < best)
				{
					best = d2;
					target = h3.Ped;
				}
			}
		}
		if (target == 0)
		{
			try
			{
				Ped[] allPeds = World.GetAllPeds();
				foreach (Ped ped in allPeds)
				{
					if (ped == null)
					{
						continue;
					}
					int handle = ped.Handle;
					if (handle != 0 && handle != player && N.IsHuman(handle))
					{
						float d = DistTo(handle, ppos);
						if (d < best)
						{
							best = d;
							target = handle;
						}
					}
				}
			}
			catch
			{
			}
		}
		if (target != 0)
		{
			StripLassoObjects(target, "cut rope");
			Hostage h2 = Find(target);
			if (h2 != null && h2.RopeId != 0)
			{
				CutHangRope(h2);
			}
			Hint("Rope cut.");
			return true;
		}
		Hint("No rope to cut.");
		return false;
	}

	internal int FindCuttableRopePed(Vector3 ppos, float radius)
	{
		foreach (Hostage h in List)
		{
			if (!h.Finished && h.RopeId != 0 && N.Exists(h.Ped) && DistTo(h.Ped, ppos) <= radius)
			{
				return h.Ped;
			}
		}
		return 0;
	}

	internal void TryHang(Hostage h)
	{
		_hanging.TryHang(h);
	}

	private void ScanAllies()
	{
		Hostage[] array = List.Where((Hostage h) => !h.Finished && (h.State == HostageState.Bound || h.State == HostageState.Surrendered)).ToArray();
		Hostage[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].AlliesNear = false;
		}
		int num = N.PlayerPed();
		Vector3[] array3 = array.Select((Hostage h) => N.Coords(h.Ped)).ToArray();
		float allyRadius = Cfg.AllyRadius;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle == 0 || handle == num || Find(handle) != null)
			{
				continue;
			}
			Vector3 a = N.Coords(handle);
			for (int j = 0; j < array.Length; j++)
			{
				if (!array[j].AlliesNear && !(Dist(a, array3[j]) > allyRadius))
				{
					if (N.IsDead(handle) || !N.IsHuman(handle) || N.IsPlayerPed(handle))
					{
						break;
					}
					if (N.RelGroup(handle) == array[j].OriginalRelGroup && (!Cfg.AllyMustBeArmed || N.IsArmed(handle)))
					{
						array[j].AlliesNear = true;
					}
				}
			}
		}
	}

	private void EscapeCheck(Hostage h, int dt, float dist, Vector3 camPos, Vector3 camFwd, bool aimedAt)
	{
		if (!Cfg.EscapeEnabled)
		{
			return;
		}
		if (h.Grabbed)
		{
			h.LookAwayMs = (h.FarMs = (h.AllyMs = 0f));
			return;
		}
		if (h.State == HostageState.Bound && (h.MetalCuffs ? (!CuffedEscapeAllowed(h)) : (!Cfg.TiedCanEscape)))
		{
			h.LookAwayMs = (h.FarMs = (h.AllyMs = 0f));
			return;
		}
		if (h.GettingUpUntil != 0 || aimedAt || dist <= Cfg.EscapeSafeDistance || dist <= Cfg.TalkStayM)
		{
			h.LookAwayMs = (h.FarMs = (h.AllyMs = 0f));
			return;
		}
		Vector3 vector = N.Coords(h.Ped) - camPos;
		float num = (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z);
		float num2 = 0f;
		if (num > 0.01f)
		{
			float val = (vector.X * camFwd.X + vector.Y * camFwd.Y + vector.Z * camFwd.Z) / num;
			num2 = (float)(Math.Acos(Math.Max(-1f, Math.Min(1f, val))) * 180.0 / Math.PI);
		}
		h.LookAwayMs = ((num2 > Cfg.LookAwayAngle && !aimedAt) ? (h.LookAwayMs + (float)dt) : 0f);
		h.FarMs = ((dist > Cfg.FarDistance) ? (h.FarMs + (float)dt) : 0f);
		h.AllyMs = ((Cfg.AlliesTriggerEscape && h.AlliesNear && !aimedAt) ? (h.AllyMs + (float)dt) : 0f);
		string text = null;
		if (h.LookAwayMs >= Cfg.LookAwaySeconds * 1000f)
		{
			text = "lookaway";
			h.LookAwayMs = 0f;
		}
		else if (h.FarMs >= Cfg.FarSeconds * 1000f)
		{
			text = "far";
			h.FarMs = 0f;
		}
		else if (h.AllyMs >= Cfg.AllySeconds * 1000f)
		{
			text = "allies";
			h.AllyMs = 0f;
		}
		int escChance = ((h.MetalCuffs && h.State == HostageState.Bound) ? Cfg.CuffRunChancePercent : Cfg.EscapeChancePercent);
		if (text != null && (escChance >= 100 || _rng.Next(100) < escChance))
		{
			StartEscape(h, N.PlayerPed(), text);
		}
	}

	private void StartEscape(Hostage h, int player, string reason)
	{
		int nowE = Now;
		if (h.LastEscapeAt != 0 && nowE - h.LastEscapeAt < Cfg.EscapeCooldownMs)
		{
			LogRl("esc-cd-" + h.Ped, 10000, h.Label + ": escape (" + reason + ") skipped, cooldown " + (Cfg.EscapeCooldownMs - (nowE - h.LastEscapeAt)) / 1000 + " s left (one deliberate attempt, not a loop)");
			return;
		}
		h.LastEscapeAt = nowE;
		Log.Info(h.Label + ": ESCAPE attempt (" + reason + "), next one possible in " + Cfg.EscapeCooldownMs / 1000 + " s");
		if (h.Order == HostageOrder.Kneel)
		{
			N.StopAnim(h.Ped, Cfg.KneelDict, Cfg.KneelAnim);
		}
		if (h.Order == HostageOrder.Sit)
		{
			N.StopAnim(h.Ped, Cfg.SitDict, Cfg.SitAnim);
		}
		if (h.State == HostageState.Hogtied)
		{
			N.ClearTasksNow(h.Ped);
		}
		else
		{
			N.ClearTasks(h.Ped);
		}
		h.State = HostageState.Escaping;
		h.EscapeReason = reason;
		if (h.MetalCuffs)
		{
			OnCuffedRun(h);
		}
		h.AimMs = 0f;
		N.SmartFlee(h.Ped, player, 250f);
		Hint(h.Shown + " is making a run for it! Aim at him to stop him.");
		Raise("state", h, "escaping:" + reason);
	}

	private void Recapture(Hostage h, int player)
	{
		N.ClearTasks(h.Ped);
		if (h.MetalCuffs)
		{
			OnCuffedRecaptured(h);
		}
		h.AimMs = 0f;
		if (h.NativeCuffed || h.OverlayWanted)
		{
			h.State = HostageState.Bound;
			h.Order = HostageOrder.None;
			ApplyOrder(h, HostageOrder.Stop, silent: true);
		}
		else
		{
			h.State = HostageState.Surrendered;
			N.HandsUp(h.Ped, -1, player);
		}
		Hint(h.Shown + " stopped.");
		Raise("recaptured", h, "aim");
	}

	private void OnHostageDied(Hostage h, int player, int now)
	{
		int num = 0;
		uint num2 = 0u;
		try
		{
			num = N.SourceOfDeath(h.Ped);
			num2 = N.CauseOfDeath(h.Ped);
		}
		catch
		{
		}
		bool num3 = h.State == HostageState.Hanging;
		h.State = HostageState.Dead;
		h.DeadAt = now;
		if (num3)
		{
			Raise("executed", h, "hanged", player, num2);
		}
		else if (num == player)
		{
			string detail = ((num2 != 0 && (num2 == _unarmed || N.IsMeleeWeapon(num2))) ? "melee" : "shot");
			Raise("executed", h, detail, num, num2);
		}
		else
		{
			Raise("died", h, (num != 0) ? "other_killer" : "unknown", num, num2);
		}
		PersistForget(h, "died");
		if (h.RopeId == 0 && h.AnchorObj == 0 && (!h.DiedTied || !Cfg.DeadKeepTied))
		{
			Forget(h);
			h.Finished = true;
		}
	}

	private static void ClearHostageBlip(Hostage h)
	{
		N.RemoveBlip(h.MapBlip);
		h.MapBlip = 0;
	}

	private static string GunName(string w)
	{
		string[] array = w.Replace("weapon_", "").Split('_');
		string text = array[0];
		string text2 = string.Join(" ", array.Skip(1));
		Func<string, string> func = (string x) => string.Join(" ", from y in x.Split(' ')
			where y.Length > 0
			select char.ToUpper(y[0]) + y.Substring(1));
		switch (text)
		{
		case "melee":
		case "thrown":
			return func(text2);
		case "sniperrifle":
			return func(text2) + " Rifle";
		default:
			return ((text2.Length > 0) ? (func(text2) + " ") : "") + func(text);
		}
	}

	internal void Disarm(Hostage h)
	{
		if (h != null)
		{
			if (h.Grabbed)
			{
				Hint(h.Shown + ": can't search him right now (let go first).");
				Log.Info(h.Label + ": disarm refused (grabbed=" + h.Grabbed + " fallState=" + h.FallState + ")");
			}
			else
			{
				DisarmPed(h.Ped);
			}
		}
	}

	internal static bool DisarmToHands0147 = true;

	private bool _dsEquipped0147;

	internal void DisarmPed(int ped)
	{
		Hostage h = Find(ped);
		string label = ((h != null) ? h.Shown : ("ped " + ped));
		if (!Cfg.DisarmEnabled)
		{
			Log.Info("disarm: off in Hostage.ini [Disarm] Enabled");
			return;
		}
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			Hint("That person cannot be searched.");
			Log.Info("disarm: refused, " + label + " missing/dead");
			return;
		}
		if (_dsPed != 0)
		{
			Hint("Already searching someone.");
			return;
		}
		int player = N.PlayerPed();
		if (N.IsOnMount(player))
		{
			Hint("Get off your horse to search him.");
			Log.Info("disarm: refused, player mounted");
			return;
		}
		float d = DistTo(ped, N.Coords(player));
		if (d > Cfg.DisarmMaxDistance + 0.5f)
		{
			Hint("Get closer to search him.");
			Log.Info("disarm: refused, " + label + " is " + d.ToString("0.0") + " m away (max " + Cfg.DisarmMaxDistance.ToString("0.0") + ")");
			return;
		}
		int now = Now;
		_dsPed = ped;
		_dsAt = now;
		_dsLabel = label;
		_dsAnimStarted = false;
		_dsAnimCheckAt = 0;
		_dsNextGuard = 0;
		_dsEndAt = now + Cfg.DisarmMs + 1500;
		_dsEquipped0147 = false;
		DisarmGuard(ped, player, h, "start");
		try
		{
			N.HolsterForDrag(player);
		}
		catch
		{
		}
		Vector3 a = N.Coords(player);
		Vector3 b = N.Coords(ped);
		N.SetHeading(player, (float)(Math.Atan2(0f - (b.X - a.X), b.Y - a.Y) * 180.0 / Math.PI));
		bool exists = N.AnimDictExists(Cfg.DisarmDict);
		N.RequestAnimDict(Cfg.DisarmDict);
		Log.Info(label + ": DISARM start (state=" + ((h != null) ? h.State.ToString() : "hands-up") + " dist=" + d.ToString("0.0") + " cuffed=" + N.IsCuffed(ped) + " ragdoll=" + N.IsRagdoll(ped) + ") anim " + Cfg.DisarmDict + "/" + Cfg.DisarmClip + " dictExists=" + exists + " loaded=" + N.AnimDictLoaded(Cfg.DisarmDict));
	}

	private void DisarmGuard(int ped, int player, Hostage h, string why)
	{
		N.BlockEvents(ped, on: true);
		N.KeepTask(ped, on: true);
		N.FleeAttributesOff(ped);
		N.CombatAttr(ped, 17, on: false);
		N.CombatAttr(ped, 58, on: true);
		N.CombatAttr(ped, 78, on: true);
		if (h != null && h.NativeCuffed)
		{
			N.EnableHandcuffs(ped, on: true);
		}
		bool combat = false;
		try
		{
			combat = N.IsInCombatWith(ped, player);
		}
		catch
		{
		}
		if (combat || N.IsFleeing(ped))
		{
			Log.Info(_dsLabel + ": disarm guard (" + why + "): combat=" + combat + " fleeing=" + N.IsFleeing(ped) + ", calming him back down");
			N.ClearTasks(ped);
			if (h == null || h.State == HostageState.Surrendered)
			{
				N.HandsUp(ped, -1, player);
			}
			else if (h.State == HostageState.Bound)
			{
				h.OverlayForceAt = Now;
			}
		}
	}

	private void DisarmTick(int now)
	{
		if (_dsPed == 0)
		{
			return;
		}
		int ped = _dsPed;
		int player = N.PlayerPed();
		Hostage h = Find(ped);
		string abort = null;
		if (!N.Exists(ped) || N.IsDead(ped))
		{
			abort = "he's dead/gone";
		}
		else if (player == 0 || N.IsDead(player) || N.IsRagdoll(player))
		{
			abort = "you're down";
		}
		else if (N.IsRagdoll(ped))
		{
			abort = "he got knocked down";
		}
		else if (DistTo(ped, N.Coords(player)) > Cfg.DisarmMaxDistance + 1f)
		{
			abort = "too far (" + DistTo(ped, N.Coords(player)).ToString("0.0") + " m)";
		}
		else if (h != null && h.Grabbed)
		{
			abort = "grabbed";
		}
		if (abort != null)
		{
			_dsPed = 0;
			try
			{
				N.StopAnim(player, Cfg.DisarmDict, Cfg.DisarmClip);
			}
			catch
			{
			}
			Log.Info(_dsLabel + ": DISARM aborted (" + abort + "), nothing taken");
			Hint("Search interrupted, nothing taken.");
			return;
		}
		if (now >= _dsNextGuard)
		{
			_dsNextGuard = now + 250;
			DisarmGuard(ped, player, h, "during search");
		}
		if (!_dsAnimStarted)
		{
			if (N.AnimDictLoaded(Cfg.DisarmDict))
			{
				N.PlayAnim(player, Cfg.DisarmDict, Cfg.DisarmClip, Cfg.DisarmMs, 1, null);
				_dsAnimStarted = true;
				_dsAnimCheckAt = now + 300;
				_dsEndAt = now + Cfg.DisarmMs;
				Log.Info(_dsLabel + ": DISARM anim play issued on you (" + Cfg.DisarmDict + "/" + Cfg.DisarmClip + ", " + Cfg.DisarmMs + " ms, flags 1) after " + (now - _dsAt) + " ms load");
			}
			else if (now - _dsAt > 1500)
			{
				_dsAnimStarted = true;
				_dsEndAt = now + Cfg.DisarmMs;
				Log.Error(_dsLabel + ": DISARM anim dict " + Cfg.DisarmDict + " didn't load in 1500 ms (exists=" + N.AnimDictExists(Cfg.DisarmDict) + "), searching without the clip");
			}
			else
			{
				N.RequestAnimDict(Cfg.DisarmDict);
			}
			return;
		}
		if (_dsAnimCheckAt != 0 && now >= _dsAnimCheckAt)
		{
			_dsAnimCheckAt = 0;
			bool playing = N.IsPlayingAnim(player, Cfg.DisarmDict, Cfg.DisarmClip);
			Log.Info(_dsLabel + ": DISARM anim playing on you = " + playing);
			if (!playing)
			{
				N.ClearTasks(player);
				N.PlayAnim(player, Cfg.DisarmDict, Cfg.DisarmClip, Cfg.DisarmMs, 1, null);
				Log.Info(_dsLabel + ": DISARM anim re-issued after clearing your task, playing now = " + N.IsPlayingAnim(player, Cfg.DisarmDict, Cfg.DisarmClip));
			}
		}
		if (now >= _dsEndAt)
		{
			_dsPed = 0;
			FinishDisarm(ped, player, h);
		}
	}

	private void FinishDisarm(int ped, int player, Hostage h)
	{
		List<string> took = new List<string>();
		List<string> notices = new List<string>();
		HashSet<uint> seen = new HashSet<uint>();
		uint unarmed = N.Hash("WEAPON_UNARMED");
		List<KeyValuePair<uint, string>> found = new List<KeyValuePair<uint, string>>();
		try
		{
			string[] gunList = _gunList;
			foreach (string w in gunList)
			{
				uint wh = N.Hash(w);
				bool has = false;
				try
				{
					has = N.HasWeapon(ped, wh);
				}
				catch
				{
				}
				if (has && seen.Add(wh))
				{
					found.Add(new KeyValuePair<uint, string>(wh, GunName(w)));
					_dsRaw0155[wh] = w;
				}
			}
			gunList = _weaponSlots;
			foreach (string slot in gunList)
			{
				uint ws = 0u;
				try
				{
					ws = N.WeaponInSlot(ped, N.Hash(slot));
				}
				catch
				{
				}
				if (ws != 0 && ws != unarmed && seen.Add(ws))
				{
					found.Add(new KeyValuePair<uint, string>(ws, "weapon 0x" + ws.ToString("X8")));
				}
			}
			uint best = 0u;
			try
			{
				best = N.BestWeapon(ped);
			}
			catch
			{
			}
			if (best != 0 && best != unarmed && seen.Add(best))
			{
				found.Add(new KeyValuePair<uint, string>(best, "weapon 0x" + best.ToString("X8")));
			}
			Log.Info(_dsLabel + ": DISARM scan (HAS_PED_GOT_WEAPON x" + _gunList.Length + " + slots + best): " + ((found.Count == 0) ? "nothing" : string.Join(", ", found.Select((KeyValuePair<uint, string> f) => f.Value + "=0x" + f.Key.ToString("X8")))));
			foreach (KeyValuePair<uint, string> f2 in found)
			{
				int ammo = 0;
				try
				{
					ammo = N.AmmoInWeapon(ped, f2.Key);
				}
				catch
				{
				}
				if (ammo < 0 || ammo > Cfg.DisarmMaxAmmo)
				{
					ammo = Cfg.DisarmMaxAmmo;
				}
				string mode = "drop";
				bool hadBefore = false;
				// 0.6.147 (Mike 22:13): what you take off a man goes straight into your hands, the first gun equipped.
				if (DisarmToHands0147)
				{
					try
					{
						hadBefore = N.HasWeapon(player, f2.Key);
						if (hadBefore && OnMeOnly0160 && !OnBody0160(player, f2.Key))
						{
							hadBefore = false;
							Log.Info(_dsLabel + ": DISARM " + f2.Value + ": you own one but it is not on you - it goes onto you (0.6.160)");
						}
						if (hadBefore)
						{
							N.AddAmmo(player, f2.Key, ammo);
						}
						else
						{
							N.GiveWeapon(player, f2.Key, ammo);
						}
						N.RemoveWeapon(ped, f2.Key);
						mode = "hands";
						if (!_dsEquipped0147 && !hadBefore)
						{
							_dsEquipped0147 = true;
							try
							{
								WEAPON.SET_CURRENT_PED_WEAPON(player, f2.Key, equipNow: true, 0, p4: false, p5: false);
							}
							catch
							{
							}
						}
					}
					catch (Exception exh)
					{
						Log.Error("disarm to hands: " + exh.Message + " - dropping instead");
						mode = "drop";
					}
				}
				if (mode == "drop")
				{
					try
					{
						N.DropWeaponAsPickup(ped, f2.Key);
					}
					catch (Exception exd)
					{
						Log.Error("disarm drop: " + exd.Message);
					}
				}
				bool gone = true;
				try
				{
					gone = !N.HasWeapon(ped, f2.Key);
				}
				catch
				{
				}
				string result = ((mode == "hands") ? (hadBefore ? "his rounds added to yours" : "into your hands with his rounds") : gone ? "dropped on the ground for you with his ammo (real pickup)" : "drop failed: still on him (never deleted, not given to you)");
				bool still = false;
				try
				{
					still = N.HasWeapon(ped, f2.Key);
				}
				catch
				{
				}
				if (still)
				{
					Log.Info(_dsLabel + ": DISARM remove " + f2.Value + " FAILED (still has it)");
					continue;
				}
				string dup0155 = (mode == "hands" && hadBefore) ? DupGunToChest0155(f2.Key, f2.Value, ammo) : null;
				Log.Info(_dsLabel + ": DISARM " + f2.Value + " ammo=" + ammo + " mode=" + mode + " hadBefore=" + hadBefore + " -> " + result + ((dup0155 != null) ? (" | " + dup0155) : ""));
				took.Add((dup0155 != null && DupToChest0155) ? (f2.Value + ": you have one - " + (dup0155.StartsWith("sent", StringComparison.Ordinal) ? "the spare went to your camp chest" : "took his rounds") + ((ammo > 0) ? (" (+" + ammo + " rounds)") : "")) : (f2.Value + ((ammo > 0) ? (" (" + ammo + ")") : "")));
			}
		}
		catch (Exception ex2)
		{
			Log.Error("disarm: " + ex2.Message);
		}
		try
		{
			N.StopAnim(player, Cfg.DisarmDict, Cfg.DisarmClip);
		}
		catch
		{
		}
		if (N.Exists(ped) && !N.IsDead(ped))
		{
			N.BlockEvents(ped, on: true);
			N.FleeAttributesOff(ped);
			if (h != null && h.State == HostageState.Bound)
			{
				Recuff(h, "after search");
				h.OverlayForceAt = Now;
			}
			else if (h == null || h.State == HostageState.Surrendered)
			{
				N.HandsUp(ped, -1, player);
			}
		}
		string text = ((notices.Count > 0) ? string.Join(". ", notices) : ((took.Count > 0) ? ("Took: " + string.Join(", ", took)) : (_dsLabel + " has no weapons.")));
		try
		{
			RDR2.UI.Screen.DisplaySubtitle(text);
		}
		catch
		{
		}
		Log.Info(_dsLabel + ": DISARM done: " + text);
	}

	internal int UnhorsedUntil(int ped)
	{
		if (_unhorsed.TryGetValue(ped, out var value) && Now < value.Until)
		{
			return value.Until;
		}
		return 0;
	}

	private bool UnhorseSkip(int ped)
	{
		if (N.IsHogtied(ped) || N.IsBeingHogtied(ped) || StillCarriedOrTied(ped))
		{
			return true;
		}
		try
		{
			if (N.IsBeingGrappled(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		Hostage hostage = Find(ped);
		if (hostage != null && (hostage.Grabbed || hostage.State == HostageState.Hanging || hostage.State == HostageState.Hogtied))
		{
			return true;
		}
		return false;
	}

	private void UnhorseTick(int now)
	{
		if (!Cfg.UnhorseKeepDown || now < _nextUnhorseScan)
		{
			return;
		}
		_nextUnhorseScan = now + 250;
		int player = N.PlayerPed();
		if (player == 0)
		{
			return;
		}
		Vector3 p = N.Coords(player);
		HashSet<int> alive = new HashSet<int>();
		Ped[] allPeds = World.GetAllPeds();
		for (int i = 0; i < allPeds.Length; i++)
		{
			int handle = allPeds[i].Handle;
			if (handle == 0 || handle == player || !N.IsHuman(handle) || N.IsDead(handle) || DistTo(handle, p) > Cfg.UnhorseScanRadius)
			{
				continue;
			}
			alive.Add(handle);
			if (N.IsOnMount(handle))
			{
				_riders[handle] = now;
			}
			else
			{
				if (!_riders.TryGetValue(handle, out var lastOn))
				{
					continue;
				}
				if (now - lastOn <= 1500 && (N.IsRagdoll(handle) || N.IsFalling(handle)) && !_unhorsed.ContainsKey(handle))
				{
					_riders.Remove(handle);
					if (UnhorseSkip(handle))
					{
						Log.Info("unhorse: ped " + handle + " came off a horse but is hogtied/carried/grappled, left alone");
						continue;
					}
					int ms = Cfg.UnhorseDownSeconds * 1000;
					_unhorsed[handle] = new Unhorsed
					{
						Until = now + ms,
						At = now
					};
					N.Ragdoll(handle, ms, ms);
					Hostage hostage = Find(handle);
					Log.Info("unhorse: " + ((hostage != null) ? hostage.Label : ("ped " + handle)) + " pulled/thrown off a horse (hp " + N.Health(handle) + "), kept down " + Cfg.UnhorseDownSeconds + " s (SET_PED_TO_RAGDOLL " + ms + " ms)");
				}
				else if (now - lastOn > 1500)
				{
					_riders.Remove(handle);
				}
			}
		}
		foreach (int key in _riders.Keys.Where((int k) => !alive.Contains(k)).ToList())
		{
			_riders.Remove(key);
		}
		foreach (KeyValuePair<int, Unhorsed> item2 in _unhorsed.ToList())
		{
			int key2 = item2.Key;
			Unhorsed value = item2.Value;
			string label = Find(key2)?.Label ?? ("ped " + key2);
			if (!N.Exists(key2) || N.IsDead(key2))
			{
				_unhorsed.Remove(key2);
				continue;
			}
			if (UnhorseSkip(key2) || N.IsOnMount(key2))
			{
				Log.Info("unhorse: " + label + " hogtied/carried/grappled/remounted, hold dropped");
				_unhorsed.Remove(key2);
				continue;
			}
			bool rag = N.IsRagdoll(key2);
			if (now < value.Until)
			{
				if (!rag && value.Reapplies < 3 && (N.IsGettingUp(key2) || N.IsOnFoot(key2)))
				{
					value.Reapplies++;
					int remain = value.Until - now;
					N.Ragdoll(key2, remain, remain);
					Log.Info("unhorse: " + label + " tried to get up after " + (now - value.At) + " ms, kept down another " + remain + " ms (" + value.Reapplies + "/3)");
				}
			}
			else if (now >= value.Until + 1500)
			{
				bool hard = N.IsInjured(key2) || N.IsPedInWrithe(key2) || N.IsIncapacitated(key2) || N.IsFatallyInjured(key2);
				Hostage hostage2 = Find(key2);
				if (rag && !value.ForcedUp)
				{
					_ = Cfg.UnhorseForceGetUp;
				}
				if (now > value.Until + 5000 || !rag)
				{
					Log.Info("unhorse: " + label + " hold over after " + (now - value.At) + " ms (" + (rag ? ("still down" + (hard ? ", injured: left to PDOR/Wounds" : "")) : "up") + ")");
					_unhorsed.Remove(key2);
				}
			}
		}
	}

	private void UpdateDisarm(Hostage h, int player, int now)
	{
	}

	private void Forget(Hostage h)
	{
		try
		{
			ClearHostageBlip(h);
			if (h.MetalCuffs)
			{
				RemoveMetalCuffs(h, returnPair: false, "forget");
			}
			DeleteWristRope(h, "forget");
			if (N.Exists(h.Ped))
			{
				N.BlockEvents(h.Ped, on: false);
				N.KeepTask(h.Ped, on: false);
				if (h.WeOwnPersistence)
				{
					N.NoLongerNeeded(h.Ped);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("forget: " + ex.Message);
		}
	}

	internal void Unrestrain(Hostage h, bool flee)
	{
		try
		{
			if (h.MetalCuffs)
			{
				RemoveMetalCuffs(h, N.Exists(h.Ped) && !N.IsDead(h.Ped), "released");
			}
			_hanging.Cleanup(h);
			DeleteWristRope(h, "released");
			if (h.Grabbed)
			{
				h.Grabbed = false;
				EndGrabVisuals(h, N.PlayerPed());
				if (PlayerAnimWatchCore.Enabled)
				{
					ClearDragFlags(N.PlayerPed(), 0);
				}
			}
			if (!N.Exists(h.Ped))
			{
				return;
			}
			bool num = !N.IsDead(h.Ped);
			if (num)
			{
				StopOverlay(h, "released");
				if (h.Order == HostageOrder.Kneel)
				{
					N.StopAnim(h.Ped, Cfg.KneelDict, Cfg.KneelAnim);
				}
				if (h.Order == HostageOrder.Sit)
				{
					N.StopAnim(h.Ped, Cfg.SitDict, Cfg.SitAnim);
				}
				if (h.NativeCuffed || N.IsCuffed(h.Ped))
				{
					N.EnableHandcuffs(h.Ped, on: false);
					N.UncuffPed(h.Ped);
				}
				h.NativeCuffed = false;
				if (N.IsHogtied(h.Ped) || h.State == HostageState.Hogtied)
				{
					N.ClearTasksNow(h.Ped);
				}
				else
				{
					N.ClearTasks(h.Ped);
				}
				if (Cfg.PauseWritheBleedout && h.Source == CaptureSource.Downed)
				{
					N.PauseWritheBleedout(h.Ped, on: false);
				}
			}
			N.BlockEvents(h.Ped, on: false);
			N.KeepTask(h.Ped, on: false);
			RestoreCaptiveRel(h);
			if (num && flee)
			{
				N.SmartFlee(h.Ped, N.PlayerPed(), 120f);
				N.KeepTask(h.Ped, on: true);
			}
			if (h.WeOwnPersistence)
			{
				N.NoLongerNeeded(h.Ped);
			}
			N.ReleasePlayerControl();
		}
		catch (Exception ex)
		{
			Log.Error("unrestrain " + h.Label + ": " + ex.Message);
			try
			{
				N.ReleasePlayerControl();
			}
			catch
			{
			}
		}
	}

	internal void ReleaseOne(Hostage h, string detail, bool flee)
	{
		if (h.MetalCuffs && detail == "player_died")
		{
			h.CuffsStay = true;
		}
		ClearHostageBlip(h);
		Unrestrain(h, flee);
		Raise("released", h, detail);
		if (detail == "api")
		{
			try
			{
				HoldUpMgr?.NoteApiReleased(h.Ped);
			}
			catch
			{
			}
		}
		PersistOnRelease(h, detail);
		h.Finished = true;
	}

	private void ReleaseAll(string detail, bool flee, bool includeBodies)
	{
		Hostage[] array = List.ToArray();
		foreach (Hostage hostage in array)
		{
			if (hostage.Finished)
			{
				continue;
			}
			if (hostage.State == HostageState.Dead)
			{
				if (includeBodies)
				{
					_hanging.Cleanup(hostage);
					Forget(hostage);
					hostage.Finished = true;
				}
			}
			else
			{
				ReleaseOne(hostage, detail, flee);
			}
		}
		List.RemoveAll((Hostage h) => h.Finished);
	}

	private void KillSwitch(string why)
	{
		if (_killed)
		{
			return;
		}
		SurrenderCleanup();
		try
		{
			_menu.Close();
		}
		catch
		{
		}
		try
		{
			if (_prompts != null)
			{
				_prompts.Dispose();
				_prompts = null;
			}
		}
		catch
		{
		}
		try
		{
			if (HoldUpMgr != null)
			{
				HoldUpMgr.ReleaseAll();
				HoldUpMgr = null;
			}
		}
		catch
		{
		}
		try
		{
			ReleaseAll("kill_switch", flee: false, includeBodies: true);
			CuffsShutdown();
		}
		catch (Exception ex)
		{
			Log.Error("kill switch release: " + ex.Message);
		}
		_killed = true;
		HostageApi.IsRunning = false;
		Log.Info("Kill switch engaged (" + why + "). Reload scripts (Insert) or restart to re-enable.");
		Hint("Hostage mod OFF. All hostages released.");
	}

	private void OnAborted(object sender, EventArgs e)
	{
		SurrenderCleanup();
		try
		{
			GrabLockOff("unload");
		}
		catch
		{
		}
		try
		{
			KneelBusDown();
		}
		catch
		{
		}
		try
		{
			if (_prompts != null)
			{
				_prompts.Dispose();
				_prompts = null;
			}
		}
		catch
		{
		}
		try
		{
			if (HoldUpMgr != null)
			{
				HoldUpMgr.ReleaseAll();
				HoldUpMgr = null;
			}
		}
		catch
		{
		}
		try
		{
			PersistFlushUnload();
		}
		catch (Exception exP)
		{
			Log.Error("persist unload: " + exP.Message);
		}
		try
		{
			ReleaseAll("script_unload", flee: false, includeBodies: true);
			CuffsShutdown();
		}
		catch (Exception ex)
		{
			Log.Error("abort release: " + ex.Message);
		}
		try
		{
			Bus.Uninstall();
		}
		catch
		{
		}
		HostageApi.IsRunning = false;
		HostageApi.HandlesProvider = null;
		HostageApi.StateProvider = null;
		HostageApi.OrderProvider = null;
		lock (HostageApi.Lock)
		{
			HostageApi.Pending.Clear();
		}
		Runtime.Instance = null;
		Log.Info("Hostage mod unloaded.");
	}

	internal void ApiCapture(int ped, bool tie)
	{
		if (_killed || !Cfg.Enabled)
		{
			return;
		}
		Hostage hostage = Find(ped);
		if (hostage != null)
		{
			if (tie && hostage.State == HostageState.Surrendered)
			{
				Bind(hostage, Now);
			}
			return;
		}
		if (ActiveCount >= Cfg.MaxHostages)
		{
			Log.Info("API capture refused: max hostages.");
			return;
		}
		int num = N.PlayerPed();
		if (!TryCaptureFresh(ped, num, N.Coords(num), fromApi: true, out var reason))
		{
			Log.Info("API capture refused: " + reason);
			return;
		}
		Hostage hostage2 = Find(ped);
		if (hostage2 != null && hostage2.Source == CaptureSource.Api)
		{
			hostage2.Source = CaptureSource.Api;
		}
		if (tie && hostage2 != null && hostage2.State == HostageState.Surrendered)
		{
			Bind(hostage2, Now);
		}
	}

	internal void ApiRelease(int ped)
	{
		Hostage hostage = Find(ped);
		if (hostage != null && hostage.State != HostageState.Dead)
		{
			ReleaseOne(hostage, "api", flee: false);
		}
	}

	internal void ApiOrder(int ped, HostageOrder o)
	{
		Hostage hostage = Find(ped);
		if (hostage != null && o != 0)
		{
			ApplyOrder(hostage, o);
		}
	}

	internal void ApiInterrogated(int ped, string info)
	{
		Hostage hostage = Find(ped);
		if (hostage != null)
		{
			Interrogate(hostage, string.IsNullOrEmpty(info) ? "api" : info);
		}
	}

	private void KneelBusUp()
	{
		if (_kneelBusUp)
		{
			return;
		}
		_kneelBusUp = true;
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.SetData("HostageMod.v1.HoldUpKneel", (Func<int, bool, bool>)((int ped, bool on) => HoldUpMgr != null && HoldUpMgr.SetKneel(ped, on)));
			currentDomain.SetData("HostageMod.v1.IsHoldUpKneeling", (Func<int, bool>)((int ped) => HoldUpMgr != null && HoldUpMgr.IsKneeling(ped)));
			currentDomain.SetData("HostageMod.v1.IsHandsUp", (Func<int, bool>)((int ped) => HoldUpMgr != null && HoldUpMgr.IsSurrendered(ped)));
			currentDomain.SetData("HostageMod.v1.HoldUpLetGo", new Func<int, bool>(HoldUpLetGo));
			currentDomain.SetData("HostageMod.v1.SurrenderStatus", (Func<int, string>)((int ped) => (!SimpleSurrenderCore.Enabled || HoldUpMgr == null) ? "" : SimpleSurrenderCore.Format(HoldUpMgr.SimpleStatus(ped))));
			currentDomain.SetData("HostageMod.v1.SurrenderStatus.Version", "simple-surrender 1.0 (0.6.96)");
			currentDomain.SetData("HostageMod.v1.HandsUpExtras.Version", "hostage-handsup-extras 1.0 (0.6.21)");
			Log.Info("kneel bus up (HostageMod.v1.HoldUpKneel / IsHandsUp / HoldUpLetGo; Outfit extras in the hands-up More page)");
		}
		catch (Exception ex)
		{
			Log.Info("kneel bus: " + ex.Message);
		}
	}

	private void KneelBusDown()
	{
		try
		{
			AppDomain d = AppDomain.CurrentDomain;
			string[] array = new string[7] { "HostageMod.v1.HoldUpKneel", "HostageMod.v1.IsHoldUpKneeling", "HostageMod.v1.IsHandsUp", "HostageMod.v1.HoldUpLetGo", "HostageMod.v1.SurrenderStatus", "HostageMod.v1.SurrenderStatus.Version", "HostageMod.v1.HandsUpExtras.Version" };
			foreach (string i in array)
			{
				d.SetData(i, null);
			}
		}
		catch
		{
		}
		_kneelBusUp = false;
	}

	private bool HoldUpLetGo(int ped)
	{
		try
		{
			if (HoldUpMgr == null || !HoldUpMgr.IsSurrendered(ped))
			{
				return false;
			}
			if (HoldUpMgr.IsKneeling(ped))
			{
				try
				{
					N.StopAnim(ped, Cfg.KneelDict, Cfg.KneelAnim);
				}
				catch
				{
				}
			}
			ShooAway(ped);
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("HoldUpLetGo: " + ex.Message);
			return false;
		}
	}

	private static void LcLog(string m)
	{
		try
		{
			Log.Info("[LEADCAMP] " + m);
		}
		catch
		{
		}
	}

	private static string LcPath()
	{
		return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Outfit"), "outfit.json");
	}

	internal bool LcCamp(out Vector3 camp)
	{
		LcBus();
		bool busFound = LeadCampCore.UseCampBus && _lcCampBus != null;
		float[] bus = null;
		if (busFound)
		{
			try
			{
				bus = _lcCampBus();
			}
			catch (Exception ex)
			{
				busFound = false;
				_lcCampBus = null;
				LogRl("lc-bus", 30000, "[LEADCAMP] camp bus threw (" + ex.Message + ") - using Outfit's save");
			}
		}
		bool fileKnown = false;
		Vector3 f = Vector3.Zero;
		if (!busFound)
		{
			fileKnown = LcCampFile(out f);
		}
		float x;
		float y;
		float z;
		LeadCampCore.CampSource src = LeadCampCore.PickCamp(LeadCampCore.UseCampBus, busFound, bus, fileKnown, f.X, f.Y, f.Z, out x, out y, out z);
		if (src != _lcSrcLogged)
		{
			_lcSrcLogged = src;
			LcLog(src switch
			{
				LeadCampCore.CampSource.File => "camp from Outfit's save (no camp bus" + (LeadCampCore.UseCampBus ? " - Outfit older than 0.7.179" : ", UseCampBus=false") + ")", 
				LeadCampCore.CampSource.Bus => "camp from Outfit's camp bus: " + x.ToString("0.0") + "," + y.ToString("0.0") + "," + z.ToString("0.0"), 
				_ => busFound ? "Outfit's camp bus says no camp is set" : "no camp known", 
			});
		}
		camp = new Vector3(x, y, z);
		return src != LeadCampCore.CampSource.None;
	}

	private void LcBus()
	{
		if (!LeadCampCore.UseCampBus)
		{
			_lcCampBus = null;
			_lcArrived = null;
		}
		else
		{
			if (_lcCampBus != null && _lcArrived != null)
			{
				return;
			}
			int now = Environment.TickCount;
			if (now - _lcBusAt >= 3000 || _lcBusAt == int.MinValue)
			{
				_lcBusAt = now;
				try
				{
					_lcCampBus = AppDomain.CurrentDomain.GetData("OutfitMod.v1.CampPos") as Func<float[]>;
					_lcArrived = AppDomain.CurrentDomain.GetData("OutfitMod.v1.CaptiveArrived") as Func<int, int>;
				}
				catch
				{
				}
			}
		}
	}

	private bool LcCampFile(out Vector3 camp)
	{
		int now = Environment.TickCount;
		if (now - _lcFileAt >= LeadCampCore.FileCheckMs)
		{
			_lcFileAt = now;
			try
			{
				string p = LcPath();
				if (File.Exists(p))
				{
					DateTime st = File.GetLastWriteTimeUtc(p);
					if (st != _lcFileStamp)
					{
						string txt;
						using (FileStream fs = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
						{
							using StreamReader sr = new StreamReader(fs, Encoding.UTF8);
							txt = sr.ReadToEnd();
						}
						_lcFileStamp = st;
						float x;
						float y;
						float z;
						bool ok = LeadCampCore.ParseCamp(txt, out x, out y, out z);
						if (ok != _lcCampKnown || x != _lcX || y != _lcY)
						{
							LcLog(ok ? ("camp read from Outfit save: " + x.ToString("0.0") + "," + y.ToString("0.0") + "," + z.ToString("0.0")) : "Outfit save says no camp is set");
						}
						_lcCampKnown = ok;
						_lcX = x;
						_lcY = y;
						_lcZ = z;
					}
				}
				else if (!_lcFileLogged)
				{
					_lcFileLogged = true;
					LcLog("Outfit save not found (" + p + ") - no camp known");
					_lcCampKnown = false;
				}
			}
			catch (Exception ex)
			{
				LogRl("lc-file", 30000, "[LEADCAMP] camp read failed: " + ex.Message);
			}
		}
		camp = new Vector3(_lcX, _lcY, _lcZ);
		return _lcCampKnown;
	}

	private void LcApi()
	{
		int now = Environment.TickCount;
		if ((_lcShState != null && _lcShDo != null && _lcIsCaptive != null) || now - _lcApiAt < 3000)
		{
			return;
		}
		_lcApiAt = now;
		try
		{
			_lcShState = AppDomain.CurrentDomain.GetData("OutfitMod.v1.ShackleState") as Func<int, int>;
			_lcShDo = AppDomain.CurrentDomain.GetData("OutfitMod.v1.Shackle") as Action<int>;
			_lcIsCaptive = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsCaptive") as Func<int, bool>;
		}
		catch
		{
		}
	}

	internal bool LcBeingLed(int ped)
	{
		for (int i = 0; i < _lcLeads.Count; i++)
		{
			if (_lcLeads[i].Ped == ped)
			{
				return true;
			}
		}
		return false;
	}

	internal void LcHandOff(int ped, string why)
	{
		if (ped == 0)
		{
			return;
		}
		LcLead[] array = _lcLeads.ToArray();
		foreach (LcLead i in array)
		{
			if (i != null && i.Ped == ped)
			{
				LcDrop(i, string.IsNullOrEmpty(why) ? "handed to a rider" : why);
			}
		}
	}

	internal bool LcOffer(Hostage h, out bool enabled, out string label)
	{
		enabled = true;
		label = "Lead to camp";
		if (!LeadCampCore.Enabled || h == null || h.Ped == 0)
		{
			return false;
		}
		if (LcBeingLed(h.Ped))
		{
			return false;
		}
		LcApi();
		try
		{
			if (_lcIsCaptive != null && _lcIsCaptive(h.Ped))
			{
				return false;
			}
		}
		catch
		{
		}
		int pl = N.PlayerPed();
		Vector3 camp;
		bool known = LcCamp(out camp);
		float d = 0f;
		if (known && pl != 0)
		{
			Vector3 pp = N.Coords(pl);
			d = LeadCampCore.Dist2D(pp.X, pp.Y, camp.X, camp.Y);
		}
		if (!LeadCampCore.Offer(known, d, out enabled, out var reason))
		{
			return false;
		}
		label = LeadCampCore.Label(known, d, reason);
		return true;
	}

	internal void LeadToCamp(Hostage h)
	{
		try
		{
			if (!LeadCampCore.Enabled || h == null || h.Finished || h.Ped == 0)
			{
				return;
			}
			string name = NemesisBridge.NameOf(h.Ped) ?? h.Label;
			if (!LcCamp(out var camp))
			{
				Hint("No camp set up yet - set your camp first.");
				LcLog("refused: no camp known (" + name + " ped " + h.Ped + ")");
				return;
			}
			Vector3 pp = N.Coords(N.PlayerPed());
			float d = LeadCampCore.Dist2D(pp.X, pp.Y, camp.X, camp.Y);
			if (h.Grabbed)
			{
				Hint("Let go of him first.");
				return;
			}
			HostageState before = h.State;
			ApplyOrder(h, HostageOrder.Follow, silent: true);
			if (h.State != HostageState.Bound || h.Order != HostageOrder.Follow)
			{
				LcLog("refused: " + name + " ped " + h.Ped + " would not take the follow order (state " + h.State.ToString() + ", order " + h.Order.ToString() + ", was " + before.ToString() + ")");
				return;
			}
			_lcLeads.RemoveAll((LcLead x) => x.Ped == h.Ped);
			_lcLeads.Add(new LcLead
			{
				Ped = h.Ped,
				Name = name,
				StartedAt = Now
			});
			Hint("Leading " + name + " to camp (" + (int)d + " m). He walks behind you.");
			LcLog("START " + name + " ped " + h.Ped + " from " + before.ToString() + ", camp " + (int)d + " m away (follow order set; walks behind you)");
		}
		catch (Exception ex)
		{
			LcLog("start failed: " + ex.Message);
		}
	}

	private void LcDrop(LcLead l, string why)
	{
		_lcLeads.Remove(l);
		LcLog("END " + l.Name + " ped " + l.Ped + ": " + why);
	}

	private void LeadCampTick(int pl, int now)
	{
		if (_lcLeads.Count == 0 || !LeadCampCore.Enabled || (now - _lcTickAt < LeadCampCore.TickMs && now >= _lcTickAt))
		{
			return;
		}
		_lcTickAt = now;
		LcLead[] array;
		if (!LcCamp(out var camp))
		{
			array = _lcLeads.ToArray();
			foreach (LcLead x in array)
			{
				LcDrop(x, "camp no longer known");
			}
			return;
		}
		LcApi();
		Vector3 pp = N.Coords(pl);
		float pToCamp = LeadCampCore.Dist2D(pp.X, pp.Y, camp.X, camp.Y);
		array = _lcLeads.ToArray();
		foreach (LcLead i in array)
		{
			try
			{
				Hostage h = Find(i.Ped);
				if (h == null || h.Finished || !N.Exists(i.Ped))
				{
					LcDrop(i, "hostage released / gone");
					continue;
				}
				if (N.IsDead(i.Ped))
				{
					LcDrop(i, "he died");
					continue;
				}
				Vector3 hp = N.Coords(i.Ped);
				float hToCamp = LeadCampCore.Dist2D(hp.X, hp.Y, camp.X, camp.Y);
				float hToP = (float)Math.Sqrt((hp.X - pp.X) * (hp.X - pp.X) + (hp.Y - pp.Y) * (hp.Y - pp.Y));
				if (i.ArrivedAt == 0)
				{
					if (h.Grabbed || h.FallState != 0 || h.GettingUpUntil != 0)
					{
						continue;
					}
					if (i.Riding && h.Order == HostageOrder.Follow && !N.IsOnMount(i.Ped))
					{
						i.Riding = false;
						i.GettingDown = false;
						LcLog("ride-along: " + i.Name + " is on foot again, walking behind you");
					}
					if (h.State == HostageState.Bound && LeadCampCore.LeadOrderOk(h.Order == HostageOrder.Follow, h.Order == HostageOrder.Mount, i.Riding))
					{
						bool youUp = false;
						try
						{
							youUp = N.IsOnMount(pl);
						}
						catch
						{
						}
						bool heUp = h.Order == HostageOrder.Mount;
						if (!youUp)
						{
							i.RideRefused = false;
						}
						switch (LeadCampCore.RideStep(youUp, heUp, hToP, h.Grabbed || h.FallState != 0 || h.GettingUpUntil != 0 || i.RideRefused || i.GettingDown))
						{
						case LeadCampCore.Ride.GetUp:
							ApplyOrder(h, HostageOrder.Mount, silent: true);
							if (h.Order == HostageOrder.Mount)
							{
								i.Riding = true;
								i.LagWarned = false;
								Hint(i.Name + " gets up behind you.");
								LcLog("ride-along: you mounted " + (int)hToP + " m from " + i.Name + " - Get on horse (your mount, seat 0)");
							}
							else
							{
								i.RideRefused = true;
								LcLog("ride-along: " + i.Name + " could not get on (order stays " + h.Order.ToString() + ") - he keeps walking; no retry until you get off");
							}
							goto end_IL_00b6;
						case LeadCampCore.Ride.GetDown:
							i.GettingDown = true;
							ApplyOrder(h, HostageOrder.Follow, silent: true);
							LcLog("ride-along: you got off before camp - " + i.Name + " gets down and walks behind you");
							goto end_IL_00b6;
						}
					}
					if (h.State != HostageState.Bound || h.ShoveEndedAt == 0 || !LeadFollowCore.ReissueAfterBump(LeadFollowCore.KeepFollowOnBump, beingLed: true, h.Order == HostageOrder.Stop || h.Order == HostageOrder.None, now - h.ShoveEndedAt, h.BumpReissues))
					{
						goto IL_0457;
					}
					h.BumpReissues++;
					ApplyOrder(h, HostageOrder.Follow, silent: true);
					_lfKept++;
					LcLog(LeadFollowCore.BumpLog(i.Name, "Stop") + " (re-issue " + h.BumpReissues + ")");
					if (h.Order != HostageOrder.Follow)
					{
						goto IL_0457;
					}
					continue;
				}
				if (now - i.NextHandAt < 0)
				{
					continue;
				}
				i.NextHandAt = now + 500;
				if (!LeadCampCore.HoldHandOver(N.IsOnMount(i.Ped), now - i.ArrivedAt))
				{
					if (i.BusTried || !LeadCampCore.AutoHandOver)
					{
						goto IL_07d3;
					}
					i.BusTried = true;
					LcBus();
					if (_lcArrived == null)
					{
						goto IL_07d3;
					}
					int r = -1;
					try
					{
						r = _lcArrived(i.Ped);
					}
					catch (Exception ex3)
					{
						LcLog("Outfit CaptiveArrived threw: " + ex3.Message);
						r = -1;
					}
					if (LeadCampCore.AfterBus(r) != 0)
					{
						LcLog("camp bus hand-over said " + r + " (0 refused / -1 off, reason in Outfit.log [CAMPBUS]) - trying Outfit's Shackle as before");
						goto IL_07d3;
					}
					LcLog("HANDOVER " + i.Name + " ped " + i.Ped + ": OutfitMod.v1.CaptiveArrived=" + r + ((r == 2) ? " (already Outfit's captive)" : " (Outfit shackled him at camp)"));
					LcDrop(i, "handed to Outfit (camp bus)");
				}
				goto end_IL_00b6;
				IL_0457:
				if (h.State != HostageState.Bound || !LeadCampCore.LeadOrderOk(h.Order == HostageOrder.Follow, h.Order == HostageOrder.Mount, i.Riding))
				{
					LcDrop(i, "you changed his order (now " + h.State.ToString() + "/" + h.Order.ToString() + ") - lead cancelled");
					continue;
				}
				switch (LeadCampCore.Step(hToCamp, pToCamp, hToP, now - i.StartedAt))
				{
				case LeadCampCore.Verdict.LagCancel:
					ApplyOrder(h, HostageOrder.Stop, silent: true);
					Hint(i.Name + " is too far behind - he stays put.");
					LcDrop(i, "lag " + (int)hToP + " m - told him to stay put");
					break;
				case LeadCampCore.Verdict.TimeCancel:
					ApplyOrder(h, HostageOrder.Stop, silent: true);
					LcDrop(i, "took too long - told him to stay put");
					break;
				case LeadCampCore.Verdict.Arrived:
					ApplyOrder(h, HostageOrder.Stop, silent: true);
					i.ArrivedAt = now;
					i.NextHandAt = now;
					LcLog("ARRIVED " + i.Name + " ped " + i.Ped + ": he is " + (int)hToCamp + " m, you " + (int)pToCamp + " m from camp, " + (int)hToP + " m apart - told him to stay put");
					break;
				default:
					if (!i.LagWarned && hToP > LeadCampCore.LagWarnM)
					{
						i.LagWarned = true;
						Hint(i.Name + " is falling behind (he walks)." + (LeadCampCore.RideAlong ? " Ride back to him and he gets up behind you." : " Slow down or dismount."));
						LcLog("lag warning " + (int)hToP + " m");
					}
					if (i.LagWarned && hToP < LeadCampCore.LagWarnM * 0.6f)
					{
						i.LagWarned = false;
					}
					break;
				}
				goto end_IL_00b6;
				IL_07d3:
				int st = -1;
				if (_lcShState != null)
				{
					try
					{
						st = _lcShState(i.Ped);
					}
					catch
					{
						st = -1;
					}
				}
				int waited = now - i.ArrivedAt;
				switch (LeadCampCore.AfterArrival(st, waited))
				{
				case LeadCampCore.HandOver.Shackle:
					LcLog("HANDOVER " + i.Name + " ped " + i.Ped + ": Outfit ShackleState=1, calling OutfitMod.v1.Shackle (Outfit's own shackle / captive handling)");
					try
					{
						_lcShDo(i.Ped);
					}
					catch (Exception ex2)
					{
						LcLog("Outfit Shackle threw: " + ex2.Message);
					}
					LcDrop(i, "handed to Outfit (shackle requested)");
					break;
				case LeadCampCore.HandOver.Park:
					Hint(i.Name + " is tied at camp. Walk up to him and use Shackle him in the G list.");
					LcDrop(i, "PARKED tied at camp (Outfit ShackleState=" + st + ((st < 0) ? " - Outfit API not found" : "") + (LeadCampCore.AutoHandOver ? "" : ", AutoHandOver=false") + ") - normal Shackle him stays in the G list");
					break;
				default:
					if (!i.HintStep && hToP > 4f)
					{
						i.HintStep = true;
						Hint("Step up next to " + i.Name + " so he can be shackled.");
					}
					break;
				}
				end_IL_00b6:;
			}
			catch (Exception ex)
			{
				LcLog("tick failed for ped " + i.Ped + ": " + ex.Message);
				_lcLeads.Remove(i);
			}
		}
	}

	internal bool LfSpeedOffer(Hostage h, out string label)
	{
		label = null;
		if (!LeadFollowCore.SpeedRow || h == null || h.Ped == 0 || h.State != HostageState.Bound)
		{
			return false;
		}
		label = LeadFollowCore.RowLabel(LeadFollowCore.Effective(speedRow: true, LeadFollowCore.Mode));
		return true;
	}

	internal void EscortSpeedCycle()
	{
		try
		{
			if (!LeadFollowCore.SpeedRow)
			{
				return;
			}
			LeadFollowCore.Mode = LeadFollowCore.Next(LeadFollowCore.Mode);
			EscortSpeedCore.PanelCycled();
			int i = 0;
			Hostage[] array = List.ToArray();
			foreach (Hostage x in array)
			{
				if (x != null && !x.Finished && x.Ped != 0 && x.State == HostageState.Bound && x.Order == HostageOrder.Follow && !x.Grabbed && N.Exists(x.Ped) && !N.IsDead(x.Ped) && !N.IsRagdoll(x.Ped))
				{
					int pl = N.PlayerPed();
					try
					{
						N.FollowOffset(x.Ped, pl, new Vector3(0f, 0f - Cfg.FollowDistance, 0f), LeadFollowCore.MoveSpeed(speedRow: true, LeadFollowCore.Mode), 0.5f, LeadFollowCore.WalkOnly(speedRow: true, LeadFollowCore.Mode));
						N.KeepTask(x.Ped, on: true);
						i++;
					}
					catch
					{
					}
				}
			}
			Hint(LeadFollowCore.ChangedText(LeadFollowCore.Mode));
			LcLog("[LEADFOLLOW] escort speed " + LeadFollowCore.Name(LeadFollowCore.Mode) + " (" + LeadFollowCore.MoveSpeed(speedRow: true, LeadFollowCore.Mode).ToString("0.0", CultureInfo.InvariantCulture) + ", walkOnly=" + LeadFollowCore.WalkOnly(speedRow: true, LeadFollowCore.Mode) + "): re-issued to " + i + " following man/men");
		}
		catch (Exception ex)
		{
			LcLog("[LEADFOLLOW] speed change failed: " + ex.Message);
		}
	}

	internal bool LieDownStayOn(Hostage h)
	{
		if (LieDownCore.Enabled && h != null && !h.Finished)
		{
			return h.Order == HostageOrder.LieDown;
		}
		return false;
	}

	internal void ArmLieDownCarry(Hostage h, int now)
	{
		if (h == null || !LieDownStayOn(h))
		{
			return;
		}
		int ped = h.Ped;
		if (ped == 0)
		{
			return;
		}
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped) || N.DeadNpc(ped))
			{
				return;
			}
		}
		catch
		{
			return;
		}
		bool carried = false;
		bool hog = false;
		try
		{
			carried = N.IsPlayerCarryingOrPickingUp(ped, N.PlayerPed()) || N.IsCarriedByAnyone(ped);
		}
		catch
		{
		}
		try
		{
			hog = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
		}
		catch
		{
		}
		if (!LieDownCore.ArmVanillaCarry(enabled: true, isLieDownHostage: true, carried, hog))
		{
			return;
		}
		try
		{
			N.SetLassoHogtieFlag(ped, 0, value: true);
		}
		catch
		{
		}
		try
		{
			N.SetLassoHogtieFlag(ped, 1, value: true);
		}
		catch
		{
		}
	}

	internal void KeepLieDownStay(Hostage h, int now)
	{
		if (h == null || !N.Exists(h.Ped))
		{
			return;
		}
		if (!LieDownStayOn(h))
		{
			KeepLyingDownLegacy(h, now);
			return;
		}
		int ped = h.Ped;
		try
		{
			if (N.IsDead(ped) || N.DeadNpc(ped))
			{
				return;
			}
		}
		catch
		{
			return;
		}
		N.BlockEvents(ped, on: true);
		if (h.NativeCuffed && !N.IsCuffed(ped))
		{
			N.EnableHandcuffs(ped, on: true);
			N.CuffPed(ped);
		}
		bool carried = false;
		bool hog = false;
		bool getting = false;
		bool rag = false;
		bool lying = false;
		try
		{
			carried = N.IsPlayerCarryingOrPickingUp(ped, N.PlayerPed()) || N.IsCarriedByAnyone(ped);
		}
		catch
		{
		}
		if (carried)
		{
			return;
		}
		try
		{
			hog = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
		}
		catch
		{
		}
		if (hog)
		{
			return;
		}
		ArmLieDownCarry(h, now);
		try
		{
			getting = N.IsGettingUp(ped);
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
			lying = HoldUp.IsLying(ped);
		}
		catch
		{
		}
		float speed = 0f;
		try
		{
			speed = N.Speed(ped);
		}
		catch
		{
		}
		bool standing = !rag && !lying && !getting && speed > 0.15f;
		bool down = rag || lying;
		bool ready = h.LieKoAt == 0 || now >= h.LieKoAt;
		if (!LieDownCore.ReissueDownPose(enabled: true, isLieDownHostage: true, carried, hog, getting, down, standing || !down, ready) || LieFlowHold(h, now))
		{
			return;
		}
		try
		{
			if (!N.DeadNpc(ped))
			{
				Function.Call(17943510727269112360uL, ped, 0f, false);
			}
		}
		catch
		{
		}
		h.LieKoAt = now + 1500;
		LogRl("liedown-hold-" + ped, 3000, h.Label + ": lie-down held (limp pose, vanilla pick-up/hogtie armed)");
	}

	internal void KeepLyingDownLegacy(Hostage h, int now)
	{
		if (h != null && N.Exists(h.Ped))
		{
			N.BlockEvents(h.Ped, on: true);
			if (h.NativeCuffed && !N.IsCuffed(h.Ped))
			{
				N.EnableHandcuffs(h.Ped, on: true);
				N.CuffPed(h.Ped);
			}
			if (!N.IsPlayerCarryingOrPickingUp(h.Ped, N.PlayerPed()) && !N.IsRagdoll(h.Ped) && !N.IsPedInWrithe(h.Ped) && N.Speed(h.Ped) > 0.4f)
			{
				N.SetToRagdoll(h.Ped, 800, 1200);
			}
		}
	}

	private bool LieFlowDrop(Hostage h, int now)
	{
		if (!LieFlowCore.Enabled || h == null || h.Ped == 0)
		{
			return false;
		}
		bool dead = false;
		bool rag = false;
		bool getting = false;
		try
		{
			dead = N.IsDead(h.Ped) || N.DeadNpc(h.Ped);
		}
		catch
		{
		}
		try
		{
			rag = N.IsRagdoll(h.Ped);
		}
		catch
		{
		}
		try
		{
			getting = N.IsGettingUp(h.Ped);
		}
		catch
		{
		}
		if (!LieFlowCore.DirectKo(enabled: true, isLieDown: true, dead, rag, getting))
		{
			return false;
		}
		try
		{
			Function.Call(17943510727269112360uL, h.Ped, 0f, !LieDownCore.KnockOutLimpForCarry(LieDownCore.Enabled));
		}
		catch
		{
			return false;
		}
		_lieFlowUntil[h.Ped] = now + 4000;
		h.LieKoAt = 0;
		Log.Info(LieFlowCore.OrderLog(h.Label));
		return true;
	}

	internal bool LieFlowHold(Hostage h, int now)
	{
		if (!LieFlowCore.Enabled || h == null || h.Ped == 0)
		{
			return false;
		}
		int until;
		bool settle = _lieFlowUntil.TryGetValue(h.Ped, out until) && LieFlowCore.InSettle(now, until);
		bool ko = false;
		try
		{
			ko = N.TaskRunning(h.Ped, 17943510727269112360uL);
		}
		catch
		{
		}
		if (!LieFlowCore.HoldOff(enabled: true, settle, ko))
		{
			return false;
		}
		LogRl("lieflow-hold-" + h.Ped, 5000, LieFlowCore.HoldLog(h.Label, settle, ko));
		return true;
	}

	private void LockOnTick(int now)
	{
		if (!LockOnCore.Due(LockOnCore.Enabled, now, _lkAt))
		{
			return;
		}
		_lkAt = now;
		try
		{
			int pl = N.PlayerPed();
			if (pl == 0)
			{
				return;
			}
			int pid = N.PlayerId();
			Vector3 pp = N.Coords(pl);
			bool aimHeld = false;
			try
			{
				aimHeld = PAD.IS_CONTROL_PRESSED(0, N.Hash("INPUT_AIM")) || PAD.IS_CONTROL_PRESSED(0, N.Hash("INPUT_INTERACT_LOCKON"));
			}
			catch
			{
			}
			foreach (Hostage h in List)
			{
				int p = h.Ped;
				bool ex2 = p != 0 && N.Exists(p);
				bool dead = ex2 && (N.IsDead(p) || N.DeadNpc(p));
				bool cant = false;
				string why = null;
				if (ex2 && !dead)
				{
					try
					{
						cant = WoundsCantStand(p, out why) || N.IsRagdoll(p);
					}
					catch
					{
					}
				}
				float d = (ex2 ? DistTo(p, pp) : (-1f));
				if (!LockOnCore.Touch(ex2, dead, cant, d))
				{
					continue;
				}
				try
				{
					PED.SET_PED_CAN_BE_TARGETTED(p, toggle: true);
				}
				catch
				{
				}
				try
				{
					PED.SET_PED_CAN_BE_TARGETTED_BY_PLAYER(p, pid, toggle: true);
				}
				catch
				{
				}
				if (aimHeld && d <= 15f && !_lkSaid.Contains(p))
				{
					bool tg = false;
					bool fa = false;
					try
					{
						tg = PLAYER.IS_PLAYER_TARGETTING_ENTITY(pid, p, p2: false);
					}
					catch
					{
					}
					try
					{
						fa = PLAYER.IS_PLAYER_FREE_AIMING_AT_ENTITY(pid, p);
					}
					catch
					{
					}
					int rel = -1;
					try
					{
						rel = N.Relationship(p, pl);
					}
					catch
					{
					}
					Log.Info("[LOCKON] " + h.Label + " ped=" + p + " d=" + d.ToString("0.0") + " aim/lock held: targeting=" + tg + " freeAim=" + fa + " rel=0x" + N.RelGroup(p).ToString("X8") + " relToPlayer=" + rel + " cuffed=" + h.NativeCuffed + " order=" + h.Order.ToString() + " state=" + h.State.ToString() + " (targetable re-set every " + LockOnCore.RefreshMs + " ms, 0.6.70)");
					_lkSaid.Add(p);
					if (_lkSaid.Count > 64)
					{
						_lkSaid.Clear();
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogRl("lockon-err", 10000, "[LOCKON] " + ex.Message);
		}
	}

	private void PersistInit()
	{
		try
		{
			if (!Cfg.PersistLoose)
			{
				Log.Info("PERSIST: off (PersistLoose=false)");
				return;
			}
			string dir = ((!string.IsNullOrWhiteSpace(Cfg.CuffSaveDir)) ? Cfg.CuffSaveDir.Trim() : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Hostage"));
			_persistPath = Path.Combine(dir, "hostages.json");
			_persist = LooseHostageStore.LoadFrom(_persistPath);
			_persist.Dedup();
			_persistLoaded = true;
			_persistLastWritten = _persist.Serialize();
			Log.Info("PERSIST: loaded " + _persist.Items.Count + " loose hostage(s) from " + _persistPath);
			PersistCleanInstallHook();
		}
		catch (Exception ex)
		{
			_persist = new LooseHostageStore();
			_persistLoaded = true;
			Log.Error("PERSIST: load: " + ex.Message);
			PersistCleanInstallHook();
		}
	}

	private void PersistCleanInstallHook()
	{
		try
		{
			RobAllWeaponsInstallHook();
		}
		catch
		{
		}
		try
		{
			RobEndingInstallHook();
		}
		catch
		{
		}
		try
		{
			RobberArmInstallHook();
		}
		catch
		{
		}
		try
		{
			EscortSpeedInstallHook();
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.PersistCleanHook", new Func<string, string>(PersistCleanHook));
		}
		catch
		{
		}
		try
		{
			PersistCheckInstallHook();
		}
		catch
		{
		}
		Log.Info("[PERSIST] VisibleRestore=" + PersistVisibleCore.Enabled + " (false = 0.6.131 exactly; TESTBENCH-HOOK persistcheck / persistcheck fix on HostageMod.v1.PersistCleanHook and Hostage.v1.TestBenchHook)");
		Log.Info("[PERSISTCLEAN] Enabled=" + PersistCleanCore.Enabled + " MatchM=" + PersistCleanCore.MatchM + " MaxPerTick=" + PersistCleanCore.MaxPerTick + " (Enabled=false = 0.6.125)");
	}

	private void PersistTick(int player, int now)
	{
		if (!Cfg.PersistLoose)
		{
			return;
		}
		if (!_persistLoaded)
		{
			PersistInit();
		}
		if (_persist == null || player == 0 || !N.Exists(player))
		{
			return;
		}
		if (_persistPlayerSeenAt == 0)
		{
			_persistPlayerSeenAt = now;
		}
		try
		{
			PersistRememberLive(now);
		}
		catch (Exception ex5)
		{
			Log.Error("PERSIST: remember: " + ex5.Message);
		}
		if (PersistVisibleCore.Enabled && _pvWatch.Count > 0)
		{
			try
			{
				PersistVisibleTick(now);
			}
			catch (Exception ex4)
			{
				Log.Error("PERSIST visible: " + ex4.Message);
			}
		}
		if (now < _persistPlayerSeenAt + Cfg.PersistSettleMs)
		{
			return;
		}
		if (now >= _persistNextTry)
		{
			_persistNextTry = now + 400;
			try
			{
				PersistCleanTick(player, now);
			}
			catch (Exception ex3)
			{
				Log.Error("PERSISTCLEAN: " + ex3.Message);
			}
			try
			{
				PersistTryRestore(player, now);
			}
			catch (Exception ex2)
			{
				Log.Error("PERSIST: restore: " + ex2.Message);
			}
		}
		if (_persistLastSaveAt != 0 && now - _persistLastSaveAt < Cfg.PersistSaveMs)
		{
			return;
		}
		try
		{
			PersistWriteIfChanged(now, "tick");
		}
		catch (Exception ex)
		{
			Log.Error("PERSIST: save: " + ex.Message);
		}
	}

	internal void PersistNotifyTied(Hostage h)
	{
		if (h != null)
		{
			PersistEnsureId(h);
			PersistSnapshot(h);
			PersistWriteNow("tied");
		}
	}

	internal void PersistNotifyShackled(Hostage h)
	{
		if (h != null)
		{
			PersistEnsureId(h);
			PersistSnapshot(h);
			PersistWriteNow("shackled");
		}
	}

	internal void PersistNotifyPlaced(Hostage h)
	{
		if (h != null && Persistable(h))
		{
			PersistEnsureId(h);
			PersistSnapshot(h);
			PersistWriteNow("placed");
		}
	}

	internal void PersistForget(Hostage h, string why)
	{
		if (h == null)
		{
			return;
		}
		string id = h.PersistId;
		if (string.IsNullOrEmpty(id) || _persist == null)
		{
			if (_persistLoaded && _persist != null)
			{
				PersistWriteNow(why ?? "forget");
			}
		}
		else
		{
			_persistDespawnKeep.Remove(id);
			_persistSpawned.Remove(id);
			_persistForgotten.Add(id);
			_persist.Remove(id);
			PersistWriteNow(why ?? "forget");
		}
	}

	internal void PersistOnRelease(Hostage h, string detail)
	{
		if (h == null)
		{
			return;
		}
		if (detail == "script_unload")
		{
			if (Persistable(h))
			{
				PersistSnapshot(h);
				PersistWriteNow("unload");
			}
		}
		else
		{
			PersistForget(h, detail ?? "released");
		}
	}

	internal void PersistOnDespawn(Hostage h)
	{
		if (h == null || !Cfg.PersistLoose)
		{
			return;
		}
		if (!_persistLoaded)
		{
			PersistInit();
		}
		if (_persist == null || !PersistableState(h))
		{
			return;
		}
		if (OutfitOwns(h.Ped))
		{
			PersistForget(h, "outfit");
			return;
		}
		PersistEnsureId(h);
		if (h.LastPosValid)
		{
			PersistSnapshot(h, useLast: true);
		}
		_persistDespawnKeep.Add(h.PersistId);
		_persistSpawned.Remove(h.PersistId);
		PersistWriteNow("despawned");
		Log.Info("PERSIST: kept " + h.Label + " id=" + h.PersistId + " at " + h.LastX.ToString("0.0") + "," + h.LastY.ToString("0.0") + " (despawned, will restore when you return)");
	}

	internal void PersistFlushUnload()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("HostageMod.v1.PersistCleanHook", null);
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Hostage.v1.TestBenchHook", null);
		}
		catch
		{
		}
		try
		{
			PersistCleanTestWipe("unload");
		}
		catch
		{
		}
		if (!Cfg.PersistLoose || _persist == null)
		{
			return;
		}
		foreach (Hostage h in List)
		{
			if (h != null && !h.Finished && Persistable(h))
			{
				PersistSnapshot(h);
			}
		}
		PersistWriteNow("unload");
	}

	private void PersistRememberLive(int now)
	{
		bool outfitTook = false;
		foreach (Hostage h in List)
		{
			if (h != null && !h.Finished && N.Exists(h.Ped) && !N.IsDead(h.Ped))
			{
				try
				{
					Vector3 p = N.Coords(h.Ped);
					h.LastX = p.X;
					h.LastY = p.Y;
					h.LastZ = p.Z;
					h.LastHeading = N.Heading(h.Ped);
					h.LastPosValid = true;
				}
				catch
				{
				}
				if (OutfitOwns(h.Ped) && !string.IsNullOrEmpty(h.PersistId) && _persist.Find(h.PersistId) != null)
				{
					_persist.Remove(h.PersistId);
					_persistDespawnKeep.Remove(h.PersistId);
					_persistSpawned.Remove(h.PersistId);
					outfitTook = true;
					Log.Info("PERSIST: dropped " + h.Label + " id=" + h.PersistId + " (Outfit already owns him)");
				}
				else if (Persistable(h))
				{
					PersistEnsureId(h);
					_persistSpawned.Add(h.PersistId);
					_persistDespawnKeep.Remove(h.PersistId);
				}
			}
		}
		if (outfitTook)
		{
			PersistWriteNow("outfit");
		}
	}

	private void PersistTryRestore(int player, int now)
	{
		if (_persist.Items.Count == 0)
		{
			return;
		}
		int cap = Math.Max(Cfg.MaxHostages, Cfg.PersistMax);
		if (ActiveCount >= cap || N.IsDead(player))
		{
			return;
		}
		Vector3 ppos;
		try
		{
			ppos = N.Coords(player);
		}
		catch
		{
			return;
		}
		if (_persistPendingId != null)
		{
			LooseHostageRecord rec = _persist.Find(_persistPendingId);
			if (rec == null || _persistSpawned.Contains(_persistPendingId) || LiveHasId(_persistPendingId))
			{
				PersistCancelPending("already present");
			}
			else if (!N.ModelLoaded(_persistPendingModel))
			{
				if (now - _persistPendingSince > 10000)
				{
					Log.Info("PERSIST: model 0x" + _persistPendingModel.ToString("X8") + " did not load for " + _persistPendingId + " - will retry later");
					try
					{
						N.ReleaseModel(_persistPendingModel);
					}
					catch
					{
					}
					_persistPendingId = null;
					_persistPendingModel = 0u;
				}
			}
			else
			{
				PersistSpawn(rec, ppos, now);
			}
			return;
		}
		float persistSpawnM = Cfg.PersistSpawnM;
		float rangeSq = persistSpawnM * persistSpawnM;
		LooseHostageRecord best = null;
		float bestD = float.MaxValue;
		for (int i = 0; i < _persist.Items.Count; i++)
		{
			LooseHostageRecord rec2 = _persist.Items[i];
			if (rec2 != null && !string.IsNullOrEmpty(rec2.Id) && rec2.ModelHash != 0 && !_persistSpawned.Contains(rec2.Id) && !LiveHasId(rec2.Id) && (rec2.Tied || rec2.Shackled))
			{
				float num = rec2.X - ppos.X;
				float dy = rec2.Y - ppos.Y;
				float dz = rec2.Z - ppos.Z;
				float d2 = num * num + dy * dy + dz * dz;
				if (!(d2 > rangeSq) && d2 < bestD)
				{
					bestD = d2;
					best = rec2;
				}
			}
		}
		if (best == null)
		{
			return;
		}
		if (!N.ModelExists(best.ModelHash))
		{
			Log.Info("PERSIST: drop " + best.Id + " - model 0x" + best.ModelHash.ToString("X8") + " does not exist");
			_persist.Remove(best.Id);
			PersistWriteNow("bad-model");
			return;
		}
		_persistPendingId = best.Id;
		_persistPendingModel = best.ModelHash;
		_persistPendingSince = now;
		try
		{
			N.RequestModel(best.ModelHash);
		}
		catch
		{
		}
	}

	private void PersistCancelPending(string why)
	{
		if (_persistPendingModel != 0)
		{
			try
			{
				if (N.ModelLoaded(_persistPendingModel))
				{
					N.ReleaseModel(_persistPendingModel);
				}
			}
			catch
			{
			}
		}
		_persistPendingId = null;
		_persistPendingModel = 0u;
	}

	private void PersistSpawn(LooseHostageRecord rec, Vector3 ppos, int now)
	{
		int ped = 0;
		float spawnZ = rec.Z;
		try
		{
			spawnZ = (PersistVisibleCore.Enabled ? PersistVisibleSpawnZ(rec) : rec.Z);
			ped = N.CreatePed(rec.ModelHash, rec.X, rec.Y, spawnZ, rec.Heading);
		}
		catch (Exception ex3)
		{
			Log.Error("PERSIST: CREATE_PED " + rec.Id + ": " + ex3.Message);
			PersistCancelPending("create failed");
			return;
		}
		try
		{
			if (_persistPendingModel != 0)
			{
				N.ReleaseModel(_persistPendingModel);
			}
		}
		catch
		{
		}
		_persistPendingId = null;
		_persistPendingModel = 0u;
		if (ped == 0 || !N.Exists(ped))
		{
			Log.Info("PERSIST: CREATE_PED failed for " + rec.Id + " at " + rec.X.ToString("0") + "," + rec.Y.ToString("0"));
			return;
		}
		try
		{
			N.SetHeading(ped, rec.Heading);
		}
		catch
		{
		}
		try
		{
			N.SetMission(ped);
		}
		catch
		{
		}
		try
		{
			PersistCleanNoteCreated(ped, rec.Id);
		}
		catch
		{
		}
		string pvVariation = "off (VisibleRestore=false)";
		if (PersistVisibleCore.Enabled)
		{
			pvVariation = PersistVisibleDress(ped);
		}
		if (rec.OutfitHash != 0)
		{
			N.EquipMetaOutfit(ped, rec.OutfitHash);
		}
		else if (rec.Preset >= 0)
		{
			N.EquipMetaOutfitPreset(ped, rec.Preset);
		}
		string bs;
		bool woundsOut = WoundsOut(ped, out bs);
		if (N.IsDead(ped) || N.IsFatallyInjured(ped) || woundsOut)
		{
			Log.Info("PERSIST: spawned " + rec.Id + " but body is " + (string.IsNullOrEmpty(bs) ? "dead" : bs) + " - not pinning (Wounds/vanilla owns him)");
			if (N.IsDead(ped) || N.IsFatallyInjured(ped) || bs == "dead")
			{
				_persist.Remove(rec.Id);
				PersistWriteNow("spawned-dead");
			}
			return;
		}
		Hostage h = Track(ped, CaptureSource.Api, HostageState.Bound);
		h.PersistId = rec.Id;
		h.WeOwnPersistence = true;
		h.LastX = rec.X;
		h.LastY = rec.Y;
		h.LastZ = rec.Z;
		h.LastHeading = rec.Heading;
		h.LastPosValid = true;
		RestoreBound(h, rec.Shackled);
		_persistSpawned.Add(rec.Id);
		_persistDespawnKeep.Remove(rec.Id);
		Log.Info("PERSIST: restored " + h.Label + " id=" + rec.Id + " model=0x" + rec.ModelHash.ToString("X8") + " tied=" + rec.Tied + " shackled=" + rec.Shackled + " at " + rec.X.ToString("0.0") + "," + rec.Y.ToString("0.0") + "," + rec.Z.ToString("0.0"));
		if (PersistVisibleCore.Enabled)
		{
			try
			{
				PersistVisibleFinish(ped, h, rec, spawnZ, pvVariation, now);
			}
			catch (Exception ex2)
			{
				Log.Error("PERSIST visible finish: " + ex2.Message);
			}
		}
		if (!PersistCleanCore.Enabled)
		{
			return;
		}
		try
		{
			PersistCleanVisOne(ped, rec.Id);
			PersistCleanOne(rec, now);
		}
		catch (Exception ex)
		{
			Log.Error("PERSISTCLEAN after spawn: " + ex.Message);
		}
	}

	private void RestoreBound(Hostage h, bool shackled)
	{
		int now = Now;
		N.BlockEvents(h.Ped, on: true);
		N.KeepTask(h.Ped, on: true);
		N.FleeAttributesOff(h.Ped);
		PacifyBound(h, forceClear: true);
		string tiedMode = Cfg.TiedMode;
		if (tiedMode == "overlay" || tiedMode == "both")
		{
			ChooseOverlay(h);
		}
		h.State = HostageState.Bound;
		h.HogtieWanted = false;
		h.FallState = 0;
		h.CuffReapplyOff = false;
		h.CuffReapplies = 0;
		h.NativeCuffed = true;
		N.CuffPed(h.Ped);
		N.EnableHandcuffs(h.Ped, on: true);
		h.NextOverlayCheck = now + 300;
		ApplyOrder(h, HostageOrder.Stop, silent: true);
		if (shackled)
		{
			RestoreMetalCuffs(h);
		}
		Raise("state", h, shackled ? "restored_shackled" : "restored_tied");
	}

	private bool LiveHasId(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return false;
		}
		foreach (Hostage h in List)
		{
			if (!h.Finished && string.Equals(h.PersistId, id, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool PersistableState(Hostage h)
	{
		if (h == null || h.Finished)
		{
			return false;
		}
		if (h.State == HostageState.Dead || h.State == HostageState.Escaping || h.State == HostageState.Hanging)
		{
			return false;
		}
		if (h.State == HostageState.Bound || h.State == HostageState.Hogtied)
		{
			return true;
		}
		if (h.MetalCuffs && (h.State == HostageState.Bound || h.State == HostageState.Hogtied || h.State == HostageState.Surrendered))
		{
			return true;
		}
		return false;
	}

	private bool Persistable(Hostage h)
	{
		if (!PersistableState(h))
		{
			return false;
		}
		if (!N.Exists(h.Ped) || N.IsDead(h.Ped))
		{
			return false;
		}
		if (OutfitOwns(h.Ped))
		{
			return false;
		}
		return true;
	}

	private static bool OutfitOwns(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsCaptive") is Func<int, bool> f && f(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> f2 && f2(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static void PersistEnsureId(Hostage h)
	{
		if (h != null && string.IsNullOrEmpty(h.PersistId))
		{
			h.PersistId = Guid.NewGuid().ToString("N").Substring(0, 16);
		}
	}

	private void PersistSnapshot(Hostage h, bool useLast = false)
	{
		if (h == null || _persist == null)
		{
			return;
		}
		PersistEnsureId(h);
		float x;
		float y;
		float z;
		float heading;
		if (!useLast && N.Exists(h.Ped))
		{
			try
			{
				Vector3 vector = N.Coords(h.Ped);
				x = vector.X;
				y = vector.Y;
				z = vector.Z;
				heading = N.Heading(h.Ped);
				h.LastX = x;
				h.LastY = y;
				h.LastZ = z;
				h.LastHeading = heading;
				h.LastPosValid = true;
			}
			catch
			{
				if (!h.LastPosValid)
				{
					return;
				}
				x = h.LastX;
				y = h.LastY;
				z = h.LastZ;
				heading = h.LastHeading;
			}
		}
		else
		{
			if (!h.LastPosValid)
			{
				return;
			}
			x = h.LastX;
			y = h.LastY;
			z = h.LastZ;
			heading = h.LastHeading;
		}
		uint model = 0u;
		uint look = 0u;
		try
		{
			model = N.Model(h.Ped);
		}
		catch
		{
		}
		if (model != 0)
		{
			try
			{
				look = N.GetMetaOutfitHash(h.Ped);
			}
			catch
			{
			}
			_persist.Upsert(new LooseHostageRecord
			{
				Id = h.PersistId,
				ModelHash = model,
				X = x,
				Y = y,
				Z = z,
				Heading = heading,
				Tied = (h.State == HostageState.Bound || h.State == HostageState.Hogtied || h.NativeCuffed),
				Shackled = h.MetalCuffs,
				OutfitHash = look,
				Preset = -1,
				SavedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
			});
		}
	}

	private void PersistWriteNow(string why)
	{
		if (_persist != null)
		{
			RebuildPersistSet();
			PersistWriteIfChanged(Now, why, force: true);
		}
	}

	private void RebuildPersistSet()
	{
		if (_persist == null)
		{
			return;
		}
		Dictionary<string, LooseHostageRecord> keep = new Dictionary<string, LooseHostageRecord>(StringComparer.OrdinalIgnoreCase);
		for (int j = 0; j < _persist.Items.Count; j++)
		{
			LooseHostageRecord r2 = _persist.Items[j];
			if (r2 != null && !string.IsNullOrEmpty(r2.Id) && !_persistForgotten.Contains(r2.Id) && !LiveHasId(r2.Id))
			{
				keep[r2.Id] = r2.Clone();
			}
		}
		foreach (Hostage h in List)
		{
			if (h == null || h.Finished)
			{
				continue;
			}
			if (OutfitOwns(h.Ped))
			{
				if (!string.IsNullOrEmpty(h.PersistId))
				{
					keep.Remove(h.PersistId);
				}
			}
			else
			{
				if (!PersistableState(h) && !_persistDespawnKeep.Contains(h.PersistId ?? ""))
				{
					continue;
				}
				if (N.Exists(h.Ped) && N.IsDead(h.Ped))
				{
					if (!string.IsNullOrEmpty(h.PersistId))
					{
						keep.Remove(h.PersistId);
					}
				}
				else if ((string.IsNullOrEmpty(h.PersistId) || !_persistForgotten.Contains(h.PersistId)) && (Persistable(h) || _persistDespawnKeep.Contains(h.PersistId ?? "")))
				{
					PersistSnapshot(h, !N.Exists(h.Ped));
					LooseHostageRecord rec = _persist.Find(h.PersistId);
					if (rec != null)
					{
						keep[h.PersistId] = rec.Clone();
					}
				}
			}
		}
		for (int i = _persist.Items.Count - 1; i >= 0; i--)
		{
			LooseHostageRecord r = _persist.Items[i];
			if (r != null && !string.IsNullOrEmpty(r.Id))
			{
				keep.ContainsKey(r.Id);
			}
		}
		_persist.ReplaceAll(new List<LooseHostageRecord>(keep.Values));
	}

	private void PersistWriteIfChanged(int now, string why, bool force = false)
	{
		if (_persist != null && !string.IsNullOrEmpty(_persistPath))
		{
			if (!force)
			{
				RebuildPersistSet();
			}
			string json = _persist.Serialize();
			if (json == _persistLastWritten)
			{
				_persistLastSaveAt = now;
				return;
			}
			_persist.SaveTo(_persistPath);
			_persistLastWritten = json;
			_persistLastSaveAt = now;
			Log.Info("PERSIST: wrote " + _persist.Items.Count + " loose hostage(s) (" + why + ") -> " + _persistPath);
		}
	}

	internal string NamesHook0134()
	{
		StringBuilder sb = new StringBuilder();
		int i = 0;
		int placeholder = 0;
		foreach (Hostage h in List)
		{
			if (h != null)
			{
				i++;
				string s = Names0134Bus.Shown(h);
				if (s == h.Label)
				{
					placeholder++;
				}
				sb.Append(h.Label).Append(" -> ").Append(s)
					.Append("; ");
			}
		}
		bool rules = Names0134.Pick(on: true, "Cato Pace", "x", "Hostage 1") == "Cato Pace" && Names0134.Pick(on: true, null, "Laramie Gang man", "Hostage 1") == "Laramie Gang man" && Names0134.Pick(on: true, "Stranger", null, "Hostage 1") == "Hostage 1" && Names0134.Pick(on: false, "Cato Pace", null, "Hostage 1") == "Hostage 1";
		string r = ((!rules) ? "FAIL" : ((i == 0) ? "INFO" : "PASS")) + " names: [Names] RealNames=" + Names0134.RealNames + ", rules " + (rules ? "ok" : "WRONG") + " | hostages " + i + ((i == 0) ? " (tie a man and run names again)" : (", still a placeholder (no name known anywhere) " + placeholder + ": " + sb));
		Log.Info("[NAMES-TEST] " + r);
		return r;
	}

	private void OxLookup()
	{
		int now = Environment.TickCount;
		if (now - _oxAt <= 2000 && now >= _oxAt)
		{
			return;
		}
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

	internal string[] OxItems(int ped)
	{
		if (!PanelCrewEscortCore.Enabled || ped == 0)
		{
			return null;
		}
		OxLookup();
		if (_oxItems == null || _oxAct == null)
		{
			return null;
		}
		try
		{
			return _oxItems(ped);
		}
		catch (Exception ex)
		{
			Log.Dbg("outfit extras: " + ex.Message);
			_oxItems = null;
			return null;
		}
	}

	internal void ForEachOutfitExtra(int ped, Action<string, bool, Action> fn)
	{
		if (fn == null)
		{
			return;
		}
		string[] items = OxItems(ped);
		if (items == null)
		{
			return;
		}
		Action<int, int> act = _oxAct;
		if (act == null)
		{
			return;
		}
		for (int i = 0; i < items.Length; i++)
		{
			PanelCrewEscortCore.Parse(items[i], out var label, out var on);
			if (string.IsNullOrEmpty(label))
			{
				continue;
			}
			int idx = i;
			fn(label, on, delegate
			{
				try
				{
					if (!on)
					{
						Hint(PanelCrewEscortCore.BlockedHint(label));
					}
					else
					{
						LcHandOff(ped, "handed to a rider to take him to camp");
						act(ped, idx);
					}
				}
				catch (Exception ex)
				{
					Log.Error("outfit extra " + idx + ": " + ex.Message);
				}
			});
		}
	}

	internal bool OfferTransportExtra(int ped, out bool enabled, out string label, out Action act)
	{
		enabled = false;
		label = null;
		act = null;
		if (!PanelCrewEscortCore.Enabled || ped == 0)
		{
			return false;
		}
		string[] items = OxItems(ped);
		int i = PanelCrewEscortCore.IndexOfTransport(items);
		if (i < 0)
		{
			return false;
		}
		PanelCrewEscortCore.Parse(items[i], out label, out enabled);
		int idx = i;
		Action<int, int> ox = _oxAct;
		if (ox == null)
		{
			return false;
		}
		bool on = enabled;
		string lab = label;
		act = delegate
		{
			try
			{
				if (!on)
				{
					Hint(PanelCrewEscortCore.BlockedHint(lab));
				}
				else
				{
					LcHandOff(ped, "handed to a rider to take him to camp");
					ox(ped, idx);
				}
			}
			catch (Exception ex)
			{
				Log.Error("outfit extra " + idx + ": " + ex.Message);
			}
		};
		return true;
	}

	private void PersistCheckInstallHook()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("Hostage.v1.TestBenchHook", new Func<string, string, string>(PersistCheckBus));
		}
		catch
		{
		}
	}

	internal string PersistCheckBus(string cmd, string arg)
	{
		string c = (cmd ?? "").Trim().ToLowerInvariant();
		string a = (arg ?? "").Trim().ToLowerInvariant();
		if (c == "hogtiewrithe")
		{
			return WritheHook(a);
		}
		if (c == "names")
		{
			return NamesHook0134();
		}
		PersistVisibleCore.Cmd p = PersistVisibleCore.Parse((a.Length > 0) ? (c + " " + a) : c);
		if (p == PersistVisibleCore.Cmd.None)
		{
			return "Hostage test hook: unknown command '" + cmd + "' (persistcheck | persistcheck fix | hogtiewrithe [judge]).";
		}
		return PersistCheckHook(p);
	}

	private string PersistCheckHook(PersistVisibleCore.Cmd cmd)
	{
		bool fix = cmd == PersistVisibleCore.Cmd.Fix;
		StringBuilder sb = new StringBuilder();
		int rows = 0;
		int bad = 0;
		int missing = 0;
		int saved = 0;
		int pl = 0;
		try
		{
			pl = N.PlayerPed();
		}
		catch
		{
		}
		Vector3 pp = Vector3.Zero;
		try
		{
			if (pl != 0)
			{
				pp = N.Coords(pl);
			}
		}
		catch
		{
		}
		HashSet<int> seen = new HashSet<int>();
		if (_persist != null)
		{
			LooseHostageRecord[] array = _persist.Items.ToArray();
			foreach (LooseHostageRecord rec in array)
			{
				if (rec == null || string.IsNullOrEmpty(rec.Id))
				{
					continue;
				}
				saved++;
				int ped = PersistCleanLivePed(rec.Id);
				if (ped == 0)
				{
					float d = (float)Math.Sqrt((rec.X - pp.X) * (rec.X - pp.X) + (rec.Y - pp.Y) * (rec.Y - pp.Y) + (rec.Z - pp.Z) * (rec.Z - pp.Z));
					bool inRange = d <= Cfg.PersistSpawnM;
					if (inRange && (rec.Tied || rec.Shackled))
					{
						missing++;
					}
					sb.Append("\n  saved id=" + rec.Id + " model=0x" + rec.ModelHash.ToString("X8") + " tied=" + rec.Tied + " shackled=" + rec.Shackled + " at " + PersistVisibleCore.F(rec.X) + "," + PersistVisibleCore.F(rec.Y) + "," + PersistVisibleCore.F(rec.Z) + " dist=" + PersistVisibleCore.F(d) + " m: NO LIVE PED (handle none)" + (inRange ? (" - within " + PersistVisibleCore.F(Cfg.PersistSpawnM) + " m, should be re-created") : " - out of spawn range, not re-created yet"));
				}
				else
				{
					seen.Add(ped);
					rows++;
					if (!PersistCheckRow(sb, ped, rec, pp, fix))
					{
						bad++;
					}
				}
			}
		}
		foreach (Hostage h in List)
		{
			if (h != null && !h.Finished && h.Ped != 0 && !seen.Contains(h.Ped) && !string.IsNullOrEmpty(h.PersistId) && h.WeOwnPersistence && N.Exists(h.Ped))
			{
				seen.Add(h.Ped);
				rows++;
				if (!PersistCheckRow(sb, h.Ped, null, pp, fix))
				{
					bad++;
				}
			}
		}
		string text = PersistVisibleCore.Verdict(fix, rows, bad, missing, saved) + sb.ToString();
		Log.Info(text.Replace("\n", " | "));
		return text;
	}

	private bool PersistCheckRow(StringBuilder sb, int ped, LooseHostageRecord rec, Vector3 pp, bool fix)
	{
		string did = "";
		string id = ((rec != null) ? rec.Id : ((Find(ped) != null) ? Find(ped).PersistId : "?"));
		if (fix)
		{
			did = PersistVisibleForce(ped, out var _, out var _, out var _);
			uint oh = 0u;
			try
			{
				oh = N.GetMetaOutfitHash(ped);
			}
			catch
			{
			}
			if (oh == 0)
			{
				string vr = PersistVisibleDress(ped);
				did = did + ((did.Length > 0) ? " " : "") + "outfit-variation(" + vr + ")";
			}
		}
		bool exists = false;
		try
		{
			exists = N.Exists(ped);
		}
		catch
		{
		}
		uint model = 0u;
		if (exists)
		{
			try
			{
				model = N.Model(ped);
			}
			catch
			{
			}
		}
		bool modelOk = ((rec == null) ? exists : (exists && (model == 0 || model == rec.ModelHash)));
		bool vis = true;
		try
		{
			vis = ENTITY.IS_ENTITY_VISIBLE(ped);
		}
		catch
		{
		}
		int alpha = -1;
		try
		{
			alpha = ENTITY.GET_ENTITY_ALPHA(ped);
		}
		catch
		{
		}
		bool collOff = false;
		try
		{
			collOff = ENTITY.GET_ENTITY_COLLISION_DISABLED(ped);
		}
		catch
		{
		}
		bool onScreen = false;
		try
		{
			onScreen = ENTITY.IS_ENTITY_ON_SCREEN(ped);
		}
		catch
		{
		}
		Vector3 c = Vector3.Zero;
		try
		{
			c = N.Coords(ped);
		}
		catch
		{
		}
		uint outfit = 0u;
		try
		{
			outfit = N.GetMetaOutfitHash(ped);
		}
		catch
		{
		}
		bool dead = false;
		try
		{
			dead = N.IsDead(ped);
		}
		catch
		{
		}
		Hostage h = Find(ped);
		string state = ((h == null) ? "not tracked" : (h.State.ToString() + (dead ? " (dead)" : "")));
		bool underground = rec != null && PersistVisibleCore.Fell(c.Z, rec.Z);
		float d = (float)Math.Sqrt((c.X - pp.X) * (c.X - pp.X) + (c.Y - pp.Y) * (c.Y - pp.Y) + (c.Z - pp.Z) * (c.Z - pp.Z));
		bool ok = PersistVisibleCore.RowOk(exists, modelOk, vis, alpha, collOff, underground);
		sb.Append("\n  " + (ok ? "ok  " : "BAD ") + "id=" + id + " handle=" + ped + " valid=" + exists + " modelOk=" + modelOk + " visible=" + vis + " alpha=" + alpha + " collisionDisabled=" + collOff + " pos=" + PersistVisibleCore.F(c.X) + "," + PersistVisibleCore.F(c.Y) + "," + PersistVisibleCore.F(c.Z) + ((rec != null) ? (" (saved z " + PersistVisibleCore.F(rec.Z) + ")") : "") + " state=" + state + " dist=" + PersistVisibleCore.F(d) + " m onScreen=" + onScreen + " metaOutfit=0x" + outfit.ToString("X8") + ((did.Length > 0) ? (" | FIX forced: " + did) : "") + ((ok && !onScreen && d < 15f) ? (" | note: flags fine but not on screen at " + PersistVisibleCore.F(d) + " m - look away / turn to him") : "") + ((ok && outfit == 0) ? " | note: metaOutfit 0 - a flag-correct man with no outfit variation is not drawn; if you cannot see him, run 'persistcheck fix'" : ""));
		return ok;
	}

	private bool PersistCleanDupLookAlike(int ped)
	{
		return _pcDupLook.Contains(ped);
	}

	private void PersistCleanNoteCreated(int ped, string id)
	{
		if (ped == 0 || string.IsNullOrEmpty(id))
		{
			return;
		}
		uint j = 0u;
		try
		{
			j = N.Model(ped);
		}
		catch
		{
		}
		_persistCreatedByUs[ped] = new KeyValuePair<string, uint>(id, j);
		if (_persistCreatedByUs.Count <= 200)
		{
			return;
		}
		foreach (int i in new List<int>(_persistCreatedByUs.Keys))
		{
			bool ex = false;
			try
			{
				ex = N.Exists(i);
			}
			catch
			{
			}
			if (!ex)
			{
				_persistCreatedByUs.Remove(i);
			}
		}
	}

	private bool PersistCleanCreatedByUs(int ped, string id)
	{
		if (ped == 0 || string.IsNullOrEmpty(id) || !_persistCreatedByUs.TryGetValue(ped, out var v))
		{
			return false;
		}
		if (!string.Equals(v.Key, id, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		uint i = 0u;
		try
		{
			i = N.Model(ped);
		}
		catch
		{
		}
		if (v.Value != 0 && i != 0)
		{
			return v.Value == i;
		}
		return true;
	}

	private void PersistCleanTick(int player, int now)
	{
		if (!PersistCleanCore.Enabled || (now < _persistCleanAt && _persistCleanAt - now < 5000))
		{
			return;
		}
		_persistCleanAt = now + 400;
		if (_persist == null)
		{
			return;
		}
		int budget = PersistCleanCore.MaxPerTick;
		for (int i = 0; i < _persist.Items.Count; i++)
		{
			if (budget <= 0)
			{
				break;
			}
			LooseHostageRecord rec = _persist.Items[i];
			if (rec != null && !string.IsNullOrEmpty(rec.Id) && rec.ModelHash != 0)
			{
				try
				{
					budget -= PersistCleanOne(rec, now);
				}
				catch (Exception ex2)
				{
					Log.Error("PERSISTCLEAN: " + rec.Id + ": " + ex2.Message);
				}
			}
		}
		try
		{
			PersistCleanVisLive(now);
		}
		catch (Exception ex)
		{
			Log.Error("PERSISTCLEAN vis: " + ex.Message);
		}
		if (_persistCleanTestUntil != 0 && now - _persistCleanTestUntil > 0)
		{
			PersistCleanTestFinish(now, "timeout");
		}
	}

	private int PersistCleanOne(LooseHostageRecord rec, int now)
	{
		int live = PersistCleanLivePed(rec.Id);
		List<int> matches = PersistCleanMatches(rec);
		if (matches.Count == 0)
		{
			return 0;
		}
		int used = 0;
		int adopted = live;
		if (adopted == 0)
		{
			adopted = PersistCleanPickAdopt(rec, matches);
			if (adopted != 0)
			{
				PersistAdopt(rec, adopted, now);
				used++;
			}
		}
		else
		{
			PersistCleanVisOne(adopted, rec.Id);
		}
		foreach (int ped in matches)
		{
			if (used >= PersistCleanCore.MaxPerTick)
			{
				break;
			}
			if (ped != adopted && PersistCleanCore.Decide(PersistCleanFacts(ped, rec, adopted != 0, ped == live || ped == adopted)) == PersistCleanCore.Verdict.Cleanup && PersistCleanRemove(ped, rec.Id, "duplicate at persist record"))
			{
				used++;
			}
		}
		return used;
	}

	private int PersistCleanLivePed(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return 0;
		}
		foreach (Hostage h in List)
		{
			if (h != null && !h.Finished && string.Equals(h.PersistId, id, StringComparison.OrdinalIgnoreCase) && h.Ped != 0 && N.Exists(h.Ped))
			{
				return h.Ped;
			}
		}
		return 0;
	}

	private List<int> PersistCleanMatches(LooseHostageRecord rec)
	{
		List<int> list = new List<int>();
		Ped[] all;
		try
		{
			all = World.GetAllPeds();
		}
		catch
		{
			return list;
		}
		if (all == null)
		{
			return list;
		}
		float i = PersistCleanCore.MatchM;
		Ped[] array = all;
		foreach (Ped p in array)
		{
			if (p == null)
			{
				continue;
			}
			int ped = p.Handle;
			if (ped == 0)
			{
				continue;
			}
			try
			{
				if (N.Exists(ped) && !N.IsDead(ped) && N.Model(ped) == rec.ModelHash)
				{
					Vector3 c = N.Coords(ped);
					if (PersistCleanCore.InRange(c.X, c.Y, c.Z, rec.X, rec.Y, rec.Z, i))
					{
						list.Add(ped);
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private int PersistCleanPickAdopt(LooseHostageRecord rec, List<int> matches)
	{
		int best = 0;
		int bestScore = -1;
		float bx = 0f;
		float by = 0f;
		float bz = 0f;
		foreach (int ped in matches)
		{
			PersistCleanCore.Facts f = PersistCleanFacts(ped, rec, alreadyAdopted: false, liveHostage: false);
			PersistCleanCore.Verdict v = PersistCleanCore.Decide(f);
			if (v == PersistCleanCore.Verdict.Adopt || v == PersistCleanCore.Verdict.VisFix)
			{
				int s = PersistCleanCore.AdoptScore(f);
				Vector3 c = N.Coords(ped);
				if (best == 0 || s > bestScore || (s == bestScore && PersistCleanCore.Closer(c.X, c.Y, c.Z, bx, by, bz, rec.X, rec.Y, rec.Z)))
				{
					best = ped;
					bestScore = s;
					bx = c.X;
					by = c.Y;
					bz = c.Z;
				}
			}
		}
		return best;
	}

	private PersistCleanCore.Facts PersistCleanFacts(int ped, LooseHostageRecord rec, bool alreadyAdopted, bool liveHostage)
	{
		PersistCleanCore.Facts f = new PersistCleanCore.Facts
		{
			Enabled = PersistCleanCore.Enabled
		};
		if (ped == 0)
		{
			return f;
		}
		try
		{
			f.Exists = N.Exists(ped);
		}
		catch
		{
		}
		if (!f.Exists)
		{
			return f;
		}
		try
		{
			f.Dead = N.IsDead(ped);
		}
		catch
		{
		}
		try
		{
			f.Player = N.IsPlayerPed(ped);
		}
		catch
		{
		}
		try
		{
			f.Human = N.IsHuman(ped);
		}
		catch
		{
		}
		try
		{
			f.Story = KatHold.IsStory(ped);
		}
		catch
		{
		}
		try
		{
			f.Crew = OutfitIsMember(ped);
		}
		catch
		{
		}
		try
		{
			f.OutfitCaptive = OutfitOwns(ped);
		}
		catch
		{
		}
		try
		{
			f.Carry = N.IsPlayerCarryingOrPickingUp(ped, N.PlayerPed());
		}
		catch
		{
		}
		f.LiveHostage = liveHostage;
		f.AlreadyAdopted = alreadyAdopted;
		f.TestHook = _persistCleanTest.Contains(ped) && !PersistCleanDupLookAlike(ped);
		if (_persistCleanTest.Contains(ped) && !PersistCleanDupLookAlike(ped))
		{
			f.CreatedByUs = true;
		}
		try
		{
			if (rec != null && N.Model(ped) == rec.ModelHash)
			{
				Vector3 c = N.Coords(ped);
				f.RecordMatch = PersistCleanCore.InRange(c.X, c.Y, c.Z, rec.X, rec.Y, rec.Z, PersistCleanCore.MatchM);
			}
		}
		catch
		{
		}
		try
		{
			bool mission = N.IsMissionEntity(ped);
			bool bound = N.IsCuffed(ped) || N.IsHogtied(ped);
			f.MissionOrBound = mission || bound;
		}
		catch
		{
		}
		try
		{
			f.Invisible = !PersistCleanIsVisible(ped);
		}
		catch
		{
		}
		PersistCleanDupFacts(ped, rec, f);
		return f;
	}

	private void PersistCleanDupFacts(int ped, LooseHostageRecord rec, PersistCleanCore.Facts f)
	{
		int pl = 0;
		try
		{
			pl = N.PlayerPed();
		}
		catch
		{
		}
		f.CreatedByUs = rec != null && PersistCleanCreatedByUs(ped, rec.Id);
		try
		{
			bool combat = pl != 0 && N.IsInCombatWith(ped, pl);
			bool shooting = false;
			try
			{
				shooting = PED.IS_PED_SHOOTING(ped);
			}
			catch
			{
			}
			f.Fighting = combat || shooting;
		}
		catch
		{
			f.Fighting = true;
		}
		try
		{
			string bs = (WoundsBody(ped) ?? "").Trim().ToLowerInvariant();
			if (N.IsRagdoll(ped))
			{
				goto IL_00cd;
			}
			switch (bs)
			{
			case "downed":
			case "writhing":
			case "dazed":
			case "unconscious":
			case "lfd":
				goto IL_00cd;
			}
			int downed = ((bs == "ko") ? 1 : 0);
			goto IL_00ce;
			IL_00ce:
			f.Downed = (byte)downed != 0;
			goto end_IL_0058;
			IL_00cd:
			downed = 1;
			goto IL_00ce;
			end_IL_0058:;
		}
		catch
		{
			f.Downed = true;
		}
		try
		{
			f.GettingUp = Function.Call<bool>(3059318355911511788uL, new InputArgument[1] { ped });
		}
		catch
		{
			f.GettingUp = true;
		}
		try
		{
			f.AimedAt = N.IsAimingAt(ped);
		}
		catch
		{
			f.AimedAt = true;
		}
		try
		{
			bool tracked = Find(ped) != null;
			bool bound = N.IsCuffed(ped) || N.IsHogtied(ped);
			f.Held = tracked || bound;
		}
		catch
		{
			f.Held = true;
		}
		try
		{
			bool mission = N.IsMissionEntity(ped);
			f.ForeignMission = mission && !f.CreatedByUs;
		}
		catch
		{
			f.ForeignMission = true;
		}
		try
		{
			if (rec != null && rec.OutfitHash != 0)
			{
				uint look = N.GetMetaOutfitHash(ped);
				f.OutfitDiffers = look != 0 && look != rec.OutfitHash;
			}
		}
		catch
		{
			f.OutfitDiffers = true;
		}
	}

	private bool OutfitIsMember(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> f && f(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void PersistAdopt(LooseHostageRecord rec, int ped, int now)
	{
		if (rec == null || ped == 0 || !N.Exists(ped))
		{
			return;
		}
		if (LiveHasId(rec.Id) || Find(ped) != null)
		{
			PersistCleanVisOne(ped, rec.Id);
			_persistSpawned.Add(rec.Id);
			_persistDespawnKeep.Remove(rec.Id);
			return;
		}
		Hostage h = Track(ped, CaptureSource.Api, HostageState.Bound);
		h.PersistId = rec.Id;
		h.WeOwnPersistence = true;
		h.LastX = rec.X;
		h.LastY = rec.Y;
		h.LastZ = rec.Z;
		h.LastHeading = rec.Heading;
		h.LastPosValid = true;
		RestoreBound(h, rec.Shackled);
		_persistSpawned.Add(rec.Id);
		_persistDespawnKeep.Remove(rec.Id);
		PersistCleanVisOne(ped, rec.Id);
		if (PersistVisibleCore.Enabled)
		{
			try
			{
				PersistVisibleAdopted(ped, rec);
			}
			catch
			{
			}
		}
		Log.Info(PersistCleanCore.Line(ped, rec.Id, PersistCleanCore.Verdict.Adopt, "model=0x" + rec.ModelHash.ToString("X8") + " at " + rec.X.ToString("0.0") + "," + rec.Y.ToString("0.0") + "," + rec.Z.ToString("0.0")));
		Log.Info("PERSIST: adopted " + h.Label + " id=" + rec.Id + " model=0x" + rec.ModelHash.ToString("X8") + " tied=" + rec.Tied + " shackled=" + rec.Shackled + " at " + rec.X.ToString("0.0") + "," + rec.Y.ToString("0.0") + "," + rec.Z.ToString("0.0") + " (existing ped, not created)");
	}

	private void PersistCleanVisLive(int now)
	{
		foreach (Hostage h in List)
		{
			if (h != null && !h.Finished && h.Ped != 0 && N.Exists(h.Ped) && !N.IsDead(h.Ped))
			{
				PersistCleanVisOne(h.Ped, h.PersistId);
			}
		}
	}

	private void PersistCleanVisOne(int ped, string id)
	{
		if (ped != 0 && N.Exists(ped) && !PersistCleanIsVisible(ped))
		{
			PersistCleanSetVisible(ped, on: true);
			Log.Info(PersistCleanCore.Line(ped, id, PersistCleanCore.Verdict.VisFix, "SET_ENTITY_VISIBLE true"));
		}
	}

	private bool PersistCleanIsVisible(int ped)
	{
		try
		{
			return ENTITY.IS_ENTITY_VISIBLE(ped);
		}
		catch
		{
			return true;
		}
	}

	private void PersistCleanSetVisible(int ped, bool on)
	{
		try
		{
			ENTITY.SET_ENTITY_VISIBLE(ped, on);
		}
		catch
		{
		}
	}

	private bool PersistCleanRemove(int ped, string id, string why)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped) || N.IsPlayerPed(ped))
			{
				return false;
			}
			if (OutfitIsMember(ped) || OutfitOwns(ped) || N.IsPlayerCarryingOrPickingUp(ped, N.PlayerPed()))
			{
				return false;
			}
			if (PersistCleanProtectedNow(ped, id))
			{
				return false;
			}
			Hostage h = Find(ped);
			if (h != null)
			{
				ClearHostageBlip(h);
			}
			PersistCleanSetVisible(ped, on: true);
			try
			{
				if (N.IsCuffed(ped))
				{
					N.EnableHandcuffs(ped, on: false);
					N.UncuffPed(ped);
				}
			}
			catch
			{
			}
			try
			{
				N.BlockEvents(ped, on: false);
			}
			catch
			{
			}
			try
			{
				N.KeepTask(ped, on: false);
			}
			catch
			{
			}
			try
			{
				N.ClearTasksNow(ped);
			}
			catch
			{
			}
			try
			{
				N.SetMission(ped);
			}
			catch
			{
			}
			try
			{
				N.DeleteEntity(ped);
			}
			catch
			{
			}
			bool gone = !N.Exists(ped);
			if (!gone)
			{
				try
				{
					N.NoLongerNeeded(ped);
				}
				catch
				{
				}
				gone = !N.Exists(ped);
			}
			if (h != null && !h.Finished)
			{
				h.Finished = true;
			}
			_persistCleanTest.Remove(ped);
			Log.Info(PersistCleanCore.Line(ped, id, PersistCleanCore.Verdict.Cleanup, (gone ? "deleted" : "released") + " " + why));
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("PERSISTCLEAN remove ped=" + ped + ": " + ex.Message);
			return false;
		}
	}

	private bool PersistCleanProtectedNow(int ped, string id)
	{
		try
		{
			if (!PersistCleanCore.DuplicateDelete)
			{
				Log.Info("[PERSISTCLEAN] ped=" + ped + " id=" + id + " kept: [PersistClean] DuplicateDelete=false");
				return true;
			}
			LooseHostageRecord rec = null;
			try
			{
				if (_persist != null && !string.IsNullOrEmpty(id))
				{
					rec = _persist.Find(id);
				}
			}
			catch
			{
			}
			PersistCleanCore.Facts f = new PersistCleanCore.Facts();
			try
			{
				f.Story = KatHold.IsStory(ped);
			}
			catch
			{
				f.Story = true;
			}
			try
			{
				f.Invisible = !PersistCleanIsVisible(ped);
			}
			catch
			{
				f.Invisible = false;
			}
			PersistCleanDupFacts(ped, rec, f);
			if (_persistCleanTest.Contains(ped) && !PersistCleanDupLookAlike(ped))
			{
				f.CreatedByUs = true;
			}
			if (f.Story)
			{
				Log.Info("[PERSISTCLEAN] ped=" + ped + " id=" + id + " kept: story character");
				return true;
			}
			if (!PersistCleanCore.ProvenInvisibleCopy(f))
			{
				Log.Info("[PERSISTCLEAN] ped=" + ped + " id=" + id + " kept: not a proven invisible copy of ours (ours=" + f.CreatedByUs + " invisible=" + f.Invisible + " fighting=" + f.Fighting + " down=" + f.Downed + " gettingUp=" + f.GettingUp + " aimedAt=" + f.AimedAt + " held=" + f.Held + " otherModMission=" + f.ForeignMission + " outfitDiffers=" + f.OutfitDiffers + ")");
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			Log.Error("PERSISTCLEAN guard ped=" + ped + ": " + ex.Message + " - kept");
			return true;
		}
	}

	private int PersistDupSpawn(uint model, float x, float y, float z)
	{
		int p = 0;
		try
		{
			p = N.CreatePed(model, x, y, z, 0f);
		}
		catch
		{
		}
		if (p != 0 && N.Exists(p))
		{
			try
			{
				N.SetMission(p);
			}
			catch
			{
			}
		}
		return p;
	}

	private string PersistDupTest(int now)
	{
		PersistDupWipe("restart");
		if (_persistCleanTest.Count > 0)
		{
			PersistCleanTestWipe("persistdup");
		}
		int player = N.PlayerPed();
		if (player == 0 || !N.Exists(player))
		{
			return PersistDupLog(PersistDupResult(ok: false, "no player"));
		}
		Vector3 pp;
		try
		{
			pp = N.Coords(player);
		}
		catch
		{
			return PersistDupLog(PersistDupResult(ok: false, "no player pos"));
		}
		uint model = 0u;
		try
		{
			model = N.Model(player);
		}
		catch
		{
		}
		if (model == 0)
		{
			return PersistDupLog(PersistDupResult(ok: false, "no model"));
		}
		try
		{
			N.RequestModel(model);
		}
		catch
		{
		}
		for (int w = 0; w < 40; w++)
		{
			if (N.ModelLoaded(model))
			{
				break;
			}
			Script.Wait(50);
		}
		if (!N.ModelLoaded(model))
		{
			return PersistDupLog(PersistDupResult(ok: false, "model did not load"));
		}
		float x = pp.X + 4f;
		float y = pp.Y;
		float z = pp.Z;
		_pcDupLive = PersistDupSpawn(model, x, y, z);
		_pcDupA = PersistDupSpawn(model, x + 1.2f, y + 0.6f, z);
		_pcDupB = PersistDupSpawn(model, x - 1.2f, y + 0.6f, z);
		try
		{
			N.ReleaseModel(model);
		}
		catch
		{
		}
		int[] array = new int[3] { _pcDupLive, _pcDupA, _pcDupB };
		foreach (int q in array)
		{
			_persistCleanTest.Add(q);
		}
		_pcDupLook.Add(_pcDupA);
		_pcDupLook.Add(_pcDupB);
		if (_pcDupLive == 0 || _pcDupA == 0 || _pcDupB == 0 || !N.Exists(_pcDupLive) || !N.Exists(_pcDupA) || !N.Exists(_pcDupB))
		{
			PersistDupWipe("spawn failed");
			return PersistDupLog(PersistDupResult(ok: false, "CREATE_PED did not give three living men"));
		}
		_pcDupId = "pd-test-" + Guid.NewGuid().ToString("N").Substring(0, 8);
		_pcDupRec = new LooseHostageRecord
		{
			Id = _pcDupId,
			ModelHash = model,
			X = x,
			Y = y,
			Z = z,
			Heading = 0f,
			Tied = true,
			Shackled = false,
			Preset = -1,
			SavedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
		};
		if (_persist == null && !_persistLoaded)
		{
			PersistInit();
		}
		if (_persist != null)
		{
			_persist.Upsert(_pcDupRec);
		}
		try
		{
			Track(_pcDupLive, CaptureSource.Api, HostageState.Bound).PersistId = _pcDupId;
		}
		catch (Exception ex)
		{
			PersistDupWipe("track failed");
			return PersistDupLog(PersistDupResult(ok: false, "track live test hostage: " + ex.Message));
		}
		PersistCleanSetVisible(_pcDupA, on: true);
		PersistCleanSetVisible(_pcDupB, on: true);
		_pcDupAt = now;
		string r1 = PersistDupRunPass("start");
		return PersistDupLog(r1 + " | now aim at look-alike B (ped " + _pcDupB + ") and run 'persistdup judge'.");
	}

	private string PersistDupRunPass(string when)
	{
		try
		{
			if (_pcDupRec != null)
			{
				PersistCleanOne(_pcDupRec, Now);
			}
		}
		catch (Exception ex)
		{
			return PersistDupResult(ok: false, "scan: " + ex.Message);
		}
		return PersistDupJudgeLine(when);
	}

	private string PersistDupJudge(int now)
	{
		if (_pcDupRec == null)
		{
			return PersistDupLog(PersistDupResult(ok: false, "no persistdup run - run 'persistdup' first"));
		}
		string all = PersistDupRunPass("judge");
		PersistDupWipe("judge");
		return PersistDupLog(all + " (test men wiped)");
	}

	private string PersistDupJudgeLine(string when)
	{
		bool liveOk = _pcDupLive != 0 && N.Exists(_pcDupLive);
		bool aOk = _pcDupA != 0 && N.Exists(_pcDupA);
		bool bOk = _pcDupB != 0 && N.Exists(_pcDupB);
		bool bAimed = false;
		try
		{
			bAimed = N.IsAimingAt(_pcDupB);
		}
		catch
		{
		}
		bool aVis = PersistCleanIsVisible(_pcDupA);
		bool oldWouldA = liveOk && PersistDupMission(_pcDupA);
		bool oldWouldB = liveOk && PersistDupMission(_pcDupB);
		bool ok = liveOk && aOk && bOk;
		string d = "live test hostage ped=" + _pcDupLive + (liveOk ? " kept" : " GONE") + "; visible look-alike A ped=" + _pcDupA + (aOk ? " kept" : " DELETED") + " visible=" + aVis + "; look-alike B ped=" + _pcDupB + (bOk ? " kept" : " DELETED") + " aimedAt=" + bAimed + "; old rule would delete A=" + oldWouldA + " B=" + oldWouldB + "; DuplicateDelete=" + PersistCleanCore.DuplicateDelete + " Enabled=" + PersistCleanCore.Enabled;
		if (!bAimed)
		{
			d += "; NOTE: you were not aiming at B - aim at B and run 'persistdup judge' again";
		}
		return PersistDupResult(ok, when + ": " + d);
	}

	private bool PersistDupMission(int ped)
	{
		try
		{
			return N.Exists(ped) && N.IsMissionEntity(ped);
		}
		catch
		{
			return false;
		}
	}

	private static string PersistDupResult(bool ok, string d)
	{
		return "[PERSISTDUP-TEST] " + (ok ? "PASS" : "FAIL") + " " + d;
	}

	private string PersistDupLog(string r)
	{
		Log.Info(r);
		return r;
	}

	private void PersistDupWipe(string why)
	{
		int[] array = new int[3] { _pcDupLive, _pcDupA, _pcDupB };
		foreach (int q in array)
		{
			if (q == 0)
			{
				continue;
			}
			_persistCleanTest.Remove(q);
			_pcDupLook.Remove(q);
			try
			{
				Hostage h = Find(q);
				if (h != null && !h.Finished)
				{
					h.Finished = true;
				}
			}
			catch
			{
			}
			try
			{
				if (N.Exists(q) && !N.IsDead(q))
				{
					N.SetMission(q);
					N.DeleteEntity(q);
				}
			}
			catch
			{
			}
		}
		if (_persist != null && !string.IsNullOrEmpty(_pcDupId))
		{
			_persist.Remove(_pcDupId);
			try
			{
				PersistWriteNow("persistdup-test");
			}
			catch
			{
			}
		}
		_pcDupLive = (_pcDupA = (_pcDupB = 0));
		_pcDupId = null;
		_pcDupRec = null;
	}

	internal string PersistCleanHook(string cmd)
	{
		int now = Now;
		string c = (cmd ?? "").Trim().ToLowerInvariant();
		switch (c)
		{
		case "start":
			return PersistCleanTestStart(now);
		case "judge":
			return PersistCleanTestFinish(now, "judge");
		case "off":
			return PersistCleanCore.TestNeedOn();
		case "persistdup":
		case "dup":
			return PersistDupTest(now);
		case "persistdup judge":
		case "dup judge":
			return PersistDupJudge(now);
		default:
		{
			PersistVisibleCore.Cmd pv = PersistVisibleCore.Parse(c);
			if (pv != 0)
			{
				return PersistCheckHook(pv);
			}
			return "PersistClean test: unknown command (start|judge|persistdup|persistdup judge|persistcheck|persistcheck fix).";
		}
		}
	}

	private string PersistCleanTestStart(int now)
	{
		if (!PersistCleanCore.Enabled)
		{
			_persistCleanTestResult = PersistCleanCore.TestNeedOn();
			Log.Info(_persistCleanTestResult);
			return _persistCleanTestResult;
		}
		PersistCleanTestWipe("restart");
		int player = N.PlayerPed();
		if (player == 0 || !N.Exists(player))
		{
			return PersistCleanCore.TestFail("no player");
		}
		Vector3 ppos;
		try
		{
			ppos = N.Coords(player);
		}
		catch
		{
			return PersistCleanCore.TestFail("no player pos");
		}
		uint model;
		try
		{
			model = N.Model(player);
		}
		catch
		{
			model = 0u;
		}
		if (model == 0)
		{
			return PersistCleanCore.TestFail("no model");
		}
		try
		{
			N.RequestModel(model);
		}
		catch
		{
		}
		int wait = 0;
		while (wait < 40)
		{
			bool ok = false;
			try
			{
				ok = N.ModelLoaded(model);
			}
			catch
			{
			}
			if (ok)
			{
				break;
			}
			wait++;
			Script.Wait(50);
		}
		if (!N.ModelLoaded(model))
		{
			return PersistCleanCore.TestFail("model did not load");
		}
		float x = ppos.X + 3f;
		float y = ppos.Y;
		float z = ppos.Z;
		int a = 0;
		int b = 0;
		try
		{
			a = N.CreatePed(model, x, y, z, 0f);
		}
		catch (Exception ex3)
		{
			return PersistCleanCore.TestFail("CREATE_PED a: " + ex3.Message);
		}
		try
		{
			b = N.CreatePed(model, x + 0.4f, y, z, 0f);
		}
		catch (Exception ex2)
		{
			return PersistCleanCore.TestFail("CREATE_PED b: " + ex2.Message);
		}
		try
		{
			N.ReleaseModel(model);
		}
		catch
		{
		}
		if (a == 0 || !N.Exists(a) || b == 0 || !N.Exists(b) || N.IsDead(a) || N.IsDead(b) || N.IsPlayerPed(a) || N.IsPlayerPed(b))
		{
			if (a != 0)
			{
				PersistCleanRemove(a, "test", "start failed");
			}
			if (b != 0)
			{
				PersistCleanRemove(b, "test", "start failed");
			}
			return PersistCleanCore.TestFail("CREATE_PED did not give two living men");
		}
		try
		{
			N.SetMission(a);
			N.SetMission(b);
		}
		catch
		{
		}
		PersistCleanSetVisible(a, on: false);
		PersistCleanSetVisible(b, on: false);
		_persistCleanTest.Add(a);
		_persistCleanTest.Add(b);
		_persistCleanTestId = "pc-test-" + Guid.NewGuid().ToString("N").Substring(0, 8);
		_persistCleanTestRec = new LooseHostageRecord
		{
			Id = _persistCleanTestId,
			ModelHash = model,
			X = x,
			Y = y,
			Z = z,
			Heading = 0f,
			Tied = true,
			Shackled = false,
			Preset = -1,
			SavedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
		};
		if (_persist == null && !_persistLoaded)
		{
			PersistInit();
		}
		if (_persist != null)
		{
			_persist.Upsert(_persistCleanTestRec);
		}
		_persistCleanTestUntil = now + 8000;
		try
		{
			PersistCleanOne(_persistCleanTestRec, now);
		}
		catch (Exception ex)
		{
			return PersistCleanCore.TestFail("scan: " + ex.Message);
		}
		string msg = "PersistClean test started: two invisible mission peds at 3 m. One should be adopted and made visible, the other removed. Run judge.";
		Log.Info("[PERSISTCLEAN-TEST] started pedA=" + a + " pedB=" + b + " id=" + _persistCleanTestId);
		return msg;
	}

	private string PersistCleanTestFinish(int now, string why)
	{
		_persistCleanTestUntil = 0;
		if (!PersistCleanCore.Enabled)
		{
			PersistCleanTestWipe("off");
			_persistCleanTestResult = PersistCleanCore.TestNeedOn();
			Log.Info(_persistCleanTestResult);
			return _persistCleanTestResult;
		}
		int adopted = 0;
		int cleanedGone = 0;
		int vis = 0;
		int left = 0;
		int stillInv = 0;
		LooseHostageRecord rec = _persistCleanTestRec;
		foreach (int ped in new List<int>(_persistCleanTest))
		{
			bool exists = false;
			try
			{
				exists = N.Exists(ped) && !N.IsDead(ped);
			}
			catch
			{
			}
			if (!exists)
			{
				cleanedGone++;
				continue;
			}
			left++;
			bool inv = false;
			try
			{
				inv = !PersistCleanIsVisible(ped);
			}
			catch
			{
			}
			if (inv)
			{
				stillInv++;
			}
			if (rec != null && PersistCleanLivePed(rec.Id) == ped)
			{
				adopted++;
				if (!inv)
				{
					vis++;
				}
			}
		}
		PersistCleanTestWipe("judge");
		string result = (_persistCleanTestResult = ((adopted != 1 || cleanedGone < 1 || stillInv != 0 || vis != 1) ? PersistCleanCore.TestFail("adopted=" + adopted + " cleaned=" + cleanedGone + " visfix=" + vis + " leftover-before-wipe=" + left + " still-invisible=" + stillInv + " why=" + why) : PersistCleanCore.TestPass(adopted, cleanedGone, vis, 0)));
		Log.Info(result);
		return result;
	}

	private void PersistCleanTestWipe(string why)
	{
		foreach (int ped in new List<int>(_persistCleanTest))
		{
			if (!PersistCleanDupLookAlike(ped))
			{
				PersistCleanRemove(ped, _persistCleanTestId ?? "test", "test wipe " + why);
			}
		}
		_persistCleanTest.Clear();
		if (_persist != null && !string.IsNullOrEmpty(_persistCleanTestId))
		{
			_persist.Remove(_persistCleanTestId);
			try
			{
				PersistWriteNow("persistclean-test");
			}
			catch
			{
			}
		}
		_persistCleanTestId = null;
		_persistCleanTestRec = null;
	}

	private unsafe float PersistVisibleSpawnZ(LooseHostageRecord rec)
	{
		float gz = 0f;
		bool found = false;
		try
		{
			found = MISC.GET_GROUND_Z_FOR_3D_COORD(rec.X, rec.Y, rec.Z + 3f, &gz, p4: false);
		}
		catch
		{
			found = false;
		}
		return PersistVisibleCore.SpawnZ(rec.Z, found, gz);
	}

	private string PersistVisibleDress(int ped)
	{
		try
		{
			PED._SET_RANDOM_OUTFIT_VARIATION(ped, p1: true);
			return "called";
		}
		catch (Exception ex)
		{
			return "FAILED " + ex.Message;
		}
	}

	private string PersistVisibleForce(int ped, out bool visibleBefore, out int alphaBefore, out bool collOffBefore)
	{
		visibleBefore = true;
		alphaBefore = -1;
		collOffBefore = false;
		try
		{
			visibleBefore = ENTITY.IS_ENTITY_VISIBLE(ped);
		}
		catch
		{
		}
		try
		{
			alphaBefore = ENTITY.GET_ENTITY_ALPHA(ped);
		}
		catch
		{
		}
		try
		{
			collOffBefore = ENTITY.GET_ENTITY_COLLISION_DISABLED(ped);
		}
		catch
		{
		}
		string did = "";
		if (!visibleBefore)
		{
			try
			{
				ENTITY.SET_ENTITY_VISIBLE(ped, toggle: true);
			}
			catch
			{
			}
			did += "visible ";
		}
		if (alphaBefore >= 0 && alphaBefore < 255)
		{
			try
			{
				ENTITY.RESET_ENTITY_ALPHA(ped);
			}
			catch
			{
			}
			did = did + "alpha(" + alphaBefore + "->255) ";
		}
		if (collOffBefore)
		{
			try
			{
				ENTITY.SET_ENTITY_COLLISION(ped, toggle: true, keepPhysics: true);
			}
			catch
			{
			}
			did += "collision ";
		}
		return did.Trim();
	}

	private void PersistVisibleFinish(int ped, Hostage h, LooseHostageRecord rec, float spawnZ, string variation, int now)
	{
		bool vis;
		int alpha;
		bool collOff;
		string forced = PersistVisibleForce(ped, out vis, out alpha, out collOff);
		Log.Info(PersistVisibleCore.RestoredLine(rec.Id, ped, rec.ModelHash, variation, (rec.OutfitHash != 0) ? ("0x" + rec.OutfitHash.ToString("X8")) : ((rec.Preset >= 0) ? ("preset " + rec.Preset) : "none (record has no outfit)"), vis, alpha, !collOff, rec.Z, spawnZ, (h == null) ? "?" : h.State.ToString(), rec.Tied, rec.Shackled) + (string.IsNullOrEmpty(forced) ? "" : (" | forced " + forced)));
		_pvWatch.Add(new PvWatch
		{
			Ped = ped,
			Id = rec.Id,
			Model = rec.ModelHash,
			X = rec.X,
			Y = rec.Y,
			Z = rec.Z,
			At = now,
			NextAt = now + 500
		});
	}

	private void PersistVisibleAdopted(int ped, LooseHostageRecord rec)
	{
		bool vis;
		int alpha;
		bool collOff;
		string forced = PersistVisibleForce(ped, out vis, out alpha, out collOff);
		Log.Info("[PERSIST] adopted id=" + rec.Id + " ped=" + ped + " visible=" + vis + " alpha=" + alpha + " collision=" + (collOff ? "OFF" : "on") + " | forced: " + (string.IsNullOrEmpty(forced) ? "nothing needed" : forced));
	}

	private unsafe void PersistVisibleTick(int now)
	{
		for (int i = _pvWatch.Count - 1; i >= 0; i--)
		{
			PvWatch w = _pvWatch[i];
			if (now >= w.NextAt)
			{
				w.NextAt = now + 500;
				bool ex = false;
				try
				{
					ex = N.Exists(w.Ped);
				}
				catch
				{
				}
				uint j = 0u;
				if (ex)
				{
					try
					{
						j = N.Model(w.Ped);
					}
					catch
					{
					}
				}
				bool modelOk = ex && (j == 0 || j == w.Model);
				if (!ex || !modelOk || N.IsDead(w.Ped))
				{
					if (!w.Verified)
					{
						Log.Info(PersistVisibleCore.VerifyLine(w.Id, w.Ped, ex, modelOk, visible: false, -1, collisionOff: false, 0f, w.Z, ""));
					}
					_pvWatch.RemoveAt(i);
				}
				else
				{
					float z = w.Z;
					try
					{
						z = N.Coords(w.Ped).Z;
					}
					catch
					{
					}
					if (PersistVisibleCore.Fell(z, w.Z))
					{
						float gz = 0f;
						bool found = false;
						try
						{
							found = MISC.GET_GROUND_Z_FOR_3D_COORD(w.X, w.Y, w.Z + 3f, &gz, p4: false);
						}
						catch
						{
						}
						float nz = PersistVisibleCore.RecoverZ(w.Z, found, gz);
						try
						{
							N.SetCoords(w.Ped, new Vector3(w.X, w.Y, nz));
						}
						catch
						{
						}
						Log.Info("[PERSIST] id=" + w.Id + " ped=" + w.Ped + " fell through the ground (z " + PersistVisibleCore.F(z) + " vs saved " + PersistVisibleCore.F(w.Z) + ") - put back at z " + PersistVisibleCore.F(nz));
					}
					if (!w.Verified && now - w.At >= 2000)
					{
						w.Verified = true;
						bool vis;
						int alpha;
						bool collOff;
						string forced = PersistVisibleForce(w.Ped, out vis, out alpha, out collOff);
						Log.Info(PersistVisibleCore.VerifyLine(w.Id, w.Ped, exists: true, modelOk: true, vis, alpha, collOff, z, w.Z, forced));
					}
					if (now - w.At >= 8000)
					{
						_pvWatch.RemoveAt(i);
					}
				}
			}
		}
	}

	private bool AnyGrabbedNow()
	{
		foreach (Hostage h in List)
		{
			if (!h.Finished && h.Grabbed && N.Exists(h.Ped))
			{
				return true;
			}
		}
		return false;
	}

	private bool PawOwnerActive(string dict, int now)
	{
		if (dict == GrabAttackerDict || dict == "mech_grapple@pistol@_male@_gang3@_healthy@back@loco@attacker")
		{
			return AnyGrabbedNow();
		}
		if (dict == HoldUpVarCore.KneelDict)
		{
			if (_huvKneel && (_srStep == 3 || _srStep == 4))
			{
				return now - _huvEnd < 10000;
			}
			return false;
		}
		if (dict == "mech_busted@arrest")
		{
			if (!_srSoloHands)
			{
				return _srState != SrState.Idle;
			}
			return true;
		}
		return true;
	}

	private void PlayerAnimWatchTick(int now)
	{
		if (!PlayerAnimWatchCore.Enabled || (_pawNextAt != 0 && now - _pawNextAt < 0))
		{
			return;
		}
		_pawNextAt = now + 250;
		int pl = (PlayerAnimWatchCore.PlayerId = N.PlayerPed());
		if (pl == 0)
		{
			return;
		}
		try
		{
			if (Game.IsLoading || Game.IsCutsceneActive || Game.InCutscene)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		if (N.IsDead(pl))
		{
			PlayerAnimWatchCore.Entries.Clear();
			return;
		}
		bool anyGrab = AnyGrabbedNow();
		for (int i = PlayerAnimWatchCore.Entries.Count - 1; i >= 0; i--)
		{
			PlayerAnimWatchCore.Entry e = PlayerAnimWatchCore.Entries[i];
			bool playing = false;
			try
			{
				playing = N.PlayingAnim(pl, e.Dict, e.Clip);
			}
			catch
			{
			}
			switch (PlayerAnimWatchCore.Judge(e, playing, PawOwnerActive(e.Dict, now), now))
			{
			case PlayerAnimWatchCore.Verdict.Forget:
				PlayerAnimWatchCore.Entries.RemoveAt(i);
				break;
			case PlayerAnimWatchCore.Verdict.SoftStop:
				Log.Info(PlayerAnimWatchCore.Log("stopping orphaned / overlong clip on you:", e.Dict, e.Clip, now - e.StartAt));
				try
				{
					N.StopAnim(pl, e.Dict, e.Clip);
				}
				catch
				{
				}
				if (e.Dict == HoldUpVarCore.KneelDict)
				{
					_huvKneel = false;
				}
				break;
			case PlayerAnimWatchCore.Verdict.Clear:
			{
				bool busy = false;
				try
				{
					busy = N.IsOnMount(pl) || N.IsRagdoll(pl) || N.IsGrappling(pl) || N.IsBeingGrappled(pl);
				}
				catch
				{
				}
				if (busy)
				{
					e.StopAt = now;
					break;
				}
				Log.Info(PlayerAnimWatchCore.Log("still playing after stop - CLEAR_PED_TASKS on you:", e.Dict, e.Clip, now - e.StartAt));
				foreach (Hostage h2 in List)
				{
					if (!h2.Finished && h2.Grabbed)
					{
						try
						{
							ReleaseGrab(h2, "anim watchdog");
						}
						catch
						{
						}
					}
				}
				try
				{
					N.ClearTasks(pl);
				}
				catch
				{
				}
				PlayerAnimWatchCore.Entries.RemoveAt(i);
				break;
			}
			}
		}
		if (_pawDragSet && !anyGrab && _pawDragIdleSince == 0)
		{
			_pawDragIdleSince = ((now == 0) ? 1 : now);
		}
		if (anyGrab || !_pawDragSet)
		{
			_pawDragIdleSince = 0;
		}
		if (PlayerAnimWatchCore.DragFlagsOrphaned(_pawDragSet, anyGrab, _pawDragIdleSince, now, 1500))
		{
			Log.Info("[ANIMWATCH] grab flags were still set on you with nothing grabbed - cleared");
			ClearDragFlags(pl, 0);
			_pawDragIdleSince = 0;
		}
		bool grabClip = anyGrab;
		Vector3 p = N.Coords(pl);
		if (!PlayerAnimWatchCore.StuckStep(_pawStuck, grabClip, MoveInput(), p.X, p.Y, now, PlayerAnimWatchCore.StuckMs))
		{
			return;
		}
		Log.Info("[ANIMWATCH] stick held " + PlayerAnimWatchCore.StuckMs + " ms with a grab clip on you and no movement - letting go");
		foreach (Hostage h in List)
		{
			if (!h.Finished && h.Grabbed)
			{
				try
				{
					ReleaseGrab(h, "anim watchdog: stuck");
				}
				catch
				{
				}
			}
		}
	}

	private void RobAllWeaponsInstallHook()
	{
		if (!_rawHookInstalled)
		{
			_rawHookInstalled = true;
			try
			{
				AppDomain.CurrentDomain.SetData("HostageMod.v1.RobAllWeaponsHook", new Func<string, string>(RobAllWeaponsHook));
			}
			catch
			{
			}
			Log.Info("[ROBALLWEAPONS] Enabled=" + RobAllWeaponsCore.Enabled + " Knives=" + RobAllWeaponsCore.TakeKnives + " (RobTakesAllWeapons=false = 0.6.126 take exactly)");
		}
	}

	internal string RobAllWeaponsHook(string cmd)
	{
		string c = (cmd ?? "").Trim().ToLowerInvariant();
		if (c != "status" && c != "")
		{
			return "[ROBALLWEAPONS] unknown command (status).";
		}
		int pl = 0;
		try
		{
			pl = N.PlayerPed();
		}
		catch
		{
		}
		List<uint> onBody = new List<uint>();
		List<string> where = new List<string>();
		if (pl != 0)
		{
			string[] slots = RobAllWeaponsCore.Slots;
			foreach (string slot in slots)
			{
				try
				{
					uint w = N.WeaponInSlot(pl, N.Hash(slot));
					if (w != 0 && w != 2725352035u)
					{
						onBody.Add(w);
						where.Add(slot + "=0x" + w.ToString("X8"));
					}
				}
				catch
				{
				}
			}
			try
			{
				uint b = N.BestWeapon(pl);
				if (b != 0 && b != 2725352035u)
				{
					onBody.Add(b);
					where.Add("best=0x" + b.ToString("X8"));
				}
			}
			catch
			{
			}
			try
			{
				uint h = N.CurrentWeapon(pl);
				if (h != 0 && h != 2725352035u)
				{
					onBody.Add(h);
					where.Add("hand=0x" + h.ToString("X8"));
				}
			}
			catch
			{
			}
		}
		List<string> would = RobAllWeaponsCore.Merge(new string[0], onBody, (string n) => N.Hash(n), RobAllWeaponsCore.TakeKnives);
		string text = "[ROBALLWEAPONS] Hostage 0.6.127 RobTakesAllWeapons=" + RobAllWeaponsCore.Enabled + " RobTakesKnives=" + RobAllWeaponsCore.TakeKnives + " | on your body: [" + ((where.Count == 0) ? "nothing" : string.Join(", ", where)) + "] | a rob would take: [" + string.Join(", ", would) + "] (read-only)";
		Log.Info(text);
		return text;
	}

	private static void RaLog(string m)
	{
		try
		{
			Log.Info(m);
		}
		catch
		{
		}
	}

	internal void RobberArmWatch(int ped, int now)
	{
		_raPed = ped;
		_raSpawnAt = now;
		_raNext = now + RobberArmCore.CheckMs;
		_raTries = 0;
		RaLog("[ROBARM] watching test robber ped=" + ped + " for " + RobberArmCore.WatchMs + " ms (Enabled=" + RobberArmCore.Enabled + ")");
	}

	private void RobberArmTick(int now)
	{
		if (_raPed == 0 || now < _raNext)
		{
			return;
		}
		_raNext = now + RobberArmCore.CheckMs;
		int ped = _raPed;
		bool alive = false;
		bool has = false;
		bool hand = false;
		uint gun = N.Hash("WEAPON_REVOLVER_CATTLEMAN");
		try
		{
			alive = N.Exists(ped) && !N.IsDead(ped) && !N.DeadNpc(ped);
		}
		catch
		{
		}
		if (alive)
		{
			try
			{
				has = N.HasWeapon(ped, gun);
			}
			catch
			{
			}
			try
			{
				hand = N.CurrentWeapon(ped) == gun;
			}
			catch
			{
			}
		}
		RobberArmCore.Act a = RobberArmCore.Decide(RobberArmCore.Enabled, alive, has, hand, now - _raSpawnAt, _raTries);
		if (a == RobberArmCore.Act.Rearm)
		{
			_raTries++;
			try
			{
				if (!has)
				{
					N.GiveWeapon(ped, gun, 24);
				}
			}
			catch
			{
			}
			try
			{
				Function.Call(12535367907453402124uL, ped, gun, true, 0, false, false);
			}
			catch
			{
			}
			try
			{
				int pl = N.PlayerPed();
				if (pl != 0)
				{
					N.CombatPed(ped, pl);
				}
			}
			catch
			{
			}
			RaLog(RobberArmCore.Line(a, has, hand, _raTries) + " ped=" + ped + " - gave / equipped the Cattleman again, re-tasked at you");
		}
		else
		{
			RaLog(RobberArmCore.Line(a, has, hand, _raTries) + " ped=" + ped + ((a == RobberArmCore.Act.Done) ? " - armed, gun in hand" : ""));
			_raPed = 0;
		}
	}

	private void RobberArmInstallHook()
	{
		if (!_raHookInstalled)
		{
			_raHookInstalled = true;
			try
			{
				AppDomain.CurrentDomain.SetData("HostageMod.v1.RobberArmHook", new Func<string, string>(RobberArmHook));
			}
			catch
			{
			}
			RaLog("[ROBARM] Enabled=" + RobberArmCore.Enabled + " CheckMs=" + RobberArmCore.CheckMs + " WatchMs=" + RobberArmCore.WatchMs + " Tries=" + RobberArmCore.Tries + " (Enabled=false = 0.6.128)");
		}
	}

	internal string RobberArmHook(string cmd)
	{
		string r;
		if ((cmd ?? "").Trim().ToLowerInvariant() == "selftest")
		{
			bool ok = RobberArmCore.Decide(enabled: true, alive: true, hasGun: false, inHand: false, 1000, 0) == RobberArmCore.Act.Rearm && RobberArmCore.Decide(enabled: true, alive: true, hasGun: true, inHand: false, 1000, 0) == RobberArmCore.Act.Rearm && RobberArmCore.Decide(enabled: true, alive: true, hasGun: true, inHand: true, 1000, 0) == RobberArmCore.Act.Done && RobberArmCore.Decide(enabled: false, alive: true, hasGun: false, inHand: false, 1000, 0) == RobberArmCore.Act.Stop;
			r = "[ROBARM-TEST] " + (ok ? "PASS" : "FAIL") + " re-arm decisions (no gun / not in hand -> rearm, armed -> done, switch off -> stop)";
		}
		else
		{
			r = "[ROBARM] Hostage 0.6.129 Enabled=" + RobberArmCore.Enabled + " watching=" + ((_raPed != 0) ? ("ped " + _raPed + " tries " + _raTries) : "nobody") + " (read-only)";
		}
		RaLog(r);
		return r;
	}

	private void TestRobberKey(KeyEventArgs e)
	{
		_robCombo = Cfg.SpawnRobberCombo;
		int vk = (int)(_robCombo & Keys.KeyCode);
		vk = TestKeysCore.Sanitize(vk, 190);
		if (TestKeysCore.CanSpawn(TestKeysCore.Enabled, vk) && e.KeyData == _robCombo)
		{
			_robSpawnReq = true;
		}
	}

	private void TestRobberTick(int now)
	{
		try
		{
			RobberArmTick(now);
		}
		catch
		{
		}
		if (RobberLoadTick(now) || (!_robSpawnReq && _robModel == 0))
		{
			return;
		}
		try
		{
			if (!TestKeysCore.Enabled)
			{
				_robSpawnReq = false;
				_robModel = 0u;
				return;
			}
			int pl = N.PlayerPed();
			if (pl == 0 || !N.Exists(pl) || N.IsDead(pl))
			{
				_robSpawnReq = false;
				_robModel = 0u;
				return;
			}
			if (_robSpawnReq)
			{
				_robSpawnReq = false;
				string name = (string.IsNullOrWhiteSpace(TestKeysCore.Model) ? "G_M_M_UNIDUSTER_01" : TestKeysCore.Model.Trim());
				_robModel = N.Hash(name);
				if (_robModel == 0)
				{
					Log.Error("[TESTKEYS] bad robber model " + name);
					return;
				}
				N.RequestModel(_robModel);
				_robWaitUntil = now + 3000;
				Log.Info("[TESTKEYS] robber spawn requested model=" + name + " 0x" + _robModel.ToString("X8"));
			}
			if (_robModel == 0)
			{
				return;
			}
			if (!N.ModelLoaded(_robModel))
			{
				N.RequestModel(_robModel);
				if (now >= _robWaitUntil)
				{
					Log.Error("[TESTKEYS] robber model 0x" + _robModel.ToString("X8") + " did not load");
					_robModel = 0u;
				}
				return;
			}
			Vector3 p = N.Coords(pl);
			float hx = p.X;
			float hy = p.Y;
			TestKeysCore.Offset(p.X, p.Y, N.Heading(pl), TestKeysCore.DistM, out hx, out hy);
			float heading = (N.Heading(pl) + 180f) % 360f;
			int ped = N.CreatePed(_robModel, hx, hy, p.Z, heading);
			uint model = _robModel;
			_robModel = 0u;
			try
			{
				N.ReleaseModel(model);
			}
			catch
			{
			}
			if (ped == 0 || !N.Exists(ped) || N.IsDead(ped) || N.DeadNpc(ped))
			{
				Log.Error("[TESTKEYS] CreatePed returned no living man");
				return;
			}
			try
			{
				Function.Call(2898480469501981438uL, ped, true);
			}
			catch
			{
			}
			uint gun = N.Hash("WEAPON_REVOLVER_CATTLEMAN");
			try
			{
				N.GiveWeapon(ped, gun, 24);
			}
			catch
			{
			}
			try
			{
				N.CombatAttr(ped, 5, on: true);
			}
			catch
			{
			}
			try
			{
				N.CombatAttr(ped, 46, on: true);
			}
			catch
			{
			}
			uint rel = N.Hash("REL_GANG_ODRISCOLL");
			try
			{
				if (rel != 0)
				{
					N.SetRelGroup(ped, rel);
				}
			}
			catch
			{
			}
			try
			{
				uint you = N.RelGroup(pl);
				if (you != 0 && rel != 0)
				{
					N.SetRel(5, rel, you);
				}
			}
			catch
			{
			}
			try
			{
				N.CombatPed(ped, pl);
			}
			catch
			{
			}
			Log.Info("[TESTKEYS] spawned robber ped=" + ped + " at " + hx.ToString("0.0") + "," + hy.ToString("0.0") + " with a Cattleman - he will come at you");
		}
		catch (Exception ex)
		{
			Log.Error("[TESTKEYS] spawn: " + ex.Message);
			_robModel = 0u;
			_robSpawnReq = false;
		}
	}

	private unsafe bool RobberLoadTick(int now)
	{
		if (!TestKeysCore.LoadWait)
		{
			return false;
		}
		if (!_robSpawnReq && _rl8Model == 0)
		{
			return true;
		}
		try
		{
			if (!TestKeysCore.Enabled)
			{
				_robSpawnReq = false;
				_rl8Model = 0u;
				return true;
			}
			int pl = N.PlayerPed();
			if (pl == 0 || !N.Exists(pl) || N.IsDead(pl))
			{
				_robSpawnReq = false;
				_rl8Model = 0u;
				return true;
			}
			if (_robSpawnReq)
			{
				_robSpawnReq = false;
				if (_rl8Model != 0)
				{
					Log.Info("[TESTKEYS] robber already loading (" + _rl8Name + ") - one at a time");
					return true;
				}
				string name = (string.IsNullOrWhiteSpace(TestKeysCore.Model) ? "G_M_M_UNIDUSTER_01" : TestKeysCore.Model.Trim());
				if (!RobberAsk(name, now))
				{
					return true;
				}
			}
			bool loaded = false;
			try
			{
				loaded = N.ModelLoaded(_rl8Model);
			}
			catch
			{
			}
			if (loaded)
			{
				_rl8Settled++;
			}
			else
			{
				_rl8Settled = 0;
				try
				{
					N.RequestModel(_rl8Model);
				}
				catch
				{
				}
			}
			switch (TestKeysCore.Step(loaded, _rl8Settled, now, _rl8Deadline))
			{
			case 0:
				return true;
			case 2:
				Log.Error("[TESTKEYS] robber model " + _rl8Name + " 0x" + _rl8Model.ToString("X8") + " did not load in " + TestKeysCore.LoadTimeoutMs + " ms");
				RobberNext(now);
				return true;
			default:
			{
				Vector3 p = N.Coords(pl);
				TestKeysCore.Offset(p.X, p.Y, N.Heading(pl), TestKeysCore.DistM, out var hx, out var hy);
				float hz = p.Z;
				float gz = 0f;
				try
				{
					if (MISC.GET_GROUND_Z_FOR_3D_COORD(hx, hy, p.Z + 3f, &gz, p4: false) && Math.Abs(gz - p.Z) < 15f)
					{
						hz = gz + 0.1f;
					}
				}
				catch
				{
				}
				float heading = (N.Heading(pl) + 180f) % 360f;
				int ped = 0;
				try
				{
					ped = PED.CREATE_PED(_rl8Model, hx, hy, hz, heading, isNetwork: false, bScriptHostPed: false, p7: false, p8: false);
				}
				catch (Exception ex2)
				{
					Log.Error("[TESTKEYS] CREATE_PED threw " + ex2.Message);
				}
				_rl8Tries++;
				bool exists = ped != 0 && N.Exists(ped);
				bool dead = exists && (N.IsDead(ped) || N.DeadNpc(ped));
				Log.Info("[TESTKEYS] CREATE_PED try " + _rl8Tries + " model=" + _rl8Name + " loaded after " + (now - _rl8AskedAt) + " ms at " + hx.ToString("0.0") + "," + hy.ToString("0.0") + "," + hz.ToString("0.0") + " -> ped=" + ped + " exists=" + exists + " dead=" + dead);
				if (!exists || dead)
				{
					if (_rl8Tries < TestKeysCore.CreateTries)
					{
						return true;
					}
					Log.Error("[TESTKEYS] CreatePed returned no living man after " + _rl8Tries + " tries (model " + _rl8Name + ")");
					RobberNext(now);
					return true;
				}
				uint model = _rl8Model;
				string nm = _rl8Name;
				_rl8Model = 0u;
				_rl8Name = null;
				try
				{
					N.ReleaseModel(model);
				}
				catch
				{
				}
				try
				{
					PED._SET_RANDOM_OUTFIT_VARIATION(ped, p1: true);
				}
				catch
				{
				}
				uint gun = N.Hash("WEAPON_REVOLVER_CATTLEMAN");
				try
				{
					N.GiveWeapon(ped, gun, 24);
				}
				catch
				{
				}
				try
				{
					N.CombatAttr(ped, 5, on: true);
				}
				catch
				{
				}
				try
				{
					N.CombatAttr(ped, 46, on: true);
				}
				catch
				{
				}
				uint rel = N.Hash("REL_GANG_ODRISCOLL");
				try
				{
					if (rel != 0)
					{
						N.SetRelGroup(ped, rel);
					}
				}
				catch
				{
				}
				try
				{
					uint you = N.RelGroup(pl);
					if (you != 0 && rel != 0)
					{
						N.SetRel(5, rel, you);
					}
				}
				catch
				{
				}
				try
				{
					N.CombatPed(ped, pl);
				}
				catch
				{
				}
				Log.Info("[TESTKEYS] spawned robber ped=" + ped + " (" + nm + ") at " + hx.ToString("0.0") + "," + hy.ToString("0.0") + " with a Cattleman - he will come at you");
				Hint("Test robber coming.");
				try
				{
					RobberArmWatch(ped, now);
				}
				catch
				{
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[TESTKEYS] spawn: " + ex.Message);
			_rl8Model = 0u;
			_robSpawnReq = false;
		}
		return true;
	}

	private bool RobberAsk(string name, int now)
	{
		uint i = N.Hash(name);
		bool inImage = false;
		bool isPed = false;
		try
		{
			inImage = STREAMING.IS_MODEL_IN_CDIMAGE(i);
			isPed = STREAMING.IS_MODEL_A_PED(i);
		}
		catch
		{
			inImage = (isPed = true);
		}
		if (i == 0 || !inImage || !isPed)
		{
			Log.Error("[TESTKEYS] robber model " + name + " 0x" + i.ToString("X8") + " not usable (in game files=" + inImage + ", ped=" + isPed + ")");
			string nx = TestKeysCore.NextModel(name);
			if (nx == null)
			{
				Hint("Test robber could not spawn (see Hostage.log).");
				return false;
			}
			return RobberAsk(nx, now);
		}
		_rl8Name = name;
		_rl8Model = i;
		_rl8Settled = 0;
		_rl8Tries = 0;
		_rl8AskedAt = now;
		_rl8Deadline = now + TestKeysCore.LoadTimeoutMs;
		try
		{
			N.RequestModel(i);
		}
		catch
		{
		}
		Log.Info("[TESTKEYS] robber spawn requested model=" + name + " 0x" + i.ToString("X8") + " - waiting for it to load (0.6.68)");
		return true;
	}

	private void RobberNext(int now)
	{
		uint old = _rl8Model;
		string nx = TestKeysCore.NextModel(_rl8Name);
		try
		{
			if (old != 0)
			{
				N.ReleaseModel(old);
			}
		}
		catch
		{
		}
		_rl8Model = 0u;
		if (nx == null || !RobberAsk(nx, now))
		{
			_rl8Model = 0u;
			_rl8Name = null;
			Hint("Test robber could not spawn (see Hostage.log).");
		}
		else
		{
			Log.Info("[TESTKEYS] trying fallback model " + nx);
		}
	}

	private static void RcLog(string m)
	{
		try
		{
			Log.Info("[ROBCARRY] " + m);
		}
		catch
		{
		}
	}

	private static int RcInv(int pl)
	{
		int inv = 1;
		try
		{
			int v = Function.Call<int>(1428261904970051171uL, new InputArgument[1] { pl });
			if (v > 0)
			{
				inv = v;
			}
		}
		catch
		{
		}
		return inv;
	}

	private static bool MikeHasGun(int pl, uint h)
	{
		try
		{
			return Function.Call<bool>(10226742572059207868uL, new InputArgument[4] { pl, h, 0, true });
		}
		catch
		{
			return false;
		}
	}

	private string RobCarryTake(int pl, int leader, out int cashTaken)
	{
		cashTaken = 0;
		List<string> took = new List<string>();
		RobCarryCore.Carry c = new RobCarryCore.Carry
		{
			Ped = leader,
			Leader = true,
			At = Environment.TickCount
		};
		try
		{
			c.Model = N.Model(leader);
		}
		catch
		{
		}
		try
		{
			int cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
			if (cash > 0 && Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { cash }))
			{
				cashTaken = cash;
				c.CashCents = cash;
			}
		}
		catch
		{
		}
		if (Cfg.RobTakeValuables)
		{
			IntPtr charGuid;
			bool canGiveBack = RcSatchelGuid(pl, out charGuid);
			int inv = RcInv(pl);
			uint reason = N.Hash("REMOVE_REASON_DEFAULT");
			int items = 0;
			string[] array = (Cfg.RobValuables ?? "").Split(',');
			for (int j = 0; j < array.Length; j++)
			{
				string name = array[j].Trim();
				if (name.Length == 0)
				{
					continue;
				}
				try
				{
					uint h2 = N.Hash(name);
					int cnt = Function.Call<int>(16683567631077702622uL, new InputArgument[3] { inv, h2, false });
					if (cnt > 0)
					{
						if (!canGiveBack)
						{
							RcLog("valuable " + name + " x" + cnt + " left on you - satchel GUID unavailable, could not carry it back");
						}
						else if (Function.Call<bool>(12976432436848844238uL, new InputArgument[4] { inv, h2, cnt, reason }))
						{
							items += cnt;
							c.Items[name] = cnt;
						}
					}
				}
				catch
				{
				}
			}
			if (items > 0)
			{
				took.Add(items + " valuables");
			}
		}
		List<string> guns = new List<string>();
		if (RobCarryCore.TakeGuns)
		{
			string[] array = RobCarryCore.Guns;
			foreach (string g2 in array)
			{
				try
				{
					uint h = N.Hash(g2);
					int copies;
					for (copies = 0; copies < 3; copies++)
					{
						if (!MikeHasGun(pl, h))
						{
							break;
						}
						Function.Call(5231435679784720824uL, pl, h, true, N.Hash("REMOVE_REASON_DEFAULT"));
					}
					if (copies > 0)
					{
						guns.Add(g2);
					}
				}
				catch (Exception ex2)
				{
					RcLog("take " + g2 + " failed: " + ex2.Message);
				}
			}
			if (guns.Count > 0)
			{
				took.Add(guns.Count + " guns");
			}
		}
		if (RobAllWeaponsCore.Enabled && RobCarryCore.Enabled)
		{
			try
			{
				guns = RcTakeWeaponsOnBody(pl, guns, took);
			}
			catch (Exception ex)
			{
				RcLog("0.6.127 body weapon scan failed: " + ex.Message);
			}
		}
		RobCarryCore.Carry prev = _rc.FirstOrDefault((RobCarryCore.Carry x) => x.Ped == leader);
		if (prev != null)
		{
			c.CashCents += prev.CashCents;
			foreach (KeyValuePair<string, int> kv2 in prev.Items)
			{
				c.Items[kv2.Key] = (c.Items.TryGetValue(kv2.Key, out var i) ? i : 0) + kv2.Value;
			}
			foreach (string g in prev.GunsGiven)
			{
				if (!c.GunsGiven.Contains(g))
				{
					c.GunsGiven.Add(g);
				}
			}
			if (c.Model == 0)
			{
				c.Model = prev.Model;
			}
			RcLog("robber ped " + leader + " already carried " + prev.Pretty() + " - kept, added to this take");
		}
		_rc.RemoveAll((RobCarryCore.Carry x) => x.Ped == leader);
		_rc.Add(c);
		RcLog("TAKE by robber ped " + leader + ": $" + RobCarryCore.Dollars(cashTaken) + ", valuables [" + string.Join(", ", c.Items.Select((KeyValuePair<string, int> kv) => kv.Key + " x" + kv.Value)) + "], guns [" + string.Join(", ", guns) + "]");
		if (guns.Count > 0)
		{
			RcGiveGuns(leader, guns);
		}
		if (_rc.RemoveAll((RobCarryCore.Carry x) => x.Empty) > 0 && cashTaken == 0 && took.Count == 0)
		{
			RcLog("nothing taken - nothing to carry");
		}
		return string.Join(", ", took);
	}

	private void RcAddCash(int leader, int cents, string what)
	{
		if (leader == 0 || cents <= 0)
		{
			return;
		}
		RobCarryCore.Carry c = _rc.FirstOrDefault((RobCarryCore.Carry x) => x.Ped == leader);
		if (c == null)
		{
			c = new RobCarryCore.Carry
			{
				Ped = leader,
				Leader = true,
				At = Environment.TickCount
			};
			try
			{
				c.Model = N.Model(leader);
			}
			catch
			{
			}
			_rc.Add(c);
		}
		c.CashCents += cents;
		RcLog("TAKE by robber ped " + leader + ": $" + RobCarryCore.Dollars(cents) + " (" + what + "), he now carries " + c.Pretty());
	}

	private List<string> RcTakeWeaponsOnBody(int pl, List<string> guns, List<string> took)
	{
		List<uint> onBody = new List<uint>();
		List<string> where = new List<string>();
		string[] slots = RobAllWeaponsCore.Slots;
		foreach (string slot in slots)
		{
			try
			{
				uint w2 = N.WeaponInSlot(pl, N.Hash(slot));
				if (w2 != 0 && w2 != 2725352035u)
				{
					onBody.Add(w2);
					where.Add(slot + "=0x" + w2.ToString("X8"));
				}
			}
			catch
			{
			}
		}
		try
		{
			uint b = N.BestWeapon(pl);
			if (b != 0 && b != 2725352035u)
			{
				onBody.Add(b);
				where.Add("best=0x" + b.ToString("X8"));
			}
		}
		catch
		{
		}
		try
		{
			uint c = N.CurrentWeapon(pl);
			if (c != 0 && c != 2725352035u)
			{
				onBody.Add(c);
				where.Add("hand=0x" + c.ToString("X8"));
			}
		}
		catch
		{
		}
		Func<string, uint> hashOf = (string n) => N.Hash(n);
		List<string> unknown = new List<string>();
		foreach (uint w in onBody)
		{
			if (RobAllWeaponsCore.NameOf(w, hashOf, knives: true) == null)
			{
				unknown.Add("0x" + w.ToString("X8"));
			}
		}
		List<string> merged = RobAllWeaponsCore.Merge(guns, onBody, hashOf, RobAllWeaponsCore.TakeKnives);
		List<string> added = new List<string>();
		foreach (string g2 in merged)
		{
			if (!guns.Contains(g2))
			{
				added.Add(g2);
			}
		}
		foreach (string g in added)
		{
			try
			{
				uint h = N.Hash(g);
				Function.Call(5231435679784720824uL, pl, h, true, N.Hash("REMOVE_REASON_DEFAULT"));
				RcLog("0.6.127 TAKE " + g + " from your body (missed by the 0.6.56 check)");
			}
			catch (Exception ex)
			{
				RcLog("0.6.127 take " + g + " failed: " + ex.Message);
				merged.Remove(g);
			}
		}
		RcLog("0.6.127 body scan: [" + ((where.Count == 0) ? "nothing" : string.Join(", ", where)) + "] -> extra weapons taken [" + string.Join(", ", added) + "]" + ((unknown.Count > 0) ? (" (not a gun/bow" + (RobAllWeaponsCore.TakeKnives ? "" : ", knives off") + ": " + string.Join(", ", unknown) + ")") : "") + " knives=" + (RobAllWeaponsCore.TakeKnives ? "taken" : "kept"));
		if (added.Count > 0)
		{
			took.RemoveAll((string t) => t == guns.Count + " guns");
			took.Add(merged.Count + ((merged.Count == 1) ? " weapon" : " weapons"));
		}
		return merged;
	}

	private void RcGiveGuns(int leader, List<string> guns)
	{
		List<int> men = (from m in _srMen
			where m.Ped != leader && N.Exists(m.Ped) && !N.IsDead(m.Ped)
			select m.Ped).ToList();
		foreach (KeyValuePair<int, List<string>> kv in RobCarryCore.Spread(guns, leader, men, RobCarryCore.MaxGunsPerMan))
		{
			int ped = kv.Key;
			RobCarryCore.Carry c = _rc.FirstOrDefault((RobCarryCore.Carry x) => x.Ped == ped);
			if (c == null)
			{
				c = new RobCarryCore.Carry
				{
					Ped = ped,
					At = Environment.TickCount
				};
				try
				{
					c.Model = N.Model(ped);
				}
				catch
				{
				}
				_rc.Add(c);
			}
			uint best = 0u;
			RobCarryCore.Kind bestKind = RobCarryCore.Kind.None;
			foreach (string g in kv.Value)
			{
				try
				{
					uint h = N.Hash(g);
					N.GiveWeapon(ped, h, Math.Max(1, RobCarryCore.GunAmmo));
					c.GunsGiven.Add(g);
					RobCarryCore.Kind i = RobCarryCore.KindOf(g);
					if (best == 0 || (i == RobCarryCore.Kind.Long && bestKind != RobCarryCore.Kind.Long))
					{
						best = h;
						bestKind = i;
					}
					RcLog("GIVE " + g + " (ammo " + RobCarryCore.GunAmmo + ") to " + (c.Leader ? "robber" : "his man") + " ped " + ped);
				}
				catch (Exception ex)
				{
					RcLog("give " + g + " to ped " + ped + " failed: " + ex.Message);
				}
			}
			try
			{
				Function.Call(5146179700877021608uL, ped, true);
			}
			catch
			{
			}
			if (best != 0)
			{
				try
				{
					Function.Call(12535367907453402124uL, ped, best, true, 0, false, false);
				}
				catch
				{
				}
			}
		}
	}

	private unsafe static bool RcSatchelGuid(int pl, out IntPtr charGuid)
	{
		charGuid = IntPtr.Zero;
		IntPtr zero = Marshal.AllocHGlobal(104);
		IntPtr outG = Marshal.AllocHGlobal(104);
		try
		{
			for (int i = 0; i < 13; i++)
			{
				*(long*)((byte*)(void*)zero + (nint)i * (nint)8) = 0L;
				*(long*)((byte*)(void*)outG + (nint)i * (nint)8) = 0L;
			}
			return Function.Call<bool>(9830792004758178441uL, new InputArgument[5]
			{
				1,
				new InputArgument((ulong)zero.ToInt64()),
				N.Hash("CHARACTER"),
				N.Hash("SLOTID_NONE"),
				new InputArgument((ulong)outG.ToInt64())
			});
		}
		catch
		{
			return false;
		}
		finally
		{
			Marshal.FreeHGlobal(zero);
			Marshal.FreeHGlobal(outG);
		}
	}

	private unsafe static bool RcAddItem(int pl, string name, int qty)
	{
		int inv = RcInv(pl);
		uint h = N.Hash(name);
		int before = 0;
		try
		{
			before = Function.Call<int>(16683567631077702622uL, new InputArgument[3] { inv, h, false });
		}
		catch
		{
		}
		IntPtr zero = Marshal.AllocHGlobal(104);
		IntPtr chr = Marshal.AllocHGlobal(104);
		IntPtr item = Marshal.AllocHGlobal(104);
		try
		{
			for (int i = 0; i < 13; i++)
			{
				*(long*)((byte*)(void*)zero + (nint)i * (nint)8) = 0L;
				*(long*)((byte*)(void*)chr + (nint)i * (nint)8) = 0L;
				*(long*)((byte*)(void*)item + (nint)i * (nint)8) = 0L;
			}
			uint satchel = N.Hash("SLOTID_SATCHEL");
			if (!Function.Call<bool>(9830792004758178441uL, new InputArgument[5]
			{
				1,
				new InputArgument((ulong)zero.ToInt64()),
				N.Hash("CHARACTER"),
				N.Hash("SLOTID_NONE"),
				new InputArgument((ulong)chr.ToInt64())
			}))
			{
				return false;
			}
			Function.Call<bool>(9830792004758178441uL, new InputArgument[5]
			{
				1,
				new InputArgument((ulong)chr.ToInt64()),
				h,
				satchel,
				new InputArgument((ulong)item.ToInt64())
			});
			Function.Call<bool>(14653888525029249677uL, new InputArgument[7]
			{
				1,
				new InputArgument((ulong)item.ToInt64()),
				new InputArgument((ulong)chr.ToInt64()),
				h,
				satchel,
				qty,
				N.Hash("ADD_REASON_DEFAULT")
			});
		}
		catch
		{
		}
		finally
		{
			Marshal.FreeHGlobal(zero);
			Marshal.FreeHGlobal(chr);
			Marshal.FreeHGlobal(item);
		}
		int after = before;
		try
		{
			after = Function.Call<int>(16683567631077702622uL, new InputArgument[3] { inv, h, false });
		}
		catch
		{
		}
		return after >= before + qty;
	}

	private void RobCarryTick(int now)
	{
		if (_rc.Count == 0 || now < _rcNextTick)
		{
			return;
		}
		_rcNextTick = now + 250;
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		Vector3 me = N.Coords(pl);
		for (int i = _rc.Count - 1; i >= 0; i--)
		{
			RobCarryCore.Carry c = _rc[i];
			bool exists = false;
			bool dead = false;
			bool fully = false;
			uint model = 0u;
			int looter = 0;
			float dist = 999f;
			try
			{
				exists = N.Exists(c.Ped);
			}
			catch
			{
			}
			if (exists)
			{
				try
				{
					dead = N.IsDead(c.Ped);
				}
				catch
				{
				}
				try
				{
					model = N.Model(c.Ped);
				}
				catch
				{
				}
				try
				{
					dist = (N.Coords(c.Ped) - me).Length();
				}
				catch
				{
				}
				if (dead)
				{
					try
					{
						looter = Function.Call<int>(17234605998734855944uL, new InputArgument[1] { c.Ped });
					}
					catch
					{
					}
					try
					{
						fully = Function.Call<bool>(10224330696565479254uL, new InputArgument[1] { c.Ped });
					}
					catch
					{
					}
				}
			}
			bool wasLoot = c.LootSeen;
			bool deadSeen = c.DeadSeen;
			string why;
			RobCarryCore.Verdict v = RobCarryCore.Judge(c, now, exists, model, dead, looter, pl, fully, dist, out why);
			if (!deadSeen && c.DeadSeen)
			{
				RcLog((c.Leader ? "robber" : "his man") + " ped " + c.Ped + " is down - carrying " + c.Pretty() + "; loot his body to get it back");
			}
			if (!wasLoot && c.LootSeen)
			{
				RcLog("you are looting ped " + c.Ped);
			}
			if (v != 0)
			{
				_rc.RemoveAt(i);
				if (v == RobCarryCore.Verdict.Lost)
				{
					RcLog("LOST " + c.Pretty() + " carried by ped " + c.Ped + " - " + why);
				}
				else
				{
					RcReturn(pl, c, why);
				}
			}
		}
	}

	private void RcReturn(int pl, RobCarryCore.Carry c, string why)
	{
		List<string> back = new List<string>();
		int fallback = 0;
		if (c.CashCents > 0)
		{
			bool ok = false;
			try
			{
				ok = Function.Call<bool>(13561502708646966817uL, new InputArgument[2]
				{
					c.CashCents,
					N.Hash("ADD_REASON_DEFAULT")
				});
			}
			catch
			{
			}
			RcLog("RETURN cash $" + RobCarryCore.Dollars(c.CashCents) + (ok ? "" : " (cash increment said false)") + " from ped " + c.Ped);
			back.Add("$" + RobCarryCore.Dollars(c.CashCents));
		}
		int vcount = 0;
		foreach (KeyValuePair<string, int> kv in c.Items)
		{
			if (RcAddItem(pl, kv.Key, kv.Value))
			{
				vcount += kv.Value;
				RcLog("RETURN valuable " + kv.Key + " x" + kv.Value + " to your satchel");
			}
			else
			{
				int cents = RobCarryCore.FallbackValueCents(kv.Key) * kv.Value;
				fallback += cents;
				RcLog("RETURN valuable " + kv.Key + " x" + kv.Value + " could not go back in the satchel - paid approx. value $" + RobCarryCore.Dollars(cents) + " instead");
			}
		}
		if (fallback > 0)
		{
			try
			{
				Function.Call<bool>(13561502708646966817uL, new InputArgument[2]
				{
					fallback,
					N.Hash("ADD_REASON_DEFAULT")
				});
			}
			catch
			{
			}
			back.Add("$" + RobCarryCore.Dollars(fallback) + " for valuables");
		}
		if (vcount > 0)
		{
			back.Add(vcount + " valuables");
		}
		List<string> guns = RobCarryCore.GunsToReturn(c.GunsGiven, (string g) => MikeHasGun(pl, N.Hash(g)));
		foreach (string g3 in c.GunsGiven.Where((string g) => !guns.Contains(g)))
		{
			RcLog("gun " + g3 + " already back on you (picked up) - not doubled");
		}
		foreach (string g2 in guns)
		{
			try
			{
				Function.Call(6790264665805897092uL, pl, N.Hash(g2), 0, false, false, 0, false, 0.5f, 1f, N.Hash("ADD_REASON_DEFAULT"), false, 0f, false);
				RcLog("RETURN gun " + g2 + " from ped " + c.Ped);
			}
			catch (Exception ex)
			{
				RcLog("return gun " + g2 + " failed: " + ex.Message);
			}
		}
		if (guns.Count > 0)
		{
			back.Add((guns.Count == 1) ? ("your " + PrettyGun(guns[0])) : (guns.Count + " of your guns"));
		}
		RcLog("RETURNED to you from ped " + c.Ped + " (" + why + "): " + ((back.Count == 0) ? "nothing left to give" : string.Join(", ", back)));
		if (back.Count > 0)
		{
			Hint("You got your stuff back: " + string.Join(", ", back) + ".");
		}
	}

	private static string PrettyGun(string g)
	{
		return (g.StartsWith("WEAPON_") ? g.Substring(7) : g).Replace('_', ' ').ToLowerInvariant();
	}

	private static void ReLog(string m)
	{
		try
		{
			Log.Info("[ROBENDING] " + m);
		}
		catch
		{
		}
	}

	private void RobEndingInstallHook()
	{
		if (!_reHookInstalled)
		{
			_reHookInstalled = true;
			try
			{
				AppDomain.CurrentDomain.SetData("HostageMod.v1.RobEndingHook", new Func<string, string>(RobEndingHook));
			}
			catch
			{
			}
			ReLog("Enabled=" + RobEndingCore.Enabled + " Ending=" + RobEndingCore.Ending + " LeaveM=" + RobEndingCore.LeaveM + " MaxMs=" + RobEndingCore.MaxMs + " (Enabled=false = 0.6.127: they walk off straight after the rob)");
		}
	}

	internal string RobEndingHook(string cmd)
	{
		string text = "[ROBENDING] Hostage 0.6.128 Enabled=" + RobEndingCore.Enabled + " Ending=" + RobEndingCore.Ending + " LeaveM=" + RobEndingCore.LeaveM + " MaxMs=" + RobEndingCore.MaxMs + " | now: " + (_reActive ? (_reEnd.ToString() + " running for " + (Environment.TickCount - _reStart) + " ms") : "no ending running") + " (read-only)";
		ReLog(text);
		return text;
	}

	private void RobEndingStart(int now, int pl, string why)
	{
		try
		{
			RobEndingInstallHook();
		}
		catch
		{
		}
		_reActive = false;
		RobEndingCore.End e = (_reEnd = RobEndingCore.Choose(RobEndingCore.Enabled, RobEndingCore.Ending, why, _reRng.Next(100)));
		if (e == RobEndingCore.End.WalkOff)
		{
			return;
		}
		List<int> men = ReLiveMen();
		if (men.Count == 0)
		{
			ReLog("no living robber left - walk off");
			return;
		}
		_reStart = now;
		_reNextTask = 0;
		switch (e)
		{
		case RobEndingCore.End.Cover:
			_reActive = true;
			_srUntil = Math.Max(_srUntil, now + RobEndingCore.MaxMs + 2000);
			ReLog("COVER start (" + why + "): " + men.Count + " robber(s) keep you covered, backing off, until you are " + RobEndingCore.LeaveM + " m away or " + RobEndingCore.MaxMs / 1000 + " s");
			RobEndingCoverTasks(now, pl, force: true);
			break;
		case RobEndingCore.End.KnockDown:
			foreach (int i in men)
			{
				try
				{
					N.KeepTask(i, on: false);
					N.ClearTasks(i);
					Function.Call(11192495582369525587uL, i, pl, 3000, false, 0);
				}
				catch
				{
				}
			}
			try
			{
				Function.Call(2048242048576781881uL, men[0], pl, 0u, 0f, 1f, false, 0);
			}
			catch
			{
			}
			try
			{
				N.Ragdoll(pl, RobEndingCore.KnockDownMs, RobEndingCore.KnockDownMs);
			}
			catch
			{
			}
			ReLog("KNOCKDOWN (" + why + "): robber ped " + men[0] + " hits you, you go down ~" + RobEndingCore.KnockDownMs / 1000 + " s; they walk off");
			RobEndingWalkOff(men);
			break;
		case RobEndingCore.End.Hogtie:
			_reActive = true;
			_reUntil = now + RobEndingCore.HogtieMs;
			_srUntil = Math.Max(_srUntil, _reUntil + 2000);
			try
			{
				HuvKneel(pl, first: true);
			}
			catch
			{
			}
			ReLog("HOGTIE (" + why + "): you are tied on your knees for " + RobEndingCore.HogtieMs / 1000 + " s (HoldUpVar kneel-and-tie; vanilla hogtie on the player is unproven); they walk off");
			RobEndingWalkOff(men);
			break;
		}
	}

	private List<int> ReLiveMen()
	{
		List<int> r = new List<int>();
		foreach (SrMan i in _srMen)
		{
			if (i.Ped != 0 && N.Exists(i.Ped) && !N.IsDead(i.Ped))
			{
				r.Add(i.Ped);
			}
		}
		return r;
	}

	private void RobEndingWalkOff(List<int> men)
	{
		foreach (int i in men)
		{
			try
			{
				N.KeepTask(i, on: false);
				N.ClearTasks(i);
				N.BlockEvents(i, on: true);
				Function.Call(13518926983824632347uL, i, 10f, 10);
			}
			catch
			{
			}
		}
	}

	private void RobEndingCoverTasks(int now, int pl, bool force)
	{
		if (!force && now < _reNextTask)
		{
			return;
		}
		_reNextTask = now + 1500;
		Vector3 me;
		try
		{
			me = N.Coords(pl);
		}
		catch
		{
			return;
		}
		foreach (int i in ReLiveMen())
		{
			try
			{
				Vector3 rp = N.Coords(i);
				float num = (rp - me).Length();
				N.KeepTask(i, on: false);
				if (num < RobEndingCore.LeaveM - RobEndingCore.BackOffM - 2f)
				{
					RobEndingCore.BackOffPoint(me.X, me.Y, rp.X, rp.Y, RobEndingCore.BackOffM, out var x, out var y);
					Function.Call(12871679457162276423uL, i, x, y, rp.Z, pl, 1f, 0, 1f, 4f, 1, 0, 0, 3337513804u, 0, 0);
				}
				else
				{
					Function.Call(11192495582369525587uL, i, pl, -1, false, 0);
				}
				N.KeepTask(i, on: true);
			}
			catch (Exception ex)
			{
				ReLog("cover task failed ped " + i + ": " + ex.Message);
			}
		}
	}

	private void RobEndingTick(int now, int pl)
	{
		if (!_reActive)
		{
			return;
		}
		if (_reEnd == RobEndingCore.End.Hogtie)
		{
			try
			{
				HuvKneel(pl, first: false);
			}
			catch
			{
			}
			if (now >= _reUntil)
			{
				_reActive = false;
				try
				{
					HuvStopKneel(pl);
				}
				catch
				{
				}
				ReLog("HOGTIE over - rope worked loose");
			}
			return;
		}
		if (_reEnd != RobEndingCore.End.Cover)
		{
			_reActive = false;
			return;
		}
		float dist = 999f;
		Vector3 me;
		try
		{
			me = N.Coords(pl);
		}
		catch
		{
			return;
		}
		List<int> men = ReLiveMen();
		foreach (int i in men)
		{
			try
			{
				dist = Math.Min(dist, (N.Coords(i) - me).Length());
			}
			catch
			{
			}
		}
		RobEndingCore.CoverStep step = ((men.Count == 0) ? RobEndingCore.CoverStep.EndTime : RobEndingCore.Judge(now, _reStart, dist, RobEndingCore.LeaveM, RobEndingCore.MaxMs));
		if (step == RobEndingCore.CoverStep.Keep)
		{
			RobEndingCoverTasks(now, pl, force: false);
			return;
		}
		_reActive = false;
		RobEndingWalkOff(men);
		ReLog("COVER end: " + ((men.Count == 0) ? "no living robber left" : ((step == RobEndingCore.CoverStep.EndLeft) ? ("you moved away (" + dist.ToString("0") + " m)") : ("time (" + RobEndingCore.MaxMs / 1000 + " s)"))) + " - they walk off");
	}

	private bool RobEndingHoldStall()
	{
		return _reActive;
	}

	private void RunawayFleeGuard(Hostage h, int now)
	{
		if (!RunawayGuard.Enabled || h == null || h.Finished || (h.State != HostageState.Bound && h.State != HostageState.Surrendered && h.State != HostageState.Hogtied))
		{
			return;
		}
		try
		{
			if (!N.Exists(h.Ped) || N.IsDead(h.Ped) || N.CarryHandsOff(h.Ped, N.PlayerPed()) || !RunawayGuard.FleeGuardDue(now, h.FleeGuardAt))
			{
				return;
			}
			h.FleeGuardAt = now;
			N.FleeAttributesOff(h.Ped);
			N.CombatAttr(h.Ped, 17, on: false);
			N.CombatAttr(h.Ped, 78, on: true);
			if (N.IsFleeing(h.Ped))
			{
				Log.Info(h.Label + ": 0.6.55 runaway: vanilla flee task seen on a held captive - flee cleared, lock back on");
				if (h.ShoveUntil != 0)
				{
					h.ShoveUntil = now;
				}
				else if (h.State == HostageState.Bound && !h.Grabbed && h.FallState == 0 && h.GettingUpUntil == 0 && !LieDownCore.RestoreLieDownNotStop(LieDownCore.Enabled, h.Order == HostageOrder.LieDown))
				{
					ApplyOrder(h, HostageOrder.Stop, silent: true);
				}
			}
		}
		catch
		{
		}
	}

	private bool RunawayShoveKeep(Hostage h, int now)
	{
		if (!RunawayGuard.Enabled)
		{
			return true;
		}
		try
		{
			if (h.ShoveStartAt == 0 || now - h.ShoveStartAt < 0 || h.ShoveUntil - h.ShoveStartAt > 10000)
			{
				h.ShoveStartAt = now;
				h.ShoveFrom = N.Coords(h.Ped);
			}
			float drift = (N.Coords(h.Ped) - h.ShoveFrom).Length();
			if (RunawayGuard.ShoveTick(now - h.ShoveStartAt, N.IsFleeing(h.Ped), drift, N.Speed(h.Ped), N.IsRagdoll(h.Ped)) == RunawayGuard.Shove.Relock)
			{
				Log.Info(h.Label + ": 0.6.55 runaway: shove window closed early after " + (now - h.ShoveStartAt) + " ms (drift " + drift.ToString("0.0") + " m) - lock back on");
				h.ShoveStartAt = 0;
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vKey);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

	private void SurrenderTick(int now)
	{
		if (!Cfg.SurrenderEnabled)
		{
			return;
		}
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		CeasefireTick(now, pl);
		if (N.IsDead(pl))
		{
			if (_srSoloHands)
			{
				StopSoloHands(pl, "died");
			}
			if (_srState != 0)
			{
				Log.Info("surrender: you died - cleaned up");
				SurrenderCleanup();
			}
			ShowSrPrompt(on: false);
			return;
		}
		if (now >= _srNextScan || now < _srNextScan - 5000)
		{
			_srNextScan = now + ((_srState != 0 || _srFoes.Count > 0) ? 300 : 1000);
			_srPlayerDownScan = PlayerIsDown(pl, now);
			ScanFoes(pl);
		}
		if (_srState != 0)
		{
			if (_srWatchAt == 0)
			{
				_srWatchAt = now;
			}
			int age = now - _srWatchAt;
			if (age < -5000 || (_srState == SrState.NoMercy && (now >= _srUntil || now < _srUntil - 120000 || age > Cfg.SurrenderNoMercyMs + 1000)))
			{
				Log.Info("surrender: watchdog cleared " + _srState.ToString() + " after " + age + " ms");
				SurrenderCleanup();
				_srState = SrState.Idle;
				_srWatchAt = 0;
			}
			else if ((_srState == SrState.Surrendered || _srState == SrState.Acting) && (age < -5000 || age > Cfg.SurrenderMaxActiveMs))
			{
				Log.Info("surrender: watchdog (active " + age + " ms > " + Cfg.SurrenderMaxActiveMs + ") - back to idle, you can give up again");
				SurrenderCleanup();
				_srState = SrState.Idle;
				_srWatchAt = 0;
			}
		}
		if (_srState != 0 && _srState != SrState.NoMercy && !_srVanillaArrest)
		{
			string sig = _srState.ToString() + "/" + _srStep + "/" + _srOutcome;
			if (!_srStallSig.TryGetValue(sig, out var since) || _srStallSig.Count > 1)
			{
				_srStallSig.Clear();
				_srStallSig[sig] = now;
				since = now;
			}
			if ((now - since > Cfg.SurrenderStallMs || now < since - 5000) && !RobEndingHoldStall())
			{
				Log.Info("surrender: STALLED in " + sig + " for " + (now - since) + " ms - ending it");
				_srStallSig.Clear();
				if (_srState == SrState.Grace)
				{
					Finish(now, unblock: true);
				}
				else
				{
					Release(now, pl, "stalled");
				}
				if (_srState == SrState.Grace)
				{
					Finish(now, unblock: true);
				}
				GiveControlBack(pl, "stall failsafe");
			}
		}
		else
		{
			_srStallSig.Clear();
		}
		if (_srPrompt != 0 && !N.PromptValid(_srPrompt))
		{
			Log.Info("surrender: prompt handle went invalid, will recreate");
			_srPrompt = 0;
			_srPromptShown = false;
		}
		switch (_srState)
		{
		case SrState.Idle:
			IdleTick(now, pl);
			break;
		case SrState.NoMercy:
			ShowSrPrompt(on: false);
			if (now >= _srUntil)
			{
				_srState = SrState.Idle;
				Log.Info("surrender: no-mercy window over");
			}
			break;
		case SrState.Surrendered:
		case SrState.Acting:
			ShowSrPrompt(on: false);
			ActiveTick(now, pl);
			break;
		case SrState.Grace:
			ShowSrPrompt(on: false);
			GraceTick(now, pl);
			break;
		}
	}

	private void IdleTick(int now, int pl)
	{
		bool playerDown = PlayerIsDown(pl, now);
		bool downedMod = DownedBridge.PlayerDowned(now);
		bool mounted = false;
		try
		{
			mounted = N.IsOnMount(pl);
		}
		catch
		{
		}
		bool inVeh = false;
		try
		{
			inVeh = N.IsInAnyVehicle(pl);
		}
		catch
		{
		}
		bool blocked = now < _srCooldownUntil || inVeh || (mounted && !Cfg.SurrenderAllowMounted);
		if (_srSoloHands)
		{
			if (blocked || downedMod)
			{
				StopSoloHands(pl, blocked ? "blocked" : "downed");
			}
			else
			{
				KeepHandsUp(now, pl);
			}
		}
		bool show = !blocked && _srFoes.Count > 0 && !downedMod && !_srSoloHands;
		ShowSrPrompt(show);
		if (!SurrenderKeyFired(now))
		{
			return;
		}
		if (blocked)
		{
			Log.Info("surrender: K heard but blocked (cooldown/vehicle/mount)");
			return;
		}
		if (downedMod)
		{
			AggroClear("K while downed / crawling");
			if (DownedBridge.TryHandoffSurrender())
			{
				Log.Info("surrender: K handed to Downed (give-up / decider). Hostage will not also take the pose.");
				ShowSrPrompt(on: false);
				return;
			}
			if (_srFoes.Count == 0)
			{
				_srPlayerDownScan = true;
				ScanFoes(pl);
			}
			if (_srFoes.Count > 0)
			{
				Log.Info("surrender: Downed is active with no GiveUp bus - pacifying " + _srFoes.Count + " attacker(s), leaving the player pose to Downed");
				_srFromDown = true;
				_srMelee = true;
				_srMen.Clear();
				foreach (int h in _srFoes)
				{
					AddMan(h, pl);
				}
				_srState = SrState.Grace;
				_srOutcome = SrOutcome.Gloat;
				_srUntil = now + Cfg.SurrenderMeleeCeasefireMs;
				_srReleasedAt = now;
				_srAimSince = -1;
				_srWatchAt = now;
				_srBeganAt = now;
				ShowSrPrompt(on: false);
				Hint("You give up. He backs off.");
				try
				{
					AppDomain.CurrentDomain.SetData("HostageMod.v1.SurrenderWanted", now);
					return;
				}
				catch
				{
					return;
				}
			}
			Log.Info("surrender: K while Downed is active, no attacker in range and no Downed bus - nothing to hand off");
			return;
		}
		if (_srFoes.Count == 0)
		{
			_srPlayerDownScan = playerDown;
			ScanFoes(pl);
		}
		if (_srFoes.Count > 0 || playerDown)
		{
			AggroClear("K - hands up");
			try
			{
				WoundsBridge.Command("stabilize", pl, "");
			}
			catch
			{
			}
		}
		if (_srFoes.Count == 0)
		{
			ToggleSoloHands(now, pl);
			return;
		}
		if (_srSoloHands)
		{
			StopSoloHands(pl, "a fight started");
		}
		ShowSrPrompt(on: false);
		_srFromDown = playerDown;
		Begin(now, pl);
	}

	private void ToggleSoloHands(int now, int pl)
	{
		if (_srSoloHands)
		{
			StopSoloHands(pl, "K toggle");
			return;
		}
		_srSoloHands = true;
		_srNextAnim = 0;
		try
		{
			if (N.HasWeaponInHand(pl))
			{
				N.SetUnarmed(pl, 2725352035u);
			}
		}
		catch
		{
		}
		N.RequestAnimDict("mech_busted@arrest");
		KeepHandsUp(now, pl);
		Hint("You put your hands up.");
		Log.Info("surrender: solo hands-up (no one in the fight) — K again to drop them");
	}

	private void StopSoloHands(int pl, string why)
	{
		if (_srSoloHands)
		{
			_srSoloHands = false;
			StopHandsUp(pl);
			Log.Info("surrender: solo hands-up ended (" + why + ")");
		}
	}

	public static string FocusPerf()
	{
		string result = "focus checks " + _focus.Calls + " (window-owner reads " + _focus.PidReads + ", front-name lookups " + _focus.NameLookups + ")";
		_focus.Calls = 0;
		_focus.PidReads = 0;
		_focus.NameLookups = 0;
		return result;
	}

	private static bool GameFocused(int now)
	{
		if (AppDomain.CurrentDomain.GetData("BugMark.v1.Typing") is bool bmT && bmT)
		{
			return false;
		}
		bool result = (_focusWas = _focus.Track(now));
		_focusBackAt = _focus.BackAt;
		return result;
	}

	private bool SurrenderKeyDown(int now, out string how)
	{
		how = null;
		bool raw = false;
		bool disabled = false;
		bool pressed = false;
		if (SrEvtPending)
		{
			SrEvtPending = false;
			if (!GameFocused(now))
			{
				Log.Info("surrender: K event IGNORED - foreground window is " + _focus.FrontName(now) + ", not RDR2");
			}
			else if (now >= _srEvtSuppressUntil || now < _srEvtSuppressUntil - 5000)
			{
				how = "keydown-event (game focused)";
				return true;
			}
		}
		try
		{
			int vk = (int)(Cfg.SurrenderKey & Keys.KeyCode);
			if (vk == 0)
			{
				vk = 75;
			}
			bool key = (GetAsyncKeyState(vk) & 0x8000) != 0;
			bool kAlways = vk != 75 && (GetAsyncKeyState(75) & 0x8000) != 0;
			bool mod = ((uint)GetAsyncKeyState(17) & 0x8000u) != 0 || ((uint)GetAsyncKeyState(16) & 0x8000u) != 0 || (GetAsyncKeyState(18) & 0x8000) != 0;
			bool focused = GameFocused(now);
			if ((key || kAlways) && (!focused || (_focusBackAt != int.MinValue && now - _focusBackAt < Cfg.SurrenderFocusGraceMs && now >= _focusBackAt)))
			{
				if (_ignLogAt == int.MinValue || now - _ignLogAt > 1500 || now < _ignLogAt)
				{
					_ignLogAt = now;
					Log.Info("surrender: K IGNORED - " + (focused ? ("game just got focus back (" + Cfg.SurrenderFocusGraceMs + " ms grace)") : ("foreground window is " + _focus.FrontName(now) + ", not RDR2")));
				}
				_srMustRelease = true;
				return false;
			}
			if (!(key || kAlways))
			{
				_srMustRelease = false;
			}
			else
			{
				if (_srMustRelease)
				{
					return false;
				}
				if (!mod)
				{
					raw = true;
					how = "raw (game focused)";
				}
				else
				{
					how = "raw+modifier";
				}
			}
		}
		catch
		{
		}
		try
		{
			uint ctrl = PromptDraw.Joaat(Cfg.SurrenderPromptControl);
			if (ctrl != 0 && Cfg.SurrenderUseControl)
			{
				disabled = N.DisabledPressed(ctrl);
				try
				{
					pressed = N.ControlPressed(ctrl);
				}
				catch
				{
				}
				if (disabled && how == null)
				{
					how = "disabled-ctrl";
				}
				else if (disabled)
				{
					how += "+disabled-ctrl";
				}
				if (pressed && how == null)
				{
					how = "ctrl";
				}
				else if (pressed)
				{
					how += "+ctrl";
				}
			}
		}
		catch
		{
		}
		return raw || disabled || pressed;
	}

	private bool SurrenderKeyFired(int now)
	{
		if (!SurrenderKeyDown(now, out var how) || how == null || !(how != "raw+modifier"))
		{
			_srKeyWasDown = false;
			return false;
		}
		if (_srKeyWasDown)
		{
			return false;
		}
		_srKeyWasDown = true;
		if (now < _srDebounceUntil && now > _srDebounceUntil - 10000)
		{
			return false;
		}
		_srDebounceUntil = now + Cfg.SurrenderDebounceMs;
		_srEvtSuppressUntil = now + 500;
		SrEvtPending = false;
		Log.Info("surrender: K tapped via " + how + " state=" + _srState.ToString() + " foes=" + _srFoes.Count + " solo=" + _srSoloHands);
		return true;
	}

	internal static bool PlayerIsDown(int pl, int now)
	{
		if (pl == 0)
		{
			return false;
		}
		try
		{
			if (N.IsRagdoll(pl))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (Function.Call<bool>(16408312723812296350uL, new InputArgument[1] { pl }))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (DownedBridge.PlayerDowned(now))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (!N.IsOnFoot(pl) && !N.IsOnMount(pl) && !N.IsInAnyVehicle(pl) && !N.IsDead(pl))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (N.IsInjured(pl) && N.IsRagdoll(pl))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void TryGetUpHandsUp(int now, int pl)
	{
		if (!_srFromDown || (_srGetUpAt != 0 && now < _srGetUpAt))
		{
			return;
		}
		if (_srGetUpAt == 0)
		{
			_srGetUpAt = now + 700;
			return;
		}
		try
		{
			Function.Call(12765514099411209770uL, pl, false);
			Function.Call(2458769241406963334uL, pl, true);
			Function.Call(11503431828944865256uL, pl);
			_srRagdollOff = true;
		}
		catch
		{
		}
		_srFromDown = false;
		_srGetUpAt = 0;
		KeepHandsUp(now, pl);
		Log.Info("surrender: you were down - getting up with hands up");
	}

	private void RestorePlayerRagdoll(int pl)
	{
		if (_srRagdollOff && pl != 0)
		{
			try
			{
				Function.Call(2458769241406963334uL, pl, false);
				Function.Call(12765514099411209770uL, pl, true);
			}
			catch
			{
			}
			_srRagdollOff = false;
		}
	}

	private void ShowSrPrompt(bool on)
	{
		try
		{
			if (on && _srPrompt == 0)
			{
				uint ctrl = PromptDraw.Joaat(Cfg.SurrenderPromptControl);
				_srPrompt = N.PromptBegin();
				N.PromptControl(_srPrompt, ctrl);
				N.PromptText(_srPrompt, PromptDraw.VarString(UiClean(Cfg.SurrenderPromptText)));
				N.PromptStandardMode(_srPrompt, releaseMode: false);
				N.PromptPriority(_srPrompt, 2);
				N.PromptEnd(_srPrompt);
				_srPromptShown = true;
				N.PromptVisible(_srPrompt, on: false);
				N.PromptEnabled(_srPrompt, on: false);
				_srPromptShown = false;
				Log.Info("surrender: prompt registered handle=" + _srPrompt + " valid=" + N.PromptValid(_srPrompt) + " control=" + Cfg.SurrenderPromptControl + " (0x" + ctrl.ToString("X8") + ") key=" + Cfg.SurrenderKey.ToString() + " mode=tap");
			}
			if (_srPrompt != 0 && on != _srPromptShown)
			{
				_srPromptShown = on;
				N.PromptVisible(_srPrompt, on);
				N.PromptEnabled(_srPrompt, on);
				Log.Dbg("surrender: prompt " + (on ? ("SHOWN (" + _srFoes.Count + " enemies in the fight)") : "hidden"));
			}
		}
		catch (Exception ex)
		{
			LogRl("sr-prompt", 10000, "surrender prompt: " + ex.Message);
		}
	}

	private static string UiClean(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			return s.Replace("~", "");
		}
		return "Surrender";
	}

	private void ScanFoes(int pl)
	{
		_srFoes.Clear();
		Vector3 me = N.Coords(pl);
		float r2 = Cfg.SurrenderRadius * Cfg.SurrenderRadius;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped p in allPeds)
		{
			if (p == null)
			{
				continue;
			}
			int h = p.Handle;
			if (h == 0 || h == pl)
			{
				continue;
			}
			Vector3 vector = N.Coords(h);
			float dx = vector.X - me.X;
			float dy = vector.Y - me.Y;
			float dz = vector.Z - me.Z;
			if (dx * dx + dy * dy + dz * dz > r2 || !N.IsHuman(h) || N.IsDead(h))
			{
				continue;
			}
			Hostage host = Find(h);
			if (host == null || host.Finished || (host.State != HostageState.Bound && host.State != HostageState.Hogtied && host.State != HostageState.Hanging))
			{
				bool melee = false;
				try
				{
					melee = N.InMeleeWith(h, pl) || N.InMelee(h);
				}
				catch
				{
				}
				bool hitYou = false;
				try
				{
					hitYou = N.HasBeenDamagedBy(pl, h);
				}
				catch
				{
				}
				int rel = 3;
				try
				{
					rel = N.Relationship(h, pl);
				}
				catch
				{
				}
				bool closeOverYou = false;
				if (_srPlayerDownScan)
				{
					closeOverYou = (float)Math.Sqrt(dx * dx + dy * dy + dz * dz) <= 6f && rel >= 4;
				}
				if (N.IsInCombatWith(h, pl) || melee || hitYou || closeOverYou || (rel == 5 && Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { h })))
				{
					_srFoes.Add(h);
				}
			}
		}
	}

	private bool IsLawGroup(uint g)
	{
		if (_srLawGroups == null)
		{
			_srLawGroups = new HashSet<uint>();
			string[] array = (Cfg.LawRelGroups ?? "").Split(',');
			foreach (string s in array)
			{
				if (!string.IsNullOrWhiteSpace(s))
				{
					_srLawGroups.Add(PromptDraw.Joaat(s.Trim()));
				}
			}
			_srCiv = PromptDraw.Joaat("REL_CIVMALE");
		}
		return _srLawGroups.Contains(g);
	}

	private void Begin(int now, int pl)
	{
		_srMen.Clear();
		_srBribeUsed = false;
		_srBribeHintAt = int.MinValue;
		_srRelOld.Clear();
		_srBeganAt = now;
		_srRunSince = 0;
		_srVanillaArrest = false;
		_srNeutral = false;
		_srFaded = false;
		_srStep = 0;
		try
		{
			_srPlayerGroup = N.RelGroup(pl);
		}
		catch
		{
			_srPlayerGroup = 0u;
		}
		if (N.IsOnMount(pl))
		{
			try
			{
				N.DismountAnimal(pl);
			}
			catch
			{
			}
		}
		try
		{
			if (Cfg.SurrenderDropWeapon)
			{
				N.DropHeldWeapon(pl);
			}
			else if (N.HasWeaponInHand(pl))
			{
				N.SetUnarmed(pl, 2725352035u);
			}
		}
		catch
		{
		}
		N.RequestAnimDict("mech_busted@arrest");
		_srGetUpAt = 0;
		if (!_srFromDown)
		{
			_srFromDown = PlayerIsDown(pl, now);
		}
		_srMelee = Cfg.SurrenderMeleeGloat && (IsMeleeBrawl(pl) || (_srFromDown && IsUnarmedFight(pl)));
		foreach (int h in _srFoes)
		{
			AddMan(h, pl);
		}
		if (_srMen.Count == 0)
		{
			Log.Info("surrender: nobody left to give up to");
			return;
		}
		_srWatchAt = now;
		if (_srFromDown)
		{
			_srGetUpAt = now + 700;
		}
		if (_srMelee)
		{
			_srOutcome = SrOutcome.Gloat;
			_srState = SrState.Grace;
			_srUntil = now + Cfg.SurrenderMeleeCeasefireMs;
			_srReleasedAt = now;
			_srAimSince = -1;
			Hint("You give up. He backs off.");
			Log.Info("surrender: melee brawl - they back off and gloat, ceasefire " + Cfg.SurrenderMeleeCeasefireMs + " ms (not a hostile act)" + (_srFromDown ? " (you were down)" : ""));
			return;
		}
		ChooseOutcome(now, pl);
		_srState = SrState.Surrendered;
		_srDecideAt = now + Cfg.SurrenderDecideMs;
		_srNeutralAt = now + Cfg.SurrenderNeutralAfterMs;
		_srNextAnim = 0;
		_srNextRetask = now + 1000;
		if (Cfg.SurrenderForceNeutral == "always")
		{
			ApplyNeutral();
		}
		Hint("You give up. Hands up - don't draw and don't run.");
	}

	private bool IsMeleeBrawl(int pl)
	{
		try
		{
			if (!N.InMeleeWith(pl, 0))
			{
				Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { pl });
			}
			bool playerMelee = false;
			try
			{
				playerMelee = N.InMelee(pl);
			}
			catch
			{
			}
			bool anyGun = false;
			bool anyMelee = playerMelee;
			uint unarmed = N.Hash("WEAPON_UNARMED");
			if (N.HasWeaponInHand(pl) && N.CurrentWeapon(pl) != unarmed && !N.IsMeleeWeapon(N.CurrentWeapon(pl)))
			{
				return false;
			}
			foreach (int h in _srFoes)
			{
				try
				{
					if (Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { h }))
					{
						anyGun = true;
						break;
					}
					if (N.HasWeaponInHand(h) && N.CurrentWeapon(h) != unarmed && !N.IsMeleeWeapon(N.CurrentWeapon(h)))
					{
						anyGun = true;
						break;
					}
					if (N.InMeleeWith(h, pl) || N.InMelee(h))
					{
						anyMelee = true;
					}
				}
				catch
				{
				}
			}
			return !anyGun && anyMelee;
		}
		catch
		{
			return false;
		}
	}

	private bool IsUnarmedFight(int pl)
	{
		try
		{
			uint unarmed = N.Hash("WEAPON_UNARMED");
			if (N.HasWeaponInHand(pl) && N.CurrentWeapon(pl) != unarmed && !N.IsMeleeWeapon(N.CurrentWeapon(pl)))
			{
				return false;
			}
			foreach (int h in _srFoes)
			{
				try
				{
					if (Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { h }))
					{
						return false;
					}
					if (N.HasWeaponInHand(h) && N.CurrentWeapon(h) != unarmed && !N.IsMeleeWeapon(N.CurrentWeapon(h)))
					{
						return false;
					}
				}
				catch
				{
				}
			}
			return _srFoes.Count > 0;
		}
		catch
		{
			return _srFoes.Count > 0;
		}
	}

	private void AddMan(int h, int pl)
	{
		foreach (SrMan srMan in _srMen)
		{
			if (srMan.Ped == h)
			{
				return;
			}
		}
		if (!Cfg.BodyStateGates || !WoundsOut(h, out var _))
		{
			uint g = 0u;
			try
			{
				g = N.RelGroup(h);
			}
			catch
			{
			}
			SrMan man = new SrMan
			{
				Ped = h,
				Group = g,
				Law = IsLawGroup(g)
			};
			_srMen.Add(man);
			Pacify(man, pl);
			if (_srNeutral)
			{
				NeutralFor(g);
			}
		}
	}

	private void Pacify(SrMan m, int pl)
	{
		try
		{
			N.ClearTasks(m.Ped);
			N.BlockEvents(m.Ped, on: true);
			N.FleeAttributesOff(m.Ped);
			if (_srMelee)
			{
				try
				{
					Vector3 c = N.Coords(m.Ped);
					Vector3 me = N.Coords(pl);
					float dx = c.X - me.X;
					float dy = c.Y - me.Y;
					float len = (float)Math.Sqrt(dx * dx + dy * dy);
					if (len < 0.1f)
					{
						dx = 1f;
						dy = 0f;
						len = 1f;
					}
					N.NavTo(m.Ped, new Vector3(c.X + dx / len * 2.2f, c.Y + dy / len * 2.2f, c.Z), 1f, 0.5f, 0f);
				}
				catch
				{
					N.StandStill(m.Ped, -1);
				}
				try
				{
					N.Speak(m.Ped, "GENERIC_INSULT_HIGH_NEUTRAL", pl);
				}
				catch
				{
				}
			}
			else
			{
				Function.Call(11192495582369525587uL, m.Ped, pl, -1, false, 0);
			}
			N.KeepTask(m.Ped, on: true);
		}
		catch (Exception ex)
		{
			LogRl("sr-pacify", 5000, "surrender pacify " + m.Ped + ": " + ex.Message);
		}
	}

	private void ApplyNeutral()
	{
		if (_srNeutral)
		{
			return;
		}
		_srNeutral = true;
		foreach (SrMan i in _srMen)
		{
			NeutralFor(i.Group);
		}
		Log.Info("surrender: neutral relationship forced for " + _srRelOld.Count + " group(s)");
	}

	private void NeutralFor(uint g)
	{
		if (g == 0 || _srPlayerGroup == 0 || g == _srPlayerGroup || _srRelOld.ContainsKey(g))
		{
			return;
		}
		try
		{
			int a = Function.Call<int>(11415340851948334684uL, new InputArgument[2] { g, _srPlayerGroup });
			int b = Function.Call<int>(11415340851948334684uL, new InputArgument[2] { _srPlayerGroup, g });
			_srRelOld[g] = new int[2] { a, b };
			Function.Call(13773674009954236333uL, 3, g, _srPlayerGroup);
			Function.Call(13773674009954236333uL, 3, _srPlayerGroup, g);
		}
		catch (Exception ex)
		{
			LogRl("sr-rel", 5000, "surrender neutral: " + ex.Message);
		}
	}

	private void RestoreRelations()
	{
		foreach (KeyValuePair<uint, int[]> kv in _srRelOld)
		{
			try
			{
				Function.Call(13773674009954236333uL, kv.Value[0], kv.Key, _srPlayerGroup);
				Function.Call(13773674009954236333uL, kv.Value[1], _srPlayerGroup, kv.Key);
			}
			catch
			{
			}
		}
		if (_srRelOld.Count > 0)
		{
			Log.Info("surrender: relationships restored for " + _srRelOld.Count + " group(s)");
		}
		_srRelOld.Clear();
		_srNeutral = false;
	}

	private void ChooseOutcome(int now, int pl)
	{
		Vector3 me = N.Coords(pl);
		SrMan lead = null;
		float best = float.MaxValue;
		bool anyLaw = false;
		foreach (SrMan srMan in _srMen)
		{
			if (srMan.Law)
			{
				anyLaw = true;
			}
		}
		// 0.6.140 E-06: a lawman standing with the men you gave up to (hostile to you, not in the fight list because he was not shooting) makes it a law surrender: he leads and arrests, nobody robs you
		if (!anyLaw && Cfg.SurrenderLawNearM > 0f)
		{
			try
			{
				float r2 = Cfg.SurrenderLawNearM * Cfg.SurrenderLawNearM;
				Ped[] allPeds = World.GetAllPeds();
				foreach (Ped p in allPeds)
				{
					if (p == null)
					{
						continue;
					}
					int h = p.Handle;
					if (h == 0 || h == pl || !N.IsHuman(h) || N.IsDead(h))
					{
						continue;
					}
					Vector3 v = N.Coords(h);
					float dx = v.X - me.X;
					float dy = v.Y - me.Y;
					float dz = v.Z - me.Z;
					if (dx * dx + dy * dy + dz * dz > r2)
					{
						continue;
					}
					uint g = 0u;
					try
					{
						g = N.RelGroup(h);
					}
					catch
					{
					}
					if (!IsLawGroup(g))
					{
						continue;
					}
					int rel = 3;
					try
					{
						rel = N.Relationship(h, pl);
					}
					catch
					{
					}
					if (rel < 4)
					{
						continue;
					}
					AddMan(h, pl);
					anyLaw = true;
					Log.Info("surrender: lawman ped=" + h + " " + Math.Sqrt(dx * dx + dy * dy + dz * dz).ToString("0.0") + " m away with the men (relationship " + rel + ") - law surrender: arrest, no robbery (E-06)");
					break;
				}
			}
			catch (Exception exLaw)
			{
				Log.Info("surrender: lawman check failed: " + exLaw.Message);
			}
		}
		foreach (SrMan k in _srMen)
		{
			if (!anyLaw || k.Law)
			{
				float d = (N.Coords(k.Ped) - me).Length();
				if (d < best)
				{
					best = d;
					lead = k;
				}
			}
		}
		_srLeader = lead?.Ped ?? 0;
		NemInfo info = null;
		try
		{
			info = NemesisBridge.Lookup(_srLeader, pl, now, Cfg);
		}
		catch
		{
		}
		string temper = info?.Temper ?? "";
		int grudge = Math.Max(info?.Grudge ?? (-1), info?.Hate ?? (-1));
		foreach (SrMan j in _srMen)
		{
			if (j.Ped != _srLeader)
			{
				try
				{
					NemInfo o = NemesisBridge.Lookup(j.Ped, pl, now, Cfg);
					grudge = Math.Max(grudge, Math.Max(o.Grudge, o.Hate));
				}
				catch
				{
				}
			}
		}
		_srLeaderName = info?.Name ?? NemesisBridge.NameOf(_srLeader);
		int killed = KilledOfTheirs(pl, me);
		int cash = 0;
		try
		{
			cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		bool broke = false;
		foreach (SrMan i in _srMen)
		{
			if (_srBrokenGroups.Contains(i.Group))
			{
				broke = true;
			}
		}
		int arrest = 0;
		int beat;
		int rob;
		int exec;
		if (anyLaw)
		{
			arrest = Cfg.SurrenderLawArrestWeight;
			beat = Cfg.SurrenderLawBeatWeight;
			exec = Cfg.SurrenderLawExecuteWeight;
			rob = 0;
		}
		else
		{
			rob = Cfg.SurrenderRobWeight;
			beat = Cfg.SurrenderBeatWeight;
			exec = Cfg.SurrenderExecuteWeight;
		}
		if (!anyLaw)
		{
			switch (temper)
			{
			case "greedy":
				rob += Cfg.SurrenderGreedyRobBonus;
				break;
			case "hothead":
				beat += Cfg.SurrenderHotheadBeatBonus;
				exec += Cfg.SurrenderHotheadExecuteBonus;
				break;
			case "cold":
				exec += Cfg.SurrenderColdExecuteBonus;
				break;
			case "proud":
				beat += Cfg.SurrenderProudBeatBonus;
				break;
			case "coward":
				rob += Cfg.SurrenderCowardRobBonus;
				break;
			case "loyal":
				if (killed > 0)
				{
					exec += Cfg.SurrenderLoyalKilledBonus;
				}
				break;
			}
			if (cash < 100)
			{
				beat += rob * 2 / 3;
				rob /= 3;
			}
		}
		if (grudge >= Cfg.SurrenderGrudgeLine)
		{
			exec += Cfg.SurrenderGrudgeExecuteBonus;
		}
		exec += Math.Min(killed, Cfg.SurrenderKilledMenCap) * Cfg.SurrenderKilledManExecuteBonus;
		if (broke)
		{
			exec += Cfg.SurrenderBrokeBeforeExecuteBonus;
		}
		int total = rob + beat + arrest + exec;
		int roll = ((total > 0) ? _rng.Next(total) : 0);
		_srOutcome = ((total <= 0) ? SrOutcome.Rob : ((roll < rob) ? SrOutcome.Rob : ((roll < rob + beat) ? SrOutcome.Beat : ((roll < rob + beat + arrest) ? SrOutcome.Arrest : SrOutcome.Execute))));
		if (_srOutcome == SrOutcome.Rob && anyLaw)
		{
			_srOutcome = SrOutcome.Arrest;
		}
		// 0.6.158 (Mike 13 Dec Q59 "they knocked me out after surrender, still wanted"): a surrender to the law is always an arrest -
		// the beat / execute rolls left you beaten and still wanted, which started the jail loop. Kill: [Surrender] LawAlwaysArrest=false.
		if (anyLaw && LawAlwaysArrest0158 && _srOutcome != SrOutcome.Arrest)
		{
			Log.Info("[LAWARREST] law surrender rolled " + _srOutcome + " - made it an arrest (LawAlwaysArrest)");
			_srOutcome = SrOutcome.Arrest;
		}
		Log.Info("surrender: DECIDE men=" + _srMen.Count + " law=" + anyLaw + " leader=" + _srLeader + " '" + (_srLeaderName ?? "?") + "' src=" + (info?.Source ?? "none") + " temper=" + ((temper == "") ? "?" : temper) + " grudge=" + grudge + " killedOfTheirs=" + killed + " brokeBefore=" + broke + " cash=" + cash + " weights rob/beat/arrest/exec=" + rob + "/" + beat + "/" + arrest + "/" + exec + " roll=" + roll + " -> " + _srOutcome);
		try
		{
			HuvBegin(now, pl, temper, anyLaw);
		}
		catch (Exception exHuv)
		{
			Log.Info("[HOLDUPVAR] begin failed: " + exHuv.Message);
		}
	}

	private int KilledOfTheirs(int pl, Vector3 me)
	{
		HashSet<uint> groups = new HashSet<uint>();
		foreach (SrMan i in _srMen)
		{
			if (i.Group != 0)
			{
				groups.Add(i.Group);
			}
		}
		int j = 0;
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped p in allPeds)
			{
				if (!(p == null))
				{
					int h = p.Handle;
					if (h != 0 && h != pl && N.IsDead(h) && N.IsHuman(h) && !((N.Coords(h) - me).Length() > 100f) && groups.Contains(N.RelGroup(h)) && N.SourceOfDeath(h) == pl)
					{
						j++;
					}
				}
			}
		}
		catch
		{
		}
		return j;
	}

	private void ActiveTick(int now, int pl)
	{
		bool ko = _srOutcome == SrOutcome.Beat && _srStep >= 2;
		bool huvHold = HuvHoldsPlayer();
		if (!_srVanillaArrest && !ko)
		{
			if ((!huvHold || HuvHoldBreakable()) && BrokeIt(now, pl, out var why))
			{
				Break(now, pl, why);
				return;
			}
			if (!huvHold)
			{
				KeepHandsUp(now, pl);
			}
		}
		try
		{
			if (BribeTick(now, pl))
			{
				return;
			}
		}
		catch (Exception exBr)
		{
			Log.Info("surrender: bribe failed: " + exBr.Message);
		}
		try
		{
			HuvCrewTick(now, pl);
		}
		catch
		{
		}
		foreach (int h in _srFoes)
		{
			AddMan(h, pl);
		}
		if (_srState == SrState.Surrendered && now >= _srNextRetask)
		{
			_srNextRetask = now + 1000;
			bool stillShooting = false;
			foreach (SrMan i in _srMen)
			{
				if (N.Exists(i.Ped) && !N.IsDead(i.Ped) && (N.IsInCombatWith(i.Ped, pl) || Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { i.Ped })))
				{
					stillShooting = true;
					Pacify(i, pl);
				}
			}
			if (stillShooting && Cfg.SurrenderForceNeutral == "auto" && now >= _srNeutralAt && !_srNeutral)
			{
				ApplyNeutral();
			}
		}
		// 0.6.143 (Mike 21:44): during the outcome (beat / rob / arrest...) the OTHER men were never re-pacified, so one
		// re-engaged and shot Mike in the back 3 s into the beating. Now every man but the one acting keeps being pacified.
		if (SurrenderHoldFire0143 && _srState != SrState.Surrendered && now >= _srNextRetask)
		{
			_srNextRetask = now + 500;
			foreach (SrMan i2 in _srMen)
			{
				if (i2.Ped != _srLeader && N.Exists(i2.Ped) && !N.IsDead(i2.Ped) && (N.IsInCombatWith(i2.Ped, pl) || Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { i2.Ped })))
				{
					Pacify(i2, pl);
					Log.Info("[SRHOLDFIRE] ped " + i2.Ped + " was going back to shooting during the " + _srOutcome.ToString() + " - pacified again (0.6.143)");
				}
			}
		}
		if (_srState == SrState.Surrendered)
		{
			if (now >= _srDecideAt)
			{
				StartOutcome(now, pl);
			}
		}
		else
		{
			OutcomeTick(now, pl);
		}
	}

	internal static bool SurrenderHoldFire0143 = true;

	private bool _srBribeKeyWas;

	private int _srBribeHintAt = int.MinValue;

	private bool _srBribeUsed;

	// 0.6.141 E-04: pay off the law while you are surrendered to them (before or during the arrest). True = released this tick.
	private bool BribeTick(int now, int pl)
	{
		if (!Cfg.SurrenderBribe || _srBribeUsed)
		{
			return false;
		}
		if (_srState != SrState.Surrendered && (_srState != SrState.Acting || _srOutcome != SrOutcome.Arrest))
		{
			return false;
		}
		bool law = false;
		foreach (SrMan m in _srMen)
		{
			if (m.Law && N.Exists(m.Ped) && !N.IsDead(m.Ped))
			{
				law = true;
				break;
			}
		}
		if (!law)
		{
			return false;
		}
		int cash = 0;
		try
		{
			cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		int price = Math.Max(Cfg.SurrenderBribeMinDollars * 100, cash / 100 * Cfg.SurrenderBribePct);
		string keyName = Cfg.SurrenderBribeKey.ToString();
		if (_srBribeHintAt == int.MinValue || now - _srBribeHintAt > 8000 || now < _srBribeHintAt)
		{
			_srBribeHintAt = now;
			Hint((cash >= price) ? ("Press " + keyName + " to slip the law " + HuvMoney(price) + " and walk away.") : ("The law would take " + HuvMoney(price) + " to look away. You only have " + HuvMoney(cash) + "."));
		}
		bool down = false;
		try
		{
			down = GameFocused(now) && (GetAsyncKeyState((int)(Cfg.SurrenderBribeKey & Keys.KeyCode)) & 0x8000) != 0;
		}
		catch
		{
		}
		bool pressed = down && !_srBribeKeyWas;
		_srBribeKeyWas = down;
		if (!pressed)
		{
			return false;
		}
		if (cash < price)
		{
			Hint("Not enough money: the law wants " + HuvMoney(price) + ", you have " + HuvMoney(cash) + ".");
			Log.Info("surrender: BRIBE refused - price " + price + " cents, cash " + cash + " cents");
			return false;
		}
		bool paid = false;
		try
		{
			paid = Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { price });
		}
		catch
		{
		}
		if (!paid)
		{
			Log.Info("surrender: BRIBE payment of " + price + " cents failed (game refused), nothing changed");
			return false;
		}
		_srBribeUsed = true;
		Log.Info("surrender: BRIBE paid " + price + " cents (cash was " + cash + ", " + Cfg.SurrenderBribePct + "% / min $" + Cfg.SurrenderBribeMinDollars + ") - the law lets you go (E-04)");
		if (_srOutcome == SrOutcome.Arrest)
		{
			try
			{
				N.ClearTasks(pl);
			}
			catch
			{
			}
		}
		Hint("You slip the lawman " + HuvMoney(price) + ". He pockets it and looks the other way.");
		Release(now, pl, "you bribed the law");
		return true;
	}

	private bool BrokeIt(int now, int pl, out string why)
	{
		why = null;
		if (now - _srBeganAt < 1200)
		{
			return false;
		}
		if (_srFromDown)
		{
			why = null;
			return false;
		}
		if (Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { pl }))
		{
			why = "you fired";
			return true;
		}
		// 0.6.156 (#15, BUG-86): focus-aiming with no gun in hand is not a threat. Kill: Hostage.ini [Surrender] NoGunAimSafe=false.
		if (N.IsFreeAiming() && (!NoGunAimSafe0156 || N.HasWeaponInHand(pl)))
		{
			why = "you aimed";
			return true;
		}
		if (N.HasWeaponInHand(pl))
		{
			why = "you drew a weapon";
			return true;
		}
		if (N.IsOnMount(pl) && now - _srBeganAt > 3000)
		{
			why = "you got on a horse";
			return true;
		}
		// 0.6.153: at 21:55:33 Mike tapped K and 2 s later we said "you ran" - a man still slowing from a run when he puts his
		// hands up isn't running away. Speed only counts from 3 s after K, and he must keep it up for 1 s.
		// Kill: Hostage.ini [Surrender] RunBreakGrace=false (back to 1.2 s / 0.4 s).
		bool runGrace06153 = Cfg.RunBreakGrace06153;
		if (N.Speed(pl) > Cfg.SurrenderBreakRunSpeed && (!runGrace06153 || now - _srBeganAt >= 3000))
		{
			if (_srRunSince == 0)
			{
				_srRunSince = now;
			}
			else if (now - _srRunSince >= (runGrace06153 ? 1000 : 400))
			{
				why = "you ran (" + N.Speed(pl).ToString("0.0") + " m/s, " + (now - _srBeganAt) + " ms after K)";
				return true;
			}
		}
		else
		{
			_srRunSince = 0;
		}
		return false;
	}

	private void KeepHandsUp(int now, int pl)
	{
		if (_srFromDown)
		{
			TryGetUpHandsUp(now, pl);
			if (_srFromDown)
			{
				return;
			}
		}
		if (now < _srNextAnim)
		{
			return;
		}
		_srNextAnim = now + 400;
		try
		{
			if (N.IsRagdoll(pl))
			{
				return;
			}
		}
		catch
		{
		}
		if (N.IsOnFoot(pl) && !N.PlayingAnim(pl, "mech_busted@arrest", "hands_up_loop"))
		{
			if (!N.AnimDictLoaded("mech_busted@arrest"))
			{
				N.RequestAnimDict("mech_busted@arrest");
			}
			else
			{
				N.PlayAnim(pl, "mech_busted@arrest", "hands_up_loop", -1, 49, null);
			}
		}
	}

	private void StopHandsUp(int pl)
	{
		try
		{
			if (N.PlayingAnim(pl, "mech_busted@arrest", "hands_up_loop"))
			{
				N.StopAnim(pl, "mech_busted@arrest", "hands_up_loop");
			}
		}
		catch
		{
		}
	}

	private void StartOutcome(int now, int pl)
	{
		_srState = SrState.Acting;
		_srStep = 0;
		_srStepAt = now;
		Log.Info("surrender: ACT " + _srOutcome.ToString() + " by " + _srLeader + " '" + (_srLeaderName ?? "?") + "'");
		if (_srLeader == 0 || !N.Exists(_srLeader) || N.IsDead(_srLeader))
		{
			foreach (SrMan i in _srMen)
			{
				if (N.Exists(i.Ped) && !N.IsDead(i.Ped))
				{
					_srLeader = i.Ped;
					break;
				}
			}
		}
		if (_srOutcome == SrOutcome.Execute)
		{
			Hint(Who + " has no mercy for you.");
			return;
		}
		if (_srOutcome == SrOutcome.Arrest)
		{
			try
			{
				N.ArrestPed(_srLeader, pl);
			}
			catch (Exception ex)
			{
				Log.Info("surrender: TASK_ARREST_PED failed: " + ex.Message);
			}
			Hint("The law is taking you in. Keep your hands up.");
			return;
		}
		try
		{
			N.KeepTask(_srLeader, on: false);
			N.ClearTasks(_srLeader);
			Function.Call(7640095384362883202uL, _srLeader, pl, -1, 1.4f, 1f, 0f, 0);
			N.KeepTask(_srLeader, on: true);
		}
		catch
		{
		}
		if (_srOutcome == SrOutcome.Rob)
		{
			N.RequestAnimDict(Cfg.DisarmDict);
			N.RequestAnimDict(HoldUpVarCore.KneelDict);
		}
		if (_srOutcome == SrOutcome.Beat)
		{
			string sd = HuvShakeDown(pl);
			if (sd.Length > 0)
			{
				Hint("They took " + sd + ".");
			}
		}
	}

	private void OutcomeTick(int now, int pl)
	{
		switch (_srOutcome)
		{
		case SrOutcome.Execute:
			if (now - _srStepAt >= Cfg.SurrenderExecuteDelayMs)
			{
				Hostile(now, pl, "execute", broken: false);
			}
			return;
		case SrOutcome.Arrest:
			ArrestTick(now, pl);
			return;
		}
		bool leaderOk = _srLeader != 0 && N.Exists(_srLeader) && !N.IsDead(_srLeader);
		float d = (leaderOk ? (N.Coords(_srLeader) - N.Coords(pl)).Length() : 99f);
		if (_srStep == 0)
		{
			if (!leaderOk)
			{
				Release(now, pl, "the man coming for you is down");
				return;
			}
			if (!(d <= 1.9f) && now - _srStepAt <= 15000)
			{
				return;
			}
			_srStep = 1;
			_srStepAt = now;
			N.TurnToFace(_srLeader, pl, 1000);
			if (_srOutcome == SrOutcome.Rob)
			{
				if (N.AnimDictLoaded(Cfg.DisarmDict))
				{
					N.PlayAnim(_srLeader, Cfg.DisarmDict, Cfg.DisarmClip, Cfg.RobAnimMs, 1, null);
				}
			}
			else if (Cfg.SurrenderBeatMeleeMs > 0)
			{
				try
				{
					Function.Call(2048242048576781881uL, _srLeader, pl, 0u, 0f, 1f, false, 0);
				}
				catch (Exception ex)
				{
					Log.Info("surrender: melee task failed: " + ex.Message);
				}
			}
		}
		else if (_srOutcome == SrOutcome.Rob)
		{
			if (_srStep >= 3)
			{
				HuvPhaseTick(now, pl);
			}
			else if (_srStep == 1 && now - _srStepAt >= Cfg.RobAnimMs && !HuvRobStep(now, pl))
			{
				string huvCrew = HuvShakeDown(pl);
				bool carry = RobCarryCore.Enabled;
				int take;
				string goods = (carry ? RobCarryTake(pl, _srLeader, out take) : RobEverything(pl, out take));
				Log.Info("surrender: ROBBED cash took=" + take + " goods=[" + goods + "]" + (carry ? " (robber carries it)" : ""));
				if (huvCrew.Length > 0)
				{
					goods = ((goods.Length > 0) ? (goods + ", " + huvCrew) : huvCrew);
				}
				if (carry)
				{
					Hint((take > 0 || goods.Length > 0) ? (Who + " took " + ((take > 0) ? ("$" + take / 100 + "." + (take % 100).ToString("00")) : "") + ((take > 0 && goods.Length > 0) ? ", " : "") + goods + ". Kill him and loot his body to get it back.") : (Who + " found nothing on you."));
				}
				else
				{
					Hint((take > 0 || goods.Length > 0) ? (Who + " took everything but your knife and lasso" + ((take > 0) ? (" ($" + take / 100 + "." + (take % 100).ToString("00") + ")") : "") + ".") : (Who + " found nothing on you."));
				}
				Release(now, pl, "robbed");
			}
		}
		else if (_srStep == 1 && now - _srStepAt >= Cfg.SurrenderBeatMeleeMs)
		{
			_srStep = 2;
			_srStepAt = now;
			StopHandsUp(pl);
			try
			{
				int hp = N.Health(pl);
				int to = Math.Max(Math.Min(hp, Cfg.SurrenderBeatMinHealth), hp - Cfg.SurrenderBeatDamage);
				if (to < hp)
				{
					N.SetHealth(pl, to, 0);
				}
				Log.Info("surrender: BEATEN hp " + hp + " -> " + to + ", out cold " + Cfg.SurrenderBeatKoMs + " ms");
			}
			catch
			{
			}
			try
			{
				N.ClearTasks(_srLeader);
			}
			catch
			{
			}
			N.Ragdoll(pl, Cfg.SurrenderBeatKoMs, Cfg.SurrenderBeatKoMs);
			_srKoEnd = now + Cfg.SurrenderBeatKoMs;
			if (Cfg.SurrenderBeatFade)
			{
				Function.Call(4667727739079408100uL, 800);
				_srFaded = true;
			}
			Hint(Who + " beat you senseless.");
		}
		else if (_srStep == 2)
		{
			if (_srFaded && now >= _srKoEnd - 2000)
			{
				Function.Call(7639579368401305079uL, 1500);
				_srFaded = false;
			}
			if (now >= _srKoEnd)
			{
				Release(now, pl, "beaten");
			}
		}
	}

	private void ArrestTick(int now, int pl)
	{
		bool arrested = false;
		try
		{
			arrested = Function.Call<bool>(14418338981102322548uL, new InputArgument[2]
			{
				N.PlayerId(),
				false
			}) || Function.Call<bool>(14418338981102322548uL, new InputArgument[2]
			{
				N.PlayerId(),
				true
			});
		}
		catch
		{
		}
		if (!_srVanillaArrest && arrested)
		{
			_srVanillaArrest = true;
			_srStepAt = now;
			StopHandsUp(pl);
			Log.Info("surrender: vanilla arrest started - the game handles bounty / jail from here");
			AggroClear("arrested");
		}
		else if (_srVanillaArrest)
		{
			if (arrested)
			{
				_srStepAt = now;
			}
			else if (now - _srStepAt > 3000)
			{
				Log.Info("surrender: vanilla arrest finished");
				try
				{
					if (!ArrestNoHeal06150("arrest over"))
					WoundsBridge.Command("heal", pl, "");
				}
				catch
				{
				}
				Finish(now, unblock: false);
				GiveControlBack(pl, "arrest over");
			}
		}
		else
		{
			if (now - _srStepAt < Cfg.SurrenderArrestStartMs)
			{
				return;
			}
			if (Cfg.SurrenderArrestFallback != "fine")
			{
				Log.Info("surrender: vanilla arrest never started - fallback none, they let you be");
				Release(now, pl, "arrest fallback none");
				return;
			}
			int cash = 0;
			int bounty = 0;
			try
			{
				cash = Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
				bounty = Function.Call<int>(6066641905145948182uL, new InputArgument[1] { N.PlayerId() });
			}
			catch
			{
			}
			if (ArrestFine06150(now, pl, cash, bounty))
			{
				return;
			}
			int fine = Math.Min(cash, Math.Max(Cfg.SurrenderFineMinCents, Math.Min(Cfg.SurrenderFineMaxCents, bounty)));
			if (fine > 0)
			{
				try
				{
					Function.Call<bool>(5074369816927824506uL, new InputArgument[1] { fine });
				}
				catch
				{
				}
			}
			try
			{
				LawClear0159("arrest fallback (bounty stands)", settleBounty: false);
			}
			catch
			{
			}
			Log.Info("surrender: ARREST fallback fine cash=" + cash + " bounty=" + bounty + " fine=" + fine + " (pursuit cleared, bounty untouched)");
			Hint("The law fined you $" + fine / 100 + "." + (fine % 100).ToString("00") + " and let you go. Your bounty stands.");
			Release(now, pl, "fined");
		}
	}

	private void Release(int now, int pl, string why)
	{
		try
		{
			HuvEnd(pl, "released: " + why);
		}
		catch
		{
		}
		GiveControlBack(pl, "released: " + why);
		try
		{
			if (!ArrestNoHeal06150(why))
			WoundsBridge.Command("heal", pl, "");
		}
		catch
		{
		}
		if (_srFaded)
		{
			try
			{
				Function.Call(7639579368401305079uL, 800);
			}
			catch
			{
			}
			_srFaded = false;
		}
		IsLawGroup(0u);
		foreach (SrMan i in _srMen)
		{
			if (!N.Exists(i.Ped) || N.IsDead(i.Ped))
			{
				continue;
			}
			try
			{
				N.KeepTask(i.Ped, on: false);
				N.ClearTasks(i.Ped);
				if (!i.Law && _srCiv != 0)
				{
					Function.Call(14414461841627274642uL, i.Ped, _srCiv);
					i.Regrouped = true;
				}
				N.BlockEvents(i.Ped, on: true);
				Function.Call(13518926983824632347uL, i.Ped, 10f, 10);
			}
			catch
			{
			}
		}
		if (!SurrenderNeutralGrace0144)
		{
			RestoreRelations();
		}
		_srState = SrState.Grace;
		_srUntil = now + Cfg.SurrenderGraceMs;
		_srReleasedAt = now;
		_srAimSince = -1;
		Log.Info("surrender: RELEASED (" + why + ") - " + _srMen.Count + " men walk off, grace " + Cfg.SurrenderGraceMs + " ms");
		try
		{
			RobEndingStart(now, pl, why);
		}
		catch (Exception exRe)
		{
			ReLog("start failed: " + exRe.Message);
		}
	}

	// 0.6.144 (Mike 21:45): beaten by 2 Laramie riders, released at 21:45:33; relationships were restored at once while the
	// riders were still next to him, they went back to combat and killed him 15 s later. Now through the whole grace the men
	// stay neutral (restored when grace ends, as before) and any man who goes back to shooting is pacified again.
	internal static bool SurrenderNeutralGrace0144 = true;

	private int _srGracePacAt0144;

	private void GraceHoldFire0144(int now, int pl)
	{
		if (!SurrenderNeutralGrace0144 || now < _srGracePacAt0144)
		{
			return;
		}
		_srGracePacAt0144 = now + 500;
		bool any = false;
		foreach (SrMan i in _srMen)
		{
			if (N.Exists(i.Ped) && !N.IsDead(i.Ped) && (N.IsInCombatWith(i.Ped, pl) || Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { i.Ped })))
			{
				any = true;
				Pacify(i, pl);
				try
				{
					N.BlockEvents(i.Ped, on: true);
					Function.Call(13518926983824632347uL, i.Ped, 10f, 10);
				}
				catch
				{
				}
				Log.Info("[SRGRACE] ped " + i.Ped + " went back to shooting " + (now - _srReleasedAt) + " ms after release - pacified, sent off again (0.6.144)");
			}
		}
		if (any && !_srNeutral)
		{
			ApplyNeutral();
		}
	}

	private void GraceTick(int now, int pl)
	{
		GraceHoldFire0144(now, pl);
		try
		{
			RobEndingTick(now, pl);
		}
		catch (Exception exRe)
		{
			ReLog("tick failed: " + exRe.Message);
		}
		if (_srOutcome == SrOutcome.Gloat && _srFromDown)
		{
			TryGetUpHandsUp(now, pl);
		}
		if (MoveInput() && (N.PlayingAnim(pl, "mech_busted@arrest", "hands_up_loop") || _srRagdollOff))
		{
			GiveControlBack(pl, "you moved");
		}
		string why = null;
		if (Function.Call<bool>(3774412487161016737uL, new InputArgument[1] { pl }))
		{
			why = "you fired";
		}
		else if (!_srFromDown)
		{
			bool aiming = false;
			bool armed0156 = !NoGunAimSafe0156 || N.HasWeaponInHand(pl);
			foreach (SrMan i in _srMen)
			{
				if (armed0156 && N.Exists(i.Ped) && !N.IsDead(i.Ped) && N.IsAimingAt(i.Ped))
				{
					aiming = true;
					break;
				}
			}
			// 0.6.139 E-07: an aim held through the hand-back (or the game's lock-on) is not a new threat
			if (!aiming || now - _srReleasedAt < Cfg.SurrenderAimGraceMs)
			{
				_srAimSince = -1;
			}
			else
			{
				if (_srAimSince < 0)
				{
					_srAimSince = now;
					Log.Info("surrender: aim at the men " + (now - _srReleasedAt) + " ms after release - breaks only if held " + Cfg.SurrenderAimHoldMs + " ms");
				}
				if (now - _srAimSince >= Cfg.SurrenderAimHoldMs)
				{
					why = "you aimed at them";
				}
			}
		}
		if (why != null)
		{
			Break(now, pl, why);
		}
		else if (now >= _srUntil)
		{
			Finish(now, unblock: true);
		}
	}

	private void Finish(int now, bool unblock)
	{
		try
		{
			HuvEnd(N.PlayerPed(), "over");
		}
		catch
		{
		}
		foreach (SrMan i in _srMen)
		{
			if (!N.Exists(i.Ped))
			{
				continue;
			}
			try
			{
				N.KeepTask(i.Ped, on: false);
				if (unblock)
				{
					N.BlockEvents(i.Ped, on: false);
				}
			}
			catch
			{
			}
		}
		RestoreRelations();
		try
		{
			RestorePlayerRagdoll(N.PlayerPed());
		}
		catch
		{
		}
		_srMen.Clear();
		_srFromDown = false;
		_srGetUpAt = 0;
		_srState = SrState.Idle;
		_reActive = false;
		_srCooldownUntil = now + Cfg.SurrenderCooldownMs;
		Log.Info("surrender: over");
	}

	private void Break(int now, int pl, string why)
	{
		_reActive = false;
		Log.Info("surrender: BROKEN (" + why + ") - " + _srMen.Count + " men open fire, no mercy " + Cfg.SurrenderNoMercyMs + " ms");
		EndCeasefire("surrender broken");
		Hint("You broke your surrender (" + why + "). No mercy now.");
		foreach (SrMan i in _srMen)
		{
			if (i.Group != 0)
			{
				_srBrokenGroups.Add(i.Group);
			}
		}
		Hostile(now, pl, why, broken: true);
	}

	private void Hostile(int now, int pl, string why, bool broken)
	{
		try
		{
			HuvEnd(pl, broken ? "surrender broken - your men fight back" : why);
		}
		catch
		{
		}
		StopHandsUp(pl);
		if (_srFaded)
		{
			try
			{
				Function.Call(7639579368401305079uL, 500);
			}
			catch
			{
			}
			_srFaded = false;
		}
		RestoreRelations();
		foreach (SrMan i in _srMen)
		{
			if (!N.Exists(i.Ped) || N.IsDead(i.Ped))
			{
				continue;
			}
			if (!broken && i.Ped != _srLeader)
			{
				try
				{
					N.KeepTask(i.Ped, on: false);
					N.BlockEvents(i.Ped, on: false);
					N.ClearTasks(i.Ped);
					Function.Call(13518926983824632347uL, i.Ped, 10f, 10);
				}
				catch
				{
				}
				continue;
			}
			try
			{
				if (i.Regrouped)
				{
					Function.Call(14414461841627274642uL, i.Ped, i.Group);
					i.Regrouped = false;
				}
				N.KeepTask(i.Ped, on: false);
				N.BlockEvents(i.Ped, on: false);
				N.ClearTasks(i.Ped);
				if (broken || i.Ped == _srLeader)
				{
					N.CombatPed(i.Ped, pl);
					continue;
				}
				Function.Call(13518926983824632347uL, i.Ped, 10f, 10);
			}
			catch
			{
			}
		}
		if (broken)
		{
			EndCeasefire("surrender broken");
		}
		if (!broken)
		{
			Log.Info("surrender: EXECUTE by the leader only (" + _srLeader + ")");
		}
		_srMen.Clear();
		_srState = SrState.NoMercy;
		_srUntil = now + Cfg.SurrenderNoMercyMs;
		_srWatchAt = now;
	}

	private void SurrenderCleanup()
	{
		try
		{
			int pl = N.PlayerPed();
			try
			{
				HuvEnd(pl, "cleanup");
			}
			catch
			{
			}
			StopHandsUp(pl);
			if (_srFaded)
			{
				Function.Call(7639579368401305079uL, 500);
				_srFaded = false;
			}
			foreach (SrMan i in _srMen)
			{
				if (!N.Exists(i.Ped))
				{
					continue;
				}
				try
				{
					if (i.Regrouped)
					{
						Function.Call(14414461841627274642uL, i.Ped, i.Group);
					}
					N.KeepTask(i.Ped, on: false);
					N.BlockEvents(i.Ped, on: false);
				}
				catch
				{
				}
			}
			RestoreRelations();
			try
			{
				RestorePlayerRagdoll(pl);
			}
			catch
			{
			}
			_srMen.Clear();
			_srFromDown = false;
			_srGetUpAt = 0;
			_srState = SrState.Idle;
			if (_srPrompt != 0)
			{
				N.PromptDelete(_srPrompt);
				_srPrompt = 0;
				_srPromptShown = false;
			}
		}
		catch
		{
		}
	}

	internal uint SgOriginal(int ped)
	{
		if (ped == 0 || !_sgOrig.TryGetValue(ped, out var g))
		{
			return 0u;
		}
		return g;
	}

	internal void SgPut(int ped, string why, IEnumerable<int> crewPeds)
	{
		try
		{
			if (!SurrenderGroupCore.Enabled || ped == 0)
			{
				return;
			}
			if (HoldUpMgr != null && HoldUpMgr.ReArmBlocksGroup(ped, Now))
			{
				LogRl("rearm-sg-" + ped, 5000, ReArmGuardRule.SkipLog(ped, "captive-group move"));
				return;
			}
			bool exists = N.Exists(ped);
			bool dead = exists && N.IsDead(ped);
			int pl = N.PlayerPed();
			uint captive = CaptiveRel(pl);
			uint cur = (exists ? N.RelGroup(ped) : 0u);
			bool owned = exists && SgOwned(ped);
			if (!SurrenderGroupCore.ShouldMove(SurrenderGroupCore.Enabled, exists, dead, owned, cur, captive))
			{
				SgCrewNeutral(captive, crewPeds);
				return;
			}
			if (!_sgOrig.ContainsKey(ped))
			{
				_sgOrig[ped] = cur;
			}
			N.SetRelGroup(ped, captive);
			SgCrewNeutral(captive, crewPeds);
			Log.Info(SurrenderGroupCore.MoveLog(ped, cur, captive, why));
		}
		catch (Exception ex)
		{
			LogRl("sg-put", 5000, "[SURRENDERGRP] " + ex.Message);
		}
	}

	private void SgCrewNeutral(uint captive, IEnumerable<int> crewPeds)
	{
		if (captive == 0 || crewPeds == null)
		{
			return;
		}
		try
		{
			if (_sgNeutralFor != captive)
			{
				_sgNeutralFor = captive;
				_sgNeutralGroups.Clear();
			}
			foreach (int c in crewPeds)
			{
				if (c != 0 && N.Exists(c))
				{
					uint g = N.RelGroup(c);
					if (g != 0 && g != captive && _sgNeutralGroups.Add(g))
					{
						N.SetRel(3, captive, g);
						N.SetRel(3, g, captive);
						Log.Info("[SURRENDERGRP] crew group 0x" + g.ToString("X8") + " <-> HOSTAGE_CAPTIVE set neutral both ways (your men do not hunt the men who gave up)");
					}
				}
			}
		}
		catch
		{
		}
	}

	private bool SgOwned(int ped)
	{
		Hostage h = Find(ped);
		if (h != null)
		{
			return h.State != HostageState.Surrendered;
		}
		return false;
	}

	internal void SgRestore(int ped, string why, bool force = false)
	{
		try
		{
			if (ped == 0 || !_sgOrig.TryGetValue(ped, out var orig))
			{
				return;
			}
			bool exists = N.Exists(ped);
			bool dead = exists && N.IsDead(ped);
			bool owned = exists && SgOwned(ped);
			if (!owned || force)
			{
				uint cur = (exists ? N.RelGroup(ped) : 0u);
				uint captive = _captiveRel;
				if (SurrenderGroupCore.ShouldRestore(exists, dead, owned && !force, cur, captive, orig))
				{
					N.SetRelGroup(ped, orig);
					Log.Info(SurrenderGroupCore.RestoreLog(ped, orig, why));
				}
				_sgOrig.Remove(ped);
			}
		}
		catch
		{
		}
	}

	internal void SgPrune()
	{
		if (_sgOrig.Count == 0)
		{
			return;
		}
		List<int> gone = null;
		foreach (int p2 in _sgOrig.Keys)
		{
			bool ex = false;
			try
			{
				ex = N.Exists(p2);
			}
			catch
			{
			}
			if (!ex)
			{
				(gone ?? (gone = new List<int>())).Add(p2);
			}
		}
		if (gone == null)
		{
			return;
		}
		foreach (int p in gone)
		{
			_sgOrig.Remove(p);
		}
	}

	private static IntPtr TestStr(string s)
	{
		byte[] b = Encoding.UTF8.GetBytes(s + "\0");
		IntPtr p = Marshal.AllocHGlobal(b.Length);
		Marshal.Copy(b, 0, p, b.Length);
		return p;
	}

	private void TestCircleKey(KeyEventArgs e)
	{
		if (e.KeyData == Cfg.TestCircleCombo)
		{
			_testRequested = true;
		}
	}

	private void TestCircleTick(int now)
	{
		try
		{
			if (_testRequested)
			{
				_testRequested = false;
				TestCircleDelete("restart");
				uint ctrl = 1980406895u;
				if (_testLit == IntPtr.Zero)
				{
					_testLit = TestStr("LITERAL_STRING");
				}
				if (_testTxt == IntPtr.Zero)
				{
					_testTxt = TestStr("Hub test: tap or hold");
				}
				int p = Function.Call<int>(358456065073976345uL, Array.Empty<InputArgument>());
				Function.Call(13057390474340368984uL, p, ctrl);
				ulong vs = Function.Call<ulong>(18055593637008912569uL, new InputArgument[3]
				{
					10,
					new InputArgument((ulong)_testLit.ToInt64()),
					new InputArgument((ulong)_testTxt.ToInt64())
				});
				Function.Call(6759949783219178967uL, p, new InputArgument(vs));
				Function.Call(9948368908310482209uL, p, true);
				Function.Call(8151896636996482542uL, p, true);
				Function.Call(10666561710547102587uL, p, Math.Max(250, Cfg.CycleHoldMs));
				Function.Call(17846118901816678585uL, p);
				_testPrompt = p;
				_testUntil = now + 20000;
				_testDownAt = 0;
				_testNextLog = now;
				_testPressedLogged = false;
				bool valid2 = Function.Call<bool>(3779762517737572777uL, new InputArgument[1] { p });
				Log.Info("HUB HOLD TEST: created standalone hold prompt on G handle=" + p + " valid=" + valid2 + " for 20 s. Look bottom-right; tap G, then hold G until the ring fills.");
			}
			if (_testPrompt == 0)
			{
				return;
			}
			int num;
			if (!N.ControlPressed(1980406895u))
			{
				num = (N.DisabledPressed(1980406895u) ? 1 : 0);
				if (num == 0)
				{
					goto IL_0264;
				}
			}
			else
			{
				num = 1;
			}
			if (_testDownAt == 0)
			{
				_testDownAt = now;
			}
			goto IL_0264;
			IL_0264:
			if (num == 0 && _testDownAt != 0)
			{
				int held = now - _testDownAt;
				Log.Info("HUB HOLD TEST: G released after " + held + " ms (" + ((held <= 250) ? "tap" : "hold") + ")");
				_testDownAt = 0;
			}
			if (Function.Call<bool>(16210248389230528023uL, new InputArgument[1] { _testPrompt }))
			{
				Log.Info("HUB HOLD TEST: native ring COMPLETED after " + ((_testDownAt == 0) ? (-1) : (now - _testDownAt)) + " ms of holding G (set " + Math.Max(250, Cfg.CycleHoldMs) + " ms) - native hold mode works");
				Function.Call(15883164404825607909uL, _testPrompt);
			}
			if (now >= _testNextLog)
			{
				_testNextLog = now + 1000;
				bool valid = Function.Call<bool>(3779762517737572777uL, new InputArgument[1] { _testPrompt });
				bool active = Function.Call<bool>(6083857518828614095uL, new InputArgument[1] { _testPrompt });
				bool enabled = Function.Call<bool>(937010267572371240uL, new InputArgument[1] { _testPrompt });
				Log.Info("TEST CIRCLE: t=" + (20000 - (_testUntil - now)) + "ms valid=" + valid + " active=" + active + " enabled=" + enabled);
			}
			if (now >= _testUntil)
			{
				TestCircleDelete("20 s up");
			}
		}
		catch (Exception ex)
		{
			Log.Error("TEST CIRCLE: " + ex.GetType().Name + " " + ex.Message);
			_testPrompt = 0;
		}
	}

	private void TestCircleDelete(string why)
	{
		if (_testPrompt != 0)
		{
			try
			{
				Function.Call(66965263061602137uL, _testPrompt);
			}
			catch
			{
			}
			Log.Info("TEST CIRCLE: removed (" + why + ")");
			_testPrompt = 0;
		}
	}

	internal void WritheArm(int ped, string body, bool cant, bool lying, bool rag, bool writhe)
	{
		try
		{
			if (_writheArmed.Contains(ped))
			{
				if (!_writheTied.Contains(ped) && (N.IsHogtied(ped) || N.IsBeingHogtied(ped)))
				{
					_writheTied.Add(ped);
					Log.Info(WritheCore.TiedLine(ped));
				}
				return;
			}
			bool hog = false;
			bool being = false;
			bool carried = false;
			bool dead = false;
			try
			{
				hog = N.IsHogtied(ped);
				being = N.IsBeingHogtied(ped);
				carried = N.IsCarriedByAnyone(ped);
				dead = N.IsDead(ped) || N.DeadNpc(ped);
			}
			catch
			{
			}
			if (!WritheCore.ShouldArm(WritheCore.HogtieEnabled, body, writhe, rag, cant, lying, hog, being, carried, dead, alreadyArmed: false))
			{
				return;
			}
			if (_writheArmed.Count > 256)
			{
				_writheArmed.Clear();
				_writheTied.Clear();
			}
			_writheArmed.Add(ped);
			try
			{
				N.SetLassoHogtieFlag(ped, 0, value: true);
			}
			catch
			{
			}
			int st = 0;
			try
			{
				st = N.CarriableState(ped);
			}
			catch
			{
			}
			float d = -1f;
			try
			{
				int pl = N.PlayerPed();
				if (pl != 0)
				{
					d = DistTo(ped, N.Coords(pl));
				}
			}
			catch
			{
			}
			Log.Info(WritheCore.ArmedLine(ped, body, st, writhe, rag, d));
		}
		catch (Exception ex)
		{
			Log.Dbg("writhe arm: " + ex.Message);
		}
	}

	internal void WritheWithheldNote(int ped, bool outCold)
	{
		try
		{
			if (!WritheCore.CloseTalkLog || !outCold || _writheWithheldLogged.Contains(ped))
			{
				return;
			}
			string bs = WoundsBody(ped);
			if (!WritheCore.IsWritheWord(bs))
			{
				return;
			}
			int ks = N.TaskStatus(ped, 17943510727269112360uL);
			if (ks == 8)
			{
				if (_writheWithheldLogged.Count > 256)
				{
					_writheWithheldLogged.Clear();
				}
				_writheWithheldLogged.Add(ped);
				Log.Info(WritheCore.WithheldLine(ped, bs, ks));
			}
		}
		catch
		{
		}
	}

	internal string WritheHook(string arg)
	{
		bool judge = (arg ?? "").Trim().ToLowerInvariant() == "judge";
		int pl = 0;
		try
		{
			pl = N.PlayerPed();
		}
		catch
		{
		}
		StringBuilder sb = new StringBuilder();
		int best = 0;
		float bestD = 1E+09f;
		bool anyNear = false;
		bool armed = false;
		bool nearIn = false;
		if (pl != 0)
		{
			Vector3 pp = N.Coords(pl);
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped pe in allPeds)
			{
				try
				{
					if (pe == null)
					{
						continue;
					}
					int p = pe.Handle;
					if (p != 0 && p != pl && N.Exists(p) && !N.IsDead(p))
					{
						float d = DistTo(p, pp);
						if (!(d > 6f) && WritheCore.IsWritheWord(WoundsBody(p)) && d < bestD)
						{
							bestD = d;
							best = p;
						}
					}
				}
				catch
				{
				}
			}
		}
		if (best != 0)
		{
			anyNear = true;
			armed = _writheArmed.Contains(best);
			nearIn = bestD <= 2.6f;
			string bs = WoundsBody(best);
			int st = 0;
			try
			{
				st = N.CarriableState(best);
			}
			catch
			{
			}
			sb.Append("\n  ped " + best + " Wounds='" + bs + "' writhe=" + N.IsPedInWrithe(best) + " ragdoll=" + N.IsRagdoll(best) + " hogtied=" + N.IsHogtied(best) + " carriable=" + st + " armed=" + armed + " dist=" + bestD.ToString("0.0", CultureInfo.InvariantCulture) + " m");
		}
		string text = WritheCore.Verdict(WritheCore.HogtieEnabled, judge, anyNear, armed, nearIn, tiedAfterArm: false, _writheArmed.Count, _writheTied.Count) + sb;
		Log.Info(text.Replace("\n", " |"));
		return text;
	}
}
