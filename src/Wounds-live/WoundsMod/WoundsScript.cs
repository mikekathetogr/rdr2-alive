using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;
using WoundsMod.Api;

namespace WoundsMod;

public sealed partial class WoundsScript : Script
{
	private sealed class BlastUndo0969
	{
		public int SentAt;

		public int Tries;

		public int StartAt;

		public BlastRule0969.Band Band;
	}

	private sealed class BvTest
	{
		public int Ped;

		public int StartAt;

		public List<Wound> Ws = new List<Wound>();
	}

	private sealed class DlTest
	{
		public int Ped;

		public int StartAt;

		public int Fired;

		public int LastEventAt;

		public int HitSeen;

		public int Hp0;

		public int Wounds0;

		public int Dmg;

		public string Case;

		public string Variant;

		public bool Scripted;

		public bool Judged;

		public int[] Offsets;

		public bool BaseLogged;
	}

	private sealed class BsTest
	{
		public int Ped;

		public int StartAt;

		public int HitAt;

		public HeadBrainRule0956.Verdict V;

		public float Miss;
	}

	private sealed class KlSeen
	{
		public List<uint> Guns = new List<uint>();

		public int DeadAt;

		public int ReleasedAt;

		public int Stabs;

		public bool Released;

		public bool Dropped;

		public bool Logged;

		public bool YouBlade;

		public bool MissionAtDeath;
	}

	private sealed class KoPunchRun
	{
		public int Ped;

		public int Hits;

		public int NextHitAt;

		public int FlinchedAt;

		public int LastHitAt;

		public int KoAtHit;

		public int Phase;

		public int OrdersAtStart;

		public int FailsAtStart;

		public int UpSince;

		public int LongestUp;

		public int StartedAt;

		public string Mode;

		public bool Flinch;

		public bool Down3;

		public bool Rag3;

		public bool Ko3;

		public bool Up3;

		public string Raw3 = "?";

		public float Dmg;
	}

	private sealed class LrTest
	{
		public int Ped;

		public int StartAt;

		public int ReviveAt;
	}

	private sealed class SeTest
	{
		public int Ped;

		public int StartAt;

		public int Wipes0;

		public int Paints0;

		public int Err0;

		public float ExitScale;

		public string ExitName;
	}

	private enum TonicKind
	{
		None,
		Painkiller,
		Whiskey,
		Stamina,
		Adrenaline,
		Medicine
	}

	private sealed class TonicItem
	{
		public uint Hash;

		public string Name;

		public TonicKind Kind;

		public int Last;
	}

	private sealed class Org
	{
		public int Ped;

		public int Stabs;

		public int AdrStart;

		public int AdrEnd;

		public int CrashEnd;

		public float MindMult = 1f;

		public bool MindKnown;

		public string Name = "";

		public string Temper = "";

		public float Aggr = 50f;

		public float Hate;

		public float Fear;

		public int Stage = -1;

		public bool Down;

		public bool Unconscious;

		public bool CarryKo;

		public string DownWhy = "";

		public string UncWhy = "";

		public int NextDownMs;

		public int NextKoMs;

		public int LastStumbleMs;

		public float DrunkSet = -1f;

		public string LocoSet = "";

		public int AccBase = -1;

		public int AccSet = -1;

		public int RateSet = -1;

		public string Behaviour = "";

		public string PendingDeath;

		public bool NeedsCare;

		public int LastShotMs;

		public int LimbDownUntil;

		public int Shots;

		public int TorsoTracks;

		public bool PainOff;

		public int SinkAt;

		public bool SinkStumbled;

		public bool SinkKneeled;

		public bool SinkDone;
	}

	private sealed class Mind
	{
		public float Aggr = 50f;

		public float Hate;

		public float Fear;

		public string Temper = "";
	}

	private struct Snap
	{
		public int Hp;

		public bool Dead;

		public int SeenMs;
	}

	private struct HitEvidence
	{
		public int Damager;

		public uint Weapon;

		public int Bone;

		public DamageKind Kind;
	}

	private sealed class ActionRun
	{
		public Patient P;

		public bool Self;

		public List<TreatOption> Queue;

		public int Index;

		public int StepEnds;

		public int StepStart;

		public Vector3 StartPos;

		public string Dict;

		public string Anim;

		public bool AnimStarted;

		public int AnimDeadline;

		public string DefDict;

		public string DefAnim;

		public int Flags = 1;

		public string EndAnim;

		public int EndAt = int.MaxValue;

		public bool EndPlayed;

		public int VerifyAt;

		public readonly HashSet<string> Dicts = new HashSet<string>();

		public string PatientDict;

		public string PatientAnim;

		public bool PatientStarted;

		public TreatOption Current
		{
			get
			{
				if (Index >= Queue.Count)
				{
					return null;
				}
				return Queue[Index];
			}
		}
	}

	private sealed class HogtieJob
	{
		public int Ped;

		public int VerifyAt;

		public int Retries;

		public bool PausedByUs;
	}

	private sealed class HitRec
	{
		public int Ped;

		public uint Model;

		public int Ms;

		public DateTime Time;

		public uint Weapon;

		public bool Blunt;

		public Patient P;

		public readonly List<Wound> Added = new List<Wound>();

		public CaliberProfile Profile;

		public bool Reconciled;

		public string Summary = "";
	}

	private sealed class Lfd
	{
		public int Ped;

		public Patient P;

		public int Since;

		public int DecideAt;

		public int Hp;

		public int NextKeepDown;

		public int ExtraBlows;

		public int Rounds;

		public string Why;
	}

	private sealed class Hole
	{
		public int Zone;

		public float U;

		public float V;

		public float Rot;

		public float Scale;

		public string Name;
	}

	private sealed class BluntKo
	{
		public int Ped;

		public int Until;

		public int NextReset;

		public string Why;

		public int Restarts;

		public int KoReissues;

		public bool KoFallbackLogged;

		public int KeepDownN;

		public int KeepDownAt;

		public int KoFallbackAt;

		public int AppliedAt;

		public KoRec Sk = new KoRec();
	}

	internal sealed class Shop
	{
		public string Name;

		public Vector3 Pos;

		public bool Doctor;
	}

	internal sealed class Dressing
	{
		public int Obj;

		public int Ped;

		public Wound W;

		public TreatKind Kind;

		public int DeadAt;

		public string Model = "";

		public int Bone;

		public int BornAt;
	}

	internal sealed class PendingDressing
	{
		public int Ped;

		public Wound W;

		public TreatKind Kind;

		public List<string> Models;

		public int Idx;

		public uint Hash;

		public int Until;
	}

	internal struct TreatSnap
	{
		public bool B;

		public bool T;

		public bool S;

		public bool Sp;
	}

	private sealed class FxSpec
	{
		public string Dict;

		public string Name;

		public bool Loop;

		public uint DictHash;

		public int Fails;
	}

	private sealed class FxChain
	{
		public readonly List<FxSpec> Specs = new List<FxSpec>();

		public int Idx;

		public bool Dead;

		public string Src = "";

		public FxSpec Cur
		{
			get
			{
				if (Dead || Idx >= Specs.Count)
				{
					return null;
				}
				return Specs[Idx];
			}
		}
	}

	private sealed class Spurter
	{
		public int Ped;

		public Patient P;

		public Wound W;

		public int NextBeat;

		public int LoopHandle;

		public int LoopStopAt;

		public bool Keep;
	}

	private sealed class Dripper
	{
		public int Ped;

		public Wound W;

		public int Handle;

		public int DeadAt;

		public bool Keep;
	}

	private sealed class BleedSpot
	{
		public int Ped;

		public float LX;

		public float LY;

		public float LZ;

		public bool HasLast;

		public float Acc;

		public float PX;

		public float PY;

		public bool HasPool;

		public float PoolLost;

		public float PoolBloodAt;

		public float PoolSize;

		public float SX;

		public float SY;

		public float SZ;

		public int DeadAt;

		public bool Keep;

		public float LastExt;

		public bool Flip;
	}

	private struct Cand
	{
		public int Ped;

		public Patient P;

		public Wound W;

		public float D2;

		public float Bleed;
	}

	private sealed class Held
	{
		public int Ped;

		public int Since;

		public int DeadSince;

		public int FarSince;
	}

	private sealed class CorpseRec
	{
		public Patient P;

		public Vector3 Pos;

		public int KeptAt;

		public int GoneSeenAt;
	}

	private sealed class DocCase
	{
		public Patient P;

		public string Doc;

		public int DoneAt;

		public int Fee;
	}

	private sealed class PostureRun
	{
		public int Ped;

		public string Set;

		public string Kind;

		public int StartAt;

		public int EndAt;

		public Patient P;

		public string KillCause;

		public bool Flaccid;

		public int FlaccidUntil;

		public int Restarts;

		public bool Checked;
	}

	private sealed class LastBlunt
	{
		public float Force;

		public string Kind;

		public bool Head;

		public int At;

		public int By;

		public int Seq;
	}

	private sealed class HealJob
	{
		public int Healer;

		public int Patient;

		public string Kind;

		public float Skill;

		public float Eff;

		public int StartAt;

		public int EndAt;

		public bool AnimOn;

		public int AnimTryUntil;
	}

	private sealed class GdGun
	{
		public int H;

		public uint Model;

		public float D;

		public Vector3 P;

		public bool Portable;

		public bool PickupObj;

		public bool Mission;

		public bool Attached;

		public bool Visible;

		public bool Static;

		public float ToBody = -1f;

		public int BodyPed;
	}

	private sealed class GdBody
	{
		public int Ped;

		public float D;

		public Vector3 P;

		public string Kind;

		public string Info;

		public int Group;

		public int Page;
	}

	private sealed class FallPending
	{
		public int Ped;

		public float V;

		public FallZone Zone;

		public float Drop;

		public int At;
	}

	private sealed class DdSeen
	{
		public uint Gun;

		public int SeenAt;

		public int EmptyAt;

		public bool YouHad;
	}

	private sealed class GravDrip
	{
		public int Ped;

		public Wound W;

		public GravityDripRule.State State;

		public float X;

		public float Y;

		public float Z;

		public float Vx;

		public float Vy;

		public float Vz;

		public int Handle;

		public int Probe;

		public int Stains;

		public float DistSinceStain;

		public int LastZone = -1;

		public bool BleedEnded;

		public bool Keep;

		public int Lod;

		public int LastMs;
	}

	private sealed class KoDiagWin
	{
		public int Ped;

		public int Order;

		public int Start;

		public int Idx;

		public int[] Offs;
	}

	private sealed class KoRetry
	{
		public int Fails;

		public int LastAt;

		public bool GaveUp;
	}

	private sealed class SeRec
	{
		public Hole H;

		public int ExitDue = -1;
	}

	private sealed class SeJob
	{
		public int Ped;

		public int Zone;

		public int Due;

		public int Pass;
	}

	private sealed class DlUndo0958
	{
		public int SentAt;

		public int Tries;

		public int StartAt;
	}

	private sealed class DgSeen
	{
		public uint Gun;

		public int DeadAt;

		public bool Tried;
	}

	private sealed class Finish
	{
		public int Frames;

		public int Killer;

		public bool Forced;

		public bool KoCleared;
	}

	private const ulong NAT_IS_EXPLOSION_IN_SPHERE_0969 = 15433229296854678416uL;

	private const ulong NAT_SET_RAGDOLL_BLOCKING_FLAGS_0969 = 2767847656522943876uL;

	private const ulong NAT_CLEAR_RAGDOLL_BLOCKING_FLAGS_0969 = 15595138813470444107uL;

	private readonly Dictionary<int, BlastUndo0969> _blastUndo0969 = new Dictionary<int, BlastUndo0969>();

	private readonly Dictionary<int, int> _blastAt0969 = new Dictionary<int, int>();

	private readonly HashSet<int> _blastBlock0969 = new HashSet<int>();

	private readonly Random _blastRng0969 = new Random();

	private int _blastBlockNext0969;

	private bool _blastBlockLogged0969;

	internal int BlastHits0969;

	internal int BlastUndone0969;

	internal int BlastFallbacks0969;

	private BvTest _bvTest;

	private const int BvJudgeMs = 9000;

	private readonly List<(int ped, Hole hole, int due)> _chestPending = new List<(int, Hole, int)>();

	private int _chestPainted09977;

	private int _ctlLiveCalls = -1;

	private int _ctlLiveAt;

	private int _dgtPed;

	private int _dgtAt;

	private uint _dgtGun;

	private int _dnkPed;

	private int _dnkAt;

	private DlTest _dlTest;

	private const int DlJudgeAfterMs = 3500;

	private const int DlTimeoutMs = 120000;

	private const int DlFirstShotMs = 600;

	private const int DlDefaultDmg = 40;

	private int _drSkipped09974;

	private int _drSanityDeleted09974;

	private int _drBadBone09974;

	private string _drLastReason09974 = "";

	private bool _drOffLogged09974;

	private readonly Queue<string> _drDimQueue09974 = new Queue<string>();

	private readonly List<string> _drDimResults09974 = new List<string>();

	private string _drDimCur09974;

	private uint _drDimHash09974;

	private int _drDimUntil09974;

	internal bool _drFlatFound09974;

	private const uint Unarmed09971 = 2725352035u;

	private readonly Dictionary<int, int> _lyingSince71 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _linkAt71 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _blockAt71 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _knifeReal71 = new Dictionary<int, int>();

	private int _gcNextTick71;

	private int _gcBlocked71;

	private int _gcExecutes71;

	private int _gcLastPed71;

	private int _gcLastExecPed71;

	private int _gcLastBlockAt71;

	private int _gcLastExecAt71;

	private int _gb73Count;

	private int _gb73LastVictim;

	private int _gb73LastAt;

	private int _gb73Whips;

	private string _gb73LastWhy = "";

	private bool _gb73LastPlayer;

	private BsTest _bsTest;

	private const int BsJudgeAfterMs = 3500;

	private const int BsTimeoutMs = 120000;

	private ActionRun _hcRun;

	private bool _hcKeyArmed;

	private bool _hcMoveArmed;

	private int _hcStart;

	private string _hcDict;

	private string _hcAnim;

	private int _hcVerifyAt;

	private int _hcVerifyN;

	private int _hcCancels;

	private static readonly uint[] HcMoveCtrls = new uint[6]
	{
		CtrlWatch.J("INPUT_MOVE_UP_ONLY"),
		CtrlWatch.J("INPUT_MOVE_DOWN_ONLY"),
		CtrlWatch.J("INPUT_MOVE_LEFT_ONLY"),
		CtrlWatch.J("INPUT_MOVE_RIGHT_ONLY"),
		CtrlWatch.J("INPUT_SPRINT"),
		CtrlWatch.J("INPUT_JUMP")
	};

	private static readonly uint HcWhistle = CtrlWatch.J("INPUT_WHISTLE");

	private readonly Dictionary<int, int> _nsNext09981 = new Dictionary<int, int>();

	private int _hubNext;

	private bool _hubDownLogged;

	private readonly List<int> _hubKo = new List<int>();

	private readonly List<int> _hubCare = new List<int>();

	private readonly List<int> _hubHealer = new List<int>();

	private readonly Dictionary<int, KlSeen> _kl = new Dictionary<int, KlSeen>();

	private readonly HashSet<int> _klFlagged = new HashSet<int>();

	private int _klAt;

	private int _klReleases;

	private int _klDrops;

	private int _klDiag;

	private int _kltPed;

	private int _kltAt;

	private int _kltGuns;

	private KoPunchRun _kop;

	private int _kofailCount;

	private int _gunActAt09979;

	private bool _gunActSeen09979;

	private int _pollBullets09979;

	private readonly Dictionary<int, List<Hole>> _torsoHoles09979 = new Dictionary<int, List<Hole>>();

	private readonly Dictionary<int, int> _topDue09979 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _topLast09979 = new Dictionary<int, int>();

	private readonly HashSet<int> _torsoPack09979 = new HashSet<int>();

	private int _topRepaints09979;

	private int _packSkipped09979;

	private int _sweepNext09979;

	private int _sweepDeleted09979;

	private HashSet<uint> _dressModels09979;

	private LrTest _lrTest;

	private const int LrJudgeAfterMs = 2200;

	private const int LrTimeoutMs = 20000;

	private const int LrRollDelayMs = 800;

	private int _pkoAt;

	private readonly PotionRule0970.State _pot0970 = new PotionRule0970.State();

	private int _potClockAt0970 = int.MinValue;

	private long _potClock0970 = -1L;

	private bool _potNoClockLogged0970;

	private int _potLogAt0970;

	private bool _rfWatch;

	private int _rfSeenRespawn;

	private int _rfSkips0;

	private SeTest _seTest;

	private const int SeTestJudgeMs = 1800;

	private int _tsPed;

	private readonly List<TonicItem> _tonicItems = new List<TonicItem>();

	private int _tonicPollAt;

	private bool _tonicsReady;

	private int _painUntil;

	private float _painMask;

	private int _whiskeyBleedUntil;

	private float _whiskeyBleedMult = 1f;

	private int _staminaResistUntil;

	private int _adrenUpUntil;

	private int _adrenCrashUntil;

	private bool _adrenCrashLogged;

	private readonly List<string> _tonicUnmapped = new List<string>();

	private readonly Dictionary<int, int> _bulletHitAt09976 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _staggerSkipLog09976 = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _whipKillAt09976 = new Dictionary<int, int>();

	private readonly Dictionary<int, Org> _org = new Dictionary<int, Org>();

	private Rules _orgRules;

	private Config _orgRulesCfg;

	private readonly Random _orgRng = new Random();

	private int _orgPinLogged;

	private bool _orgBanner;

	private readonly HashSet<int> _noCrit = new HashSet<int>();

	private readonly Dictionary<int, int> _origMax = new Dictionary<int, int>();

	private int _noCritLogged = -999999;

	private readonly HashSet<int> _pinReleased = new HashSet<int>();

	private readonly HashSet<int> _shotBlock = new HashSet<int>();

	private int _shotBlockLogged = -999999;

	private readonly Dictionary<int, HashSet<string>> _decalsDone = new Dictionary<int, HashSet<string>>();

	private volatile Dictionary<string, Mind> _minds;

	private DateTime _mindsStamp = DateTime.MinValue;

	private int _mindsNextCheck;

	private int _mindsLoading;

	private static readonly string[] MindPeopleKeys = new string[4] { "Name", "Fear", "Grudge", "Temper" };

	private static readonly string[] MindNemKeys = new string[4] { "Name", "Fear", "Hate", "Aggression" };

	internal Config Cfg;

	internal readonly Dictionary<int, Patient> Patients = new Dictionary<int, Patient>();

	internal Supplies Sup = new Supplies();

	private string _dir = ".";

	private bool _killed;

	private bool _init;

	private bool _wasLoading;

	private bool _playerWasDead;

	private int _nextLogic;

	private int _lastLogic;

	private int _errors;

	private int _frame;

	private int _player;

	private int _nextClockRead;

	private int _lastShotMs = -100000;

	private float _msPerGameMin = 2000f;

	private uint _evDamaged;

	private uint _evLoot;

	private readonly HashSet<uint> _skipWeapons = new HashSet<uint>();

	private readonly Dictionary<int, int> _lastHitFrame = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _lastEventHitMs = new Dictionary<int, int>();

	private int _nextPoll;

	private int _evReadFails;

	private int _evReadOk;

	private int _nextEvFailLog;

	private readonly Dictionary<int, Snap> _snap = new Dictionary<int, Snap>();

	private readonly Queue<KeyEventArgs> _keys = new Queue<KeyEventArgs>();

	private readonly List<KeyValuePair<int, float>> _moveCaps = new List<KeyValuePair<int, float>>();

	private readonly HashSet<int> _lootedRecently = new HashSet<int>();

	private int _lootCount;

	private bool _fxPoor;

	private bool _fxShake;

	private int _pMainR;

	private int _pMainF;

	private int _pNextF;

	private int _pNextR;

	private int _pWheel;

	private bool _mainBlocked;

	private int _pMainAlt;

	private bool _pReg;

	private bool _pFail;

	private bool _pNeedReset;

	private uint _cR;

	private uint _cF;

	private uint _cAlt;

	private uint _cScrollN;

	private uint _cScrollP;

	private uint _cReload;

	private int _reloadLeftLog;

	private uint _cJump;

	private uint _cMelee;

	private uint _cMeleeAlt;

	private IntPtr _lit = IntPtr.Zero;

	private readonly Dictionary<string, IntPtr> _pStr = new Dictionary<string, IntPtr>();

	private readonly Dictionary<int, string> _pText = new Dictionary<int, string>();

	private readonly HashSet<int> _pVisible = new HashSet<int>();

	private int _pMain;

	private int _pNext;

	private int _pKey = int.MinValue;

	private int _probeKey = int.MinValue;

	private int _probeFrame;

	private int _nextPromptScan;

	private int _pMainDebounceAt;

	private int _nextNearbyScan;

	private int _nearbyPed;

	private int _listTimeoutAt;

	private int _hudUntil;

	private bool _waitRelease;

	private uint _waitCtrl;

	private readonly HashSet<int> _hostages = new HashSet<int>();

	private bool _hostageSubscribed;

	private int _nextHostageTry;

	private int _group;

	private readonly PromptDraw _draw = new PromptDraw("Wounds");

	private uint _cContextX;

	private uint _cContextB;

	private uint _cWhistle;

	private readonly Dictionary<int, int> _pGroup = new Dictionary<int, int>();

	private int _lastGroupLogKey = int.MinValue;

	private int _holdStart;

	private bool _holdFired;

	private TextElement _ptxt;

	private string _probeText;

	private string _hideWhy;

	private ActionRun _action;

	private Patient _nearPatient;

	private bool _menuOpen;

	private bool _hudOpen;

	private Patient _menuTarget;

	private bool _menuSelf;

	private List<TreatOption> _menuItems = new List<TreatOption>();

	private string _lastMenuSig = "";

	private int _cursor;

	private readonly List<HogtieJob> _hogties = new List<HogtieJob>();

	private int _extResets;

	private int _extResetLogged = -999999;

	private readonly Dictionary<int, Patient> _corpses = new Dictionary<int, Patient>();

	private int _fbPrompt;

	private int _fbSince;

	private bool _fbLogged;

	private int _selfOkAt = int.MinValue;

	private readonly List<HitRec> _hitLog = new List<HitRec>();

	private readonly Dictionary<int, KeyValuePair<uint, int>> _lastHitWeapon = new Dictionary<int, KeyValuePair<uint, int>>();

	private readonly Dictionary<int, DamageKind> _lastKind = new Dictionary<int, DamageKind>();

	private readonly Dictionary<int, int> _headBlows = new Dictionary<int, int>();

	private readonly Dictionary<int, FistState> _fist = new Dictionary<int, FistState>();

	private readonly Dictionary<int, int> _koBlows = new Dictionary<int, int>();

	private int _talkTgtScanAt;

	private int _talkTgt;

	private readonly Dictionary<int, int> _bluntAt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _bluntRevives = new Dictionary<int, int>();

	private string _xrayPath;

	private DateTime _xrayStamp = DateTime.MinValue;

	private int _xrayLastId = -1;

	private readonly HashSet<string> _xraySeen = new HashSet<string>();

	private int _nextXray;

	private int _xrayFails;

	private bool _satchelLogged;

	private readonly ConcurrentQueue<Dictionary<string, object>> _xrayQ = new ConcurrentQueue<Dictionary<string, object>>();

	private int _xrayLoading;

	private readonly Dictionary<TreatKind, uint[]> _satchelItems = new Dictionary<TreatKind, uint[]>();

	private readonly Dictionary<int, Lfd> _lfd = new Dictionary<int, Lfd>();

	private readonly Random _lfdRng = new Random();

	private readonly Dictionary<int, int> _horseHitAt = new Dictionary<int, int>();

	private Ped[] _horseScan;

	private int _horseScanAt;

	private int _lastPlayerHp = -1;

	private int _playerHpWriteAt;

	private float _playerDrainCarry;

	private int _tonicUntil;

	private int _overlayBlockedSeen = -100000;

	private Func<bool> _downedIsDowned;

	private int _downedNextTry;

	private bool _downedLogged;

	private int _handoffAt;

	private int _handoffCount;

	private float _regenSet = -1f;

	private int _aiDmgAt;

	private int _regenAssertAt;

	private string _regenWhy = "";

	private int _downedSeenAt = -100000;

	private bool _topUpDone;

	private readonly Dictionary<int, List<Hole>> _holes = new Dictionary<int, List<Hole>>();

	private readonly Dictionary<int, int> _holeDue = new Dictionary<int, int>();

	private readonly HashSet<int> _holeZonesDirty = new HashSet<int>();

	private readonly Dictionary<int, BluntKo> _bluntKo = new Dictionary<int, BluntKo>();

	private uint _unarmedHash;

	private int _meleeGuardLogged = -999999;

	private int _chokePed;

	private int _chokeLogged = -999999;

	private bool _chokeOpen;

	private readonly Dictionary<int, int> _wanderAfterKo = new Dictionary<int, int>();

	private List<Shop> _shops;

	private Shop _shopHere;

	private int _shopNextScan;

	private int _pShop;

	private bool _pShopShown;

	private string _pShopText;

	private int _shopIdx;

	private int _shopHoldStart;

	private bool _shopHoldFired;

	private int _shopTextAt;

	private static readonly TreatKind[] DoctorItems = new TreatKind[6]
	{
		TreatKind.Bandage,
		TreatKind.Tourniquet,
		TreatKind.Splint,
		TreatKind.ChestSeal,
		TreatKind.Disinfect,
		TreatKind.Stimulant
	};

	private static readonly TreatKind[] StoreItems = new TreatKind[3]
	{
		TreatKind.Bandage,
		TreatKind.Disinfect,
		TreatKind.Stimulant
	};

	private int _debtCents = -1;

	private int _debtReadAt = -999999;

	private Ped[] _poolPeds = new Ped[0];

	private int _poolAt = -999999;

	private readonly List<int> _near = new List<int>(128);

	private readonly List<bool> _nearHuman = new List<bool>(128);

	private readonly List<float> _nearD2 = new List<float>(128);

	private readonly HashSet<int> _nearSet = new HashSet<int>();

	private readonly HashSet<int> _flagsDone = new HashSet<int>();

	private readonly HashSet<int> _pollSeen = new HashSet<int>();

	private int _nextPin;

	private int _nextFlagReassert;

	private int _perfLogged = -999999;

	private int _scanCount;

	private int _scanNatives;

	private readonly Dictionary<uint, bool> _bladeCache = new Dictionary<uint, bool>();

	private readonly List<Dressing> _dressings = new List<Dressing>();

	private readonly List<PendingDressing> _dressPending = new List<PendingDressing>();

	private int _dressNextScan;

	private readonly HashSet<string> _dressDimsLogged = new HashSet<string>();

	private const ulong IS_MODEL_IN_CDIMAGE = 15488924579894460302uL;

	private const ulong IS_MODEL_VALID = 4119823400291471100uL;

	private const ulong REQUEST_MODEL = 18025937035260787760uL;

	private const ulong HAS_MODEL_LOADED = 1334113017693327798uL;

	private const ulong SET_MODEL_AS_NO_LONGER_NEEDED = 5393464045162287002uL;

	private const ulong CREATE_OBJECT = 5808896370743568450uL;

	private const ulong ATTACH_ENTITY_TO_ENTITY = 7753999234533660383uL;

	private const ulong SET_ENTITY_COLLISION = 17757554831067003788uL;

	private const ulong DELETE_OBJECT = 10599525353701687907uL;

	private const ulong SET_ENTITY_AS_MISSION_ENTITY = 15859921452270508142uL;

	private const ulong DOES_ENTITY_EXIST = 15288549665617679991uL;

	private const ulong GET_PED_BONE_INDEX = 4558360841545231921uL;

	private const ulong GET_PED_BONE_COORDS = 1711508347870014286uL;

	private const ulong GET_MODEL_DIMENSIONS = 15904705994451888103uL;

	private const ulong CLEAR_PED_BLOOD_DAMAGE_BY_ZONE = 6261049720308292084uL;

	private const ulong P_REQUEST_NAMED = 17488098833707388559uL;

	private const ulong P_HAS_NAMED = 7330579204619695574uL;

	private const ulong P_USE_ASSET = 11605125877569215762uL;

	private const ulong P_NL_AT_COORD = 3350888623128741804uL;

	private const ulong P_L_AT_COORD = 13416934117863480634uL;

	private const ulong P_L_ON_BONE = 15256628492725114345uL;

	private const ulong P_STOP_LOOPED = 2492477660698710843uL;

	private const ulong P_REMOVE = 5014081940224575785uL;

	private const ulong P_EXISTS = 11373189902438534954uL;

	private const ulong P_LOOPED_SCALE = 1918001336030368695uL;

	private const ulong B_TRAIL_SPLAT = 17718388752744078637uL;

	private const ulong B_POOL2 = 17800523184658439274uL;

	private const ulong B_POOLS_FOR_PED = 16126982252107917631uL;

	private const ulong B_POOL_SIMPLE = 18027571176963919183uL;

	private const ulong B_APPLY_BLOOD = 17225521098971257615uL;

	private const ulong B_DAMAGE_PACK = 5106960513763051839uL;

	private const ulong B_GROUND_Z = 2664515142838723633uL;

	private const ulong B_ON_SCREEN = 7006499128492128287uL;

	private const ulong B_FORWARD = 2599379355141446551uL;

	private FxChain _fxSpurt;

	private FxChain _fxDrip;

	private string _fxSpurtSrc;

	private string _fxDripSrc;

	private readonly Dictionary<string, int> _ptfxReq = new Dictionary<string, int>();

	private readonly List<Spurter> _spurters = new List<Spurter>(8);

	private readonly List<Dripper> _drippers = new List<Dripper>(8);

	private readonly Dictionary<int, BleedSpot> _spots = new Dictionary<int, BleedSpot>();

	private readonly List<Cand> _cSp = new List<Cand>(32);

	private readonly List<Cand> _cDr = new List<Cand>(32);

	private readonly List<Cand> _cSpot = new List<Cand>(64);

	private readonly List<int> _tmpKeys = new List<int>(16);

	private readonly Dictionary<int, bool> _onScreen = new Dictionary<int, bool>();

	private int _bScanAt;

	private int _bTrailAt;

	private int _bPoolAt;

	private int _bSoakAt;

	private int _bErr;

	private int _bErrLogAt;

	private bool _bOff;

	private bool _bWasOn;

	private static readonly Comparison<Cand> ByD2 = (Cand a, Cand b) => a.D2.CompareTo(b.D2);

	private readonly HashSet<string> _fxOkLogged = new HashSet<string>();

	private bool _trailLogged;

	private bool _poolLogged;

	private int _fxReadyAt;

	private bool _fxReadyVal;

	private FxChain _fxReadyChain;

	private readonly Dictionary<int, Held> _held = new Dictionary<int, Held>();

	private readonly List<int> _holdTmp = new List<int>();

	private readonly List<KeyValuePair<float, Patient>> _holdCand = new List<KeyValuePair<float, Patient>>();

	private int _nextHold;

	private static readonly Comparison<KeyValuePair<float, Patient>> HoldByDist = (KeyValuePair<float, Patient> a, KeyValuePair<float, Patient> b) => a.Key.CompareTo(b.Key);

	private const ulong CLEAR_LAST_DAMAGE_ENTITY = 13481996613686590735uL;

	private const ulong CLEAR_LAST_DAMAGE_BONE = 10301623148778549275uL;

	private const ulong CLEAR_LAST_WEAPON_DAMAGE = 611802680005716196uL;

	private const ulong CLEAR_PED_BLOOD = 10367891578892343319uL;

	private int _pgIgnoreUntil;

	private int _pgLastLog;

	private int _pgSuppressed;

	private Vector3 _pgLastPos;

	private bool _pgHasPos;

	private int _pgNextTick;

	private int _playerBluntKoUntil;

	private int _respawnAt0966;

	private int _respawnSkips0966;

	internal const float PointBlankM = 2.05f;

	private readonly Dictionary<int, int> _execAt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _lastGunBone = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _lastGunAt = new Dictionary<int, int>();

	private const ulong SET_RPG_ICON_VIS = 13913561946019128935uL;

	private const int ICON_STAMINA_CORE = 1;

	private const int ICON_DEADEYE_CORE = 3;

	private const int ICON_HEALTH_CORE = 5;

	private const int VIS_DEFAULT = 0;

	private const int VIS_HIDE = 2;

	private const int CoreIconMs = 3000;

	private int _nextCores;

	private bool _coresHidden;

	private bool _coresLogged;

	private const ulong GET_AMMO_IN_CLIP = 3319718231269668700uL;

	private int _playerClipAmmo = -1;

	private uint _playerClipWeapon;

	private int _shotEvLogged = -999999;

	private Vector3 _playerImpact;

	private bool _playerImpactSeen;

	private const string DefaultNextControl = "INPUT_CONTEXT_B";

	private static readonly string[] BodyStackControls = new string[10] { "INPUT_DYNAMIC_SCENARIO", "INPUT_CONTEXT_Y", "INPUT_MELEE_GRAPPLE", "INPUT_INTERACT_OPTION1", "INPUT_PICKUP_CARRIABLE", "INPUT_PICKUP_CARRIABLE2", "INPUT_PICKUP_CARRIABLE_FROM_PARENT", "INPUT_CONTEXT_X", "INPUT_RELOAD", "INPUT_WHISTLE" };

	private static readonly string[] WheelControls = new string[12]
	{
		"INPUT_NEXT_WEAPON", "INPUT_PREV_WEAPON", "INPUT_SELECT_NEXT_WEAPON", "INPUT_SELECT_PREV_WEAPON", "INPUT_OPEN_WHEEL_MENU", "INPUT_CURSOR_SCROLL_DOWN", "INPUT_CURSOR_SCROLL_UP", "INPUT_GAME_MENU_SCROLL_BACKWARD", "INPUT_GAME_MENU_SCROLL_FORWARD", "INPUT_RADIAL_MENU_SLOT_NAV_PREV_ALTERNATE",
		"INPUT_RADIAL_MENU_SLOT_NAV_NEXT_ALTERNATE", "INPUT_SELECT_NEXT_WHEEL"
	};

	private static uint[] _wheelCtrl;

	private static HashSet<uint> _stackCtrl;

	private int _pNextHold;

	private readonly List<List<int>> _careSlots = new List<List<int>>();

	private int _slotI;

	private int _actI;

	private int _nextDownAt;

	private bool _nextHoldFired;

	private bool _nextIgnoreUntilUp;

	private const ulong IsPedInCombatNative = 5213464110014277518uL;

	private int _selfHoldAt;

	private bool _selfHoldFired;

	private HTargetPick _hPick;

	private readonly Dictionary<int, int> _koBodyBlows = new Dictionary<int, int>();

	private int _fistBone;

	private int _fistBoneSeen;

	private readonly Dictionary<int, BlowLedger.Seen> _blowSeen = new Dictionary<int, BlowLedger.Seen>();

	private readonly Dictionary<int, int> _vanillaKoLogAt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _killMoveAt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _killMoveLfd = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _killMoveLfdGiveUp = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _lfdRaw = new Dictionary<int, int>();

	private int _killMoveLfdNext;

	private ShopPromptRoute _shopRoute;

	private int _shopAnchor;

	private int _shopAnchorAt;

	private string _shopAnchorLogged;

	private string _pShopRouteText;

	private int _tapWhistleAt = int.MinValue;

	private KoRules _skRules;

	private readonly HashSet<int> _skPerm = new HashSet<int>();

	private int _skWatchAt;

	private const ulong IsPedCarryingSomething = 12182780296507596207uL;

	private const ulong GetFirstEntityPedIsCarrying = 15566354743653312918uL;

	private int _listHoldAt;

	private bool _listHoldFired;

	private const ulong GetPlayerInteractionTargetEntity = 4531175004312642785uL;

	private readonly Dictionary<int, int> _headHitAt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _apiConcussRefusedLog = new Dictionary<int, int>();

	private uint[] _talkCtrls;

	private string _talkCtrlsSrc;

	private int _talkSeenAt = int.MinValue;

	private bool _talkHoldBlock;

	private int _talkHoldTgt;

	private int _talkLogAt;

	private int _talkStickTarget;

	private string _talkDecision = "";

	internal bool TalkTreatableNow;

	private int _mainVisSince;

	private int _mainVisPrompt;

	private uint _cLockOn;

	private uint _cMenuNext;

	private uint _cMenuUse;

	private int _pMenuNext;

	private int _pMenuUse;

	private int _fleshTinyAt;

	private int _fleshTinyVictim;

	private int _fleshTinyDamager;

	private int _pMainSkipDebounceUntil;

	private int _approachPromptPed;

	private int _approachPromptAt;

	private readonly Dictionary<int, int> _justPutDownUntil = new Dictionary<int, int>();

	private int _doctorDebtCents;

	private string _doctorDebtPath;

	private int _docPromptPed;

	private int _docPromptLogAt;

	internal bool ShopYieldToCare;

	private string _shopHideLogged;

	private string _careWinsWhy;

	private readonly Dictionary<int, string> _labelLogged = new Dictionary<int, string>();

	private readonly HashSet<int> _standLogged = new HashSet<int>();

	private bool _treasuryBusLogged;

	private readonly HashSet<int> _outMuted = new HashSet<int>();

	private readonly List<int> _outTmp = new List<int>();

	private int _outMuteAt;

	private readonly Dictionary<int, int> _deadFinal = new Dictionary<int, int>();

	private readonly HashSet<int> _koCarry = new HashSet<int>();

	private readonly List<int> _koCarryTmp = new List<int>();

	private int _koCarryAt;

	private readonly HashSet<int> _noRecLogged = new HashSet<int>();

	private int _playerHeadBlowAt;

	private bool _playerKoActive;

	private const int PlayerHeadBlowForgetMs = 60000;

	private int _cprPinPed;

	private readonly HashSet<int> _ownedLogged = new HashSet<int>();

	private readonly Dictionary<int, string> _corpseNearLogged = new Dictionary<int, string>();

	private int _corpseNearAt;

	private readonly List<KeyValuePair<Vector3, int>> _dropSpots = new List<KeyValuePair<Vector3, int>>();

	private uint _plWeaponLast;

	private int _pickupNearLogAt;

	private static readonly uint Unarmed = CtrlWatch.J("WEAPON_UNARMED");

	private static readonly string[] CtrlNames = new string[16]
	{
		"INPUT_PICKUP", "INPUT_OPEN_WHEEL_MENU", "INPUT_LOOT", "INPUT_LOOT2", "INPUT_LOOT3", "INPUT_LOOT_ALIVE_COMPONENT", "INPUT_CONTEXT_X", "INPUT_CONTEXT_Y", "INPUT_RELOAD", "INPUT_PICKUP_CARRIABLE",
		"INPUT_PICKUP_CARRIABLE2", "INPUT_INTERACT_LOCKON_ROB", "INPUT_NEXT_WEAPON", "INPUT_PREV_WEAPON", "INPUT_SELECT_NEXT_WEAPON", "INPUT_SELECT_PREV_WEAPON"
	};

	private readonly Dictionary<int, CorpseRec> _corpseRecs = new Dictionary<int, CorpseRec>();

	private int _corpseSweepAt;

	private readonly Dictionary<int, DocCase> _docCases = new Dictionary<int, DocCase>();

	private int _docCarryPed;

	private int _docTickAt;

	private static int _myPid;

	private int _tDownAt;

	private bool _tHoldFired;

	private string _selfHintLast;

	private int _selfHintAt;

	private const ulong NAT_SET_PED_TO_RAGDOLL = 12581363652839441482uL;

	private const ulong NAT_SET_RAGDOLL_BLOCKING_FLAGS = 2767847656522943876uL;

	private const ulong NAT_CLEAR_RAGDOLL_BLOCKING_FLAGS = 15595138813470444107uL;

	private const ulong NAT_IS_PED_RUNNING_RAGDOLL_TASK = 16408312723812296350uL;

	private const ulong NAT_GET_ENTITY_HEADING = 13992927676108592391uL;

	private const string PostureMarkerTag = "WOUNDS_POSTURE v1";

	internal static readonly HashSet<int> PostureOwned = new HashSet<int>();

	private readonly Dictionary<int, PostureRun> _post = new Dictionary<int, PostureRun>();

	private readonly Dictionary<int, LastBlunt> _lastBlunt = new Dictionary<int, LastBlunt>();

	private readonly Dictionary<int, KeyValuePair<float, string>> _decPending = new Dictionary<int, KeyValuePair<float, string>>();

	private int _bluntSeq;

	private bool _postReady;

	private string _postWhy = "not checked";

	private int _postDebugIdx;

	private bool _curGunBlow;

	private const ulong NAT_IS_PED_IN_COMBAT = 5213464110014277518uL;

	private readonly Dictionary<int, HealJob> _healJobs = new Dictionary<int, HealJob>();

	private readonly Dictionary<int, string> _healResult = new Dictionary<int, string>();

	private readonly Random _healRng = new Random();

	private static readonly string[] HealKinds = new string[4] { "stopbleed", "bandage", "splint", "fieldpatch" };

	private readonly Dictionary<int, int> _campCareSince = new Dictionary<int, int>();

	private long _gameClockMin;

	private bool _gameClockInit;

	private int _bloodRegenLogAt;

	private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

	private int _v987LastPlayer;

	private int _v987FadeSince;

	private bool _v987PauseLogged;

	private const int V987LongFadeClearMs = 10000;

	private int _hmDownAt;

	private int _hmStepAt;

	private int _hmEnterAt;

	private int _hmNoTgtLogAt;

	private bool _hmFired;

	private bool _hmWaitUp;

	private HmMenuPick _hmPick;

	private static readonly uint _hmUp = Joaat("INPUT_FRONTEND_UP");

	private static readonly uint _hmDown = Joaat("INPUT_FRONTEND_DOWN");

	private static readonly uint _hmOk = Joaat("INPUT_FRONTEND_ACCEPT");

	private static readonly uint _hmBack = Joaat("INPUT_FRONTEND_CANCEL");

	private bool _shopOffer;

	private bool _shopMenuOpen;

	private bool _shopMenuDirty;

	private int _shopMenuCursor;

	private int _shopMenuCmdAt;

	private int _shopMenuRowsAt;

	private int _shopMenuNoLogAt;

	private string _shopMenuCmdLast;

	private string _shopOfferWhyNot;

	private string _shopOfferLogged;

	private TreatKind[] _shopMenuKinds;

	private List<ShopMenuModel.Entry> _shopMenuEntries;

	private List<string> _shopMenuReasons;

	private int _shopMenuCash;

	private static readonly uint _smUp = Joaat("INPUT_FRONTEND_UP");

	private static readonly uint _smDown = Joaat("INPUT_FRONTEND_DOWN");

	private static readonly uint _smOk = Joaat("INPUT_FRONTEND_ACCEPT");

	private static readonly uint _smBack = Joaat("INPUT_FRONTEND_CANCEL");

	private string _shopUiSig;

	private int _hhPed;

	private int _hhShownAt;

	private int _hhNextPick;

	private bool _hhDead;

	private string _hhText;

	private string _hhLogged;

	private string _hhSrc09950;

	private int _hhNameAt;

	private readonly HandTrail _knifeHand = new HandTrail();

	private int _knifeHandAt;

	private bool _knifeHeld;

	private readonly HandTrail _fistRHand = new HandTrail(48);

	private readonly HandTrail _fistLHand = new HandTrail(48);

	private int _fistHandAt;

	private bool _fistHandsOn;

	private readonly ShopControlGate _ctrlGate = new ShopControlGate();

	private int _ctrlSampleAt = -100000;

	private bool _ctrlRaw = true;

	private string _ctrlNoteSig;

	private bool _ownsNPrev;

	private bool _ownsNKnown;

	private int _shopOpenPendAt = -1;

	private int _shopNKeyLogAt = -100000;

	private bool _shopHideLane;

	private int _ctrlCalls;

	private int _ctrlSkipped;

	private bool _ctrlGaveUp;

	private int _gdLastScan = -100000;

	private int _gdLines;

	private string _gdSceneSig;

	private int _gdQuietAt = -100000;

	private static readonly uint GdLoot = CtrlWatch.J("INPUT_LOOT");

	private static readonly uint GdLoot2 = CtrlWatch.J("INPUT_LOOT2");

	private readonly Dictionary<int, FallRules.Watch> _fallWatch = new Dictionary<int, FallRules.Watch>();

	private readonly List<int> _fallCands = new List<int>();

	private int _fallScanAt = -100000;

	private readonly List<FallPending> _fallPending = new List<FallPending>();

	private bool _fallLeft;

	private readonly Dictionary<int, int> _fallLandAt = new Dictionary<int, int>();

	private readonly Dictionary<int, DragRules.Watch> _dragWatch = new Dictionary<int, DragRules.Watch>();

	private readonly List<int> _dragCands = new List<int>();

	private int _dragScanAt = -100000;

	private readonly Dictionary<int, string> _dragWhy = new Dictionary<int, string>();

	private readonly Dictionary<int, List<string>> _dragHurt = new Dictionary<int, List<string>>();

	private int _ccOpenAt;

	private int _ccLastKey;

	private Vector3 _ccPos;

	private int _gcLastScan = -100000;

	private readonly HashSet<int> _gcMoved = new HashSet<int>();

	private readonly List<(int ped, Hole hole, int due)> _exitPending = new List<(int, Hole, int)>();

	private int _playerKilledByWoundsAt;

	private readonly Dictionary<int, DdSeen> _dd = new Dictionary<int, DdSeen>();

	private int _ddAt;

	private readonly Dictionary<int, int> _bsStag = new Dictionary<int, int>();

	private int _phLogAt = -100000;

	private int _phWhoAt = -100000;

	private const ulong GvStartLos = 9145110827451611406uL;

	private const ulong GvGetShape = 17143141631521258269uL;

	private const ulong GvSetPtfxOff = 15250500467047786555uL;

	private const ulong GvStartLoopCoord = 13416934117863480634uL;

	private const ulong GvUsePtfx = 11605125877569215762uL;

	private const ulong GvDamagePack = 5106960513763051839uL;

	private const ulong GvBloodPool = 18027571176963919183uL;

	private const ulong GvBloodSpecific = 17225521098971257615uL;

	private const int GvFlags = 12;

	private const int GvP8 = 7;

	private readonly List<GravDrip> _grav = new List<GravDrip>();

	private readonly List<int> _gravDrain = new List<int>();

	private readonly Dictionary<int, int> _gravStains = new Dictionary<int, int>();

	private int _gravNextSpawnAt;

	private int _gravLogAt;

	private bool _gravFirst;

	private int _gravErr;

	private int _gravErrLogAt;

	private readonly HashSet<int> _dnLogged = new HashSet<int>();

	private bool _dnBus;

	private const ulong NAT_CAN_PED_RAGDOLL = 1337421676636164053uL;

	private const ulong NAT_GET_IS_TASK_ACTIVE = 12715354110265278805uL;

	private const ulong NAT_IS_PED_CUFFED = 8423237306564019845uL;

	private readonly Dictionary<int, KoDiagWin> _koDiag = new Dictionary<int, KoDiagWin>();

	private readonly Dictionary<int, int> _koDiagCount = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _koDiagLast = new Dictionary<int, int>();

	private int _koDiagTotal;

	private int _koDropLines;

	private readonly Dictionary<int, int> _koOrders = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _koOrdersEver = new Dictionary<int, int>();

	private readonly Dictionary<int, KoRetry> _koRetry = new Dictionary<int, KoRetry>();

	private readonly Dictionary<int, int> _koClipPending = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _koClipCheck = new Dictionary<int, int>();

	private readonly Dictionary<int, Dictionary<int, List<SeRec>>> _seRec = new Dictionary<int, Dictionary<int, List<SeRec>>>();

	private readonly List<SeJob> _seJobs = new List<SeJob>();

	private int _sePrevNow;

	private int _seWipes;

	private int _seEntryPaints;

	private int _seErr;

	private readonly Dictionary<int, int> _nonBrainHeadAt = new Dictionary<int, int>();

	private const int NonBrainHeadHoldMs = 8000;

	private readonly Dictionary<int, DlUndo0958> _dl0958 = new Dictionary<int, DlUndo0958>();

	private readonly Dictionary<int, DgSeen> _dg = new Dictionary<int, DgSeen>();

	private readonly HashSet<int> _dgFlagged = new HashSet<int>();

	private int _dgAt;

	private int _dgDrops;

	private int _dgVanilla;

	private int _dgFlags;

	private readonly Dictionary<int, int> _lastWeaponHit = new Dictionary<int, int>();

	private readonly Dictionary<int, Finish> _finish = new Dictionary<int, Finish>();

	private readonly List<int> _finishTmp = new List<int>();

	internal bool PainkillerActive => Now < _painUntil;

	internal bool AdrenUpActive => Now < _adrenUpUntil;

	internal bool AdrenCrashActive
	{
		get
		{
			if (Now >= _adrenUpUntil && Now < _adrenCrashUntil)
			{
				return _adrenCrashUntil != 0;
			}
			return false;
		}
	}

	internal bool StaminaResistActive => Now < _staminaResistUntil;

	internal bool OrgOn
	{
		get
		{
			if (Cfg != null)
			{
				return Cfg.Org.Organic;
			}
			return false;
		}
	}

	internal Rules R => Cfg.Rules;

	internal int Now => Game.GameTime;

	private string SuppliesPath => Path.Combine(_dir, "Wounds.supplies.txt");

	internal bool TonicActive
	{
		get
		{
			if (PainkillerActive)
			{
				return true;
			}
			if (Now >= _tonicUntil)
			{
				return StimActive;
			}
			return true;
		}
	}

	internal bool StimActive
	{
		get
		{
			if (Patients.TryGetValue(_player, out var value))
			{
				return Now < value.StimUntilMs;
			}
			return false;
		}
	}

	private bool HolesRepaint => string.Equals(Cfg.HoleMode, "Repaint", StringComparison.OrdinalIgnoreCase);

	private List<Shop> Shops
	{
		get
		{
			if (_shops != null)
			{
				return _shops;
			}
			_shops = new List<Shop>();
			foreach (string shop in Cfg.ShopList)
			{
				try
				{
					int num = shop.IndexOf('=');
					if (num > 0)
					{
						string[] array = shop.Substring(num + 1).Split(',');
						if (array.Length >= 4)
						{
							float x = float.Parse(array[0].Trim(), CultureInfo.InvariantCulture);
							float y = float.Parse(array[1].Trim(), CultureInfo.InvariantCulture);
							float z = float.Parse(array[2].Trim(), CultureInfo.InvariantCulture);
							_shops.Add(new Shop
							{
								Name = shop.Substring(0, num).Trim(),
								Pos = new Vector3(x, y, z),
								Doctor = array[3].Trim().StartsWith("doc", StringComparison.OrdinalIgnoreCase)
							});
						}
					}
				}
				catch (Exception ex)
				{
					Log.Error("shop line '" + shop + "': " + ex.Message);
				}
			}
			Log.Info("shop: " + _shops.Count + " counters (" + _shops.FindAll((Shop s) => s.Doctor).Count + " doctors)");
			return _shops;
		}
	}

	private bool BloodOn
	{
		get
		{
			if (Cfg.BloodEnabled && Cfg.BloodIntensity > 0.001f)
			{
				return !_bOff;
			}
			return false;
		}
	}

	internal int GravActiveCount => _grav.Count;

	private string ArrowHeadHookCmd(string arg)
	{
		float bowE = Cfg.Org.EnergyFor(CaliberTable.Joaat("WEAPON_BOW"), Caliber.Arrow);
		float bowImpE = Cfg.Org.EnergyFor(CaliberTable.Joaat("WEAPON_BOW_IMPROVED"), Caliber.Arrow);
		string text = ArrowHeadRule0968.DryCheck(ArrowHeadRule0968.Enabled, ArrowHeadRule0968.SkullPen, Cfg.Org.SkullPenEnergy, bowE, bowImpE, Cfg.Org.HandgunFalloffPerM);
		Log.Info("[ARROWHEAD-TEST] " + text);
		return text;
	}

	private bool ArrowHeadPath0968(Patient p, Realism org, Org org2, HitInput hit, HitResult hr, int num, float num2, List<string> list2)
	{
		try
		{
			if (hr == null || p == null || org == null || org2 == null || hit == null || list2 == null)
			{
				return false;
			}
			float num3 = ArrowHeadRule0968.ClampPen(ArrowHeadRule0968.SkullPen);
			if (!(num2 >= num3) || !(num2 < org.SkullPenEnergy))
			{
				return false;
			}
			float brainMissM = hr.BrainMissM;
			float num4 = 0f;
			bool bonesKnown = false;
			bool brainTrack = false;
			Vec3 value = default(Vec3);
			Vec3 value2 = default(Vec3);
			if (!hr.NonBrainHead && !hr.BoneTrusted && hit.Bones.TryGetValue(21030, out value) && hit.Bones.TryGetValue(14283, out value2))
			{
				bonesKnown = true;
				Vec3 vec = value + (value - value2).Normalized * 0.05f;
				if (!hit.Impact.IsZero && !hit.Shooter.IsZero)
				{
					Vec3 normalized = (hit.Impact - hit.Shooter).Normalized;
					Vec3 vec2 = vec - hit.Shooter;
					num4 = (vec2 - normalized * Vec3.Dot(vec2, normalized)).Length;
				}
				brainTrack = hr.Wounds.Contains(WoundType.Head) || (hr.TrackText ?? "").IndexOf("brain", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			switch (ArrowHeadRule0968.Decide(ArrowHeadRule0968.Enabled, Caliber.Arrow, hr.NonBrainHead, hr.BoneTrusted, bonesKnown, brainMissM, num4, brainTrack, num2, org.SkullPenEnergy, ArrowHeadRule0968.SkullPen, org.HeadBrainMaxMiss, org.HeadGrazeRadius))
			{
			case ArrowHeadRule0968.Verdict.Fracture:
			{
				Wound wound = p.AddWound(WoundType.Fracture, BodyPart.Head, num);
				string text = (wound.Bone = WoundLabel.FractureBone(hr.Part, hr.Entry ?? hr.TrackText));
				wound.Shattered = false;
				OrgCollapse(p.Ped, forever: false);
				list2.Add("ARROW head hit, BRAIN MISSED (line " + F1(brainMissM * 100f) + "cm off the brain centre, " + F0(num2) + " ft-lb >= " + F0(num3) + "): " + ((text == "skull") ? "skull cracked" : ("broken " + text)) + ", concussion, bleeding -> knocked down, ALIVE");
				Log.Info("[ARROWHEAD] ped " + p.Ped + " arrow off the brain line, " + F0(num2) + " ft-lb -> " + text + " broken, knocked down alive");
				return true;
			}
			case ArrowHeadRule0968.Verdict.Kill:
				p.Wounds.RemoveAll((Wound w) => w.Type == WoundType.Head && w.AgeSec < 0.5f);
				p.AddWound(WoundType.Head, BodyPart.Head, num);
				org2.PendingDeath = "brain destroyed (arrow through the brain, line " + F1(num4 * 100f) + "cm off centre, " + F0(num2) + " ft-lb)";
				list2.Add("BRAIN (arrow through the brain) -> instant limp collapse, dead");
				Log.Info("[ARROWHEAD] ped " + p.Ped + " arrow through the brain, " + F0(num2) + " ft-lb -> dead (the only instant death)");
				try
				{
					DecerebrateCheck(p, org2, hit, value, value2, num2);
				}
				catch (Exception ex)
				{
					Log.Error("posture zones: " + ex.Message);
				}
				return true;
			default:
				return false;
			}
		}
		catch (Exception ex2)
		{
			Log.Error("arrowhead: " + ex2.Message);
			return false;
		}
	}

	private string BlastHookCmd(string arg)
	{
		string text = BlastRule0969.DryCheck(BlastRule0969.Enabled, BlastRule0969.Throw, BlastRule0969.Molotov, BlastRule0969.CloseM, BlastRule0969.MidM) + " | session: blasts " + BlastHits0969 + ", kills undone " + BlastUndone0969 + ", damage fallbacks " + BlastFallbacks0969;
		Log.Info("[BLAST-TEST] " + text);
		return text;
	}

	private bool OnBlast0969(int victim, int damager, uint weapon, uint ammo, float dmg, bool freshKill)
	{
		try
		{
			if (victim == 0 || victim == _player || !N.Exists(victim) || !N.IsPed(victim) || !N.IsHuman(victim) || !Cfg.AffectNpcs)
			{
				return false;
			}
			int now = Now;
			if (_blastAt0969.TryGetValue(victim, out var value) && now - value >= 0 && now - value < 1500)
			{
				return true;
			}
			Patients.TryGetValue(victim, out var value2);
			bool flag = N.IsDead(victim);
			if (value2 != null && value2.State == PatientState.Dead)
			{
				return false;
			}
			if (flag && value2 == null && !freshKill)
			{
				return false;
			}
			if (_blastAt0969.Count > 128)
			{
				_blastAt0969.Clear();
			}
			_blastAt0969[victim] = now;
			Vector3 c = N.Coords(victim);
			float num = BlastRule0969.EstimateDistance((float r) => Function.Call<bool>(15433229296854678416uL, new InputArgument[5] { -1, c.X, c.Y, c.Z, r }));
			bool flag2 = num < 0f;
			BlastRule0969.Band band = (flag2 ? BlastRule0969.FromDamage(dmg, BlastRule0969.FallbackCloseDmg, BlastRule0969.FallbackMidDmg) : BlastRule0969.Classify(num, BlastRule0969.CloseM, BlastRule0969.MidM));
			if (flag2)
			{
				BlastFallbacks0969++;
			}
			Patient patient = value2 ?? Track(victim, isPlayer: false);
			if (patient == null)
			{
				return false;
			}
			patient.LastHitMs = now;
			if (damager != 0 && damager != victim)
			{
				patient.Killer = damager;
			}
			_lastKind[victim] = DamageKind.Unknown;
			_lastEventHitMs[victim] = now;
			_lastHitFrame[victim] = _frame;
			string text = BlastRule0969.SourceName(weapon, ammo);
			BlastRule0969.Plan plan = BlastRule0969.MakePlan(band, (int n) => _blastRng0969.Next(n));
			if (Blast09980.Scaled)
			{
				BlastRefine09980(plan, text, num);
			}
			List<Wound> list = new List<Wound>();
			foreach (BlastRule0969.Item item in plan.Items)
			{
				Wound wound = patient.AddWound(item.Type, item.Part, now);
				wound.Severity = Math.Max(wound.Severity, item.Severity);
				if (item.Bone.Length > 0)
				{
					wound.Bone = item.Bone;
				}
				wound.TrackText = item.Track;
				if (wound.Caliber.Length == 0)
				{
					wound.Caliber = "blast";
				}
				list.Add(wound);
			}
			patient.LastTrack = BlastRule0969.CardLine(plan, text, num, flag2);
			if (Blast09980.Scaled)
			{
				patient.LastTrack = Blast09980.CardLine(plan, text, num, flag2, text == "fire bottle");
			}
			BlastHits0969++;
			RecordHit(victim, weapon, blunt: false, patient, null, list, "Blast " + band);
			Raise("wounded", patient, "Blast(" + band.ToString() + ")", damager);
			Log.Info("[BLAST] ped " + victim + " " + text + " 0x" + weapon.ToString("X8") + " ammo 0x" + ammo.ToString("X8") + " dmg " + dmg.ToString("0.0") + " band " + band.ToString() + (flag2 ? " (no explosion found within 25 m: band from the game damage, fallback)" : (" (explosion within " + num.ToString("0") + " m)")) + (flag ? " - the game killed him" : "") + ": " + patient.LastTrack);
			_org.TryGetValue(victim, out var value3);
			if (flag)
			{
				bool story = false;
				bool inVehicle = false;
				try
				{
					story = KatHold.IsStory(victim);
					inVehicle = N.IsInVehicle(victim);
				}
				catch
				{
				}
				bool organicBlocksKills = OrgOn && Cfg.Org.BlockGameKills;
				if (BlastRule0969.KeepAlive(BlastRule0969.Enabled, isPlayer: false, human: true, organicBlocksKills, story, inVehicle, _pinReleased.Contains(victim), value3 != null && value3.PendingDeath != null, patient.State == PatientState.Dead))
				{
					if (_blastUndo0969.Count > 64)
					{
						_blastUndo0969.Clear();
					}
					_blastUndo0969[victim] = new BlastUndo0969
					{
						StartAt = now,
						Band = band
					};
					Log.Info("[BLAST] ped " + victim + ": a blast is never an instant death - undoing the game's kill (raw RESURRECT_PED, up to " + DelayedLethalRule0958.ClampTries(DelayedLethalRule0958.Tries) + " tries); Wounds' bleed timers decide");
					BlastUndoStep0969(victim, _blastUndo0969[victim], now);
				}
				else
				{
					Log.Info("[BLAST] ped " + victim + ": game kill left standing (organic off / story / vehicle / released / already dying)");
				}
				return true;
			}
			if (plan.GoesDown)
			{
				BlastDown0969(victim, "close blast");
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("[BLAST] " + ex.Message);
			return true;
		}
	}

	private void BlastDown0969(int ped, string why)
	{
		try
		{
			if (!N.IsDead(ped) && !N.IsHogtied(ped) && !PedIsCarried(ped) && !IsHostage(ped) && !N.IsInVehicle(ped))
			{
				int num = BlastRule0969.CloseDownSec * 1000;
				ORagdoll(ped, num, num + 3000, Cfg.Org.RagdollType);
				Log.Info("[BLAST] ped " + ped + " " + why + ": down, alive (" + BlastRule0969.CloseDownSec + " s)");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("[BLAST] down: " + ex.Message);
		}
	}

	private void BlastUndoStep0969(int ped, BlastUndo0969 d, int now)
	{
		int maxTries = DelayedLethalRule0958.ClampTries(DelayedLethalRule0958.Tries);
		switch (DelayedLethalRule0958.Next(d.SentAt, d.Tries, maxTries, now, gameDead: true))
		{
		case DelayedLethalRule0958.Act.Wait:
			return;
		case DelayedLethalRule0958.Act.GiveUp:
			Log.Info("[BLAST] FAIL ped " + ped + ": the game still reports him dead after " + d.Tries + " RESURRECT_PED tries - the death stands");
			_blastUndo0969.Remove(ped);
			return;
		}
		try
		{
			N.ResurrectRaw(ped);
			N.ReviveInjuredRaw(ped);
		}
		catch (Exception ex)
		{
			Log.Info("[BLAST] FAIL ped " + ped + ": RESURRECT_PED failed (" + ex.Message + ") - the death stands");
			_blastUndo0969.Remove(ped);
			return;
		}
		d.Tries++;
		d.SentAt = ((now == 0) ? 1 : now);
	}

	private bool BlastHoldDeath0969(Patient p)
	{
		if (p != null)
		{
			return _blastUndo0969.ContainsKey(p.Ped);
		}
		return false;
	}

	private void BlastTick0969(int now)
	{
		int[] array;
		if (_blastUndo0969.Count > 0)
		{
			array = _blastUndo0969.Keys.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i];
				BlastUndo0969 blastUndo = _blastUndo0969[num];
				if (!N.Exists(num))
				{
					_blastUndo0969.Remove(num);
					continue;
				}
				bool flag = false;
				try
				{
					flag = N.IsDead(num);
				}
				catch
				{
				}
				if (flag)
				{
					if (now - blastUndo.StartAt > 15000)
					{
						_blastUndo0969.Remove(num);
					}
					else
					{
						BlastUndoStep0969(num, blastUndo, now);
					}
					continue;
				}
				int num2 = 0;
				try
				{
					N.ReviveInjured(num);
					int pinHealth = Cfg.Org.PinHealth;
					if (N.MaxHealth(num) < pinHealth)
					{
						OSetMaxHealth(num, pinHealth);
					}
					N.SetHealth(num, pinHealth, 0);
					num2 = N.Health(num);
				}
				catch (Exception ex)
				{
					Log.Dbg("[BLAST] revive: " + ex.Message);
				}
				_blastUndo0969.Remove(num);
				BlastUndone0969++;
				if (blastUndo.Band == BlastRule0969.Band.Close)
				{
					BlastDown0969(num, "close blast (after the undo)");
				}
				else
				{
					try
					{
						ORagdoll(num, 3000, 4000, Cfg.Org.RagdollType);
					}
					catch
					{
					}
				}
				Log.Info("[BLAST] ped " + num + ": the game's blast kill undone (try " + blastUndo.Tries + "), health " + num2 + ", ALIVE, band " + blastUndo.Band);
			}
		}
		if (!BlastRule0969.BlockThrow(BlastRule0969.Enabled, BlastRule0969.Throw) || !OrgOn || now < _blastBlockNext0969)
		{
			return;
		}
		_blastBlockNext0969 = now + 1000;
		float num3 = Cfg.Org.PinRadius * Cfg.Org.PinRadius;
		HashSet<int> hashSet = new HashSet<int>();
		for (int j = 0; j < _near.Count && j < _nearHuman.Count && j < _nearD2.Count; j++)
		{
			int num4 = _near[j];
			if (!_nearHuman[j] || _nearD2[j] > num3 || num4 == _player)
			{
				continue;
			}
			bool flag2 = false;
			try
			{
				flag2 = N.Exists(num4) && !N.IsDead(num4) && !_pinReleased.Contains(num4) && !N.IsInVehicle(num4);
			}
			catch
			{
			}
			if (flag2)
			{
				hashSet.Add(num4);
				try
				{
					Function.Call(2767847656522943876uL, num4, 32);
				}
				catch
				{
				}
				if (_blastBlock0969.Count < 600)
				{
					_blastBlock0969.Add(num4);
				}
				if (!_blastBlockLogged0969)
				{
					_blastBlockLogged0969 = true;
					Log.Info("[BLAST] Throw=false: explosion ragdoll (RBF_EXPLOSION only) blocked on living NPCs near you (e.g. ped " + num4 + ")");
				}
			}
		}
		array = _blastBlock0969.ToArray();
		foreach (int num5 in array)
		{
			if (hashSet.Contains(num5))
			{
				continue;
			}
			try
			{
				if (N.Exists(num5) && _pinReleased.Contains(num5))
				{
					Function.Call(15595138813470444107uL, num5, 32);
				}
			}
			catch
			{
			}
			_blastBlock0969.Remove(num5);
		}
	}

	private string BleedVisualHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			if (_bvTest != null)
			{
				return "bleedall running on ped " + _bvTest.Ped;
			}
			return "bleedall idle (feature " + (Cfg.BleedVisualAllLocations ? "on" : "off") + ", min layers " + Cfg.BleedVisualMinLayers + ")";
		}
		if (text == "clear")
		{
			return BleedVisualClear();
		}
		if (text != "run")
		{
			return "bleedall: give run, clear or status";
		}
		if (_bvTest != null)
		{
			return "bleedall already running on ped " + _bvTest.Ped;
		}
		if (!Cfg.BleedVisualAllLocations)
		{
			Log.Info("[BLEEDVIS-TEST] INFO the switch is off ([Blood] BleedVisualAllLocations=false = 0.9.9.55 look): nothing done");
			return "bleedall: switch off";
		}
		if (!BloodOn)
		{
			Log.Info("[BLEEDVIS-TEST] INFO visible bleeding is off ([Blood] Enabled / Intensity): nothing done");
			return "bleedall: blood off";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[BLEEDVIS-TEST] INFO no free living man within " + 20 + " m");
			return "bleedall: no man within " + 20 + " m";
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			value = Track(num, isPlayer: false);
		}
		if (value == null)
		{
			Log.Info("[BLEEDVIS-TEST] INFO could not track ped " + num);
			return "bleedall: could not track him";
		}
		BvTest bvTest = new BvTest
		{
			Ped = num,
			StartAt = Now
		};
		BodyPart[] array = new BodyPart[6]
		{
			BodyPart.RHand,
			BodyPart.LForearm,
			BodyPart.LThigh,
			BodyPart.RCalf,
			BodyPart.Torso,
			BodyPart.Head
		};
		foreach (BodyPart bodyPart in array)
		{
			Wound wound = value.AddWound(WoundType.Flesh, bodyPart, Now);
			wound.Severity = 0.3f;
			wound.Caliber = "Repeater";
			HitResult r = new HitResult
			{
				Part = bodyPart,
				Entry = ((bodyPart == BodyPart.Torso) ? "front of the chest" : ("the " + Names.Part(bodyPart))),
				H = 0.6f,
				Lat = 0.05f,
				Method = "testbench"
			};
			BloodRememberHit(wound, r);
			bvTest.Ws.Add(wound);
		}
		_bvTest = bvTest;
		Log.Info("[BLEEDVIS-TEST] begin ped " + num + ": six pretend light gunshot flesh wounds (right hand, left forearm, left thigh, right calf, chest, head), min layers " + Cfg.BleedVisualMinLayers + ", judged in " + 9 + " s");
		return "bleedall started on ped " + num;
	}

	private string BleedVisualClear()
	{
		BvTest bvTest = _bvTest;
		if (bvTest == null)
		{
			return "bleedall idle";
		}
		try
		{
			if (Patients.TryGetValue(bvTest.Ped, out var value))
			{
				foreach (Wound w in bvTest.Ws)
				{
					value.Wounds.Remove(w);
				}
			}
			if (N.Exists(bvTest.Ped))
			{
				for (int i = 0; i <= 5; i++)
				{
					Function.Call(6261049720308292084uL, bvTest.Ped, i);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("bleedall clear: " + ex.Message);
		}
		_bvTest = null;
		Log.Info("[BLEEDVIS-TEST] cleared ped " + bvTest.Ped);
		return "bleedall cleared";
	}

	private void BleedVisualTestTick(int now)
	{
		BvTest bvTest = _bvTest;
		if (bvTest == null || now - bvTest.StartAt < 9000 || bvTest.StartAt == int.MinValue)
		{
			return;
		}
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Wound w in bvTest.Ws)
		{
			string text = PackFor(w);
			bool flag2 = BleedVisualRules0957.WoundOk(w.SoakLayers, Cfg.BleedVisualMinLayers, text, w.SoakPacked);
			flag = flag && flag2;
			stringBuilder.Append(w.Label).Append(": ").Append(w.SoakLayers)
				.Append(" layer(s), pack ")
				.Append(string.IsNullOrWhiteSpace(text) ? "none configured" : (w.SoakPacked ? "on" : "MISSING"))
				.Append(flag2 ? " ok" : " FAIL")
				.Append("; ");
		}
		Wound wound = null;
		float bestBleed = 0f;
		foreach (Wound w2 in bvTest.Ws)
		{
			float num = (w2.Open ? w2.Severity : 0f);
			if (BleedVisualRules0957.ReplaceDripPick(Cfg.BleedVisualAllLocations, BleedVisualRules0957.IsGunshot(w2.Caliber), BleedVisualRules0957.IsSurface(w2.Type), num, wound != null, wound != null && BleedVisualRules0957.IsGunshot(wound.Caliber), wound != null && BleedVisualRules0957.IsSurface(wound.Type), bestBleed))
			{
				wound = w2;
				bestBleed = num;
			}
		}
		bool flag3 = false;
		foreach (Dripper dripper in _drippers)
		{
			if (dripper.Ped == bvTest.Ped && dripper.Handle != 0)
			{
				flag3 = true;
			}
		}
		Log.Info(BleedVisualRules0957.Line(flag, stringBuilder.ToString() + "ped " + bvTest.Ped + "; drip would sit on " + ((wound == null) ? "nothing" : wound.Label) + ", looped drip on him now: " + (flag3 ? "yes" : "no (the 4-men / on-screen caps or the 2 s scan may hide it)")));
		bvTest.StartAt = int.MinValue;
	}

	private void QueueChestEntries(int ped, List<HitResult> results, CaliberProfile prof)
	{
		if (!ChestHoleRule09977.EntryPaint || results == null || results.Count == 0)
		{
			return;
		}
		bool pellets = prof != null && prof.Pellets > 1;
		bool smallEntryHolesActive = Cfg.SmallEntryWounds && Cfg.SmallEntryHoles;
		foreach (HitResult result in results)
		{
			if (result == null)
			{
				continue;
			}
			int zone = HoleZone(result.Part);
			if (ChestHoleRule09977.WantsEntry(on: true, HolesRepaint, smallEntryHolesActive, pellets, zone, result.Part != BodyPart.None))
			{
				SmallEntryRules0953.PlaceEntry(zone, result.Entry, result.Lat, result.H, out var u, out var v, out var rot);
				if (_chestPending.Count >= 64)
				{
					_chestPending.RemoveAt(0);
				}
				_chestPending.Add((ped, new Hole
				{
					Zone = zone,
					U = u,
					V = v,
					Rot = rot,
					Scale = ChestHoleRule09977.EntryScale,
					Name = ChestHoleRule09977.EntryName
				}, Now + Cfg.HoleRepaintDelayMs));
			}
		}
	}

	private void ChestEntryTick(int now)
	{
		if (_chestPending.Count == 0)
		{
			return;
		}
		for (int num = _chestPending.Count - 1; num >= 0; num--)
		{
			(int, Hole, int) tuple = _chestPending[num];
			if (now >= tuple.Item3)
			{
				_chestPending.RemoveAt(num);
				try
				{
					if (N.Exists(tuple.Item1))
					{
						PaintHole(tuple.Item1, tuple.Item2);
						_chestPainted09977++;
						Log.Info("holes: [CHEST] entry hole on ped " + tuple.Item1 + " zone " + tuple.Item2.Zone + " '" + tuple.Item2.Name + "' x" + tuple.Item2.Scale.ToString("0.00") + " u=" + tuple.Item2.U.ToString("0.00") + " v=" + tuple.Item2.V.ToString("0.00") + " (additive, no wipe) [UNPROVEN in game]");
					}
				}
				catch (Exception ex)
				{
					Log.Error("chest entry: " + ex.Message);
				}
			}
		}
	}

	private void RunSeJobNoWipe09977(SeJob j, List<SeRec> list)
	{
		int num = 0;
		foreach (SeRec item in list)
		{
			if (item.ExitDue < 0)
			{
				PaintHole(j.Ped, item.H);
				num++;
				_seEntryPaints++;
			}
		}
		Log.Info("holes: [CHEST] small entry on ped " + j.Ped + " zone " + j.Zone + " pass " + j.Pass + ": torso NOT wiped (ChestHoleGuard), " + num + " entry hole(s) painted additively x" + Cfg.EntryWoundScale.ToString("0.00"));
	}

	private string CtlProbeHookCmd09975(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "run")
		{
			ShopControlGate shopControlGate = new ShopControlGate();
			for (int i = 0; i < 299; i++)
			{
				shopControlGate.Note(i * 100, controlOn: false);
			}
			bool flag = !shopControlGate.DeadNative(300);
			shopControlGate.Note(30000, controlOn: false);
			bool flag2 = shopControlGate.DeadNative(300);
			ShopControlGate shopControlGate2 = new ShopControlGate();
			shopControlGate2.Note(0, controlOn: true);
			for (int j = 1; j < 400; j++)
			{
				shopControlGate2.Note(j * 100, controlOn: false);
			}
			bool flag3 = !shopControlGate2.DeadNative(300);
			bool flag4 = flag && flag2 && flag3;
			return "ctlprobe run: " + (flag4 ? "PASS" : "FAIL") + " (299 off samples = keep asking " + flag + ", 300 off = give up " + flag2 + ", one ON read ever = never give up " + flag3 + ")";
		}
		string text2 = "ctlprobe: asks " + _ctrlCalls + ", skipped " + _ctrlSkipped + ", gave up " + (_ctrlGaveUp ? "yes" : "no") + ", gate on " + _ctrlGate.OnSamples + " / off " + _ctrlGate.OffSamples + ", ever on " + _ctrlGate.EverOn + ", [Shop] ControlGiveUp " + (Cfg.ShopControlGiveUp ? ("on (" + Cfg.ShopControlGiveUpSamples + " samples)") : "OFF (0.9.9.74)");
		if (text == "live")
		{
			int tickCount = Environment.TickCount;
			string text3 = ((!Cfg.ShopControlGiveUp) ? "INFO switch is off" : ((_ctlLiveCalls < 0) ? "INFO first press - press again in 3+ s" : ((tickCount - _ctlLiveAt < 3000) ? "INFO too soon, wait 3 s" : (_ctrlGaveUp ? ((_ctrlCalls == _ctlLiveCalls) ? "PASS gave up, no new asks since the last press" : "FAIL asks still growing after giving up") : (_ctrlGate.EverOn ? "INFO the native reads ON here - it is alive, never gives up" : ("INFO still asking (needs " + Cfg.ShopControlGiveUpSamples + " off samples, about 30 s of play)"))))));
			_ctlLiveCalls = _ctrlCalls;
			_ctlLiveAt = tickCount;
			return text2 + " -> " + text3;
		}
		return text2;
	}

	private string DeadGunDropHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "deadgundrop " + (DeadGunDropRule0959.Enabled ? "on" : "off") + ": flags " + _dgFlags + ", vanilla drops " + _dgVanilla + ", fallback drops " + _dgDrops + ((_dgtPed != 0) ? (", test running on ped " + _dgtPed) : "");
		}
		if (text != "run")
		{
			return "deadgundrop: give run or status";
		}
		if (!DeadGunDropRule0959.Enabled)
		{
			Log.Info("[DEADGUNDROP-TEST] INFO the switch is off ([Loot] DeadGunDrop=false = 0.9.9.58): nothing done");
			return "deadgundrop: switch off";
		}
		if (_dgtPed != 0)
		{
			return "deadgundrop already running on ped " + _dgtPed;
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[DEADGUNDROP-TEST] INFO no free living man within " + 20 + " m");
			return "deadgundrop: no man";
		}
		uint num2 = DgGunOf(num);
		if (num2 == 0)
		{
			Log.Info("[DEADGUNDROP-TEST] INFO ped " + num + " has no gun - spawn an armed man and run again");
			return "deadgundrop: he has no gun";
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			value = Track(num, isPlayer: false);
		}
		if (value == null)
		{
			return "deadgundrop: could not track him";
		}
		bool flag = false;
		try
		{
			flag = N.IsMissionEntity(num);
		}
		catch
		{
		}
		try
		{
			DeadGunDropTick0959(Now + 1000);
		}
		catch
		{
		}
		_dgtPed = num;
		_dgtAt = ((Now == 0) ? 1 : Now);
		_dgtGun = num2;
		Log.Info("[DEADGUNDROP-TEST] START ped " + num + " gun 0x" + num2.ToString("X8") + " mission=" + (flag ? "yes" : "no") + " - killing him with Wounds' own kill");
		Kill(value, "TestBench deadgundrop");
		return "deadgundrop started on ped " + num;
	}

	private void DeadGunDropTestTick(int now)
	{
		if (_dgtPed != 0 && now - _dgtAt >= 4000)
		{
			int dgtPed = _dgtPed;
			_dgtPed = 0;
			bool flag = N.Exists(dgtPed);
			Vector3 c = (flag ? N.Coords(dgtPed) : N.Coords(_player));
			bool flag2 = flag && DgPickupNear(c, DeadGunDropRule0959.PickupNearM);
			bool flag3 = false;
			try
			{
				flag3 = flag && WEAPON.HAS_PED_GOT_WEAPON(dgtPed, _dgtGun, 0, p3: false);
			}
			catch
			{
			}
			string why;
			string text = DeadGunDropRule0959.Judge(flag2, flag3, out why);
			Log.Info("[DEADGUNDROP-TEST] " + text + " ped " + dgtPed + " dead=" + ((flag && N.IsDead(dgtPed)) ? "yes" : "no") + " pickupBy=" + (flag2 ? "yes" : "no") + " gunStillOnHim=" + (flag3 ? "yes" : "no") + ((why != null) ? (" - " + why) : ""));
		}
	}

	private string DeadNeverKoHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "deadneverko " + (DeadNeverKoRule0963.Enabled ? "on" : "off") + ((_dnkPed != 0) ? (", test running on ped " + _dnkPed) : "");
		}
		if (text != "run")
		{
			return "deadneverko: give run or status";
		}
		if (!DeadNeverKoRule0963.Enabled)
		{
			Log.Info("[DEADNEVERKO-TEST] INFO the switch is off ([Card] DeadNeverKo=false = 0.9.9.62): nothing done");
			return "deadneverko: switch off";
		}
		if (_dnkPed != 0)
		{
			return "deadneverko already running on ped " + _dnkPed;
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[DEADNEVERKO-TEST] INFO no free living man within " + 20 + " m");
			return "deadneverko: no man";
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			value = Track(num, isPlayer: false);
		}
		if (value == null)
		{
			return "deadneverko: could not track him";
		}
		_dnkPed = num;
		_dnkAt = ((Now == 0) ? 1 : Now);
		Log.Info("[DEADNEVERKO-TEST] START ped " + num + " - killing him with Wounds' own kill (no wound)");
		Kill(value, "TestBench deadneverko");
		return "deadneverko started on ped " + num;
	}

	private void DeadNeverKoTestTick(int now)
	{
		if (_dnkPed != 0 && now - _dnkAt >= 3000)
		{
			int dnkPed = _dnkPed;
			_dnkPed = 0;
			bool flag = false;
			try
			{
				flag = N.Exists(dnkPed) && N.IsDead(dnkPed);
			}
			catch
			{
			}
			Patients.TryGetValue(dnkPed, out var value);
			string text = ((value != null) ? ConsciousnessLabel(value, downed: false) : "(no record)");
			bool flag2 = VanillaFistKoNotDead(dnkPed, value);
			bool flag3 = value != null && value.State == PatientState.Dead;
			bool flag4 = flag && text == "dead" && !flag2 && flag3;
			Log.Info("[DEADNEVERKO-TEST] " + ((!flag) ? "INFO" : (flag4 ? "PASS" : "FAIL")) + " ped " + dnkPed + ": gameDead=" + (flag ? "Y" : "N") + " label='" + text + "' vanillaKo=" + (flag2 ? "Y" : "N") + " record=" + ((value != null) ? value.State.ToString() : "none") + (flag ? "" : " - the game did not take the kill, run again"));
		}
	}

	private static uint DlJoaat(string s)
	{
		uint num = 0u;
		string text = s.ToLowerInvariant();
		foreach (char c in text)
		{
			num += c;
			num += num << 10;
			num ^= num >> 6;
		}
		num += num << 3;
		num ^= num >> 11;
		return num + (num << 15);
	}

	private string DelayedLethalHookCmd(string arg)
	{
		string[] array = (arg ?? "").Trim().ToLowerInvariant().Split(':');
		string text = ((array.Length != 0) ? array[0] : "");
		if (text == "status")
		{
			if (_dlTest != null)
			{
				return "delayedlethal " + _dlTest.Case + "/" + _dlTest.Variant + " on ped " + _dlTest.Ped + (_dlTest.Judged ? " (judged)" : " (running)");
			}
			return "delayedlethal idle (switch " + (DelayedLethalRule0958.Enabled ? "on" : "off") + ", pin on hit " + (DelayedLethalRule0958.PinMission ? "on" : "off") + ", tries " + DelayedLethalRule0958.Tries + ")";
		}
		if (text == "clear")
		{
			DlTest dlTest = _dlTest;
			_dlTest = null;
			if (dlTest != null)
			{
				Log.Info("[DELAYEDLETHAL-TEST] cleared ped " + dlTest.Ped);
			}
			if (dlTest != null)
			{
				return "delayedlethal cleared";
			}
			return "delayedlethal idle";
		}
		if (text != "run" && text != "watch")
		{
			return "delayedlethal: give run:<case>[:<variant>], watch:<case>[:<variant>], clear or status";
		}
		string text2 = ((array.Length > 1) ? array[1] : "");
		string text3 = ((array.Length > 2 && array[2].Length > 0 && !array[2].StartsWith("dmg=")) ? array[2] : "plain");
		int dmg = 40;
		string[] array2 = array;
		foreach (string text4 in array2)
		{
			if (text4.StartsWith("dmg=") && int.TryParse(text4.Substring(4), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0 && result < 500)
			{
				dmg = result;
			}
		}
		if (text2 != "belly" && text2 != "brain" && text2 != "jaw" && text2 != "heart" && text2 != "spine")
		{
			return "delayedlethal: case must be belly, brain, jaw, heart or spine";
		}
		if (text3 != "plain" && text3 != "mission" && text3 != "gang" && text3 != "unpinned")
		{
			return "delayedlethal: variant must be plain, mission, gang or unpinned";
		}
		if (_dlTest != null && !_dlTest.Judged)
		{
			return "delayedlethal already running on ped " + _dlTest.Ped;
		}
		if (!DelayedLethalRule0958.Enabled)
		{
			Log.Info("[DELAYEDLETHAL-TEST] INFO the switch is off ([Guard] DelayedLethalIsNotInstant=false = 0.9.9.57): nothing started");
			return "delayedlethal: switch off";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[DELAYEDLETHAL-TEST] INFO no free living man within " + 20 + " m");
			return "delayedlethal: no man within " + 20 + " m";
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			value = Track(num, isPlayer: false);
		}
		if (value == null)
		{
			Log.Info("[DELAYEDLETHAL-TEST] INFO could not track ped " + num);
			return "delayedlethal: could not track him";
		}
		string text5 = "left as he is";
		try
		{
			if (text3 == "plain")
			{
				N.NoLongerNeeded(num);
				text5 = "released from every script (ordinary ped)";
			}
			else if (text3 == "unpinned")
			{
				OrgReleasePin(num);
				N.SetHealth(num, 75, 0);
				text5 = "pin released, health set to 75";
			}
		}
		catch (Exception ex)
		{
			text5 = text5 + " (setup error: " + ex.Message + ")";
		}
		int hp = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		try
		{
			hp = N.Health(num);
			num2 = N.MaxHealth(num);
			flag = N.IsMissionEntity(num);
			flag2 = N.BelongsToThisScript(num);
		}
		catch
		{
		}
		DlTest dlTest2 = new DlTest
		{
			Ped = num,
			StartAt = ((Now == 0) ? 1 : Now),
			Case = text2,
			Variant = text3,
			Scripted = (text == "run"),
			Hp0 = hp,
			Wounds0 = value.Wounds.Count,
			Dmg = dmg
		};
		dlTest2.LastEventAt = dlTest2.StartAt;
		dlTest2.Offsets = ((!(text2 == "belly")) ? new int[1] { 600 } : new int[2] { 600, 1400 });
		_dlTest = dlTest2;
		string text6 = ((text3 == "mission" && (!flag || flag2)) ? " NOTE: he is NOT mission-flagged by another script, so this run is really a plain-man run" : ((text3 == "gang") ? " NOTE: nothing proves he is an Outfit gang man except that the row spawned one (nearest man was picked)" : ""));
		Log.Info("[DELAYEDLETHAL-TEST] begin ped " + num + " case=" + text2 + " variant=" + text3 + " (" + text5 + ") " + (dlTest2.Scripted ? ("bullets by the hook, dmg param " + dmg) : "watching, you shoot") + ": health " + hp + " max " + num2 + " mission=" + (flag ? "yes" : "no") + " ours=" + (flag2 ? "yes" : "no") + " switch on, pin on hit " + (DelayedLethalRule0958.PinMission ? "on" : "off") + "." + text6);
		return "delayedlethal " + text + " " + text2 + "/" + text3 + " on ped " + num;
	}

	private Dictionary<int, Vec3> DlBones(int ped)
	{
		Dictionary<int, Vec3> dictionary = new Dictionary<int, Vec3>();
		int[] snapshot = Bones.Snapshot;
		foreach (int num in snapshot)
		{
			dictionary[num] = V(N.BoneCoords(ped, num));
		}
		return dictionary;
	}

	private Vec3 DlTarget(DlTest t, int shot)
	{
		Dictionary<int, Vec3> dictionary = DlBones(t.Ped);
		switch (t.Case)
		{
		case "belly":
			if (shot != 0)
			{
				return V(N.BoneCoords(t.Ped, 65478));
			}
			return Anatomy.OrganPoint0958(dictionary, 0.2f, 0.03f, 0.04f);
		case "brain":
		case "jaw":
		{
			Vec3 vec = dictionary[21030];
			Vec3 vec2 = dictionary[14283];
			Vec3 normalized = (vec - vec2).Normalized;
			Vec3 vec3 = vec + normalized * 0.05f;
			if (!(t.Case == "brain"))
			{
				return vec3 - normalized * (HsRadius() + 0.045f);
			}
			return vec3;
		}
		case "heart":
			return Anatomy.OrganPoint0958(dictionary, 0.68f, -0.025f, 0.06f);
		default:
			return Anatomy.OrganPoint0958(dictionary, 0.3f, 0f, 0f);
		}
	}

	private void DlFire(DlTest t, int shot)
	{
		Vec3 vec = DlTarget(t, shot);
		Vec3 vec2 = V(N.Coords(_player));
		Vec3 normalized = new Vec3(vec2.X - vec.X, vec2.Y - vec.Y, 0f).Normalized;
		Vec3 vec3 = vec + normalized * 2.5f;
		Vec3 vec4 = vec - normalized * 1.5f;
		uint num = 0u;
		try
		{
			num = N.HeldWeapon(_player);
		}
		catch
		{
		}
		if (num == 0 || !N.IsFirearmOrBow(num))
		{
			num = DlJoaat("WEAPON_REVOLVER_CATTLEMAN");
		}
		_lastShotMs = Now;
		Function.Call(9689024882534281004uL, vec3.X, vec3.Y, vec3.Z, vec4.X, vec4.Y, vec4.Z, t.Dmg, true, num, _player, true, false, -1f, false);
		Log.Info("[DELAYEDLETHAL-TEST] bullet " + (shot + 1) + "/" + t.Offsets.Length + " fired at the " + ((!(t.Case == "belly")) ? t.Case : ((shot == 0) ? "belly" : "left thigh")) + " of ped " + t.Ped + " (weapon 0x" + num.ToString("X8") + ", dmg param " + t.Dmg + ")");
	}

	private void DelayedLethalTestTick(int now)
	{
		DlTest dlTest = _dlTest;
		if (dlTest == null || dlTest.Judged)
		{
			return;
		}
		if (!N.Exists(dlTest.Ped))
		{
			Log.Info("[DELAYEDLETHAL-TEST] INFO ped " + dlTest.Ped + " vanished before the verdict");
			dlTest.Judged = true;
			return;
		}
		int num = now - dlTest.StartAt;
		Patients.TryGetValue(dlTest.Ped, out var value);
		if (dlTest.Scripted && dlTest.Fired < dlTest.Offsets.Length && num >= dlTest.Offsets[dlTest.Fired])
		{
			try
			{
				DlFire(dlTest, dlTest.Fired);
			}
			catch (Exception ex)
			{
				Log.Info("[DELAYEDLETHAL-TEST] INFO the bullet native failed (" + ex.Message + ") - nothing judged");
				dlTest.Judged = true;
				return;
			}
			dlTest.Fired++;
			dlTest.LastEventAt = now;
		}
		if (value != null && value.LastHitMs != 0 && now - value.LastHitMs >= 0 && value.LastHitMs - dlTest.StartAt >= 0 && value.LastHitMs != dlTest.HitSeen)
		{
			dlTest.HitSeen = value.LastHitMs;
			dlTest.LastEventAt = Math.Max(dlTest.LastEventAt, value.LastHitMs);
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int num2 = 0;
		int num3 = 0;
		try
		{
			flag = N.IsDead(dlTest.Ped);
			flag2 = N.IsRagdoll(dlTest.Ped);
			num2 = N.Health(dlTest.Ped);
			num3 = N.MaxHealth(dlTest.Ped);
		}
		catch
		{
		}
		Org value2 = null;
		try
		{
			_org.TryGetValue(dlTest.Ped, out value2);
		}
		catch
		{
		}
		try
		{
			flag3 = IsDowned(dlTest.Ped) || flag2 || N.IsInWrithe(dlTest.Ped) || (value2 != null && (value2.Down || value2.Unconscious));
		}
		catch
		{
		}
		_dl0958.TryGetValue(dlTest.Ped, out var value3);
		Log.Info("[DLFRAME] +" + num + "ms ped " + dlTest.Ped + " hp " + num2 + "/" + num3 + " dead=" + (flag ? "Y" : "n") + " ragdoll=" + (flag2 ? "Y" : "n") + " down=" + (flag3 ? "Y" : "n") + " wounds=" + ((value == null) ? "-" : DlWounds0958(value)) + " state=" + ((value == null) ? "-" : value.State.ToString()) + " undoTries=" + (value3?.Tries ?? 0) + " bullets=" + dlTest.Fired);
		if (dlTest.Fired <= 0 && dlTest.HitSeen == 0)
		{
			if (num >= 120000)
			{
				Log.Info("[DELAYEDLETHAL-TEST] INFO ped " + dlTest.Ped + ": no hit within " + 120 + " s - cleared");
				dlTest.Judged = true;
			}
		}
		else
		{
			if ((dlTest.Scripted && dlTest.Fired < dlTest.Offsets.Length) || now - dlTest.LastEventAt < 3500)
			{
				return;
			}
			dlTest.Judged = true;
			bool flag4 = flag || (value != null && value.State == PatientState.Dead);
			bool flag5 = value?.Has(WoundType.Head) ?? false;
			bool flag6 = value?.Has(WoundType.Heart) ?? false;
			bool flag7 = value?.Has(WoundType.Spine) ?? false;
			int num4 = ((value != null) ? (value.Wounds.Count - dlTest.Wounds0) : 0);
			string text = ((value == null) ? "none" : DlWounds0958(value));
			string text2 = dlTest.Case + "/" + dlTest.Variant + " ped " + dlTest.Ped + ": " + (flag4 ? "DEAD" : "ALIVE") + (flag3 ? ", down" : ", on his feet") + ", health " + num2 + "/" + num3 + ", wounds " + text + ", " + dlTest.Fired + " bullet(s) by the hook, " + 3500 + " ms after the last";
			if (num4 <= 0 && num2 >= dlTest.Hp0 && !flag4)
			{
				Log.Info(DelayedLethalRule0958.Line("INFO", text2 + " - no hit registered at all (the bullet native or its damage parameter did nothing, or the hit was not seen as yours): NOT judged"));
				return;
			}
			string text3 = ((dlTest.Case == "brain" && !flag5) ? "the bullet did not go through the brain" : ((dlTest.Case == "jaw" && flag5) ? "the bullet counted as a BRAIN hit (line inside the brain radius)" : ((dlTest.Case == "heart" && !flag6) ? "the bullet missed the heart" : ((dlTest.Case == "spine" && !flag7) ? "the bullet missed the spine" : null))));
			if (text3 != null)
			{
				Log.Info(DelayedLethalRule0958.Line("INFO", text2 + " - " + text3 + ": aim was off, NOT judged (run again)"));
				return;
			}
			string why;
			string text4 = DelayedLethalRule0958.Judge((dlTest.Case == "brain") ? "brain" : dlTest.Case, flag4, out why);
			bool flag8 = dlTest.Case == "belly" || dlTest.Case == "heart" || dlTest.Case == "spine";
			if (text4 == "PASS" && flag8 && !flag3)
			{
				text4 = "FAIL";
				why = "alive but still on his feet (he must go down)";
			}
			Log.Info(DelayedLethalRule0958.Line(text4, text2 + ((why != null) ? (" - " + why) : "")));
		}
	}

	private string DressingHookCmd09974(string arg)
	{
		string text;
		switch ((arg ?? "").Trim().ToLowerInvariant())
		{
		case "status":
		case "":
			text = "dressingcheck " + (DressingRule09974.ShowDressings ? "props ON" : "props OFF") + ", sanity " + (DressingRule09974.Sanity ? "on" : "OFF") + ": live props " + _dressings.Count + ", skipped (off) " + _drSkipped09974 + ", deleted by sanity " + _drSanityDeleted09974 + ", bad bone " + _drBadBone09974 + ((_drLastReason09974.Length > 0) ? (", last reason: " + _drLastReason09974) : "");
			break;
		case "run":
			text = DressingRule09974.DryCheck(DressingRule09974.ShowDressings, DressingRule09974.Sanity, DressingRule09974.MaxBoneM);
			break;
		case "live":
		{
			if (!DressingRule09974.ShowDressings)
			{
				text = ((_dressings.Count == 0) ? "PASS" : "FAIL") + " dressingcheck live: dressing props are OFF ([Props] ShowDressings=false), props alive: " + _dressings.Count + " (treat a man, then press: expect 0 and no floating roll)";
				break;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (Dressing dressing in _dressings)
			{
				bool flag = true;
				float distFromBoneM = 0f;
				try
				{
					flag = Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { dressing.Obj });
					distFromBoneM = (N.Coords(dressing.Obj) - N.BoneCoords(dressing.Ped, dressing.Bone)).Length();
				}
				catch
				{
				}
				string text2 = DressingRule09974.Verdict(sanityOn: true, flag, distFromBoneM, Now - dressing.BornAt, DressingRule09974.MaxBoneM);
				if (text2 != null)
				{
					num++;
				}
				stringBuilder.Append(" [" + dressing.Kind.ToString() + " ped " + dressing.Ped + " " + (flag ? "attached" : "LOOSE") + " " + distFromBoneM.ToString("0.00") + " m" + ((text2 != null) ? " BAD" : "") + "]");
			}
			text = ((num == 0) ? "PASS" : "FAIL") + " dressingcheck live: " + _dressings.Count + " dressing prop(s), " + num + " bad;" + stringBuilder;
			break;
		}
		case "dims":
		{
			if (_drDimQueue09974.Count > 0 || _drDimCur09974 != null)
			{
				text = "INFO dressingcheck dims: still measuring (" + (_drDimQueue09974.Count + 1) + " left) - press again in a few seconds";
				break;
			}
			if (_drDimResults09974.Count == 0)
			{
				string[] probeModels = DressingRule09974.ProbeModels;
				foreach (string item in probeModels)
				{
					_drDimQueue09974.Enqueue(item);
				}
				text = "INFO dressingcheck dims: measuring " + DressingRule09974.ProbeModels.Length + " candidate models (nothing is spawned) - press again in ~10 s";
				break;
			}
			List<string> list = _drDimResults09974.Where((string x) => x.EndsWith("flat=YES")).ToList();
			List<string> list2 = _drDimResults09974.Where((string x) => x.Contains(" x ")).ToList();
			text = ((list.Count > 0) ? ("PASS flat model(s) found: " + string.Join("; ", list)) : ("INFO no flat model among the " + list2.Count + " that exist (" + _drDimResults09974.Count + " tried) - dressing props stay off")) + " | measured: " + string.Join("; ", list2);
			break;
		}
		default:
			text = "dressingcheck: give run, live, dims or status";
			break;
		}
		Log.Info("[DRESSING-TEST] " + text);
		return text;
	}

	private void DressingOff09974(TreatKind k)
	{
		_drSkipped09974++;
		if (!_drOffLogged09974)
		{
			_drOffLogged09974 = true;
			Log.Info("props: dressing props are OFF ([Props] ShowDressings=false) - no " + k.ToString() + " prop created; the wound is still treated (first of this session)");
		}
	}

	private void DressingBadBone09974(PendingDressing q, int bone, int index)
	{
		_drBadBone09974++;
		_drLastReason09974 = "bone index " + index + " for bone " + bone;
		Log.Info("props: " + q.Kind.ToString() + " on ped " + q.Ped + " skipped - bone " + bone + " has index " + index + " (would attach to the root and float)");
		try
		{
			Function.Call(5393464045162287002uL, q.Hash);
		}
		catch
		{
		}
	}

	private string DressingSanityReason09974(Dressing d, int now)
	{
		if (!DressingRule09974.Sanity)
		{
			return null;
		}
		bool flag = true;
		float num = 0f;
		try
		{
			flag = Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { d.Obj });
			Vector3 vector = N.Coords(d.Obj);
			Vector3 vector2 = N.BoneCoords(d.Ped, d.Bone);
			num = (vector - vector2).Length();
		}
		catch
		{
			return null;
		}
		string text = DressingRule09974.Verdict(sanityOn: true, flag, num, now - d.BornAt, DressingRule09974.MaxBoneM);
		if (text != null)
		{
			_drSanityDeleted09974++;
			_drLastReason09974 = text;
			Log.Info("props: " + d.Kind.ToString() + " '" + d.Model + "' on ped " + d.Ped + " deleted by the sanity check: " + text);
		}
		return text;
	}

	private unsafe void DressingProbeTick09974(int now)
	{
		if (_drDimCur09974 == null && _drDimQueue09974.Count == 0)
		{
			return;
		}
		try
		{
			if (_drDimCur09974 == null)
			{
				string text = _drDimQueue09974.Dequeue();
				uint num = CaliberTable.Joaat(text);
				if (!Function.Call<bool>(15488924579894460302uL, new InputArgument[1] { num }) || !Function.Call<bool>(4119823400291471100uL, new InputArgument[1] { num }))
				{
					DressingDimResult09974(text + ": not in the game archives");
					return;
				}
				_drDimCur09974 = text;
				_drDimHash09974 = num;
				_drDimUntil09974 = now + 3000;
				Function.Call(18025937035260787760uL, num, false);
			}
			else if (Function.Call<bool>(1334113017693327798uL, new InputArgument[1] { _drDimHash09974 }))
			{
				Vector3 zero = Vector3.Zero;
				Vector3 zero2 = Vector3.Zero;
				Function.Call(15904705994451888103uL, _drDimHash09974, new InputArgument((ulong)(long)(IntPtr)(&zero)), new InputArgument((ulong)(long)(IntPtr)(&zero2)));
				float x = Math.Abs(zero2.X - zero.X);
				float y = Math.Abs(zero2.Y - zero.Y);
				float z = Math.Abs(zero2.Z - zero.Z);
				bool flag = DressingRule09974.IsFlat(x, y, z);
				if (flag)
				{
					_drFlatFound09974 = true;
				}
				Function.Call(5393464045162287002uL, _drDimHash09974);
				DressingDimResult09974(_drDimCur09974 + ": " + x.ToString("0.000", CultureInfo.InvariantCulture) + " x " + y.ToString("0.000", CultureInfo.InvariantCulture) + " x " + z.ToString("0.000", CultureInfo.InvariantCulture) + " m flat=" + (flag ? "YES" : "no"));
				_drDimCur09974 = null;
			}
			else
			{
				Function.Call(18025937035260787760uL, _drDimHash09974, false);
				if (now - _drDimUntil09974 > 0)
				{
					Function.Call(5393464045162287002uL, _drDimHash09974);
					DressingDimResult09974(_drDimCur09974 + ": did not stream in (3 s)");
					_drDimCur09974 = null;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("dressing probe: " + ex.Message);
			_drDimCur09974 = null;
			_drDimQueue09974.Clear();
		}
	}

	private void DressingDimResult09974(string line)
	{
		_drDimResults09974.Add(line);
		Log.Info("[DRESSDIM] " + line);
	}

	private string FatalFirstHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "fatalfirst " + (CardOrder0961.Enabled ? "on" : "off");
		}
		if (text != "run")
		{
			return "fatalfirst: give run or status";
		}
		if (!CardOrder0961.Enabled)
		{
			Log.Info("[FATALFIRST-TEST] INFO the switch is off ([Card] FatalFirst=false = 0.9.9.60): nothing done");
			return "fatalfirst: switch off";
		}
		Patient patient = new Patient
		{
			Ped = 0
		};
		int now = Now;
		patient.AddWound(WoundType.Flesh, BodyPart.LCalf, now).Severity = 10f;
		patient.AddWound(WoundType.FemoralArtery, BodyPart.LCalf, now).Severity = 3f;
		patient.AddWound(WoundType.NeckArtery, BodyPart.Neck, now).Severity = 0.2f;
		patient.State = PatientState.Dead;
		patient.Cause = ThroatSlitRule0960.Cause("stabbed to death (3 stabs while helpless)");
		TriageCard triageCard = Triage.Examine(patient, RulesFor(patient), downed: false, knockedOut: false, now);
		string text2 = string.Join(" | ", triageCard.Wounds.Select((TriageWound w) => w.W.Type.ToString() + "(" + Names.Part(w.W.Part) + ") " + w.Severity));
		TriageWound triageWound = triageCard.Wounds.FirstOrDefault();
		bool flag = triageWound != null && triageWound.W.Type == WoundType.NeckArtery && triageWound.Severity == "fatal";
		Log.Info("[FATALFIRST-TEST] " + (flag ? "PASS" : "FAIL") + " pretend dead man, cause '" + patient.Cause + "': card order " + text2);
		return "fatalfirst " + (flag ? "PASS" : "FAIL");
	}

	private string GrabCutHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		switch (text)
		{
		case "status":
		case "":
		{
			string text9 = "grabcut " + (GrabCutRule09971.Enabled ? "on" : "OFF") + ": grabs made blunt " + _gcBlocked71 + ((_gcLastPed71 != 0) ? (" (last ped " + _gcLastPed71 + ")") : "") + ", ground executes " + _gcExecutes71 + ((_gcLastExecPed71 != 0) ? (" (last ped " + _gcLastExecPed71 + ")") : "");
			Log.Info("[GRABCUT-TEST] " + text9);
			return text9;
		}
		case "run":
		{
			string text8 = GrabCutRule09971.DryCheck(GrabCutRule09971.Enabled);
			Log.Info("[GRABCUT-TEST] " + text8);
			return text8;
		}
		case "grab":
		case "execute":
		{
			bool flag = text == "grab";
			int num = (flag ? _gcLastPed71 : _gcLastExecPed71);
			if (!GrabCutRule09971.Enabled)
			{
				string text2 = "FAIL grabcut: [Melee] UnarmedNoCuts=false = 0.9.9.70, a grab with a knife in hand can still cut";
				Log.Info("[GRABCUT-TEST] " + text2);
				return text2;
			}
			if (num == 0)
			{
				string text3 = "INFO grabcut " + text + ": no " + (flag ? "grab Wounds made blunt" : "ground execute") + " seen yet this session - " + (flag ? "equip your knife, grab the man (plain grab, do not stab), let go, then press again" : "knock a man down, wait a second, execute him on the ground with the knife, then press again");
				Log.Info("[GRABCUT-TEST] " + text3);
				return text3;
			}
			Patients.TryGetValue(num, out var value);
			if (value == null)
			{
				string text4 = "INFO grabcut " + text + ": ped " + num + " is not tracked any more (gone or released) - repeat the test";
				Log.Info("[GRABCUT-TEST] " + text4);
				return text4;
			}
			List<Wound> list = value.Wounds.Where((Wound w) => w != null).ToList();
			string text5 = ((list.Count == 0) ? "no wounds" : string.Join(", ", list.Select((Wound w) => w.Type.ToString() + "(" + Names.Part(w.Part) + ")")));
			float num2 = 0f;
			try
			{
				num2 = value.TotalBleed(RulesFor(value));
			}
			catch
			{
			}
			bool flag2 = list.Any((Wound w) => w.Type == WoundType.NeckArtery || (w.Part == BodyPart.Neck && w.Type != WoundType.Bruise && w.Type != WoundType.Concussion));
			bool flag3 = list.Any((Wound w) => w.Type != WoundType.Bruise && w.Type != WoundType.Concussion);
			string text6 = ((!flag) ? (flag2 ? "PASS" : "FAIL") : ((!flag3 && num2 <= 0.001f) ? "PASS" : "FAIL"));
			string text7 = text6 + " grabcut " + text + ": ped " + num + " wounds now: " + text5 + " | bleed " + num2.ToString("0.00") + "%/s | " + (flag ? "a grab must leave only bruises, no bleed" : "the ground execute must give the neck wound");
			Log.Info("[GRABCUT-TEST] " + text7);
			return text7;
		}
		default:
			return "grabcut: give run, grab, execute or status";
		}
	}

	private bool LyingGeom71(int ped)
	{
		try
		{
			if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
			{
				return false;
			}
			bool hogtied = false;
			try
			{
				hogtied = N.IsHogtied(ped);
			}
			catch
			{
			}
			Vector3 vector = N.BoneCoords(ped, 21030);
			Vector3 vector2 = N.Coords(ped);
			return GrabCutRule09971.IsLying(vector.X != 0f || vector.Y != 0f || vector.Z != 0f, vector.Z - vector2.Z, hogtied);
		}
		catch
		{
			return false;
		}
	}

	private void GrabCutTick09971(int now)
	{
		if (!GrabCutRule09971.Enabled || _player == 0 || (now < _gcNextTick71 && now >= _gcNextTick71 - 1000))
		{
			return;
		}
		_gcNextTick71 = now + 100;
		try
		{
			int num = N.Grappler(_player);
			if (num > 0 && num != _player)
			{
				_linkAt71[num] = now;
			}
		}
		catch
		{
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < _near.Count; i++)
		{
			int num2 = _near[i];
			if (num2 == 0 || num2 == _player || (i < _nearHuman.Count && !_nearHuman[i]) || (i < _nearD2.Count && _nearD2[i] > 36f))
			{
				continue;
			}
			try
			{
				if (!N.Exists(num2) || N.IsDead(num2))
				{
					continue;
				}
				if (N.Grappler(num2) == _player)
				{
					_linkAt71[num2] = now;
				}
				if (LyingGeom71(num2))
				{
					hashSet.Add(num2);
					if (!_lyingSince71.ContainsKey(num2))
					{
						_lyingSince71[num2] = now;
					}
				}
			}
			catch
			{
			}
		}
		if (_lyingSince71.Count > 0)
		{
			List<int> list = new List<int>();
			foreach (int key in _lyingSince71.Keys)
			{
				if (!hashSet.Contains(key))
				{
					list.Add(key);
				}
			}
			foreach (int item in list)
			{
				_lyingSince71.Remove(item);
			}
		}
		if (_linkAt71.Count > 64)
		{
			_linkAt71.Clear();
		}
		if (_blockAt71.Count > 64)
		{
			_blockAt71.Clear();
		}
		if (_knifeReal71.Count > 64)
		{
			_knifeReal71.Clear();
		}
	}

	private bool Recent71(Dictionary<int, int> d, int ped, int windowMs)
	{
		if (d.TryGetValue(ped, out var value) && Now >= value)
		{
			return Now - value <= windowMs;
		}
		return false;
	}

	internal bool GrabCutExecute09971(int victim, int damager, bool testBenchFinisher = false)
	{
		if (testBenchFinisher)
		{
			return true;
		}
		try
		{
			if (victim == 0 || damager == 0 || !LyingGeom71(victim))
			{
				return false;
			}
			if (!_lyingSince71.TryGetValue(victim, out var value))
			{
				_lyingSince71[victim] = Now;
				value = Now;
			}
			bool gettingUp = false;
			try
			{
				gettingUp = N.IsGettingUp(victim);
			}
			catch
			{
			}
			return GrabCutRule09971.IsGroundExecute(lyingNow: true, Math.Max(0, Now - value), gettingUp, PedIsCarried(victim), PedRange(victim, damager));
		}
		catch
		{
			return false;
		}
	}

	private uint GrabCutGate09971(int victim, int damager, uint reported, uint weapon, float dmg, bool victimIsPlayer)
	{
		if (victimIsPlayer || damager == 0 || damager != _player || damager == victim)
		{
			return weapon;
		}
		if (weapon == 0 || weapon == 2725352035u || Cfg.Calibers.ForWeapon(weapon).Class != Caliber.Knife)
		{
			return weapon;
		}
		bool flag = Cfg.KillMoveMinDamage > 0f && dmg >= Cfg.KillMoveMinDamage;
		bool flag2 = reported != 0 && reported != 2725352035u && Cfg.Calibers.ForWeapon(reported).Class == Caliber.Knife;
		bool flag3 = false;
		try
		{
			flag3 = N.Grappler(_player) == victim || N.Grappler(victim) == _player;
		}
		catch
		{
		}
		bool flag4 = flag3 || Recent71(_linkAt71, victim, GrabCutRule09971.LinkMs);
		bool hostageHold = false;
		try
		{
			string text = KatHold.HeldByOther(victim);
			hostageHold = (text != null && text.IndexOf("Hostage", StringComparison.OrdinalIgnoreCase) >= 0) || IsHostage(victim);
		}
		catch
		{
		}
		bool flag5 = Recent71(_blockAt71, victim, GrabCutRule09971.TailMs);
		bool realKnifeRecent = Recent71(_knifeReal71, victim, GrabCutRule09971.RealKnifeMs);
		bool flag6 = GrabCutExecute09971(victim, damager);
		if (GrabCutRule09971.Decide(enabled: true, flag, flag2, dmg, flag6, flag3, flag4, hostageHold, flag5, realKnifeRecent) == GrabCutRule09971.Verdict.Block)
		{
			_blockAt71[victim] = Now;
			_gcBlocked71++;
			_gcLastPed71 = victim;
			_gcLastBlockAt71 = Now;
			Log.Info("[GRABCUT] ped " + victim + ": " + GrabCutRule09971.Why(flag2, flag4, hostageHold, flag5) + " (reported=" + Cfg.Calibers.NameOf(reported) + " 0x" + reported.ToString("X8") + ", held/used=" + Cfg.Calibers.NameOf(weapon) + ", dmg " + dmg.ToString("0.0", Inv) + ", grapple now=" + flag3 + " recent=" + flag4 + ", hostage hold=" + hostageHold + ", lying=" + LyingGeom71(victim) + ") -> blunt only, no knife wound, no throat cut");
			return 2725352035u;
		}
		if (flag2 && !flag)
		{
			_knifeReal71[victim] = Now;
		}
		if (flag && !flag6)
		{
			Log.Info("[GRABCUT] ped " + victim + ": the game's own kill move (dmg " + dmg.ToString("0", Inv) + ") is left alone - not a grab hit");
		}
		if (flag6)
		{
			_gcExecutes71++;
			_gcLastExecPed71 = victim;
			_gcLastExecAt71 = Now;
			Log.Info("[GRABCUT] ped " + victim + ": GROUND EXECUTE (lying >= " + GrabCutRule09971.GroundMs + " ms, close, not carried) - the knife hit stays a knife hit (reported=" + Cfg.Calibers.NameOf(reported) + ", dmg " + dmg.ToString("0.0", Inv) + ")");
		}
		return weapon;
	}

	private string GunBlowHookCmd(string arg)
	{
		switch ((arg ?? "").Trim().ToLowerInvariant())
		{
		case "status":
		case "":
		{
			string text7 = "gunblow " + (GunBlowNeedsMelee09973.Enabled ? "on" : "OFF") + ": gun-hash hits made bullets " + _gb73Count + ", real gun blows kept " + _gb73Whips + ((_gb73LastVictim != 0) ? (" | last bullet: " + (_gb73LastPlayer ? "PLAYER" : ("ped " + _gb73LastVictim)) + " (" + _gb73LastWhy + ")") : "");
			Log.Info("[GUNBLOW-TEST] " + text7);
			return text7;
		}
		case "run":
		{
			string text6 = GunBlowNeedsMelee09973.DryCheck(GunBlowNeedsMelee09973.Enabled, Cfg.GunBlowRange);
			Log.Info("[GUNBLOW-TEST] " + text6);
			return text6;
		}
		case "last":
		{
			if (!GunBlowNeedsMelee09973.Enabled)
			{
				string text = "FAIL gunblow: [Hits] GunBlowNeedsMelee=false = 0.9.9.72, a far gunshot can still be read as a pistol-whip";
				Log.Info("[GUNBLOW-TEST] " + text);
				return text;
			}
			if (_gb73LastVictim == 0)
			{
				string text2 = "INFO gunblow last: no gun-hash hit was refused as a gun blow yet this session - get shot by a man standing 5+ m away (rifle or revolver), then press again";
				Log.Info("[GUNBLOW-TEST] " + text2);
				return text2;
			}
			Patients.TryGetValue(_gb73LastVictim, out var value);
			if (value == null)
			{
				string text3 = "INFO gunblow last: victim " + _gb73LastVictim + " is not tracked any more - repeat the test";
				Log.Info("[GUNBLOW-TEST] " + text3);
				return text3;
			}
			List<Wound> list = value.Wounds.Where((Wound w) => w != null).ToList();
			string text4 = ((list.Count == 0) ? "no wounds" : string.Join(", ", list.Select((Wound w) => w.Type.ToString() + "(" + Names.Part(w.Part) + ")")));
			bool flag = list.Any((Wound w) => w.Type != WoundType.Bruise && w.Type != WoundType.Concussion);
			string text5 = (flag ? "PASS" : "FAIL") + " gunblow last: " + (_gb73LastPlayer ? "PLAYER" : ("ped " + _gb73LastVictim)) + " wounds now: " + text4 + " | a far gunshot must leave a bullet wound, not only a bruise / concussion (" + _gb73LastWhy + ")";
			Log.Info("[GUNBLOW-TEST] " + text5);
			return text5;
		}
		default:
			return "gunblow: give run, last or status";
		}
	}

	private GunBlowRules.Kind GunBlowAdjust09973(GunBlowRules.Kind blow, bool isDual, bool shotEv, bool meleeEv, bool gameMeleeFlag, float rangeM, int victim, bool victimIsPlayer, string gunName, float dmg)
	{
		try
		{
			bool closeMeleeFlag = GunBlowNeedsMelee09973.CloseMeleeFlag(gameMeleeFlag, rangeM, Cfg.GunBlowRange);
			GunBlowRules.Kind kind = GunBlowNeedsMelee09973.Adjust(blow, GunBlowNeedsMelee09973.Enabled, isDual, meleeEv, closeMeleeFlag);
			string text = GunBlowNeedsMelee09973.Reason(meleeEv, closeMeleeFlag, rangeM, shotEv);
			if (blow == GunBlowRules.Kind.PistolWhip && GunBlowNeedsMelee09973.Enabled && !isDual)
			{
				if (kind == GunBlowRules.Kind.Gunshot)
				{
					_gb73Count++;
					_gb73LastVictim = victim;
					_gb73LastAt = Now;
					_gb73LastWhy = text;
					_gb73LastPlayer = victimIsPlayer;
					Log.Info("[GUNBLOW] " + (victimIsPlayer ? "PLAYER" : ("ped " + victim)) + ": " + gunName + " hit dmg " + dmg.ToString("0.0") + " is NOT a gun blow (" + text + ") -> bullet wound");
				}
				else
				{
					_gb73Whips++;
				}
			}
			return kind;
		}
		catch (Exception ex)
		{
			Log.Dbg("gunblow adjust: " + ex.Message);
			return blow;
		}
	}

	private void HsNote(int victim, HeadBrainRule0956.Verdict v, float miss)
	{
		BsTest bsTest = _bsTest;
		if (bsTest != null && bsTest.Ped == victim && bsTest.HitAt == 0)
		{
			bsTest.HitAt = ((Now == 0) ? 1 : Now);
			bsTest.V = v;
			bsTest.Miss = miss;
		}
	}

	private string BrainSplitHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			if (_bsTest != null)
			{
				return "brainsplit armed on ped " + _bsTest.Ped + ((_bsTest.HitAt != 0) ? " (head hit seen, judging)" : " (waiting for a head hit)");
			}
			return "brainsplit idle (switch " + (HeadBrainRule0956.Enabled ? "on" : "off") + ", radius " + F1(HsRadius() * 100f) + " cm)";
		}
		if (text == "clear")
		{
			BsTest bsTest = _bsTest;
			_bsTest = null;
			if (bsTest != null)
			{
				Log.Info("[BRAINSPLIT-TEST] cleared ped " + bsTest.Ped);
			}
			if (bsTest != null)
			{
				return "brainsplit cleared";
			}
			return "brainsplit idle";
		}
		if (text != "run")
		{
			return "brainsplit: give run, clear or status";
		}
		if (_bsTest != null)
		{
			return "brainsplit already armed on ped " + _bsTest.Ped;
		}
		if (!HeadBrainRule0956.Enabled)
		{
			Log.Info("[BRAINSPLIT-TEST] INFO the switch is off ([Head] BrainOnlyInstantKill=false = 0.9.9.55): every head hit stays a brain hit, nothing armed");
			return "brainsplit: switch off";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[BRAINSPLIT-TEST] INFO no free living man within " + 20 + " m");
			return "brainsplit: no man within " + 20 + " m";
		}
		if (!Patients.ContainsKey(num))
		{
			Track(num, isPlayer: false);
		}
		_bsTest = new BsTest
		{
			Ped = num,
			StartAt = Now
		};
		Log.Info("[BRAINSPLIT-TEST] armed on ped " + num + " (brain radius " + F1(HsRadius() * 100f) + " cm): shoot him once in the head - first at the jaw / cheek / ear edge, a new man for the forehead / eye");
		return "brainsplit armed on ped " + num;
	}

	private void BrainSplitTestTick(int now)
	{
		BsTest bsTest = _bsTest;
		if (bsTest == null)
		{
			return;
		}
		if (bsTest.HitAt == 0)
		{
			if (now - bsTest.StartAt >= 120000)
			{
				Log.Info("[BRAINSPLIT-TEST] INFO ped " + bsTest.Ped + ": no head hit within " + 120 + " s - cleared");
				_bsTest = null;
			}
		}
		else if (now - bsTest.HitAt >= 3500)
		{
			Patients.TryGetValue(bsTest.Ped, out var value);
			bool flag = false;
			try
			{
				flag = !N.Exists(bsTest.Ped) || N.IsDead(bsTest.Ped);
			}
			catch
			{
			}
			if (value != null && value.State == PatientState.Dead)
			{
				flag = true;
			}
			string why;
			string text = HeadBrainRule0956.Judge(bsTest.V, flag, out why);
			Log.Info("[BRAINSPLIT-TEST] " + text + " ped " + bsTest.Ped + ": head hit " + bsTest.V.ToString() + " (line " + F1(bsTest.Miss * 100f) + " cm from the brain centre), " + (flag ? "DEAD" : "ALIVE") + " " + 3500 + " ms later" + ((why != null) ? (" - " + why) : ""));
			_bsTest = null;
		}
	}

	private static bool HcCtrlDown(uint c)
	{
		try
		{
			return Function.Call<bool>(17555624867233159754uL, new InputArgument[2] { 0, c }) || Function.Call<bool>(16309926292945926941uL, new InputArgument[2] { 0, c });
		}
		catch
		{
			return false;
		}
	}

	private bool HealCancelCheck(ActionRun a, int now)
	{
		if (!HealCancelRule09977.AnyOn || a == null)
		{
			return false;
		}
		if (_hcRun != a)
		{
			_hcRun = a;
			_hcKeyArmed = false;
			_hcMoveArmed = false;
			_hcStart = now;
			if (HealCancelRule09977.Prompt && ((a.Self && HealCancelRule09977.SelfKey) || (!a.Self && HealCancelRule09977.HTreatKey)))
			{
				Hint(HealCancelRule09977.PromptText(a.Self));
			}
		}
		bool stimulant = a.Current != null && (a.Current.Kind == TreatKind.Stimulant || DoctorDrug.Is(a.Current.Kind));
		bool flag = false;
		int key = (int)Cfg.SelfTreatKey.Key;
		if (key != 0 && !HealCancelRule09977.KeyForbidden(key) && GameFocused())
		{
			flag = (GetAsyncKeyState(key) & 0x8000) != 0;
		}
		if (!a.Self && !flag && GameFocused())
		{
			flag = HcCtrlDown(HcWhistle);
		}
		bool moveDown = false;
		if (HealCancelRule09977.MoveKey && GameFocused())
		{
			uint[] hcMoveCtrls = HcMoveCtrls;
			for (int i = 0; i < hcMoveCtrls.Length; i++)
			{
				if (HcCtrlDown(hcMoveCtrls[i]))
				{
					moveDown = true;
					break;
				}
			}
		}
		int num = HealCancelRule09977.Decide(a.Self, stimulant, flag, moveDown, ref _hcKeyArmed, ref _hcMoveArmed, now - _hcStart);
		if (num == 0)
		{
			return false;
		}
		string dict = a.Dict;
		string anim = a.Anim;
		_hcCancels++;
		Log.Info(HealCancelRule09977.Line(a.Self ? "self treatment" : ("treat on ped " + ((a.P != null) ? a.P.Ped : 0)), num) + " at step " + (a.Index + 1) + "/" + ((a.Queue != null) ? a.Queue.Count : 0) + ((a.Current != null) ? (" (" + a.Current.Kind.ToString() + ")") : "") + ", chained steps dropped, anim " + (dict ?? "none") + "/" + (anim ?? "-") + " [UNPROVEN in game]");
		CancelAction((num == 1) ? "cancelled" : "you moved");
		_hcRun = null;
		if (dict != null)
		{
			_hcDict = dict;
			_hcAnim = anim;
			_hcVerifyAt = now + 400;
			_hcVerifyN = 3;
		}
		return true;
	}

	private void HealCancelVerifyTick(int now)
	{
		if (_hcVerifyN <= 0 || _hcDict == null || now < _hcVerifyAt)
		{
			return;
		}
		_hcVerifyN--;
		_hcVerifyAt = now + 400;
		try
		{
			if (_player == 0 || !N.Exists(_player))
			{
				_hcVerifyN = 0;
			}
			else if (N.IsPlayingAnim(_player, _hcDict, _hcAnim))
			{
				N.StopAnim(_player, _hcDict, _hcAnim);
				Log.Info("[HEALCANCEL] clip " + _hcDict + "/" + _hcAnim + " was still playing after the cancel - stopped again (" + (3 - _hcVerifyN) + "/3)");
			}
			else
			{
				Log.Dbg("[HEALCANCEL] clean: clip " + _hcDict + "/" + _hcAnim + " not playing after the cancel");
				_hcVerifyN = 0;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("healcancel verify: " + ex.Message);
			_hcVerifyN = 0;
		}
	}

	internal bool CancelTreatmentBy(int patient, string why)
	{
		try
		{
			if (!HealerCancelApi09978.Enabled)
			{
				Log.Info("npc healer: cancel API off ([HealCancel] MedicApi=false)");
				return false;
			}
			if (patient == 0)
			{
				return false;
			}
			bool flag = false;
			foreach (HealJob item in _healJobs.Values.ToList())
			{
				if (item.Patient == patient)
				{
					HealCancel(item, "api: " + (string.IsNullOrEmpty(why) ? "cancelled" : why));
					flag = true;
				}
			}
			if (!flag)
			{
				Log.Info("npc healer: cancel API: no running job on patient " + patient);
			}
			return flag;
		}
		catch (Exception ex)
		{
			Log.Info("npc healer: cancel API error " + ex.Message);
			return false;
		}
	}

	private void ArrowHeadRealism09980(Patient p, Org org2, HitInput hit, HitResult hr, CaliberProfile prof, int now, List<string> list2)
	{
		try
		{
			if (p == null || org2 == null || hit == null || hr == null || list2 == null)
			{
				return;
			}
			bool freshHeadFracture = p.Wounds.Any((Wound w) => w != null && w.Type == WoundType.Fracture && w.Part == BodyPart.Head && w.AgeSec < 0.5f);
			float num = -1f;
			Vec3 value;
			Vec3 value2;
			if (hr.NonBrainHead)
			{
				num = hr.BrainMissM;
			}
			else if (hit.Bones.TryGetValue(21030, out value) && hit.Bones.TryGetValue(14283, out value2) && !hit.Impact.IsZero && !hit.Shooter.IsZero)
			{
				Vec3 vec = value + (value - value2).Normalized * 0.05f;
				Vec3 normalized = (hit.Impact - hit.Shooter).Normalized;
				Vec3 vec2 = vec - hit.Shooter;
				num = (vec2 - normalized * Vec3.Dot(vec2, normalized)).Length;
			}
			Arrows09980.Outcome outcome = Arrows09980.Decide(Arrows09980.HeadRealism, isArrow: true, headHit: true, org2.PendingDeath != null, freshHeadFracture, num);
			if (outcome != 0 && outcome != Arrows09980.Outcome.Kill)
			{
				Wound wound = p.Wounds.LastOrDefault((Wound w) => w != null && w.Type == WoundType.Flesh && w.Part == BodyPart.Head && w.AgeSec < 0.5f) ?? p.AddWound(WoundType.Flesh, BodyPart.Head, now);
				wound.Severity = Math.Max(wound.Severity, Arrows09980.Bleed(Arrows09980.HeadBleed));
				if (wound.Caliber.Length == 0)
				{
					wound.Caliber = ((prof != null) ? prof.Name : "Arrow");
				}
				if (Arrows09980.Lodges(outcome))
				{
					wound.Lodged = true;
					wound.LodgedMult = Arrows09980.LodgedMult(prof?.LodgedBleedMult ?? 0.35f);
					wound.TrackText = ((outcome == Arrows09980.Outcome.BoneLodged) ? "arrow lodged in the skull" : "arrow lodged in the face");
				}
				else
				{
					wound.Lodged = false;
					wound.LodgedMult = 1f;
					wound.TrackText = "arrow glanced off the skull: scalp cut";
				}
				if (!p.Wounds.Any((Wound w) => w != null && w.Type == WoundType.Concussion && w.Part == BodyPart.Head))
				{
					p.AddWound(WoundType.Concussion, BodyPart.Head, now);
				}
				if (Arrows09980.DropHere(outcome, Arrows09980.LodgedDown) && !org2.Down && !org2.Unconscious)
				{
					OrgCollapse(p.Ped, forever: false);
				}
				list2.Add(Arrows09980.CardLine(outcome));
				Log.Info("[ARROWHEAD80] ped " + p.Ped + " " + outcome.ToString() + " (line " + ((num < 0f) ? "?" : ((num * 100f).ToString("0.0", CultureInfo.InvariantCulture) + " cm")) + " off the brain centre): head bleed x" + wound.Severity.ToString("0.0#", CultureInfo.InvariantCulture) + (wound.Lodged ? ", arrow lodged (dressing pulls it)" : "") + ", concussion, ALIVE");
			}
		}
		catch (Exception ex)
		{
			Log.Error("arrowhead80: " + ex.Message);
		}
	}

	private void BlastRefine09980(BlastRule0969.Plan plan, string src, float dist)
	{
		try
		{
			Blast09980.Refine(plan, src == "fire bottle", dist, BlastRule0969.CloseM, BlastRule0969.MidM, (int n) => _blastRng0969.Next(n));
		}
		catch (Exception ex)
		{
			Log.Error("[BLAST80] " + ex.Message);
		}
	}

	private void PotionBlood09980(PotionRule0970.Kind k, int now)
	{
		try
		{
			float num = Potions09980.OnDrink(_pot0970, k, now);
			if (num > 0f)
			{
				Log.Info("[POTIONS] Health Cure blood: +" + num.ToString("0.#", CultureInfo.InvariantCulture) + " blood over " + Potions09980.RegularBloodSec.ToString("0.#", CultureInfo.InvariantCulture) + " s when not bleeding (0.9.9.80 [Potions] BloodRestore)");
			}
		}
		catch (Exception ex)
		{
			Log.Error("potion blood80: " + ex.Message);
		}
	}

	private bool PlayerGameDead09981()
	{
		try
		{
			return N.IsDead(_player);
		}
		catch
		{
			return false;
		}
	}

	private void PlayerHpWrite09981(int to)
	{
		N.SetHealth(_player, to, 0);
		_lastPlayerHp = N.Health(_player);
		_playerHpWriteAt = Now;
		_snap[_player] = new Snap
		{
			Hp = _lastPlayerHp,
			Dead = false,
			SeenMs = Now
		};
	}

	private int SnapHp09981()
	{
		if (!_snap.TryGetValue(_player, out var value))
		{
			return 0;
		}
		return value.Hp;
	}

	private void PlayerMeleeRestore09981(float dmg)
	{
		if (!PlayerMelee09981.RestoreOnDrop)
		{
			return;
		}
		bool num = PlayerGameDead09981();
		int num2 = N.Health(_player);
		if (num)
		{
			Log.Info(PlayerMelee09981.LateLog(dmg, "BUG-023 dropped the hit"));
			return;
		}
		int num3 = PlayerMelee09981.RestoreTarget(enabled: true, gameDead: false, num2, SnapHp09981(), (int)dmg, N.MaxHealth(_player));
		if (num3 >= 0)
		{
			PlayerHpWrite09981(num3);
			Log.Info(PlayerMelee09981.RestoreLog(num2, num3, dmg));
		}
	}

	private float PlayerMeleeCap09981(float dmg)
	{
		if (PlayerMelee09981.MaxHitFraction <= 0f)
		{
			return dmg;
		}
		int maxHp = N.MaxHealth(_player);
		int num = PlayerMelee09981.Allowed(PlayerMelee09981.MaxHitFraction, maxHp);
		if (dmg <= (float)num)
		{
			return dmg;
		}
		if (PlayerGameDead09981())
		{
			Log.Info(PlayerMelee09981.LateLog(dmg, "NPC melee over the cap"));
			return dmg;
		}
		int num2 = N.Health(_player);
		int num3 = PlayerMelee09981.CapTarget(PlayerMelee09981.MaxHitFraction, gameDead: false, num2, SnapHp09981(), (int)dmg, maxHp);
		if (num3 >= 0)
		{
			PlayerHpWrite09981(num3);
			Log.Info(PlayerMelee09981.CapLog(num2, num3, dmg, num));
		}
		return Math.Min(dmg, num);
	}

	private void NameSyncOrg09981(Patient p, Org o, int now)
	{
		if (NameSync09981.Enabled && p != null && !p.IsPlayer && o != null && (!_nsNext09981.TryGetValue(p.Ped, out var value) || NameSync09981.Due(now, value)))
		{
			if (_nsNext09981.Count > 256)
			{
				_nsNext09981.Clear();
			}
			_nsNext09981[p.Ped] = now + NameSync09981.EveryMs;
			string text = (DeadNameCore.NemesisFirst ? NameSync09981.Pick(HmNameFrom("NemesisMod.v1.NameOf", p.Ped), HmNameFrom("OutfitMod.v1.NameOf", p.Ped), HmNameFrom("OutfitMod.v1.ClaimedName", p.Ped)) : NameSync09981.Pick(HmNameFrom("OutfitMod.v1.NameOf", p.Ped), HmNameFrom("NemesisMod.v1.NameOf", p.Ped), HmNameFrom("OutfitMod.v1.ClaimedName", p.Ped)));
			if (NameSync09981.ShouldReplace(enabled: true, o.Name, text))
			{
				string name = o.Name;
				o.Name = text;
				o.MindKnown = false;
				Log.Info(NameSync09981.Line(p.Ped, name, text));
			}
		}
	}

	private void HubHoldTick()
	{
		if (!Cfg.Enabled)
		{
			return;
		}
		int gameTime = Game.GameTime;
		if (gameTime < _hubNext && _hubNext - gameTime < 5000)
		{
			return;
		}
		_hubNext = gameTime + Math.Max(50, KatHold.SweepEveryMs);
		bool flag = KatHold.PlayerDown();
		if (!flag)
		{
			try
			{
				flag = _downedIsDowned != null && _downedIsDowned();
			}
			catch
			{
			}
		}
		if (flag)
		{
			if (_healJobs.Count > 0)
			{
				foreach (HealJob item in _healJobs.Values.ToList())
				{
					HealCancel(item, "you went down");
				}
			}
			if (_action != null && !_action.Self)
			{
				CancelAction("you went down");
			}
			if (!_hubDownLogged)
			{
				_hubDownLogged = true;
				Log.Info("hub: you are down - NPC healers and your treatment of others stop");
			}
		}
		else
		{
			_hubDownLogged = false;
		}
		_hubKo.Clear();
		_hubCare.Clear();
		_hubHealer.Clear();
		foreach (Patient value2 in Patients.Values)
		{
			if (value2 == null || value2.IsPlayer || value2.Ped == 0)
			{
				continue;
			}
			try
			{
				if (!N.Exists(value2.Ped) || N.IsDead(value2.Ped))
				{
					continue;
				}
				string why;
				if (Cfg.HubClaimOnlyOutCold)
				{
					if (InBluntKo(value2.Ped) || IsLeftForDead(value2.Ped) || (OrgOn && _org.TryGetValue(value2.Ped, out var value) && value != null && value.Unconscious))
					{
						_hubKo.Add(value2.Ped);
					}
				}
				else if (InBluntKo(value2.Ped) || IsLeftForDead(value2.Ped) || (OrgOn && OrgIsOut(value2.Ped)) || OrgCantStand(value2, out why))
				{
					_hubKo.Add(value2.Ped);
				}
			}
			catch
			{
			}
		}
		if (_action != null && !_action.Self && _action.P != null && _action.P.Ped != 0)
		{
			_hubCare.Add(_action.P.Ped);
		}
		foreach (HealJob value3 in _healJobs.Values)
		{
			_hubHealer.Add(value3.Healer);
			_hubCare.Add(value3.Patient);
		}
		KatHold.Sync(_hubKo, 2);
		KatHold.Sync(_hubCare, 3);
		KatHold.Sync(_hubHealer, 6);
	}

	private static List<uint> KlGunsOf(int p)
	{
		List<uint> list = new List<uint>();
		uint[] firearms = KnifeLootRule0972.Firearms;
		foreach (uint num in firearms)
		{
			bool flag = false;
			try
			{
				flag = WEAPON.HAS_PED_GOT_WEAPON(p, num, 0, p3: false);
			}
			catch
			{
			}
			if (flag)
			{
				list.Add(num);
			}
		}
		return list;
	}

	private bool KlOwnsAny(int p, List<uint> guns)
	{
		foreach (uint gun in guns)
		{
			bool flag = false;
			try
			{
				flag = WEAPON.HAS_PED_GOT_WEAPON(p, gun, 0, p3: false);
			}
			catch
			{
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	private int KlPickupsWithin(Vector3 c, float r, out float nearest)
	{
		int num = 0;
		nearest = -1f;
		try
		{
			Prop[] array = World.GetAllObjects() ?? new Prop[0];
			for (int i = 0; i < array.Length; i++)
			{
				int handle = array[i].Handle;
				if (handle == 0)
				{
					continue;
				}
				Vector3 a;
				try
				{
					a = N.Coords(handle);
				}
				catch
				{
					continue;
				}
				float num2 = Dist(a, c);
				if (num2 > r)
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				try
				{
					flag = OBJECT.IS_OBJECT_A_PORTABLE_PICKUP(handle);
				}
				catch
				{
				}
				try
				{
					flag2 = OBJECT.DOES_PICKUP_OBJECT_EXIST(handle);
				}
				catch
				{
				}
				if (flag || flag2)
				{
					num++;
					if (nearest < 0f || num2 < nearest)
					{
						nearest = num2;
					}
				}
			}
		}
		catch
		{
		}
		return num;
	}

	private static string KlHex(List<uint> g)
	{
		if (g == null || g.Count == 0)
		{
			return "none";
		}
		List<string> list = new List<string>();
		foreach (uint item in g)
		{
			list.Add("0x" + item.ToString("X8"));
		}
		return string.Join(",", list);
	}

	private void KnifeLootTick0972(int now)
	{
		if (!KnifeLootRule0972.Enabled || _player == 0 || (now - _klAt < 500 && now >= _klAt))
		{
			return;
		}
		_klAt = now;
		Vector3 b = N.Coords(_player);
		bool youBlade = false;
		try
		{
			uint num = N.HeldWeapon(_player);
			youBlade = num != 0 && num != 2725352035u && SafeMelee(num);
		}
		catch
		{
		}
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (handle == 0 || handle == _player || !N.Exists(handle))
				{
					continue;
				}
				if (N.IsDead(handle))
				{
					if (_kl.TryGetValue(handle, out var value) && value.DeadAt == 0)
					{
						value.DeadAt = ((now == 0) ? 1 : now);
						value.YouBlade = youBlade;
						try
						{
							value.MissionAtDeath = N.IsMissionEntity(handle);
						}
						catch
						{
						}
						try
						{
							value.Stabs = StabsOf(handle);
						}
						catch
						{
						}
					}
				}
				else
				{
					if (Dist(N.Coords(handle), b) > KnifeLootRule0972.RangeM)
					{
						continue;
					}
					bool flag = false;
					try
					{
						flag = N.IsHuman(handle);
					}
					catch
					{
					}
					if (!flag)
					{
						continue;
					}
					List<uint> list = KlGunsOf(handle);
					if (list.Count == 0)
					{
						_kl.Remove(handle);
						continue;
					}
					if (!_kl.TryGetValue(handle, out var value2))
					{
						value2 = new KlSeen();
						_kl[handle] = value2;
					}
					value2.Guns = list;
					if (_klFlagged.Add(handle))
					{
						try
						{
							Function.Call(5146179700877021608uL, handle, true);
						}
						catch
						{
						}
					}
				}
			}
		}
		catch
		{
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, KlSeen> item in _kl)
		{
			int key = item.Key;
			KlSeen value3 = item.Value;
			if (value3.DeadAt == 0)
			{
				if (!N.Exists(key))
				{
					list2.Add(key);
				}
				continue;
			}
			if (!N.Exists(key))
			{
				list2.Add(key);
				continue;
			}
			bool flag2 = false;
			try
			{
				flag2 = N.IsDead(key);
			}
			catch
			{
			}
			if (!flag2)
			{
				value3.DeadAt = 0;
				value3.Logged = false;
				continue;
			}
			int num2 = now - value3.DeadAt;
			Vector3 c = N.Coords(key);
			bool flag3 = KlOwnsAny(key, value3.Guns);
			bool flag4 = false;
			try
			{
				flag4 = N.IsMissionEntity(key);
			}
			catch
			{
			}
			string text = SafeHoldInfo(key);
			bool heldByMod = text != null && text.IndexOf("KatHold=nobody", StringComparison.Ordinal) < 0 && text.IndexOf("KatHold=", StringComparison.Ordinal) >= 0;
			float nearest = -1f;
			int num3 = 0;
			if (num2 >= KnifeLootRule0972.SettleMs)
			{
				num3 = KlPickupsWithin(c, KnifeLootRule0972.DiagRadiusM, out nearest);
			}
			bool pickupNear = num3 > 0 && nearest >= 0f && nearest <= KnifeLootRule0972.PickupNearM;
			int num4 = KnifeLootRule0972.AfterDeath(on: true, num2, flag3, pickupNear, flag4, heldByMod, value3.Released, (value3.ReleasedAt == 0) ? (-1) : (now - value3.ReleasedAt), value3.Dropped);
			if (num4 == 0)
			{
				continue;
			}
			if (!value3.Logged && num4 != 4)
			{
				value3.Logged = true;
				_klDiag++;
				Log.Info("[KNIFELOOT] dead ped " + key + " " + num2 + " ms | " + ((value3.Stabs > 0) ? ("knifed " + value3.Stabs + "x") : "no stab on record") + (value3.YouBlade ? ", you held a blade" : "") + " | guns at death " + KlHex(value3.Guns) + " still on him=" + (flag3 ? "yes" : "no") + " | mission at death=" + (value3.MissionAtDeath ? "yes" : "no") + " now=" + (flag4 ? "yes" : "no") + " | " + text + " | pickups within " + KnifeLootRule0972.DiagRadiusM.ToString("0") + " m: " + num3 + ((nearest >= 0f) ? (" (nearest " + nearest.ToString("0.0") + " m)") : "") + " -> " + num4 switch
				{
					2 => "drop his gun as a pickup", 
					1 => "give the corpse back to the game", 
					_ => "nothing to do", 
				});
			}
			switch (num4)
			{
			case 3:
			case 4:
				list2.Add(key);
				continue;
			case 1:
			{
				if (_bodyHold099118.Contains(key))
				{
					continue;
				}
				value3.Released = true;
				value3.ReleasedAt = ((now == 0) ? 1 : now);
				try
				{
					N.NoLongerNeeded(key);
					_klReleases++;
				}
				catch (Exception ex)
				{
					Log.Dbg("[KNIFELOOT] release: " + ex.Message);
				}
				bool flag5 = true;
				try
				{
					flag5 = N.IsMissionEntity(key);
				}
				catch
				{
				}
				Log.Info("[KNIFELOOT] dead ped " + key + ": mission flag held by no mod - corpse given back to the game (SET_ENTITY_AS_NO_LONGER_NEEDED) -> mission=" + (flag5 ? "yes (game kept it)" : "no"));
				continue;
			}
			}
			value3.Dropped = true;
			List<string> list3 = new List<string>();
			foreach (uint gun in value3.Guns)
			{
				bool flag6 = false;
				try
				{
					flag6 = WEAPON.HAS_PED_GOT_WEAPON(key, gun, 0, p3: false);
				}
				catch
				{
				}
				if (flag6)
				{
					int num5 = 0;
					try
					{
						num5 = Math.Max(0, WEAPON.GET_AMMO_IN_PED_WEAPON(key, gun));
					}
					catch
					{
					}
					try
					{
						Function.Call(2344713528402755814uL, key, gun, 0f, 0.6f, 0f, num5);
					}
					catch (Exception ex2)
					{
						Log.Error("[KNIFELOOT] drop: " + ex2.Message);
					}
					bool flag7 = true;
					try
					{
						flag7 = !WEAPON.HAS_PED_GOT_WEAPON(key, gun, 0, p3: false);
					}
					catch
					{
					}
					if (flag7)
					{
						_klDrops++;
					}
					list3.Add("0x" + gun.ToString("X8") + " " + num5 + " rds -> " + (flag7 ? "on the ground" : "STILL ON HIM"));
				}
			}
			float nearest2;
			int num6 = KlPickupsWithin(c, KnifeLootRule0972.DiagRadiusM, out nearest2);
			Log.Info("[KNIFELOOT] dead ped " + key + " (mission=" + (flag4 ? "yes" : "no") + "): dropped " + ((list3.Count == 0) ? "nothing" : string.Join("; ", list3)) + " | pickups within 5 m now: " + num6);
		}
		foreach (int item2 in list2)
		{
			_kl.Remove(item2);
			_klFlagged.Remove(item2);
		}
		if (_kl.Count > 256)
		{
			_kl.Clear();
			_klFlagged.Clear();
		}
	}

	private string KnifeLootHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "knifeloot " + (KnifeLootRule0972.Enabled ? "on" : "off") + " releaseMission=" + KnifeLootRule0972.ReleaseMission + ": diag " + _klDiag + ", releases " + _klReleases + ", drops " + _klDrops + ((_kltPed != 0) ? (", test running on ped " + _kltPed) : "");
		}
		if (text != "run")
		{
			return "knifeloot: give run or status";
		}
		if (!KnifeLootRule0972.Enabled)
		{
			Log.Info("[KNIFELOOT-TEST] INFO the switch is off ([KnifeLoot] Enabled=false = 0.9.9.71): nothing done");
			return "knifeloot: switch off";
		}
		if (_kltPed != 0)
		{
			return "knifeloot already running on ped " + _kltPed;
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[KNIFELOOT-TEST] INFO no free living man within " + 20 + " m");
			return "knifeloot: no man";
		}
		List<uint> list = KlGunsOf(num);
		if (list.Count == 0)
		{
			Log.Info("[KNIFELOOT-TEST] INFO ped " + num + " has no real gun - spawn an armed man and run again");
			return "knifeloot: he has no gun";
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			value = Track(num, isPlayer: false);
		}
		if (value == null)
		{
			return "knifeloot: could not track him";
		}
		try
		{
			KnifeLootTick0972(Now + 1000);
		}
		catch
		{
		}
		if (!_kl.ContainsKey(num))
		{
			_kl[num] = new KlSeen
			{
				Guns = list
			};
		}
		bool flag = false;
		try
		{
			flag = N.IsMissionEntity(num);
		}
		catch
		{
		}
		_kltPed = num;
		_kltAt = ((Now == 0) ? 1 : Now);
		_kltGuns = list.Count;
		value.Killer = _player;
		Log.Info("[KNIFELOOT-TEST] START ped " + num + " guns " + KlHex(list) + " mission=" + (flag ? "yes" : "no") + " - killing him with Wounds' own kill (knife-kill stand-in)");
		Kill(value, "TestBench knifeloot (knife-kill stand-in)");
		return "knifeloot started on ped " + num;
	}

	private void KnifeLootTestTick(int now)
	{
		if (_kltPed != 0 && now - _kltAt >= 4500)
		{
			int kltPed = _kltPed;
			_kltPed = 0;
			bool flag = N.Exists(kltPed);
			Vector3 c = (flag ? N.Coords(kltPed) : N.Coords(_player));
			float nearest;
			int num = KlPickupsWithin(c, KnifeLootRule0972.DiagRadiusM, out nearest);
			bool pickupNear = num > 0 && nearest >= 0f && nearest <= KnifeLootRule0972.PickupNearM;
			bool flag2 = false;
			try
			{
				flag2 = flag && KlOwnsAny(kltPed, (KnifeLootRule0972.Firearms.Length != 0) ? new List<uint>(KnifeLootRule0972.Firearms) : new List<uint>());
			}
			catch
			{
			}
			bool flag3 = false;
			try
			{
				flag3 = flag && N.IsMissionEntity(kltPed);
			}
			catch
			{
			}
			string why;
			string text = KnifeLootRule0972.Judge(_kltGuns, pickupNear, flag2, flag3, out why);
			Log.Info("[KNIFELOOT-TEST] " + text + " ped " + kltPed + " dead=" + ((flag && N.IsDead(kltPed)) ? "yes" : "no") + " pickups within 5 m=" + num + " gunStillOnHim=" + (flag2 ? "yes" : "no") + " mission=" + (flag3 ? "yes" : "no") + ((why != null) ? (" - " + why) : "") + " | now walk up and try Pick up / loot: that is the real check");
		}
	}

	private bool KoClipOn()
	{
		return KoClipSwitch();
	}

	private string KoPunchHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			if (_kop != null)
			{
				return "kopunch running: " + _kop.Mode + " ped " + _kop.Ped + " hits " + _kop.Hits + " phase " + _kop.Phase;
			}
			return "kopunch idle";
		}
		if (text == "clear")
		{
			if (_kop != null)
			{
				Log.Info("[KOPUNCH-TEST] cleared by TestBench");
			}
			_kop = null;
			return "kopunch cleared";
		}
		KoPunchRule0951.ParseArg2(text, out var mode, out var flinch, out var dmg);
		if (mode.Length == 0)
		{
			return "kopunch: give bound, cuffed or free";
		}
		if (_kop != null)
		{
			return "kopunch already running (" + _kop.Mode + " ped " + _kop.Ped + ")";
		}
		int num = KoPunchPick(mode != "free", mode == "cuffed");
		int num2 = (int)((mode == "cuffed") ? 45f : 20f);
		if (num == 0)
		{
			string text2 = ((mode == "cuffed") ? "cuffed man standing upright (a man Hostage holds)" : ((mode == "bound") ? "tied captive (a man Hostage holds)" : "free man"));
			Log.Info("[KOPUNCH-TEST] INFO " + mode + ": no " + text2 + " within " + num2 + " m");
			return "kopunch: no " + text2 + " within " + num2 + " m";
		}
		_koOrdersEver.TryGetValue(num, out var value);
		_kop = new KoPunchRun
		{
			Ped = num,
			Mode = mode,
			Flinch = flinch,
			Dmg = dmg,
			NextHitAt = Now,
			OrdersAtStart = value,
			FailsAtStart = _kofailCount,
			StartedAt = Now
		};
		Log.Info("[KOPUNCH-TEST] begin " + mode + " ped " + num + ": " + 7 + " head hits at " + 400 + " ms, dmg " + dmg.ToString("0") + ", flinch " + (flinch ? "on" : "off") + ", HostageKoClip " + (KoClipOn() ? "on" : "off") + ", HostageKoClip2 " + (KoFix2() ? "on" : "off") + ", hostage=" + IsHostage(num) + ", rag=" + N.IsRagdoll(num) + ", upright=" + StandingUpright(num) + KoPunchStartState(num));
		return "kopunch started on " + mode + " ped " + num;
	}

	private string KoPunchStartState(int ped)
	{
		int num = -1;
		int num2 = -1;
		bool flag = false;
		bool flag2 = false;
		try
		{
			num = N.TaskStatus(ped, 17943510727269112360uL);
		}
		catch
		{
		}
		try
		{
			num2 = N.TaskStatus(ped, 4804324860836235237uL);
		}
		catch
		{
		}
		try
		{
			flag = Function.Call<bool>(1337421676636164053uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			flag2 = Function.Call<bool>(8423237306564019845uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		return ", cuffed=" + (flag2 ? "Y" : "N") + " canRagdoll=" + (flag ? "Y" : "N") + " rawKOstatus=" + num + "/" + num2;
	}

	private int KoPunchPick(bool bound, bool cuffedUpright = false)
	{
		int result = 0;
		float num = (cuffedUpright ? 45f : 20f);
		Vector3 b = N.Coords(_player);
		IEnumerable<int> enumerable;
		if (bound)
		{
			lock (_hostages)
			{
				enumerable = _hostages.ToArray();
			}
		}
		else
		{
			List<int> list = new List<int>();
			Ped[] array = World.GetAllPeds() ?? new Ped[0];
			foreach (Ped ped in array)
			{
				list.Add(ped.Handle);
			}
			enumerable = list;
		}
		foreach (int item in enumerable)
		{
			try
			{
				if (item == 0 || item == _player || !N.Exists(item) || N.IsDead(item) || !N.IsHuman(item) || N.IsHogtied(item) || N.IsBeingHogtied(item))
				{
					continue;
				}
				bool flag = IsHostage(item);
				if (bound == flag)
				{
					if (!cuffedUpright)
					{
						goto IL_0153;
					}
					bool flag2 = false;
					try
					{
						flag2 = Function.Call<bool>(8423237306564019845uL, new InputArgument[1] { item });
					}
					catch
					{
					}
					if (flag2 && StandingUpright(item) && !N.IsRagdoll(item) && !N.IsGettingUp(item))
					{
						goto IL_0153;
					}
				}
				goto end_IL_00ad;
				IL_0153:
				if (bound || (!InBluntKo(item) && !IsLeftForDead(item) && !PedIsCarried(item) && !N.IsInVehicle(item) && !N.IsOnMount(item) && !Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { item })))
				{
					float num2 = Dist(N.Coords(item), b);
					if (num2 < num)
					{
						num = num2;
						result = item;
					}
				}
				end_IL_00ad:;
			}
			catch
			{
			}
		}
		return result;
	}

	private void KoPunchTick(int now)
	{
		KoPunchRun kop = _kop;
		if (kop == null)
		{
			return;
		}
		try
		{
			if (!N.Exists(kop.Ped) || N.IsDead(kop.Ped))
			{
				Log.Info("[KOPUNCH-TEST] INFO " + kop.Mode + " ped " + kop.Ped + ": the man died or vanished (" + kop.Hits + " hits)");
				_kop = null;
				return;
			}
			if (kop.Phase == 0)
			{
				if (now - kop.NextHitAt < 0)
				{
					return;
				}
				bool flag = InBluntKo(kop.Ped);
				if (!KoPunchRule0951.MoreHits(kop.Hits, flag))
				{
					kop.Phase = 1;
					if (!flag)
					{
						KoPunchFinish(kop, now, koRecorded: false, out var _);
						return;
					}
					Log.Info("[KOPUNCH-TEST] " + kop.Mode + " ped " + kop.Ped + ": hits done (" + kop.Hits + "), knock-out recorded at hit " + kop.KoAtHit + "; watching 3 s + 10 s");
					return;
				}
				if (kop.Flinch && kop.FlinchedAt == 0)
				{
					try
					{
						N.Ragdoll(kop.Ped, 250, 350);
					}
					catch
					{
					}
					kop.FlinchedAt = ((now == 0) ? 1 : now);
					kop.NextHitAt = now + 120;
					return;
				}
				Patients.TryGetValue(kop.Ped, out var value);
				value = value ?? Track(kop.Ped, isPlayer: false);
				if (value == null)
				{
					Log.Info("[KOPUNCH-TEST] INFO " + kop.Mode + " ped " + kop.Ped + ": Wounds could not track him");
					_kop = null;
					return;
				}
				bool num = InBluntKo(kop.Ped);
				_curGunBlow = false;
				_fistBone = 21030;
				GuardBlunt(kop.Ped, _player, kop.Dmg, BodyPart.Head, value);
				kop.Hits++;
				kop.LastHitAt = now;
				kop.FlinchedAt = 0;
				kop.NextHitAt = now + 400;
				if (!num && InBluntKo(kop.Ped) && kop.KoAtHit == 0)
				{
					kop.KoAtHit = kop.Hits;
				}
				return;
			}
			bool flag2 = false;
			bool ko = false;
			bool hogtied = false;
			bool flag3 = false;
			try
			{
				flag2 = N.IsRagdoll(kop.Ped);
			}
			catch
			{
			}
			try
			{
				ko = N.TaskRunning(kop.Ped, 17943510727269112360uL) || N.TaskRunning(kop.Ped, 4804324860836235237uL);
			}
			catch
			{
			}
			try
			{
				hogtied = N.IsHogtied(kop.Ped);
			}
			catch
			{
			}
			try
			{
				flag3 = StandingUpright(kop.Ped);
			}
			catch
			{
			}
			bool flag4 = KoPunchRule0951.IsDown2(flag2, flag3, hogtied);
			int num2 = now - kop.LastHitAt;
			if (kop.Phase == 1)
			{
				if (num2 >= 3000)
				{
					kop.Down3 = flag4;
					kop.Rag3 = flag2;
					kop.Ko3 = ko;
					kop.Up3 = flag3;
					kop.Raw3 = N.TaskStatus(kop.Ped, 17943510727269112360uL) + "/" + N.TaskStatus(kop.Ped, 4804324860836235237uL);
					kop.Phase = 2;
					kop.UpSince = ((!flag4) ? now : 0);
				}
				return;
			}
			if (flag4)
			{
				if (kop.UpSince != 0)
				{
					kop.LongestUp = Math.Max(kop.LongestUp, now - kop.UpSince);
					kop.UpSince = 0;
				}
			}
			else if (kop.UpSince == 0)
			{
				kop.UpSince = now;
			}
			else
			{
				kop.LongestUp = Math.Max(kop.LongestUp, now - kop.UpSince);
			}
			if (num2 >= 13000)
			{
				KoPunchFinish(kop, now, koRecorded: true, out var _);
			}
		}
		catch (Exception ex)
		{
			Log.Error("kopunch tick: " + ex.Message);
			_kop = null;
		}
	}

	private void KoPunchFinish(KoPunchRun k, int now, bool koRecorded, out string why)
	{
		_koOrdersEver.TryGetValue(k.Ped, out var value);
		int againOrders = Math.Max(0, value - k.OrdersAtStart);
		int koFails = Math.Max(0, _kofailCount - k.FailsAtStart);
		Log.Info(KoPunchRule0951.Line2(KoPunchRule0951.Judge(koRecorded, k.Down3, k.LongestUp, againOrders, koFails, out why), k.Mode, k.Ped, k.Hits, k.KoAtHit, k.Down3, k.Rag3, k.Up3, k.Raw3, k.LongestUp, againOrders, koFails, KoClipOn(), KoFix2(), why));
		_kop = null;
	}

	private string KoStatusHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "kostatus " + (KoStatusRule0962.Enabled ? "on" : "off");
		}
		if (text != "run")
		{
			return "kostatus: give run or status";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[KOSTATUS-TEST] INFO no free living man within " + 20 + " m");
			return "kostatus: no man";
		}
		int num2 = N.TaskStatus(num, 17943510727269112360uL);
		int num3 = N.TaskStatus(num, 4804324860836235237uL);
		bool flag = false;
		try
		{
			flag = StandingUpright(num);
		}
		catch
		{
		}
		bool flag2 = N.TaskRunning(num, 17943510727269112360uL) || N.TaskRunning(num, 4804324860836235237uL);
		bool flag3 = false;
		try
		{
			flag3 = IsOutCold(num);
		}
		catch
		{
		}
		string why;
		string text2 = KoStatusRule0962.Judge(flag, flag2, flag3, out why);
		if (!KoStatusRule0962.Enabled && text2 == "FAIL")
		{
			text2 = "INFO";
		}
		Log.Info("[KOSTATUS-TEST] " + text2 + " ped " + num + ": raw KOstatus=" + num2 + " KOHOGstatus=" + num3 + " upright=" + (flag ? "Y" : "N") + " koTaskRunning=" + (flag2 ? "Y" : "N") + " outCold=" + (flag3 ? "Y" : "N") + " switch=" + (KoStatusRule0962.Enabled ? "on" : "off") + ((why != null) ? (" - " + why) : ""));
		return "kostatus " + text2;
	}

	private void NoteGunActivity09979()
	{
		_gunActAt09979 = Now;
		_gunActSeen09979 = true;
	}

	private bool PollBulletWanted09979(bool fromPoll, bool victimIsPlayer, DamageKind kind, int damager, uint weapon, int victim, int bone, float dmg)
	{
		if (!Leftovers09979.PollBoneBullet)
		{
			return false;
		}
		bool landingRecorded = false;
		try
		{
			landingRecorded = FallHandledRecently(victim);
		}
		catch
		{
		}
		int msSinceGunHit = (_gunActSeen09979 ? (Now - _gunActAt09979) : (-1));
		if (!Leftovers09979.PollIsBullet(enabled: true, fromPoll, victimIsPlayer, kind == DamageKind.Fall, damager, weapon, bone, landingRecorded, msSinceGunHit, Leftovers09979.PollBulletWindowMs))
		{
			return false;
		}
		_pollBullets09979++;
		Log.Info("[POLLBULLET] ped " + victim + ": poll hit of " + dmg.ToString("0.0") + " with no damager / weapon, bone " + bone + ", no landing, gunfire " + msSinceGunHit + " ms ago -> filed as a bullet wound, not a fall/blunt bruise ([Hits] PollBoneBullet=false = 0.9.9.78)");
		return true;
	}

	private void RememberTorsoHoles09979(int ped, List<HitResult> results, CaliberProfile prof)
	{
		if (!Leftovers09979.ChestOnTop || results == null || results.Count == 0)
		{
			return;
		}
		bool pellets = prof != null && prof.Pellets > 1;
		bool smallEntryHolesActive = Cfg.SmallEntryWounds && Cfg.SmallEntryHoles;
		bool aliveAtHit = false;
		try
		{
			aliveAtHit = N.Exists(ped) && !N.IsDead(ped);
		}
		catch
		{
		}
		foreach (HitResult result in results)
		{
			if (result != null && HoleZone(result.Part) == 0 && result.Part != 0)
			{
				if (ChestHoleRule09977.WantsEntry(on: true, HolesRepaint, smallEntryHolesActive, pellets, 0, hasPart: true))
				{
					SmallEntryRules0953.PlaceEntry(0, result.Entry, result.Lat, result.H, out var u, out var v, out var rot);
					NoteTorsoHole09979(ped, new Hole
					{
						Zone = 0,
						U = u,
						V = v,
						Rot = rot,
						Scale = ChestHoleRule09977.EntryScale,
						Name = ChestHoleRule09977.EntryName
					});
				}
				if (Cfg.VanillaExitHoles && ExitHoleRules.Wants(vanillaMode: true, enabled: true, result.Lodged, result.Exit, pellets, aliveAtHit))
				{
					ExitHoleRules.Place(0, result.Entry, result.Lat, result.H, out var u2, out var v2, out var rot2);
					NoteTorsoHole09979(ped, new Hole
					{
						Zone = 0,
						U = u2,
						V = v2,
						Rot = rot2,
						Scale = Cfg.ExitHoleScale,
						Name = Cfg.ExitHoleName
					});
				}
			}
		}
	}

	private void NoteTorsoHole09979(int ped, Hole h)
	{
		if (!Leftovers09979.ChestOnTop || h == null || h.Zone != 0)
		{
			return;
		}
		if (!_torsoHoles09979.TryGetValue(ped, out var value))
		{
			if (_torsoHoles09979.Count > 64)
			{
				_torsoHoles09979.Clear();
				_topDue09979.Clear();
				_topLast09979.Clear();
				_torsoPack09979.Clear();
			}
			value = new List<Hole>();
			_torsoHoles09979[ped] = value;
		}
		if (value.Count >= 8)
		{
			value.RemoveAt(0);
		}
		value.Add(h);
	}

	private void ArmTorsoRepaint09979(int ped)
	{
		if (Leftovers09979.ChestOnTop && _torsoHoles09979.ContainsKey(ped) && !_topDue09979.ContainsKey(ped))
		{
			int value;
			int lastRepaintMs = (_topLast09979.TryGetValue(ped, out value) ? value : (-1));
			_topDue09979[ped] = Leftovers09979.RepaintDue(Now, lastRepaintMs, Leftovers09979.TopDelayMs, Leftovers09979.TopMinGapMs);
		}
	}

	private void TorsoRepaintTick09979(int now)
	{
		if (_topDue09979.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (KeyValuePair<int, int> item in _topDue09979)
		{
			if (now - item.Value >= 0)
			{
				(list ?? (list = new List<int>())).Add(item.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			_topDue09979.Remove(item2);
			try
			{
				if (!N.Exists(item2) || !_torsoHoles09979.TryGetValue(item2, out var value))
				{
					continue;
				}
				foreach (Hole item3 in value)
				{
					PaintHole(item2, item3);
				}
				_topLast09979[item2] = now;
				_topRepaints09979++;
				Log.Info("holes: [CHESTTOP] ped " + item2 + " torso: " + value.Count + " hole(s) painted again on top of the blood layer (additive, no wipe)");
			}
			catch (Exception ex)
			{
				Log.Error("chest on top: " + ex.Message);
			}
		}
	}

	private bool TorsoPackOk09979(int ped, Wound w, string pack)
	{
		if (!Leftovers09979.ChestOnTop || w == null || HoleZone(w.Part) != 0)
		{
			return true;
		}
		if (_torsoPack09979.Count > 400)
		{
			_torsoPack09979.Clear();
		}
		int item = ped * 2 + (((pack ?? "") == Cfg.BloodPackBack) ? 1 : 0);
		bool alreadyDone = _torsoPack09979.Contains(item);
		bool num = Leftovers09979.PackAllowed(enabled: true, torso: true, alreadyDone);
		if (num)
		{
			_torsoPack09979.Add(item);
			return num;
		}
		_packSkipped09979++;
		return num;
	}

	private HashSet<uint> DressModels09979()
	{
		if (_dressModels09979 != null)
		{
			return _dressModels09979;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		string[] array = new string[4] { Cfg.PropBandage, Cfg.PropTourniquet, Cfg.PropChestSeal, Cfg.PropSplint };
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = (array[i] ?? "").Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				string text = array2[j].Trim();
				if (text.Length > 0)
				{
					hashSet.Add(CaliberTable.Joaat(text));
				}
			}
		}
		return _dressModels09979 = hashSet;
	}

	private void OrphanSweepTick09979(int now)
	{
		if (!Leftovers09979.OrphanSweep || _player == 0 || now - _sweepNext09979 < 0)
		{
			return;
		}
		_sweepNext09979 = now + Leftovers09979.SweepEveryMs;
		try
		{
			HashSet<uint> hashSet = DressModels09979();
			if (hashSet.Count == 0)
			{
				return;
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			foreach (Dressing dressing in _dressings)
			{
				hashSet2.Add(dressing.Obj);
			}
			Vector3 b = N.Coords(_player);
			Prop[] array = World.GetAllObjects() ?? new Prop[0];
			for (int i = 0; i < array.Length; i++)
			{
				int handle = array[i].Handle;
				if (handle == 0)
				{
					continue;
				}
				uint num = 0u;
				try
				{
					num = Function.Call<uint>(15741956411112870757uL, new InputArgument[1] { handle });
				}
				catch
				{
					continue;
				}
				if (!hashSet.Contains(num))
				{
					continue;
				}
				Vector3 a;
				try
				{
					a = N.Coords(handle);
				}
				catch
				{
					continue;
				}
				if (!(Dist(a, b) > Leftovers09979.SweepRangeM))
				{
					bool attachedToPed = false;
					bool missionEntity = false;
					try
					{
						attachedToPed = Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { handle });
					}
					catch
					{
					}
					try
					{
						missionEntity = Function.Call<bool>(1405563946256350161uL, new InputArgument[1] { handle });
					}
					catch
					{
					}
					if (Leftovers09979.IsOrphan(enabled: true, dressingModel: true, hashSet2.Contains(handle), attachedToPed, missionEntity))
					{
						DeleteDressing(new Dressing
						{
							Obj = handle,
							Ped = 0,
							Kind = TreatKind.Bandage,
							Model = "orphan"
						}, "orphan sweep");
						_sweepDeleted09979++;
						Log.Info("props: [ORPHAN] dressing prop " + handle + " (model 0x" + num.ToString("X8") + ") that this Wounds instance did not create / no longer tracks was deleted (attached=" + attachedToPed + ", mission=" + missionEntity + ") [total " + _sweepDeleted09979 + "]");
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("orphan sweep: " + ex.Message);
		}
	}

	private string LfdReviveHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			if (_lrTest != null)
			{
				return "lfdrevive running on ped " + _lrTest.Ped;
			}
			return "lfdrevive idle (fix " + (Cfg.KillMoveReviveFix ? "on" : "off") + ")";
		}
		if (text == "clear")
		{
			LrTest lrTest = _lrTest;
			_lrTest = null;
			if (lrTest != null)
			{
				Log.Info("[LFDREVIVE-TEST] cleared ped " + lrTest.Ped);
			}
			if (lrTest != null)
			{
				return "lfdrevive cleared";
			}
			return "lfdrevive idle";
		}
		if (text != "run")
		{
			return "lfdrevive: give run, clear or status";
		}
		if (_lrTest != null)
		{
			return "lfdrevive already running on ped " + _lrTest.Ped;
		}
		if (!Cfg.KillMoveReviveFix)
		{
			Log.Info("[LFDREVIVE-TEST] INFO the switch is off ([LeftForDead] KillMoveReviveFix=false = 0.9.9.54): nothing was done");
			return "lfdrevive: switch off";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[LFDREVIVE-TEST] INFO no free living man within " + 20 + " m");
			return "lfdrevive: no man within " + 20 + " m";
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			value = Track(num, isPlayer: false);
		}
		if (value == null)
		{
			Log.Info("[LFDREVIVE-TEST] INFO could not track ped " + num);
			return "lfdrevive: could not track him";
		}
		value.MarkDead("testbench kill move", byUs: false);
		N.SetHealth(num, 0, 0);
		_killMoveLfd[num] = Now + 800;
		_lrTest = new LrTest
		{
			Ped = num,
			StartAt = Now
		};
		Log.Info("[LFDREVIVE-TEST] begin ped " + num + ": killed as a rolled kill-move left-for-dead (roll in " + 800 + " ms), fix " + (Cfg.KillMoveReviveFix ? "on" : "off"));
		return "lfdrevive started on ped " + num;
	}

	private void LfdReviveTestTick(int now)
	{
		LrTest lrTest = _lrTest;
		if (lrTest == null)
		{
			return;
		}
		if (!N.Exists(lrTest.Ped))
		{
			Log.Info("[LFDREVIVE-TEST] FAIL ped " + lrTest.Ped + " vanished");
			_lrTest = null;
		}
		else if (lrTest.ReviveAt == 0)
		{
			if (_lfd.ContainsKey(lrTest.Ped))
			{
				lrTest.ReviveAt = ((now == 0) ? 1 : now);
			}
			else if (now - lrTest.StartAt >= 20000)
			{
				bool flag = false;
				try
				{
					flag = N.IsDead(lrTest.Ped);
				}
				catch
				{
				}
				Log.Info("[LFDREVIVE-TEST] FAIL ped " + lrTest.Ped + ": no left-for-dead revive within " + 20 + " s (game dead=" + flag + ", RESURRECT_PED sent=" + _lfdRaw.ContainsKey(lrTest.Ped) + ", still queued=" + _killMoveLfd.ContainsKey(lrTest.Ped) + ")");
				_lrTest = null;
			}
		}
		else if (now - lrTest.ReviveAt >= 2200)
		{
			Patients.TryGetValue(lrTest.Ped, out var value);
			bool gameDead = false;
			int hp = 0;
			try
			{
				gameDead = N.IsDead(lrTest.Ped);
				hp = N.Health(lrTest.Ped);
			}
			catch
			{
			}
			string why;
			bool flag2 = LfdReviveRules0955.Judge(gameDead, value != null && value.State == PatientState.Alive, value?.LeftForDead ?? false, hp, out why);
			Log.Info("[LFDREVIVE-TEST] " + (flag2 ? "PASS" : "FAIL") + " ped " + lrTest.Ped + ": " + (flag2 ? ("alive in the game (health " + hp + "), Wounds tracks him alive and left for dead") : (why + " (health " + hp + ", game dead=" + gameDead + ")")) + " " + (now - lrTest.ReviveAt) + " ms after the revive");
			_lrTest = null;
		}
	}

	private string NoKnockHookCmd(string arg)
	{
		string text = NoKnockRule0967.DryCheck(NoKnockRule0967.PointBlankDrop, NoKnockRule0967.ForceKnock);
		Log.Info("[NOKNOCK-TEST] " + text);
		return text;
	}

	private string PlayerKoHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "playerko " + (PlayerKoRule0965.Enabled ? ("on " + PlayerKoRule0965.MinSec + "-" + PlayerKoRule0965.MaxSec + " s") : ("off (NPC range " + Cfg.BluntKoMinSec + "-" + Cfg.BluntKoMaxSec + " s)")) + ((_pkoAt != 0) ? ", test running" : "");
		}
		if (text != "run")
		{
			return "playerko: give run or status";
		}
		if (_pkoAt != 0)
		{
			return "playerko already running";
		}
		if (_playerKoActive || Now < _playerBluntKoUntil)
		{
			return "playerko: you are already knocked out";
		}
		_pkoAt = ((Now == 0) ? 1 : Now);
		Log.Info("[PLAYERKO-TEST] START - Wounds' own player knockout (no damage); switch " + (PlayerKoRule0965.Enabled ? "on" : "off"));
		MaybePlayerHeadBlowKo(Math.Max(1, Cfg.BluntKnockoutHeadBlows));
		return "playerko started";
	}

	private void PlayerKoTestTick(int now)
	{
		if (_pkoAt != 0 && now - _pkoAt >= 1000)
		{
			int num = (PlayerKoRule0965.Enabled ? PlayerKoRule0965.MaxSec : Cfg.BluntKoMaxSec) * 1000;
			bool flag = _playerKoActive && now < _playerBluntKoUntil;
			int num2 = now - _pkoAt;
			if (!flag || num2 >= num + 30000)
			{
				_pkoAt = 0;
				bool flag2 = !flag && num2 <= num + 3000;
				Log.Info("[PLAYERKO-TEST] " + (flag2 ? "PASS" : "FAIL") + " out " + num2 / 1000 + " s (limit " + num / 1000 + " s + 3)" + (flag ? " - still knocked out" : ""));
			}
		}
	}

	private string PotionsHookCmd(string arg)
	{
		long nowMin = ReadGameClockMin();
		string text = PotionRule0970.DryCheck(_pot0970, nowMin, Now);
		Log.Info("[POTIONS-TEST] " + text);
		return text;
	}

	private long PotionClock0970(int now)
	{
		if (_potClockAt0970 == now)
		{
			return _potClock0970;
		}
		_potClockAt0970 = now;
		_potClock0970 = ReadGameClockMin();
		return _potClock0970;
	}

	private void PotionAddItems0970()
	{
		if (!PotionRule0970.Enabled)
		{
			return;
		}
		int num = 0;
		KeyValuePair<string, TonicKind>[] array = new KeyValuePair<string, TonicKind>[2]
		{
			new KeyValuePair<string, TonicKind>(PotionRule0970.RegularItems, TonicKind.Medicine),
			new KeyValuePair<string, TonicKind>(PotionRule0970.PotentItems, TonicKind.Painkiller)
		};
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<string, TonicKind> keyValuePair = array[i];
			if (string.IsNullOrWhiteSpace(keyValuePair.Key))
			{
				continue;
			}
			string[] array2 = keyValuePair.Key.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string obj in array2)
			{
				string text = obj.Trim();
				if (text.Length != 0)
				{
					uint h = CaliberTable.Joaat(text);
					if (!_tonicItems.Exists((TonicItem t) => t.Hash == h))
					{
						_tonicItems.Add(new TonicItem
						{
							Hash = h,
							Name = text,
							Kind = keyValuePair.Value,
							Last = -1
						});
						num++;
					}
				}
			}
		}
		if (num > 0)
		{
			Log.Info("[POTIONS] " + num + " extra potion item(s) from the ini added to the tonic poll");
		}
	}

	private bool PotionDrink0970(TonicItem it, int now)
	{
		try
		{
			PotionRule0970.Kind kind = PotionRule0970.Classify(it.Name);
			if (kind == PotionRule0970.Kind.None)
			{
				return false;
			}
			long num = PotionClock0970(now);
			if (num < 0 && !_potNoClockLogged0970)
			{
				_potNoClockLogged0970 = true;
				Log.Info("[POTIONS] the game clock could not be read: the regen multiplier cannot run (the potent blood still can)");
			}
			if (num >= 0)
			{
				PotionRule0970.Drink(_pot0970, kind, num, now);
			}
			else
			{
				PotionRule0970.Drink(_pot0970, kind, 0L, now);
				_pot0970.RegularUntilMin = 0L;
				_pot0970.PotentUntilMin = 0L;
			}
			if (Potions09980.BloodRestore)
			{
				PotionBlood09980(kind, now);
			}
			bool flag = kind == PotionRule0970.Kind.Regular;
			float num2 = (flag ? PotionRule0970.RegularMult : PotionRule0970.PotentMult);
			float num3 = (flag ? PotionRule0970.RegularHours : PotionRule0970.PotentHours);
			Patients.TryGetValue(_player, out var value);
			Log.Info("[POTIONS] drank " + it.Name + " (" + (flag ? "Health Cure" : "Potent Health Cure") + "): blood regen x" + num2.ToString("0.00", CultureInfo.InvariantCulture) + " for " + num3.ToString("0.#", CultureInfo.InvariantCulture) + " game h" + (flag ? "" : (", +" + PotionRule0970.PotentBlood.ToString("0.#", CultureInfo.InvariantCulture) + " blood over " + PotionRule0970.PotentBloodSec.ToString("0.#", CultureInfo.InvariantCulture) + " s when not bleeding")) + "; blood " + ((value == null) ? "?" : value.Blood.ToString("0.0", CultureInfo.InvariantCulture)) + "%; blood only - no bleed / seal / timer change; strongest of the two wins, a second bottle only refreshes the time");
			Hint(flag ? "The cure sinks in. Your blood will build back faster." : "The strong cure sinks in. Your blood will build back much faster.");
			if (flag && PotionRule0970.OldBandageBonus)
			{
				ApplyTonicKind(value, it.Kind, it.Name, now);
			}
			if (!flag && PotionRule0970.PotentPainkiller)
			{
				ApplyTonicKind(value, it.Kind, it.Name, now);
			}
			if (Cfg.TonicNeutralizeVanillaHp)
			{
				RevertPlayerHp("potion " + it.Name);
			}
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("potion drink: " + ex.Message);
			return false;
		}
	}

	private void PotionTick0970(int now)
	{
		if (!_pot0970.HasPending || !Patients.TryGetValue(_player, out var value) || value == null)
		{
			return;
		}
		bool alive = value.State == PatientState.Alive;
		bool flag = false;
		try
		{
			flag = value.TotalBleed(RulesFor(value)) > 0.0001f;
		}
		catch
		{
			flag = true;
		}
		float num = PotionRule0970.Deliver(_pot0970, now, flag, alive, value.Blood, RulesFor(value).BloodMax);
		if (!(num <= 0f))
		{
			value.Blood += num;
			if (!_pot0970.HasPending || now - _potLogAt0970 > 10000)
			{
				_potLogAt0970 = now;
				Log.Info("[POTIONS] potent blood: +" + num.ToString("0.000", CultureInfo.InvariantCulture) + " this tick, " + _pot0970.Pending.ToString("0.00", CultureInfo.InvariantCulture) + " still to come, blood " + value.Blood.ToString("0.0", CultureInfo.InvariantCulture) + "%" + (_pot0970.HasPending ? "" : " - all delivered"));
			}
		}
	}

	private float PotionRegen0970(Patient p, float gated, int now, StringBuilder sb)
	{
		if (p == null || !p.IsPlayer || !_pot0970.AnyEffect)
		{
			return gated;
		}
		long nowMin = PotionClock0970(now);
		float num = PotionRule0970.Mult(_pot0970, nowMin);
		if (num <= 1f)
		{
			return gated;
		}
		float result = PotionRule0970.Apply(gated, num);
		sb.Append(" potion x").Append(num.ToString("0.00", CultureInfo.InvariantCulture)).Append((gated <= 0f) ? " (gate x0 kept)" : "");
		return result;
	}

	private int PotionSuppress0970(uint hash, int used, int now)
	{
		int num = PotionRule0970.TakeSuppressed(_pot0970, hash, used, now);
		if (num > 0)
		{
			Log.Info("[POTIONS] item 0x" + hash.ToString("X8") + " count dropped " + used + ", " + num + " of it was Wounds' own treatment use (bandage / disinfectant) - not a drink");
		}
		return num;
	}

	private void PotionNoteSatchelUse0970(uint item)
	{
		PotionRule0970.NoteSatchelUse(_pot0970, item, Now);
	}

	private string RespawnFallHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "respawnfall " + (RespawnFallRule0966.Enabled ? ("on, grace " + RespawnFallRule0966.GraceMs + " ms") : "off") + ", skipped so far " + _respawnSkips0966 + (_rfWatch ? ", watching" : "");
		}
		if (text == "clear")
		{
			_rfWatch = false;
			return "respawnfall cleared";
		}
		if (text != "watch" && text != "run")
		{
			return "respawnfall: give watch, clear or status";
		}
		_rfWatch = true;
		_rfSeenRespawn = _respawnAt0966;
		_rfSkips0 = _respawnSkips0966;
		Log.Info("[RESPAWNFALL-TEST] WATCH - die and respawn; the check runs " + (RespawnFallRule0966.GraceMs + 2000) + " ms after the respawn");
		return "respawnfall watching your next respawn";
	}

	private void RespawnFallTestTick(int now)
	{
		if (_rfWatch && _respawnAt0966 != 0 && _respawnAt0966 != _rfSeenRespawn && now - _respawnAt0966 >= RespawnFallRule0966.GraceMs + 2000)
		{
			_rfWatch = false;
			Patients.TryGetValue(_player, out var value);
			int num = ((value != null && value.Wounds != null) ? value.Wounds.Count : 0);
			int num2 = _respawnSkips0966 - _rfSkips0;
			Log.Info("[RESPAWNFALL-TEST] " + ((num == 0) ? "PASS" : "FAIL") + " " + num + " wound(s) on you " + (now - _respawnAt0966) + " ms after the respawn; respawn drops skipped " + num2 + ((num > 0) ? " (were you hit for real right after the respawn? then run again)" : ""));
		}
	}

	private string SmallEntryHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			if (_seTest != null)
			{
				return "smallentry running on ped " + _seTest.Ped;
			}
			return "smallentry idle (feature " + (Cfg.SmallEntryWounds ? "on" : "off") + ", entry x" + Cfg.EntryWoundScale.ToString("0.00") + ")";
		}
		if (text == "clear")
		{
			return SmallEntryClear();
		}
		if (text != "paint")
		{
			return "smallentry: give paint, clear or status";
		}
		if (_seTest != null)
		{
			return "smallentry already running on ped " + _seTest.Ped;
		}
		if (!Cfg.SmallEntryWounds)
		{
			Log.Info("[SMALLENTRY-TEST] INFO the switch is off ([Decals] SmallEntryWounds=false = 0.9.9.52 look): nothing painted");
			return "smallentry: switch off";
		}
		if (HolesRepaint)
		{
			Log.Info("[SMALLENTRY-TEST] INFO [Decals] HoleMode=Repaint: the old entry painter is in charge, this feature stays out of it");
			return "smallentry: HoleMode=Repaint";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[SMALLENTRY-TEST] INFO no free living man within " + 20 + " m");
			return "smallentry: no man within " + 20 + " m";
		}
		SeTest seTest = new SeTest
		{
			Ped = num,
			StartAt = Now,
			Wipes0 = _seWipes,
			Paints0 = _seEntryPaints,
			Err0 = _seErr,
			ExitScale = Cfg.ExitHoleScale,
			ExitName = Cfg.ExitHoleName
		};
		HitResult item = new HitResult
		{
			Part = BodyPart.Torso,
			Entry = "front of the chest",
			Exit = "back",
			H = 0.62f,
			Lat = 0.05f,
			Lodged = false,
			Method = "testbench"
		};
		List<HitResult> results = new List<HitResult> { item };
		QueueSmallEntries(num, results, null);
		QueueVanillaExits(num, results, null);
		try
		{
			PaintHole(num, new Hole
			{
				Zone = 4,
				U = 0.25f,
				V = 0.5f,
				Rot = 30f,
				Scale = 1f,
				Name = Cfg.EntryHoleName
			});
		}
		catch (Exception ex)
		{
			_seErr++;
			Log.Error("smallentry reference: " + ex.Message);
		}
		_seTest = seTest;
		Log.Info("[SMALLENTRY-TEST] begin ped " + num + ": pretend chest shot (entry front, exit back), reference x1.00 on the left thigh; entry x" + Cfg.EntryWoundScale.ToString("0.00") + ", exit x" + Cfg.ExitHoleScale.ToString("0.00") + " '" + Cfg.ExitHoleName + "', holes " + (Cfg.SmallEntryHoles ? "on" : "off") + ", second pass " + Cfg.SmallEntrySecondPassMs + " ms");
		return "smallentry painted on ped " + num;
	}

	private string SmallEntryClear()
	{
		SeTest t = _seTest;
		if (t == null)
		{
			return "smallentry idle";
		}
		try
		{
			if (N.Exists(t.Ped))
			{
				int[] array = new int[2] { 0, 4 };
				foreach (int num in array)
				{
					Function.Call(6261049720308292084uL, t.Ped, num);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("smallentry clear: " + ex.Message);
		}
		_seRec.Remove(t.Ped);
		_seJobs.RemoveAll((SeJob j) => j.Ped == t.Ped);
		_seTest = null;
		Log.Info("[SMALLENTRY-TEST] cleared ped " + t.Ped);
		return "smallentry cleared";
	}

	private void SmallEntryTestTick(int now)
	{
		SeTest seTest = _seTest;
		if (seTest == null || now - seTest.StartAt < 1800 || seTest.Wipes0 == int.MinValue)
		{
			return;
		}
		int num = _seWipes - seTest.Wipes0;
		int num2 = _seEntryPaints - seTest.Paints0;
		int num3 = (Cfg.SmallEntryHoles ? ((Cfg.SmallEntrySecondPassMs <= 0) ? 1 : 2) : 0);
		bool flag = Cfg.ExitHoleScale == seTest.ExitScale && Cfg.ExitHoleName == seTest.ExitName;
		bool flag2 = false;
		foreach (var item in _exitPending)
		{
			if (item.ped == seTest.Ped)
			{
				flag2 = true;
			}
		}
		bool flag3 = _seErr > seTest.Err0;
		float num4 = SmallEntryRules0953.SoakScale(on: true, Cfg.BloodSoakBaseScale, Cfg.BloodSoakStepScale, 1, Cfg.EntryWoundScale);
		float num5 = SmallEntryRules0953.SoakScale(on: false, Cfg.BloodSoakBaseScale, Cfg.BloodSoakStepScale, 1, Cfg.EntryWoundScale);
		bool pass = !flag3 && num >= num3 && num2 >= num3 && flag && !flag2 && Cfg.EntryWoundScale < Cfg.ExitHoleScale + 0.0001f;
		string text = "entry x" + Cfg.EntryWoundScale.ToString("0.00") + " '" + Cfg.EntryHoleName + "' (first soak mark x" + num4.ToString("0.00") + " instead of x" + num5.ToString("0.00") + ") repainted " + num2 + "x after " + num + " wipe(s) of " + num3 + " expected on ped " + seTest.Ped + "; exit x" + Cfg.ExitHoleScale.ToString("0.00") + " '" + Cfg.ExitHoleName + "' " + (flag ? "unchanged" : "CHANGED") + ((!Cfg.VanillaExitHoles) ? " (exit holes are off)" : (flag2 ? ", still queued" : ", painted by the untouched exit path")) + (flag3 ? "; an error was logged" : "") + "; left thigh = x1.00 reference";
		Log.Info(SmallEntryRules0953.Line(pass, text));
		seTest.Wipes0 = int.MinValue;
	}

	internal void LoadTbHook()
	{
		bool flag = (KoPunchRule0951.Enabled = Cfg == null || Cfg.TestBenchHookEnabled);
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.FirstAid", new Func<string>(FirstAidBus099120));
			if (flag)
			{
				AppDomain.CurrentDomain.SetData("WoundsMod.v1.TestBenchHook", new Func<string, string, string>(TbHook));
			}
			else
			{
				AppDomain.CurrentDomain.SetData("WoundsMod.v1.TestBenchHook", null);
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("testhook install: " + ex.Message);
		}
	}

	internal static void UninstallTbHook()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.TestBenchHook", null);
		}
		catch
		{
		}
	}

	internal string TbHook(string cmd, string arg)
	{
		if (Cfg != null && !Cfg.TestBenchHookEnabled)
		{
			return "Wounds test hook disabled";
		}
		switch ((cmd ?? "").ToLowerInvariant())
		{
		case "kopunch":
			return KoPunchHookCmd(arg);
		case "smallentry":
			return SmallEntryHookCmd(arg);
		case "lfdrevive":
			return LfdReviveHookCmd(arg);
		case "brainsplit":
			return BrainSplitHookCmd(arg);
		case "bleedall":
			return BleedVisualHookCmd(arg);
		case "delayedlethal":
			return DelayedLethalHookCmd(arg);
		case "knifeloot":
			return KnifeLootHookCmd(arg);
		case "deadgundrop":
			return DeadGunDropHookCmd(arg);
		case "throatslit":
			return ThroatSlitHookCmd(arg);
		case "fatalfirst":
			return FatalFirstHookCmd(arg);
		case "kostatus":
			return KoStatusHookCmd(arg);
		case "deadneverko":
			return DeadNeverKoHookCmd(arg);
		case "playerko":
			return PlayerKoHookCmd(arg);
		case "respawnfall":
			return RespawnFallHookCmd(arg);
		case "noknock":
			return NoKnockHookCmd(arg);
		case "arrowhead":
			return ArrowHeadHookCmd(arg);
		case "blast":
			return BlastHookCmd(arg);
		case "potions":
			return PotionsHookCmd(arg);
		case "grabcut":
			return GrabCutHookCmd(arg);
		case "gunblow":
			return GunBlowHookCmd(arg);
		case "ctlprobe":
			return CtlProbeHookCmd09975(arg);
		case "dressingcheck":
			return DressingHookCmd09974(arg);
		case "gravitydrips":
		case "gdrips":
			return GravityDripsStatus();
		default:
			return "unknown " + cmd;
		}
	}

	private string ThroatSlitHookCmd(string arg)
	{
		string text = (arg ?? "").Trim().ToLowerInvariant();
		if (text == "status")
		{
			return "throatslit " + (ThroatSlitRule0960.Enabled ? "on" : "off") + ((_tsPed != 0) ? (", last test ped " + _tsPed) : "");
		}
		if (text == "clear")
		{
			if (_tsPed != 0 && Patients.TryGetValue(_tsPed, out var value) && value != null)
			{
				value.Wounds.Clear();
				Log.Info("[THROATSLIT-TEST] cleared ped " + _tsPed);
			}
			_tsPed = 0;
			return "throatslit cleared";
		}
		if (text != "run")
		{
			return "throatslit: give run, clear or status";
		}
		if (!ThroatSlitRule0960.Enabled)
		{
			Log.Info("[THROATSLIT-TEST] INFO the switch is off ([Knife] ThroatSlitFinisher=false = 0.9.9.59): nothing done");
			return "throatslit: switch off";
		}
		int num = KoPunchPick(bound: false);
		if (num == 0)
		{
			Log.Info("[THROATSLIT-TEST] INFO no free living man within " + 20 + " m");
			return "throatslit: no man";
		}
		if (!Patients.TryGetValue(num, out var value2))
		{
			value2 = Track(num, isPlayer: false);
		}
		if (value2 == null || !OrgOn)
		{
			Log.Info("[THROATSLIT-TEST] INFO could not track ped " + num + " (or organic mode off)");
			return "throatslit: could not track him";
		}
		_tsPed = num;
		HitResult item = new HitResult
		{
			Part = BodyPart.LCalf,
			Method = "bone(no impact)"
		};
		HitInput hit = new HitInput
		{
			DamageBone = 55120,
			Melee = true
		};
		_ = value2.Wounds.Count;
		Org org = OrgOf(value2);
		int stabs = org.Stabs;
		org.Stabs = 0;
		OrgKnifeStab(value2, org, new List<HitResult> { item }, Now, hit, _player, tbFinisher: true);
		org.Stabs = stabs;
		List<Wound> source = value2.Wounds.Where((Wound w) => w != null && w.AgeSec < 0.5f).ToList();
		bool neckWound = source.Any((Wound w) => w.Part == BodyPart.Neck);
		bool otherKnifeWound = source.Any((Wound w) => w.Part == BodyPart.LCalf);
		string why;
		string text2 = ThroatSlitRule0960.Judge(neckWound, otherKnifeWound, out why);
		Log.Info("[THROATSLIT-TEST] " + text2 + " ped " + num + ": game bone left calf (no impact) -> wounds now: " + string.Join(", ", source.Select((Wound w) => w.Type.ToString() + "(" + Names.Part(w.Part) + ")")) + ((why != null) ? (" - " + why) : ""));
		return "throatslit " + text2;
	}

	internal float TonicShockMask()
	{
		float num = 0f;
		if (PainkillerActive)
		{
			num += _painMask;
		}
		if (AdrenCrashActive)
		{
			num -= Cfg.AdrenalineCrashShockExtra;
		}
		num += _drugPain0993;
		return num;
	}

	internal float TonicBleedMult()
	{
		float num = 1f;
		if (Now < _whiskeyBleedUntil)
		{
			num *= _whiskeyBleedMult;
		}
		if (AdrenCrashActive)
		{
			num *= Cfg.AdrenalineCrashBleedMult;
		}
		num *= _drugBleed0993;
		return num;
	}

	private void TonicsInit()
	{
		_tonicItems.Clear();
		AddItems(Cfg.PainkillerItems, TonicKind.Painkiller);
		AddItems(Cfg.WhiskeyItems, TonicKind.Whiskey);
		AddItems(Cfg.StaminaItems, TonicKind.Stamina);
		AddItems(Cfg.AdrenalineItems, TonicKind.Adrenaline);
		AddItems(Cfg.MedicineItems, TonicKind.Medicine);
		PotionAddItems0970();
		_tonicsReady = true;
		Log.Info("tonics: " + _tonicItems.Count + " item hashes mapped (painkiller/whiskey/stamina/adrenaline/medicine)");
	}

	private void AddItems(string csv, TonicKind kind)
	{
		if (string.IsNullOrWhiteSpace(csv))
		{
			return;
		}
		string[] array = csv.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0)
			{
				uint hash = CaliberTable.Joaat(text);
				_tonicItems.Add(new TonicItem
				{
					Hash = hash,
					Name = text,
					Kind = kind,
					Last = -1
				});
			}
		}
	}

	private void TonicTick(int now)
	{
		if (!Cfg.TonicsEnabled || _player == 0)
		{
			return;
		}
		if (!_tonicsReady)
		{
			TonicsInit();
		}
		if (now >= _tonicPollAt)
		{
			_tonicPollAt = now + Cfg.TonicPollMs;
			try
			{
				PollTonicItems(now);
			}
			catch (Exception ex)
			{
				Log.Error("tonics poll: " + ex.Message);
			}
			ApplyTonicState(now);
			try
			{
				StaminaTick0992(now);
				DrugTick0993(now);
			}
			catch (Exception exSt)
			{
				Log.Error("[STAMINA/DRUGS] " + exSt.Message);
			}
			if (PotionRule0970.Enabled)
			{
				PotionTick0970(now);
			}
		}
	}

	private void PollTonicItems(int now)
	{
		foreach (TonicItem tonicItem in _tonicItems)
		{
			int num = Math.Max(0, SatchelCountRaw(tonicItem.Hash));
			if (tonicItem.Last < 0)
			{
				tonicItem.Last = num;
			}
			else if (num < tonicItem.Last)
			{
				int num2 = tonicItem.Last - num;
				tonicItem.Last = num;
				if (PotionRule0970.Enabled)
				{
					num2 -= PotionSuppress0970(tonicItem.Hash, num2, now);
				}
				for (int i = 0; i < num2; i++)
				{
					OnTonicUsed(tonicItem, now);
				}
			}
			else
			{
				tonicItem.Last = num;
			}
		}
	}

	private void OnTonicUsed(TonicItem it, int now)
	{
		try
		{
			DrugUsed0993(it.Name, now);
		}
		catch (Exception exDu)
		{
			Log.Error("[DRUGS] use: " + exDu.Message);
		}
		if (!PotionRule0970.Enabled || !PotionDrink0970(it, now))
		{
			if (Patients.TryGetValue(_player, out var value))
			{
				ApplyTonicKind(value, it.Kind, it.Name, now);
			}
			else
			{
				ApplyTonicKind(null, it.Kind, it.Name, now);
			}
			if (Cfg.TonicNeutralizeVanillaHp)
			{
				RevertPlayerHp("tonic " + it.Name);
			}
		}
	}

	private void ApplyTonicKind(Patient p, TonicKind kind, string name, int now)
	{
		switch (kind)
		{
		case TonicKind.Painkiller:
			_painUntil = now + Cfg.PainkillerSeconds * 1000;
			if (PotionRule0970.Enabled)
			{
				_painUntil = now + PotionRule0970.PainkillerSecondsFor(name, Cfg.PainkillerSeconds) * 1000;
			}
			_painMask = Cfg.PainkillerShockMask;
			Hint("The tonic dulls the pain. You're still bleeding if you were.");
			Log.Info("tonic: painkiller " + name + " for " + Cfg.PainkillerSeconds + "s (mask " + Cfg.PainkillerShockMask.ToString("0", CultureInfo.InvariantCulture) + " - no bleed stop, no heal)");
			if (PotionRule0970.Enabled && PotionRule0970.PainkillerSecondsFor(name, Cfg.PainkillerSeconds) != Cfg.PainkillerSeconds)
			{
				Log.Info("[POTIONS] " + name + ": painkiller lasts " + PotionRule0970.PainkillerSecondsFor(name, Cfg.PainkillerSeconds) + "s ([Potions] TonicReliefSeconds; [Tonics] PainkillerSeconds=" + Cfg.PainkillerSeconds + " is kept for every other item)");
			}
			break;
		case TonicKind.Whiskey:
			_painUntil = Math.Max(_painUntil, now + Cfg.WhiskeyPainSeconds * 1000);
			_painMask = Math.Max(_painMask, Cfg.WhiskeyShockMask);
			_whiskeyBleedUntil = now + Cfg.WhiskeyBleedSeconds * 1000;
			_whiskeyBleedMult = Cfg.WhiskeyBleedMult;
			if (p != null)
			{
				p.TonicBleedUntilMs = _whiskeyBleedUntil;
				p.TonicBleedMult = _whiskeyBleedMult;
			}
			Hint("The drink eases the pain, but you're bleeding faster.");
			Log.Info("tonic: whiskey/bitters " + name + " pain " + Cfg.WhiskeyPainSeconds + "s, bleed x" + Cfg.WhiskeyBleedMult.ToString("0.00", CultureInfo.InvariantCulture) + " for " + Cfg.WhiskeyBleedSeconds + "s");
			break;
		case TonicKind.Stamina:
			_staminaResistUntil = now + Cfg.StaminaResistSeconds * 1000;
			if (Cfg.StaminaItemsWork0992)
			{
				StaminaUsed0992(name, now);
			}
			else
			{
				Hint("That woke you up a little.");
			}
			Log.Info("tonic: stamina/coffee " + name + " blackout resist " + Cfg.StaminaBlackoutResist.ToString("0.00", CultureInfo.InvariantCulture) + " for " + Cfg.StaminaResistSeconds + "s (stamina left to vanilla)");
			break;
		case TonicKind.Adrenaline:
			if (Cfg.DrugsRealism0996 && Cfg.DrugsEnabled && (name ?? "").ToUpperInvariant().Contains("SNAKE_OIL"))
			{
				Hint("Camphor and liquor - it burns going down, and gives you a little lift.");
				Log.Info("tonic: snake oil " + name + " -> mild stimulant (0.9.9.96 realism; no adrenaline rush)");
				break;
			}
			_adrenUpUntil = now + Cfg.AdrenalineUpSeconds * 1000;
			_adrenCrashUntil = _adrenUpUntil + Cfg.AdrenalineCrashSeconds * 1000;
			_adrenCrashLogged = false;
			Hint("It hits you like a jolt. You can stand - for now.");
			Log.Info("tonic: adrenaline " + name + " up " + Cfg.AdrenalineUpSeconds + "s then crash " + Cfg.AdrenalineCrashSeconds + "s");
			break;
		case TonicKind.Medicine:
		{
			int num = Math.Max(1, Cfg.MedicineBandages);
			if (Sup != null)
			{
				int num2 = Sup.Own(TreatKind.Bandage);
				Sup.Count[TreatKind.Bandage] = num2 + num;
				Hint("You pocket " + num + " bandage" + ((num == 1) ? "" : "s") + " from the medicine.");
				Log.Info("tonic: medicine " + name + " -> +" + num + " bandage (own " + num2 + " -> " + (num2 + num) + ")");
			}
			break;
		}
		}
	}

	private void ApplyTonicState(int now)
	{
		if (Patients.TryGetValue(_player, out var value) && value != null)
		{
			value.TonicBleedMult = TonicBleedMult();
			value.TonicBleedUntilMs = Math.Max(_whiskeyBleedUntil, AdrenCrashActive ? _adrenCrashUntil : 0);
			if (AdrenCrashActive && !_adrenCrashLogged && now >= _adrenUpUntil)
			{
				_adrenCrashLogged = true;
				Hint("The jolt fades. It hits you harder.");
				Log.Info("tonic: adrenaline crash started (bleed x" + Cfg.AdrenalineCrashBleedMult.ToString("0.00", CultureInfo.InvariantCulture) + ", shock +" + Cfg.AdrenalineCrashShockExtra.ToString("0", CultureInfo.InvariantCulture) + ")");
			}
		}
	}

	private void OnPlayerTonic(Patient p, int healed, int max)
	{
		if (Cfg.TonicNeutralizeVanillaHp)
		{
			RevertPlayerHp("unmapped hp jump +" + healed);
		}
		string item = "hp+" + healed + "/" + max;
		if (!_tonicUnmapped.Contains(item))
		{
			_tonicUnmapped.Add(item);
			Log.Info("tonic: unmapped vanilla heal +" + healed + " hp (max " + max + ") - health bar put back under Wounds, no item effect applied");
		}
	}

	private void RevertPlayerHp(string why)
	{
		if (_player == 0 || !Cfg.PlayerHealthFollowsWounds)
		{
			return;
		}
		try
		{
			if (Patients.TryGetValue(_player, out var value) && value != null)
			{
				int num = Math.Max(1, N.MaxHealth(_player));
				float num2 = Math.Max(0f, Math.Min(1f, value.Blood / 100f));
				int hp = Math.Max(1, (int)Math.Ceiling((float)num * num2));
				N.SetHealth(_player, hp, 0);
				_lastPlayerHp = N.Health(_player);
				_playerHpWriteAt = Now;
				_tonicRevertAt0985 = Now;
				ClearPlayerDamageRecord();
				Log.Dbg("tonic: reverted hp (" + why + ") -> " + _lastPlayerHp + " (blood " + value.Blood.ToString("0") + "%)");
			}
		}
		catch (Exception ex)
		{
			Log.Error("tonic revert hp: " + ex.Message);
		}
	}

	private void NoteBulletHit09976(int victim)
	{
		if (victim != 0)
		{
			_bulletHitAt09976[victim] = ((Now == 0) ? 1 : Now);
			if (_bulletHitAt09976.Count > 256)
			{
				_bulletHitAt09976.Clear();
				_bulletHitAt09976[victim] = ((Now == 0) ? 1 : Now);
			}
		}
	}

	private bool StaggerByBullet09976(int ped)
	{
		_bulletHitAt09976.TryGetValue(ped, out var value);
		if (WhipFixRule09976.StaggerAllowed(WhipFixRule09976.BulletOnly, Now, value))
		{
			return true;
		}
		if (BlowLedger.OncePerState(_staggerSkipLog09976, ped, Now, 60000))
		{
			Log.Info("organic: ped " + ped + " spine stagger skipped - no real bullet hit on him in the last " + WhipFixRule09976.BulletWindowMs + " ms (a punch, kick, gun blow or fall never staggers a man as a body shot; [BodyShot] BulletOnly=false = 0.9.9.75)");
		}
		return false;
	}

	private void NoteWhipKill09976(int victim, float dmg, string gunName)
	{
		if (WhipFixRule09976.IsWhipKill(WhipFixRule09976.NoWhipKill, gunBlow: true, dmg, Cfg.KillMoveMinDamage))
		{
			_whipKillAt09976[victim] = ((Now == 0) ? 1 : Now);
			if (_whipKillAt09976.Count > 64)
			{
				_whipKillAt09976.Clear();
				_whipKillAt09976[victim] = ((Now == 0) ? 1 : Now);
			}
			Log.Info("[WHIPKILL] ped " + victim + ": " + gunName + " blow came with the game's kill move (dmg " + dmg.ToString("0") + ") - a pistol-whip never kills; he will come round left for dead after the animation ([Blunt] NoWhipKill)");
		}
	}

	private bool WhipKillStands09976(int ped)
	{
		if (!_whipKillAt09976.TryGetValue(ped, out var value))
		{
			return false;
		}
		_whipKillAt09976.Remove(ped);
		if (WhipFixRule09976.NoWhipKill)
		{
			return WhipFixRule09976.WhipKillLive(Now, value, 1);
		}
		return false;
	}

	private void FallPhantom09976(int ped, bool isPlayer, FallRules.Watch w)
	{
		float phantomSpeed = w.PhantomSpeed;
		float phantomDrop = w.PhantomDrop;
		w.PhantomSpeed = 0f;
		w.PhantomDrop = 0f;
		Log.Info("[FALL] " + (isPlayer ? "PLAYER" : ("ped " + ped)) + " ignored: " + phantomSpeed.ToString("0.0") + " m/s needs about " + WhipFixRule09976.DropNeeded(phantomSpeed).ToString("0.0") + " m of drop but he only dropped " + phantomDrop.ToString("0.0") + " m - a ragdoll / coordinate snap, not a fall ([Falls] PhysicsCheck)");
	}

	internal string RevivableStatus(int ped)
	{
		bool flag = false;
		try
		{
			flag = ped != 0 && N.Exists(ped);
		}
		catch
		{
		}
		bool isDead = false;
		bool revivable = false;
		if (Patients.TryGetValue(ped, out var value) && value != null)
		{
			isDead = value.State == PatientState.Dead;
			try
			{
				revivable = value.Revivable(RulesFor(value));
			}
			catch
			{
			}
		}
		else
		{
			try
			{
				isDead = flag && N.IsDead(ped);
			}
			catch
			{
			}
		}
		string bodyState = "";
		try
		{
			bodyState = BodyState(ped) ?? "";
		}
		catch
		{
		}
		return PulseStatus.Of(flag, isDead, revivable, bodyState);
	}

	internal bool ApiRevive(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		if (!Patients.TryGetValue(ped, out var value) || value == null)
		{
			Log.Info("api revive: ped " + ped + " not tracked - nothing done");
			return false;
		}
		Rules r = RulesFor(value);
		bool flag = false;
		try
		{
			flag = value.Revivable(r);
		}
		catch
		{
		}
		string text = null;
		try
		{
			if (flag)
			{
				text = value.CprBlocker(r);
			}
		}
		catch
		{
		}
		if (!PulseStatus.MayRevive(exists: true, value.State == PatientState.Dead, flag, text))
		{
			string text2 = (flag ? (text ?? "blocked") : ((value.State != PatientState.Dead) ? "not no-pulse" : (value.Unsurvivable(r) ?? "CPR window closed")));
			Log.Info("api revive: ped " + ped + " not revivable (" + text2 + ") - a real death is never undone");
			return false;
		}
		value.Revive(r);
		DoRevive(value);
		Log.Info("api revive: ped " + ped + " brought back on the player CPR path");
		return true;
	}

	internal void PublishRevivable(bool on)
	{
		try
		{
			WoundsApi.RevivableProvider = (on ? new Func<int, string>(RevivableStatus) : null);
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.Revivable", on ? new Func<int, string>(RevivableStatus) : null);
		}
		catch
		{
		}
	}

	private Rules RulesFor(Patient p)
	{
		if (p == null || p.IsPlayer || !OrgOn)
		{
			return R;
		}
		if (_orgRules == null || _orgRulesCfg != Cfg)
		{
			_orgRules = Cfg.Org.BuildRules(Cfg.Rules);
			_orgRulesCfg = Cfg;
		}
		return _orgRules;
	}

	private Org OrgOf(Patient p)
	{
		if (!_org.TryGetValue(p.Ped, out var value))
		{
			value = new Org
			{
				Ped = p.Ped
			};
			_org[p.Ped] = value;
		}
		return value;
	}

	private static string F1(float f)
	{
		return f.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static string F0(float f)
	{
		return f.ToString("0", CultureInfo.InvariantCulture);
	}

	private static void OSetMaxHealth(int ped, int v)
	{
		if (N.DeadNpc(ped))
		{
			return;
		}
		try
		{
			Function.Call(17723414459326929363uL, ped, v);
		}
		catch
		{
		}
		try
		{
			Function.Call(1616366714517706933uL, ped, v);
		}
		catch
		{
		}
	}

	private static void ODrunk(int ped, float lvl)
	{
		try
		{
			Function.Call(4642313281418361555uL, ped, lvl > 0.02f, lvl);
		}
		catch
		{
		}
	}

	private static void OLocoInjured(int ped, bool on)
	{
		try
		{
			Function.Call(10033088139463591041uL, ped, on);
		}
		catch
		{
		}
	}

	private static void OMotionType(int ped, string t)
	{
		try
		{
			if (string.IsNullOrEmpty(t))
			{
				Function.Call(6410833782113968776uL, ped);
			}
			else
			{
				Function.Call(9941106486678434972uL, ped, t);
			}
		}
		catch
		{
		}
	}

	private static void OShootRate(int ped, int r)
	{
		try
		{
			Function.Call(7011436265342456540uL, ped, r);
		}
		catch
		{
		}
	}

	private static void ORagdoll(int ped, int minMs, int maxMs, int type)
	{
		if (PostureBlocks(ped))
		{
			return;
		}
		try
		{
			Function.Call<bool>(12581363652839441482uL, new InputArgument[7]
			{
				ped,
				minMs,
				maxMs,
				type,
				false,
				false,
				new InputArgument(N.NullPtrArg)
			});
		}
		catch
		{
		}
	}

	private static void OFlee(int ped, int from)
	{
		try
		{
			Function.Call(2499727468660491277uL, ped, from, 120f, -1, 0, 3f, 0);
		}
		catch
		{
		}
	}

	private static void OHandsUp(int ped, int facing)
	{
		try
		{
			Function.Call(17503999823725459728uL, ped, -1, facing, 2000, 0);
		}
		catch
		{
		}
	}

	private static void OCower(int ped, int from)
	{
		try
		{
			Function.Call(4517671858179444245uL, ped, -1, from, new InputArgument(N.NullPtrArg));
		}
		catch
		{
		}
	}

	private static float OSpeed(int ped)
	{
		try
		{
			return Function.Call<float>(18116755416937652097uL, new InputArgument[1] { ped });
		}
		catch
		{
			return 0f;
		}
	}

	private void OrgCollapse(int ped, bool forever)
	{
		if (Cfg.Org.CollapseStyle == "ragdoll")
		{
			ORagdoll(ped, forever ? 30000 : 8000, forever ? 60000 : 12000, Cfg.Org.RagdollType);
		}
		else
		{
			TaskKnockedOut(ped, forever);
		}
	}

	private void OrgPinTick(int now)
	{
		if (!OrgOn || !Cfg.AffectNpcs || _player == 0)
		{
			return;
		}
		if (!_orgBanner)
		{
			_orgBanner = true;
			Log.Info("organic: ON (" + Cfg.Org.Summary() + ") - NPC health pinned, PDOR/game HP decide nothing; player unchanged");
			if (Cfg.Org.StockKoUpgraded)
			{
				Log.Info("organic: stock CollapseStyle=knockout (old default in Wounds.ini) is now ragdoll (0.9.9.39, no fall clip). The ini was not edited. Set [Realism] KoClip=true to restore the old knockout animation.");
			}
			OrgCheckPdor();
		}
		PedPool(now);
		float num = Cfg.Org.PinRadius * Cfg.Org.PinRadius;
		int pinHealth = Cfg.Org.PinHealth;
		int num2 = 0;
		int num3 = 0;
		bool flag = now >= _nextFlagReassert || now < _nextFlagReassert - 60000;
		if (flag)
		{
			_nextFlagReassert = now + Cfg.FlagReassertMs;
		}
		for (int i = 0; i < _near.Count; i++)
		{
			int num4 = _near[i];
			if (!_nearHuman[i] || _nearD2[i] > num || !N.Exists(num4) || N.IsDead(num4))
			{
				continue;
			}
			if (++num2 > Cfg.Org.PinMaxPeds)
			{
				break;
			}
			if ((Patients.TryGetValue(num4, out var value) && value.State == PatientState.Dead) || !DeathFinish.PinMayTouch(exists: true, gameDead: false, woundsDead: false, _deadFinal.ContainsKey(num4), _finish.ContainsKey(num4)))
			{
				continue;
			}
			_org.TryGetValue(num4, out var value2);
			if (value2 != null && value2.PendingDeath != null)
			{
				OrgShotRagdollBlock(num4, value2, release: true);
			}
			else
			{
				if ((Cfg.IgnoreMissionPeds && N.IsMissionEntity(num4) && !N.BelongsToThisScript(num4)) || N.IsInVehicle(num4) || _pinReleased.Contains(num4))
				{
					continue;
				}
				OrgShotRagdollBlock(num4, value2, release: false, flag);
				PedFlagsOnce(num4, flag);
				int num5 = N.MaxHealth(num4);
				if (num5 < pinHealth)
				{
					if (!_origMax.ContainsKey(num4))
					{
						if (_origMax.Count > 800)
						{
							_origMax.Clear();
						}
						_origMax[num4] = num5;
					}
					OSetMaxHealth(num4, pinHealth);
				}
				if (N.Health(num4) < pinHealth - 5)
				{
					N.SetHealth(num4, pinHealth, 0);
					num3++;
					_snap[num4] = new Snap
					{
						Hp = N.Health(num4),
						Dead = false,
						SeenMs = now
					};
				}
			}
		}
		if (num3 > 0 && now - _orgPinLogged > 30000)
		{
			_orgPinLogged = now;
			Log.Dbg("organic: pinned " + num3 + " ped(s) back to " + pinHealth + " hp (of " + num2 + " near)");
		}
	}

	private void OrgNoCriticals(int ped)
	{
		if (!Cfg.Org.NoCriticalHits)
		{
			return;
		}
		try
		{
			Function.Call(1807067481085428835uL, ped, 263, true);
			BluntVictimFlags(ped);
			if (_noCrit.Add(ped))
			{
				if (_noCrit.Count > 800)
				{
					_noCrit.Clear();
				}
				if (Now - _noCritLogged > 60000)
				{
					_noCritLogged = Now;
					Log.Info("organic: vanilla critical hits (one-shot heart/head kills) off on NPCs near you (e.g. ped " + ped + ") - Wounds decides deaths");
				}
			}
		}
		catch
		{
		}
	}

	internal void OrgReleasePin(int h)
	{
		if (h != 0 && N.Exists(h) && !N.IsDead(h))
		{
			_pinReleased.Add(h);
			int value;
			int num = (_origMax.TryGetValue(h, out value) ? Math.Max(100, value) : 150);
			OSetMaxHealth(h, num);
			if (N.Health(h) > num)
			{
				N.SetHealth(h, num, 0);
			}
			try
			{
				Function.Call(1807067481085428835uL, h, 263, false);
			}
			catch
			{
			}
			try
			{
				Function.Call(15595138813470444107uL, h, 1);
			}
			catch
			{
			}
			_origMax.Remove(h);
			_noCrit.Remove(h);
			_shotBlock.Remove(h);
			Log.Info("organic: ped " + h + " released from the health pin (max " + num + ") - the game's damage applies to him again");
		}
	}

	internal void OrgReleaseAllPins(string why)
	{
		int num = 0;
		try
		{
			foreach (KeyValuePair<int, int> item in _origMax.ToList())
			{
				int key = item.Key;
				try
				{
					if (N.Exists(key) && !N.IsDead(key))
					{
						int num2 = Math.Max(100, item.Value);
						OSetMaxHealth(key, num2);
						if (N.Health(key) > num2)
						{
							N.SetHealth(key, num2, 0);
						}
						try
						{
							Function.Call(1807067481085428835uL, key, 263, false);
						}
						catch
						{
						}
						try
						{
							Function.Call(15595138813470444107uL, key, 1);
						}
						catch
						{
						}
						num++;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		_origMax.Clear();
		_noCrit.Clear();
		_shotBlock.Clear();
		Log.Info("organic: fail-safe - " + num + " pinned NPC(s) given their own health back (" + why + ")");
	}

	private void OrgShotRagdollBlock(int ped, Org o, bool release = false, bool reassert = true)
	{
		bool flag = !release && Cfg.Org.BlockShotRagdoll && (o == null || (!o.Down && !o.Unconscious && o.PendingDeath == null));
		bool flag2 = _shotBlock.Contains(ped);
		try
		{
			if (flag)
			{
				if (!flag2 || reassert)
				{
					Function.Call(2767847656522943876uL, ped, 1);
				}
				if (!flag2)
				{
					if (_shotBlock.Count > 600)
					{
						_shotBlock.Clear();
					}
					_shotBlock.Add(ped);
				}
				if (!flag2 && Now - _shotBlockLogged > 60000)
				{
					_shotBlockLogged = Now;
					Log.Info("organic: bullet-impact ragdoll blocked on living NPCs near you (e.g. ped " + ped + "); only Wounds drops them");
				}
			}
			else if (flag2)
			{
				Function.Call(15595138813470444107uL, ped, 1);
				_shotBlock.Remove(ped);
				Log.Dbg("organic: ped " + ped + " bullet ragdoll allowed again (down/out/dying)");
			}
		}
		catch
		{
		}
	}

	internal bool OrgCantStand(Patient p, out string why)
	{
		why = null;
		if (p == null)
		{
			return false;
		}
		bool flag = p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && (w.Bone == "hip socket" || w.Bone == "knee" || (w.Bone == "pelvis" && w.Shattered)));
		bool flag2 = p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && !w.Splinted && (w.Part == BodyPart.LThigh || w.Part == BodyPart.RThigh));
		int num = (from w in p.Wounds
			where w.Type == WoundType.Fracture && !w.Splinted && (w.Part == BodyPart.LCalf || w.Part == BodyPart.RCalf)
			select w.Part).Distinct().Count();
		why = (p.HasSpine ? "spine" : (flag ? "pelvis/hip/knee" : (flag2 ? "femur" : ((num >= 2) ? "both shins" : null))));
		if (why == null && _org.TryGetValue(p.Ped, out var value))
		{
			if (value.Unconscious)
			{
				why = "unconscious";
			}
			else if (value.Down)
			{
				why = "down: " + value.DownWhy;
			}
			else if (value.PendingDeath != null)
			{
				why = "dying";
			}
			else if (value.SinkAt != 0 && !value.SinkDone)
			{
				why = "sinking (class III shock)";
			}
		}
		return why != null;
	}

	private void OrgCheckPdor()
	{
		try
		{
			string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory ?? "", "..", "PedDamageOverhaul.ini");
			if (!File.Exists(path))
			{
				path = Path.Combine(Directory.GetCurrentDirectory(), "PedDamageOverhaul.ini");
			}
			if (!File.Exists(path))
			{
				Log.Info("organic: PedDamageOverhaul.ini not found - can't check PDOR's dying states");
				return;
			}
			string input = File.ReadAllText(path);
			string[] array = new string[16]
			{
				"DyingStateChance", "EnableNPCAccuracySystem", "ArterialBleedingFix", "SpineShotsParalyze", "KnockbackChance", "RagdollShotForce", "DamagedLegsDownTimeMin", "NPCHealthMin", "NPCHealthMax", "PoliceNPCHealthMin",
				"InjuredStaggerChance", "InjuredLegStumbleChanceOneLeg", "InjuredLegStumbleChanceBothLegs", "DisarmingChance", "WeaponDropOnStumble", "EHS_HeadshotVanillaChance"
			};
			foreach (string text in array)
			{
				Match match = Regex.Match(input, "(?im)^\\s*" + text + "\\s*=\\s*([^\\s;]+)");
				Log.Info("organic: PDOR " + text + " = " + (match.Success ? match.Groups[1].Value : "?"));
			}
		}
		catch (Exception ex)
		{
			Log.Info("organic: PDOR check failed " + ex.Message);
		}
	}

	private float ShotEnergy(uint weapon, CaliberProfile prof, HitInput hit)
	{
		Caliber caliber = prof?.Class ?? Caliber.Unknown;
		float num = Cfg.Org.EnergyFor(weapon, caliber);
		float num2 = ((!hit.Shooter.IsZero && !hit.Impact.IsZero) ? (hit.Impact - hit.Shooter).Length : 10f);
		float num3;
		switch (caliber)
		{
		default:
			num3 = Cfg.Org.HandgunFalloffPerM;
			break;
		case Caliber.Repeater:
		case Caliber.Rifle:
		case Caliber.Sniper:
			num3 = Cfg.Org.RifleFalloffPerM;
			break;
		case Caliber.Shotgun:
			num3 = Cfg.Org.PelletFalloffPerM;
			break;
		}
		float val = 1f - num3 * num2;
		float num4 = Math.Max((caliber == Caliber.Shotgun) ? 0.25f : 0.55f, val);
		return num * num4;
	}

	private static string BoneName(BodyPart part, HitResult r, out bool hip)
	{
		hip = false;
		switch (part)
		{
		case BodyPart.LThigh:
		case BodyPart.RThigh:
			return "femur";
		case BodyPart.LCalf:
		case BodyPart.RCalf:
			return "tibia";
		case BodyPart.LFoot:
		case BodyPart.RFoot:
			return "foot";
		case BodyPart.LUpperArm:
		case BodyPart.RUpperArm:
			return "humerus";
		case BodyPart.LForearm:
		case BodyPart.RForearm:
			return "forearm";
		case BodyPart.LHand:
		case BodyPart.RHand:
			return "hand";
		case BodyPart.Head:
			return "skull";
		case BodyPart.Torso:
			if (r != null && r.H < 0.15f)
			{
				hip = Math.Abs(r.Lat) > 0.08f;
				return "pelvis";
			}
			if (r != null && r.Track.Contains("sternum"))
			{
				return "sternum";
			}
			if (r != null && r.H > 0.92f && Math.Abs(r.Lat) > 0.06f)
			{
				return "clavicle";
			}
			return "ribs";
		default:
			return "bone";
		}
	}

	private void OrgOnShot(Patient p, List<HitResult> results, HitInput hit, CaliberProfile prof, uint weapon, List<KeyValuePair<Wound, HitResult>> touched, string src, int damager)
	{
		if (!OrgOn || p == null || p.IsPlayer || p.State == PatientState.Dead)
		{
			return;
		}
		Realism org = Cfg.Org;
		Org org2 = OrgOf(p);
		int num = (org2.LastShotMs = Now);
		org2.Shots++;
		if (org2.AdrStart == 0)
		{
			org2.AdrStart = num;
			org2.AdrEnd = num + (int)(org.AdrenalineBaseSec * org2.MindMult * 1000f);
		}
		float num2 = ShotEnergy(weapon, prof, hit);
		Caliber caliber = prof?.Class ?? Caliber.Unknown;
		_lastWeaponHit[p.Ped] = num;
		if (caliber == Caliber.Knife && src == "hit")
		{
			OrgKnifeStab(p, org2, results, num, hit, damager);
			return;
		}
		float value;
		float num3 = (org.CalBleed.TryGetValue(caliber, out value) ? value : 1f);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		HashSet<Wound> hashSet = new HashSet<Wound>();
		bool flag = true;
		bool flag2 = false;
		try
		{
			HitResult hitResult = results.FirstOrDefault((HitResult x) => x.Part == BodyPart.Torso);
			if (flag && hitResult != null && !hit.Impact.IsZero && !hit.Shooter.IsZero && hit.Bones.TryGetValue(56200, out var value2))
			{
				Vec3 value3;
				Vec3 vec = (hit.Bones.TryGetValue(14283, out value3) ? (value3 - value2).Normalized : new Vec3(0f, 0f, 1f));
				Vec3 vec2 = value2 - vec * 0.02f;
				Vec3 normalized = (hit.Impact - hit.Shooter).Normalized;
				Vec3 vec3 = hit.Impact - normalized * 0.05f;
				float num4 = Math.Max(0f, Math.Min(0.5f, Vec3.Dot(vec2 - vec3, normalized)));
				float length = (vec3 + normalized * num4 - vec2).Length;
				if (length <= org.PelvisRadius && !touched.Any((KeyValuePair<Wound, HitResult> kv) => kv.Key != null && kv.Key.Type == WoundType.Fracture && kv.Key.Part == BodyPart.Torso))
				{
					flag2 = true;
					Wound wound = p.AddWound(WoundType.Fracture, BodyPart.Torso, num);
					wound.ApplyCaliber(prof);
					touched.Add(new KeyValuePair<Wound, HitResult>(wound, hitResult));
					Log.Info("organic: ped " + p.Ped + " bullet line passes " + F1(length * 100f) + " cm from the pelvis (X-ray ball " + F0(org.PelvisRadius * 100f) + " cm) -> pelvis hit");
				}
				else if (length <= org.PelvisRadius)
				{
					flag2 = true;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("organic pelvis test: " + ex.Message);
		}
		foreach (KeyValuePair<Wound, HitResult> item in touched)
		{
			Wound key = item.Key;
			HitResult value4 = item.Value;
			if (key == null || !hashSet.Add(key))
			{
				continue;
			}
			bool flag3 = value4 != null && !string.IsNullOrEmpty(value4.Exit) && !value4.Lodged;
			float num5 = num3 * (flag3 ? org.ExitWoundMult : 1f);
			bool flag4 = key.AgeSec > 0.5f && key.Type != WoundType.Fracture && (Patient.IsTorsoOrgan(key.Type) || key.Type == WoundType.Heart || key.Type == WoundType.Aorta);
			key.Severity = (flag4 ? (key.Severity + num5) : num5);
			if (key.Type == WoundType.Fracture)
			{
				bool hip;
				string text = BoneName(key.Part, value4, out hip);
				if (flag2 && key.Part == BodyPart.Torso)
				{
					text = "pelvis";
				}
				float value5;
				float num6 = (org.BoneToughness.TryGetValue(text, out value5) ? value5 : 150f);
				double num7 = 1.0 - Math.Exp((0f - num2) / num6);
				bool flag5 = flag && flag2 && text == "pelvis" && num2 >= org.SkullPenEnergy;
				if (!flag5 && _orgRng.NextDouble() > num7)
				{
					p.Wounds.Remove(key);
					p.AddWound(WoundType.Flesh, key.Part, num).Severity = num3;
					list.Add(text + " held (" + F0(num2) + " ft-lb vs " + F0(num6) + ", p=" + (int)(num7 * 100.0) + "%)");
				}
				else
				{
					key.Bone = (hip ? "hip socket" : text);
					key.Shattered = ((text == "pelvis") ? (num2 >= org.PelvisShatterEnergy || hip || flag5) : (num2 >= num6 * org.ShatterFactor));
					list.Add((key.Shattered ? "SHATTERED " : "broken ") + key.Bone + (Names.IsLimb(key.Part) ? ("(" + Names.Part(key.Part) + ")") : ""));
				}
			}
		}
		if (touched.Any((KeyValuePair<Wound, HitResult> kv) => kv.Key != null && (Patient.IsTorsoOrgan(kv.Key.Type) || kv.Key.Type == WoundType.Heart || kv.Key.Type == WoundType.Aorta)) && src == "hit")
		{
			org2.TorsoTracks++;
			p.TorsoStackMult = OrgStackMult(org2);
			if (org2.TorsoTracks > 1)
			{
				list2.Add("organ track #" + org2.TorsoTracks + " -> torso bleeding x" + p.TorsoStackMult.ToString("0.00", CultureInfo.InvariantCulture));
			}
		}
		try
		{
			Rules rules = RulesFor(p);
			foreach (KeyValuePair<Wound, HitResult> item2 in touched)
			{
				Wound key2 = item2.Key;
				if (key2 != null && !key2.Tourniquet && (key2.Type == WoundType.Gut || key2.Type == WoundType.Bladder || key2.Type == WoundType.Stomach || key2.Type == WoundType.Liver || key2.Type == WoundType.Spleen || key2.Type == WoundType.VenaCava || key2.Type == WoundType.Kidney || key2.Type == WoundType.Lung || key2.Type == WoundType.Spine))
				{
					float num8 = rules.R(key2.Type).BleedPerSec * (key2.Lodged ? key2.LodgedMult : 1f);
					if (num8 > 0f && num8 * key2.Severity < org.TorsoBleedFloor)
					{
						key2.Severity = org.TorsoBleedFloor / num8;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			Rules rules2 = RulesFor(p);
			foreach (Wound wound4 in p.Wounds)
			{
				if (wound4 != null && !(wound4.AgeSec > 0.5f) && Names.IsLimb(wound4.Part) && (wound4.Type == WoundType.Flesh || wound4.Type == WoundType.Fracture))
				{
					float bleedPerSec = rules2.R(wound4.Type).BleedPerSec;
					if (bleedPerSec > 0f && bleedPerSec * wound4.Severity > org.LimbBleedCap)
					{
						wound4.Severity = org.LimbBleedCap / bleedPerSec;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			bool freshLegWound = false;
			bool vitalAlsoHit = false;
			foreach (Wound wound5 in p.Wounds)
			{
				if (wound5 != null && !(wound5.AgeSec > 0.5f) && LimbHitRule.IsLegPart(wound5.Part) && (wound5.Type == WoundType.Flesh || wound5.Type == WoundType.Fracture))
				{
					freshLegWound = true;
				}
			}
			foreach (HitResult result in results)
			{
				if (result != null && (result.Part == BodyPart.Head || result.Part == BodyPart.Neck || result.Part == BodyPart.Torso))
				{
					vitalAlsoHit = true;
				}
			}
			if (LimbHitRule.Starts(LimbHitRule.Enabled, hit?.Melee ?? false, caliber == Caliber.Knife, freshLegWound, vitalAlsoHit, p.State == PatientState.Dead, org2.Unconscious, N.IsHogtied(p.Ped), org2.PendingDeath != null))
			{
				bool num9 = org2.LimbDownUntil == 0 || num >= org2.LimbDownUntil;
				org2.LimbDownUntil = LimbHitRule.Until(num, LimbHitRule.DownSec);
				if (num9)
				{
					Log.Info("[LIMBHIT] ped " + p.Ped + " leg gunshot -> down, conscious for " + LimbHitRule.ClampSec(LimbHitRule.DownSec) + " s (no kill, no health write)");
				}
			}
		}
		catch (Exception ex2)
		{
			Log.Error("limbhit: " + ex2.Message);
		}
		try
		{
			bool flag6 = IsHostage(p.Ped);
			bool flag7 = N.IsHogtied(p.Ped);
			if (ShooterIdLog.ShouldLog(ShooterIdLog.Enabled, flag6 || flag7, hit?.Melee ?? false))
			{
				float distToVictim = -1f;
				float victimToPlayer = -1f;
				try
				{
					if (damager != 0 && N.Exists(damager))
					{
						distToVictim = Dist(N.Coords(damager), N.Coords(p.Ped));
					}
				}
				catch
				{
				}
				try
				{
					if (_player != 0)
					{
						victimToPlayer = Dist(N.Coords(p.Ped), N.Coords(_player));
					}
				}
				catch
				{
				}
				HitResult hitResult2 = results.FirstOrDefault();
				Log.Info(ShooterIdLog.Line(p.Ped, (hitResult2 != null) ? hitResult2.Part.ToString() : "?", Cfg.Calibers.NameOf(weapon), ShooterIdLog.Who(damager, _player), ShooterIdLog.Verdict(damager, _player, (_lastShotMs > 0) ? (Now - _lastShotMs) : (-1)), distToVictim, victimToPlayer, flag7, src));
			}
		}
		catch (Exception ex3)
		{
			Log.Error("shooterid: " + ex3.Message);
		}
		HitResult hitResult3 = results.FirstOrDefault((HitResult x) => x.Part == BodyPart.Head);
		if (caliber != Caliber.Arrow || !ArrowHeadRule0968.Enabled || !ArrowHeadPath0968(p, org, org2, hit, hitResult3, num, num2, list2))
		{
			Vec3 value6;
			Vec3 value7;
			if (hitResult3 != null && hitResult3.NonBrainHead)
			{
				float brainMissM = hitResult3.BrainMissM;
				if (num2 >= org.SkullPenEnergy && brainMissM <= org.HeadBrainMaxMiss)
				{
					Wound wound2 = p.AddWound(WoundType.Fracture, BodyPart.Head, num);
					string text2 = (wound2.Bone = WoundLabel.FractureBone(hitResult3.Part, hitResult3.Entry ?? hitResult3.TrackText));
					wound2.Shattered = false;
					OrgCollapse(p.Ped, forever: false);
					list2.Add("head hit, BRAIN MISSED (line " + F1(brainMissM * 100f) + "cm off the brain centre): " + ((text2 == "skull") ? "skull cracked" : ("broken " + text2)) + ", concussion, bleeding -> knocked down, ALIVE");
				}
				else
				{
					list2.Add("head graze / deflection, BRAIN MISSED (line " + F1(brainMissM * 100f) + "cm off the brain centre) -> scalp wound + concussion, ALIVE");
				}
			}
			else if (hitResult3 != null && hitResult3.BoneTrusted)
			{
				p.Wounds.RemoveAll((Wound w) => w.Type == WoundType.Head && w.AgeSec < 0.5f);
				p.AddWound(WoundType.Head, BodyPart.Head, num).TrackText = "brain (point-blank head: bone trusted)";
				org2.PendingDeath = "brain destroyed (point-blank head: bone trusted)";
				list2.Add("BRAIN -> instant limp collapse, dead");
				Log.Info("point-blank head: bone trusted - ped " + p.Ped + " gunshot through the brain");
			}
			else if (hitResult3 != null && hit.Bones.TryGetValue(21030, out value6) && hit.Bones.TryGetValue(14283, out value7))
			{
				Vec3 vec4 = value6 + (value6 - value7).Normalized * 0.05f;
				float num10 = 0f;
				if (!hit.Impact.IsZero && !hit.Shooter.IsZero)
				{
					Vec3 normalized2 = (hit.Impact - hit.Shooter).Normalized;
					Vec3 vec5 = vec4 - hit.Shooter;
					num10 = (vec5 - normalized2 * Vec3.Dot(vec5, normalized2)).Length;
				}
				bool num11 = hitResult3.Wounds.Contains(WoundType.Head) || (hitResult3.TrackText ?? "").IndexOf("brain", StringComparison.OrdinalIgnoreCase) >= 0;
				p.Wounds.RemoveAll((Wound w) => w.Type == WoundType.Head && w.AgeSec < 0.5f);
				if (num11 && num10 <= org.HeadBrainMaxMiss && num2 >= org.SkullPenEnergy)
				{
					p.AddWound(WoundType.Head, BodyPart.Head, num);
					org2.PendingDeath = "brain destroyed (track through the brain, line " + F1(num10 * 100f) + "cm off centre)";
					list2.Add("BRAIN (track through the brain) -> instant limp collapse, dead");
				}
				else if (num10 > org.HeadGrazeRadius)
				{
					p.AddWound(WoundType.Concussion, BodyPart.Head, num);
					p.AddWound(WoundType.Flesh, BodyPart.Head, num).Severity = 2f;
					list2.Add("head GRAZE (line " + F1(num10 * 100f) + "cm off centre) -> scalp wound + concussion, stays on his feet");
				}
				else if (num2 < org.SkullPenEnergy)
				{
					Wound wound3 = p.AddWound(WoundType.Fracture, BodyPart.Head, num);
					string text3 = (wound3.Bone = WoundLabel.FractureBone(hitResult3.Part, hitResult3.Entry ?? hitResult3.TrackText));
					wound3.Shattered = false;
					p.AddWound(WoundType.Concussion, BodyPart.Head, num);
					OrgCollapse(p.Ped, forever: false);
					list2.Add(((text3 == "skull") ? "skull cracked, not pierced" : ("broken " + text3 + ", not pierced")) + " (" + F0(num2) + " ft-lb) -> knocked out");
					PostureOnBulletBlunt(p, hit, num2, (text3 == "skull") ? "skull cracked" : ("broken " + text3));
				}
				else
				{
					p.AddWound(WoundType.Head, BodyPart.Head, num);
					org2.PendingDeath = "brain destroyed (clean head shot)";
					list2.Add("BRAIN -> instant limp collapse, dead");
				}
				try
				{
					DecerebrateCheck(p, org2, hit, value6, value7, num2);
				}
				catch (Exception ex4)
				{
					Log.Error("posture zones: " + ex4.Message);
				}
			}
		}
		if (caliber == Caliber.Arrow && Arrows09980.HeadRealism && hitResult3 != null)
		{
			ArrowHeadRealism09980(p, org2, hit, hitResult3, prof, num, list2);
		}
		HitResult hitResult4 = results.FirstOrDefault((HitResult x) => x.Wounds.Contains(WoundType.Spine));
		if (hitResult4 != null && org2.PendingDeath == null)
		{
			bool flag8 = hitResult4.Part == BodyPart.Neck || hitResult4.H > 0.88f;
			if (flag8 && (hitResult4.Part == BodyPart.Neck || hitResult4.H >= org.CervicalHighH) && DelayedLethalRule0958.CervicalDeathClock(DelayedLethalRule0958.Enabled))
			{
				org2.Unconscious = true;
				org2.UncWhy = "high cervical cord (no breathing)";
				OrgCollapse(p.Ped, forever: true);
				org2.PendingDeath = null;
				p.AddWound(WoundType.Spine, BodyPart.Neck, num).TimerSec = 0f;
				list2.Add("HIGH NECK SPINE -> limp collapse, stops breathing, dies in ~" + F0(org.CervicalDeathSec) + "s");
				org2.NextKoMs = num;
				org2.DownWhy = "cervical@" + num;
			}
			else
			{
				list2.Add((flag8 ? "neck spine -> arms and legs dead" : "back spine -> legs dead") + ", drops limp, stays down");
				OrgCollapse(p.Ped, forever: false);
			}
		}
		if (org2.PendingDeath == null && org.HeartShotKills && DelayedLethalRule0958.HeartKillsAtOnce(DelayedLethalRule0958.Enabled, org.HeartShotKills) && results.Any((HitResult x) => x != null && x.Wounds != null && x.Wounds.Contains(WoundType.Heart)))
		{
			org2.PendingDeath = "heart destroyed (gunshot through the heart)";
			list2.Add("HEART -> instant collapse, dead (vanilla)");
		}
		if (org2.PendingDeath == null && DelayedLethalRule0958.Enabled && results.Any((HitResult x) => x != null && x.Wounds != null && (x.Wounds.Contains(WoundType.Heart) || x.Wounds.Contains(WoundType.Aorta))))
		{
			try
			{
				OrgCollapse(p.Ped, forever: false);
			}
			catch
			{
			}
			list2.Add("HEART / AORTA -> drops at once, ALIVE, bleeds at the real rate (not an instant death)");
		}
		if (NoKnockRule0967.RunForceKnock(NoKnockRule0967.ForceKnock) && org2.PendingDeath == null && !org2.Down && !org2.Unconscious && !hit.Impact.IsZero && !hit.Shooter.IsZero)
		{
			float length2 = (hit.Impact - hit.Shooter).Length;
			bool num12 = results.Any((HitResult x) => !Names.IsArm(x.Part) && !Names.IsLeg(x.Part));
			bool flag9 = caliber == Caliber.Shotgun && length2 <= org.ForceKnockShotgunM;
			bool flag10 = num2 >= org.ForceKnockEnergy && length2 <= org.ForceKnockRangeM;
			if (num12 && (flag9 || flag10))
			{
				ORagdoll(p.Ped, 700, 1600, org.RagdollType);
				list2.Add("knocked off his feet (" + (flag9 ? "shotgun" : (F0(num2) + " ft-lb")) + " at " + F1(length2) + " m)");
			}
		}
		float num13 = 100f - p.Blood;
		string text4 = ((num < org2.AdrEnd) ? ("on " + F0((float)(org2.AdrEnd - num) / 1000f) + "s") : ((num < org2.CrashEnd) ? "crash" : "gone"));
		string text5 = string.Join(",", (from x in results.SelectMany((HitResult x) => x.Wounds)
			where x != WoundType.Fracture
			select x).Distinct().Select(delegate(WoundType x)
		{
			WoundType woundType = x;
			return woundType.ToString();
		}));
		string text6 = string.Join(" | ", results.Select((HitResult x) => (x.Entry ?? Names.Part(x.Part)) + (x.Lodged ? " (lodged)" : ((x.Exit != null) ? (" -> exit " + x.Exit) : ""))).Distinct());
		ApplyPointBlankGunDrop(p, org2, results, hit, list2);
		if (list2.Count == 0 || (list2.Count == 1 && list2[0].StartsWith("organ track")))
		{
			list2.Add(OrgPlainEffect(p, org2, results, touched));
		}
		string text7 = OrgEta(p, num13);
		Log.Info("SHOT ped=" + p.Ped + ((org2.Name.Length > 0) ? (" (" + org2.Name + ")") : "") + " src=" + src + " cal=" + ((prof != null) ? prof.Name : "?") + " E=" + F0(num2) + "ft-lb weapon=0x" + weapon.ToString("X8") + " path=" + text6 + " organs=" + ((text5.Length > 0) ? text5 : "none") + " bones=" + ((list.Count > 0) ? string.Join(",", list) : "none") + " blood=" + F0(num13) + "% lost bleed=" + F1(p.TotalBleed(RulesFor(p))) + "%/s shock=" + ShockName(num13) + " adrenaline=" + text4 + " untreated: " + text7 + " -> " + string.Join("; ", list2));
		try
		{
			OrgWoundDecals(p, org2, results, hit, num2);
		}
		catch (Exception ex5)
		{
			Log.Error("organic wound decal: " + ex5.Message);
		}
		if (org2.PendingDeath != null)
		{
			string pendingDeath = org2.PendingDeath;
			if (!TryDecerebrate(p, pendingDeath))
			{
				Kill(p, pendingDeath);
			}
		}
	}

	private void OrgWoundDecals(Patient p, Org o, List<HitResult> results, HitInput hit, float E)
	{
		Realism org = Cfg.Org;
		if (!org.WoundDecals || p == null || results == null || results.Count == 0)
		{
			return;
		}
		int ped = p.Ped;
		if (!_decalsDone.TryGetValue(ped, out var value))
		{
			if (_decalsDone.Count > 200)
			{
				_decalsDone.Clear();
			}
			value = new HashSet<string>();
			_decalsDone[ped] = value;
		}
		List<string> list = new List<string>();
		if (results.FirstOrDefault((HitResult x) => x.Part == BodyPart.Head) != null && !string.IsNullOrEmpty(org.HeadWoundPack))
		{
			list.Add(org.HeadWoundPack);
		}
		HitResult hitResult = results.FirstOrDefault((HitResult x) => x.Part == BodyPart.Torso);
		if (hitResult != null && (hitResult.Wounds.Contains(WoundType.Heart) || hitResult.Wounds.Contains(WoundType.Aorta) || hitResult.Wounds.Contains(WoundType.Lung) || hitResult.Wounds.Contains(WoundType.Liver) || hitResult.Wounds.Contains(WoundType.Spleen) || hitResult.Wounds.Contains(WoundType.VenaCava) || (!hitResult.Lodged && !string.IsNullOrEmpty(hitResult.Exit) && E >= org.SkullPenEnergy)))
		{
			bool flag = false;
			try
			{
				if (!hit.Impact.IsZero && !hit.Shooter.IsZero)
				{
					Vec3 normalized = (hit.Impact - hit.Shooter).Normalized;
					float num = Function.Call<float>(13992927676108592391uL, new InputArgument[1] { ped }) * (float)Math.PI / 180f;
					float num2 = 0f - (float)Math.Sin(num);
					float num3 = (float)Math.Cos(num);
					flag = normalized.X * num2 + normalized.Y * num3 > 0f;
				}
			}
			catch
			{
			}
			string text = (flag ? org.TorsoBackPack : org.TorsoFrontPack);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		foreach (string item in list)
		{
			if (value.Add(item))
			{
				try
				{
					Function.Call(5106960513763051839uL, ped, item, org.DecalDamage, 1f);
					Log.Info("organic: ped " + ped + " wound decal " + item);
				}
				catch (Exception ex)
				{
					Log.Error("APPLY_PED_DAMAGE_PACK " + item + ": " + ex.Message);
				}
			}
		}
	}

	private float OrgStackMult(Org o)
	{
		Realism org = Cfg.Org;
		return Math.Min(org.TorsoStackMax, 1f + org.TorsoHoleStack * (float)Math.Max(0, o.TorsoTracks - 1));
	}

	private string OrgEta(Patient p, float loss)
	{
		Realism org = Cfg.Org;
		float b = p.TotalBleed(RulesFor(p)) * Math.Max(0.01f, p.BleedMult);
		if (b <= 0.0001f)
		{
			return "not bleeding";
		}
		Func<float, string> func = delegate(float lim)
		{
			if (loss >= lim)
			{
				return "now";
			}
			float num = (lim - loss) / b;
			if (num >= 3600f)
			{
				return (num / 3600f).ToString("0.0", CultureInfo.InvariantCulture) + "h";
			}
			return (num >= 90f) ? (F0(num / 60f) + "m") : (F0(num) + "s");
		};
		return "sway " + func(org.WeakLoss) + ", collapse " + func(org.CollapseLoss) + ", faint " + func(org.UnconsciousLoss) + ", dead " + func(org.DeathLoss);
	}

	private string OrgPlainEffect(Patient p, Org o, List<HitResult> results, List<KeyValuePair<Wound, HitResult>> touched)
	{
		List<WoundType> list = new List<WoundType>();
		if (results != null)
		{
			foreach (HitResult result in results)
			{
				if (result != null && result.Wounds != null)
				{
					list.AddRange(result.Wounds);
				}
			}
		}
		if (touched != null)
		{
			foreach (KeyValuePair<Wound, HitResult> item in touched)
			{
				if (item.Key != null)
				{
					list.Add(item.Key.Type);
				}
			}
		}
		bool flag = false;
		if (results != null)
		{
			foreach (HitResult result2 in results)
			{
				if (result2 != null && Names.IsLeg(result2.Part) && result2.Wounds != null && result2.Wounds.Contains(WoundType.Fracture))
				{
					flag = true;
				}
			}
		}
		if (!flag && touched != null)
		{
			foreach (KeyValuePair<Wound, HitResult> item2 in touched)
			{
				if (item2.Key != null && item2.Key.Type == WoundType.Fracture && Names.IsLeg(item2.Key.Part))
				{
					flag = true;
				}
			}
		}
		return WoundLabel.PlainEffect(list, flag);
	}

	private string ShockName(float loss)
	{
		Realism org = Cfg.Org;
		if (loss >= org.DeathLoss)
		{
			return "fatal";
		}
		if (loss >= org.UnconsciousLoss)
		{
			return "IV(unconscious)";
		}
		if (loss >= org.CollapseLoss)
		{
			return "III(collapse)";
		}
		if (loss >= org.WeakLoss)
		{
			return "II(weak)";
		}
		return "I(none)";
	}

	private void OrgXrayMeta(Patient p, Dictionary<string, object> e)
	{
		if (!OrgOn || p == null || p.IsPlayer)
		{
			return;
		}
		Org org = OrgOf(p);
		string text = (Get(e, "Victim") as string) ?? "";
		if (text.Length > 0 && org.Name.Length == 0)
		{
			org.Name = text;
			OrgApplyMind(p, org);
		}
		if (!Cfg.XrayReclassify)
		{
			return;
		}
		string text2 = Get(e, "Effect") as string;
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		int key = ToInt(Get(e, "RecordedBoneId"));
		BoneTable.Map.TryGetValue(key, out var value);
		string text3 = text2.ToLowerInvariant();
		WoundType woundType = WoundType.Fracture;
		BodyPart part = value;
		string bone = null;
		bool flag = text3.Contains("shatter");
		if (text3.Contains("spine"))
		{
			woundType = WoundType.Spine;
			part = BodyPart.Torso;
		}
		else if (text3.Contains("pelvis") || text3.Contains("hip"))
		{
			part = BodyPart.Torso;
			bone = "pelvis";
		}
		else if (text3.Contains("knee"))
		{
			bone = "knee";
			if (!Names.IsLeg(part))
			{
				part = BodyPart.RCalf;
			}
		}
		else if (text3.Contains("foot"))
		{
			bone = "foot";
			if (!Names.IsLeg(part))
			{
				part = BodyPart.RFoot;
			}
		}
		else if (text3.Contains("leg"))
		{
			bone = ((part == BodyPart.LCalf || part == BodyPart.RCalf) ? "tibia" : "femur");
			if (!Names.IsLeg(part))
			{
				part = BodyPart.RThigh;
			}
		}
		else
		{
			if (!text3.Contains("arm") && !text3.Contains("hand") && !text3.Contains("elbow"))
			{
				Log.Info("xray-sync: ped " + p.Ped + " (" + text + ") X-ray effect '" + text2 + "' not mapped - Wounds keeps its own call");
				return;
			}
			bone = (text3.Contains("hand") ? "hand" : "humerus");
			if (!Names.IsArm(part))
			{
				part = BodyPart.RUpperArm;
			}
		}
		if ((woundType == WoundType.Spine) ? p.Has(WoundType.Spine) : p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && w.Part == part && (bone == null || w.Bone == bone || (bone == "knee" && w.Bone.Length > 0))))
		{
			Log.Info("xray-sync: ped " + p.Ped + " (" + text + ") X-ray '" + text2 + "' = Wounds (agree)");
			return;
		}
		if (Cfg.Org.XrayEffects != "trust")
		{
			Log.Info("xray-sync: ped " + p.Ped + " (" + text + ") X-ray says '" + text2 + "', Wounds disagrees (XrayEffects=check: logged only)");
			return;
		}
		Wound wound = p.AddWound(woundType, part, Now);
		if (woundType == WoundType.Fracture)
		{
			wound.Bone = bone;
			wound.Shattered = flag || bone == "pelvis" || bone == "knee";
		}
		Log.Info("xray-sync: ped " + p.Ped + " (" + text + ") X-ray says '" + text2 + "' -> Wounds adopts " + wound.Label + " (same record on both screens)");
	}

	private void MindsTick(int now)
	{
		if (!OrgOn || !Cfg.Org.ReadNemesisMinds || now < _mindsNextCheck)
		{
			return;
		}
		_mindsNextCheck = now + 20000;
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE");
		string pf = Path.Combine(path, "people.json");
		string nf = Path.Combine(path, "nemeses.json");
		DateTime dateTime = DateTime.MinValue;
		try
		{
			if (File.Exists(pf))
			{
				dateTime = File.GetLastWriteTimeUtc(pf);
			}
			if (File.Exists(nf))
			{
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(nf);
				if (lastWriteTimeUtc > dateTime)
				{
					dateTime = lastWriteTimeUtc;
				}
			}
		}
		catch
		{
			return;
		}
		if (dateTime == _mindsStamp)
		{
			return;
		}
		if ((DateTime.UtcNow - dateTime).TotalMilliseconds < 2000.0)
		{
			_mindsNextCheck = now + 2500;
		}
		else
		{
			if (Interlocked.CompareExchange(ref _mindsLoading, 1, 0) != 0)
			{
				return;
			}
			_mindsStamp = dateTime;
			ThreadPool.QueueUserWorkItem(delegate
			{
				try
				{
					Dictionary<string, Mind> dictionary = new Dictionary<string, Mind>(StringComparer.OrdinalIgnoreCase);
					Func<string, string[], object[]> func = (string f, string[] keep) => File.Exists(f) ? (LeanJson.ReadRecords(f, keep) as object[]) : null;
					object[] array = func(pf, MindPeopleKeys) ?? new object[0];
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] is Dictionary<string, object> d && Get(d, "Name") is string { Length: not 0 } text)
						{
							dictionary[text] = new Mind
							{
								Fear = ToF(Get(d, "Fear")),
								Hate = ToF(Get(d, "Grudge")),
								Temper = ((Get(d, "Temper") as string) ?? "")
							};
						}
					}
					array = func(nf, MindNemKeys) ?? new object[0];
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j] is Dictionary<string, object> d2 && Get(d2, "Name") is string { Length: not 0 } text2)
						{
							dictionary.TryGetValue(text2, out var value);
							dictionary[text2] = new Mind
							{
								Fear = ToF(Get(d2, "Fear")),
								Hate = ToF(Get(d2, "Hate")),
								Aggr = ((Get(d2, "Aggression") != null) ? ToF(Get(d2, "Aggression")) : 50f),
								Temper = (value?.Temper ?? "")
							};
						}
					}
					_minds = dictionary;
					Log.Dbg("organic: read " + dictionary.Count + " Nemesis minds");
				}
				catch (Exception ex)
				{
					Log.Info("organic: Nemesis minds read failed: " + ex.Message);
				}
				finally
				{
					Interlocked.Exchange(ref _mindsLoading, 0);
				}
			});
		}
	}

	private static float TemperBonus(string t)
	{
		return (t ?? "").ToLowerInvariant() switch
		{
			"hothead" => 0.3f, 
			"proud" => 0.2f, 
			"cold" => 0.1f, 
			"loyal" => 0.1f, 
			"coward" => -0.4f, 
			"drifter" => -0.1f, 
			_ => 0f, 
		};
	}

	private void OrgApplyMind(Patient p, Org o)
	{
		Dictionary<string, Mind> minds = _minds;
		if (minds != null && o.Name.Length != 0 && minds.TryGetValue(o.Name, out var value))
		{
			Realism org = Cfg.Org;
			o.Aggr = value.Aggr;
			o.Hate = value.Hate;
			o.Fear = value.Fear;
			o.Temper = value.Temper;
			o.MindKnown = true;
			float val = 1f + org.AdrenalineBravery * (value.Aggr - 50f) / 50f + org.AdrenalineAnger * value.Hate / 100f - org.AdrenalineFear * value.Fear / 100f + TemperBonus(value.Temper);
			o.MindMult = Math.Max(org.AdrenalineMinMult, Math.Min(org.AdrenalineMaxMult, val));
			if (o.AdrStart != 0)
			{
				o.AdrEnd = o.AdrStart + (int)(org.AdrenalineBaseSec * o.MindMult * 1000f);
			}
			Log.Info("organic: ped " + p.Ped + " is " + o.Name + " (temper " + ((value.Temper.Length > 0) ? value.Temper : "?") + ", aggression " + F0(value.Aggr) + ", hate " + F0(value.Hate) + ", fear " + F0(value.Fear) + ") -> adrenaline x" + o.MindMult.ToString("0.00", CultureInfo.InvariantCulture) + " = " + F0(org.AdrenalineBaseSec * o.MindMult) + "s");
		}
	}

	private void OrgUpdate(Patient p, int now, float dtSec, bool downedByGame, bool hostage)
	{
		Realism org = Cfg.Org;
		Org org2 = OrgOf(p);
		int ped = p.Ped;
		float num = Math.Max(0f, 100f - p.Blood);
		bool flag = org2.AdrStart != 0 && now < org2.AdrEnd;
		if (org2.AdrStart != 0 && !flag && org2.CrashEnd == 0)
		{
			org2.CrashEnd = now + (int)(org.CrashSec * 1000f);
			OrgPainPhase(p, org2, num);
		}
		bool flag2 = org2.CrashEnd != 0 && now < org2.CrashEnd;
		bool flag3 = N.IsHogtied(ped);
		if (NameSync09981.Enabled)
		{
			try
			{
				NameSyncOrg09981(p, org2, now);
			}
			catch
			{
			}
		}
		if (!org2.MindKnown && org2.Name.Length > 0)
		{
			OrgApplyMind(p, org2);
		}
		if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.InCampCare") is Func<int, bool> f && SafeCall(f, ped))
		{
			float blood = p.Blood;
			p.Blood = Math.Min(100f, p.Blood + 0.05f * dtSec);
			foreach (Wound wound in p.Wounds)
			{
				if (wound.Open && !Patient.IsInternal(wound.Type))
				{
					wound.Bandaged = true;
				}
			}
			CampCareOrgans(p, now, dtSec);
			if (now % 30000 < 300)
			{
				Log.Info("organic: ped " + ped + " cared for at camp, blood " + F0(blood) + " -> " + F0(p.Blood) + (HasOrganWounds(p) ? " (organs still need a doctor)" : ""));
			}
		}
		else
		{
			CampCareLeft(ped);
		}
		int num2 = org.SinkBendMs + org.SinkStumbleMs + org.SinkKneelMs;
		bool flag4 = org.StagedCollapse && org2.SinkAt != 0 && !org2.SinkDone && now - org2.SinkAt < num2 + 3000;
		if (num >= org.DeathLoss && !flag4)
		{
			if (!org2.PainOff)
			{
				PainAudio(ped, disabled: true);
				org2.PainOff = true;
			}
			Log.Info("organic: ped " + ped + " bled out quietly (" + F0(num) + "% of his blood lost, class IV) - weak, cold, gone");
			Kill(p, "blood loss (" + F0(num) + "% lost)");
			return;
		}
		if (org2.DownWhy.StartsWith("cervical@") && int.TryParse(org2.DownWhy.Substring(9), out var result) && (float)(now - result) >= org.CervicalDeathSec * 1000f)
		{
			Kill(p, "high spinal cord: stopped breathing");
			return;
		}
		if (p.StimMaskLoss > 0f && now < p.StimUntilMs)
		{
			num = Math.Max(0f, num - p.StimMaskLoss);
		}
		int num3 = ((num >= org.UnconsciousLoss) ? 3 : ((num >= org.CollapseLoss) ? 2 : ((num >= org.WeakLoss) ? 1 : 0)));
		if (num3 != org2.Stage)
		{
			if (org2.Stage >= 0 || num3 > 0)
			{
				Log.Info("organic: ped " + ped + ((org2.Name.Length > 0) ? (" (" + org2.Name + ")") : "") + " blood " + F0(num) + "% lost -> class " + ShockName(num) + (flag ? " [adrenaline]" : (flag2 ? " [crash]" : "")) + " bleed " + F1(p.TotalBleed(RulesFor(p))) + "%/s");
			}
			org2.Stage = num3;
		}
		bool flag5 = org2.DownWhy.StartsWith("cervical@");
		bool flag6 = num3 >= 3 || flag5 || (org2.Unconscious && num > org.WakeLoss);
		bool flag7 = org.StagedCollapse && !flag5 && !org2.Unconscious && !org2.Down && !flag3 && !org2.SinkDone && num3 >= 2 && (flag4 || (org2.SinkAt == 0 && !N.IsRagdoll(ped) && !p.HasSpine));
		if (flag7)
		{
			flag6 = false;
		}
		if (flag6 && !org2.Unconscious)
		{
			org2.Unconscious = true;
			org2.UncWhy = (flag5 ? "high cervical cord" : ("blood loss " + F0(num) + "%"));
			if (!hostage || org2.SinkAt != 0)
			{
				OrgCollapse(ped, forever: true);
			}
			PainAudio(ped, disabled: true);
			org2.PainOff = true;
			Log.Info("organic: ped " + ped + " FAINTS - limp collapse (" + org2.UncWhy + ")");
		}
		else if (!flag6 && org2.Unconscious)
		{
			org2.Unconscious = false;
			if (org2.PainOff)
			{
				PainAudio(ped, disabled: false);
				org2.PainOff = false;
			}
			if (!flag3 && (!hostage || Cfg.WakeReleaseHostagePose))
			{
				N.ClearTasks(ped);
			}
			Log.Info("organic: ped " + ped + " comes round (blood " + F0(num) + "% lost, bleeding " + F1(p.TotalBleed(RulesFor(p))) + "%/s)" + (hostage ? " - hostage pose released" : ""));
		}
		if (org2.Unconscious && !flag3 && (!hostage || org2.SinkAt != 0) && now >= org2.NextKoMs && !N.IsRagdoll(ped))
		{
			org2.NextKoMs = now + 4000;
			OrgCollapse(ped, forever: true);
		}
		org2.NeedsCare = org2.Unconscious || num3 >= 2 || p.TotalBleed(RulesFor(p)) >= 0.1f || p.LegBroken || p.HasSpine;
		bool flag8 = p.Wounds.Any((Wound w) => (w.Type == WoundType.Fracture && w.Bone == "hip socket") || (w.Bone == "pelvis" && w.Shattered) || w.Bone == "knee");
		bool flag9 = p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && !w.Splinted && (w.Part == BodyPart.LThigh || w.Part == BodyPart.RThigh));
		int num4 = (from w in p.Wounds
			where w.Type == WoundType.Fracture && !w.Splinted && (w.Part == BodyPart.LCalf || w.Part == BodyPart.RCalf)
			select w.Part).Distinct().Count();
		bool flag10 = p.HasSpine && BodyShotRule.SpineDowns(BodyShotRule.Enabled, p.Wounds.Count((Wound w) => w.Type == WoundType.Spine), num, org2.Down && org2.DownWhy == "spinal cord");
		if (p.HasSpine && !flag10)
		{
			BodyShotStagger(p, ped, "spine hit, " + F0(num) + "% lost");
		}
		string text = (flag10 ? "spinal cord" : (flag8 ? "pelvis/hip can't hold him" : (flag9 ? "broken femur" : ((num4 >= 2) ? "both shins broken" : ((num3 == 2 || (num3 >= 3 && flag7)) ? "class III shock, legs gone" : null)))));
		if (text == null && org2.DownWhy != null && org2.DownWhy.StartsWith("point-blank@"))
		{
			text = "point-blank gunshot";
		}
		if (text == null && LimbHitRule.Active(LimbHitRule.Enabled, now, org2.LimbDownUntil, p.State == PatientState.Dead, org2.Unconscious, flag3, org2.PendingDeath != null))
		{
			text = "leg shot";
		}
		if (num3 < 2 && org2.SinkAt != 0)
		{
			org2.SinkAt = 0;
			org2.SinkStumbled = (org2.SinkKneeled = (org2.SinkDone = false));
		}
		if (text != null && text.StartsWith("class III") && org.StagedCollapse && !org2.Down && !org2.Unconscious && !flag3 && !org2.SinkDone)
		{
			if (org2.SinkAt == 0)
			{
				org2.SinkAt = now;
				bool flag11 = false;
				try
				{
					flag11 = N.Speed(ped) < 0.4f;
				}
				catch
				{
				}
				Log.Info("organic: ped " + ped + ((org2.Name.Length > 0) ? (" (" + org2.Name + ")") : "") + " SINKING (class III, " + F0(num) + "% lost" + (hostage ? ", hostage" : "") + (flag11 ? ", standing still" : "") + "): bends over, stumbles, kneels, then goes down");
				if (flag11 && !hostage)
				{
					try
					{
						N.ClearTasks(ped);
					}
					catch
					{
					}
				}
				ODrunk(ped, Math.Max(0.6f, org.MaxDrunk));
				org2.DrunkSet = Math.Max(0.6f, org.MaxDrunk);
				OLocoInjured(ped, on: true);
				org2.LocoSet = "injured_general";
			}
			int num5 = now - org2.SinkAt;
			if (!org2.SinkStumbled && num5 >= org.SinkBendMs)
			{
				org2.SinkStumbled = true;
				ORagdoll(ped, org.SinkStumbleRagdollMs, org.SinkStumbleRagdollMs + 200, org.RagdollType);
				Log.Info("organic: ped " + ped + " sinking: stumbles (" + num5 + " ms)");
			}
			if (!org2.SinkKneeled && num5 >= org.SinkBendMs + org.SinkStumbleMs && !N.IsRagdoll(ped))
			{
				org2.SinkKneeled = true;
				try
				{
					N.RequestAnimDict(org.SinkKneelDict);
					N.ClearTasks(ped);
					N.PlayAnim(ped, org.SinkKneelDict, org.SinkKneelAnim, org.SinkKneelMs + 1000, 1);
				}
				catch
				{
				}
				Log.Info("organic: ped " + ped + " sinking: on his knees (" + num5 + " ms)");
			}
			if ((org2.SinkKneeled && num5 >= org.SinkBendMs + org.SinkStumbleMs + org.SinkKneelMs) || num5 >= num2 + 3000)
			{
				org2.SinkDone = true;
				try
				{
					N.StopAnim(ped, org.SinkKneelDict, org.SinkKneelAnim);
				}
				catch
				{
				}
				Log.Info("organic: ped " + ped + " sinking: goes down (" + num5 + " ms" + (org2.SinkKneeled ? "" : ", kneel never played") + ")");
			}
			else
			{
				text = null;
				_moveCaps.Add(new KeyValuePair<int, float>(ped, 1f));
			}
		}
		bool flag12 = text != null && !org2.Unconscious;
		if (flag12 != org2.Down || (flag12 && text != org2.DownWhy && !org2.DownWhy.StartsWith("cervical@")))
		{
			if (flag12)
			{
				Log.Info("organic: ped " + ped + " DOWN, conscious (" + text + ")");
			}
			else if (org2.Down && !org2.Unconscious && text == null)
			{
				Log.Info("organic: ped " + ped + " can stand again");
			}
			org2.Down = flag12;
			if (!org2.DownWhy.StartsWith("cervical@"))
			{
				org2.DownWhy = text ?? "";
			}
			if (flag12 && !flag3 && (!hostage || org2.SinkDone))
			{
				ORagdoll(ped, org.DownRagdollMs, org.DownRagdollMs + 3000, org.RagdollType);
				org2.NextDownMs = now + 1500;
			}
		}
		bool flag13 = false;
		if (Cfg.DownCarryNearM > 0f && org2.Down && !org2.Unconscious && !hostage)
		{
			try
			{
				flag13 = PedIsCarried(ped) || Dist(N.Coords(ped), N.Coords(_player)) <= Cfg.DownCarryNearM;
			}
			catch
			{
			}
		}
		if (flag13)
		{
			if (!org2.CarryKo)
			{
				org2.CarryKo = true;
				if (!PedIsCarried(ped) && !N.IsHogtied(ped))
				{
					try
					{
						N.SetLassoHogtieFlag(ped, 0, value: true);
					}
					catch
					{
					}
					if (KoDropRule.UsesRagdoll(Cfg.Org.CollapseStyle))
					{
						if (!N.IsRagdoll(ped))
						{
							try
							{
								ORagdoll(ped, Cfg.Org.DownRagdollMs, Cfg.Org.DownRagdollMs + 3000, Cfg.Org.RagdollType);
							}
							catch
							{
							}
						}
					}
					else
					{
						try
						{
							N.KnockedOut(ped, permanently: true);
						}
						catch
						{
						}
					}
				}
				Log.Info("organic: ped " + ped + " down near you - limp for the native carry (" + (KoDropRule.UsesRagdoll(Cfg.Org.CollapseStyle) ? "ragdoll + hogtie flag, no knockout clip" : "KO once, no re-ragdoll") + ")");
			}
			else if (Cfg.CarryNoWrithe099112 && !PedIsCarried(ped) && !N.IsHogtied(ped) && now >= org2.NextDownMs)
			{
				// 0.9.9.112 (Mike 12 Dec 22:02: "when this pops up i cannot fucking pick them up while wiggling is this intented"):
				// after the needle at 22:01:54 Griffin was "DOWN, conscious (spinal cord)" and got the one-time limp ragdoll, then
				// the game put him in its writhe and he stayed there (22:02:32 writhing, carriable=0) - the carry prompt can't show on
				// a writhing man. Now while he's down near you and not carried, writhe is broken back into a limp ragdoll (every
				// 1.5 s at most) so the native carry stays available. Kill: Wounds.ini [Realism] CarryNoWrithe=false.
				bool writhe099112 = false;
				try
				{
					writhe099112 = N.IsInWrithe(ped);
				}
				catch
				{
				}
				if (writhe099112)
				{
					org2.NextDownMs = now + 1500;
					try
					{
						N.SetLassoHogtieFlag(ped, 0, value: true);
						ORagdoll(ped, Cfg.Org.DownRagdollMs, Cfg.Org.DownRagdollMs + 3000, Cfg.Org.RagdollType);
					}
					catch
					{
					}
					if (_carryWritheSaid099112 == null)
					{
						_carryWritheSaid099112 = new Dictionary<int, int>();
					}
					if (!_carryWritheSaid099112.TryGetValue(ped, out var said099112) || now - said099112 >= 30000)
					{
						_carryWritheSaid099112[ped] = now;
						Log.Info("[CARRYWRITHE] ped " + ped + " was writhing while down near you - back to a limp ragdoll so you can pick him up (0.9.9.112)");
					}
				}
			}
		}
		else if (org2.CarryKo && (!org2.Down || Cfg.DownCarryNearM <= 0f))
		{
			org2.CarryKo = false;
		}
		if (org2.Down && !org2.CarryKo && !flag3 && (!hostage || org2.SinkDone) && now >= org2.NextDownMs && !N.IsRagdoll(ped))
		{
			org2.NextDownMs = now + 1500;
			ORagdoll(ped, org.DownRagdollMs, org.DownRagdollMs + 3000, org.RagdollType);
		}
		p.SupineMult = ((org2.Down || org2.Unconscious) ? org.SupineBleedMult : 1f);
		p.TorsoStackMult = OrgStackMult(org2);
		float num6 = (flag ? org.AdrenalineShockMask : 0f);
		float num7 = 0f;
		if (num > org.WeakLoss)
		{
			num7 = Math.Min(1f, (num - org.WeakLoss) / Math.Max(1f, org.CollapseLoss - org.WeakLoss)) * org.MaxDrunk;
		}
		num7 *= 1f - num6;
		if (flag2)
		{
			num7 = Math.Max(num7, 0.15f);
		}
		if (p.Has(WoundType.Concussion))
		{
			num7 = Math.Max(num7, 0.4f);
		}
		if (p.Wounds.Any((Wound w) => w.Type == WoundType.FemoralArtery || w.Type == WoundType.BrachialArtery || w.Type == WoundType.NeckArtery || w.Type == WoundType.Fracture || w.Type == WoundType.Flesh))
		{
			num7 = Math.Max(num7, flag ? 0.12f : 0.22f);
		}
		bool flag14 = org2.SinkAt != 0 && !org2.SinkDone;
		if (Math.Abs(num7 - org2.DrunkSet) > 0.05f && !org2.Unconscious && !flag14)
		{
			org2.DrunkSet = num7;
			ODrunk(ped, num7);
		}
		bool flag15 = p.Wounds.Any((Wound w) => (w.Part == BodyPart.RCalf || w.Part == BodyPart.RFoot || w.Part == BodyPart.RThigh) && w.Type != WoundType.Bruise);
		bool flag16 = p.Wounds.Any((Wound w) => (w.Part == BodyPart.LCalf || w.Part == BodyPart.LFoot || w.Part == BodyPart.LThigh) && w.Type != WoundType.Bruise);
		bool flag17 = num4 == 1 || p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && (w.Bone == "foot" || (w.Bone == "pelvis" && !w.Shattered)));
		bool flag18 = p.Wounds.Any((Wound w) => w.Type == WoundType.FemoralArtery || w.Type == WoundType.BrachialArtery || w.Type == WoundType.NeckArtery || w.Type == WoundType.Heart || w.Type == WoundType.Aorta || w.Type == WoundType.Lung || w.Type == WoundType.Flesh || w.Type == WoundType.Fracture || w.Type == WoundType.Liver || w.Type == WoundType.Spleen || w.Type == WoundType.Gut || w.Type == WoundType.Stomach || w.Type == WoundType.Kidney);
		string text2 = "";
		if (org.InjuredLoco && !org2.Down && !org2.Unconscious)
		{
			if (flag17 || flag15 || flag16)
			{
				text2 = ((flag16 && !flag15) ? "injured_left_leg" : "injured_right_leg");
			}
			else if (num >= org.InjuredWalkLoss || flag18 || (!flag && (p.Breathless == 2 || flag2)))
			{
				text2 = "injured_general";
			}
		}
		if (text2 != org2.LocoSet && !flag14)
		{
			OMotionType(ped, (text2.StartsWith("injured_") && text2 != "injured_general") ? text2 : "");
			OLocoInjured(ped, text2.Length > 0);
			Log.Dbg("organic: ped " + ped + " loco " + ((org2.LocoSet.Length > 0) ? org2.LocoSet : "normal") + " -> " + ((text2.Length > 0) ? text2 : "normal"));
			org2.LocoSet = text2;
		}
		float num8 = 3f;
		if (flag17)
		{
			num8 = 1f;
		}
		if (num3 >= 1)
		{
			num8 = Math.Min(num8, (num >= org.StumbleLoss) ? 1.3f : 2f);
		}
		if (!flag && p.Breathless == 2)
		{
			num8 = Math.Min(num8, 1.3f);
		}
		if (flag2)
		{
			num8 = Math.Min(num8, 2f);
		}
		if (num8 < 3f && !downedByGame && !hostage && !org2.Down && !org2.Unconscious)
		{
			_moveCaps.Add(new KeyValuePair<int, float>(ped, num8));
		}
		if (org2.AccBase < 0)
		{
			try
			{
				org2.AccBase = N.GetAccuracy(ped);
			}
			catch
			{
				org2.AccBase = 50;
			}
			if (p.AccuracyOrig < 0)
			{
				p.AccuracyOrig = org2.AccBase;
			}
		}
		float num9 = 1f;
		if (p.Wounds.Any((Wound w) => w.Part == BodyPart.RHand && w.Type != WoundType.Bruise))
		{
			num9 *= 0.35f;
		}
		if (p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && w.Part == BodyPart.RForearm))
		{
			num9 *= 0.4f;
		}
		if (p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && w.Part == BodyPart.RUpperArm))
		{
			num9 *= 0.5f;
		}
		if (p.Wounds.Any((Wound w) => w.Type == WoundType.Fracture && (w.Part == BodyPart.LUpperArm || w.Part == BodyPart.LForearm || w.Part == BodyPart.LHand)))
		{
			num9 *= 0.7f;
		}
		if (num > org.WeakLoss)
		{
			num9 *= 1f - 0.6f * Math.Min(1f, (num - org.WeakLoss) / Math.Max(1f, org.UnconsciousLoss - org.WeakLoss)) * (1f - num6);
		}
		if (!flag && p.Breathless > 0)
		{
			num9 *= ((p.Breathless == 2) ? 0.7f : 0.85f);
		}
		if (flag2)
		{
			num9 *= 0.8f;
		}
		if (p.Has(WoundType.Concussion))
		{
			num9 *= 0.6f;
		}
		int num10 = Math.Max(2, (int)((float)org2.AccBase * num9));
		if (num10 != org2.AccSet)
		{
			org2.AccSet = num10;
			try
			{
				N.SetAccuracy(ped, num10);
			}
			catch
			{
			}
		}
		int num11 = Math.Max(20, (int)(100f * ((num > org.WeakLoss) ? (1f - 0.5f * Math.Min(1f, (num - org.WeakLoss) / 25f)) : 1f)));
		if (num11 != org2.RateSet)
		{
			org2.RateSet = num11;
			OShootRate(ped, num11);
		}
		if (!org2.Down && !org2.Unconscious && !flag3 && !hostage && !downedByGame && now - org2.LastStumbleMs > org.StumbleMinGapMs)
		{
			float num12 = 0f;
			if (num > org.StumbleLoss)
			{
				num12 = org.StumbleChance * Math.Min(1.5f, (num - org.StumbleLoss) / Math.Max(1f, org.CollapseLoss - org.StumbleLoss));
			}
			if (num4 == 1)
			{
				num12 += 0.04f;
			}
			if (num12 > 0f && OSpeed(ped) > 1.6f && _orgRng.NextDouble() < (double)num12)
			{
				org2.LastStumbleMs = now;
				ORagdoll(ped, 500, 1300, org.RagdollType);
				Log.Dbg("organic: ped " + ped + " stumbles (blood " + F0(num) + "% lost" + ((num4 == 1) ? ", broken shin" : "") + ")");
			}
		}
	}

	private static bool SafeCall(Func<int, bool> f, int ped)
	{
		try
		{
			return f(ped);
		}
		catch
		{
			return false;
		}
	}

	private void OrgPainPhase(Patient p, Org o, float loss)
	{
		int ped = p.Ped;
		if (o.Unconscious || o.Down || N.IsHogtied(ped) || IsHostage(ped))
		{
			o.Behaviour = "none (down/held)";
			return;
		}
		bool flag = loss >= 10f || p.Wounds.Any((Wound w) => w.Type != WoundType.Bruise && w.Type != WoundType.Flesh) || p.Wounds.Count((Wound w) => w.Type == WoundType.Flesh) >= 2;
		string text = (o.Temper ?? "").ToLowerInvariant();
		float num = (o.Aggr - 50f) / 50f + o.Hate / 100f - o.Fear / 100f + TemperBonus(text) * 1.5f - (flag ? 0.3f : 0f) - loss / 60f;
		float num2 = (float)_orgRng.NextDouble() * 0.6f - 0.3f;
		string text2;
		switch (text)
		{
		case "proud":
		case "hothead":
			text2 = ((num + num2 > -0.6f) ? "fight" : "flee");
			break;
		case "coward":
			text2 = ((num + num2 > 0.2f) ? "flee" : "beg");
			break;
		default:
			text2 = ((num + num2 > 0.1f) ? "fight" : ((num + num2 > -0.5f) ? "flee" : "beg"));
			break;
		}
		string why;
		bool flag2 = OrgCantStand(p, out why);
		if (text2 == "beg" && !flag2)
		{
			text2 = "flee";
		}
		if (text2 == "flee" && flag2)
		{
			text2 = ((text == "coward") ? "beg" : "fight");
		}
		o.Behaviour = text2;
		Log.Info("organic: ped " + ped + ((o.Name.Length > 0) ? (" (" + o.Name + ")") : "") + " adrenaline gone, pain sets in -> " + text2.ToUpperInvariant() + " (temper " + ((text.Length > 0) ? text : "?") + ", courage " + num.ToString("0.00", CultureInfo.InvariantCulture) + (o.MindKnown ? "" : ", mind unknown") + ")");
		if (text2 == "flee")
		{
			OFlee(ped, _player);
			OLocoInjured(ped, on: true);
			OMotionType(ped, "injured_general");
			o.LocoSet = "injured_general";
		}
		else if (text2 == "beg")
		{
			if (_orgRng.Next(100) < 50)
			{
				OHandsUp(ped, _player);
			}
			else
			{
				OCower(ped, _player);
			}
		}
		Raise("pain", p, text2);
	}

	private void OrgRelease(Patient p)
	{
		if (!_org.TryGetValue(p.Ped, out var value))
		{
			return;
		}
		_org.Remove(p.Ped);
		if (!N.Exists(p.Ped) || N.IsDead(p.Ped))
		{
			return;
		}
		try
		{
			if (value.DrunkSet > 0f)
			{
				ODrunk(p.Ped, 0f);
			}
			if (value.LocoSet.Length > 0)
			{
				OLocoInjured(p.Ped, on: false);
				OMotionType(p.Ped, "");
			}
			if (value.RateSet >= 0)
			{
				OShootRate(p.Ped, 100);
			}
			if (value.PainOff)
			{
				PainAudio(p.Ped, disabled: false);
			}
		}
		catch
		{
		}
	}

	internal bool OrgNeedsCare(int ped)
	{
		if (OrgOn && _org.TryGetValue(ped, out var value) && value.NeedsCare && Patients.TryGetValue(ped, out var value2))
		{
			return value2.State != PatientState.Dead;
		}
		return false;
	}

	internal bool OrgIsOut(int ped)
	{
		string why;
		return OrgIsOut(ped, out why);
	}

	internal bool OrgIsOut(int ped, out string why)
	{
		why = null;
		if (IsLeftForDead(ped))
		{
			why = "left for dead";
			return true;
		}
		if (!_org.TryGetValue(ped, out var value))
		{
			return false;
		}
		if (value.Unconscious)
		{
			why = "unconscious (" + value.UncWhy + ")";
			return true;
		}
		return false;
	}

	internal string OrgQuery(int ped)
	{
		if (!OrgOn)
		{
			return "";
		}
		if (!_org.TryGetValue(ped, out var value))
		{
			string why = null;
			Patient value2;
			bool flag = Patients.TryGetValue(ped, out value2) && OrgCantStand(value2, out why);
			return ";organic=1;cantstand=" + (flag ? 1 : 0) + (flag ? (";cantstandwhy=" + why) : "");
		}
		string why2 = null;
		Patient value3;
		bool flag2 = Patients.TryGetValue(ped, out value3) && OrgCantStand(value3, out why2);
		return ";organic=1;needscare=" + (value.NeedsCare ? 1 : 0) + ";unconscious=" + (value.Unconscious ? 1 : 0) + ";down=" + (value.Down ? 1 : 0) + ";cantstand=" + (flag2 ? 1 : 0) + (flag2 ? (";cantstandwhy=" + why2) : "") + ((value.SinkAt != 0 && !value.SinkDone) ? ";sinking=1" : "") + ((value.Behaviour.Length > 0) ? (";pain=" + value.Behaviour) : "");
	}

	private uint CtrlOf(int p)
	{
		if (p != 0 && p == _pMenuNext)
		{
			return _cMenuNext;
		}
		if (p != 0 && p == _pMenuUse)
		{
			return _cMenuUse;
		}
		if (p == _pMainR || p == _pNextR)
		{
			return _cR;
		}
		if (p == _pMainF || p == _pNextF || p == _pNextHold)
		{
			return _cF;
		}
		if (p == _pMainAlt)
		{
			return _cAlt;
		}
		if (p == _pWheel)
		{
			return _cScrollN;
		}
		return 0u;
	}

	public WoundsScript()
	{
		_dir = ResolveDir(out var how);
		Log.FilePath = Path.Combine(_dir, "Wounds.log");
		Log.Reset();
		Log.Info("---- session start, log=" + Log.FilePath + " (dir from " + how + ")");
		Cfg = Config.Load(Path.Combine(_dir, "Wounds.ini"));
		try
		{
			KatKeys.LoadIni(Path.Combine(_dir, "Wounds.ini"), "Wounds", 50, Log.Info, PromptDraw.VarString, PromptDraw.KeyOf);
		}
		catch
		{
		}
		try
		{
			KatHold.LoadIni(Path.Combine(_dir, "Wounds.ini"), 2, "Wounds", Log.Info);
		}
		catch
		{
		}
		PromptDraw.HubLegacyText = KatKeys.LegacyText;
		PromptDraw.LockPlacement = Cfg.LockPlacement;
		PromptDraw.PlaceNeedsPage = Cfg.SkPlaceNeedsPage;
		PromptDraw.LockTarget = delegate
		{
			try
			{
				return InteractionTargetPed();
			}
			catch
			{
				return 0;
			}
		};
		if (!KatKeys.LegacyText)
		{
			Cfg.PromptStyle = "native";
			Cfg.PromptLegacyText = false;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.MenuOpen", (Func<bool>)(() => _menuOpen));
		}
		catch
		{
		}
		Log.Debug = Cfg.DebugLog;
		Log.Info("Wounds mod v" + typeof(WoundsScript).Assembly.GetName().Version?.ToString() + " loading. Enabled=" + Cfg.Enabled + " ini=" + Cfg.Path);
		Log.Info(NoKnockRule0967.LoadLine(NoKnockRule0967.PointBlankDrop, NoKnockRule0967.ForceKnock));
		Log.Info(ArrowHeadRule0968.LoadLine(ArrowHeadRule0968.Enabled, ArrowHeadRule0968.SkullPen, Cfg.Org.SkullPenEnergy));
		Log.Info(BlastRule0969.LoadLine(BlastRule0969.Enabled, BlastRule0969.Throw, BlastRule0969.Molotov, BlastRule0969.CloseM, BlastRule0969.MidM));
		Log.Info(PotionRule0970.LoadLine());
		Log.Info(GrabCutRule09971.LoadLine());
		Log.Info(GunBlowNeedsMelee09973.LoadLine());
		Log.Info(DressingRule09974.LoadLine());
		Log.Info(WhipFixRule09976.LoadLine());
		Log.Info(Leftovers09979.LoadLine());
		Log.Info("realism: " + Cfg.Org.Summary() + (Cfg.Org.Organic ? " (NPCs only; player keeps the hp model)" : " (organic off: classic hp model)"));
		List<KeyValuePair<string, KeyCombo>> list = new List<KeyValuePair<string, KeyCombo>>
		{
			new KeyValuePair<string, KeyCombo>("KillSwitch", Cfg.KillSwitchKey),
			new KeyValuePair<string, KeyCombo>("SelfTreatKey", Cfg.SelfTreatKey)
		};
		if (!Cfg.UsePrompts)
		{
			list.Add(new KeyValuePair<string, KeyCombo>("WoundList", Cfg.WoundListKey));
			list.Add(new KeyValuePair<string, KeyCombo>("Treat", Cfg.TreatKey));
			list.Add(new KeyValuePair<string, KeyCombo>("Hogtie", Cfg.HogtieKey));
		}
		foreach (KeyValuePair<string, KeyCombo> item in list)
		{
			string text = Config.ReservedOwner(item.Value);
			if (text != null)
			{
				Log.Error("WARNING: key " + item.Key + "=" + item.Value.ToString() + " is already used by " + text + ". Change it in Wounds.ini.");
			}
		}
		LoadSupplies();
		Runtime.Instance = this;
		WoundsApi.QueryProvider = QueryPatient;
		PublishRevivable(on: true);
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.NeedsCare", new Func<int, bool>(OrgNeedsCare));
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.Path", new Func<int, string>(ApiPath));
		PublishBodyState(on: true);
		CtrlWatch.TabBlockAllowed = () => _menuOpen;
		DeadVerdictInit();
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.OrganShapes", new Func<int[], float[], string>(ApiOrganShapes));
		Bus.Install();
		LoadTbHook();
		ShopNPublish(on: true);
		PostureInit();
		HealerInit();
		FieldCareInit();
		WoundsApi.IsRunning = Cfg.Enabled;
		base.Tick += OnTick;
		base.KeyDown += OnKeyDown;
		base.KeyUp += OnNpcHitPopupKeyUp;
		base.Aborted += OnAborted;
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
			string codeBase = typeof(WoundsScript).Assembly.CodeBase;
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
		try
		{
			string directoryName2 = Path.GetDirectoryName(typeof(WoundsScript).Assembly.Location);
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

	internal void Hint(string msg)
	{
		try
		{
			if (Cfg.ShowHints)
			{
				RDR2.UI.Screen.DisplaySubtitle(UiText.Clean(msg));
			}
		}
		catch
		{
		}
		Log.Dbg("hint: " + msg);
	}

	private static Vec3 V(Vector3 v)
	{
		return new Vec3(v.X, v.Y, v.Z);
	}

	private static float Dist(Vector3 a, Vector3 b)
	{
		float num = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = a.Z - b.Z;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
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

	private void Init()
	{
		_evDamaged = N.Hash("EVENT_ENTITY_DAMAGED");
		_evLoot = N.Hash("EVENT_LOOT_COMPLETE");
		string[] array = new string[33]
		{
			"WEAPON_UNARMED", "WEAPON_FALL", "WEAPON_FIRE", "WEAPON_DROWNING", "WEAPON_DROWNING_IN_VEHICLE", "WEAPON_EXPLOSION", "WEAPON_RUN_OVER_BY_CAR", "WEAPON_RAMMED_BY_CAR", "WEAPON_HIT_BY_WATER_CANNON", "WEAPON_BLEEDING",
			"WEAPON_EXHAUSTION", "WEAPON_ELECTRIC_FENCE", "WEAPON_POISONOUS_GAS", "WEAPON_LASSO", "WEAPON_LASSO_REINFORCED", "WEAPON_MELEE_LANTERN", "WEAPON_HORSE", "WEAPON_ANIMAL", "WEAPON_COUGAR", "WEAPON_WOLF",
			"WEAPON_WOLF_MEDIUM", "WEAPON_WOLF_SMALL", "WEAPON_BEAR", "WEAPON_ALLIGATOR", "WEAPON_SNAKE", "WEAPON_DEER", "WEAPON_MOOSE", "WEAPON_MUSKRAT", "WEAPON_BADGER", "WEAPON_BOAR",
			"WEAPON_FISHINGROD", "WEAPON_KIT_BINOCULARS", "WEAPON_KIT_CAMERA"
		};
		foreach (string s in array)
		{
			_skipWeapons.Add(N.Hash(s));
		}
		try
		{
			int num = N.MsPerGameMinute();
			if (num > 0)
			{
				_msPerGameMin = num;
			}
		}
		catch
		{
		}
		_init = true;
		Log.Info("init: EVENT_ENTITY_DAMAGED=0x" + _evDamaged.ToString("X8") + " msPerGameMinute=" + _msPerGameMin + " supplies: " + Sup.Summary());
	}

	private void OnTick(object sender, EventArgs e)
	{
		long t = TickProf.Begin();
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
				NoKnockbackTick099125();
			}
			catch
			{
			}
			try
			{
				RulesTick099125();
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
			OnTickBody(sender, e);
		}
		finally
		{
			TickProf.End(t, "Wounds");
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
			_player = N.PlayerPed();
			ProcessApiQueue();
			while (_keys.Count > 0)
			{
				HandleKey(_keys.Dequeue());
			}
			if (_player == 0 || !N.Exists(_player))
			{
				return;
			}
			MeleeGuardFrame();
			BodyHoldTick099118();
			HungerTick099121(Now);
			BoneKnitTick099122(Now);
			FixD821Frame();
			try
			{
				DeathFinishTick();
			}
			catch (Exception ex)
			{
				Log.Error("death finish: " + ex.Message);
			}
			ShotEvidenceFrame();
			if (Cfg.UseDamageEvents || Cfg.LootRestock)
			{
				ReadEvents();
			}
			ApplyFrameEffects();
			ShopFrame(Now);
			try
			{
				BloodFrame(Now);
			}
			catch (Exception ex2)
			{
				Log.Error("blood frame: " + ex2.Message);
			}
			try
			{
				HoldFrame(Now);
			}
			catch (Exception ex3)
			{
				Log.Error("hold frame: " + ex3.Message);
			}
			try
			{
				PlayerGuardTick(Now);
			}
			catch
			{
			}
			try
			{
				CoreIconsTick(Now);
			}
			catch
			{
			}
			int now = Now;
			if (Cfg.PollFallback && (now >= _nextPoll || now < _nextPoll - 5000))
			{
				_nextPoll = now + Cfg.PollIntervalMs;
				PollNearby(now);
				MeleeDisarmTick0986(now);
				ConcussKdTick0990(now);
			}
			if (now >= _nextPin || now < _nextPin - 5000)
			{
				_nextPin = now + Cfg.PinTickMs;
				try
				{
					OrgPinTick(now);
				}
				catch (Exception ex4)
				{
					Log.Error("organic pin: " + ex4.Message);
				}
			}
			if (now < _lastLogic - 5000)
			{
				OnGameLoaded();
			}
			UpdateAction(now);
			UpdateHogties(now);
			PromptsTick(now);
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
			_errors = 0;
		}
		catch (Exception ex5)
		{
			OnError("tick", ex5);
		}
		finally
		{
			try
			{
				if (!_killed && Cfg.Enabled && _init && _player != 0 && !Game.IsLoading && !N.LoadingScreen())
				{
					Gfx.Begin();
					if (Cfg.UsePrompts)
					{
						PromptGroupsFrame();
					}
					DrawUi(Now);
				}
			}
			catch (Exception ex6)
			{
				OnError("draw", ex6);
			}
		}
	}

	private void OnError(string where, Exception ex)
	{
		_errors++;
		Log.Error(where + ": " + ex);
		if (_errors >= Cfg.MaxErrorsBeforeKill)
		{
			Log.Error("Too many consecutive errors, engaging kill switch.");
			KillSwitch("errors");
		}
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		// BugMark F12 note box open (Mike 13-14 Dec "THE F12 MENU SHOULD LOCK THE KEYBOARD UNTIL I FINISH THE REPORTS"): no keys.
		if (AppDomain.CurrentDomain.GetData("BugMark.v1.Typing") is bool bmT && bmT)
		{
			return;
		}
		if (!_killed && Cfg.Enabled && _keys.Count < 16)
		{
			_keys.Enqueue(e);
		}
	}

	private void OnNpcHitPopupKeyUp(object sender, KeyEventArgs e)
	{
		if (!_killed && Cfg.Enabled && Cfg.NpcHitPopupKey.Matches(e.KeyCode, e.Control, e.Shift, e.Alt))
		{
			Cfg.ShowNpcHitPopups = !Cfg.ShowNpcHitPopups;
			Hint(Cfg.ShowNpcHitPopups ? "NPC hit popups on." : "NPC hit popups off.");
		}
	}

	private void HandleKey(KeyEventArgs e)
	{
		try
		{
			Keys keyCode = e.KeyCode;
			bool control = e.Control;
			bool shift = e.Shift;
			bool alt = e.Alt;
			if (PostureHandleKey(keyCode, control, shift, alt))
			{
				return;
			}
			if (Cfg.KillSwitchKey.Matches(keyCode, control, shift, alt))
			{
				KillSwitch("key");
			}
			else
			{
				if ((_menuOpen && MenuKey(keyCode)) || (_shopMenuOpen && ShopMenuKey(keyCode)) || (!_menuOpen && Cfg.ShopEnabled && Cfg.ShopMenuKey.Matches(keyCode, control, shift, alt) && (ShopNKeyStandAside(Now) || ShopMenuTryOpen(Now))))
				{
					return;
				}
				if (Cfg.StimulantKey.Matches(keyCode, control, shift, alt) && !PlayerDownedByMod())
				{
					QuickStimulant();
				}
				else if (Cfg.HoleTestKey.Key != 0 && Cfg.HoleTestKey.Matches(keyCode, control, shift, alt))
				{
					HoleTest();
				}
				else if (Cfg.UsePrompts)
				{
					if (Cfg.SelfTreatKey.Matches(keyCode, control, shift, alt) && !PlayerDownedByMod() && !Cfg.SelfTScheme)
					{
						OnSelfTreatKey();
					}
				}
				else if (Cfg.TreatKey.Matches(keyCode, control, shift, alt))
				{
					OnTreatKey();
				}
				else if (Cfg.WoundListKey.Matches(keyCode, control, shift, alt))
				{
					_hudOpen = !_hudOpen;
				}
				else if (Cfg.HogtieKey.Matches(keyCode, control, shift, alt))
				{
					OnHogtieKey();
				}
			}
		}
		catch (Exception ex)
		{
			OnError("key " + e.KeyCode, ex);
		}
	}

	private void ProcessApiQueue()
	{
		Action[] array = null;
		lock (WoundsApi.Lock)
		{
			if (WoundsApi.Pending.Count > 0)
			{
				array = WoundsApi.Pending.ToArray();
				WoundsApi.Pending.Clear();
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
				Log.Error("api: " + ex.Message);
			}
		}
	}

	private unsafe void ReadEvents()
	{
		int num = N.EventCount(0);
		if (num <= 0)
		{
			return;
		}
		int now = Now;
		if (num > 64)
		{
			num = 64;
		}
		int num2 = 0;
		ulong* ptr = stackalloc ulong[12];
		for (int i = 0; i < num; i++)
		{
			uint num3 = N.EventAt(0, i);
			if (num3 == _evDamaged)
			{
				if (!Cfg.UseDamageEvents || num2 >= Cfg.MaxHitsPerFrame)
				{
					continue;
				}
				for (int j = 0; j < 12; j++)
				{
					ptr[j] = 0uL;
				}
				bool flag = false;
				try
				{
					flag = N.EventData(0, i, ptr, 9);
				}
				catch (Exception ex)
				{
					Log.Error("GET_EVENT_DATA threw: " + ex.Message);
				}
				int num4 = (int)(*ptr);
				int num5 = (int)ptr[1];
				uint num6 = (uint)ptr[2];
				uint num7 = (uint)ptr[3];
				if (!flag || num4 == 0)
				{
					_evReadFails++;
					if (_evReadOk == 0 && _evReadFails == Cfg.EventFailsBeforeDisable)
					{
						Log.Info("Damage events returned " + _evReadFails + " empty records; continuing to listen alongside the health scan.");
					}
					if (now >= _nextEvFailLog)
					{
						_nextEvFailLog = now + 5000;
						Log.Info("GET_EVENT_DATA(EVENT_ENTITY_DAMAGED) gave nothing (ok=" + flag + " victim=" + num4 + "); fails=" + _evReadFails + " ok=" + _evReadOk + ". The nearby health scan covers this.");
					}
					continue;
				}
				_evReadOk++;
				float num8 = *(float*)(ptr + 4);
				Snap value;
				bool flag2 = !_snap.TryGetValue(num4, out value) || !value.Dead;
				try
				{
					if (BlastRule0969.Routes(BlastRule0969.Enabled, BlastRule0969.Molotov, num6, num7) && OnBlast0969(num4, num5, num6, num7, num8, flag2))
					{
						num2++;
						continue;
					}
					DamageKind damageKind = DamageKind.Unknown;
					if (num5 != 0 && num5 != num4 && N.Exists(num5) && N.IsPed(num5) && N.IsAnimal(num5))
					{
						damageKind = DamageKind.Animal;
					}
					else
					{
						bool flag3 = num6 == 2725352035u || (N.IsMeleeWeapon(num6) && !GunBlowRules.IsDualWield(num6, Cfg.Calibers.NameOf(num6)));
						bool flag4 = flag3 || (N.Exists(num4) && N.IsPed(num4) && N.DamagedByMelee(num4));
						bool flag5 = HasShotEvidence(num5);
						bool flag6 = false;
						try
						{
							if (num5 != 0 && num5 != num4 && N.Exists(num5) && N.IsPed(num5))
							{
								flag6 = Dist(N.Coords(num5), N.Coords(num4)) <= Cfg.GunBlowRange && (PedInMelee(num5) || N.InMelee(num5) || flag4 || !flag5);
							}
						}
						catch
						{
						}
						if ((flag4 || (flag6 && !flag5 && (flag3 || !N.IsShooting(num5)))) && !flag5)
						{
							damageKind = DamageKind.Melee;
						}
						else if (N.IsFirearmOrBow(num6) && (flag5 || (num7 != 0 && !flag4 && !flag6)))
						{
							damageKind = DamageKind.Gun;
						}
						else if (flag4 || flag3 || (flag6 && !flag5))
						{
							damageKind = DamageKind.Melee;
						}
						else if (N.IsFirearmOrBow(num6) && flag5)
						{
							damageKind = DamageKind.Gun;
						}
					}
					if (damageKind == DamageKind.Melee && (!_lastHitFrame.TryGetValue(num4, out var value2) || value2 != _frame) && IsConfirmedPlayerFist(num4, num5, num6) && flag2 && value.Hp > 0 && num8 > 0f)
					{
						num8 = Math.Min(num8, CapPlayerFistDamage(num4, value.Hp, N.Health(num4), now, (int)Math.Ceiling(num8)));
					}
					if (damageKind != 0 && OnDamage(num4, num5, num6, num8, fromPoll: false, flag2, damageKind))
					{
						num2++;
					}
				}
				catch (Exception ex2)
				{
					OnError("hit", ex2);
				}
			}
			else
			{
				if (num3 != _evLoot || !Cfg.LootRestock)
				{
					continue;
				}
				for (int k = 0; k < 12; k++)
				{
					ptr[k] = 0uL;
				}
				if (N.EventData(0, i, ptr, 3))
				{
					try
					{
						OnLoot((int)(*ptr), (int)ptr[1], ptr[2] != 0);
					}
					catch (Exception ex3)
					{
						OnError("loot", ex3);
					}
				}
			}
		}
	}

	private bool OnDamage(int victim, int damager, uint weapon, float dmg, bool fromPoll, bool freshKill = false, DamageKind kind = DamageKind.Unknown)
	{
		if (victim == 0 || !N.Exists(victim) || !N.IsPed(victim))
		{
			return false;
		}
		bool flag = victim == _player;
		if (flag ? (!Cfg.AffectPlayer) : (!Cfg.AffectNpcs))
		{
			return false;
		}
		if (!flag && DeathRule.IsPinWipe(N.IsDead(victim), weapon, damager, IsPhantomPinWipe(victim, dmg, kind), dmg, 0f, MsSinceWeaponHit(victim, Now)))
		{
			RePinTracked(victim, "OnDamage dmg=" + dmg.ToString("0.0") + " kind=" + kind.ToString() + " (hogtied/carried/KO wipe, not a wound)");
			return false;
		}
		if (flag && PlayerHitGuard(damager, kind, fromPoll))
		{
			return false;
		}
		if (!flag && !Cfg.IncludeAnimals && !N.IsHuman(victim))
		{
			return false;
		}
		if (dmg >= 1f && ResolveHorseHit(victim, damager, weapon, kind, dmg, out var horse))
		{
			if (kind != DamageKind.Animal)
			{
				Log.Info((flag ? "PLAYER" : ("ped " + victim)) + " hit by horse " + horse + " (was " + kind.ToString() + ", weapon 0x" + weapon.ToString("X8") + ", dmg " + dmg.ToString("0.0") + ") -> blunt");
			}
			kind = DamageKind.Animal;
			_horseHitAt[victim] = Now;
			if (damager == 0)
			{
				damager = horse;
			}
		}
		if (!fromPoll && ((weapon == 0 && kind != DamageKind.Melee && kind != DamageKind.Animal) || (_skipWeapons.Contains(weapon) && kind != DamageKind.Melee && kind != DamageKind.Animal)))
		{
			return false;
		}
		if (fromPoll && weapon != 0 && weapon != 2725352035u && _skipWeapons.Contains(weapon) && kind != DamageKind.Animal)
		{
			return false;
		}
		if (_lastHitFrame.TryGetValue(victim, out var value) && value == _frame)
		{
			return false;
		}
		Patients.TryGetValue(victim, out var value2);
		if (N.IsDead(victim) && value2 == null && !freshKill)
		{
			return false;
		}
		if (!flag && !freshKill && PhantomDownHit099114(victim, damager, weapon, dmg, fromPoll, kind, value2))
		{
			return false;
		}
		_lastKind[victim] = kind;
		if (kind != DamageKind.Fall && kind != DamageKind.Fire && IsDuplicateHit(victim, weapon, dmg))
		{
			try
			{
				DupeLethalKill(value2, victim, dmg);
			}
			catch (Exception ex)
			{
				Log.Error("dedupe lethal: " + ex.Message);
			}
			return false;
		}
		_lastHitFrame[victim] = _frame;
		if (_lastHitFrame.Count > 128)
		{
			_lastHitFrame.Clear();
		}
		_lastEventHitMs[victim] = Now;
		if (_lastEventHitMs.Count > 128)
		{
			_lastEventHitMs.Clear();
		}
		try
		{
			PinOnHit0958(victim, damager, kind, weapon, dmg);
		}
		catch (Exception ex2)
		{
			Log.Dbg("pin on hit: " + ex2.Message);
		}
		if (fromPoll)
		{
			bool verifiedUnarmed = weapon == 2725352035u;
			kind = DamageClass.ResolvePollKind(kind, verifiedUnarmed, weapon != 0, damager == _player, Now - _lastShotMs);
			int num = N.LastDamageBone(victim);
			BodyPart value3;
			bool flag2 = flag && BoneTable.Map.TryGetValue(num, out value3) && ((Names.IsArm(value3) && dmg >= 6f) || (Names.IsLeg(value3) && dmg >= 18f));
			if (kind == DamageKind.Fall && ((dmg < 30f && !flag2) || (N.IsDead(victim) && weapon == 0 && damager == 0)))
			{
				return false;
			}
			if (PollBulletWanted09979(fromPoll, flag, kind, damager, weapon, victim, num, dmg))
			{
				kind = DamageKind.Gun;
			}
		}
		HitInput hitInput = new HitInput();
		int[] snapshot = Bones.Snapshot;
		foreach (int num2 in snapshot)
		{
			hitInput.Bones[num2] = V(N.BoneCoords(victim, num2));
		}
		hitInput.DamageBone = N.LastDamageBone(victim);
		SetHitRange(hitInput, victim, damager);
		if (kind == DamageKind.Melee)
		{
			hitInput.Melee = true;
		}
		else
		{
			hitInput.Melee = ((weapon != 0) ? N.IsMeleeWeapon(weapon) : (fromPoll && kind == DamageKind.Unknown && N.DamagedByMelee(victim)));
		}
		if (kind == DamageKind.Fall || kind == DamageKind.Fire || kind == DamageKind.Animal)
		{
			return ApplyBluntWound(victim, damager, dmg, fromPoll, kind, hitInput);
		}
		if (damager != 0 && damager != victim && N.Exists(damager) && N.IsPed(damager))
		{
			if (!hitInput.Melee && N.LastImpact(damager, out var v))
			{
				hitInput.Impact = V(v);
			}
			if (!hitInput.Melee && hitInput.Impact.IsZero && PlayerAimEntry(hitInput, damager))
			{
				Log.Dbg("aim ray entry for ped " + victim);
			}
			hitInput.Shooter = V(N.BoneCoords(damager, 22798));
			if (hitInput.Shooter.IsZero)
			{
				Vector3 vector = N.Coords(damager);
				hitInput.Shooter = new Vec3(vector.X, vector.Y, vector.Z + 1.4f);
			}
		}
		uint num3 = weapon;
		if (num3 == 0 && damager != 0 && damager != victim && N.Exists(damager) && N.IsPed(damager))
		{
			try
			{
				num3 = N.HeldWeapon(damager);
			}
			catch
			{
				num3 = 0u;
			}
		}
		if (Cfg.KillMoveMinDamage > 0f && dmg >= Cfg.KillMoveMinDamage && (hitInput.Melee || kind == DamageKind.Melee))
		{
			bool taskKnockedOut = false;
			try
			{
				taskKnockedOut = N.TaskRunning(victim, 17943510727269112360uL) || N.TaskRunning(victim, 4804324860836235237uL);
			}
			catch
			{
			}
			bool hasRealFatalWound = value2 != null && HasRealTrauma(value2);
			if (value2 != null && KoVerdict.IsVanillaKoNotDead(taskKnockedOut, hasRealFatalWound))
			{
				Log.Info("kill move: ped " + victim + " took " + dmg.ToString("0") + " in one melee hit but TASK_KNOCKED_OUT is running with no fatal wound - vanilla fist KO, not a kill move");
			}
			else
			{
				_killMoveAt[victim] = Now;
				Log.Info("kill move: ped " + victim + " took " + dmg.ToString("0") + " in one melee hit (knife kill / takedown) - the game's kill stands");
			}
		}
		if (Cfg.KnifeFromHeld && hitInput.Melee && (num3 == 0 || num3 == 2725352035u) && damager != 0 && damager != victim && N.Exists(damager) && N.IsPed(damager))
		{
			uint num4 = 0u;
			try
			{
				num4 = N.HeldWeapon(damager);
			}
			catch
			{
				num4 = 0u;
			}
			if (num4 != 0 && num4 != 2725352035u && Cfg.Calibers.ForWeapon(num4).Class == Caliber.Knife)
			{
				Log.Info((flag ? "PLAYER" : ("ped " + victim)) + " melee hit reported as " + ((num3 == 0) ? "no weapon" : "unarmed") + ", attacker holds " + Cfg.Calibers.NameOf(num4) + " -> knife wound (not a punch)");
				num3 = num4;
			}
		}
		if (GrabCutRule09971.Enabled && hitInput.Melee)
		{
			try
			{
				num3 = GrabCutGate09971(victim, damager, weapon, num3, dmg, flag);
			}
			catch (Exception ex3)
			{
				Log.Dbg("grabcut gate: " + ex3.Message);
			}
		}
		if (num3 == 0 && (kind == DamageKind.Gun || (fromPoll && !hitInput.Melee)))
		{
			num3 = CaliberTable.Joaat("WEAPON_REVOLVER_SCHOFIELD");
		}
		CaliberProfile caliberProfile = Cfg.Calibers.ForWeapon(num3);
		if (IsGunWeapon(num3) || N.IsFirearmOrBow(num3))
		{
			string text = Cfg.Calibers.NameOf(num3);
			bool flag3 = GunBlowRules.IsDualWield(num3, text);
			if (flag3)
			{
				hitInput.Melee = false;
			}
			bool inMeleeOrGrapple = false;
			try
			{
				inMeleeOrGrapple = PedInMelee(damager) || (damager != 0 && N.Exists(damager) && N.IsPed(damager) && (N.InMelee(damager) || N.Grappler(victim) == damager));
			}
			catch
			{
			}
			bool flag4 = GunBlowRules.RealMeleeEvidence(inMeleeOrGrapple, hitInput.RangeM, Cfg.GunBlowRange);
			bool flag5 = HasShotEvidence(damager, fromPoll && !flag4);
			bool flag6 = false;
			try
			{
				flag6 = (value2 != null && value2.State == PatientState.Dead && value2.KilledByUs) || (flag && _playerKilledByWoundsAt != 0 && Now - _playerKilledByWoundsAt < 2000);
			}
			catch
			{
			}
			bool flag7 = GunBlowRules.IsSelfCaused(damager, victim, flag6) || GunBlowRules.IsOwnHeldPhantom(flag, damager, flag5, flag4);
			GunBlowRules.Kind blow = GunBlowRules.Classify(Cfg.NoFalseWhip, flag7, flag6, isFirearm: true, flag3, flag5, flag4, hitInput.DamageBone != 0);
			switch (GunBlowAdjust09973(blow, flag3, flag5, flag4, hitInput.Melee, hitInput.RangeM, victim, flag, text, dmg))
			{
			case GunBlowRules.Kind.Ignore:
				Log.Info((flag ? "PLAYER" : ("ped " + victim)) + " gun-hash ignored (NoFalseWhip) weapon " + text + " 0x" + num3.ToString("X8") + " self=" + (flag7 ? "1" : "0") + " alreadyDead=" + (flag6 ? "1" : "0") + " dual=" + (flag3 ? "1" : "0") + " shot=" + (flag5 ? "1" : "0") + " melee=" + (flag4 ? "1" : "0") + " bone=" + hitInput.DamageBone + " dmg=" + dmg.ToString("0.0") + (fromPoll ? " poll" : ""));
				return false;
			case GunBlowRules.Kind.PistolWhip:
				hitInput.Melee = true;
				hitInput.GunBlowWeapon = num3;
				NoteWhipKill09976(victim, dmg, text);
				Log.Info((flag ? "PLAYER" : ("ped " + victim)) + " gun-hash blow, no bullet fired (weapon " + text + " 0x" + num3.ToString("X8") + ", game dmg " + dmg.ToString("0.0") + ", bone=" + hitInput.DamageBone + (fromPoll ? ", poll" : "") + ") -> blunt (pistol-whip/butt)");
				return ApplyBluntWound(victim, damager, dmg, fromPoll, DamageKind.Melee, hitInput);
			}
			hitInput.Melee = false;
			kind = DamageKind.Gun;
			NoteBulletHit09976(victim);
			if (TryApplyExecution(victim, damager, weapon, num3, dmg, kind, hitInput, fromPoll, flag))
			{
				return true;
			}
		}
		else
		{
			if (!hitInput.Melee && !Cfg.Calibers.IsPenetratingWeapon(num3))
			{
				hitInput.Melee = true;
				Log.Info((flag ? "PLAYER" : ("ped " + victim)) + " non-ballistic weapon " + Cfg.Calibers.NameOf(num3) + " 0x" + num3.ToString("X8") + " cal=" + ((caliberProfile != null) ? caliberProfile.Name : "Unknown") + " dmg=" + dmg.ToString("0.0") + " -> blunt/bruise");
			}
			if (hitInput.Melee && caliberProfile.Class != Caliber.Knife)
			{
				return ApplyBluntWound(victim, damager, dmg, fromPoll, DamageKind.Melee, hitInput);
			}
		}
		if (caliberProfile != null && caliberProfile.Class == Caliber.Unknown && !Cfg.Calibers.IsFirearmOrBow(num3))
		{
			hitInput.Melee = true;
			Log.Info((flag ? "PLAYER" : ("ped " + victim)) + " refused ballistic Unknown for " + Cfg.Calibers.NameOf(num3) + " 0x" + num3.ToString("X8") + " -> blunt");
			return ApplyBluntWound(victim, damager, dmg, fromPoll, DamageKind.Melee, hitInput);
		}
		hitInput.Profile = caliberProfile;
		if (kind == DamageKind.Gun || (!hitInput.Melee && IsGunWeapon(num3)))
		{
			RememberGunHit(victim, hitInput.DamageBone);
		}
		if (Cfg.FleshDropInvalidAttacker && (hitInput.Melee || (caliberProfile != null && caliberProfile.Class == Caliber.Knife)) && ShouldDropPhantomMelee(victim, damager, dmg, hitInput, num3, out var why))
		{
			Log.Info("BUG-023 drop: " + (flag ? "player" : ("ped " + victim)) + " weapon=" + Cfg.Calibers.NameOf(num3) + " dmg=" + dmg.ToString("0.0", Inv) + " bone=" + hitInput.DamageBone + " from " + ((damager == 0) ? "none" : ("ped " + damager)) + " why=" + why);
			if (flag)
			{
				try
				{
					PlayerMeleeRestore09981(dmg);
				}
				catch (Exception ex4)
				{
					Log.Error("playermelee restore: " + ex4.Message);
				}
			}
			return false;
		}
		if (flag && PlayerMelee09981.MaxHitFraction > 0f && damager != 0 && damager != _player && (hitInput.Melee || (caliberProfile != null && caliberProfile.Class == Caliber.Knife)) && N.Exists(damager) && N.IsPed(damager))
		{
			try
			{
				dmg = PlayerMeleeCap09981(dmg);
			}
			catch (Exception ex5)
			{
				Log.Error("playermelee cap: " + ex5.Message);
			}
		}
		List<HitResult> list = Anatomy.ClassifyShot(hitInput, Cfg.Anatomy);
		list = VestAdjustShot(victim, hitInput, list, ref dmg);
		_hsByPlayer099110 = !flag && damager != 0 && damager == _player;
		try
		{
			HeadSplit0956(hitInput, list, flag, victim);
		}
		catch (Exception ex6)
		{
			Log.Error("headsplit: " + ex6.Message);
		}
		HitResult hitResult = list[0];
		LogBoneTrusted(victim, flag, hitResult, hitInput.DamageBone);
		if (Cfg.SpineMode == "off")
		{
			foreach (HitResult item in list)
			{
				item.Wounds.Remove(WoundType.Spine);
			}
		}
		if (TorsoShotLog.On)
		{
			try
			{
				NoteTorsoShot0938(flag, victim, list, hitInput);
			}
			catch
			{
			}
		}
		Patient patient = value2 ?? Track(victim, flag);
		if (patient == null)
		{
			return false;
		}
		if (!flag)
		{
			QueueHoleDecals(victim, list, caliberProfile);
		}
		if (!string.IsNullOrEmpty(list[0].PathRec))
		{
			patient.LastPathRec = list[0].PathRec;
			patient.LastPathMs = SafeNow();
		}
		int num5 = (patient.LastHitMs = Now);
		if (damager != 0 && damager != victim)
		{
			patient.Killer = damager;
		}
		List<string> list2 = new List<string>();
		List<WoundType> list3 = new List<WoundType>();
		List<Wound> list4 = new List<Wound>();
		List<KeyValuePair<Wound, HitResult>> list5 = new List<KeyValuePair<Wound, HitResult>>();
		foreach (HitResult item2 in list)
		{
			foreach (WoundType wound2 in item2.Wounds)
			{
				BodyPart bodyPart = item2.Part;
				if (wound2 == WoundType.FemoralArtery && bodyPart == BodyPart.Torso)
				{
					bodyPart = ((item2.Lat >= 0f) ? BodyPart.RThigh : BodyPart.LThigh);
				}
				bool flag8 = patient.Wounds.Any((Wound w) => w.Type == wound2 && w.Part == bodyPart);
				bool merged = false;
				Wound wound3;
				if (wound2 == WoundType.Flesh && Cfg.FleshMergeSamePart && flag8)
				{
					wound3 = patient.Wounds.First((Wound w) => w.Type == wound2 && w.Part == bodyPart);
					merged = true;
				}
				else
				{
					wound3 = patient.AddWound(wound2, bodyPart, num5);
				}
				list5.Add(new KeyValuePair<Wound, HitResult>(wound3, item2));
				if (!flag8)
				{
					list4.Add(wound3);
				}
				wound3.ApplyCaliber(caliberProfile);
				if (wound2 == WoundType.Flesh)
				{
					ApplyFleshHit(patient, wound3, caliberProfile, dmg, item2, merged, hitInput.Melee);
					NoteFleshHitAccepted(victim, damager);
				}
				RememberWoundAnchor(victim, wound3, bodyPart, hitInput.Impact);
				BloodRememberHit(wound3, item2);
				if (!string.IsNullOrEmpty(item2.TrackText))
				{
					wound3.TrackText = item2.TrackText;
				}
				list3.Add(wound2);
				list2.Add(wound2.ToString() + (Names.IsLimb(bodyPart) ? ("(" + Names.Part(bodyPart) + ")") : ""));
			}
		}
		if (!string.IsNullOrEmpty(hitResult.TrackText))
		{
			patient.LastTrack = hitResult.TrackText;
		}
		else
		{
			HitResult hitResult2 = list.FirstOrDefault((HitResult x) => !string.IsNullOrEmpty(x.TrackText));
			if (hitResult2 != null)
			{
				patient.LastTrack = hitResult2.TrackText;
			}
		}
		string m = (flag ? "PLAYER" : ("ped " + victim)) + " hit: " + string.Join(" + ", list.Select((HitResult x) => x.ToString())) + " bone=" + hitInput.DamageBone + " weapon=" + Cfg.Calibers.NameOf(weapon) + " 0x" + weapon.ToString("X8") + ((num3 != weapon) ? (" held=" + Cfg.Calibers.NameOf(num3) + " 0x" + num3.ToString("X8")) : "") + " caliber=" + ((caliberProfile != null) ? caliberProfile.ToString() : "melee") + " dmg=" + dmg.ToString("0.0") + (fromPoll ? " (poll)" : "");
		if (Cfg.DebugHits)
		{
			Log.Info(m);
		}
		else
		{
			Log.Dbg(m);
		}
		if (flag)
		{
			_hudUntil = num5 + (int)(Cfg.WoundNotifySeconds * 1000f);
		}
		if (flag)
		{
			Hint("Hit: " + string.Join(", ", list3.Distinct().Select(Names.Wound)) + ((hitResult.Part != BodyPart.Torso && hitResult.Part != 0) ? (" (" + Names.Part(hitResult.Part) + ")") : ""));
		}
		else if (Cfg.ShowNpcHitPopups)
		{
			Hint("NPC hit: " + string.Join(", ", list3.Distinct().Select(Names.Wound)) + " [" + hitResult.Method + ((caliberProfile != null) ? (", " + caliberProfile.Name + ((list.Count > 1) ? (" x" + list.Count) : "")) : "") + "]");
		}
		RecordHit(victim, num3, blunt: false, patient, caliberProfile, list4, string.Join(",", list2));
		Raise("wounded", patient, string.Join(",", list2), damager);
		if (flag)
		{
			HitResult hitResult3 = list.FirstOrDefault((HitResult x) => x != null && x.Wounds != null && x.Wounds.Contains(WoundType.Head) && ((!string.IsNullOrEmpty(x.TrackText) && x.TrackText.IndexOf("brain", StringComparison.OrdinalIgnoreCase) >= 0) || string.IsNullOrEmpty(x.TrackText)));
			// 0.9.9.84 E-17 (Mike 22:56): one knife hit to the head (56 hp of 340) was booked as "gunshot through the brain" and killed him outright.
			// Only a gun (or other projectile) can destroy the brain in one hit; a melee head hit is a normal wound.
			if (hitResult3 != null && Cfg.BrainKillNeedsGun && (caliberProfile == null || hitInput.Melee || kind == DamageKind.Melee || (caliberProfile.Name ?? "").IndexOf("Knife", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				Log.Info("PLAYER head hit by melee/knife (" + Cfg.Calibers.NameOf(weapon) + ", " + dmg.ToString("0") + " dmg) - not a brain gunshot, normal head wound (0.9.9.84)");
				hitResult3 = null;
			}
			if (hitResult3 != null)
			{
				patient.ImmediateCritical = "brain destroyed (gunshot through the brain)";
				patient.PlayerBrainGunshotKill = true;
				Log.Info("PLAYER brain gunshot - vanilla death, no Downed. track=" + hitResult3.TrackText);
			}
		}
		if (OrgOn && !flag)
		{
			try
			{
				OrgOnShot(patient, list, hitInput, caliberProfile, num3, list5, "hit", damager);
			}
			catch (Exception ex7)
			{
				Log.Error("organic shot: " + ex7);
			}
		}
		return true;
	}

	// 0.9.9.104: Outfit tells Wounds one of your men searched this body for you - same medical loot roll as your own looting.
	private void CrewLootedBody099104(int ped)
	{
		try
		{
			if (Cfg.CrewLootMeds && ped != 0)
			{
				Log.Info("[MEDLOOT] crew searched body " + ped + " for you - rolling medical loot (0.9.9.104)");
				OnLoot(_player, ped, ok: true);
			}
		}
		catch (Exception ex)
		{
			Log.Error("[MEDLOOT] crew: " + ex.Message);
		}
	}

	private void OnLoot(int looter, int looted, bool ok)
	{
		if (!ok || looter != _player || looted == 0 || !N.Exists(looted) || !N.IsPed(looted) || !N.IsHuman(looted) || _lootedRecently.Contains(looted))
		{
			return;
		}
		_lootedRecently.Add(looted);
		if (_lootedRecently.Count > 64)
		{
			_lootedRecently.Clear();
		}
		_lootCount++;
		Log.Dbg("Medical loot count: " + _lootCount + " (ped " + looted + ")");
		List<string> got = new List<string>();
		Action<TreatKind, int, string> obj = delegate(TreatKind k, int every, string name)
		{
			if (every > 0 && _lootCount % every == 0 && Sup.Own(k) < Cfg.MaxCarry)
			{
				Sup.Count[k] = Sup.Own(k) + 1;
				got.Add(name);
			}
		};
		if (Cfg.LootRoll0989)
		{
			LootRoll0989(looted, got);
		}
		else
		{
		obj(TreatKind.Bandage, Cfg.BandagePerLoots, "bandage");
		obj(TreatKind.Tourniquet, Cfg.TourniquetPerLoots, "tourniquet");
		obj(TreatKind.Disinfect, Cfg.DisinfectPerLoots, "disinfectant");
		obj(TreatKind.Splint, Cfg.SplintPerLoots, "splint");
		obj(TreatKind.ChestSeal, Cfg.ChestSealPerLoots, "chest seal");
		}
		if (got.Count > 0)
		{
			Hint((Cfg.LootRoll0989 ? "Medical supplies on him: " : "Found: ") + string.Join(", ", got));
			Log.Info("[MEDLOOT] ped " + looted + " -> " + string.Join(", ", got) + " (now " + Sup.OwnSummary() + ")");
			SaveSupplies();
		}
		else if (Cfg.PersistSupplies)
		{
			SaveSupplies();
		}
	}

	private Patient Track(int ped, bool isPlayer)
	{
		if (Patients.Count >= Cfg.MaxPatients && !isPlayer)
		{
			Vector3 pp = N.Coords(_player);
			Patient patient = (from x in Patients.Values
				where !x.IsPlayer && !IsBusy(x)
				orderby (x.State == PatientState.Dead && x.DeadSec > R.CprWindowSeconds) ? 1 : 0 descending, (!N.Exists(x.Ped)) ? 99999f : Dist(N.Coords(x.Ped), pp) descending
				select x).FirstOrDefault();
			if (patient == null)
			{
				return null;
			}
			Remove(patient, "evicted");
		}
		Patient patient2 = new Patient
		{
			Ped = ped,
			IsPlayer = isPlayer,
			BleedMult = (isPlayer ? Cfg.PlayerBleedMult : Cfg.NpcBleedMult),
			LastHealth = N.Health(ped)
		};
		Patients[ped] = patient2;
		if (!isPlayer)
		{
			DeadVerdictOnTrack(patient2);
		}
		return patient2;
	}

	private bool IsBusy(Patient p)
	{
		if (_action == null || _action.P != p)
		{
			return _hogties.Any((HogtieJob h) => h.Ped == p.Ped);
		}
		return true;
	}

	internal void Remove(Patient p, string why)
	{
		try
		{
			Release(p);
		}
		catch (Exception ex)
		{
			Log.Error("release " + p.Ped + ": " + ex.Message);
		}
		if (p.Wounds != null && p.Wounds.Count > 0 && !p.IsPlayer)
		{
			KeepCorpse(p);
		}
		try
		{
			if (!p.IsPlayer && N.Exists(p.Ped) && N.IsDead(p.Ped))
			{
				BodyHoldAdd099118(p.Ped);
			}
		}
		catch
		{
		}
		Patients.Remove(p.Ped);
		if (!p.IsPlayer)
		{
			BlowCountsForget(p.Ped);
			_blowSeen.Remove(p.Ped);
			_vanillaKoLogAt.Remove(p.Ped);
		}
		Log.Dbg("untracked ped " + p.Ped + " (" + why + ")");
	}

	private void Release(Patient p)
	{
		try
		{
			OrgRelease(p);
		}
		catch
		{
		}
		bool flag = N.Exists(p.Ped);
		if (flag && p.AccuracyOrig >= 0)
		{
			N.SetAccuracy(p.Ped, p.AccuracyOrig);
			p.AccuracyOrig = -1;
		}
		if (flag && p.PausedWrithe && !N.IsDead(p.Ped))
		{
			N.PauseWritheBleedout(p.Ped, on: false);
		}
		p.PausedWrithe = false;
		if (p.PinnedByUs)
		{
			if (flag)
			{
				N.NoLongerNeeded(p.Ped);
			}
			p.PinnedByUs = false;
		}
		if (p.IsPlayer)
		{
			StopPlayerFx();
		}
	}

	private void Logic(int now, int dt)
	{
		if (_player == 0 || !N.Exists(_player))
		{
			return;
		}
		if (now >= _nextClockRead)
		{
			_nextClockRead = now + 5000;
			int num = N.MsPerGameMinute();
			if (num > 0)
			{
				_msPerGameMin = num;
			}
		}
		float dtSec = (float)dt / 1000f;
		float num2 = (float)dt / _msPerGameMin;
		try
		{
			ApplyClockSkip(now, num2);
		}
		catch (Exception ex)
		{
			Log.Error("BUG-022 clock skip: " + ex.Message);
		}
		try
		{
			Patients.TryGetValue(_player, out var value);
			DownedModPresent(now);
			RegenGate(now, value);
		}
		catch (Exception ex2)
		{
			Log.Error("regen gate: " + ex2.Message);
		}
		if (now > 8000)
		{
			LogSatchelOnce();
		}
		XrayTick(now);
		try
		{
			KillMoveLfdTick(now);
		}
		catch (Exception ex3)
		{
			Log.Error("kill move lfd: " + ex3.Message);
		}
		try
		{
			MindsTick(now);
			if (!Cfg.PollFallback)
			{
				OrgPinTick(now);
			}
		}
		catch (Exception ex4)
		{
			Log.Error("organic tick: " + ex4.Message);
		}
		LfdTick(now);
		try
		{
			CorpseSweep(now);
		}
		catch (Exception ex5)
		{
			Log.Dbg("corpse sweep: " + ex5.Message);
		}
		try
		{
			DoctorTick(now);
		}
		catch (Exception ex6)
		{
			Log.Dbg("doctor tick: " + ex6.Message);
		}
		try
		{
			V987PlayerLifeTick();
		}
		catch (Exception ex7)
		{
			Log.Error("player life 0.9.8.7: " + ex7.Message);
		}
		try
		{
			RespawnMissed099105();
		}
		catch (Exception exR)
		{
			Log.Error("respawn check 0.9.9.105: " + exR.Message);
		}
		if (N.IsDead(_player))
		{
			if (!_playerWasDead)
			{
				_playerWasDead = true;
				if (Patients.TryGetValue(_player, out var value2) && value2.State == PatientState.Alive)
				{
					value2.MarkDead("external", byUs: false);
					Raise("died", value2, "external", value2.Killer);
				}
				CancelAction("you died");
				CloseMenu();
				StopPlayerFx();
			}
			return;
		}
		if (_playerWasDead)
		{
			_playerWasDead = false;
			if (Patients.TryGetValue(_player, out var value3))
			{
				Remove(value3, "player respawned");
			}
			_respawnAt0966 = ((Now == 0) ? 1 : Now);
			Log.Info("Player respawned: wounds cleared.");
		}
		Vector3 ppos = N.Coords(_player);
		_moveCaps.Clear();
		_nearPatient = null;
		float nearD = Cfg.TreatRange;
		Patient[] array = Patients.Values.ToArray();
		foreach (Patient patient in array)
		{
			try
			{
				UpdatePatient(patient, now, dtSec, num2, ppos, ref nearD);
			}
			catch (Exception ex8)
			{
				Log.Error("patient " + patient.Ped + ": " + ex8);
				_errors++;
				if (_errors >= Cfg.MaxErrorsBeforeKill)
				{
					KillSwitch("errors");
					return;
				}
			}
		}
		try
		{
			CareTick(now, dtSec);
		}
		catch (Exception ex9)
		{
			Log.Error("care tick: " + ex9.Message);
		}
		UpdatePlayerFx(now);
	}

	private void UpdatePatient(Patient p, int now, float dtSec, float dtGameMin, Vector3 ppos, ref float nearD)
	{
		if (!N.Exists(p.Ped))
		{
			Remove(p, "despawned");
			return;
		}
		float num = Dist(N.Coords(p.Ped), ppos);
		if (!p.IsPlayer && num > Cfg.CleanupDistance)
		{
			Remove(p, "far");
			return;
		}
		bool flag = N.IsDead(p.Ped);
		if (p.ReviveVerifyAt != 0 && now >= p.ReviveVerifyAt)
		{
			p.ReviveVerifyAt = 0;
			if (flag)
			{
				Log.Info("ped " + p.Ped + ": revive didn't take (game still has him dead).");
				Hint("He's gone. The revive didn't take.");
				p.MarkDead("revive failed", byUs: false);
				p.DeadSec = R.CprWindowSeconds + 1f;
			}
		}
		if ((p.State == PatientState.Alive && flag && p.IsPlayer && TryBlockPlayerMeleeDeath(p)) || (p.State == PatientState.Alive && flag && TryBlockExternalDeath(p)))
		{
			return;
		}
		if (p.State == PatientState.Alive && flag && VanillaFistKoNotDead(p.Ped, p))
		{
			Log.Info((p.IsPlayer ? "PLAYER" : ("ped " + p.Ped)) + " game reports dead but TASK_KNOCKED_OUT is running with no fatal wound - vanilla fist KO, not marked dead");
			UnstampVanillaKoIfNeeded(p);
		}
		else if (p.State == PatientState.Alive && flag)
		{
			p.MarkDead("external", byUs: false);
			Log.Info((p.IsPlayer ? "PLAYER" : ("ped " + p.Ped)) + " died (external: PDOR/other). CPR window " + R.CprWindowSeconds + "s.");
			Raise("died", p, "external", p.Killer);
			if (!p.IsPlayer)
			{
				CorpseVanilla(p.Ped, release: false);
			}
			if (!p.IsPlayer && DeathFinish.CorpsePinAllowed() && Cfg.PinCorpsesForCpr && !Cfg.CprPinOnlyWhileCpr && CprPinOk(p) && num <= Cfg.CprPinRadius && !N.IsMissionEntity(p.Ped))
			{
				N.SetMission(p.Ped);
				p.PinnedByUs = true;
			}
		}
		if (p.State == PatientState.Dead)
		{
			bool flag2 = _action != null && _action.P == p && _action.Current != null && _action.Current.Kind == TreatKind.Cpr;
			if (!flag2)
			{
				p.FieldStabilizeStopsWorsening = Cfg.FieldStabilizeStopsWorsening;
				p.Advance(dtSec, dtGameMin, RulesFor(p));
			}
			if (!flag && !p.IsPlayer && !flag2 && CanKill(p) && !_lfdRaw.ContainsKey(p.Ped))
			{
				int num2 = 0;
				try
				{
					num2 = N.Health(p.Ped);
				}
				catch
				{
				}
				Log.Info("ped " + p.Ped + " still alive after lethal wound (PDOR/writhe?), forcing death again. hp=" + num2 + " writhe=" + N.IsInWrithe(p.Ped) + " downed=" + IsDowned(p.Ped) + " cause=" + p.Cause);
				try
				{
					N.SetHealth(p.Ped, 0, (p.Killer != 0 && N.Exists(p.Killer)) ? p.Killer : 0);
				}
				catch (Exception ex)
				{
					Log.Error("re-kill: " + ex.Message);
				}
			}
			if (!p.IsPlayer && p.DeadSec > R.CprWindowSeconds + 5f && !IsBusy(p) && (!_menuOpen || _menuTarget != p || now >= _listTimeoutAt) && num > Cfg.TreatRange)
			{
				Remove(p, "corpse");
			}
			else if (!p.IsPlayer && !IsBusy(p) && num < nearD && p.DeadSec <= R.CprWindowSeconds)
			{
				nearD = num;
				_nearPatient = p;
			}
		}
		else
		{
			if (p.IsPlayer && V987FreezePlayer(p))
			{
				return;
			}
			p.FieldStabilizeStopsWorsening = Cfg.FieldStabilizeStopsWorsening;
			p.BloodRegenMult = BloodRegenMultFor(p, now, rest: false, out var why);
			float blood = p.Blood;
			string text = p.Advance(dtSec, dtGameMin, RulesFor(p));
			try
			{
				LogAwakeRegen(p, now, dtGameMin, blood, why);
			}
			catch
			{
			}
			if (!p.IsPlayer && !OrgOn)
			{
				DrivePedHealth(p, text);
			}
			else
			{
				DrivePlayerHealth(p, text, dtSec);
			}
			if (text != null)
			{
				Kill(p, text);
			}
			else if (!p.IsPlayer)
			{
				bool flag3 = IsDowned(p.Ped);
				bool flag4 = IsHostage(p.Ped);
				if (!IsBusy(p) && num < nearD && (flag3 || p.Stabilized || p.Wounds.Count > 0))
				{
					nearD = num;
					_nearPatient = p;
				}
				if (OrgOn)
				{
					OrgUpdate(p, now, dtSec, flag3, flag4);
					if (p.State == PatientState.Dead)
					{
						return;
					}
				}
				else
				{
					float num3 = 3f;
					if (Cfg.NpcLegEffects && (p.LegBroken || p.InShock(R)))
					{
						num3 = 1f;
					}
					else if (Cfg.NpcLegEffects && p.LegHurt)
					{
						num3 = 2f;
					}
					if (Cfg.BreathEffects && p.Breathless == 2)
					{
						num3 = Math.Min(num3, 1f);
					}
					if (p.Stabilized)
					{
						num3 = Math.Min(num3, 1f);
					}
					if (num3 < 3f && !flag3 && !flag4)
					{
						_moveCaps.Add(new KeyValuePair<int, float>(p.Ped, num3));
					}
					if (Cfg.ArmEffects && p.ArmUnusable && p.AccuracyOrig < 0)
					{
						p.AccuracyOrig = N.GetAccuracy(p.Ped);
						N.SetAccuracy(p.Ped, Math.Max(5, p.AccuracyOrig / 3));
					}
					else if (p.AccuracyOrig >= 0 && !p.ArmUnusable)
					{
						N.SetAccuracy(p.Ped, p.AccuracyOrig);
						p.AccuracyOrig = -1;
					}
					if (Cfg.SpineMode == "ours" && p.HasSpine && !flag3 && !flag4 && !N.IsHogtied(p.Ped) && now >= p.NextSpineMs)
					{
						p.NextSpineMs = now + 4000;
						N.Ragdoll(p.Ped, 4500, 6000);
					}
				}
				if (N.IsHogtied(p.Ped))
				{
					p.HogtiedSeenMs = now;
					p.RehogTries = 0;
				}
				else if (Cfg.KeepHogtiedThroughCare && !flag4 && p.HogtiedSeenMs > 0 && now - p.HogtiedSeenMs < 2500 && p.RehogTries < 3 && (IsBusy(p) || (p.LastCareMs > 0 && now - p.LastCareMs < 20000)))
				{
					p.RehogTries++;
					Log.Info("ped " + p.Ped + " lost his hogtie during/after treatment: hogtying him again (try " + p.RehogTries + ")");
					try
					{
						N.ClearTasksNow(p.Ped);
						N.KnockOutAndHogtie(p.Ped);
						p.HogtiedSeenMs = now;
					}
					catch (Exception ex2)
					{
						Log.Error("re-hogtie: " + ex2.Message);
					}
				}
				if (p.Stabilized && !flag4)
				{
					UpdateStabilized(p, now, flag3);
				}
				else if (p.Stabilized && flag4)
				{
					p.NextKoMs = -1;
				}
			}
			else
			{
				float num4 = PlayerMoveCap(p);
				if (Cfg.BreathEffects && p.Breathless == 2)
				{
					num4 = Math.Min(num4, 1f);
				}
				else if (Cfg.BreathEffects && p.Breathless == 1)
				{
					num4 = Math.Min(num4, 2f);
				}
				if (Cfg.SpineMode == "ours" && p.HasSpine)
				{
					num4 = 1f;
				}
				if (num4 < 3f)
				{
					_moveCaps.Add(new KeyValuePair<int, float>(p.Ped, num4));
				}
				if (Cfg.BreathEffects && p.Breathless > 0)
				{
					N.ChangeStamina(p.Ped, (0f - ((p.Breathless == 2) ? 6f : 2f)) * dtSec);
				}
				if (p.Infected)
				{
					N.ChangeStamina(p.Ped, -1f * dtSec);
				}
			}
		}
	}

	internal bool IsDowned(int ped)
	{
		if (!N.IsInWrithe(ped) && !N.IsIncapacitated(ped) && !N.IsInjured(ped) && !N.IsHogtied(ped))
		{
			if (N.IsRagdoll(ped))
			{
				return N.Health(ped) < N.MaxHealth(ped);
			}
			return false;
		}
		return true;
	}

	private void UpdateStabilized(Patient p, int now, bool downed)
	{
		if (!(Cfg.StabilizedBehavior == "down"))
		{
			return;
		}
		if (now - p.StabilizedAtMs < Cfg.StabilizedDownSeconds * 1000)
		{
			if (p.NextKoMs != -1 && now >= p.NextKoMs && !N.IsHogtied(p.Ped))
			{
				p.NextKoMs = now + 15000;
				if (!N.IsRagdoll(p.Ped) && !InBluntKo(p.Ped) && N.CarriableState(p.Ped) < 3)
				{
					N.KnockedOut(p.Ped, permanently: false);
				}
			}
		}
		else if (p.NextKoMs != -1)
		{
			p.NextKoMs = -1;
			if (!N.IsHogtied(p.Ped))
			{
				N.ClearTasks(p.Ped);
				N.Wander(p.Ped);
			}
			if (p.PausedWrithe && !N.IsHogtied(p.Ped))
			{
				N.PauseWritheBleedout(p.Ped, on: false);
				p.PausedWrithe = false;
			}
		}
	}

	private bool ApplyBluntWound(int victim, int damager, float dmg, bool fromPoll, DamageKind kind, HitInput hit)
	{
		bool flag = victim == _player;
		if (flag ? (!Cfg.AffectPlayer) : (!Cfg.AffectNpcs))
		{
			return false;
		}
		Patients.TryGetValue(victim, out var value3);
		N.IsDead(victim);
		Patient patient = value3 ?? Track(victim, flag);
		if (patient == null)
		{
			return false;
		}
		int num = (patient.LastHitMs = Now);
		if (damager != 0 && damager != victim)
		{
			patient.Killer = damager;
		}
		BodyPart value2 = BodyPart.Torso;
		if (hit.DamageBone != 0)
		{
			BoneTable.Map.TryGetValue(hit.DamageBone, out value2);
		}
		if (value2 == BodyPart.None)
		{
			value2 = BodyPart.Torso;
		}
		dmg = VestAdjustBlunt(victim, value2, kind, dmg);
		WoundType t = ((kind == DamageKind.Fire) ? WoundType.Flesh : WoundType.Bruise);
		if (kind == DamageKind.Animal && value2 == BodyPart.Head && dmg >= Cfg.HorseConcussionDamage && _horseHitAt.ContainsKey(victim))
		{
			t = WoundType.Concussion;
		}
		if (kind == DamageKind.Melee && value2 == BodyPart.Head && (dmg >= 12f || (_headBlows.TryGetValue(victim, out var value4) && value4 + 1 >= Cfg.ConcussionHeadBlows)))
		{
			t = WoundType.Concussion;
		}
		if (kind == DamageKind.Fall && Names.IsLimb(value2) && dmg >= 30f && (!OrgOn || victim == _player) && !FallHandledRecently(victim))
		{
			t = WoundType.Fracture;
		}
		if ((value2 == BodyPart.Head || value2 == BodyPart.Neck) && ((kind == DamageKind.Melee && dmg >= Cfg.MeleeHeadImpactMinDamage) || kind == DamageKind.Animal || (kind == DamageKind.Fall && dmg >= Cfg.FallHeadConcussMinDamage)))
		{
			NoteHeadImpact(victim, kind.ToString() + " dmg " + dmg.ToString("0.0"));
		}
		if (kind == DamageKind.Fall && value2 == BodyPart.Head && !N.IsDead(victim) && !FallHandledRecently(victim) && FallHeadConcussion(victim, dmg))
		{
			t = WoundType.Concussion;
		}
		bool flag2 = patient.Wounds.Any((Wound w) => w.Type == t && w.Part == value2);
		Wound wound = patient.AddWound(t, value2, num);
		_curGunBlow = hit != null && hit.GunBlowWeapon != 0;
		if (kind == DamageKind.Melee)
		{
			_fistBone = hit?.DamageBone ?? 0;
			GuardBlunt(victim, damager, dmg, value2, patient);
		}
		if (!flag)
		{
			PostureOnBlunt(victim, damager, dmg, kind, _curGunBlow, value2, t, patient);
		}
		if (kind == DamageKind.Animal && _horseHitAt.TryGetValue(victim, out var value5) && Now - value5 < 1000)
		{
			GuardHorseHit(victim, dmg);
		}
		RecordHit(victim, hit.GunBlowWeapon, blunt: true, patient, null, flag2 ? null : new Wound[1] { wound }, t.ToString());
		int value6;
		string text = kind switch
		{
			DamageKind.Animal => (_horseHitAt.TryGetValue(victim, out value6) && Now - value6 < 1000) ? "horse" : "animal", 
			DamageKind.Fire => "burn", 
			DamageKind.Melee => (hit.GunBlowWeapon != 0) ? "gun blow (pistol-whip/butt)" : "punch/kick", 
			_ => "fall/blunt", 
		};
		string m = (flag ? "PLAYER" : ("ped " + victim)) + " hit: " + Names.Part(value2) + " [" + Names.Wound(t) + "] via " + text + " bone=" + hit.DamageBone + " dmg=" + dmg.ToString("0.0") + (fromPoll ? " (poll)" : "");
		if (Cfg.DebugHits)
		{
			Log.Info(m);
		}
		else
		{
			Log.Dbg(m);
		}
		if (flag)
		{
			_hudUntil = num + (int)(Cfg.WoundNotifySeconds * 1000f);
		}
		if (flag)
		{
			Hint("Hit: " + Names.Wound(t) + " (" + text + ")");
		}
		else if (Cfg.ShowNpcHitPopups)
		{
			Hint("NPC hit: " + Names.Wound(t) + " [" + text + "]");
		}
		Raise("wounded", patient, t.ToString() + (Names.IsLimb(value2) ? ("(" + Names.Part(value2) + ")") : ""), damager);
		if (hit != null && hit.GunBlowWeapon != 0)
		{
			ApplyPistolWhipEffects(patient, value2);
			if (!flag && (value2 == BodyPart.Head || value2 == BodyPart.Neck) && !PostureBlocks(victim))
			{
				PostureOnBluntKo(victim, damager, dmg, gunBlow: true, patient, "pistol-whip / butt");
			}
		}
		_curGunBlow = false;
		return true;
	}

	private HitEvidence GatherEvidence(int h, bool dead, Ped[] nearby)
	{
		HitEvidence result = default(HitEvidence);
		if (dead)
		{
			try
			{
				result.Damager = N.SourceOfDeath(h);
				result.Weapon = N.CauseOfDeath(h);
			}
			catch
			{
			}
		}
		if (result.Damager == 0 && h != _player && N.DamagedBy(h, _player))
		{
			result.Damager = _player;
		}
		if (result.Damager == 0 && nearby != null)
		{
			int num = 0;
			foreach (Ped ped in nearby)
			{
				if (ped == null)
				{
					continue;
				}
				int handle = ped.Handle;
				if (handle == 0 || handle == h)
				{
					continue;
				}
				if (++num > 64)
				{
					break;
				}
				try
				{
					if (N.DamagedBy(h, handle))
					{
						result.Damager = handle;
						break;
					}
				}
				catch
				{
				}
			}
		}
		result.Bone = N.LastDamageBone(h);
		bool flag = false;
		bool byMelee = false;
		bool byFire = false;
		bool anyWeapon = false;
		bool flag2 = result.Damager != 0;
		try
		{
			flag = N.DamagedByGun(h);
		}
		catch
		{
		}
		try
		{
			byMelee = N.DamagedByMelee(h);
		}
		catch
		{
		}
		try
		{
			anyWeapon = N.DamagedByAnyWeapon(h) || N.DamagedByWeaponRecently(h, 0u, 4000);
		}
		catch
		{
		}
		try
		{
			byFire = N.DamagedByFire(h);
		}
		catch
		{
		}
		try
		{
			if (!flag2)
			{
				flag2 = N.DamagedByAnyPed(h);
			}
		}
		catch
		{
		}
		if (result.Weapon == 0)
		{
			try
			{
				uint num2 = N.FindDamagingWeapon(h, Cfg.Calibers);
				if (num2 != 0)
				{
					result.Weapon = num2;
					flag = flag || Cfg.Calibers.ClassOf(num2) != Caliber.Knife;
					if (Cfg.Calibers.ClassOf(num2) == Caliber.Knife)
					{
						byMelee = true;
					}
				}
			}
			catch
			{
			}
		}
		bool byAnimal = false;
		if (result.Damager != 0 && result.Damager != h && N.Exists(result.Damager) && N.IsPed(result.Damager))
		{
			try
			{
				byAnimal = N.IsAnimal(result.Damager) || (!N.IsHuman(result.Damager) && result.Damager != _player);
			}
			catch
			{
			}
		}
		result.Kind = DamageClass.Classify(flag, byMelee, byFire, byAnimal, result.Bone != 0, flag2, anyWeapon);
		if (result.Kind == DamageKind.Gun && result.Weapon == 0 && result.Damager != 0 && result.Damager != h && N.Exists(result.Damager) && N.IsPed(result.Damager) && N.IsShooting(result.Damager))
		{
			try
			{
				uint num3 = N.HeldWeapon(result.Damager);
				if (num3 != 0 && !N.IsMeleeWeapon(num3))
				{
					result.Weapon = num3;
				}
			}
			catch
			{
			}
		}
		return result;
	}

	private void PollNearby(int now)
	{
		if (!Cfg.AffectNpcs && !Cfg.AffectPlayer)
		{
			return;
		}
		Ped[] nearby = PedPool(now);
		int num = 0;
		HashSet<int> pollSeen = _pollSeen;
		pollSeen.Clear();
		int count = _near.Count;
		for (int i = -1; i < count; i++)
		{
			int num2 = ((i < 0) ? _player : _near[i]);
			if (num2 == 0 || !N.Exists(num2))
			{
				continue;
			}
			bool flag = num2 == _player;
			if ((flag ? (!Cfg.AffectPlayer) : (!Cfg.AffectNpcs)) || (!flag && _nearD2[i] > Cfg.PollRadius * Cfg.PollRadius))
			{
				continue;
			}
			if (++num > Cfg.PollMaxPeds)
			{
				break;
			}
			pollSeen.Add(num2);
			if (!flag && _snap.TryGetValue(num2, out var value) && value.Dead && N.IsDead(num2))
			{
				value.SeenMs = now;
				_snap[num2] = value;
				continue;
			}
			int num3 = N.Health(num2);
			bool flag2 = N.IsDead(num2);
			Snap value2;
			bool num4 = _snap.TryGetValue(num2, out value2);
			_snap[num2] = new Snap
			{
				Hp = num3,
				Dead = flag2,
				SeenMs = now
			};
			if (!num4)
			{
				if (!flag)
				{
					LateDiscovery(num2, num3, flag2, now, nearby);
				}
			}
			else
			{
				if (value2.Dead)
				{
					continue;
				}
				int num5 = value2.Hp - num3;
				if (flag && num5 > 0 && PlayerHitLog.On)
				{
					try
					{
						PlayerHpNote0937(value2.Hp, num3, now, _lastEventHitMs.TryGetValue(num2, out var value3) && now - value3 < 1000);
					}
					catch
					{
					}
				}
				if ((num5 < Cfg.PollMinHealthDrop && (!flag2 || num5 <= 0)) || (_lastEventHitMs.TryGetValue(num2, out var value4) && now - value4 < 700) || (Patients.TryGetValue(num2, out var value5) && now - value5.LastHitMs < 700) || (value5 != null && value5.State == PatientState.Dead) || (!(value5 == null || num5 <= 0 || num5 >= 25 || flag2) && value5.Wounds.Count > 0 && now - _lastShotMs > 1500 && !N.DamagedByAnyPed(num2) && !N.DamagedByAnyWeapon(num2)))
				{
					continue;
				}
				HitEvidence hitEvidence = GatherEvidence(num2, flag2, nearby);
				if (flag && PlayerHitLog.On)
				{
					try
					{
						PlayerHitWho0937(hitEvidence.Damager, hitEvidence.Weapon, hitEvidence.Kind.ToString(), num5);
					}
					catch
					{
					}
				}
				if (flag && RespawnFallRule0966.Skip(RespawnFallRule0966.Enabled, isPlayer: true, (_respawnAt0966 == 0) ? (-1) : (now - _respawnAt0966), RespawnFallRule0966.GraceMs, hitEvidence.Damager, _player, hitEvidence.Weapon, hitEvidence.Bone, hitEvidence.Kind == DamageKind.Fall || hitEvidence.Kind == DamageKind.Unknown))
				{
					_respawnSkips0966++;
					Log.Info("[RESPAWNHP] player lost " + num5 + " hp " + (now - _respawnAt0966) + " ms after the respawn (kind " + hitEvidence.Kind.ToString() + ", no damager / weapon / bone) - the game's respawn health, not a fall: no wound");
					continue;
				}
				// 0.9.9.85 E-19 (Mike 00:00): drinking a Health Cure - the game heals, Wounds puts hp back to its blood level, and this poll read
				// Wounds' own revert as a 171 / 350 hp "fall" and added a bruise. No fall happened. Skip a no-damager drop right after a tonic revert.
				if (flag && Cfg.TonicRevertNotFall && _tonicRevertAt0985 != 0 && now - _tonicRevertAt0985 < 1500 && hitEvidence.Damager == 0 && hitEvidence.Weapon == 0 && (hitEvidence.Kind == DamageKind.Fall || hitEvidence.Kind == DamageKind.Unknown))
				{
					Log.Info("[TONICHP] player hp " + value2.Hp + " -> " + num3 + " right after Wounds put hp back to blood level (tonic) - not a fall: no wound (0.9.9.85)");
					value2.Hp = num3;
					continue;
				}				if (OrgOn && !flag && !flag2 && num3 > 0 && value2.Hp >= Cfg.Org.PinHealth - 5 && num5 >= Cfg.Org.PinHealth / 2 && hitEvidence.Kind == DamageKind.Fall && hitEvidence.Damager == 0 && hitEvidence.Weapon == 0)
				{
					try
					{
						N.SetHealth(num2, Cfg.Org.PinHealth, 0);
					}
					catch
					{
					}
					_snap[num2] = new Snap
					{
						Hp = N.Health(num2),
						Dead = false,
						SeenMs = now
					};
					_extResets++;
					if (now - _extResetLogged > 30000)
					{
						_extResetLogged = now;
						Log.Info("organic: ped " + num2 + " health reset " + value2.Hp + " -> " + num3 + " by another mod (PDOR NPCHealth?) - re-pinned, not a wound (" + _extResets + " so far)");
					}
					continue;
				}
				if (!flag && DeathRule.IsPinWipe(flag2, hitEvidence.Weapon, hitEvidence.Damager, IsPhantomPinWipe(num2, num5, hitEvidence.Kind), num5, 0f, MsSinceWeaponHit(num2, now)))
				{
					RePinTracked(num2, "poll lost " + num5 + " hp kind=" + hitEvidence.Kind.ToString() + " (hogtied/carried/KO wipe, not a wound)");
					try
					{
						N.SetHealth(num2, (OrgOn && Cfg.Org != null) ? Cfg.Org.PinHealth : Math.Max(100, N.MaxHealth(num2)), 0);
					}
					catch
					{
					}
					_snap[num2] = new Snap
					{
						Hp = N.Health(num2),
						Dead = false,
						SeenMs = now
					};
					continue;
				}
				if (!flag2 && hitEvidence.Kind == DamageKind.Melee && IsConfirmedPlayerFist(num2, hitEvidence.Damager, hitEvidence.Weapon))
				{
					num5 = CapPlayerFistDamage(num2, value2.Hp, num3, now, num5);
				}
				string m = "poll: " + (flag ? "PLAYER" : ("ped " + num2)) + " lost " + num5 + " hp" + (flag2 ? " and died" : "") + " kind=" + hitEvidence.Kind.ToString() + " damager=" + hitEvidence.Damager + " bone=" + hitEvidence.Bone + " weapon=0x" + hitEvidence.Weapon.ToString("X8");
				if (Cfg.DebugHits)
				{
					Log.Info(m);
				}
				else
				{
					Log.Dbg(m);
				}
				try
				{
					OnDamage(num2, hitEvidence.Damager, hitEvidence.Weapon, Math.Max(num5, 1), fromPoll: true, freshKill: true, hitEvidence.Kind);
				}
				catch (Exception ex)
				{
					OnError("poll hit", ex);
				}
			}
		}
		if (_snap.Count <= 512 && now % 5000 >= Cfg.PollIntervalMs)
		{
			return;
		}
		int[] array = _snap.Keys.ToArray();
		foreach (int num6 in array)
		{
			if (!pollSeen.Contains(num6) && now - _snap[num6].SeenMs > 10000)
			{
				_snap.Remove(num6);
			}
		}
	}

	private bool IsConfirmedPlayerFist(int victim, int damager, uint weapon)
	{
		if (victim == _player || damager != _player || (weapon != 0 && weapon != 2725352035u) || Now - _lastShotMs <= 700 || Cfg.MaxConfirmedPlayerFistDamage <= 0)
		{
			return false;
		}
		uint num = N.HeldWeapon(_player);
		if (num != 0)
		{
			return num == 2725352035u;
		}
		return true;
	}

	private int CapPlayerFistDamage(int victim, int before, int after, int now, int reportedDamage)
	{
		int num = Cfg.MaxConfirmedPlayerFistDamage;
		if (N.Grappler(victim) == _player)
		{
			num = Math.Min(num, 3);
		}
		int num2 = Math.Min(reportedDamage, before - after);
		if (num2 <= num || after <= 0 || N.IsDead(victim))
		{
			return reportedDamage;
		}
		int num3 = Math.Min(N.MaxHealth(victim), after + num2 - num);
		if (num3 <= after)
		{
			return reportedDamage;
		}
		N.SetHealth(victim, num3, 0);
		int num4 = N.Health(victim);
		_snap[victim] = new Snap
		{
			Hp = num4,
			Dead = false,
			SeenMs = now
		};
		Log.Dbg("Confirmed fist damage on ped " + victim + ": " + reportedDamage + " -> " + (reportedDamage - (num4 - after)) + " hp.");
		return Math.Max(1, reportedDamage - (num4 - after));
	}

	private void LateDiscovery(int h, int hp, bool dead, int now, Ped[] nearby)
	{
		if (Patients.ContainsKey(h) || Dist(N.Coords(h), N.Coords(_player)) > Cfg.LateDiscoveryRadius)
		{
			return;
		}
		int num = N.MaxHealth(h);
		bool flag = num > 0 && hp < num - Math.Max(1, Cfg.PollMinHealthDrop);
		bool flag2 = !dead && IsDowned(h);
		if (!dead && !flag && !flag2)
		{
			return;
		}
		HitEvidence hitEvidence = GatherEvidence(h, dead, nearby);
		if (dead && hitEvidence.Kind == DamageKind.Fall && hitEvidence.Damager == 0 && now - _lastShotMs > Cfg.LateDiscoverySeconds * 1000)
		{
			return;
		}
		string m = "poll: late discovery ped " + h + " hp=" + hp + "/" + num + (dead ? " dead" : (flag2 ? " down" : " hurt")) + " kind=" + hitEvidence.Kind.ToString() + " damager=" + hitEvidence.Damager + " bone=" + hitEvidence.Bone + " weapon=0x" + hitEvidence.Weapon.ToString("X8");
		if (Cfg.DebugHits)
		{
			Log.Info(m);
		}
		else
		{
			Log.Dbg(m);
		}
		try
		{
			OnDamage(h, hitEvidence.Damager, hitEvidence.Weapon, Math.Max(1, num - hp), fromPoll: true, freshKill: true, hitEvidence.Kind);
		}
		catch (Exception ex)
		{
			OnError("late hit", ex);
		}
	}

	internal void EnsureWoundsFromGame(int ped)
	{
		Patients.TryGetValue(ped, out var value);
		if (value != null && value.Wounds.Count > 0)
		{
			return;
		}
		Patient patient = (((value == null || value.Wounds.Count == 0) && N.Exists(ped) && N.IsDead(ped)) ? FindCorpse(ped) : null);
		if (patient != null && patient.Wounds.Count > 0)
		{
			ForgetCorpse(patient);
			patient.Ped = ped;
			patient.RecordLost = false;
			Patients[ped] = patient;
			Log.Info("examine: ped " + ped + " restored from the corpse record (" + string.Join(",", patient.Wounds.Select((Wound w) => w.Type.ToString())) + ") - not rebuilt from game damage");
			return;
		}
		int num = N.MaxHealth(ped);
		int num2 = N.Health(ped);
		bool flag = N.IsDead(ped);
		if (flag && Cfg.CorpseNoRebuild)
		{
			if (value != null)
			{
				value.RecordLost = value.Wounds.Count == 0;
			}
			Log.Info("examine: dead ped " + ped + " has no kept wound record - card says 'record lost' (no rebuild from game damage, Mike 03:28)");
		}
		else if (flag || num <= 0 || num2 < num || IsDowned(ped))
		{
			HitEvidence hitEvidence = GatherEvidence(ped, flag, null);
			Log.Info("examine: ped " + ped + " had no recorded wounds (hp=" + num2 + "/" + num + (flag ? " dead" : "") + " kind=" + hitEvidence.Kind.ToString() + " bone=" + hitEvidence.Bone + " ragdoll=" + N.IsRagdoll(ped) + " gettingUp=" + N.IsGettingUp(ped) + " writhe=" + N.IsInWrithe(ped) + " incapacitated=" + N.IsIncapacitated(ped) + " injured=" + N.IsInjured(ped) + "), rebuilding from last damage evidence");
			if (_lastHitFrame.TryGetValue(ped, out var value2) && value2 == _frame)
			{
				_lastHitFrame.Remove(ped);
			}
			bool flag2 = value != null && value.State == PatientState.Dead;
			float deadSec = value?.DeadSec ?? 0f;
			try
			{
				OnDamage(ped, hitEvidence.Damager, hitEvidence.Weapon, Math.Max(1, num - num2), fromPoll: true, freshKill: true, hitEvidence.Kind);
			}
			catch (Exception ex)
			{
				OnError("examine hit", ex);
			}
			if (flag2 && Patients.TryGetValue(ped, out value) && value.State == PatientState.Dead)
			{
				value.DeadSec = deadSec;
			}
		}
	}

	private void DrivePedHealth(Patient p, string pendingDeath)
	{
		if (p.IsPlayer || !N.Exists(p.Ped) || N.IsDead(p.Ped) || !CanKill(p))
		{
			return;
		}
		int num;
		int num2;
		try
		{
			num = N.Health(p.Ped);
			num2 = Math.Max(1, N.MaxHealth(p.Ped));
		}
		catch
		{
			return;
		}
		if (num <= 0)
		{
			return;
		}
		float num3 = p.Blood / 100f;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		if (num3 > 1f)
		{
			num3 = 1f;
		}
		float num4 = 0f;
		foreach (Wound wound in p.Wounds)
		{
			WoundRule woundRule = R.R(wound.Type);
			if (!(woundRule.DeathSeconds <= 0f) && (wound.Type != WoundType.Lung || !wound.Sealed) && (wound.Type != WoundType.Heart || !R.HeartTreatable || !wound.Stabilized) && woundRule.DeathSeconds > 0f)
			{
				num4 = Math.Max(num4, wound.TimerSec / woundRule.DeathSeconds);
			}
		}
		int num5 = (int)Math.Ceiling((float)num2 * num3);
		if (num4 > 0f)
		{
			num5 = Math.Min(num5, Math.Max((pendingDeath == null) ? 1 : 0, (int)Math.Ceiling((float)num2 * (1f - num4))));
		}
		if (pendingDeath != null)
		{
			num5 = 0;
		}
		if (num5 < num)
		{
			int killer = ((p.Killer != 0 && N.Exists(p.Killer)) ? p.Killer : 0);
			try
			{
				N.SetHealth(p.Ped, num5, killer);
			}
			catch (Exception ex)
			{
				Log.Error("drain health ped " + p.Ped + ": " + ex.Message);
				return;
			}
			int num6 = num;
			try
			{
				num6 = N.Health(p.Ped);
			}
			catch
			{
			}
			Log.Info("drain ped " + p.Ped + " hp " + num + "->" + num6 + " (want " + num5 + ") blood=" + p.Blood.ToString("0.0") + " urgent=" + num4.ToString("0.00") + ((pendingDeath != null) ? (" death=" + pendingDeath) : "") + " downed=" + IsDowned(p.Ped) + " writhe=" + N.IsInWrithe(p.Ped));
		}
	}

	private void Kill(Patient p, string cause)
	{
		if (cause != null && cause.StartsWith("blood loss") && cause.IndexOf(" - ") < 0)
		{
			try
			{
				Wound wound = p.TopBleeder();
				if (wound != null)
				{
					cause = cause + " - " + Names.Wound(wound.Type) + (Names.IsLimb(wound.Part) ? (" (" + Names.Part(wound.Part) + ")") : "") + " " + wound.BledPct.ToString("0", CultureInfo.InvariantCulture) + "%";
				}
			}
			catch
			{
			}
		}
		if (p.IsPlayer && !p.PlayerBrainGunshotKill && HandOffToDowned(p, cause))
		{
			return;
		}
		if (!CanKill(p))
		{
			if (!p.DeathBlocked)
			{
				p.DeathBlocked = true;
				Log.Info("ped " + p.Ped + " would die (" + cause + ") but killing is disabled for him (ini / story-mission ped) - his own health is given back so the game decides.");
				try
				{
					OrgReleasePin(p.Ped);
					return;
				}
				catch
				{
					return;
				}
			}
			return;
		}
		int num = ((p.Killer != 0 && N.Exists(p.Killer)) ? p.Killer : 0);
		if (num == 0 && OrgOn && !p.IsPlayer && _org.TryGetValue(p.Ped, out var value) && value.Shots > 0 && _player != 0)
		{
			num = _player;
		}
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		try
		{
			num2 = N.Health(p.Ped);
			flag = N.IsInWrithe(p.Ped);
			flag2 = IsDowned(p.Ped);
		}
		catch
		{
		}
		Log.Info((p.IsPlayer ? "PLAYER" : ("ped " + p.Ped)) + " dies: " + cause + " blood=" + p.Blood.ToString("0.0") + " hp=" + num2 + " writhe=" + flag + " downed=" + flag2);
		if (p.IsPlayer)
		{
			_playerKilledByWoundsAt = Now;
			Hint("You're dying: " + cause + ".");
		}
		PrepareWoundDeath(p, cause);
		if (OrgOn && !p.IsPlayer && DeathFinish.CollapseAtDeath(p.IsPlayer))
		{
			try
			{
				OrgCollapse(p.Ped, forever: true);
			}
			catch
			{
			}
		}
		if (!p.IsPlayer)
		{
			try
			{
				if (N.TaskRunning(p.Ped, 17943510727269112360uL) || N.IsInWrithe(p.Ped))
				{
					N.ClearTasks(p.Ped);
				}
			}
			catch
			{
			}
			try
			{
				if (N.IsMissionEntity(p.Ped) && _held.ContainsKey(p.Ped))
				{
					N.NoLongerNeeded(p.Ped);
					_held.Remove(p.Ped);
				}
			}
			catch
			{
			}
			if (OrgOn)
			{
				try
				{
					OrgReleasePin(p.Ped);
				}
				catch (Exception ex)
				{
					Log.Error("death release: " + ex.Message);
				}
				_flagsDone.Remove(p.Ped);
			}
		}
		try
		{
			N.SetHealth(p.Ped, 0, num);
		}
		catch (Exception ex2)
		{
			Log.Error("SetHealth(0) on lethal wound: " + ex2.Message);
		}
		if (!p.IsPlayer)
		{
			LogDeathCause(p);
		}
		bool flag3 = false;
		try
		{
			flag3 = N.IsDead(p.Ped);
		}
		catch
		{
		}
		if (!flag3 && !p.IsPlayer)
		{
			Log.Dbg("ped " + p.Ped + " death applied (killer " + num + "), the game finishes it next frame");
		}
		if (!p.IsPlayer)
		{
			DeathFinishTrack(p.Ped, num);
		}
		p.MarkDead(cause, byUs: true);
		Raise("died", p, cause, num);
		if (!p.IsPlayer && DeathFinish.CorpsePinAllowed() && Cfg.PinCorpsesForCpr && !Cfg.CprPinOnlyWhileCpr && !p.PinnedByUs && CprPinOk(p) && !N.IsMissionEntity(p.Ped) && Dist(N.Coords(p.Ped), N.Coords(_player)) <= Cfg.CprPinRadius)
		{
			N.SetMission(p.Ped);
			p.PinnedByUs = true;
		}
		if (!p.IsPlayer)
		{
			CorpseVanilla(p.Ped, release: false);
		}
	}

	private bool CanKill(Patient p)
	{
		if (p.IsPlayer)
		{
			return Cfg.KillPlayer;
		}
		if (!Cfg.KillNpcs)
		{
			return false;
		}
		if (Cfg.IgnoreMissionPeds && N.IsMissionEntity(p.Ped) && !N.BelongsToThisScript(p.Ped))
		{
			if (OrgOn && (_origMax.ContainsKey(p.Ped) || _noCrit.Contains(p.Ped) || (_org.TryGetValue(p.Ped, out var value) && value.MindKnown)))
			{
				return true;
			}
			if (!Cfg.ProtectMissionPeds)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void ApplyFrameEffects()
	{
		for (int i = 0; i < _moveCaps.Count; i++)
		{
			int key = _moveCaps[i].Key;
			if (key != _player || _action == null)
			{
				N.MaxMoveBlend(key, _moveCaps[i].Value);
			}
		}
	}

	private void UpdatePlayerFx(int now)
	{
		Patients.TryGetValue(_player, out var value);
		bool flag = Cfg.ScreenEffects && value != null && value.State == PatientState.Alive && ShockVision(value);
		if (PainkillerActive && Cfg.PainkillerHidePoorFx)
		{
			flag = false;
		}
		if (AdrenCrashActive)
		{
			flag = true;
		}
		if (flag != _fxPoor)
		{
			_fxPoor = flag;
			if (flag)
			{
				N.PostFx("PlayerHealthPoor");
			}
			else
			{
				N.StopPostFx("PlayerHealthPoor");
			}
		}
		bool flag2 = Cfg.ArmEffects && value != null && value.State == PatientState.Alive && value.ArmUnusable && N.IsFreeAiming();
		if ((PainkillerActive && Cfg.PainkillerSteadyAim) || _drugSteady0993)
		{
			flag2 = false;
		}
		if (flag2 != _fxShake)
		{
			_fxShake = flag2;
			if (flag2)
			{
				N.CamShake("HAND_SHAKE", 0.8f);
			}
			else
			{
				N.StopCamShake("HAND_SHAKE");
			}
		}
	}

	private void StopPlayerFx()
	{
		try
		{
			if (_fxPoor)
			{
				N.StopPostFx("PlayerHealthPoor");
			}
			if (_fxShake)
			{
				N.StopCamShake("HAND_SHAKE");
			}
		}
		catch
		{
		}
		_fxPoor = false;
		_fxShake = false;
	}

	internal void Raise(string kind, Patient p, string detail, int source = 0)
	{
		Log.Info(kind + " " + ((p == null) ? "" : (p.IsPlayer ? "PLAYER" : ("ped " + p.Ped))) + " " + detail);
		WoundEventArgs e = new WoundEventArgs
		{
			PedHandle = (p?.Ped ?? 0),
			IsPlayer = (p?.IsPlayer ?? false),
			Detail = detail,
			Wounds = ((p != null) ? p.Wounds.Select((Wound w) => w.Type.ToString() + (Names.IsLimb(w.Part) ? ("@" + w.Part) : "")).ToArray() : new string[0]),
			Blood = (p?.Blood ?? 0f),
			SourceHandle = source,
			GameTimeMs = SafeNow()
		};
		WoundsApi.Raise(kind, e);
	}

	private string ApiPath(int ped)
	{
		try
		{
			if (!Patients.TryGetValue(ped, out var value) || string.IsNullOrEmpty(value.LastPathRec))
			{
				return "";
			}
			return value.LastPathRec + "|" + (SafeNow() - value.LastPathMs).ToString(CultureInfo.InvariantCulture);
		}
		catch
		{
			return "";
		}
	}

	private string ApiOrganShapes(int[] ids, float[] xyz)
	{
		try
		{
			if (ids == null || xyz == null || xyz.Length < ids.Length * 3)
			{
				return "";
			}
			Dictionary<int, Vec3> dictionary = new Dictionary<int, Vec3>();
			for (int i = 0; i < ids.Length; i++)
			{
				dictionary[ids[i]] = new Vec3(xyz[i * 3], xyz[i * 3 + 1], xyz[i * 3 + 2]);
			}
			return Anatomy.OrganShapes(dictionary, Cfg.Anatomy);
		}
		catch (Exception ex)
		{
			Log.Error("api organ shapes: " + ex.Message);
			return "";
		}
	}

	private string QueryPatient(int ped)
	{
		try
		{
			if (!Patients.TryGetValue(ped, out var value))
			{
				return "";
			}
			if (_killMoveLfd.ContainsKey(ped))
			{
				return "state=alive;lfd=1;ko=1;kowhy=left for dead (after the kill animation);unconscious=1;down=1;cantstand=1;cantstandwhy=left for dead (unconscious)";
			}
			return "state=" + ((value.State == PatientState.Dead) ? "dead" : "alive") + ";blood=" + value.Blood.ToString("0.0", CultureInfo.InvariantCulture) + ";stabilized=" + (value.Stabilized ? 1 : 0) + ";wounds=" + string.Join("|", value.Wounds.Select((Wound w) => w.Type.ToString() + "@" + w.Part.ToString() + (w.Tourniquet ? "+tourniquet" : "") + (w.Bandaged ? "+bandaged" : "") + (w.Sealed ? "+sealed" : "") + (w.Splinted ? "+splinted" : "") + (w.Infected ? "+infected" : ""))) + KoQuery(ped) + OrgQuery(ped) + PulseQuery(ped) + PostureQuery(ped);
		}
		catch
		{
			return "";
		}
	}

	internal void ApiAddWound(int ped, string type, string part)
	{
		if (_killed || !N.Exists(ped) || !N.IsPed(ped))
		{
			return;
		}
		if (!Enum.TryParse<WoundType>(type, ignoreCase: true, out var result))
		{
			Log.Error("api wound: unknown type " + type);
			return;
		}
		if (!Enum.TryParse<BodyPart>(part, ignoreCase: true, out var result2))
		{
			result2 = BodyPart.Torso;
		}
		if (!Patients.TryGetValue(ped, out var value))
		{
			value = Track(ped, ped == _player);
		}
		if (value != null && (result != WoundType.Concussion || (ApiConcussionAllowed(ped) && !value.Wounds.Exists((Wound w) => w.Type == WoundType.Concussion))))
		{
			value.AddWound(result, result2, Now);
			Raise("wounded", value, result.ToString() + "@" + result2.ToString() + " (api)");
		}
	}

	internal void ApiStabilize(int ped)
	{
		if (Patients.TryGetValue(ped, out var value) && value.State == PatientState.Alive)
		{
			OnStabilized(value, "api");
			if (value.IsPlayer)
			{
				OnPlayerPatchedByMod(value);
			}
		}
	}

	internal void ApiHeal(int ped)
	{
		Patient value;
		if (ped == _player || (_player != 0 && ped == 0))
		{
			HealPlayerFully("api");
		}
		else if (Patients.TryGetValue(ped, out value))
		{
			Remove(value, "healed (api)");
			Log.Info("ped " + ped + " healed by API.");
		}
	}

	private void OnGameLoaded()
	{
		Log.Info("Game load detected: clearing all tracked wounds.");
		ReleaseAll(natives: true);
		try
		{
			BloodStopAll("game load");
		}
		catch
		{
		}
		_held.Clear();
		_lastLogic = 0;
		_nextLogic = 0;
		_nextCores = 0;
		_playerWasDead = false;
	}

	private void ReleaseAll(bool natives)
	{
		CancelAction(null);
		CloseMenu();
		HogtieJob[] array = _hogties.ToArray();
		foreach (HogtieJob h in array)
		{
			try
			{
				if (natives)
				{
					AbortHogtie(h, hint: false);
				}
			}
			catch
			{
			}
		}
		_hogties.Clear();
		Patient[] array2 = Patients.Values.ToArray();
		foreach (Patient p in array2)
		{
			try
			{
				if (natives)
				{
					Release(p);
				}
			}
			catch
			{
			}
		}
		Patients.Clear();
		_moveCaps.Clear();
		if (natives)
		{
			StopPlayerFx();
		}
	}

	private void KillSwitch(string why)
	{
		Log.Info("Kill switch (" + why + "): releasing everything.");
		try
		{
			RegenRestore();
		}
		catch
		{
		}
		try
		{
			ReleaseAll(natives: true);
		}
		catch (Exception ex)
		{
			Log.Error("kill switch release: " + ex.Message);
		}
		try
		{
			DeleteAllDressings("kill switch");
		}
		catch
		{
		}
		try
		{
			CoreIconsRestore();
		}
		catch
		{
		}
		try
		{
			BloodStopAll("kill switch");
		}
		catch
		{
		}
		try
		{
			HoldReleaseAll("kill switch");
		}
		catch
		{
		}
		_killed = true;
		try
		{
			OrgReleaseAllPins("kill switch: " + why);
		}
		catch
		{
		}
		try
		{
			CloseMenu();
			PHideAll();
			PromptsDispose();
		}
		catch
		{
		}
		WoundsApi.PromptPed = 0;
		WoundsApi.IsRunning = false;
		SaveSupplies();
		Hint("Wounds mod OFF (" + why + "). Reload scripts to turn it back on.");
	}

	private void OnAborted(object sender, EventArgs e)
	{
		try
		{
			FaintAbort0994();
		}
		catch
		{
		}
		try
		{
			RegenRestore();
		}
		catch
		{
		}
		try
		{
			ReleaseAll(natives: true);
		}
		catch (Exception ex)
		{
			Log.Error("abort release: " + ex.Message);
		}
		try
		{
			OrgReleaseAllPins("script abort");
		}
		catch
		{
		}
		try
		{
			DeleteAllDressings("script abort");
		}
		catch
		{
		}
		try
		{
			CoreIconsRestore();
		}
		catch
		{
		}
		try
		{
			BloodStopAll("script abort");
		}
		catch
		{
		}
		try
		{
			HoldReleaseAll("script abort");
		}
		catch
		{
		}
		try
		{
			SaveSupplies();
		}
		catch
		{
		}
		try
		{
			Bus.Uninstall();
			UninstallTbHook();
		}
		catch
		{
		}
		try
		{
			ShopNPublish(on: false);
		}
		catch
		{
		}
		Log.FlushNow();
		try
		{
			PromptsDispose();
		}
		catch
		{
		}
		WoundsApi.PromptPed = 0;
		WoundsApi.IsRunning = false;
		WoundsApi.QueryProvider = null;
		PublishRevivable(on: false);
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.NeedsCare", null);
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.Path", null);
		PublishBodyState(on: false);
		AppDomain.CurrentDomain.SetData("WoundsMod.v1.OrganShapes", null);
		PostureShutdown();
		HealerShutdown();
		FieldCareShutdown();
		lock (WoundsApi.Lock)
		{
			WoundsApi.Pending.Clear();
		}
		Runtime.Instance = null;
		Log.Info("Wounds mod unloaded.");
	}

	private void LoadSupplies()
	{
		Sup.Infinite = Cfg.InfiniteSupplies;
		Sup.ImprovisedSplint = Cfg.ImprovisedSplint;
		Sup.Count[TreatKind.Bandage] = Cfg.Bandages;
		Sup.Count[TreatKind.Tourniquet] = Cfg.Tourniquets;
		Sup.Count[TreatKind.Splint] = Cfg.Splints;
		Sup.Count[TreatKind.ChestSeal] = Cfg.ChestSeals;
		Sup.Count[TreatKind.Disinfect] = Cfg.Disinfectant;
		Sup.Count[TreatKind.Stimulant] = Cfg.Stimulants;
		Supplies.ReviveUsesStimulant = Cfg.ReviveUsesStimulant;
		InitSatchel();
		if (!Cfg.PersistSupplies)
		{
			CareTopUp();
			return;
		}
		try
		{
			if (!File.Exists(SuppliesPath))
			{
				CareTopUp();
				return;
			}
			string[] array = File.ReadAllLines(SuppliesPath);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length == 2 && int.TryParse(array2[1].Trim(), out var result))
				{
					TreatKind result2;
					if (array2[0].Trim() == "LootCount")
					{
						_lootCount = result;
					}
					else if (array2[0].Trim() == "TopUp067")
					{
						_topUpDone = result != 0;
					}
					else if (Enum.TryParse<TreatKind>(array2[0].Trim(), out result2))
					{
						Sup.Count[result2] = Math.Max(0, Math.Min(Cfg.MaxCarry, result));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("supplies load: " + ex.Message);
		}
		CareTopUp();
	}

	internal void SaveSupplies()
	{
		if (!Cfg.PersistSupplies)
		{
			return;
		}
		try
		{
			List<string> list = Sup.Count.Select((KeyValuePair<TreatKind, int> kv) => kv.Key.ToString() + "=" + kv.Value).ToList();
			list.Add("LootCount=" + _lootCount);
			if (_topUpDone)
			{
				list.Add("TopUp067=1");
			}
			File.WriteAllLines(SuppliesPath, list);
		}
		catch (Exception ex)
		{
			Log.Error("supplies save: " + ex.Message);
		}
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

	private static uint Ctl(string name, string dflt)
	{
		return Joaat(string.IsNullOrWhiteSpace(name) ? dflt : name.Trim());
	}

	private IntPtr PStr(string text)
	{
		if (_pStr.TryGetValue(text, out var value))
		{
			return value;
		}
		_ = _pStr.Count;
		byte[] bytes = Encoding.UTF8.GetBytes(text + "\0");
		value = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, value, bytes.Length);
		_pStr[text] = value;
		return value;
	}

	private void PSetText(int prompt, string text)
	{
		if (!_pText.TryGetValue(prompt, out var value) || !(value == text))
		{
			if (prompt == 0 || !N.PromptValid(prompt))
			{
				Log.Info("prompt " + prompt + " no longer valid (game reset prompts?), re-registering next frame");
				_pNeedReset = true;
			}
			else if (SetPromptText(prompt, text))
			{
				_pText[prompt] = text;
				_draw.Text(prompt, text);
			}
		}
	}

	private bool SetPromptText(int prompt, string text)
	{
		text = UiText.Clean(text);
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

	private int PRegister(uint ctrl, string text, int holdMs, bool noUi = false)
	{
		int num = (noUi ? N.PromptBeginNoUi() : N.PromptBegin());
		N.PromptControl(num, ctrl);
		if (SetPromptText(num, text))
		{
			_pText[num] = text;
		}
		if (holdMs > 0)
		{
			if (Cfg.VanillaHoldTiming && !Cfg.ShortHold)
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
		N.PromptPriority(num, 2);
		N.PromptTransport(num, 1);
		N.PromptEnd(num);
		N.PromptVisible(num, on: false);
		N.PromptEnabled(num, on: false);
		Log.Info("prompt created: '" + text + "' handle=" + num + " valid=" + N.PromptValid(num) + " ctrl=0x" + ctrl.ToString("X8") + ((holdMs > 0) ? (" hold " + holdMs + "ms") : " press"));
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
			_cR = Ctl(Cfg.TreatControl, "INPUT_WHISTLE");
			_cF = 0u;
			_cAlt = ((!string.IsNullOrWhiteSpace(Cfg.AltControl)) ? Joaat(Cfg.AltControl.Trim()) : 0u);
			if (_cF == _cR)
			{
				_cF = 0u;
			}
			if (_cAlt == _cR || _cAlt == _cF)
			{
				_cAlt = 0u;
			}
			_cContextX = Joaat("INPUT_CONTEXT_X");
			_cContextB = Joaat("INPUT_CONTEXT_B");
			_cWhistle = Joaat("INPUT_WHISTLE");
			_cScrollN = Ctl(Cfg.ScrollNextControl, "INPUT_NEXT_WEAPON");
			_cScrollP = Ctl(Cfg.ScrollPrevControl, "INPUT_PREV_WEAPON");
			_cReload = Joaat("INPUT_RELOAD");
			_cJump = Joaat("INPUT_JUMP");
			_cMelee = Joaat("INPUT_MELEE_ATTACK");
			_cMeleeAlt = Joaat("INPUT_MELEE_GRAPPLE");
			_lit = PStr("LITERAL_STRING");
			_pMainR = PRegister(_cR, "Treat", Cfg.TreatHoldMs, noUi: true);
			if (_cAlt != 0)
			{
				_pMainAlt = PRegister(_cAlt, "Treat", Cfg.TreatHoldMs, noUi: true);
			}
			if (Cfg.MenuKeysEnabled)
			{
				_cMenuNext = Ctl(Cfg.MenuNextControl, "INPUT_SWITCH_SHOULDER");
				_cMenuUse = Ctl(Cfg.MenuUseControl, "INPUT_CONTEXT_Y");
				if (_cMenuNext == _cR)
				{
					_cMenuNext = 0u;
				}
				if (_cMenuUse == _cR || _cMenuUse == _cMenuNext)
				{
					_cMenuUse = 0u;
				}
				if (_cMenuNext != 0)
				{
					_pMenuNext = PRegister(_cMenuNext, "Next option", 0);
				}
				if (_cMenuUse != 0)
				{
					_pMenuUse = PRegister(_cMenuUse, "Use", 0);
				}
				Log.Info("menu keys: next=" + Cfg.MenuNextControl + " use=" + Cfg.MenuUseControl + " (MOD-35: no wheel, H only opens)");
			}
			_draw.Style = Cfg.PromptStyle;
			_draw.Mode = Cfg.PromptPlacement;
			_draw.CheckMs = Cfg.PromptCheckMs;
			_draw.AllowLegacy = Cfg.PromptLegacyText;
			_group = (int)(Joaat("WOUNDS_MOD_PROMPTS") & 0x7FFFFFFF);
			_pReg = true;
			Log.Info("Prompts registered: treat=" + Cfg.TreatControl + " (0x" + _cR.ToString("X8") + ") next=(off, 0.8.0 tap/hold H only) alt=" + Cfg.AltControl + " groupMode=" + Cfg.PromptGroupMode + " hideIfGameUses=" + Cfg.HideWhenGameUsesControl);
		}
		catch (Exception ex)
		{
			_pFail = true;
			KeyCombo selfTreatKey = Cfg.SelfTreatKey;
			Log.Error("Prompt registration failed, prompts off (keyboard fallback " + selfTreatKey.ToString() + " still works): " + ex);
		}
	}

	private void PromptsDispose()
	{
		int[] array = new int[9] { _pMainR, _pMainF, _pNextF, _pNextR, _pMainAlt, _pWheel, _pNextHold, _pMenuNext, _pMenuUse };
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
				if (num != 0 && N.PromptValid(num))
				{
					N.PromptDelete(num);
				}
			}
			catch
			{
			}
		}
		foreach (KeyValuePair<int, int> item in _pGroup)
		{
			try
			{
				if (item.Value != 0)
				{
					N.PromptRemoveGroup(item.Key, item.Value);
				}
			}
			catch
			{
			}
		}
		_pGroup.Clear();
		_pMainR = (_pMainF = (_pNextF = (_pNextR = (_pMainAlt = (_pWheel = (_pNextHold = 0))))));
		_pMenuNext = 0;
		_pMenuUse = 0;
		if (_pShop != 0)
		{
			try
			{
				_draw.Hide(_pShop);
			}
			catch
			{
			}
		}
		_shopRoute = null;
		_pShop = 0;
		_pShopShown = false;
		_pShopText = null;
		_pReg = false;
		_pVisible.Clear();
		_pText.Clear();
		foreach (KeyValuePair<string, IntPtr> item2 in _pStr)
		{
			try
			{
				Marshal.FreeHGlobal(item2.Value);
			}
			catch
			{
			}
		}
		_pStr.Clear();
		_lit = IntPtr.Zero;
	}

	private void PShow(int p, bool on, string why = null)
	{
		if (p == 0 || _pVisible.Contains(p) == on)
		{
			return;
		}
		if (p == _pMain && Cfg.PromptDebounceMs > 0 && (!on || !ShouldSkipMainDebounce()))
		{
			int now = Now;
			if (_pMainDebounceAt != 0 && now - _pMainDebounceAt < Cfg.PromptDebounceMs && now >= _pMainDebounceAt)
			{
				return;
			}
			_pMainDebounceAt = now;
		}
		if (on && !N.PromptValid(p))
		{
			Log.Info("prompt " + p + " invalid on show, re-registering");
			_pNeedReset = true;
			return;
		}
		N.PromptEnabled(p, on);
		N.PromptVisible(p, on);
		if (on && p == _pMain)
		{
			_mainBlocked = false;
		}
		_pText.TryGetValue(p, out var value);
		if (on)
		{
			N.PromptRestart(p);
			_pVisible.Add(p);
			if (p == _pMain)
			{
				try
				{
					N.PromptPriority(p, 0);
				}
				catch
				{
				}
			}
			bool flag = p == _pNextF || p == _pNextR || p == _pWheel || p == _pNextHold;
			if (N.NoUi.Contains(p))
			{
				KatKeys.OnText(p, value ?? "");
				if (!TreatTargetDead())
				{
					PromptDraw.MarkCtrl(CtrlOf(p));
				}
			}
			else
			{
				_draw.Show(p, value ?? "", CtrlOf(p), !flag);
			}
		}
		else
		{
			_pVisible.Remove(p);
			PSetGroup(p, 0);
			if (N.NoUi.Contains(p))
			{
				if (!_draw.UsesCtrl(CtrlOf(p)))
				{
					PromptDraw.UnmarkCtrl(CtrlOf(p));
				}
			}
			else
			{
				_draw.Hide(p);
			}
		}
		Log.Dbg("prompt " + (on ? "SHOW" : "HIDE") + " '" + value + "' handle=" + p + " key=" + _pKey + ((why != null) ? (" why=" + why) : ""));
	}

	private void PSetGroup(int p, int g)
	{
		_pGroup.TryGetValue(p, out var value);
		if (value == g)
		{
			return;
		}
		try
		{
			if (value != 0)
			{
				N.PromptRemoveGroup(p, value);
			}
			if (g != 0)
			{
				N.PromptSetGroup(p, g);
			}
		}
		catch (Exception ex)
		{
			Log.Error("prompt group: " + ex.Message);
		}
		_pGroup[p] = g;
	}

	private void PromptGroupsFrame()
	{
		if (!_pReg)
		{
			return;
		}
		bool flag = TreatTargetDead();
		foreach (int item in _pVisible)
		{
			if (!N.NoUi.Contains(item))
			{
				continue;
			}
			if (flag)
			{
				if (!_draw.UsesCtrl(CtrlOf(item)))
				{
					PromptDraw.UnmarkCtrl(CtrlOf(item));
				}
			}
			else
			{
				PromptDraw.MarkCtrl(CtrlOf(item));
			}
		}
		int num = ((_pKey > 0) ? _pKey : 0);
		if (num == 0 && _pShopShown && _shopAnchor != 0)
		{
			num = _shopAnchor;
		}
		_draw.Frame(Now, num, GroupTitle());
	}

	private string GroupTitle()
	{
		if (_menuOpen && _menuTarget != null)
		{
			if (!_menuSelf)
			{
				if (_menuTarget.State != PatientState.Dead)
				{
					if (!_menuTarget.Stabilized)
					{
						return "Wounded man";
					}
					return "Stabilized man";
				}
				return _menuTarget.DeadHeadline(RulesFor(_menuTarget));
			}
			return "Your wounds";
		}
		if (_pKey > 0 && Patients.TryGetValue(_pKey, out var value) && value.State == PatientState.Dead)
		{
			return value.DeadHeadline(RulesFor(value));
		}
		if (_pKey != -1)
		{
			return "Wounds";
		}
		return "Your wounds";
	}

	private void PagerGuard()
	{
		CarePagerGuard();
	}

	private void PHideAll()
	{
		if (_pReg)
		{
			PShow(_pMainR, on: false, _hideWhy);
			PShow(_pMainF, on: false, _hideWhy);
			PShow(_pNextF, on: false, _hideWhy);
			PShow(_pNextR, on: false, _hideWhy);
			PShow(_pMainAlt, on: false, _hideWhy);
			PShow(_pWheel, on: false, _hideWhy ?? "pager: list closed");
			PShow(_pNextHold, on: false, _hideWhy ?? "pager: list closed");
			PShow(_pMenuNext, on: false, "menu closed");
			PShow(_pMenuUse, on: false, "menu closed");
			_hideWhy = null;
			_pMain = (_pNext = 0);
			_pKey = int.MinValue;
		}
	}

	private void PromptsTick(int now)
	{
		if (!Cfg.UsePrompts)
		{
			return;
		}
		TrySubscribeHostage(now);
		if (_pNeedReset)
		{
			_pNeedReset = false;
			try
			{
				PHideAll();
			}
			catch
			{
			}
			PromptsDispose();
		}
		PromptsRegister();
		if (!_pReg)
		{
			return;
		}
		PagerGuard();
		if (_player == 0 || N.IsDead(_player) || _action != null || PlayerDownedByMod() || N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player) || N.IsRagdoll(_player) || !N.IsOnFoot(_player))
		{
			if (_menuOpen)
			{
				CloseMenu();
			}
			if (_pVisible.Count > 0)
			{
				_hideWhy = ((_action != null) ? "treating" : "player busy (mount/vehicle/swim/ragdoll/dead)");
			}
			PHideAll();
			_probeKey = int.MinValue;
			return;
		}
		try
		{
			SelfTKeyTick(now);
		}
		catch (Exception ex)
		{
			OnError("self T", ex);
		}
		if (Cfg.IgnoreHWhenTalkPrompt && (!_menuOpen || !_menuSelf))
		{
			if (now >= _talkTgtScanAt)
			{
				_talkTgtScanAt = now + Cfg.PromptScanIntervalMs;
				_talkTgt = ((_menuOpen && _menuTarget != null && !_menuSelf) ? _menuTarget.Ped : FindPromptTarget(now));
			}
			if (TalkYieldTick(now, _talkTgt))
			{
				if (_menuOpen)
				{
					CloseMenu();
				}
				SkipNextMainDebounce();
				if (_pVisible.Count > 0)
				{
					_hideWhy = "vanilla talk prompt - H left to the game";
					PHideAll();
				}
				_probeKey = int.MinValue;
				_holdStart = 0;
				_holdFired = false;
				_mainVisSince = 0;
				_selfHoldAt = 0;
				_selfHoldFired = false;
				ResetListHold();
				WoundsApi.PromptPed = 0;
				return;
			}
		}
		try
		{
			HHintTick(now);
		}
		catch (Exception ex2)
		{
			OnError("hhint", ex2);
		}
		try
		{
			KnifeHandTick(now);
		}
		catch (Exception ex3)
		{
			OnError("knife hand", ex3);
		}
		try
		{
			GrabCutTick09971(now);
		}
		catch (Exception ex4)
		{
			OnError("grabcut", ex4);
		}
		try
		{
			FistHandTick(now);
		}
		catch (Exception ex5)
		{
			OnError("fist hand", ex5);
		}
		try
		{
			HmTick(now);
		}
		catch (Exception ex6)
		{
			OnError("hmenu", ex6);
		}
		if (_waitRelease)
		{
			if (_waitCtrl != 0 && (N.ControlPressed(_waitCtrl) || N.DisabledPressed(_waitCtrl)))
			{
				if (_pMain != 0)
				{
					N.PromptEnabled(_pMain, on: false);
				}
			}
			else
			{
				_waitRelease = false;
				if (_pMain != 0)
				{
					N.PromptEnabled(_pMain, on: true);
					N.PromptRestart(_pMain);
				}
			}
		}
		if (Cfg.IgnoreHWhenTalkPrompt && (TalkTreatableNow || _menuOpen) && _pMain != 0 && _pVisible.Contains(_pMain) && !TreatTargetDead())
		{
			uint[] array = TalkCtrls();
			foreach (uint num in array)
			{
				if (num != 0 && num != _cR)
				{
					try
					{
						N.DisableControl(num);
					}
					catch
					{
					}
				}
			}
		}
		if (_pMain == 0 || !_pVisible.Contains(_pMain) || !KatKeys.MayFire(_pMain))
		{
			_mainVisSince = 0;
			_mainVisPrompt = 0;
		}
		else if (_mainVisSince == 0 || _mainVisPrompt != _pMain)
		{
			_mainVisSince = now;
			_mainVisPrompt = _pMain;
			_holdStart = 0;
			_holdFired = false;
		}
		bool flag = false;
		if (_pMain != 0 && !_waitRelease && _pVisible.Contains(_pMain) && KatKeys.MayFire(_pMain) && !(AppDomain.CurrentDomain.GetData("BugMark.v1.Typing") is bool bmT && bmT))
		{
			if (N.DisabledPressed((_pMain == _pMainR) ? _cR : ((_pMain == _pMainAlt) ? _cAlt : _cF)))
			{
				if (_holdStart == 0)
				{
					_holdStart = now;
					if (Cfg.HoldNeedsVisibleWholeTime && !N.DisabledJustPressed((_pMain == _pMainR) ? _cR : ((_pMain == _pMainAlt) ? _cAlt : _cF)))
					{
						_holdStart = -1;
					}
				}
				else if (_holdStart >= 0 && !_holdFired && !_mainBlocked && now - _holdStart >= (N.NoUi.Contains(_pMain) ? Cfg.TreatHoldMs : ((Cfg.VanillaHoldTiming && !Cfg.ShortHold) ? (Math.Max(Cfg.TreatHoldMs, Cfg.HoldFallbackMs) + 150) : (Cfg.TreatHoldMs + 60))))
				{
					flag = true;
					_holdFired = true;
				}
			}
			else
			{
				if (Cfg.HTapExamine && !_menuOpen && !KatKeys.InClash(_pMain) && _holdStart > 0 && !_holdFired && now - _holdStart <= Cfg.HTapMaxMs && _action == null)
				{
					try
					{
						TapExamine(now);
					}
					catch (Exception ex7)
					{
						OnError("tap examine", ex7);
					}
				}
				else if (Cfg.HTapWhistle && !_menuOpen && !KatKeys.InClash(_pMain) && _holdStart > 0 && !_holdFired && now - _holdStart <= Cfg.HTapMaxMs && _action == null && _waitCtrlIsWhistle())
				{
					try
					{
						TapWhistle(now);
					}
					catch (Exception ex8)
					{
						OnError("tap whistle", ex8);
					}
				}
				_holdStart = 0;
				_holdFired = false;
			}
		}
		else
		{
			_holdStart = 0;
		}
		bool flag2 = flag || N.PromptHoldCompleted(_pMain);
		if (flag2 && Cfg.HoldNeedsVisibleWholeTime && !flag && (_mainVisSince == 0 || _holdStart < 0 || now - _mainVisSince < Cfg.TreatHoldMs))
		{
			Log.Dbg("prompt hold IGNORED on key=" + _pKey + ": prompt visible only " + ((_mainVisSince != 0) ? (now - _mainVisSince) : 0) + " ms");
			flag2 = false;
			try
			{
				N.PromptRestart(_pMain);
			}
			catch
			{
			}
		}
		if (!_menuOpen && _pMain != 0 && !_waitRelease && _pVisible.Contains(_pMain) && KatKeys.MayFire(_pMain) && flag2)
		{
			_holdStart = 0;
			_holdFired = false;
			Log.Dbg("prompt hold completed on key=" + _pKey + (flag ? " (own timer)" : ""));
			N.PromptRestart(_pMain);
			uint num2 = ((_pMain == _pMainR) ? _cR : ((_pMain == _pMainAlt) ? _cAlt : _cF));
			_waitRelease = true;
			_waitCtrl = num2;
			OnMainPrompt(now, num2);
			_nextPromptScan = 0;
		}
		if (!_menuOpen && !Cfg.SelfTScheme)
		{
			HiddenSelfExamTick(now);
		}
		if (_menuOpen)
		{
			ListTapHoldTick(now);
		}
		else
		{
			ResetListHold();
		}
		if (Cfg.SuppressConflictingControls && _pMain != 0)
		{
			bool num3 = _pMain == _pMainR || _pNext == _pNextR;
			if (_pMain == _pMainF)
			{
				_ = 1;
			}
			else
				_ = _pNext == _pNextF;
			if (num3)
			{
				_ = _cR;
				_ = _cContextX;
			}
			if (Cfg.BlockWhistle && _pVisible.Contains(_pMain) && ((_pMain == _pMainR) ? _cR : ((_pMain == _pMainAlt) ? _cAlt : _cF)) == _cWhistle)
			{
				N.DisableControlExempt(_cWhistle, "h-hold-whistle");
			}
		}
		// 0.9.9.125 (Mike 13 Dec 12:53, repeat: "my horse gets called every time I open a health check"): the block above
		// was skipped whenever the H prompt itself was registered on INPUT_WHISTLE (PromptDraw.InUse), so the game whistled.
		// While the H prompt is up, the card is open or a treatment runs, the whistle is disabled outright; the hold is read
		// through the disabled-control natives, and a short tap still whistles (HTapWhistle). Kill switch [HCheck] BlockWhistle.
		if (Cfg.BlockWhistle099125 && _cWhistle != 0 && (_menuOpen || _action != null || (_pMain != 0 && _pVisible.Contains(_pMain))))
		{
			try
			{
				Function.Call(18345895136465843900uL, 0, _cWhistle, false);
				Function.Call(18345895136465843900uL, 0, Joaat("INPUT_WHISTLE_HORSEBACK"), false);
			}
			catch
			{
			}
		}
		if (_probeKey != int.MinValue && _frame >= _probeFrame)
		{
			FinishProbe();
		}
		else if (now >= _nextPromptScan)
		{
			_nextPromptScan = now + Cfg.PromptScanIntervalMs;
			PromptScan(now);
		}
	}

	private void StepCursor(int d, int now)
	{
		if (_menuItems.Count != 0)
		{
			_cursor = (_cursor + d + _menuItems.Count) % _menuItems.Count;
			_listTimeoutAt = now + Cfg.ListTimeoutMs;
			_nextPromptScan = 0;
		}
	}

	private void OnMainPrompt(int now, uint used)
	{
		if (_menuOpen)
		{
			Select(_cursor);
			return;
		}
		string value;
		string t = ((_pMain != 0 && _pText.TryGetValue(_pMain, out value)) ? value : null);
		if (_pKey == -1 || IsSelfCareText(t))
		{
			return;
		}
		if (_pKey != -1 && !IsSelfCareText(t) && _pKey != int.MinValue)
		{
			int pKey = _pKey;
			if (pKey == _player)
			{
				return;
			}
			if (!Patients.TryGetValue(pKey, out var value2))
			{
				if (Patients.Count >= Cfg.MaxPatients)
				{
					Hint("Too many wounded tracked right now.");
					return;
				}
				value2 = Track(pKey, isPlayer: false);
				if (value2 == null)
				{
					return;
				}
				if (N.IsDead(pKey))
				{
					value2.MarkDead("unknown", byUs: false);
					value2.DeadSec = R.CprWindowSeconds + 1f;
				}
			}
			BeginCare(value2, self: false);
			SetCareTimeout(now, value2, self: false);
		}
		else
		{
			_listTimeoutAt = now + Cfg.ListTimeoutMs;
		}
	}

	private void TapExamine(int now)
	{
		string value;
		string t = ((_pMain != 0 && _pText.TryGetValue(_pMain, out value)) ? value : null);
		if (_pKey == -1 || IsSelfCareText(t))
		{
			if (Cfg.AllowSelfHealOnH)
			{
				if (!Patients.TryGetValue(_player, out var value2))
				{
					value2 = new Patient
					{
						Ped = _player,
						IsPlayer = true,
						BleedMult = Cfg.PlayerBleedMult
					};
				}
				_pKey = -1;
				Log.Info("H tap: examine yourself");
				StartExamine(value2, self: true);
			}
		}
		else
		{
			if (_pKey == int.MinValue)
			{
				return;
			}
			int pKey = _pKey;
			if (!Patients.TryGetValue(pKey, out var value3))
			{
				if (Patients.Count >= Cfg.MaxPatients)
				{
					Hint("Too many wounded tracked right now.");
					return;
				}
				value3 = Track(pKey, isPlayer: false);
				if (value3 == null)
				{
					return;
				}
			}
			if (value3.State == PatientState.Dead || N.IsDead(pKey))
			{
				Log.Info("H tap: dead man " + pKey + " - check wounds");
				BeginCare(value3, self: false);
				return;
			}
			try
			{
				EnsureWoundsFromGame(pKey);
			}
			catch
			{
			}
			Log.Info("H tap: examine ped " + pKey + (value3.ExamFresh ? " (again)" : ""));
			StartExamine(value3, self: false);
		}
	}

	private void OpenSelfList()
	{
		if (!Patients.TryGetValue(_player, out var value))
		{
			value = new Patient
			{
				Ped = _player,
				IsPlayer = true,
				BleedMult = Cfg.PlayerBleedMult
			};
		}
		_pKey = -1;
		BeginCare(value, self: true);
		ForceSelfMenuTarget();
		_listTimeoutAt = Now + Cfg.ListTimeoutMs;
	}

	private bool SelfTreatHeld(int now)
	{
		if (SelfInCombatOrAiming())
		{
			_selfOkAt = int.MinValue;
			return false;
		}
		if (SelfTreatAllowed(now))
		{
			_selfOkAt = now;
			return true;
		}
		if (_pKey == -1 && _pVisible.Count > 0 && _selfOkAt != int.MinValue)
		{
			return now - _selfOkAt < 1500;
		}
		return false;
	}

	private void PromptScan(int now)
	{
		if (_menuOpen)
		{
			if (!ListStillValid(now))
			{
				CloseMenu();
				PHideAll();
				return;
			}
			RebuildMenu();
			if (_menuItems.Count == 0 && _menuTarget != null && !_menuSelf && _menuTarget.State == PatientState.Dead)
			{
				if (_pVisible.Count > 0)
				{
					_hideWhy = "post-mortem card";
					PHideAll();
				}
				return;
			}
			if (_menuItems.Count == 0)
			{
				Hint("Nothing to do.");
				CloseMenu();
				PHideAll();
				return;
			}
			TreatOption treatOption = _menuItems[_cursor];
			string text = PromptLine(treatOption);
			if (_menuSelf)
			{
				ForceSelfMenuTarget();
			}
			if (_menuSelf && Cfg.SelfTScheme)
			{
				if (_pVisible.Count > 0)
				{
					_hideWhy = "self menu is on T (no H prompt on yourself)";
					PHideAll();
				}
				SelfMenuHint(text, treatOption.Blocked);
				return;
			}
			if (_pMain == 0)
			{
				_pKey = (_menuSelf ? (-1) : _menuTarget.Ped);
				_pMain = PickMain();
				if (_pMain == 0)
				{
					_pMain = ((_pMainAlt != 0) ? _pMainAlt : _pMainR);
				}
				_waitRelease = false;
				PShow(_pMain, on: true, "list open");
			}
			bool flag = treatOption.Blocked != null;
			if (flag != _mainBlocked)
			{
				_mainBlocked = flag;
				N.PromptEnabled(_pMain, !flag);
			}
			PSetText(_pMain, text);
			TreatListPromptsShow();
			return;
		}
		int num = int.MinValue;
		string text2 = null;
		int num2 = FindPromptTarget(now);
		bool flag2 = Cfg.AllowSelfHealOnH && !Cfg.SelfTScheme && SelfTreatHeld(now);
		string value;
		string t = ((_pMain != 0 && _pText.TryGetValue(_pMain, out value)) ? value : null);
		if (flag2 && (_pKey == -1 || IsSelfCareText(t)))
		{
			Patients.TryGetValue(_player, out var value2);
			num = -1;
			text2 = ((!Cfg.SkipExamine && (value2 == null || !value2.ExamFresh)) ? "Examine yourself" : "Treat wounds");
			if (Cfg.HOnePrompt)
			{
				text2 = Cfg.HLabelSelf;
			}
		}
		else if (num2 != 0)
		{
			NotePromptApproach(num2, now);
			Patients.TryGetValue(num2, out var value3);
			_ = value3?.State;
			num = num2;
			text2 = ((value3 != null && value3.State == PatientState.Dead) ? DeadPromptText(value3) : ((!Cfg.SkipExamine && (value3 == null || !value3.ExamFresh)) ? "Examine" : "Treat"));
			if (text2 == "Treat" && value3 != null && value3.Wounds.Count == 0 && !value3.Stabilized && !Cfg.SkipExamine)
			{
				text2 = "Examine again";
			}
			if (Cfg.HOnePrompt && (value3 == null || value3.State != PatientState.Dead))
			{
				text2 = Cfg.HLabelTarget;
			}
			if (DoctorDropOffered(num2, out var _, out var label) && label != null)
			{
				text2 = label;
			}
		}
		else if (flag2)
		{
			Patients.TryGetValue(_player, out var value4);
			num = -1;
			text2 = ((!Cfg.SkipExamine && (value4 == null || !value4.ExamFresh)) ? "Examine yourself" : "Treat wounds");
			if (Cfg.HOnePrompt)
			{
				text2 = Cfg.HLabelSelf;
			}
		}
		if (num == int.MinValue)
		{
			if (_pVisible.Count > 0)
			{
				_hideWhy = "no hurt/downed/just-dead man within " + Cfg.TreatRange + "m and no self-treat";
			}
			PHideAll();
			WoundsApi.PromptPed = 0;
			return;
		}
		WoundsApi.PromptPed = ((num > 0) ? num : 0);
		if (num != _pKey)
		{
			if (_pVisible.Count > 0)
			{
				_hideWhy = "new target " + num;
			}
			PHideAll();
			if (Cfg.HideWhenGameUsesControl)
			{
				_probeKey = num;
				_probeFrame = _frame + 1;
				_probeText = text2;
			}
			else
			{
				_probeKey = num;
				_probeText = text2;
				FinishProbe();
			}
		}
		else if (_pMain != 0)
		{
			PSetText(_pMain, text2);
		}
		bool flag3 = false;
		if (_pMain != 0 && _pVisible.Contains(_pMain) && flag3 != _mainBlocked)
		{
			_mainBlocked = flag3;
			N.PromptEnabled(_pMain, !flag3);
		}
	}

	private string DeadPromptText(Patient p)
	{
		Rules r = RulesFor(p);
		if (!p.Revivable(r))
		{
			return "Check wounds (DEAD)";
		}
		return "Revive - NO PULSE " + p.ReviveSecondsLeft(r) + "s";
	}

	private string PromptLine(TreatOption o)
	{
		string text = o.Label ?? "";
		if (o.Kind == TreatKind.Cpr && _menuTarget != null && _menuTarget.State == PatientState.Dead)
		{
			text = "Revive " + _menuTarget.ReviveSecondsLeft(RulesFor(_menuTarget)) + "s";
		}
		string text2 = text + ((o.Blocked != null) ? (" - " + ShortBlock(o.Blocked)) : "");
		int num = Math.Max(20, Cfg.PromptMaxChars);
		if (text2.Length > num)
		{
			text2 = text2.Substring(0, num - 1).TrimEnd() + ".";
		}
		return text2;
	}

	private static string ShortBlock(string b)
	{
		if (b.StartsWith("NO ") && b.EndsWith(" LEFT"))
		{
			return b.Replace("CHEST SEAL", "SEAL");
		}
		return b.TrimEnd('.');
	}

	private void FinishProbe()
	{
		int probeKey = _probeKey;
		_probeKey = int.MinValue;
		int num = PickMain();
		if (num == 0)
		{
			Log.Dbg("treat prompt: R, F and " + Cfg.AltControl + " all used by game prompts here, hidden");
			_pKey = probeKey;
			_pMain = 0;
		}
		else
		{
			_pKey = probeKey;
			_pMain = num;
			PSetText(num, _probeText ?? "Treat");
			PShow(num, on: true, "target " + probeKey + ((probeKey == -1) ? " (self)" : ""));
			_waitRelease = false;
		}
	}

	private int PickMain()
	{
		if (!Cfg.HideWhenGameUsesControl || _cR == _cWhistle)
		{
			return _pMainR;
		}
		bool num = N.ControlActionInPrompt(_cR);
		bool flag = _cF == 0 || N.ControlActionInPrompt(_cF);
		if (!num)
		{
			return _pMainR;
		}
		if (!flag && _pMainF != 0)
		{
			return _pMainF;
		}
		if (_pMainAlt != 0 && !N.ControlActionInPrompt(_cAlt))
		{
			return _pMainAlt;
		}
		return 0;
	}

	private bool ListStillValid(int now)
	{
		if (_menuTarget == null)
		{
			return false;
		}
		if (now > _listTimeoutAt)
		{
			return false;
		}
		if (_menuSelf)
		{
			if (N.IsFreeAiming())
			{
				return false;
			}
			if (N.Speed(_player) <= Math.Max(1.5f, Cfg.SelfTreatMaxSpeed))
			{
				return now - _menuTarget.LastHitMs > 1000;
			}
			return false;
		}
		if (!N.Exists(_menuTarget.Ped))
		{
			return false;
		}
		if (_menuTarget.State == PatientState.Dead)
		{
			if (!Cfg.DeadCardIgnoresAim && N.IsFreeAiming())
			{
				return false;
			}
			return Dist(N.Coords(_menuTarget.Ped), N.Coords(_player)) <= Math.Max(Cfg.TreatRange + 0.75f, Cfg.MenuRangeM + 1f);
		}
		if (N.IsFreeAiming())
		{
			return false;
		}
		return Dist(N.Coords(_menuTarget.Ped), N.Coords(_player)) <= Math.Max(Cfg.TreatRange + 0.75f, Cfg.MenuRangeM + 1f);
	}

	private void SetCareTimeout(int now, Patient p, bool self)
	{
		int num = Cfg.ListTimeoutMs;
		if (!self && p != null && p.State == PatientState.Dead)
		{
			num = Math.Max(num, Cfg.DeadExamHoldMs);
		}
		_listTimeoutAt = now + num;
	}

	private int FindPromptTarget(int now)
	{
		if (_hPick == null)
		{
			_hPick = new HTargetPick
			{
				Aiming = N.IsFreeAiming,
				AimedOrLocked = AimedOrLockedPed,
				TrackedHurtPick = TrackedHurtPromptTarget,
				Nearest = (float r, Func<int, bool> pred) => NearestPed(N.Coords(_player), r, (int ped) => ped != _player && pred(ped)),
				Exists = N.Exists,
				IsDead = N.IsDead,
				DownOrOut = (int ped) => IsDowned(ped) || IsOutCold(ped),
				Restrained = IsRestrainedForExam,
				Tracked = (int ped) => Patients.ContainsKey(ped),
				ExamOk = PromptExamineOk,
				Dist = (int ped) => Dist(N.Coords(ped), N.Coords(_player))
			};
		}
		_hPick.AnyPed = Cfg.HAnyPed;
		_hPick.Range = Cfg.TreatRange;
		_hPick.AnyRange = Math.Max(Cfg.TreatRange, Cfg.HAnyPedRange);
		_hPick.ScanMs = Cfg.NearbyScanIntervalMs;
		return _hPick.Pick(now);
	}

	private unsafe int AimedOrLockedPed()
	{
		int num = 0;
		try
		{
			if (!Function.Call<bool>(11998007294941138605uL, new InputArgument[2]
			{
				N.PlayerId(),
				new InputArgument((ulong)(long)(IntPtr)(&num))
			}))
			{
				num = 0;
			}
		}
		catch
		{
			num = 0;
		}
		if (num == 0 || !N.Exists(num) || !N.IsPed(num))
		{
			num = InteractionTargetPed();
		}
		if (num == 0 || num == _player || !N.Exists(num) || !N.IsPed(num) || !N.IsHuman(num))
		{
			return 0;
		}
		return num;
	}

	private int TrackedHurtPromptTarget()
	{
		Vector3 b = N.Coords(_player);
		int num = 0;
		float num2 = Cfg.TreatRange;
		foreach (Patient value in Patients.Values)
		{
			if (!value.IsPlayer && !IsBusy(value) && N.Exists(value.Ped) && (value.State == PatientState.Dead || value.Stabilized || value.Wounds.Count > 0 || IsDowned(value.Ped) || IsOutCold(value.Ped) || IsRestrainedForExam(value.Ped)) && PromptExamineOk(value.Ped))
			{
				float num3 = Dist(N.Coords(value.Ped), b);
				if (num3 < num2)
				{
					num = value.Ped;
					num2 = num3;
				}
			}
		}
		if (num != 0 && Cfg.PosseFirst && !IsPosse(num))
		{
			float num4 = Cfg.TreatRange;
			foreach (Patient value2 in Patients.Values)
			{
				if (!value2.IsPlayer && !IsBusy(value2) && N.Exists(value2.Ped) && value2.Ped != num && (value2.State == PatientState.Dead || value2.Stabilized || value2.Wounds.Count > 0 || IsDowned(value2.Ped) || IsOutCold(value2.Ped) || IsRestrainedForExam(value2.Ped)) && PromptExamineOk(value2.Ped))
				{
					float num5 = Dist(N.Coords(value2.Ped), b);
					if (num5 < num4 && IsPosse(value2.Ped))
					{
						num4 = num5;
						num = value2.Ped;
					}
				}
			}
		}
		return num;
	}

	private bool SelfTreatAllowed(int now)
	{
		return SelfPromptAllowed(now);
	}

	internal bool IsHostage(int ped)
	{
		if (!Cfg.AvoidHostagePeds)
		{
			return false;
		}
		lock (_hostages)
		{
			return _hostages.Contains(ped);
		}
	}

	private void TrySubscribeHostage(int now)
	{
		if (_hostageSubscribed || now < _nextHostageTry)
		{
			return;
		}
		_nextHostageTry = now + 3000;
		try
		{
			if (AppDomain.CurrentDomain.GetData("HostageMod.v1.Subscribe") is Action<Action<string, int, string>> action)
			{
				action(OnHostageEvent);
				_hostageSubscribed = true;
				Log.Info("Hostage mod found: Treat works on its hostages (Hold H); it owns tying.");
			}
		}
		catch (Exception ex)
		{
			_hostageSubscribed = true;
			Log.Error("Hostage bus subscribe failed: " + ex.Message);
		}
	}

	private void OnHostageEvent(string kind, int ped, string detail)
	{
		if (_killed || ped == 0)
		{
			return;
		}
		switch (kind)
		{
		case "captured":
		case "recaptured":
			lock (_hostages)
			{
				if (_hostages.Count < 64)
				{
					_hostages.Add(ped);
				}
				break;
			}
		case "released":
		case "executed":
		case "died":
		case "escaped":
			lock (_hostages)
			{
				_hostages.Remove(ped);
				break;
			}
		}
	}

	private void OnTreatKey()
	{
		if (_action != null)
		{
			CancelAction("cancelled");
		}
		else if (_menuOpen)
		{
			CloseMenu();
		}
		else
		{
			if (_player == 0 || N.IsDead(_player))
			{
				return;
			}
			if (N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player))
			{
				Hint("Get down first.");
				return;
			}
			Patient patient = FindTreatTarget();
			if (patient != null)
			{
				BeginCare(patient, self: false);
				return;
			}
			if (!Patients.TryGetValue(_player, out var value))
			{
				value = new Patient
				{
					Ped = _player,
					IsPlayer = true,
					BleedMult = Cfg.PlayerBleedMult
				};
			}
			BeginCare(value, self: true);
		}
	}

	private void OnSelfTreatKey()
	{
		if (_action != null)
		{
			CancelAction("cancelled");
		}
		else if (_menuOpen)
		{
			CloseMenu();
			PHideAll();
		}
		else
		{
			if (_player == 0 || N.IsDead(_player))
			{
				return;
			}
			if (N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player))
			{
				Hint("Get down first.");
				return;
			}
			OpenSelfList();
			_hudUntil = Now + 1000;
			if (_pReg)
			{
				PHideAll();
				_pKey = -1;
				_pMain = _pMainR;
				PShow(_pMain, on: true);
				_nextPromptScan = 0;
			}
		}
	}

	private Patient FindTreatTarget()
	{
		Vector3 vector = N.Coords(_player);
		Patient patient = null;
		float num = Cfg.TreatRange;
		foreach (Patient value in Patients.Values)
		{
			if (!value.IsPlayer && N.Exists(value.Ped))
			{
				float num2 = Dist(N.Coords(value.Ped), vector);
				if (!(num2 > num) && (value.State == PatientState.Dead || value.Stabilized || value.Wounds.Count > 0 || IsDowned(value.Ped) || N.Health(value.Ped) < N.MaxHealth(value.Ped) || IsRestrainedForExam(value.Ped)) && PromptExamineOk(value.Ped))
				{
					patient = value;
					num = num2;
				}
			}
		}
		if (patient != null)
		{
			return patient;
		}
		int num3 = NearestPed(vector, Cfg.TreatRange, (int ped) => (N.IsDead(ped) || IsDowned(ped) || N.Health(ped) < N.MaxHealth(ped) || IsRestrainedForExam(ped)) && PromptExamineOk(ped));
		if (num3 == 0)
		{
			return null;
		}
		if (Patients.Count >= Cfg.MaxPatients && !Patients.ContainsKey(num3))
		{
			Hint("Too many wounded tracked right now.");
			return null;
		}
		Patient patient2 = Track(num3, isPlayer: false);
		if (patient2 != null && N.IsDead(num3))
		{
			patient2.MarkDead("unknown", byUs: false);
			patient2.DeadSec = R.CprWindowSeconds + 1f;
		}
		return patient2;
	}

	private int NearestPed(Vector3 from, float range, Func<int, bool> pred)
	{
		int result = 0;
		float num = range;
		Ped[] array = PedPool(Now);
		int num2 = 0;
		Ped[] array2 = array;
		foreach (Ped ped in array2)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle != 0 && handle != _player)
			{
				if (++num2 > 400)
				{
					break;
				}
				float num3 = Dist(N.Coords(handle), from);
				if (!(num3 > num) && N.IsHuman(handle) && pred(handle))
				{
					result = handle;
					num = num3;
				}
			}
		}
		return result;
	}

	// Q8 (12 Dec): the H prompt and the H card stay away while another mod's menu is open
	// (Nemesis interrogation / parley / hub, Outfit F2/F3/camp/captive menus).
	// Kill: Wounds.ini [HCheck] HideOtherMenus=false.
	private string OtherMenuWhy099113(int now)
	{
		if (!Cfg.HHideOtherMenus099113)
		{
			return null;
		}
		if (Cfg.HHideCardBus099124)
		{
			try
			{
				if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.CardOpen") is Func<string> card)
				{
					string c = card();
					if (c != null)
					{
						return "Nemesis " + c + " card open";
					}
				}
			}
			catch
			{
			}
		}
		try
		{
			if (NemesisUi.Busy(now))
			{
				return "Nemesis " + NemesisUi.Why + " open";
			}
		}
		catch
		{
		}
		string owner = UiLane.Owner;
		if (!string.IsNullOrEmpty(owner) && !owner.StartsWith("Wounds", StringComparison.Ordinal))
		{
			return owner + " open";
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.MenuOpen") is bool b && b)
			{
				return "Outfit menu open";
			}
		}
		catch
		{
		}
		return null;
	}

	private void BeginCare(Patient target, bool self)
	{
		if (target == null || (!self && target.Ped != 0 && TryTakeToDoctorFromPrompt(target.Ped)))
		{
			return;
		}
		if (!self)
		{
			string busy099113 = OtherMenuWhy099113(Now);
			if (busy099113 != null)
			{
				Log.Info("[HHINT] H ignored: " + busy099113);
				return;
			}
		}
		if (!self)
		{
			try
			{
				EnsureWoundsFromGame(target.Ped);
				if (Patients.TryGetValue(target.Ped, out var value) && value != null && value != target)
				{
					Log.Info("examine: ped " + target.Ped + " uses the kept corpse record, not a blank one");
					target = value;
				}
				else if (target.State == PatientState.Dead && target.Wounds.Count == 0 && target.Cause == "unknown")
				{
					target.RecordLost = true;
				}
			}
			catch (Exception ex)
			{
				OnError("ensure wounds", ex);
			}
		}
		if (!self && target.State == PatientState.Dead)
		{
			target.RecordExam(ExamineNow(target, self));
			OpenMenu(target, self);
			SetCareTimeout(Now, target, self);
		}
		else if (Cfg.SkipExamine)
		{
			target.RecordExam(ExamineNow(target, self));
			OpenMenu(target, self);
		}
		else if (target.ExamFresh)
		{
			target.RecordExam(ExamineNow(target, self));
			OpenMenu(target, self);
		}
		else if (Cfg.HOnePrompt)
		{
			target.RecordExam(ExamineNow(target, self));
			OpenMenu(target, self);
		}
		else
		{
			StartExamine(target, self);
		}
	}

	private string MainKeyName()
	{
		uint num = ((_pMain == _pMainF) ? _cF : ((_pMain == _pMainAlt) ? _cAlt : _cR));
		if (num != _cWhistle)
		{
			if (num != _cContextX)
			{
				if (num != _cContextB)
				{
					if (_pMain != _pMainF)
					{
						if (_pMain != _pMainAlt)
						{
							return Cfg.TreatControl;
						}
						return Cfg.AltControl;
					}
					return Cfg.NextControl;
				}
				return "F";
			}
			return "R";
		}
		return "H";
	}

	private TriageCard ExamineNow(Patient p, bool self)
	{
		UnstampVanillaKoIfNeeded(p);
		int num;
		int num2;
		if (!self && N.Exists(p.Ped))
		{
			num = ((VanillaFistKoNotDead(p.Ped, p) || !N.IsDead(p.Ped)) ? 1 : 0);
			if (num != 0)
			{
				num2 = (IsDowned(p.Ped) ? 1 : 0);
				goto IL_0051;
			}
		}
		else
		{
			num = 0;
		}
		num2 = 0;
		goto IL_0051;
		IL_0051:
		bool downed = (byte)num2 != 0;
		bool knockedOut = p.LeftForDead || VanillaFistKoNotDead(p.Ped, p) || (num != 0 && IsUnresponsive(p.Ped, p));
		TriageCard triageCard = Triage.Examine(p, R, downed, knockedOut, Now);
		LfdTriage(p, triageCard);
		return triageCard;
	}

	private void StartExamine(Patient p, bool self)
	{
		TreatOption item = new TreatOption
		{
			IsExamine = true,
			Label = (self ? "Checking yourself" : "Examining"),
			DurationMs = (self ? Cfg.ExamineSelfMs : Cfg.ExamineMs)
		};
		StartAction(p, self, new List<TreatOption> { item });
	}

	private void OpenMenu(Patient target, bool self)
	{
		_menuTarget = target;
		_menuSelf = self;
		_menuOpen = true;
		_ccOpenAt = 0;
		_cursor = 0;
		if (self)
		{
			ForceSelfMenuTarget();
		}
		RebuildMenu();
		ArmNextIgnoreIfDown();
	}

	private void CloseMenu()
	{
		_menuOpen = false;
		_ccOpenAt = 0;
		PShow(_pMenuNext, on: false, "menu closed");
		PShow(_pMenuUse, on: false, "menu closed");
		if (_mainBlocked && _pMain != 0)
		{
			N.PromptEnabled(_pMain, on: true);
		}
		_mainBlocked = false;
		_menuTarget = null;
		_menuItems.Clear();
		_careSlots.Clear();
		ResetNextHold();
		ResetListHold();
		_nextPromptScan = 0;
		_talkSeenAt = int.MinValue;
		_talkStickTarget = 0;
		_talkHoldBlock = false;
	}

	private void RebuildMenu()
	{
		if (_menuSelf)
		{
			ForceSelfMenuTarget();
		}
		if (_menuTarget == null)
		{
			CloseMenu();
			return;
		}
		_menuItems = Treatment.Options(_menuTarget, _menuSelf, RulesFor(_menuTarget), Sup, Cfg.Durations, Cfg.AllowSelfStabilize, Cfg.SkipExamine ? null : _menuTarget.Examined, onlyRelevant: true);
		try
		{
			CareOptions(_menuItems, _menuTarget, _menuSelf);
		}
		catch (Exception ex)
		{
			Log.Error("care options: " + ex.Message);
		}
		_menuItems = _menuItems.Where((TreatOption o) => o.Blocked == null).Concat(_menuItems.Where((TreatOption o) => o.Blocked != null)).ToList();
		// 0.9.9.116 (#10, Mike 12 Dec 23:37 Q9 "i cant make decisions with this fucking menu"): when something can be done,
		// show only what you can do now - rows you can't (no splints, already stabilised...) are hidden. If nothing can
		// be done, the blocked rows stay so you see why. Kill switch: Wounds.ini [Treat] HideBlockedRows=false.
		if (Cfg.HideBlockedRows099116 && _menuItems.Any((TreatOption o) => o.Blocked == null) && _menuItems.Any((TreatOption o) => o.Blocked != null))
		{
			_menuItems = _menuItems.Where((TreatOption o) => o.Blocked == null).ToList();
		}
		string text = string.Join(" | ", _menuItems.Select((TreatOption o) => o.Label + ((o.Blocked != null) ? (" [" + o.Blocked + "]") : "")));
		if (text != _lastMenuSig)
		{
			_lastMenuSig = text;
			Log.Info("treat menu " + (_menuSelf ? "self" : ("ped " + _menuTarget.Ped)) + ": " + ((_menuItems.Count == 0) ? "(nothing)" : text) + " | supplies: " + Sup.Summary());
			if (_menuItems.Count > 0 && _menuItems.All((TreatOption o) => o.Blocked != null))
			{
				Hint("Can't treat anything: " + string.Join(", ", _menuItems.Select((TreatOption o) => o.Blocked).Distinct()) + (_menuSelf ? "" : (". " + DoctorOptionHint(_menuTarget.Ped))));
			}
			else if (_menuItems.Any((TreatOption o) => o.Blocked != null && (o.Blocked.StartsWith("NEED ") || o.Blocked.StartsWith("NO "))))
			{
				string text2 = string.Join(", ", (from o in _menuItems
					where o.Blocked != null && (o.Blocked.StartsWith("NEED ") || o.Blocked.StartsWith("NO "))
					select o.Label + " (" + o.Blocked + ")").Distinct());
				Hint("Missing supplies: " + text2);
				Log.Info("treat notice: missing supplies shown - " + text2);
			}
		}
		FirstAidRow099120();
		if (!Cfg.SkipExamine && _menuTarget.State != PatientState.Dead)
		{
			_menuItems.Insert((!Cfg.HOnePrompt && _menuItems.Count > 0) ? 1 : 0, new TreatOption
			{
				IsExamine = true,
				Label = ((!Cfg.HOnePrompt) ? (_menuTarget.ExamFresh ? "Examine again" : "Examine again (something changed)") : (_menuSelf ? "Examine yourself" : "Examine")),
				Uses = "hands only",
				DurationMs = (_menuSelf ? Cfg.ExamineSelfMs : Cfg.ExamineMs)
			});
		}
		CardTidyRows099125();
		if (_cursor >= _menuItems.Count)
		{
			_cursor = Math.Max(0, _menuItems.Count - 1);
		}
		HmFarGate();
		SyncCareSlots();
	}

	private bool MenuKey(Keys k)
	{
		if (k == Cfg.MenuUp)
		{
			HmStep(-1, Now);
			return true;
		}
		if (k == Keys.Escape)
		{
			CloseMenu();
			return true;
		}
		if (k == Cfg.MenuDown)
		{
			HmStep(1, Now);
			return true;
		}
		if (k == Cfg.MenuBack)
		{
			CloseMenu();
			return true;
		}
		if (k == Cfg.MenuSelect)
		{
			if (Now - _hmEnterAt >= 250)
			{
				_hmEnterAt = Now;
				Select(_cursor);
			}
			return true;
		}
		if (Cfg.NumberKeysSelect && k >= Keys.D1 && k <= Keys.D9)
		{
			int num = (int)(k - 49);
			if (num < _menuItems.Count)
			{
				Select(num);
			}
			return true;
		}
		return false;
	}

	private void Select(int i)
	{
		if (i < 0 || i >= _menuItems.Count || _menuTarget == null)
		{
			return;
		}
		TreatOption treatOption = _menuItems[i];
		if (treatOption.Blocked != null)
		{
			Log.Info("treat attempt " + (_menuSelf ? "self" : ("ped " + _menuTarget.Ped)) + ": " + treatOption.Label + " -> blocked: " + treatOption.Blocked);
			Hint(treatOption.Blocked.StartsWith("NEED ") ? (char.ToUpperInvariant(treatOption.Blocked[0]) + treatOption.Blocked.Substring(1).ToLowerInvariant() + " (" + treatOption.Label + ").") : (treatOption.Label + ": " + treatOption.Blocked));
			return;
		}
		Log.Info("treat attempt " + (_menuSelf ? "self" : ("ped " + _menuTarget.Ped)) + ": " + treatOption.Label + " -> started");
		Patient menuTarget = _menuTarget;
		bool menuSelf = _menuSelf;
		if (treatOption.IsExamine)
		{
			CloseMenu();
			StartExamine(menuTarget, menuSelf);
		}
		else
		{
			if (PostureTreatGuard(menuTarget, menuSelf))
			{
				return;
			}
			List<TreatOption> list;
			if (treatOption.FirstAid)
			{
				list = FirstAidPlan099120(menuTarget, menuSelf, out string missFa);
				if (list.Count == 0)
				{
					Hint(missFa ?? "Nothing you can treat right now.");
					return;
				}
				Log.Info("[FIRSTAID] " + (menuSelf ? "self" : ("ped " + menuTarget.Ped)) + ": " + string.Join(", ", list.Select((TreatOption o) => o.Label)) + ((missFa != null) ? (" | " + missFa) : ""));
				if (missFa != null)
				{
					Hint(missFa);
				}
				CloseMenu();
				StartAction(menuTarget, menuSelf, list);
				return;
			}
			if (treatOption.Kind == TreatKind.StopBleeding)
			{
				list = Treatment.StopBleedingPlan(menuTarget, R, Sup, Cfg.Durations);
				if (list.Count == 0)
				{
					Hint(Treatment.StopBleedingNeeds(menuTarget, R, Sup));
					return;
				}
			}
			else
			{
				list = new List<TreatOption> { treatOption };
			}
			if (menuSelf && treatOption.Kind == TreatKind.Stabilize)
			{
				treatOption.DurationMs = (int)((float)treatOption.DurationMs * Cfg.SelfStabilizeTimeMult);
			}
			CloseMenu();
			StartAction(menuTarget, menuSelf, list);
		}
	}

	private void StartAction(Patient p, bool self, List<TreatOption> queue)
	{
		if (self && !Patients.ContainsKey(_player))
		{
			Patient patient = Track(_player, isPlayer: true);
			if (patient != null)
			{
				patient.Wounds.AddRange(p.Wounds);
				p = patient;
			}
		}
		string text = (self ? Cfg.TreatSelfDict : Cfg.TreatOtherDict);
		string defAnim = (self ? Cfg.TreatSelfAnim : Cfg.TreatOtherAnim);
		if (!N.AnimDictExists(text))
		{
			text = (self ? Cfg.TreatSelfDictFallback : Cfg.TreatOtherDictFallback);
			defAnim = (self ? Cfg.TreatSelfAnimFallback : Cfg.TreatOtherAnimFallback);
		}
		if (queue.Count > 0 && queue[0].IsExamine && !string.IsNullOrEmpty(Cfg.ExamineDict) && N.AnimDictExists(Cfg.ExamineDict))
		{
			text = Cfg.ExamineDict;
			defAnim = Cfg.ExamineAnim;
		}
		if (!N.AnimDictExists(text))
		{
			Log.Info("No treatment anim dict found; treating without animation.");
			text = null;
		}
		if (!self && Cfg.ExamineCarriedNoAnim && text != null && PedIsCarried(p.Ped))
		{
			Log.Info("care on carried ped " + p.Ped + ": no animation (keeps the vanilla carry)");
			text = null;
		}
		int now = Now;
		_action = new ActionRun
		{
			P = p,
			Self = self,
			Queue = queue,
			Index = 0,
			StartPos = N.Coords(_player),
			DefDict = text,
			DefAnim = defAnim,
			AnimDeadline = now + 1500
		};
		BeginStep(now);
		if (!self && N.Exists(p.Ped) && !N.IsDead(p.Ped) && !IsHostage(p.Ped))
		{
			N.BlockEvents(p.Ped, on: true);
		}
	}

	private void BeginStep(int now)
	{
		ActionRun action = _action;
		TreatOption current = action.Current;
		action.StepStart = now;
		action.StepEnds = now + Math.Max(500, current.DurationMs);
		try
		{
			SetStepAnim(action, now);
		}
		catch (Exception ex)
		{
			Log.Error("care anim: " + ex.Message);
		}
	}

	private void UpdateAction(int now)
	{
		ActionRun action = _action;
		if (action == null)
		{
			return;
		}
		if (_player == 0 || N.IsDead(_player) || N.IsRagdoll(_player))
		{
			CancelAction("interrupted");
			return;
		}
		try
		{
			if (HealCancelCheck(action, now))
			{
				return;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("healcancel: " + ex.Message);
		}
		if (!N.Exists(action.P.Ped))
		{
			CancelAction("he's gone");
			return;
		}
		if (Dist(N.Coords(_player), action.StartPos) > Cfg.CancelMoveDistance && (action.Current == null || (action.Current.Kind != TreatKind.Stimulant && !DoctorDrug.Is(action.Current.Kind))))
		{
			CancelAction("you moved");
			return;
		}
		if (!action.Self && Dist(N.Coords(action.P.Ped), N.Coords(_player)) > Cfg.TreatRange + 1f)
		{
			CancelAction("too far from him");
			return;
		}
		StepAnimTick(action, now);
		if (now < action.StepEnds)
		{
			return;
		}
		TreatOption current = action.Current;
		if (current.IsExamine)
		{
			TriageCard triageCard = ExamineNow(action.P, action.Self);
			action.P.RecordExam(triageCard);
			Log.Dbg("exam " + (action.Self ? "self" : ("ped " + action.P.Ped)) + ": " + string.Join(" / ", triageCard.Lines()));
			Hint("Triage " + triageCard.Color.ToString().ToUpperInvariant() + ": " + triageCard.Outlook);
			Patient p = action.P;
			bool self = action.Self;
			FinishAction();
			OpenMenu(p, self);
			_listTimeoutAt = now + Cfg.ListTimeoutMs;
			if (!self && p.State == PatientState.Dead)
			{
				_listTimeoutAt = now + Math.Max(Cfg.ListTimeoutMs, Cfg.DeadExamHoldMs);
			}
			return;
		}
		// 0.9.9.115 (#18, Mike 12 Dec 21:46: bandages used on a lawman already dead): if he died during the treatment,
		// stop and use nothing. Kill switch: Wounds.ini [Treat] NoTreatCorpse=false.
		// 0.9.9.125 (Mike 14 Dec 01:55 "none of the last 30 CPRs worked"): CPR runs as step kind Cpr on a dead man, so the
		// guard cancelled every CPR 8 s in. Revive steps (Cpr, Revive) are never "treating a corpse".
		if (Cfg.NoTreatCorpse099115 && !action.Self && current.Kind != TreatKind.Revive && current.Kind != TreatKind.Cpr && (action.P.State == PatientState.Dead || !N.Exists(action.P.Ped) || N.IsDead(action.P.Ped)))
		{
			Log.Info("[NOCORPSE] ped " + action.P.Ped + " died before " + current.Kind.ToString() + " - nothing used");
			CancelAction("he's dead - nothing used");
			return;
		}
		TreatKind? treatKind = Supplies.Need(current.Kind);
		int num = (treatKind.HasValue ? Sup.Own(treatKind.Value) : 0);
		int num2 = (treatKind.HasValue ? Sup.Satchel(treatKind.Value) : 0);
		Dictionary<Wound, TreatSnap> before = null;
		try
		{
			before = SnapTreat(action.P);
		}
		catch
		{
		}
		string text = ((current.Kind == TreatKind.Stimulant || current.Kind == TreatKind.Revive || DoctorDrug.Is(current.Kind)) ? ApplyCare(action.P, current, action.Self) : Treatment.Apply(action.P, current, R, Sup));
		try
		{
			DressAfterTreat(action.P, before);
		}
		catch (Exception ex2)
		{
			Log.Error("props: " + ex2.Message);
		}
		Log.Info("treat done " + (action.Self ? "self" : ("ped " + action.P.Ped)) + ": " + current.Kind.ToString() + ((current.Target != null) ? (" on " + current.Target.Label) : "") + " -> " + text + (treatKind.HasValue ? (" | " + treatKind.Value.ToString() + " own " + num + "->" + Sup.Own(treatKind.Value) + ", satchel " + num2 + "->" + Sup.Satchel(treatKind.Value)) : ""));
		SaveSupplies();
		Raise("treated", action.P, current.Kind.ToString() + ":" + ((current.Target != null) ? current.Target.Label : ""), _player);
		if (current.Kind == TreatKind.Stabilize && action.P.Stabilized)
		{
			OnStabilized(action.P, action.Self ? "self" : "player");
		}
		if (current.Kind == TreatKind.Cpr && action.P.State == PatientState.Alive)
		{
			DoRevive(action.P);
		}
		Hint(text);
		action.Index++;
		if (action.Current == null)
		{
			FinishAction();
			return;
		}
		while (action.Current != null && !Sup.HasFor(action.Current.Kind))
		{
			Hint("Out of " + action.Current.Kind.ToString().ToLowerInvariant() + "s.");
			action.Index++;
		}
		if (action.Current == null)
		{
			FinishAction();
		}
		else
		{
			BeginStep(now);
		}
	}

	private void FinishAction()
	{
		ActionRun action = _action;
		_action = null;
		if (action == null)
		{
			return;
		}
		try
		{
			if (action.P != null)
			{
				action.P.LastCareMs = Now;
			}
		}
		catch
		{
		}
		try
		{
			if (action.Dict != null && action.AnimStarted && N.Exists(_player))
			{
				N.StopAnim(_player, action.Dict, action.Anim);
			}
		}
		catch
		{
		}
		try
		{
			StopPatientAnim(action);
			if (action.Dict != null)
			{
				action.Dicts.Add(action.Dict);
			}
			foreach (string dict in action.Dicts)
			{
				N.RemoveAnimDict(dict);
			}
		}
		catch
		{
		}
		try
		{
			if (!action.Self && N.Exists(action.P.Ped) && !N.IsDead(action.P.Ped) && !action.P.Stabilized && !IsHostage(action.P.Ped))
			{
				N.BlockEvents(action.P.Ped, on: false);
			}
		}
		catch
		{
		}
	}

	private void CancelAction(string why)
	{
		if (_action != null)
		{
			if (why != null)
			{
				Hint("Treatment stopped: " + why + ".");
			}
			FinishAction();
		}
	}

	private void OnStabilized(Patient p, string by)
	{
		p.Stabilized = true;
		if (Cfg.FieldHintNeedsDoctor && p.IsPlayer && HasOrganWounds(p))
		{
			Hint("That'll hold. An organ still needs a doctor.");
		}
		foreach (Wound wound in p.Wounds)
		{
			wound.Stabilized = true;
		}
		p.StabilizedAtMs = Now;
		p.NextKoMs = 0;
		if (!p.IsPlayer && N.Exists(p.Ped) && !N.IsDead(p.Ped))
		{
			if (Cfg.PauseWritheOnStabilize)
			{
				N.PauseWritheBleedout(p.Ped, on: true);
				p.PausedWrithe = true;
			}
			if (Cfg.StabilizeHealthFraction > 0f)
			{
				int num = N.MaxHealth(p.Ped);
				int num2 = N.Health(p.Ped);
				int num3 = (int)((float)num * Cfg.StabilizeHealthFraction);
				if (num2 > 0 && num3 > num2)
				{
					N.SetHealth(p.Ped, num3, 0);
				}
			}
			if (!IsHostage(p.Ped))
			{
				N.BlockEvents(p.Ped, on: true);
				if (Cfg.StabilizedBehavior == "limp")
				{
					if (!N.IsHogtied(p.Ped))
					{
						N.ClearTasks(p.Ped);
						N.Wander(p.Ped);
					}
					p.NextKoMs = -1;
				}
				else if (!N.IsHogtied(p.Ped) && !IsDowned(p.Ped))
				{
					N.KnockedOut(p.Ped, permanently: false);
				}
			}
			else
			{
				p.NextKoMs = -1;
			}
		}
		Raise("stabilized", p, by, _player);
		if (!p.IsPlayer && by == "player" && Cfg.HonorOnSave)
		{
			Raise("saved", p, "honor=1", _player);
		}
	}

	private void DoRevive(Patient p)
	{
		int ped = p.Ped;
		N.Resurrect(ped);
		N.ReviveInjured(ped);
		int num = Math.Max(100, N.MaxHealth(ped));
		N.SetHealth(ped, Math.Max(1, (int)((float)num * Cfg.ReviveHealthFraction)), 0);
		if (!IsHostage(ped))
		{
			N.ClearTasksNow(ped);
			N.KnockedOut(ped, permanently: false);
			N.BlockEvents(ped, on: true);
		}
		p.ReviveVerifyAt = Now + 1500;
		p.DeathBlocked = false;
		Log.Info("ped " + ped + " revived by CPR.");
		Raise("revived", p, "cpr", _player);
		if (Cfg.HonorOnSave)
		{
			Raise("saved", p, "honor=1", _player);
		}
	}

	private void OnHogtieKey()
	{
		if (!Cfg.HogtieEnabled || _player == 0 || N.IsDead(_player) || N.IsOnMount(_player))
		{
			return;
		}
		if (_hogties.Count >= 4)
		{
			Hint("Wait a second.");
			return;
		}
		Vector3 vector = N.Coords(_player);
		int target = 0;
		float num = Cfg.HogtieRange;
		foreach (Patient value2 in Patients.Values)
		{
			if (!value2.IsPlayer && value2.State != PatientState.Dead && N.Exists(value2.Ped))
			{
				float num2 = Dist(N.Coords(value2.Ped), vector);
				if (num2 < num && IsDowned(value2.Ped) && !N.IsHogtied(value2.Ped))
				{
					target = value2.Ped;
					num = num2;
				}
			}
		}
		if (target == 0)
		{
			target = NearestPed(vector, Cfg.HogtieRange, (int ped) => !N.IsDead(ped) && IsDowned(ped) && !N.IsHogtied(ped));
		}
		if (target == 0)
		{
			Hint("Nobody down close enough to tie.");
		}
		else if (IsHostage(target))
		{
			Hint("The hostage mod owns tying him.");
		}
		else
		{
			if (N.IsBeingHogtied(target) || _hogties.Any((HogtieJob h) => h.Ped == target))
			{
				return;
			}
			if (N.IsMissionEntity(target) && !N.BelongsToThisScript(target))
			{
				Hint("Can't tie him (a mission or another mod owns him).");
				return;
			}
			HogtieJob hogtieJob = new HogtieJob
			{
				Ped = target,
				VerifyAt = Now + Cfg.HogtieVerifyMs
			};
			if (Cfg.HogtiePausesWrithe)
			{
				N.PauseWritheBleedout(target, on: true);
				hogtieJob.PausedByUs = true;
			}
			N.ClearTasksNow(target);
			N.KnockOutAndHogtie(target);
			_hogties.Add(hogtieJob);
			if (!Patients.ContainsKey(target))
			{
				Track(target, isPlayer: false);
			}
			if (Patients.TryGetValue(target, out var value) && hogtieJob.PausedByUs)
			{
				value.PausedWrithe = true;
			}
			Log.Info("hogtie: started on ped " + target);
		}
	}

	private void UpdateHogties(int now)
	{
		for (int num = _hogties.Count - 1; num >= 0; num--)
		{
			HogtieJob hogtieJob = _hogties[num];
			if (now >= hogtieJob.VerifyAt)
			{
				try
				{
					if (!N.Exists(hogtieJob.Ped) || N.IsDead(hogtieJob.Ped))
					{
						_hogties.RemoveAt(num);
					}
					else if (N.IsHogtied(hogtieJob.Ped))
					{
						if (Cfg.HogtieNeverEscapes)
						{
							N.SetHogtieEscapeTimer(hogtieJob.Ped, -1f);
						}
						_hogties.RemoveAt(num);
						Patient value;
						bool flag = Patients.TryGetValue(hogtieJob.Ped, out value) && value.TotalBleed(R) > 0.0001f;
						Hint(flag ? "Hogtied. He's still bleeding." : "Hogtied.");
						Log.Info("hogtie: ped " + hogtieJob.Ped + " tied.");
					}
					else if (hogtieJob.Retries < 1 && !N.IsFatallyInjured(hogtieJob.Ped))
					{
						hogtieJob.Retries++;
						hogtieJob.VerifyAt = now + Cfg.HogtieVerifyMs;
						N.ClearTasksNow(hogtieJob.Ped);
						N.KnockOutAndHogtie(hogtieJob.Ped);
						Log.Info("hogtie: ped " + hogtieJob.Ped + " didn't stick, retrying once.");
					}
					else
					{
						_hogties.RemoveAt(num);
						AbortHogtie(hogtieJob, hint: true);
					}
				}
				catch (Exception ex)
				{
					_hogties.RemoveAt(num);
					OnError("hogtie", ex);
				}
			}
		}
	}

	private void AbortHogtie(HogtieJob h, bool hint)
	{
		Patients.TryGetValue(h.Ped, out var value);
		if (h.PausedByUs && N.Exists(h.Ped) && !N.IsDead(h.Ped) && (value == null || !value.Stabilized))
		{
			N.PauseWritheBleedout(h.Ped, on: false);
			if (value != null)
			{
				value.PausedWrithe = false;
			}
		}
		Log.Info("hogtie: ped " + h.Ped + " failed twice, released clean (PDOR or another mod may own his state).");
		if (hint)
		{
			Hint("Couldn't tie him. Try the lasso.");
		}
	}

	private void DrawUi(int now)
	{
		Gfx.Begin();
		if (OverlayBlocked(now))
		{
			return;
		}
		if (_action != null)
		{
			DrawProgress(now);
		}
		if (_menuOpen)
		{
			DrawMenuBig();
		}
		else
		{
			try
			{
				DrawShopMenu(now);
			}
			catch (Exception ex)
			{
				Log.Error("shop draw: " + ex.Message);
			}
			try
			{
				DrawHHint();
			}
			catch (Exception ex2)
			{
				Log.Error("h hint draw: " + ex2.Message);
			}
		}
		bool flag = (_menuOpen && _menuSelf) || (_action != null && _action.Self);
		if (!_menuOpen)
		{
			DrawPulse();
		}
		if (_hudOpen || flag || now < _hudUntil)
		{
			if (!_menuOpen || !_menuSelf)
			{
				DrawHud();
			}
		}
		else if (!Cfg.UsePrompts && !_menuOpen && _action == null && _nearPatient != null && Cfg.ShowHints)
		{
			KeyCombo treatKey = Cfg.TreatKey;
			string text = treatKey.ToString();
			object obj;
			if (!Cfg.HogtieEnabled)
			{
				obj = "";
			}
			else
			{
				treatKey = Cfg.HogtieKey;
				obj = treatKey.ToString() + ": hogtie";
			}
			UiText.Draw(text + ": treat   " + (string)obj, 0.42f, 0.9f, 0.3f, 230, 220, 200, 220);
		}
	}

	private void DrawProgress(int now)
	{
		ActionRun action = _action;
		TreatOption current = action.Current;
		if (current != null)
		{
			float num = Math.Min(1f, (float)(now - action.StepStart) / (float)Math.Max(1, action.StepEnds - action.StepStart));
			float num2 = 0.38f;
			float num3 = 0.84f;
			float num4 = 0.24f;
			Gfx.Rect(num2, num3, num4, 0.05f, 0, 0, 0, 170);
			Gfx.Rect(num2 + 0.004f, num3 + 0.034f, (num4 - 0.008f) * num, 0.008f, 170, 30, 30, 230);
			string text = ((action.Queue.Count > 1) ? ("  (" + (action.Index + 1) + "/" + action.Queue.Count + ")") : "");
			UiText.Draw(current.Label + text, num2 + 0.006f, num3 + 0.004f, 0.3f, 255, 255, 255, 255);
		}
	}

	private void DrawMenu()
	{
		Patient menuTarget = _menuTarget;
		if (menuTarget == null)
		{
			return;
		}
		float num = 0.03f;
		float num2 = 0.16f;
		float num3 = 0.36f;
		float num4 = 0.028f;
		List<string> list = new List<string>();
		string text = (_menuSelf ? "Yourself" : ((menuTarget.State == PatientState.Dead) ? menuTarget.DeadHeadline(RulesFor(menuTarget)) : (menuTarget.Stabilized ? "Stabilized man" : "Wounded man")));
		TriageCard card = menuTarget.Card;
		TriageColor color = TriageColor.Green;
		string text2 = null;
		if (!_menuSelf && menuTarget.State == PatientState.Dead)
		{
			text2 = Triage.DeadOutlook(menuTarget, RulesFor(menuTarget), out color);
		}
		if (card != null && !Cfg.SkipExamine)
		{
			int num5 = Math.Max(0, (Now - card.AtMs) / 1000);
			list.Add(text + "   examined " + ((num5 < 2) ? "just now" : (num5 + "s ago")) + (menuTarget.ExamFresh ? "" : "   (something changed, examine again)"));
			foreach (string item in card.Lines().Take(12))
			{
				list.Add((text2 != null && list.Count == 1) ? ((color == TriageColor.Black) ? text2 : ("Triage: RED   " + text2)) : item);
			}
		}
		else
		{
			list.Add(text + "   blood " + (int)menuTarget.Blood + "%   bleeding " + menuTarget.TotalBleed(R).ToString("0.00") + "/s");
			foreach (Wound item2 in menuTarget.Wounds.Take(8))
			{
				list.Add("  - " + WoundLine(item2));
			}
			if (menuTarget.Wounds.Count == 0)
			{
				list.Add("  (no wounds seen)");
			}
		}
		int count = list.Count;
		if (!Cfg.MenuOptionList && Cfg.UsePrompts)
		{
			int num6 = count + 1;
			Gfx.Rect(num, num2, num3, num4 * (float)num6 + 0.01f, 0, 0, 0, 175);
			for (int i = 0; i < count; i++)
			{
				int r = ((i == 0) ? 230 : 210);
				int g = ((i == 0) ? 200 : 210);
				int b = ((i == 0) ? 140 : 210);
				if (i == 1 && card != null && !Cfg.SkipExamine)
				{
					TriageRgb(card.Color, out r, out g, out b);
				}
				if (text2 != null && i <= 1)
				{
					TriageRgb(color, out r, out g, out b);
				}
				UiText.Draw(list[i], num + 0.008f, num2 + num4 * (float)i + 0.004f, (i <= 1) ? 0.31f : 0.26f, r, g, b, 255);
			}
			UiText.Draw(Sup.Summary(), num + 0.008f, num2 + num4 * (float)count + 0.004f, 0.24f, 180, 200, 180, 255);
			return;
		}
		int num7 = count + Math.Max(1, _menuItems.Count) + 2;
		Gfx.Rect(num, num2, num3, num4 * (float)num7 + 0.01f, 0, 0, 0, 175);
		for (int j = 0; j < count; j++)
		{
			int r2 = ((j == 0) ? 230 : 210);
			int g2 = ((j == 0) ? 200 : 210);
			int b2 = ((j == 0) ? 140 : 210);
			if (j == 1 && card != null && !Cfg.SkipExamine)
			{
				TriageRgb(card.Color, out r2, out g2, out b2);
			}
			UiText.Draw(list[j], num + 0.008f, num2 + num4 * (float)j + 0.004f, (j <= 1) ? 0.31f : 0.26f, r2, g2, b2, 255);
		}
		if (_menuItems.Count == 0)
		{
			UiText.Draw("Nothing to do.", num + 0.008f, num2 + num4 * (float)count + 0.004f, 0.3f, 200, 200, 200, 255);
		}
		for (int k = 0; k < _menuItems.Count; k++)
		{
			float num8 = num2 + num4 * (float)(count + k) + 0.004f;
			TreatOption treatOption = _menuItems[k];
			if (k == _cursor)
			{
				Gfx.Rect(num + 0.003f, num8 - 0.002f, num3 - 0.006f, num4 - 0.002f, 150, 30, 30, 200);
			}
			string text3 = ((k < 9) ? (k + 1).ToString() : "-");
			int num9 = ((treatOption.Blocked != null) ? 140 : 255);
			UiText.Draw(text3 + "  " + treatOption.Label + ((treatOption.Uses != null) ? ("   [" + treatOption.Uses + "]") : "") + ((treatOption.Blocked != null) ? ("  (" + treatOption.Blocked + ")") : ""), num + 0.008f, num8, 0.27f, num9, num9, num9, 255);
		}
		UiText.Draw(Sup.Summary(), num + 0.008f, num2 + num4 * (float)(count + Math.Max(1, _menuItems.Count)) + 0.004f, 0.24f, 180, 200, 180, 255);
		UiText.Draw(Cfg.UsePrompts ? ("Tap " + MainKeyName() + ": next   hold " + MainKeyName() + ": do it   walk away: close") : (Cfg.MenuUp.ToString() + "/" + Cfg.MenuDown.ToString() + " move, " + Cfg.MenuSelect.ToString() + " select, " + Cfg.MenuBack.ToString() + " close"), num + 0.008f, num2 + num4 * (float)(num7 - 1) + 0.004f, 0.24f, 170, 170, 170, 255);
	}

	private static void TriageRgb(TriageColor c, out int r, out int g, out int b)
	{
		switch (c)
		{
		case TriageColor.Green:
			r = 90;
			g = 210;
			b = 90;
			break;
		case TriageColor.Yellow:
			r = 235;
			g = 205;
			b = 60;
			break;
		case TriageColor.Red:
			r = 235;
			g = 60;
			b = 50;
			break;
		default:
			r = 150;
			g = 150;
			b = 150;
			break;
		}
	}

	private string WoundLine(Wound w)
	{
		List<string> list = new List<string>();
		float num = w.Bleed(R);
		if (num > 0.0001f)
		{
			list.Add("bleeding " + num.ToString("0.00") + "/s");
		}
		if (w.Tourniquet)
		{
			list.Add(w.LimbLost ? "tourniquet, limb dead" : "tourniquet");
		}
		if (w.Bandaged)
		{
			list.Add("bandaged");
		}
		if (w.Sealed)
		{
			list.Add("sealed");
		}
		if (w.Splinted)
		{
			list.Add("splinted");
		}
		if (w.Infected && !w.Disinfected)
		{
			list.Add("INFECTED");
		}
		if (w.Stabilized)
		{
			list.Add("stable");
		}
		WoundRule woundRule = R.R(w.Type);
		if (woundRule.DeathSeconds > 0f && (w.Type != WoundType.Lung || !w.Sealed))
		{
			list.Add("dies in " + Math.Max(0, (int)(woundRule.DeathSeconds - w.TimerSec)) + "s");
		}
		if (woundRule.DeathGameHours > 0f && (!R.GutStabilizeCures || !w.Stabilized))
		{
			list.Add("dies in " + Math.Max(0f, woundRule.DeathGameHours - w.GameMin / 60f).ToString("0.0") + " game h");
		}
		return w.Label + ((list.Count > 0) ? ("  [" + string.Join(", ", list) + "]") : "");
	}

	private void DrawHud()
	{
		Patients.TryGetValue(_player, out var value);
		float num = 0.72f;
		float num2 = 0.2f;
		float w = 0.26f;
		float num3 = 0.027f;
		List<string> list = new List<string>();
		if (value == null || value.Wounds.Count == 0)
		{
			list.Add(Cfg.HudShowBlood ? "No wounds.   blood 100%" : "No wounds.");
		}
		else
		{
			list.Add(Cfg.HudShowBlood ? ("Blood " + (int)value.Blood + "%   bleeding " + value.TotalBleed(R).ToString("0.00") + "/s" + (value.InShock(R) ? "   SHOCK" : "")) : (PlayerFeel(value) ?? "Hurt"));
			foreach (Wound item in value.Wounds.Take(10))
			{
				list.Add(WoundLine(item));
			}
		}
		list.Add(Sup.Summary());
		Gfx.Rect(num, num2, w, num3 * (float)list.Count + 0.01f, 0, 0, 0, 160);
		for (int i = 0; i < list.Count; i++)
		{
			UiText.Draw(list[i], num + 0.006f, num2 + num3 * (float)i + 0.004f, (i == 0) ? 0.3f : 0.25f, 235, 225, 210, 255);
		}
	}

	private static bool PedInMelee(int ped)
	{
		try
		{
			return Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { ped });
		}
		catch
		{
			return false;
		}
	}

	private static uint EntityModel(int e)
	{
		try
		{
			return Function.Call<uint>(15741956411112870757uL, new InputArgument[1] { e });
		}
		catch
		{
			return 0u;
		}
	}

	private static bool IsGunWeapon(uint w)
	{
		if (w == 0 || w == 2725352035u)
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(8096313897301948765uL, new InputArgument[1] { w }) || N.IsProjectileWeapon(w);
		}
		catch
		{
			return N.IsProjectileWeapon(w);
		}
	}

	private static int SatchelCountRaw(uint item)
	{
		try
		{
			return Function.Call<int>(16683567631077702622uL, new InputArgument[3] { 1, item, false });
		}
		catch
		{
			return 0;
		}
	}

	private static bool SatchelRemoveRaw(uint item)
	{
		try
		{
			return Function.Call<bool>(12976432436848844238uL, new InputArgument[4]
			{
				1,
				item,
				1,
				CaliberTable.Joaat("REMOVE_REASON_USED")
			});
		}
		catch
		{
			return false;
		}
	}

	private static Vec3 CamDir(out Vec3 origin)
	{
		Vector3 vector = Function.Call<Vector3>(6436523614448146798uL, Array.Empty<InputArgument>());
		Vector3 vector2 = Function.Call<Vector3>(167427812476147622uL, new InputArgument[1] { 2 });
		origin = new Vec3(vector.X, vector.Y, vector.Z);
		double num = (double)vector2.X * Math.PI / 180.0;
		double num2 = (double)vector2.Z * Math.PI / 180.0;
		double num3 = Math.Cos(num);
		return new Vec3((float)((0.0 - Math.Sin(num2)) * num3), (float)(Math.Cos(num2) * num3), (float)Math.Sin(num)).Normalized;
	}

	private void DupeLethalKill(Patient p, int victim, float dmg)
	{
		if (p != null && !p.IsPlayer && p.State != PatientState.Dead && Cfg.Org.HeartShotKills && N.Exists(victim) && !N.IsDead(victim))
		{
			Wound wound = p.Wounds.FirstOrDefault((Wound x) => x.AgeSec < 2f && ((x.Type == WoundType.Heart && DelayedLethalRule0958.HeartKillsAtOnce(DelayedLethalRule0958.Enabled, heartShotKills: true)) || (x.Type == WoundType.Head && (string.IsNullOrEmpty(x.TrackText) || x.TrackText.IndexOf("brain", StringComparison.OrdinalIgnoreCase) >= 0))));
			if (wound != null)
			{
				string cause = ((wound.Type == WoundType.Heart) ? "heart destroyed (gunshot through the heart)" : "brain destroyed (gunshot through the brain)");
				Log.Info("dedupe: ped " + victim + " same bullet (dmg " + dmg.ToString("0.0") + ") went through the " + ((wound.Type == WoundType.Heart) ? "heart" : "brain") + " - lethal hit kept, dies now");
				Kill(p, cause);
			}
		}
	}

	private bool IsDuplicateHit(int victim, uint weapon, float dmg)
	{
		int now = Now;
		if (_lastHitWeapon.TryGetValue(victim, out var value) && value.Key == weapon && now - value.Value < Cfg.DedupeMs)
		{
			Log.Dbg("dedupe: ped " + victim + " weapon 0x" + weapon.ToString("X8") + " hit again after " + (now - value.Value) + "ms (dmg " + dmg.ToString("0.0") + "): same bullet, ignored");
			return true;
		}
		_lastHitWeapon[victim] = new KeyValuePair<uint, int>(weapon, now);
		if (_lastHitWeapon.Count > 128)
		{
			_lastHitWeapon.Clear();
		}
		return false;
	}

	private bool IsGunBlow(int victim, int damager, uint weapon, out string why)
	{
		why = null;
		if (!Cfg.DetectGunBlows || damager == 0 || damager == victim || !N.Exists(damager) || !N.IsPed(damager))
		{
			return false;
		}
		float num = Dist(N.Coords(damager), N.Coords(victim));
		if (num > Cfg.GunBlowRange)
		{
			return false;
		}
		if (HasShotEvidence(damager))
		{
			return false;
		}
		bool flag = PedInMelee(damager) || N.InMelee(damager) || N.Grappler(victim) == damager;
		why = "gun blow: " + num.ToString("0.0") + "m, " + (flag ? "melee/grapple" : "in range, not shooting") + ", not shooting";
		return true;
	}

	private bool PlayerAimEntry(HitInput hit, int damager)
	{
		if (!Cfg.UseAimRay || damager != _player || Now - _lastShotMs > 400)
		{
			return false;
		}
		try
		{
			Vec3 origin;
			Vec3 vec = CamDir(out origin);
			if (Anatomy.RayEntry(hit.Bones, origin, vec, out var entry))
			{
				hit.Impact = entry;
				hit.Shooter = entry - vec * 3f;
				return true;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("aim ray: " + ex.Message);
		}
		return false;
	}

	private HitRec RecordHit(int victim, uint weapon, bool blunt, Patient p, CaliberProfile prof, IEnumerable<Wound> added, string summary)
	{
		HitRec hitRec = new HitRec
		{
			Ped = victim,
			Model = EntityModel(victim),
			Ms = Now,
			Time = DateTime.Now,
			Weapon = weapon,
			Blunt = blunt,
			P = p,
			Profile = prof,
			Summary = summary
		};
		if (added != null)
		{
			hitRec.Added.AddRange(added);
		}
		_hitLog.Add(hitRec);
		while (_hitLog.Count > 64)
		{
			_hitLog.RemoveAt(0);
		}
		return hitRec;
	}

	private void BlowCountsCheck(int victim)
	{
		uint num = 0u;
		try
		{
			num = EntityModel(victim);
		}
		catch
		{
		}
		_blowSeen.TryGetValue(victim, out var value);
		string text = BlowLedger.ResetWhy(value, num, Now, Cfg.BluntHeadBlowForgetSec * 1000);
		if (text != null)
		{
			_headBlows.TryGetValue(victim, out var value2);
			_koBlows.TryGetValue(victim, out var value3);
			if (value2 > 0 || value3 > 0 || _fist.ContainsKey(victim) || _koBodyBlows.ContainsKey(victim))
			{
				Log.Info("[BLOWS] ped " + victim + " blow counts reset: " + text + " (was " + value2 + " head blows total, " + value3 + " since he woke)");
			}
			BlowCountsForget(victim);
		}
		if (value == null)
		{
			value = new BlowLedger.Seen();
			if (_blowSeen.Count > 400)
			{
				_blowSeen.Clear();
			}
			_blowSeen[victim] = value;
		}
		value.Model = ((num != 0) ? num : value.Model);
		value.LastMs = ((Now == 0) ? 1 : Now);
	}

	private void BlowCountsForget(int ped)
	{
		KoOrdersForget(ped);
		_headBlows.Remove(ped);
		_koBlows.Remove(ped);
		_koBodyBlows.Remove(ped);
		_fist.Remove(ped);
	}

	private void KoCountsReset(int ped, bool keepFist = false, bool wake = false)
	{
		_koBlows.Remove(ped);
		_koBodyBlows.Remove(ped);
		if (!keepFist)
		{
			if (wake && Cfg.Fist.Enabled && _fist.TryGetValue(ped, out var value))
			{
				FistDaze.Wake(Cfg.Fist, value, Now);
			}
			else
			{
				_fist.Remove(ped);
			}
		}
	}

	private FistHit FistGeometry(int victim, int damager, float dmg, bool headOrNeck, bool limb)
	{
		FistHit fistHit = default(FistHit);
		fistHit.Damage = dmg;
		fistHit.HeadOrNeckBone = headOrNeck;
		fistHit.Limb = limb;
		fistHit.FrontCos = 1f;
		FistHit h = fistHit;
		h.Adrenaline = Adrenaline0988(victim, damager);
		try
		{
			if (damager == 0 || damager == victim || !N.Exists(damager) || !N.IsPed(damager))
			{
				return h;
			}
			Vector3 b = N.BoneCoords(victim, 21030);
			Vector3 vector = N.BoneCoords(damager, 22798);
			Vector3 vector2 = N.BoneCoords(damager, 34606);
			if (b.X == 0f && b.Y == 0f && b.Z == 0f)
			{
				return h;
			}
			bool flag = vector.X != 0f || vector.Y != 0f || vector.Z != 0f;
			bool flag2 = vector2.X != 0f || vector2.Y != 0f || vector2.Z != 0f;
			if (!flag && !flag2)
			{
				return h;
			}
			Vector3 vector3 = vector;
			float num = (flag ? Dist(vector, b) : float.MaxValue);
			float num2 = (flag2 ? Dist(vector2, b) : float.MaxValue);
			if (num2 < num)
			{
				vector3 = vector2;
			}
			h.FistKnown = true;
			h.FistDistM = Math.Min(num, num2);
			h.FistDz = vector3.Z - b.Z;
			UpperRead(damager, num2 < num, ref h);
			Vector3 vector4 = N.Coords(victim);
			Vector3 vector5 = N.Coords(damager);
			float num3 = vector5.X - vector4.X;
			float num4 = vector5.Y - vector4.Y;
			float num5 = (float)Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 > 0.01f)
			{
				float num6 = ENTITY.GET_ENTITY_HEADING(victim) * (float)Math.PI / 180f;
				h.FrontCos = num3 / num5 * (0f - (float)Math.Sin(num6)) + num4 / num5 * (float)Math.Cos(num6);
			}
			if (Cfg.Fist.Placement && !headOrNeck && !limb)
			{
				BodyRead0988(victim, damager, vector, vector2, ref h);
			}
		}
		catch
		{
		}
		return h;
	}

	private bool FistMayReact(int victim)
	{
		try
		{
			if (!N.Exists(victim) || N.IsDead(victim) || InBluntKo(victim) || IsLeftForDead(victim) || IsHostage(victim))
			{
				return false;
			}
			if (N.IsHogtied(victim) || N.IsBeingHogtied(victim) || PedIsCarried(victim) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { victim }))
			{
				return false;
			}
			return StandingUpright(victim);
		}
		catch
		{
			return false;
		}
	}

	private void GuardBlunt(int victim, int damager, float dmg, BodyPart part, Patient p)
	{
		if (!N.Exists(victim))
		{
			return;
		}
		if (victim == _player)
		{
			GuardPlayerBlunt(damager, dmg, part, p);
		}
		else
		{
			if (!Cfg.BluntGuard)
			{
				return;
			}
			if (_killMoveAt.TryGetValue(victim, out var value) && BlowLedger.KillMoveSkipsBluntGuard(stamped: true, value, Now))
			{
				Log.Info("blunt: ped " + victim + " - kill move this moment (" + dmg.ToString("0") + " dmg): blunt guard skipped, the game's kill stands");
				return;
			}
			BlowCountsCheck(victim);
			_bluntAt[victim] = Now;
			bool flag = part == BodyPart.Head || part == BodyPart.Neck;
			int value2 = 0;
			int value3 = 0;
			_headBlows.TryGetValue(victim, out var value4);
			if (flag)
			{
				_headBlows.TryGetValue(victim, out value2);
				value2++;
				_headBlows[victim] = value2;
				_koBlows.TryGetValue(victim, out value3);
				value3++;
				_koBlows[victim] = value3;
			}
			if (IsLeftForDead(victim))
			{
				bool flag2 = false;
				try
				{
					flag2 = StandingUpright(victim);
				}
				catch
				{
				}
				if (flag2)
				{
					ClearStaleKoBecauseUpright(victim, flag ? ("head blow " + value2 + " while standing with stale left-for-dead") : "hit while standing with stale left-for-dead", flag);
				}
				else if (flag)
				{
					EnterLeftForDead(p, "head blow " + value2 + " while down", fromDeath: false);
				}
				else
				{
					KeepDownPed(victim);
				}
				return;
			}
			if (value2 >= Cfg.BluntKillHeadBlows)
			{
				if (CanLeaveForDead(p) && !N.IsDead(victim))
				{
					EnterLeftForDead(p, "beaten: " + value2 + " head blows", fromDeath: false);
					return;
				}
				Log.Info("blunt: ped " + victim + " head blow " + value2 + "/" + Cfg.BluntKillHeadBlows + " - heavy trauma, guard off for him");
				return;
			}
			if (N.IsDead(victim))
			{
				if (p != null)
				{
					SoftBluntRestore(p, value2, "guard");
				}
				return;
			}
			int num = Math.Max(100, N.MaxHealth(victim));
			int num2 = N.Health(victim);
			Snap value5;
			int num3 = ((_snap.TryGetValue(victim, out value5) && value5.Hp > num2) ? value5.Hp : (num2 + (int)Math.Ceiling(dmg)));
			int num4 = (flag ? Cfg.BluntHeadCap : Cfg.BluntBodyCap);
			int val = (int)((float)num * Cfg.BluntFloorFraction);
			int num5 = Math.Max(num3 - num4, val);
			if (num2 < num5)
			{
				N.SetHealth(victim, Math.Min(num, num5), 0);
				_snap[victim] = new Snap
				{
					Hp = N.Health(victim),
					Dead = false,
					SeenMs = Now
				};
				Log.Info("blunt: ped " + victim + " game took " + (num3 - num2) + " hp, capped to " + num4 + " -> hp " + num5 + " (floor " + val + ", head blows " + (flag ? value2 : value4) + ")");
			}
			int headBlows = (Cfg.SkKoStateMachine ? value3 : value2);
			bool flag3 = Cfg.Fist.Enabled && !_curGunBlow;
			bool flag4;
			if (flag3)
			{
				bool limb = part != 0 && part != BodyPart.Head && part != BodyPart.Neck && part != BodyPart.Torso;
				FistHit fistHit = FistGeometry(victim, damager, dmg, flag, limb);
				if (!_fist.TryGetValue(victim, out var value6))
				{
					value6 = new FistState();
					_fist[victim] = value6;
					if (_fist.Count > 128)
					{
						_fist.Clear();
						_fist[victim] = value6;
					}
				}
				FistOutcome fo = FistDaze.Apply(Cfg.Fist, value6, fistHit, Now, _lfdRng.NextDouble(), _lfdRng.NextDouble());
				UpperLog(victim, fistHit, fo);
				if (Cfg.Fist.DebugLines)
				{
					Log.Info("[FIST] punch def=ped " + victim + " bone=" + _fistBone + " " + fo.Describe);
					if (flag && _fistBone != 0 && _fistBone != _fistBoneSeen)
					{
						_fistBoneSeen = _fistBone;
						Log.Info("[FIST] feasibility: head punch damage bone id " + _fistBone + " (a separate jaw bone would show a different id here; chin = geometry zone, see the zone= field)");
					}
				}
				flag4 = fo.Ko;
				if (fo.Ko && fo.ChinKo)
				{
					Log.Info("[FIST] chin knockdown ped " + victim + " chance=" + fo.ChinChance.ToString("0.00", CultureInfo.InvariantCulture) + " -> KO");
				}
				if (fo.FxMs > 0 && !fo.Ko && FistMayReact(victim))
				{
					try
					{
						N.Ragdoll(victim, fo.FxMs, fo.FxMs + 300);
						Log.Info("[FIST] ped " + victim + " reacts: stage " + FistDaze.StageName(fo.Stage) + " " + fo.FxMs + " ms (daze " + fo.Daze.ToString("0.0", CultureInfo.InvariantCulture) + ")");
					}
					catch
					{
					}
				}
			}
			else
			{
				int value7 = 0;
				if (!flag)
				{
					_koBodyBlows.TryGetValue(victim, out value7);
					value7++;
					_koBodyBlows[victim] = value7;
				}
				else
				{
					_koBodyBlows.TryGetValue(victim, out value7);
				}
				int need = (_curGunBlow ? Cfg.BluntKnockoutHeadBlows : Cfg.Fist.LegacyHeadHitsToKO);
				flag4 = (flag || value7 > 0) && FistDaze.LegacyKo(headBlows, value7, need);
			}
			if (!flag4)
			{
				return;
			}
			bool flag5 = false;
			try
			{
				flag5 = StandingUpright(victim);
			}
			catch
			{
			}
			if (InBluntKo(victim) && flag5)
			{
				ClearStaleKoBecauseUpright(victim, headBlows + " head blows since he last woke, standing with a stale KO record", thenDrop: true);
			}
			else if (!InBluntKo(victim))
			{
				HoldDown(victim, (flag3 && Cfg.Fist.KoSeconds > 0) ? (Cfg.Fist.KoSeconds * 1000) : BluntKoMs(), flag3 ? ("fist knockout: daze " + (_fist.TryGetValue(victim, out var value8) ? value8.Daze.ToString("0.0", CultureInfo.InvariantCulture) : "?") + "/" + Cfg.Fist.StageKO.ToString("0", CultureInfo.InvariantCulture) + ", " + value2 + " head blows total") : (headBlows + " head blows since he last woke, " + value2 + " total"));
				if (flag3 && InBluntKo(victim) && _fist.TryGetValue(victim, out var value9))
				{
					FistDaze.Wake(Cfg.Fist, value9, Now);
					Log.Info("[FIST] KO ped " + victim + " (head hits " + value2 + ") - meter set to " + value9.Daze.ToString("0", CultureInfo.InvariantCulture) + " for when he wakes");
				}
				if (InBluntKo(victim) && !SkPoseBlocked(victim))
				{
					PostureOnBluntKo(victim, damager, dmg, _curGunBlow, p, value2 + " head blows");
				}
			}
		}
	}

	private bool HasRealTrauma(Patient p)
	{
		if (HasPenetratingLethal(p) || LastHitPenetrating(p.Ped))
		{
			return true;
		}
		try
		{
			if (p.TotalBleed(RulesFor(p)) > 0.001f)
			{
				return true;
			}
		}
		catch
		{
		}
		if (p.Wounds.Any((Wound w) => w.Type != WoundType.Bruise && w.Type != WoundType.Concussion && w.Type != WoundType.Fracture))
		{
			return true;
		}
		if (_org.TryGetValue(p.Ped, out var value) && value.PendingDeath != null)
		{
			return true;
		}
		return false;
	}

	private bool SoftBluntRestore(Patient p, int blows, string where)
	{
		if (!Cfg.BluntSoftRestore || p == null || p.IsPlayer || !N.Exists(p.Ped) || !N.IsDead(p.Ped))
		{
			return false;
		}
		if (!DeathRule.MayUndoDeath(StabsOf(p.Ped), p.Cause))
		{
			return false;
		}
		if (blows >= Cfg.BluntKillHeadBlows || p.LeftForDead || IsLeftForDead(p.Ped) || HasRealTrauma(p))
		{
			return false;
		}
		_bluntRevives.TryGetValue(p.Ped, out var value);
		if (value >= 6)
		{
			Log.Info("blunt: ped " + p.Ped + " soft restore skipped - already restored 6x");
			return false;
		}
		_bluntRevives[p.Ped] = value + 1;
		try
		{
			int ped = p.Ped;
			N.Resurrect(ped);
			N.ReviveInjured(ped);
			int num = Math.Max(100, N.MaxHealth(ped));
			int val = ((OrgOn && _org.ContainsKey(ped)) ? Cfg.Org.PinHealth : Math.Max(10, (int)((float)num * Cfg.BluntFloorFraction)));
			N.SetHealth(ped, Math.Min(num, val), 0);
			_snap[ped] = new Snap
			{
				Hp = N.Health(ped),
				Dead = false,
				SeenMs = Now
			};
			if (Cfg.BluntSoftRagdollMs > 0 && !IsHostage(ped))
			{
				try
				{
					N.Ragdoll(ped, Cfg.BluntSoftRagdollMs, Cfg.BluntSoftRagdollMs + 1500);
				}
				catch
				{
				}
			}
			p.ReviveVerifyAt = Now + 1500;
			Log.Info("blunt: LAST RESORT ped " + ped + " - the game still killed him on a light blow (" + blows + " head blows, no trauma) despite the melee guard; resurrected (" + where + "), hp " + val + ", ragdoll " + Cfg.BluntSoftRagdollMs + "ms - expect a pose snap");
			return true;
		}
		catch (Exception ex)
		{
			Log.Info("blunt: ped " + p.Ped + " soft restore failed: " + ex.Message);
			return false;
		}
	}

	private void KillMoveLfdTick(int now)
	{
		if (_killMoveLfd.Count == 0 || (now - _killMoveLfdNext < 0 && _killMoveLfdNext - now < 1000))
		{
			return;
		}
		_killMoveLfdNext = now + 100;
		foreach (int item in _killMoveLfd.Keys.ToList())
		{
			int num = _killMoveLfd[item];
			if (now < num && num - now < 60000)
			{
				continue;
			}
			if (!_killMoveLfdGiveUp.ContainsKey(item))
			{
				_killMoveLfdGiveUp[item] = now + 10000;
			}
			Patient value = null;
			bool flag = _lfdRaw.ContainsKey(item);
			if (!N.Exists(item) || (!flag && !N.IsDead(item)) || (!Patients.TryGetValue(item, out value) && !_corpses.TryGetValue(item, out value)) || value == null || value.State != PatientState.Dead)
			{
				_killMoveLfd.Remove(item);
				_killMoveLfdGiveUp.Remove(item);
				_lfdRaw.Remove(item);
				Log.Info("kill move: ped " + item + " left-for-dead roll dropped (gone / not dead / not tracked)");
				continue;
			}
			float num2 = 0f;
			try
			{
				num2 = N.Speed(item);
			}
			catch
			{
			}
			bool flag2 = _action != null && _action.P == value;
			if (!flag && (num2 > 0.25f || flag2))
			{
				if (now - _killMoveLfdGiveUp[item] >= 0)
				{
					_killMoveLfd.Remove(item);
					_killMoveLfdGiveUp.Remove(item);
					Log.Info("kill move: ped " + item + " never lay still (speed " + num2.ToString("0.00") + (flag2 ? ", you are treating him" : "") + ") - he stays dead, no revive mid-move");
				}
				else
				{
					_killMoveLfd[item] = now + 500;
				}
				continue;
			}
			_lfdRaw.TryGetValue(item, out var value2);
			LfdReviveRules0955.Act act = LfdReviveRules0955.Next(Cfg.KillMoveReviveFix, value2, now, N.IsDead(item));
			switch (act)
			{
			case LfdReviveRules0955.Act.Send:
				try
				{
					N.ResurrectRaw(item);
					N.ReviveInjuredRaw(item);
				}
				catch (Exception ex)
				{
					Log.Info(LfdReviveRules0955.Line("INFO", "ped " + item + " RESURRECT_PED failed (" + ex.Message + ") - he stays dead"));
					_killMoveLfd.Remove(item);
					_killMoveLfdGiveUp.Remove(item);
					continue;
				}
				_lfdRaw[item] = ((now == 0) ? 1 : now);
				_killMoveLfd[item] = now + 150;
				Log.Info(LfdReviveRules0955.Line("INFO", "ped " + item + ": RESURRECT_PED + REVIVE_INJURED_PED sent (the 0.9.9.54 code skipped both because the game still had him dead); waiting for the game to clear the dead flag"));
				continue;
			case LfdReviveRules0955.Act.Wait:
				_killMoveLfd[item] = now + 150;
				continue;
			}
			_killMoveLfd.Remove(item);
			_killMoveLfdGiveUp.Remove(item);
			if (act == LfdReviveRules0955.Act.GiveUp)
			{
				_lfdRaw.Remove(item);
				Log.Info(LfdReviveRules0955.Line("FAIL", "ped " + item + ": the game still reports him dead " + (now - value2) + " ms after RESURRECT_PED - he stays dead (ordinary corpse)"));
				continue;
			}
			bool flag3 = value2 != 0;
			if (flag3)
			{
				Log.Info(LfdReviveRules0955.Line("INFO", "ped " + item + ": the game cleared the dead flag " + (now - value2) + " ms after RESURRECT_PED - running the left-for-dead revive"));
			}
			try
			{
				if (!flag3)
				{
					N.Resurrect(item);
					N.ReviveInjured(item);
				}
				try
				{
					N.Ragdoll(item, 4000, 6000);
				}
				catch
				{
				}
				value.Revive(RulesFor(value));
				_lfd.Remove(item);
				EnterLeftForDead(value, "knife kill / takedown (rolled left for dead)", fromDeath: true);
				value.ReviveVerifyAt = now + 1500;
				_lfdRaw.Remove(item);
				Log.Info("kill move: ped " + item + " LEFT FOR DEAD after the kill animation (body still) - unconscious on the ground, carriable / tieable / lootable");
				Raise("revived", value, "left-for-dead", _player);
			}
			catch (Exception ex2)
			{
				_lfdRaw.Remove(item);
				Log.Info("kill move: ped " + item + " left-for-dead revive failed (" + ex2.Message + ") - he stays dead");
			}
		}
	}

	private bool TryBlockExternalDeath(Patient p)
	{
		if (p.IsPlayer || !Cfg.BlockExternalDeaths || !N.Exists(p.Ped))
		{
			return false;
		}
		if (BlastRule0969.Enabled && BlastHoldDeath0969(p))
		{
			return true;
		}
		if (!DeathRule.MayUndoDeath(StabsOf(p.Ped), p.Cause))
		{
			Log.Info("death: ped " + p.Ped + " stabbed " + StabsOf(p.Ped) + "x - the death stands, never undone (phase 8c)");
			return false;
		}
		if (AllowGameKill(p))
		{
			Log.Info("execution: game kill allowed on ped " + p.Ped + " (gunshot through the brain / head bone) - not undone");
			return false;
		}
		if (VanillaFistKoNotDead(p.Ped, p))
		{
			_killMoveAt.Remove(p.Ped);
			UnstampVanillaKoIfNeeded(p);
			if (BlowLedger.OncePerState(_vanillaKoLogAt, p.Ped, Now, 60000))
			{
				Log.Info("kill move: ped " + p.Ped + " vanilla fist KO (TASK_KNOCKED_OUT, no fatal wound) - not a knife/takedown kill, recorded unconscious");
			}
			return true;
		}
		_vanillaKoLogAt.Remove(p.Ped);
		if (Cfg.KillMoveMinDamage > 0f && _killMoveAt.TryGetValue(p.Ped, out var value) && Now - value < 4000 && Now >= value)
		{
			_killMoveAt.Remove(p.Ped);
			if (WhipKillStands09976(p.Ped))
			{
				_killMoveLfd[p.Ped] = Now + Math.Max(2500, Cfg.KillMoveLfdDelayMs);
				Log.Info("[WHIPKILL] ped " + p.Ped + " dies with the animation, then comes round LEFT FOR DEAD once the body is still, not before " + Math.Max(2500, Cfg.KillMoveLfdDelayMs) + " ms (a pistol-whip never kills, [Blunt] NoWhipKill)");
				return false;
			}
			if (Cfg.KillMoveLfdPct > 0 && _lfdRng.Next(100) < Cfg.KillMoveLfdPct)
			{
				_killMoveLfd[p.Ped] = Now + Math.Max(2500, Cfg.KillMoveLfdDelayMs);
				Log.Info("kill move: ped " + p.Ped + " dies with the animation; rolled LEFT FOR DEAD (" + Cfg.KillMoveLfdPct + "%) - he comes round on the ground once the body is still, not before " + Math.Max(2500, Cfg.KillMoveLfdDelayMs) + " ms");
			}
			else
			{
				Log.Info("kill move: game kill allowed on ped " + p.Ped + " (knife kill / takedown animation) - not undone (Phase 8: reviving him mid-animation T-posed him)");
			}
			return false;
		}
		int value2;
		bool flag = _bluntAt.TryGetValue(p.Ped, out value2) && Now - value2 < 2500;
		_headBlows.TryGetValue(p.Ped, out var value3);
		if (flag && !p.LeftForDead && value3 < Cfg.BluntKillHeadBlows && SoftBluntRestore(p, value3, "death check"))
		{
			return true;
		}
		if ((flag || p.LeftForDead) && CanLeaveForDead(p))
		{
			_bluntRevives.TryGetValue(p.Ped, out var value4);
			if (value4 < 6)
			{
				_bluntRevives[p.Ped] = value4 + 1;
				try
				{
					N.Resurrect(p.Ped);
					N.ReviveInjured(p.Ped);
					Log.Info("external kill BLOCKED ped " + p.Ped + ": beating death (" + value3 + " head blows, killer " + p.Killer + ") -> left for dead");
					_lfd.Remove(p.Ped);
					EnterLeftForDead(p, "external beating kill", fromDeath: true);
					p.ReviveVerifyAt = Now + 1500;
					return true;
				}
				catch (Exception ex)
				{
					Log.Info("external kill MISSED ped " + p.Ped + ": left-for-dead revive failed: " + ex.Message);
					return false;
				}
			}
		}
		bool flag2 = p.Wounds.Any(delegate(Wound w)
		{
			WoundRule woundRule = R.R(w.Type);
			return woundRule.DeathSeconds > 0f || woundRule.DeathGameHours > 0f || woundRule.BleedPerSec >= Cfg.LethalBleedPerSec || w.Type == WoundType.Head || w.Type == WoundType.Spine;
		});
		_lastKind.TryGetValue(p.Ped, out var value5);
		bool flag3 = Now - p.LastHitMs < 4000;
		switch (DelayedLethalGuard0958(p, flag3 && value5 == DamageKind.Gun))
		{
		case 1:
			return true;
		case 2:
			return false;
		default:
		{
			if (OrgOn && Cfg.Org.BlockGameKills && _org.TryGetValue(p.Ped, out var value6) && value6.PendingDeath == null && flag3 && value5 == DamageKind.Gun && !p.Has(WoundType.Head))
			{
				_bluntRevives.TryGetValue(p.Ped, out var value7);
				if (value7 < 1)
				{
					_bluntRevives[p.Ped] = value7 + 1;
					try
					{
						N.Resurrect(p.Ped);
						N.ReviveInjured(p.Ped);
						N.SetHealth(p.Ped, Cfg.Org.PinHealth, 0);
						p.ReviveVerifyAt = Now + 1500;
						Log.Info("organic: game killed ped " + p.Ped + " outright on a gun hit - undone, Wounds decides (" + string.Join(",", p.Wounds.Select((Wound w) => w.Type.ToString())) + ")");
						KeepDownAfterUndo(p);
						return true;
					}
					catch (Exception ex2)
					{
						Log.Info("organic: undo game kill failed: " + ex2.Message);
					}
				}
			}
			string text;
			if (flag && value3 < Cfg.BluntKillHeadBlows)
			{
				text = "blunt death (" + value3 + " head blows, need " + Cfg.BluntKillHeadBlows + ")";
			}
			else if (!flag2 && Cfg.BlockExternalDeathsNonLethal && (IsNonLethalWipe(p, value5) || JustPutDown(p.Ped, Now)))
			{
				text = "BUG-025 drop/wipe blocked (kind=" + value5.ToString() + ", lethal wound=" + flag2 + ", last hit " + (Now - p.LastHitMs) + "ms ago)";
			}
			else
			{
				if (!(!flag2 && Cfg.BlockExternalDeathsNonLethal && flag3) || value5 == DamageKind.Fall || value5 == DamageKind.Fire || value5 == DamageKind.Animal)
				{
					Log.Info("external death ped " + p.Ped + ": allowed (lethal wound=" + flag2 + ", last hit " + value5.ToString() + ", " + (Now - p.LastHitMs) + "ms ago)");
					return false;
				}
				text = "no lethal wound (" + string.Join(",", p.Wounds.Select((Wound w) => w.Type.ToString())) + "), last hit " + value5;
			}
			_bluntRevives.TryGetValue(p.Ped, out var value8);
			if (value8 >= 3)
			{
				Log.Info("external kill MISSED ped " + p.Ped + ": " + text + " - already revived 3x, letting it stand");
				return false;
			}
			_bluntRevives[p.Ped] = value8 + 1;
			try
			{
				int ped = p.Ped;
				N.Resurrect(ped);
				N.ReviveInjured(ped);
				int num = Math.Max(100, N.MaxHealth(ped));
				N.SetHealth(ped, Math.Max(10, (int)((float)num * Cfg.BluntFloorFraction)), 0);
				if (!IsHostage(ped))
				{
					N.KnockedOut(ped, permanently: false);
				}
				p.ReviveVerifyAt = Now + 1500;
				Log.Info("external kill BLOCKED ped " + ped + ": " + text + " - revived, knocked out (killer " + p.Killer + ")");
				return true;
			}
			catch (Exception ex3)
			{
				Log.Info("external kill MISSED ped " + p.Ped + ": " + text + " - revive failed: " + ex3.Message);
				return false;
			}
		}
		}
	}

	private void XrayTick(int now)
	{
		if (!Cfg.XrayReconcile)
		{
			return;
		}
		Dictionary<string, object> result;
		while (_xrayQ.TryDequeue(out result))
		{
			try
			{
				Reconcile(result);
			}
			catch (Exception ex)
			{
				Log.Error("xray reconcile: " + ex.Message);
			}
		}
		if (now < _nextXray)
		{
			return;
		}
		_nextXray = now + Cfg.XrayPollMs;
		try
		{
			if (_xrayPath == null)
			{
				_xrayPath = (string.IsNullOrEmpty(Cfg.XrayLogPath) ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "enRAGE", "xray_log.json") : Cfg.XrayLogPath);
				Log.Info("xray: reading " + _xrayPath + (File.Exists(_xrayPath) ? "" : " (not there yet)"));
			}
			if (!File.Exists(_xrayPath))
			{
				return;
			}
			DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(_xrayPath);
			if (lastWriteTimeUtc == _xrayStamp || Interlocked.CompareExchange(ref _xrayLoading, 1, 0) != 0)
			{
				return;
			}
			_xrayStamp = lastWriteTimeUtc;
			string path = _xrayPath;
			ThreadPool.QueueUserWorkItem(delegate
			{
				try
				{
					int maxId = _xrayLastId;
					bool first = _xrayLastId < 0;
					List<Dictionary<string, object>> fresh = new List<Dictionary<string, object>>();
					HashSet<string> newKeys = new HashSet<string>();
					int num = LeanJson.ForEach(path, delegate(object o)
					{
						if (o is Dictionary<string, object> dictionary)
						{
							int val = ToInt(Get(dictionary, "Id"));
							string item = val + "|" + (Get(dictionary, "Time") as string);
							if (!_xraySeen.Contains(item) && newKeys.Add(item))
							{
								maxId = Math.Max(maxId, val);
								if (!first)
								{
									fresh.Add(dictionary);
								}
							}
						}
					});
					_xraySeen.UnionWith(newKeys);
					_xrayLastId = Math.Max(maxId, 0);
					if (first)
					{
						Log.Info("xray: " + num + " old entries skipped, last id " + _xrayLastId);
						return;
					}
					foreach (Dictionary<string, object> item2 in fresh)
					{
						_xrayQ.Enqueue(item2);
					}
				}
				catch (Exception ex3)
				{
					_xrayStamp = DateTime.MinValue;
					if (++_xrayFails <= 5)
					{
						Log.Info("xray: read failed (" + ex3.GetType().Name + ": " + ex3.Message + ")");
					}
				}
				finally
				{
					Interlocked.Exchange(ref _xrayLoading, 0);
				}
			});
		}
		catch (Exception ex2)
		{
			if (++_xrayFails <= 5)
			{
				Log.Info("xray: read failed (" + ex2.GetType().Name + ": " + ex2.Message + ")");
			}
		}
	}

	private static object Get(Dictionary<string, object> d, string k)
	{
		if (d == null || !d.TryGetValue(k, out var value))
		{
			return null;
		}
		return value;
	}

	private static int ToInt(object o)
	{
		try
		{
			return (o != null) ? Convert.ToInt32(o, CultureInfo.InvariantCulture) : 0;
		}
		catch
		{
			return 0;
		}
	}

	private static long ToLong(object o)
	{
		try
		{
			return (o == null) ? 0 : Convert.ToInt64(o, CultureInfo.InvariantCulture);
		}
		catch
		{
			return 0L;
		}
	}

	private static float ToF(object o)
	{
		try
		{
			return (o == null) ? 0f : Convert.ToSingle(o, CultureInfo.InvariantCulture);
		}
		catch
		{
			return 0f;
		}
	}

	private static Vec3 V3(object o)
	{
		if (o is Dictionary<string, object> d)
		{
			return new Vec3(ToF(Get(d, "X")), ToF(Get(d, "Y")), ToF(Get(d, "Z")));
		}
		return default(Vec3);
	}

	private void Reconcile(Dictionary<string, object> e)
	{
		string text = (Get(e, "Victim") as string) ?? "?";
		bool flag = false;
		int num;
		if (e.TryGetValue("Animal", out var value))
		{
			if (value is bool)
			{
				flag = (bool)value;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0 || !DateTimeOffset.TryParse(Get(e, "Time") as string, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return;
		}
		DateTime localDateTime = result.LocalDateTime;
		uint num2 = (uint)ToLong(Get(e, "VictimModel"));
		string text2 = (Get(e, "WeaponClass") as string) ?? "";
		bool flag2 = text2 == "Blunt" || Get(e, "Blows") is object[];
		HitRec hitRec = null;
		double num3 = Cfg.XrayMatchSeconds;
		foreach (HitRec item in _hitLog)
		{
			if (!item.Reconciled && (item.Model == 0 || num2 == 0 || item.Model == num2))
			{
				double num4 = Math.Abs((item.Time - localDateTime).TotalSeconds);
				if (num4 <= num3)
				{
					num3 = num4;
					hitRec = item;
				}
			}
		}
		if (hitRec == null)
		{
			Log.Info("xray: #" + ToInt(Get(e, "Id")) + " " + text + " (" + text2 + ", " + (Get(e, "WeaponName") ?? "")?.ToString() + ") has no matching Wounds hit within " + Cfg.XrayMatchSeconds + "s");
			return;
		}
		hitRec.Reconciled = true;
		Patient p = hitRec.P;
		if (p == null || !Patients.ContainsKey(p.Ped))
		{
			return;
		}
		try
		{
			OrgXrayMeta(p, e);
		}
		catch (Exception ex)
		{
			Log.Error("xray-sync: " + ex.Message);
		}
		if (!Cfg.XrayReclassify)
		{
			Log.Dbg("xray: #" + ToInt(Get(e, "Id")) + " " + text + " matched (name only) - Wounds' call stands (Reclassify=false)");
			return;
		}
		if (flag2)
		{
			if (hitRec.Blunt)
			{
				Log.Dbg("xray: " + text + " blunt agrees with Wounds");
				return;
			}
			foreach (Wound item2 in hitRec.Added)
			{
				p.Wounds.Remove(item2);
			}
			bool flag3 = Get(e, "Blows") is object[] source && source.Any(delegate(object b)
			{
				int num7 = ToInt(Get(b as Dictionary<string, object>, "Bone"));
				return num7 == 21030 || num7 == 14283 || num7 == 14284 || num7 == 14285;
			});
			p.AddWound(flag3 ? WoundType.Concussion : WoundType.Bruise, flag3 ? BodyPart.Head : BodyPart.Torso, Now);
			Log.Info("xray: RECLASSIFIED ped " + p.Ped + " (" + text + ") hit " + hitRec.Summary + " -> blunt " + (flag3 ? "concussion" : "bruise") + " (X-ray: " + text2 + " " + (Get(e, "WeaponName") ?? "")?.ToString() + ", gun blow)");
			return;
		}
		Vec3 impact = V3(Get(e, "Entry"));
		Vec3 shooter = V3(Get(e, "Muzzle"));
		if (Get(e, "Bones") is object[] array && !impact.IsZero && !shooter.IsZero)
		{
			object obj = Get(e, "ImpactOnVictim");
			bool flag4 = false;
			int num5;
			if (obj is bool)
			{
				flag4 = (bool)obj;
				num5 = 1;
			}
			else
			{
				num5 = 0;
			}
			if (((uint)num5 & (flag4 ? 1u : 0u)) != 0)
			{
				HitInput hitInput = new HitInput
				{
					Impact = impact,
					Shooter = shooter,
					Profile = (hitRec.Profile ?? Cfg.Calibers.ForWeapon((uint)ToLong(Get(e, "WeaponHash"))))
				};
				int num6 = ToInt(Get(e, "RecordedBoneId"));
				hitInput.DamageBone = ((num6 > 0) ? num6 : 0);
				object[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] is Dictionary<string, object> d)
					{
						hitInput.Bones[ToInt(Get(d, "Id"))] = V3(Get(d, "P"));
					}
				}
				HitResult first = Anatomy.Classify(hitInput, Cfg.Anatomy);
				first = VestAdjustOne(p.Ped, hitInput, first);
				string text3 = string.Join(",", hitRec.Added.Select((Wound w) => w.Type.ToString()));
				string text4 = string.Join(",", first.Wounds);
				if (text3 == text4 && !hitRec.Blunt)
				{
					Log.Dbg("xray: " + text + " agrees (" + text4 + ")");
					return;
				}
				foreach (Wound item3 in hitRec.Added)
				{
					p.Wounds.Remove(item3);
				}
				List<KeyValuePair<Wound, HitResult>> list = new List<KeyValuePair<Wound, HitResult>>();
				foreach (WoundType wound2 in first.Wounds)
				{
					BodyPart bodyPart = first.Part;
					if (wound2 == WoundType.FemoralArtery && bodyPart == BodyPart.Torso)
					{
						bodyPart = ((first.Lat >= 0f) ? BodyPart.RThigh : BodyPart.LThigh);
					}
					Wound wound = p.AddWound(wound2, bodyPart, Now);
					list.Add(new KeyValuePair<Wound, HitResult>(wound, first));
					wound.ApplyCaliber(hitInput.Profile);
					if (!string.IsNullOrEmpty(first.TrackText))
					{
						wound.TrackText = first.TrackText;
					}
				}
				if (!string.IsNullOrEmpty(first.TrackText))
				{
					p.LastTrack = first.TrackText;
				}
				Log.Info("xray: RECLASSIFIED ped " + p.Ped + " (" + text + ") " + text3 + " -> " + text4 + " using X-ray geometry | " + first.TrackText);
				if (OrgOn && !p.IsPlayer)
				{
					try
					{
						OrgOnShot(p, new List<HitResult> { first }, hitInput, hitInput.Profile, (uint)ToLong(Get(e, "WeaponHash")), list, "xray#" + ToInt(Get(e, "Id")), 0);
						return;
					}
					catch (Exception ex2)
					{
						Log.Error("organic xray shot: " + ex2.Message);
						return;
					}
				}
				return;
			}
		}
		Log.Dbg("xray: " + text + " bullet record has no usable entry; keeping Wounds' call");
	}

	private void InitSatchel()
	{
		_satchelItems.Clear();
		if (!Cfg.UseSatchel)
		{
			return;
		}
		Action<TreatKind, string> obj = delegate(TreatKind k, string csv)
		{
			if (!string.IsNullOrWhiteSpace(csv))
			{
				_satchelItems[k] = (from x in csv.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
					select CaliberTable.Joaat(x.Trim())).ToArray();
			}
		};
		obj(TreatKind.Bandage, Cfg.SatchelBandageItems);
		obj(TreatKind.Disinfect, Cfg.SatchelDisinfectItems);
		obj(TreatKind.Splint, Cfg.SatchelSplintItems);
		obj(TreatKind.Tourniquet, Cfg.SatchelTourniquetItems);
		obj(TreatKind.ChestSeal, Cfg.SatchelChestSealItems);
		Sup.SatchelCount = delegate(TreatKind k)
		{
			if (!_satchelItems.TryGetValue(k, out var value2))
			{
				return 0;
			}
			int num = 0;
			uint[] array2 = value2;
			foreach (uint item2 in array2)
			{
				num += Math.Max(0, SatchelCountRaw(item2));
			}
			return num;
		};
		Sup.SatchelUse = delegate(TreatKind k)
		{
			if (!_satchelItems.TryGetValue(k, out var value))
			{
				return false;
			}
			uint[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				uint item = array[i];
				if (SatchelCountRaw(item) > 0 && SatchelRemoveRaw(item))
				{
					PotionNoteSatchelUse0970(item);
					Log.Info("satchel: used 1x item 0x" + item.ToString("X8") + " for " + k);
					return true;
				}
			}
			return false;
		};
	}

	private void LogSatchelOnce()
	{
		if (_satchelLogged || !Cfg.UseSatchel)
		{
			return;
		}
		_satchelLogged = true;
		try
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<TreatKind, uint[]> satchelItem in _satchelItems)
			{
				list.Add(satchelItem.Key.ToString() + "=" + Sup.SatchelCount(satchelItem.Key));
			}
			Log.Info("satchel: " + ((list.Count == 0) ? "no item mapping" : string.Join(", ", list)) + " | own stock: " + Sup.OwnSummary());
		}
		catch (Exception ex)
		{
			Log.Info("satchel: count failed " + ex.Message);
		}
	}

	internal string PlayerFeel(Patient p)
	{
		if (p == null || p.Wounds.Count == 0)
		{
			return null;
		}
		float num = p.TotalBleed(R);
		string text = ((p.Blood < 40f) ? "thready" : ((p.Blood < 60f) ? "weak" : ((p.Blood < 85f || num > 0.4f) ? "fast" : ((num > 0.05f) ? "racing" : "steady"))));
		List<string> list = new List<string> { "Pulse " + text };
		if (p.Breathless == 2)
		{
			list.Add("can't catch your breath");
		}
		else if (p.Breathless == 1)
		{
			list.Add("short of breath");
		}
		if (p.Blood < 60f)
		{
			list.Add("dizzy");
		}
		if (p.Blood < 40f)
		{
			list.Add("vision fading");
		}
		if (num > 0.05f)
		{
			list.Add((num > 1f) ? "bleeding hard" : "bleeding");
		}
		return string.Join(" · ", list);
	}

	private void DrawPulse()
	{
		if (Cfg.PulseIndicator && Cfg.ShowFeelText && Patients.TryGetValue(_player, out var value))
		{
			string text = PlayerFeel(value);
			if (text != null)
			{
				UiText.Draw(text, Cfg.PulseX, Cfg.PulseY, 0.26f, 235, 215, 200, 230);
			}
		}
	}

	private static void TaskKnockedOut(int ped, bool permanently)
	{
		if (N.DeadNpc(ped) || PostureBlocks(ped))
		{
			return;
		}
		try
		{
			if (N.IsRagdoll(ped) || N.IsHogtied(ped) || N.TaskRunning(ped, 17943510727269112360uL) || N.TaskRunning(ped, 4804324860836235237uL) || N.IsGettingUp(ped))
			{
				return;
			}
		}
		catch
		{
		}
		try
		{
			Function.Call(17943510727269112360uL, ped, 0f, permanently);
		}
		catch
		{
		}
	}

	private static void PainAudio(int ped, bool disabled)
	{
		try
		{
			Function.Call(12223926206249021672uL, ped, disabled);
		}
		catch
		{
		}
	}

	private static void ClearTasks(int ped)
	{
		try
		{
			Function.Call(16280297226355339981uL, ped, true, false);
		}
		catch
		{
		}
	}

	internal bool IsLeftForDead(int ped)
	{
		return _lfd.ContainsKey(ped);
	}

	private bool HasPenetratingLethal(Patient p)
	{
		return p.Wounds.Any(delegate(Wound w)
		{
			if (w.Type == WoundType.Bruise || w.Type == WoundType.Concussion || w.Type == WoundType.Fracture)
			{
				return false;
			}
			WoundRule woundRule = R.R(w.Type);
			return woundRule.DeathSeconds > 0f || woundRule.DeathGameHours > 0f || woundRule.BleedPerSec >= Cfg.LethalBleedPerSec || w.Type == WoundType.Head || w.Type == WoundType.Spine;
		});
	}

	private bool LastHitPenetrating(int ped)
	{
		for (int num = _hitLog.Count - 1; num >= 0; num--)
		{
			HitRec hitRec = _hitLog[num];
			if (hitRec.Ped == ped)
			{
				if (!hitRec.Blunt)
				{
					return Now - hitRec.Ms < 3000;
				}
				return false;
			}
		}
		return false;
	}

	internal bool CanLeaveForDead(Patient p)
	{
		if (Cfg.LeftForDead && p != null && !p.IsPlayer && !HasPenetratingLethal(p))
		{
			return !LastHitPenetrating(p.Ped);
		}
		return false;
	}

	private int LfdDelayMs()
	{
		int num = Math.Max(5, Cfg.LfdWakeMinSec);
		int num2 = Math.Max(num, Cfg.LfdWakeMaxSec);
		return _lfdRng.Next(num, num2 + 1) * 1000;
	}

	internal void EnterLeftForDead(Patient p, string why, bool fromDeath)
	{
		int ped = p.Ped;
		if (_lfd.TryGetValue(ped, out var value))
		{
			value.ExtraBlows++;
			KeepDown(value, force: true);
			Log.Info("left for dead: ped " + ped + " hit again while down (" + value.ExtraBlows + " extra) - " + why);
			return;
		}
		int num = Math.Max(100, N.MaxHealth(ped));
		Lfd lfd = new Lfd
		{
			Ped = ped,
			P = p,
			Since = Now,
			DecideAt = Now + LfdDelayMs(),
			Hp = Math.Max(5, (int)((float)num * Cfg.LfdHealthFraction)),
			Why = why
		};
		_lfd[ped] = lfd;
		p.LeftForDead = true;
		if ((!Cfg.LfdConcussionNeedsHeadHit || HeadEvidence(ped)) && !p.Wounds.Any((Wound w) => w.Type == WoundType.Concussion))
		{
			p.AddWound(WoundType.Concussion, BodyPart.Head, Now);
		}
		if (N.Health(ped) > lfd.Hp || fromDeath)
		{
			N.SetHealth(ped, lfd.Hp, 0);
		}
		PainAudio(ped, disabled: true);
		if (Cfg.BluntKoRagdoll || KoDropRule.UsesRagdoll(Cfg.Org.CollapseStyle))
		{
			HoldDown(ped, lfd.DecideAt - Now + 600000, "left for dead: " + why);
		}
		else
		{
			TaskKnockedOut(ped, permanently: true);
		}
		lfd.NextKeepDown = Now + 4000;
		Log.Info("left for dead: ped " + ped + " (" + why + ") - unconscious, faint pulse, hp " + lfd.Hp + "; fate decided in " + (lfd.DecideAt - Now) / 1000 + "s");
	}

	private void KeepDown(Lfd l, bool force)
	{
		int ped = l.Ped;
		if (!N.Exists(ped) || N.IsDead(ped) || (l.P != null && l.P.State == PatientState.Dead))
		{
			return;
		}
		bool flag = false;
		try
		{
			flag = StandingUpright(ped);
		}
		catch
		{
		}
		if (flag && KoVerdict.MayClearStaleBecauseUpright(standingUpright: true, Now - l.Since))
		{
			ClearStaleKoBecauseUpright(ped, "keep-down saw him on his feet", thenDrop: false);
			return;
		}
		if (N.Health(ped) < l.Hp)
		{
			N.SetHealth(ped, l.Hp, 0);
		}
		if (Cfg.BluntKoRagdoll || KoDropRule.UsesRagdoll(Cfg.Org.CollapseStyle))
		{
			HoldDown(ped, 600000, "left for dead");
		}
		else if (force || (!N.IsRagdoll(ped) && !N.IsHogtied(ped)))
		{
			TaskKnockedOut(ped, permanently: true);
		}
		l.NextKeepDown = Now + 4000;
	}

	private void KeepDownPed(int ped)
	{
		if (_lfd.TryGetValue(ped, out var value))
		{
			KeepDown(value, force: false);
		}
	}

	private void LfdTick(int now)
	{
		if (_lfd.Count == 0)
		{
			return;
		}
		foreach (Lfd item in _lfd.Values.ToList())
		{
			try
			{
				int ped = item.Ped;
				if (!N.Exists(ped) || !Patients.ContainsKey(ped))
				{
					_lfd.Remove(ped);
					Log.Info("left for dead: ped " + ped + (N.Exists(ped) ? " no longer tracked live (body still here - wounds kept in the corpse record)" : " gone (body despawned)"));
				}
				else
				{
					if (item.P.State == PatientState.Dead || N.IsDead(ped))
					{
						continue;
					}
					N.IsHogtied(ped);
					bool flag = false;
					try
					{
						flag = StandingUpright(ped);
					}
					catch
					{
					}
					if (flag && KoVerdict.MayClearStaleBecauseUpright(standingUpright: true, now - item.Since))
					{
						ClearStaleKoBecauseUpright(ped, "left-for-dead tick saw him on his feet", thenDrop: false);
						continue;
					}
					if (now >= item.NextKeepDown && now < item.DecideAt)
					{
						KeepDown(item, force: false);
					}
					if (now < item.DecideAt)
					{
						continue;
					}
					if (!KoVerdict.LfdTimerMayKill(flag))
					{
						ClearStaleKoBecauseUpright(ped, "left-for-dead timer reached while he is on his feet", thenDrop: false);
						continue;
					}
					item.Rounds++;
					int num = _lfdRng.Next(100);
					int num2 = Math.Max(0, Cfg.LfdWakeChance - item.ExtraBlows * Cfg.LfdExtraBlowPenalty);
					if (num < num2)
					{
						Wake(item);
					}
					else if (_lfdRng.Next(100) < Cfg.LfdDieChance + item.ExtraBlows * Cfg.LfdExtraBlowPenalty || item.Rounds >= 3)
					{
						_lfd.Remove(ped);
						item.P.LeftForDead = false;
						Log.Info("left for dead: ped " + ped + " never woke - died quietly from the beating (" + (now - item.Since) / 1000 + "s after)");
						Kill(item.P, "the beating (left for dead)");
					}
					else
					{
						item.DecideAt = now + LfdDelayMs();
						Log.Info("left for dead: ped " + ped + " still out, next check in " + (item.DecideAt - now) / 1000 + "s");
					}
					continue;
				}
			}
			catch (Exception ex)
			{
				Log.Error("left for dead tick: " + ex.Message);
				_lfd.Remove(item.Ped);
			}
		}
	}

	private void Wake(Lfd l)
	{
		int ped = l.Ped;
		_lfd.Remove(ped);
		l.P.LeftForDead = false;
		PainAudio(ped, disabled: false);
		int num = Math.Max(100, N.MaxHealth(ped));
		N.SetHealth(ped, Math.Max(N.Health(ped), (int)((float)num * Cfg.BluntFloorFraction)), 0);
		if ((!Cfg.LfdConcussionNeedsHeadHit || HeadEvidence(ped)) && !l.P.Wounds.Any((Wound w) => w.Type == WoundType.Concussion))
		{
			l.P.AddWound(WoundType.Concussion, BodyPart.Head, Now);
		}
		_headBlows[ped] = 0;
		KoCountsReset(ped);
		if (Cfg.BluntKoRagdoll && InBluntKo(ped))
		{
			ReleaseHold(ped, "came to");
			if (Cfg.LfdWakeWander && !N.IsHogtied(ped) && !IsHostage(ped))
			{
				_wanderAfterKo[ped] = Now + 4000;
			}
		}
		else if (!N.IsHogtied(ped))
		{
			if (IsHostage(ped))
			{
				if (Cfg.WakeReleaseHostagePose)
				{
					ReleaseHold(ped, "came to");
					ClearTasks(ped);
				}
			}
			else
			{
				ClearTasks(ped);
				if (Cfg.LfdWakeWander)
				{
					N.Wander(ped);
				}
			}
		}
		Log.Info("left for dead: ped " + ped + " came to after " + (Now - l.Since) / 1000 + "s - concussed" + (IsHostage(ped) ? ", hostage pose released" : ", staggering off"));
	}

	internal string KoQuery(int ped)
	{
		if (_lfd.ContainsKey(ped))
		{
			return ";lfd=1;ko=1;kowhy=left for dead;unconscious=1;down=1;cantstand=1;cantstandwhy=left for dead (unconscious)";
		}
		if (ped != _player && UprightAwake(ped, "KoQuery"))
		{
			return "";
		}
		if (Cfg.PublishBluntKoOnQuery && InBluntKo(ped))
		{
			string text = "blunt KO";
			if (_bluntKo.TryGetValue(ped, out var value) && !string.IsNullOrEmpty(value.Why))
			{
				text = "blunt KO (" + value.Why + ")";
			}
			return ";ko=1;kowhy=" + text + ";unconscious=1;down=1;cantstand=1;cantstandwhy=" + text;
		}
		if (OrgOn && OrgIsOut(ped, out var why))
		{
			return ";ko=1;kowhy=" + why + ";unconscious=1;cantstand=1;cantstandwhy=" + why;
		}
		return "";
	}

	internal void LfdTriage(Patient p, TriageCard c)
	{
		if (p == null || c == null)
		{
			return;
		}
		if (p.LeftForDead)
		{
			c.Pulse = "faint, slow";
			c.Breathing = "shallow, barely";
			c.Consciousness = "unconscious (looks dead)";
			c.Color = TriageColor.Yellow;
			c.Outlook = "left for dead after a beating - may come to, may not";
			return;
		}
		bool downed = false;
		try
		{
			downed = IsDowned(p.Ped) || IsOutCold(p.Ped);
		}
		catch
		{
		}
		string text = ConsciousnessLabel(p, downed);
		if (text != null && text.Length > 0 && c.Consciousness != null && c.Consciousness.IndexOf("no pulse", StringComparison.OrdinalIgnoreCase) < 0 && c.Consciousness.IndexOf("dead (post-mortem", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (c.Consciousness != text)
			{
				Log.Info("BUG-026 consciousness: ped=" + p.Ped + " '" + c.Consciousness + "' -> '" + text + "'");
			}
			c.Consciousness = text;
		}
		if (text != null && text.StartsWith("unconscious", StringComparison.Ordinal) && InBluntKo(p.Ped) && (c.Outlook == null || c.Outlook.Length == 0 || c.Outlook.IndexOf("bruise", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			c.Outlook = "knocked out - may come to";
		}
	}

	private static bool IsHorseModel(uint model)
	{
		if (model == 0)
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(8586703582429571330uL, new InputArgument[1] { model });
		}
		catch
		{
			return false;
		}
	}

	private static bool IsHorse(int ped)
	{
		if (ped != 0 && N.Exists(ped) && N.IsPed(ped))
		{
			return IsHorseModel(EntityModel(ped));
		}
		return false;
	}

	private int NearestHorse(int victim, float radius)
	{
		int now = Now;
		if (_horseScan == null || now - _horseScanAt > 400)
		{
			_horseScan = PedPool(now);
			_horseScanAt = now;
		}
		Vector3 b = N.Coords(victim);
		int result = 0;
		float num = radius;
		Ped[] horseScan = _horseScan;
		foreach (Ped ped in horseScan)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle != victim && N.Exists(handle) && !N.IsDead(handle))
			{
				float num2 = Dist(N.Coords(handle), b);
				if (!(num2 > num) && IsHorse(handle))
				{
					result = handle;
					num = num2;
				}
			}
		}
		return result;
	}

	private bool ResolveHorseHit(int victim, int damager, uint weapon, DamageKind kind, float dmg, out int horse)
	{
		horse = 0;
		if (!Cfg.HorseGuard || N.IsOnMount(victim))
		{
			return false;
		}
		if (damager != 0 && damager != victim && IsHorse(damager))
		{
			horse = damager;
			return true;
		}
		if (IsGunWeapon(weapon) || kind == DamageKind.Fire || kind == DamageKind.Melee)
		{
			return false;
		}
		if (damager != 0 && damager != victim && N.Exists(damager) && N.IsPed(damager) && !N.IsAnimal(damager))
		{
			return false;
		}
		if (victim == _player && Now - _lastShotMs < 300 && kind == DamageKind.Gun)
		{
			return false;
		}
		horse = NearestHorse(victim, Cfg.HorseBumpRadius);
		return horse != 0;
	}

	private void GuardHorseHit(int victim, float dmg)
	{
		if (!N.Exists(victim) || N.IsDead(victim))
		{
			return;
		}
		int num = Math.Max(100, N.MaxHealth(victim));
		int num2 = N.Health(victim);
		Snap value;
		int num3 = ((_snap.TryGetValue(victim, out value) && value.Hp > num2) ? value.Hp : (num2 + (int)Math.Ceiling(dmg)));
		if (victim == _player && _lastPlayerHp > num2)
		{
			num3 = Math.Max(num3, _lastPlayerHp);
		}
		int horseKickCap = Cfg.HorseKickCap;
		int val = (int)((float)num * Cfg.HorseFloorFraction);
		int num4 = Math.Min(num3, Math.Max(num3 - horseKickCap, val));
		if (num2 < num4)
		{
			N.SetHealth(victim, Math.Min(num, num4), 0);
			_snap[victim] = new Snap
			{
				Hp = N.Health(victim),
				Dead = false,
				SeenMs = Now
			};
			if (victim == _player)
			{
				_lastPlayerHp = N.Health(victim);
			}
			Log.Info("horse: " + ((victim == _player) ? "PLAYER" : ("ped " + victim)) + " game took " + (num3 - num2) + " hp, capped to " + horseKickCap + " -> hp " + num4 + " (floor " + val + ")");
		}
	}

	private void DrivePlayerHealth(Patient p, string pendingDeath, float dtSec)
	{
		if (!p.IsPlayer || !N.Exists(p.Ped) || N.IsDead(p.Ped))
		{
			return;
		}
		int num;
		int num2;
		try
		{
			num = N.Health(p.Ped);
			num2 = Math.Max(1, N.MaxHealth(p.Ped));
		}
		catch
		{
			return;
		}
		if (num <= 0)
		{
			return;
		}
		int now = Now;
		int num3;
		if (DownedModPresent(now))
		{
			num3 = (PlayerDownedByMod() ? 1 : 0);
			if (num3 != 0)
			{
				_downedSeenAt = now;
			}
		}
		else
		{
			num3 = 0;
		}
		if (num3 != 0 || now - _downedSeenAt < 3000)
		{
			_lastPlayerHp = num;
			_playerDrainCarry = 0f;
			return;
		}
		if (pendingDeath != null && !p.PlayerBrainGunshotKill && _downedIsDowned != null && Cfg.HandOffToDowned)
		{
			pendingDeath = null;
		}
		if (_lastPlayerHp > 0 && num - _lastPlayerHp >= Math.Max(Cfg.TonicMinHeal, (int)((float)num2 * 0.12f)) && now - _playerHpWriteAt > 1000)
		{
			OnPlayerTonic(p, num - _lastPlayerHp, num2);
		}
		_lastPlayerHp = num;
		if (!Cfg.PlayerHealthFollowsWounds)
		{
			return;
		}
		float num4 = Math.Max(0f, Math.Min(1f, p.Blood / 100f));
		float num5 = 0f;
		foreach (Wound wound in p.Wounds)
		{
			WoundRule woundRule = R.R(wound.Type);
			if (woundRule.DeathSeconds > 0f && (wound.Type != WoundType.Lung || !wound.Sealed) && (wound.Type != WoundType.Heart || !R.HeartTreatable || !wound.Stabilized))
			{
				num5 = Math.Max(num5, wound.TimerSec / woundRule.DeathSeconds);
			}
		}
		int num6 = (int)Math.Ceiling((float)num2 * num4);
		if (num5 > 0f)
		{
			num6 = Math.Min(num6, (int)Math.Ceiling((float)num2 * (1f - num5)));
		}
		if (pendingDeath != null)
		{
			num6 = 0;
		}
		num6 = Math.Max((pendingDeath == null) ? 1 : 0, num6);
		if (num <= num6)
		{
			_playerDrainCarry = 0f;
			return;
		}
		float num7 = Cfg.PlayerHealthDrainPerSec * ((num5 > 0.6f) ? 3f : 1f);
		_playerDrainCarry += (float)num2 * num7 * dtSec;
		int num8 = (int)_playerDrainCarry;
		if ((num8 >= 1 || pendingDeath != null) && (pendingDeath != null || now - _playerHpWriteAt >= Cfg.PlayerHealthWriteMinMs))
		{
			_playerDrainCarry -= num8;
			int hp = ((pendingDeath != null) ? num6 : Math.Max(num6, num - num8));
			N.SetHealth(p.Ped, hp, 0);
			_playerHpWriteAt = now;
			_lastPlayerHp = N.Health(p.Ped);
			_snap[p.Ped] = new Snap
			{
				Hp = _lastPlayerHp,
				Dead = false,
				SeenMs = now
			};
			ClearPlayerDamageRecord();
			Log.Dbg("player hp " + num + " -> " + _lastPlayerHp + " (target " + num6 + ", blood " + p.Blood.ToString("0") + "%, urgent " + num5.ToString("0.00") + ")");
		}
	}

	private float PlayerMoveCap(Patient p)
	{
		bool flag = p.Wounds.Any((Wound w) => Names.IsLeg(w.Part) && ((w.Type == WoundType.Fracture && !w.Splinted) || w.Tourniquet || w.LimbLost));
		bool flag2 = p.Wounds.Any((Wound w) => Names.IsLeg(w.Part) && w.Type != WoundType.Bruise && (w.Type != WoundType.Flesh || !w.Bandaged || !Cfg.BandagedFleshLegRuns));
		bool flag3 = ShockWalk(p);
		bool flag4 = ShockJog(p);
		float result = 3f;
		if (AdrenUpActive)
		{
			return 3f;
		}
		if (AdrenCrashActive)
		{
			return 1f;
		}
		if (Cfg.PlayerLegEffects && (flag || flag3))
		{
			result = ((TonicActive || (PainkillerActive && Cfg.PainkillerNoLimp)) ? 2f : 1f);
		}
		else if (Cfg.PlayerLegEffects && (flag2 || flag4))
		{
			result = ((TonicActive || (PainkillerActive && Cfg.PainkillerNoLimp)) ? 3f : 2f);
		}
		return result;
	}

	private static bool ControlEnabled(uint action)
	{
		try
		{
			return Function.Call<bool>(2083596516048037337uL, new InputArgument[2] { 0, action });
		}
		catch
		{
			return true;
		}
	}

	private bool OverlayBlocked(int now)
	{
		if (!Cfg.HideUnderOtherPanels)
		{
			return false;
		}
		bool flag = false;
		try
		{
			flag = Function.Call<bool>(6004288782981637166uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		bool flag2 = !ControlEnabled(2844205919u) && !ControlEnabled(1301263553u) && !ControlEnabled(130948705u);
		if (flag || flag2)
		{
			_overlayBlockedSeen = now;
		}
		return now - _overlayBlockedSeen < 300;
	}

	private void PrepareWoundDeath(Patient p, string cause)
	{
		if (!Cfg.CleanDeathCause || p.IsPlayer || (cause != null && cause.IndexOf("beating", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			return;
		}
		try
		{
			Function.Call(13481996613686590735uL, p.Ped);
			Function.Call(10301623148778549275uL, p.Ped);
		}
		catch
		{
		}
	}

	private void LogDeathCause(Patient p)
	{
		try
		{
			uint num = Function.Call<uint>(1657294059935554649uL, new InputArgument[1] { p.Ped });
			int num2 = Function.Call<int>(10648961764697600652uL, new InputArgument[1] { p.Ped });
			Log.Info("death record ped " + p.Ped + ": game cause 0x" + num.ToString("X8") + " source " + num2 + ((num == 2725352035u) ? " (fist/boot - enRAGE will say knocked out)" : ""));
		}
		catch
		{
		}
	}

	private bool DownedModPresent(int now)
	{
		if (!Cfg.HandOffToDowned)
		{
			return false;
		}
		if (_downedIsDowned == null && now >= _downedNextTry)
		{
			_downedNextTry = now + 3000;
			try
			{
				_downedIsDowned = AppDomain.CurrentDomain.GetData("DownedMod.v1.IsDowned") as Func<bool>;
			}
			catch
			{
			}
			if (_downedIsDowned != null && !_downedLogged)
			{
				_downedLogged = true;
				Log.Info("Downed mod found: lethal player wounds go to Downed (hp -> " + Cfg.HandOffHealth + ") instead of killing you.");
			}
		}
		return _downedIsDowned != null;
	}

	internal bool PlayerDownedByMod()
	{
		if (_downedIsDowned == null)
		{
			return false;
		}
		try
		{
			return _downedIsDowned();
		}
		catch
		{
			_downedIsDowned = null;
			return false;
		}
	}

	private bool HandOffToDowned(Patient p, string cause)
	{
		int now = Now;
		if (!p.IsPlayer || !DownedModPresent(now))
		{
			return false;
		}
		if (PlayerDownedByMod())
		{
			_handoffAt = 0;
			return true;
		}
		if (_handoffAt != 0 && now - _handoffAt < Cfg.HandOffTimeoutMs)
		{
			return true;
		}
		if (_handoffAt != 0 && now - _handoffAt >= Cfg.HandOffTimeoutMs)
		{
			Log.Info("handoff: Downed did not take the player within " + Cfg.HandOffTimeoutMs + " ms (mounted/mission/off?) - normal death (" + cause + ")");
			_handoffAt = 0;
			return false;
		}
		int num = 0;
		try
		{
			num = N.Health(p.Ped);
		}
		catch
		{
		}
		int num2 = Math.Max(1, Math.Min(num - 1, Cfg.HandOffHealth));
		try
		{
			if (num > num2)
			{
				N.SetHealth(p.Ped, num2, 0);
			}
		}
		catch
		{
		}
		_lastPlayerHp = num2;
		_playerHpWriteAt = now;
		_snap[p.Ped] = new Snap
		{
			Hp = num2,
			Dead = false,
			SeenMs = now
		};
		_handoffAt = now;
		_handoffCount++;
		Log.Info("handoff: PLAYER would die (" + cause + ") - hp " + num + " -> " + num2 + ", Downed takes over (#" + _handoffCount + ")");
		Hint("You collapse: " + cause + ".");
		return true;
	}

	private void OnPlayerPatchedByMod(Patient p)
	{
		if (!p.IsPlayer)
		{
			return;
		}
		float num = Math.Max(0f, Math.Min(1f, Cfg.DownedPatchTimerFraction));
		int num2 = 0;
		foreach (Wound wound in p.Wounds)
		{
			WoundRule woundRule = R.R(wound.Type);
			if (woundRule.DeathSeconds > 0f && wound.TimerSec > woundRule.DeathSeconds * num)
			{
				wound.TimerSec = woundRule.DeathSeconds * num;
				num2++;
			}
		}
		_handoffAt = 0;
		if (num2 > 0)
		{
			Log.Info("player patched up via Downed: " + num2 + " death timer(s) set back to " + (num * 100f).ToString("0") + "%");
		}
	}

	private void RegenGate(int now, Patient p)
	{
		if (!Cfg.RegenGate || _player == 0)
		{
			return;
		}
		float num = Cfg.RegenFreeMult;
		string text = "free";
		if (Cfg.NpcWeaponDamageMult > 0f && now >= _aiDmgAt)
		{
			_aiDmgAt = now + 10000;
			try
			{
				Function.Call(1954045745482663201uL, Cfg.NpcWeaponDamageMult);
			}
			catch
			{
			}
		}
		if (Cfg.RegenBlockWhileBleeding && p != null && p.State == PatientState.Alive && (p.TotalBleed(R) > 0.0001f || p.Blood < 99f))
		{
			num = 0f;
			text = ((p.TotalBleed(R) > 0.0001f) ? "bleeding" : "blood low");
		}
		else if (Cfg.RegenBlockInCombat && InCombatNow(now))
		{
			num = 0f;
			text = "combat";
		}
		if (Math.Abs(num - _regenSet) < 0.001f && now < _regenAssertAt)
		{
			return;
		}
		try
		{
			Function.Call(9843112061864734942uL, Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>()), num);
			if (Math.Abs(num - _regenSet) >= 0.001f)
			{
				Log.Dbg("regen x" + num.ToString("0") + " (" + text + ")");
			}
			_regenSet = num;
			_regenWhy = text;
			_regenAssertAt = now + 3000;
		}
		catch (Exception ex)
		{
			Log.Error("regen gate: " + ex.Message);
			Cfg.RegenGate = false;
		}
	}

	private bool InCombatNow(int now)
	{
		if (now - _lastShotMs < 8000)
		{
			return true;
		}
		try
		{
			return Function.Call<int>(6055009608815376567uL, new InputArgument[2] { _player, 0 }) > 0;
		}
		catch
		{
			return false;
		}
	}

	private void RegenRestore()
	{
		if (!(_regenSet < 0f) && !(_regenSet >= 0.999f))
		{
			try
			{
				Function.Call(9843112061864734942uL, Function.Call<int>(2413539917624349501uL, Array.Empty<InputArgument>()), 1f);
			}
			catch
			{
			}
			_regenSet = -1f;
		}
	}

	private void CareOptions(List<TreatOption> list, Patient p, bool self)
	{
		if (p == null)
		{
			return;
		}
		int now = Now;
		string state;
		if (self)
		{
			if (Cfg.StimulantEnabled && (p.Wounds.Any((Wound w) => w.Type != WoundType.Bruise) || p.Blood < 90f))
			{
				list.Add(StimOption(p, now));
			}
			DrugCareOptions0999(list);
		}
		else if (Cfg.ReviveEnabled && p.State != PatientState.Dead && !p.IsPlayer && N.Exists(p.Ped) && !N.IsDead(p.Ped) && ReviveApplies(p, out state))
		{
			TreatOption treatOption = new TreatOption
			{
				Kind = TreatKind.Revive,
				Label = "Wake him (needle)",
				DurationMs = Cfg.ReviveMs
			};
			if (now < p.StimUntilMs)
			{
				treatOption.Blocked = "needle still working";
			}
			else if (!Sup.HasFor(TreatKind.Revive))
			{
				treatOption.Blocked = Treatment.NeedText(TreatKind.Stimulant);
			}
			list.Insert(0, treatOption);
		}
	}

	private TreatOption StimOption(Patient p, int now)
	{
		TreatOption treatOption = new TreatOption
		{
			Kind = TreatKind.Stimulant,
			Label = "Inject stimulant",
			DurationMs = Cfg.StimulantMs
		};
		if (p != null && now < p.StimUntilMs)
		{
			treatOption.Blocked = "working, " + (p.StimUntilMs - now) / 1000 + "s";
		}
		else if (p != null && now < p.StimCrashUntilMs)
		{
			treatOption.Blocked = "too soon, " + (p.StimCrashUntilMs - now) / 1000 + "s";
		}
		else if (!Sup.HasFor(TreatKind.Stimulant))
		{
			treatOption.Blocked = Treatment.NeedText(TreatKind.Stimulant);
		}
		return treatOption;
	}

	private bool ReviveApplies(Patient p, out string state)
	{
		state = null;
		int ped = p.Ped;
		if (IsLeftForDead(ped))
		{
			state = "left for dead";
			return true;
		}
		if (OrgOn)
		{
			if (OrgIsOut(ped, out var why))
			{
				state = why;
				return true;
			}
			if (_org.TryGetValue(ped, out var value) && value.Down && value.DownWhy != null && value.Stage == 2)
			{
				state = "down, class III shock";
				return true;
			}
			return false;
		}
		if (IsDowned(ped) && N.IsRagdoll(ped) && N.Speed(ped) < 0.05f)
		{
			state = "out (ragdoll, hp mode)";
			return true;
		}
		return false;
	}

	private string ReviveVerdict(Patient p)
	{
		Rules rules = RulesFor(p);
		string text = p.Unsurvivable(rules);
		if (text != null)
		{
			return text;
		}
		if (OrgOn && _org.TryGetValue(p.Ped, out var value) && value.DownWhy != null && value.DownWhy.StartsWith("cervical@"))
		{
			return "high spinal cord - he can't breathe on his own";
		}
		if (p.Wounds.Any((Wound w) => w.Type == WoundType.Lung && !w.Sealed))
		{
			return "chest still open - seal it first";
		}
		if (p.ExternalBleed(rules) > Cfg.ReviveMaxExternalBleed)
		{
			return "still bleeding out - stop the bleeding first";
		}
		float num = 100f - p.Blood;
		if (num > Cfg.ReviveMaxLoss)
		{
			return "lost too much blood (" + (int)num + "%)";
		}
		foreach (Wound wound in p.Wounds)
		{
			WoundRule woundRule = rules.R(wound.Type);
			if (woundRule.DeathSeconds > 0f && wound.TimerSec >= woundRule.DeathSeconds * 0.85f)
			{
				return Names.Wound(wound.Type) + " - too far gone";
			}
		}
		return null;
	}

	private string ApplyCare(Patient p, TreatOption opt, bool self)
	{
		if (DoctorDrug.Is(opt.Kind))
		{
			return ApplyDoctorDrug0999(p, opt);
		}
		int now = Now;
		if (opt.Kind == TreatKind.Stimulant)
		{
			string text = Sup.Use(TreatKind.Stimulant);
			float blood = p.Blood;
			p.StimUntilMs = now + Cfg.StimulantSeconds * 1000;
			p.StimCrashUntilMs = p.StimUntilMs + Cfg.StimulantCrashSeconds * 1000;
			p.StimMaskLoss = Math.Max(0f, Cfg.StimulantShockMask);
			p.StimBleedMult = Math.Max(1f, Cfg.StimulantBleedMult);
			try
			{
				N.ChangeStamina(p.Ped, Cfg.StimulantStamina);
			}
			catch
			{
			}
			Log.Info("care: STIMULANT " + (self ? "self" : ("ped " + p.Ped)) + " (" + text + ") blood " + blood.ToString("0") + "% shock-mask " + p.StimMaskLoss.ToString("0") + "% for " + Cfg.StimulantSeconds + "s, bleed x" + p.StimBleedMult.ToString("0.00") + ", crash " + Cfg.StimulantCrashSeconds + "s after | " + Sup.Summary());
			return "Stimulant in. Pain dulled, heart racing - not a fix (" + Cfg.StimulantSeconds + "s).";
		}
		if (opt.Kind == TreatKind.Revive)
		{
			string text2 = Sup.Use(TreatKind.Revive);
			ReviveApplies(p, out var state);
			string text3 = ReviveVerdict(p);
			Rules rules = RulesFor(p);
			if (text3 != null)
			{
				int num = 0;
				foreach (Wound wound in p.Wounds)
				{
					WoundRule woundRule = rules.R(wound.Type);
					if (woundRule.DeathSeconds > 0f && wound.TimerSec > 0f)
					{
						wound.TimerSec = Math.Max(0f, wound.TimerSec - woundRule.DeathSeconds * Cfg.PartialTimerRelief);
						num++;
					}
				}
				p.StimUntilMs = now + 30000;
				p.StimMaskLoss = Math.Min(3f, Cfg.ReviveMaskLoss);
				p.StimBleedMult = 1f;
				Log.Info("care: REVIVE ped " + p.Ped + " (" + state + ", " + text2 + ") NOT survivable: " + text3 + " -> partial: " + num + " death clock(s) wound back " + (int)(Cfg.PartialTimerRelief * 100f) + "%, blood " + p.Blood.ToString("0") + "%");
				return "He won't come round: " + text3 + ". Bought him a little time.";
			}
			int ped = p.Ped;
			Org value2;
			if (_lfd.TryGetValue(ped, out var value))
			{
				Wake(value);
			}
			else if (OrgOn && _org.TryGetValue(ped, out value2))
			{
				float num2 = 100f - p.Blood;
				float val = Math.Max(Cfg.ReviveMaskLoss, num2 - (Cfg.Org.WakeLoss - 1f));
				val = Math.Min(val, Cfg.ReviveMaskLoss + 6f);
				p.StimUntilMs = now + Cfg.ReviveSeconds * 1000;
				p.StimCrashUntilMs = p.StimUntilMs + Cfg.StimulantCrashSeconds * 1000;
				p.StimMaskLoss = val;
				p.StimBleedMult = Math.Max(1f, Cfg.StimulantBleedMult);
				value2.NextKoMs = now + 4000;
			}
			else
			{
				try
				{
					N.ReviveInjured(ped);
					int num3 = Math.Max(100, N.MaxHealth(ped));
					N.SetHealth(ped, Math.Max(N.Health(ped), (int)((float)num3 * Cfg.ReviveHealthFraction)), 0);
					if (!IsHostage(ped) && !N.IsHogtied(ped))
					{
						N.ClearTasks(ped);
					}
				}
				catch (Exception ex)
				{
					Log.Error("revive hp-mode: " + ex.Message);
				}
			}
			Log.Info("care: REVIVE ped " + ped + " (" + state + ", " + text2 + ") survivable -> coming round; blood " + p.Blood.ToString("0") + "%, symptoms masked " + p.StimMaskLoss.ToString("0") + "% for " + Cfg.ReviveSeconds + "s | " + Sup.Summary());
			Raise("revived", p, "needle", _player);
			return "He's coming round. Still weak. " + DoctorOptionHint(ped);
		}
		return "";
	}

	private void CareTick(int now, float dtSec)
	{
		try
		{
			HoleTick(now);
		}
		catch (Exception ex)
		{
			Log.Error("holes tick: " + ex.Message);
		}
		try
		{
			PropsTick(now);
		}
		catch (Exception ex2)
		{
			Log.Error("props tick: " + ex2.Message);
		}
		try
		{
			BluntKoTick(now);
			KoDiagTick(now);
			KoClipTick(now);
			KoPunchTick(now);
			WanderAfterKoTick(now);
			PostureTick(now);
			HealerTick(now);
			TonicTick(now);
		}
		catch (Exception exTt)
		{
			Log.Error("blunt ko tick: " + exTt.Message);
		}
		try
		{
			FaintTick0994(now);
		}
		catch (Exception ex3)
		{
			Log.Error("[FAINT] " + ex3.Message);
		}
		foreach (Patient value in Patients.Values)
		{
			if (value.StimUntilMs != 0 && now >= value.StimUntilMs && (value.StimMaskLoss != 0f || value.StimBleedMult != 1f))
			{
				value.StimMaskLoss = 0f;
				value.StimBleedMult = 1f;
				Log.Info("care: stimulant wore off " + (value.IsPlayer ? "PLAYER" : ("ped " + value.Ped)) + " (blood " + value.Blood.ToString("0") + "%)");
				if (value.IsPlayer)
				{
					Hint("The stimulant wears off.");
				}
			}
			if (value.IsPlayer && value.StimUntilMs != 0 && now >= value.StimUntilMs && now < value.StimCrashUntilMs)
			{
				try
				{
					N.ChangeStamina(value.Ped, -1.5f * dtSec);
				}
				catch
				{
				}
			}
		}
	}

	private bool PlayerShock(Patient p)
	{
		if (p == null)
		{
			return false;
		}
		if (AdrenUpActive)
		{
			return false;
		}
		return p.Blood + p.StimMaskLoss + TonicShockMask() < R.ShockBlood;
	}

	internal bool IsPosse(int ped)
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
		try
		{
			int num = Function.Call<int>(11217113728381725647uL, new InputArgument[1] { N.PlayerId() });
			return Function.Call<bool>(11218499898526077329uL, new InputArgument[3] { ped, num, false });
		}
		catch
		{
			return false;
		}
	}

	private void QuickStimulant()
	{
		if (!Cfg.StimulantEnabled || _player == 0 || N.IsDead(_player) || _action != null)
		{
			return;
		}
		if (N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player))
		{
			Hint("Get down first.");
			return;
		}
		if (!Patients.TryGetValue(_player, out var value))
		{
			value = Track(_player, isPlayer: true);
			if (value == null)
			{
				return;
			}
		}
		TreatOption treatOption = StimOption(value, Now);
		if (treatOption.Blocked != null)
		{
			Hint("Stimulant: " + treatOption.Blocked);
			Log.Info("care: quick stimulant blocked: " + treatOption.Blocked);
			return;
		}
		if (_menuOpen)
		{
			CloseMenu();
		}
		Log.Info("treat attempt self: Inject stimulant (quick key) -> started");
		StartAction(value, self: true, new List<TreatOption> { treatOption });
	}

	private void StepAnim(ActionRun a, TreatOption cur, out string dict, out string anim, out string end, out int flags)
	{
		dict = a.DefDict;
		anim = a.DefAnim;
		end = null;
		flags = 1;
		if (!Cfg.CareAnims || cur == null || cur.IsExamine)
		{
			return;
		}
		bool self = a.Self;
		if (DoctorDrug.Is(cur.Kind) && TryDrinkInteraction09101(cur.Kind))
		{
			dict = null;
			anim = null;
			return;
		}
		if (DoctorDrug.Is(cur.Kind))
		{
			dict = Cfg.StimulantDict;
			anim = (((N.HeldWeapon(_player) == 0 || N.HeldWeapon(_player) == 2725352035u) && !string.IsNullOrEmpty(Cfg.StimulantAnimUnarmed)) ? Cfg.StimulantAnimUnarmed : Cfg.StimulantAnim);
			flags = 48;
			return;
		}
		switch (cur.Kind)
		{
		case TreatKind.Stimulant:
			dict = Cfg.StimulantDict;
			anim = (((N.HeldWeapon(_player) == 0 || N.HeldWeapon(_player) == 2725352035u) && !string.IsNullOrEmpty(Cfg.StimulantAnimUnarmed)) ? Cfg.StimulantAnimUnarmed : Cfg.StimulantAnim);
			flags = 48;
			break;
		case TreatKind.Revive:
			dict = Cfg.ReviveDict;
			anim = ReviveClip(a.P.Ped);
			flags = 2;
			break;
		case TreatKind.Tourniquet:
			if (!self || Cfg.TourniquetSelfAnim)
			{
				dict = Cfg.TourniquetDict;
				anim = Cfg.TourniquetAnim;
				end = (string.IsNullOrEmpty(Cfg.TourniquetEndAnim) ? null : Cfg.TourniquetEndAnim);
			}
			break;
		case TreatKind.Bandage:
		case TreatKind.Splint:
		case TreatKind.ChestSeal:
		case TreatKind.Disinfect:
		case TreatKind.Stabilize:
			if (!self)
			{
				dict = Cfg.TendDict;
				anim = Cfg.TendAnim;
			}
			break;
		case TreatKind.StopBleeding:
		case TreatKind.Cpr:
			break;
		}
	}

	private string ReviveClip(int target)
	{
		try
		{
			Vector3 vector = N.Coords(_player);
			Vector3 vector2 = N.Coords(target);
			float num = vector2.X - vector.X;
			float num2 = vector2.Y - vector.Y;
			float num3 = (float)Math.Sqrt(num * num + num2 * num2);
			if (num3 < 0.05f)
			{
				return "revive_r_front";
			}
			num /= num3;
			num2 /= num3;
			float num4 = ENTITY.GET_ENTITY_HEADING(_player) * (float)Math.PI / 180f;
			float num5 = 0f - (float)Math.Sin(num4);
			float num6 = (float)Math.Cos(num4);
			float num7 = (float)Math.Cos(num4);
			float num8 = (float)Math.Sin(num4);
			float num9 = num * num5 + num2 * num6;
			float num10 = num * num7 + num2 * num8;
			if (num9 < -0.3f)
			{
				N.TurnToFace(_player, target, 600);
				return (num10 >= 0f) ? "revive_r_front" : "revive_l_front";
			}
			bool flag = num9 >= Math.Abs(num10);
			string text = ((num10 >= 0f) ? (flag ? "revive_r_front" : "revive_r_right") : (flag ? "revive_l_front" : "revive_l_left"));
			Log.Dbg("care: revive side fwd=" + num9.ToString("0.00") + " right=" + num10.ToString("0.00") + " -> " + text);
			return text;
		}
		catch
		{
			return "revive_r_front";
		}
	}

	private void SetStepAnim(ActionRun a, int now)
	{
		TreatOption current = a.Current;
		StepAnim(a, current, out var dict, out var anim, out var end, out var flags);
		if (dict != null && !N.AnimDictExists(dict))
		{
			Log.Info("care: anim dict " + dict + " missing, using default treat anim");
			dict = a.DefDict;
			anim = a.DefAnim;
			end = null;
			flags = 1;
		}
		if (!(dict == a.Dict) || !(anim == a.Anim) || !a.AnimStarted || end != null || a.EndAnim != null || flags != a.Flags)
		{
			if (a.AnimStarted && a.Dict != null)
			{
				try
				{
					N.StopAnim(_player, a.Dict, a.Anim);
				}
				catch
				{
				}
			}
			a.Dict = dict;
			a.Anim = anim;
			a.Flags = flags;
			a.AnimStarted = false;
			a.AnimDeadline = now + 1500;
			if (dict != null)
			{
				N.RequestAnimDict(dict);
				a.Dicts.Add(dict);
			}
		}
		a.EndAnim = end;
		a.EndPlayed = false;
		a.EndAt = ((end != null) ? (a.StepEnds - Math.Max(0, Cfg.TourniquetEndMs)) : int.MaxValue);
		StopPatientAnim(a);
		if (Cfg.CareAnims && Cfg.TendPatientAnim && !a.Self && current != null && !current.IsExamine && dict == Cfg.TendDict && !string.IsNullOrEmpty(Cfg.TendPatientClip))
		{
			int ped = a.P.Ped;
			if (N.Exists(ped) && !N.IsDead(ped) && !N.IsRagdoll(ped) && !N.IsHogtied(ped) && !IsHostage(ped) && !N.IsInWrithe(ped) && !OrgIsOut(ped) && (!OrgOn || !_org.TryGetValue(ped, out var value) || !value.Down))
			{
				a.PatientDict = Cfg.TendDict;
				a.PatientAnim = Cfg.TendPatientClip;
				a.PatientStarted = false;
			}
		}
		Log.Info("care: step " + ((current != null) ? current.Kind.ToString() : "?") + " anim " + (dict ?? "none") + "/" + (anim ?? "-") + ((end != null) ? (" -> " + end) : "") + " flags " + flags + ((a.PatientAnim != null) ? (" | patient " + a.PatientAnim) : ""));
	}

	private void StepAnimTick(ActionRun a, int now)
	{
		if (a.Dict == null)
		{
			DrinkVerify09101(a, now);
			return;
		}
		if (!a.AnimStarted)
		{
			if (N.AnimDictLoaded(a.Dict))
			{
				N.PlayAnim(_player, a.Dict, a.Anim, -1, a.Flags);
				a.AnimStarted = true;
				a.VerifyAt = now + 700;
			}
			else if (now > a.AnimDeadline)
			{
				Log.Info("anim dict " + a.Dict + " didn't load in time; no animation.");
				a.Dict = null;
				return;
			}
		}
		if (a.AnimStarted && a.VerifyAt != 0 && now >= a.VerifyAt)
		{
			a.VerifyAt = 0;
			bool flag = N.IsPlayingAnim(_player, a.Dict, a.Anim);
			Log.Info("care: anim check " + a.Dict + "/" + a.Anim + " playing=" + flag + (flag ? "" : " [NOT PLAYING - clip may not suit the player ped]"));
		}
		if (a.EndAnim != null && !a.EndPlayed && a.AnimStarted && now >= a.EndAt)
		{
			a.EndPlayed = true;
			try
			{
				N.StopAnim(_player, a.Dict, a.Anim);
			}
			catch
			{
			}
			a.Anim = a.EndAnim;
			N.PlayAnim(_player, a.Dict, a.Anim, -1, 2);
		}
		if (a.PatientAnim == null || a.PatientStarted || !N.AnimDictLoaded(a.PatientDict) || !N.Exists(a.P.Ped))
		{
			return;
		}
		a.PatientStarted = true;
		try
		{
			N.PlayAnim(a.P.Ped, a.PatientDict, a.PatientAnim, -1, 1);
		}
		catch
		{
		}
	}

	private void StopPatientAnim(ActionRun a)
	{
		if (a.PatientAnim != null && a.PatientStarted)
		{
			try
			{
				if (N.Exists(a.P.Ped))
				{
					N.StopAnim(a.P.Ped, a.PatientDict, a.PatientAnim);
				}
			}
			catch
			{
			}
		}
		a.PatientAnim = null;
		a.PatientDict = null;
		a.PatientStarted = false;
	}

	private void CareTopUp()
	{
		if (!Cfg.TopUpOnce || _topUpDone || Sup.Infinite)
		{
			return;
		}
		_topUpDone = true;
		string text = Sup.OwnSummary();
		Action<TreatKind, int> obj = delegate(TreatKind k, int n)
		{
			if (Sup.Own(k) < n)
			{
				Sup.Count[k] = Math.Min(Cfg.MaxCarry, n);
			}
		};
		obj(TreatKind.Bandage, Cfg.TopUpBandages);
		obj(TreatKind.Tourniquet, Cfg.TopUpTourniquets);
		obj(TreatKind.ChestSeal, Cfg.TopUpChestSeals);
		obj(TreatKind.Stimulant, Cfg.TopUpStimulants);
		Log.Info("care: one-time 0.6.7 top-up: " + text + " -> " + Sup.OwnSummary());
		SaveSupplies();
	}

	internal string PulseQuery(int ped)
	{
		if (!Patients.TryGetValue(ped, out var value) || value.State != PatientState.Dead)
		{
			return "";
		}
		Rules r = RulesFor(value);
		bool flag = value.Revivable(r);
		return ";nopulse=1;revivable=" + (flag ? 1 : 0) + (flag ? (";cprleft=" + value.ReviveSecondsLeft(r)) : "") + ";status=" + value.DeadHeadline(r) + ";revivestatus=" + (flag ? "no-pulse" : "dead-final");
	}

	private static int HoleZone(BodyPart part)
	{
		switch (part)
		{
		case BodyPart.Head:
		case BodyPart.Neck:
			return 1;
		case BodyPart.LUpperArm:
		case BodyPart.LForearm:
		case BodyPart.LHand:
			return 2;
		case BodyPart.RUpperArm:
		case BodyPart.RForearm:
		case BodyPart.RHand:
			return 3;
		case BodyPart.LThigh:
		case BodyPart.LCalf:
		case BodyPart.LFoot:
			return 4;
		case BodyPart.RThigh:
		case BodyPart.RCalf:
		case BodyPart.RFoot:
			return 5;
		default:
			return 0;
		}
	}

	private static float Frac(float x)
	{
		x %= 1f;
		if (!(x < 0f))
		{
			return x;
		}
		return x + 1f;
	}

	private void QueueHoleDecals(int ped, List<HitResult> results, CaliberProfile prof)
	{
		if (!HolesRepaint || results == null || results.Count == 0)
		{
			try
			{
				QueueSmallEntries(ped, results, prof);
			}
			catch (Exception ex)
			{
				Log.Error("small entry queue: " + ex.Message);
			}
			try
			{
				QueueVanillaExits(ped, results, prof);
			}
			catch (Exception ex2)
			{
				Log.Error("exit hole queue: " + ex2.Message);
			}
			try
			{
				QueueChestEntries(ped, results, prof);
			}
			catch (Exception ex3)
			{
				Log.Error("chest entry queue: " + ex3.Message);
			}
			try
			{
				RememberTorsoHoles09979(ped, results, prof);
				return;
			}
			catch (Exception ex4)
			{
				Log.Dbg("torso holes: " + ex4.Message);
				return;
			}
		}
		try
		{
			bool flag = prof != null && prof.Pellets > 1;
			if (!_holes.TryGetValue(ped, out var value))
			{
				if (_holes.Count > 120)
				{
					_holes.Clear();
				}
				value = new List<Hole>();
				_holes[ped] = value;
			}
			foreach (HitResult result in results)
			{
				if (result.Part != 0)
				{
					int num = HoleZone(result.Part);
					bool flag2 = (result.Entry ?? "").IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0;
					float num2 = ((num <= 1) ? Frac(0.5f + Math.Max(-0.24f, Math.Min(0.24f, result.Lat)) + (flag2 ? 0.5f : 0f)) : (flag2 ? 0.75f : 0.25f));
					float v = ((num == 0) ? Math.Max(0.05f, Math.Min(0.95f, result.H)) : 0.5f);
					float num3 = Math.Abs(result.H * 997f + result.Lat * 131f) % 360f;
					string name = (flag ? Cfg.PelletHoleName : Cfg.EntryHoleName);
					float scale = (flag ? Cfg.PelletHoleScale : Cfg.EntryHoleScale);
					value.Add(new Hole
					{
						Zone = num,
						U = num2,
						V = v,
						Rot = num3,
						Scale = scale,
						Name = name
					});
					if (!result.Lodged && !string.IsNullOrEmpty(result.Exit) && !flag)
					{
						value.Add(new Hole
						{
							Zone = num,
							U = Frac(num2 + 0.5f),
							V = v,
							Rot = (num3 + 90f) % 360f,
							Scale = Cfg.ExitHoleScale,
							Name = Cfg.ExitHoleName
						});
					}
					_holeZonesDirty.Add(ped * 8 + num);
				}
			}
			_holeDue[ped] = Now + Cfg.HoleRepaintDelayMs;
		}
		catch (Exception ex5)
		{
			Log.Error("holes queue: " + ex5.Message);
		}
	}

	private void HoleTick(int now)
	{
		if (_holeDue.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (KeyValuePair<int, int> item in _holeDue)
		{
			if (now < item.Value)
			{
				continue;
			}
			(list ?? (list = new List<int>())).Add(item.Key);
			int key = item.Key;
			if (!N.Exists(key) || !_holes.TryGetValue(key, out var value))
			{
				continue;
			}
			for (int i = 0; i < 6; i++)
			{
				if (!_holeZonesDirty.Remove(key * 8 + i))
				{
					continue;
				}
				try
				{
					Function.Call(6261049720308292084uL, key, i);
					int num = 0;
					foreach (Hole item2 in value)
					{
						if (item2.Zone == i)
						{
							PaintHole(key, item2);
							num++;
						}
					}
					Log.Info("holes: ped " + key + " zone " + i + " repainted " + num + " hole(s) (entry x" + Cfg.EntryHoleScale.ToString("0.00") + ", exit x" + Cfg.ExitHoleScale.ToString("0.00") + ")");
				}
				catch (Exception ex)
				{
					Log.Error("holes paint: " + ex.Message);
				}
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item3 in list)
		{
			_holeDue.Remove(item3);
		}
	}

	private static void PaintHole(int ped, Hole h)
	{
		Function.Call(17225521098971257615uL, ped, h.Zone, h.U, h.V, h.Rot, Math.Max(0.01f, Math.Min(1f, h.Scale)), -1, 0f, h.Name);
	}

	private void HoleTest()
	{
		int num = FindPromptTarget(Now);
		if (num == 0 || !N.Exists(num))
		{
			Hint("Hole test: no one in front of you.");
			return;
		}
		try
		{
			PaintHole(num, new Hole
			{
				Zone = 0,
				U = 0.5f,
				V = 0.6f,
				Rot = 0f,
				Scale = Cfg.EntryHoleScale,
				Name = Cfg.EntryHoleName
			});
			PaintHole(num, new Hole
			{
				Zone = 0,
				U = 0f,
				V = 0.6f,
				Rot = 0f,
				Scale = Cfg.ExitHoleScale,
				Name = Cfg.ExitHoleName
			});
			Log.Info("holes: TEST on ped " + num + " entry '" + Cfg.EntryHoleName + "' x" + Cfg.EntryHoleScale + " (chest), exit '" + Cfg.ExitHoleName + "' x" + Cfg.ExitHoleScale + " (back)");
			Hint("Hole test painted: entry on his chest, exit on his back.");
		}
		catch (Exception ex)
		{
			Log.Error("holes test: " + ex.Message);
		}
	}

	private int _fistBehindLogged099117;

	private void MeleeGuardFrame()
	{
		if (_player == 0)
		{
			return;
		}
		try
		{
			uint w = N.HeldWeapon(_player);
			if (_unarmedHash == 0)
			{
				_unarmedHash = CaliberTable.Joaat("WEAPON_UNARMED");
			}
			bool flag = IsBladeCached(w);
			int num = 0;
			bool inGrapple = false;
			bool stealthBehind = false;
			float angle = 0f;
			float dist = 0f;
			if (Cfg.BluntAllowChoke && !flag)
			{
				num = ChokeTargetOf(out inGrapple, out stealthBehind, out angle, out dist);
			}
			bool flag2 = num != 0 && (inGrapple || stealthBehind);
			// 0.9.9.117 (Mike Q7: one punch from behind killed Augustus Tubbs). Standing behind a man no longer unlocks the
			// game's lethal takedown for bare fists - only a real choke grapple (or a blade) does. Wounds.ini [Melee] FistNoBehindKill=false undoes it.
			if (flag2 && Cfg.FistNoBehindKill099117 && !flag && !inGrapple && w == _unarmedHash)
			{
				flag2 = false;
				if (Now - _fistBehindLogged099117 > 30000)
				{
					_fistBehindLogged099117 = Now;
					Log.Info("[FISTKILL] behind ped " + num + " with bare fists - lethal takedown kept locked (punches stay non-lethal)");
				}
			}
			bool flag3 = MeleeGuard.ShouldSuppressLethal(Cfg.BluntNoLethalMelee, flag, Cfg.BluntAllowChoke, flag2);
			if (!flag3 && flag2 && !flag && WhipFixRule09976.KeepLethalSuppressed(WhipFixRule09976.NoWhipKill, Cfg.BluntNoLethalMelee, IsGunWeapon(w), flag))
			{
				flag3 = true;
			}
			if (flag3)
			{
				Function.Call(13972597501312313842uL, _player, 31, true);
				if (Cfg.BluntPreventTakedowns)
				{
					Function.Call(13972597501312313842uL, _player, 36, true);
				}
				if (Now - _meleeGuardLogged > 600000)
				{
					_meleeGuardLogged = Now;
					Log.Info("blunt: lethal melee actions suppressed for the player while not holding a blade (PRF 31" + (Cfg.BluntPreventTakedowns ? " + 36" : "") + ")");
				}
			}
			ApplyChokeVictimFlag(num, inGrapple, stealthBehind, angle, dist);
		}
		catch
		{
		}
	}

	private int ChokeTargetOf(out bool inGrapple, out bool stealthBehind, out float angle, out float dist)
	{
		inGrapple = false;
		stealthBehind = false;
		angle = 0f;
		dist = 0f;
		try
		{
			int num = N.Grappler(_player);
			if (num > 0 && num != _player && N.Exists(num) && !N.IsDead(num))
			{
				inGrapple = true;
				return num;
			}
		}
		catch
		{
		}
		int num2 = 0;
		float num3 = 999f;
		float bluntChokeRangeM = Cfg.BluntChokeRangeM;
		float bluntChokeBehindAngle = Cfg.BluntChokeBehindAngle;
		float num4 = bluntChokeRangeM * bluntChokeRangeM;
		Vector3 vector = default(Vector3);
		bool flag = false;
		try
		{
			vector = N.Coords(_player);
			flag = true;
		}
		catch
		{
		}
		for (int i = 0; i < _near.Count; i++)
		{
			int num5 = _near[i];
			if (num5 == 0 || num5 == _player)
			{
				continue;
			}
			try
			{
				if (N.Grappler(num5) == _player && N.Exists(num5) && !N.IsDead(num5))
				{
					inGrapple = true;
					return num5;
				}
			}
			catch
			{
			}
			if (!flag || (i < _nearHuman.Count && !_nearHuman[i]) || (i < _nearD2.Count && _nearD2[i] > num4))
			{
				continue;
			}
			try
			{
				if (N.Exists(num5) && !N.IsDead(num5) && N.IsPed(num5) && N.IsHuman(num5) && !ChokeSparesCaptive09982(num5))
				{
					Vector3 vector2 = N.Coords(num5);
					float num6 = vector.X - vector2.X;
					float num7 = vector.Y - vector2.Y;
					float num8 = (float)Math.Sqrt(num6 * num6 + num7 * num7);
					float num9 = MeleeGuard.BehindAngle(ENTITY.GET_ENTITY_HEADING(num5), vector2.X, vector2.Y, vector.X, vector.Y);
					if (MeleeGuard.IsStealthBehind(num9, num8, bluntChokeBehindAngle, bluntChokeRangeM) && num8 < num3)
					{
						num3 = num8;
						num2 = num5;
						angle = num9;
						dist = num8;
					}
				}
			}
			catch
			{
			}
		}
		if (num2 != 0)
		{
			stealthBehind = true;
		}
		return num2;
	}

	// 0.9.9.82 E-11 (Mike 22:49): choking a cuffed / hogtied captive from behind killed him. A captive is never a lethal choke target.
	private int _tonicRevertAt0985;

	private int _chokeSpareLogged;

	private bool ChokeSparesCaptive09982(int ped)
	{
		if (!Cfg.ChokeSparesCaptives)
		{
			return false;
		}
		bool cuffed = false;
		bool hog = false;
		try
		{
			cuffed = Function.Call<bool>(8423237306564019845uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			hog = N.IsHogtied(ped);
		}
		catch
		{
		}
		// 0.9.9.83: Walt Crane (22:49) was an Outfit captive, not cuffed or hogtied by the game, so the 0.9.9.82 check alone missed him. Ask Outfit and Hostage too.
		string other = null;
		if (!cuffed && !hog)
		{
			try
			{
				// Stability 14 Dec: Hostage owns captive state - ask HostageMod.v1.IsCaptive first, Outfit only if Hostage is not loaded.
				if ((AppDomain.CurrentDomain.GetData("HostageMod.v1.IsCaptive") ?? AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsCaptive")) is Func<int, bool> oc && oc(ped))
				{
					other = "Outfit captive";
				}
			}
			catch
			{
			}
			if (other == null)
			{
				try
				{
					if (AppDomain.CurrentDomain.GetData("HostageMod.v1.IsHandsUp") is Func<int, bool> hu && hu(ped))
					{
						other = "surrendered (Hostage)";
					}
				}
				catch
				{
				}
			}
			if (other == null)
			{
				try
				{
					if (AppDomain.CurrentDomain.GetData("HostageMod.v1.Held") is Func<int, string> hh)
					{
						string w = hh(ped);
						if (!string.IsNullOrEmpty(w))
						{
							other = "held (" + w + ")";
						}
					}
				}
				catch
				{
				}
			}
		}
		if (!cuffed && !hog && other == null)
		{
			return false;
		}
		if (_chokeSpareLogged != ped)
		{
			_chokeSpareLogged = ped;
			Log.Info("[CHOKE] ped " + ped + " is a captive (" + (cuffed ? "cuffed" : (hog ? "hogtied" : other)) + ") - no lethal choke on him (E-11)");
		}
		return true;
	}

	private void ApplyChokeVictimFlag(int target, bool inGrapple, bool stealthBehind, float angle, float dist)
	{
		if (target != _chokePed)
		{
			if (_chokePed != 0 && Cfg.BluntNoVanillaKnockout)
			{
				try
				{
					if (N.Exists(_chokePed))
					{
						Function.Call(1807067481085428835uL, _chokePed, 302, true);
					}
				}
				catch
				{
				}
			}
			if (_chokeOpen)
			{
				Log.Info("[CHOKE] lethal melee suppressed again (PRF 31) - left ped " + _chokePed);
				_chokeOpen = false;
			}
			_chokePed = target;
		}
		if (target == 0)
		{
			return;
		}
		bool flag = MeleeGuard.ShouldDisableVanillaKnockout(Cfg.BluntNoVanillaKnockout, Cfg.BluntAllowChoke, pedIsChokeTarget: true);
		if (!flag)
		{
			try
			{
				Function.Call(1807067481085428835uL, target, 302, false);
			}
			catch
			{
			}
		}
		if (!_chokeOpen || Now - _chokeLogged > 10000)
		{
			_chokeLogged = Now;
			_chokeOpen = true;
			string text = (inGrapple ? ("in grapple with ped " + target) : ("behind ped " + target + " (angle " + (int)angle + " deg, " + dist.ToString("0.0") + " m)"));
			Log.Info("[CHOKE] lethal melee allowed: " + text + " - PRF 31 skipped, victim PCF 302 " + (flag ? "kept" : "cleared"));
		}
	}

	private void BluntVictimFlags(int ped)
	{
		if (!Cfg.BluntNoVanillaKnockout)
		{
			return;
		}
		try
		{
			Function.Call(1807067481085428835uL, ped, 302, true);
		}
		catch
		{
		}
	}

	internal bool InBluntKo(int ped)
	{
		return _bluntKo.ContainsKey(ped);
	}

	private void HoldDown(int ped, int ms, string why)
	{
		if (ped == 0 || !N.Exists(ped) || N.IsDead(ped))
		{
			return;
		}
		int num = Now + Math.Max(1000, ms);
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
		}
		catch
		{
		}
		try
		{
			flag2 = PedIsCarried(ped) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		if (_bluntKo.TryGetValue(ped, out var value))
		{
			bool standingUpright = false;
			try
			{
				standingUpright = StandingUpright(ped);
			}
			catch
			{
			}
			if (KoVerdict.SkipRetask(alreadyHasKoRecord: true, standingUpright, flag || flag2))
			{
				if (num > value.Until)
				{
					value.Until = num;
				}
				Log.Dbg("blunt: ped " + ped + " KO record extended (" + why + ") - no re-task (skeleton2)");
				return;
			}
			_bluntKo.Remove(ped);
			try
			{
				SkKoEnd(ped, "stale KO while upright - fresh knockout");
			}
			catch
			{
			}
			Log.Info("blunt: ped " + ped + " stale KO record cleared (he is on his feet) - applying a fresh knockout (" + why + ")");
		}
		value = new BluntKo
		{
			Ped = ped,
			Until = num,
			NextReset = 0,
			Why = why,
			AppliedAt = Now
		};
		_bluntKo[ped] = value;
		string text;
		if (flag)
		{
			value.Sk.PosePending = true;
			text = "hogtied - stays tied; one knockout if he is cut loose";
		}
		else if (flag2)
		{
			value.Sk.PosePending = true;
			text = "held / carried - one knockout when he is let go";
		}
		else
		{
			text = SkKnockOut(ped) + (IsHostage(ped) ? " (Hostage holds him - Wounds wins)" : "");
		}
		Log.Info("blunt: ped " + ped + " WOUNDS unconscious (" + why + ") for " + (num - Now) / 1000 + "s - " + text);
	}

	private void ReleaseHold(int ped, string why)
	{
		KoOrdersForget(ped);
		KoCountsReset(ped);
		if (_bluntKo.Remove(ped))
		{
			SkKoEnd(ped, why);
			Log.Info("blunt: ped " + ped + " hold released (" + why + ") - vanilla get-up");
		}
	}

	private void BluntKoTick(int now)
	{
		SkKoWatchdog(now);
		if (_bluntKo.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (BluntKo value in _bluntKo.Values)
		{
			int ped = value.Ped;
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				(list ?? (list = new List<int>())).Add(ped);
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			bool gettingUp = false;
			bool hogtied = false;
			bool carried = false;
			bool dead = false;
			try
			{
				flag = StandingUpright(ped);
			}
			catch
			{
			}
			try
			{
				flag2 = N.IsRagdoll(ped);
			}
			catch
			{
			}
			try
			{
				gettingUp = N.IsGettingUp(ped);
			}
			catch
			{
			}
			try
			{
				hogtied = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
			}
			catch
			{
			}
			try
			{
				carried = PedIsCarried(ped);
			}
			catch
			{
			}
			try
			{
				dead = N.DeadNpc(ped) || N.IsDead(ped);
			}
			catch
			{
			}
			int num = ((value.AppliedAt == 0) ? 2000 : (now - value.AppliedAt));
			bool flag3 = now < value.Until;
			KoRetryObserve(ped, now, flag2);
			if (KoDropRule.ReRagdollToKeepDown(KoDropRule.UsesRagdoll(Cfg.Org.CollapseStyle), flag3, dead, hogtied, carried, flag2, gettingUp, flag))
			{
				if (KoRetryGate(ped, now))
				{
					bool took = false;
					bool postureBlocked = false;
					try
					{
						took = ORagdollRet(ped, Cfg.Org.KoRagdollMinMs, Cfg.Org.KoRagdollMaxMs, Cfg.Org.RagdollType, out postureBlocked);
					}
					catch
					{
					}
					Log.Info("blunt: ped " + ped + " still out cold - ragdoll again (no knockout clip)");
					KoDiagOrder(ped, now, took, postureBlocked, num);
				}
			}
			else if (flag && KoVerdict.MayClearStaleBecauseUpright(standingUpright: true, num) && !(KoDropRule.UsesRagdoll(Cfg.Org.CollapseStyle) && flag3))
			{
				(list ?? (list = new List<int>())).Add(ped);
				KoCountsReset(ped, Cfg.Fist.Enabled && num < 20000);
				Log.Info("blunt: ped " + ped + " is on his feet - stale Wounds KO record cleared (not a death)");
				continue;
			}
			value.Sk.Until = value.Until;
			value.Sk.Lfd = _lfd.ContainsKey(ped);
			switch (KatBody.KoTick(value.Sk, ObserveKo(ped, now)))
			{
			case KoAct.ComesTo:
				(list ?? (list = new List<int>())).Add(ped);
				KoCountsReset(ped, keepFist: false, wake: true);
				KoOrdersForget(ped);
				Log.Info("blunt: ped " + ped + " comes to after Wounds KO (" + value.Why + ") - KO count reset");
				break;
			case KoAct.PoseOnce:
				Log.Info("blunt: ped " + ped + " let go while Wounds says " + (value.Sk.Lfd ? "left for dead" : "out cold") + " - " + SkKnockOut(ped));
				break;
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			_bluntKo.Remove(item);
			SkKoEnd(item, "record ended");
		}
	}

	private int PlayerKoMs0965()
	{
		PlayerKoRule0965.Range(PlayerKoRule0965.Enabled, Cfg.BluntKoMinSec, Cfg.BluntKoMaxSec, PlayerKoRule0965.MinSec, PlayerKoRule0965.MaxSec, out var lo, out var hi);
		return PlayerKoRule0965.PickMs(lo, hi, _lfdRng.NextDouble());
	}

	private int BluntKoMs()
	{
		int num = Math.Max(2, Cfg.BluntKoMinSec);
		int num2 = Math.Max(num, Cfg.BluntKoMaxSec);
		return _lfdRng.Next(num, num2 + 1) * 1000;
	}

	private void WanderAfterKoTick(int now)
	{
		if (_wanderAfterKo.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (KeyValuePair<int, int> item in _wanderAfterKo)
		{
			if (now < item.Value)
			{
				continue;
			}
			(list ?? (list = new List<int>())).Add(item.Key);
			try
			{
				if (N.Exists(item.Key) && !N.IsDead(item.Key) && !N.IsRagdoll(item.Key) && !InBluntKo(item.Key))
				{
					N.Wander(item.Key);
				}
			}
			catch
			{
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item2 in list)
		{
			_wanderAfterKo.Remove(item2);
		}
	}

	internal int PriceCents(TreatKind k)
	{
		return k switch
		{
			TreatKind.Bandage => Cfg.PriceBandage, 
			TreatKind.Tourniquet => Cfg.PriceTourniquet, 
			TreatKind.Splint => Cfg.PriceSplint, 
			TreatKind.ChestSeal => Cfg.PriceChestSeal, 
			TreatKind.Disinfect => Cfg.PriceDisinfect, 
			TreatKind.Stimulant => Cfg.PriceStimulant, 
			TreatKind.Checkup => Cfg.CheckupCents09102, 
			TreatKind.TraumaKit => Cfg.PriceTraumaKit108, 
			_ => DoctorDrug.Get(k)?.PriceCents ?? 0, 
		};
	}

	private static string Dollars(int cents)
	{
		return "$" + cents / 100 + "." + (cents % 100).ToString("00");
	}

	private int DownedDebtCents()
	{
		int now = Now;
		if (_debtCents >= 0 && now - _debtReadAt < 5000 && now >= _debtReadAt)
		{
			return _debtCents;
		}
		_debtReadAt = now;
		_debtCents = 0;
		try
		{
			string path = Path.Combine(_dir ?? ".", "Downed.state.ini");
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path);
				foreach (string text in array)
				{
					int num = text.IndexOf('=');
					if (num > 0 && text.Substring(0, num).Trim().Equals("DebtCents", StringComparison.OrdinalIgnoreCase))
					{
						int.TryParse(text.Substring(num + 1).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out _debtCents);
						break;
					}
				}
			}
		}
		catch
		{
			_debtCents = 0;
		}
		return _debtCents;
	}

	private static int Cash()
	{
		try
		{
			return Function.Call<int>(865494595029008758uL, Array.Empty<InputArgument>());
		}
		catch
		{
			return -1;
		}
	}

	private string ShopLine(TreatKind k, int n)
	{
		int num = PriceCents(k);
		string text = Supplies.ItemName(k);
		text = char.ToUpperInvariant(text[0]) + text.Substring(1);
		string text2 = text + " " + Dollars(num) + " (have " + Sup.Own(k) + ")";
		if (Sup.Own(k) >= Cfg.MaxCarry)
		{
			text2 += " - CAN'T CARRY MORE";
		}
		else
		{
			int num2 = Cash();
			if (num2 >= 0 && num2 < num)
			{
				int num3 = DownedDebtCents();
				text2 += ((num3 > 0) ? (" - DOCTOR DEBT " + Dollars(num3)) : " - NOT ENOUGH CASH");
			}
		}
		return text2 + "  [" + (_shopIdx + 1) + "/" + n + "]";
	}

	private ShopPromptRoute ShopRoute()
	{
		if (_shopRoute == null)
		{
			_shopRoute = new ShopPromptRoute
			{
				Show = delegate(int h, string text, uint ctrl, bool hold)
				{
					_draw.Show(h, text, ctrl, hold);
				},
				Text = delegate(int h, string text)
				{
					_draw.Text(h, text);
				},
				Hide = delegate(int h)
				{
					_draw.Hide(h);
				}
			};
		}
		return _shopRoute;
	}

	private void ShopPickAnchor(int now)
	{
		if (now < _shopAnchorAt)
		{
			return;
		}
		_shopAnchorAt = now + Cfg.ShopScanMs;
		int num = 0;
		int nearestPed = 0;
		try
		{
			num = InteractionTargetPed();
		}
		catch
		{
			num = 0;
		}
		if (num == _player || (num != 0 && !N.IsHuman(num)))
		{
			num = 0;
		}
		if (num == 0)
		{
			try
			{
				nearestPed = NearestPed(N.Coords(_player), Cfg.ShopRadius, (int ped) => ped != _player && N.IsHuman(ped) && !N.IsDead(ped));
			}
			catch
			{
				nearestPed = 0;
			}
		}
		_shopAnchor = ShopPromptRoute.Anchor(num, nearestPed);
		string text = ShopPromptRoute.AnchorWhy(num, nearestPed);
		string text2 = ((_shopHere != null) ? _shopHere.Name : "?") + "|" + _shopAnchor + "|" + text;
		if (text2 != _shopAnchorLogged)
		{
			_shopAnchorLogged = text2;
			Log.Info("shop prompt: anchored to ped " + _shopAnchor + " (" + text + ") at " + ((_shopHere != null) ? _shopHere.Name : "?") + ", drawn through PromptDraw");
		}
	}

	private void ShopShow(bool on)
	{
		if (_pShop != 0 && _pShopShown != on)
		{
			_pShopShown = on;
			N.PromptEnabled(_pShop, on);
			N.PromptVisible(_pShop, on);
		}
		if (_pShop != 0)
		{
			if (on)
			{
				_pShopRouteText = _pShopText ?? "Buy medical supplies";
			}
			if (ShopRoute().Set(_pShop, on, _pShopRouteText, _cR))
			{
				Log.Info("shop prompt: " + (on ? "shown" : "hidden") + " via PromptDraw (handle " + _pShop + ")");
			}
			if (!on)
			{
				_shopAnchor = 0;
				_shopAnchorAt = 0;
			}
		}
	}

	private void Buy(TreatKind k)
	{
		if (k == TreatKind.Checkup)
		{
			BuyCheckup09102();
			return;
		}
		int num = PriceCents(k);
		string text = Supplies.ItemName(k);
		int maxCarry108 = ((k == TreatKind.TraumaKit) ? Cfg.TraumaKitMaxCarry108 : Cfg.MaxCarry);
		if (Sup.Own(k) >= maxCarry108)
		{
			Hint("You can't carry more " + text + "s.");
			Log.Info("shop: " + text + " refused - carrying " + Sup.Own(k) + "/" + maxCarry108);
			return;
		}
		int num2 = Cash();
		if (num2 < 0)
		{
			Log.Info("shop: cash balance unreadable - no sale");
			return;
		}
		if (num2 < num)
		{
			int num3 = DownedDebtCents();
			if (num3 > 0)
			{
				Hint("You owe the doctor " + Dollars(num3) + ". He takes your cash near his office until it's paid. Pay it off, then buy.");
				Log.Info("shop: " + text + " refused - cash " + Dollars(num2) + " < " + Dollars(num) + ", Downed doctor debt " + Dollars(num3) + " (Downed collects all cash within its DebtCollectRadius of a doctor)");
			}
			else
			{
				Hint("Not enough cash for a " + text + " (" + Dollars(num) + ").");
				Log.Info("shop: " + text + " refused - cash " + Dollars(num2) + " < " + Dollars(num));
			}
			return;
		}
		try
		{
			Function.Call(5074369816927824506uL, num);
		}
		catch (Exception ex)
		{
			Log.Error("shop: charge failed: " + ex.Message);
			return;
		}
		int num4 = Cash();
		if (num4 >= 0 && num4 > num2 - num)
		{
			Log.Info("shop: charge didn't take (cash " + Dollars(num2) + " -> " + Dollars(num4) + ") - no sale");
			Hint("The clerk couldn't take your money.");
			return;
		}
		Sup.Count[k] = Sup.Own(k) + 1;
		SaveSupplies();
		_pShopText = null;
		Hint("Bought a " + text + " for " + Dollars(num) + ". You have " + Sup.Own(k) + ".");
		Log.Info("shop: bought " + text + " at " + ((_shopHere != null) ? _shopHere.Name : "?") + " for " + Dollars(num) + " (cash " + Dollars(num2) + " -> " + Dollars(num4) + ") stock " + Sup.OwnSummary());
	}

	private Ped[] PedPool(int now)
	{
		if (now - _poolAt >= Cfg.PedScanMs || now < _poolAt)
		{
			RefreshNear(now);
		}
		return _poolPeds;
	}

	private void RefreshNear(int now)
	{
		_poolAt = now;
		try
		{
			_poolPeds = World.GetAllPeds() ?? new Ped[0];
		}
		catch (Exception ex)
		{
			Log.Error("ped pool: " + ex.Message);
			_poolPeds = new Ped[0];
		}
		_near.Clear();
		_nearHuman.Clear();
		_nearD2.Clear();
		_nearSet.Clear();
		if (_player == 0)
		{
			return;
		}
		Vector3 vector = N.Coords(_player);
		float num = Math.Max(Cfg.PollRadius, OrgOn ? Cfg.Org.PinRadius : 0f);
		float num2 = num * num;
		int num3 = Math.Max(Cfg.PollMaxPeds, OrgOn ? Cfg.Org.PinMaxPeds : 0);
		int num4 = 0;
		Ped[] poolPeds = _poolPeds;
		foreach (Ped ped in poolPeds)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle == 0 || handle == _player)
			{
				continue;
			}
			Vector3 vector2 = N.Coords(handle);
			num4++;
			float num5 = vector2.X - vector.X;
			float num6 = vector2.Y - vector.Y;
			float num7 = vector2.Z - vector.Z;
			float num8 = num5 * num5 + num6 * num6 + num7 * num7;
			if (num8 > num2)
			{
				continue;
			}
			bool flag = N.IsHuman(handle);
			num4++;
			if (flag || Cfg.IncludeAnimals)
			{
				_near.Add(handle);
				_nearHuman.Add(flag);
				_nearD2.Add(num8);
				_nearSet.Add(handle);
				if (_near.Count >= num3)
				{
					break;
				}
			}
		}
		if (_flagsDone.Count > 0)
		{
			_flagsDone.IntersectWith(_nearSet);
		}
		_scanCount++;
		_scanNatives += num4;
		if (now - _perfLogged > 300000)
		{
			_perfLogged = now;
			Log.Info("perf: ped pool " + _poolPeds.Length + ", near " + _near.Count + " (r " + (int)num + "m), scans " + _scanCount + ", avg natives/scan " + ((_scanCount > 0) ? (_scanNatives / _scanCount) : 0) + ", flagged " + _flagsDone.Count);
			_scanCount = 0;
			_scanNatives = 0;
		}
	}

	private void PedFlagsOnce(int ped, bool reassert)
	{
		if (reassert || !_flagsDone.Contains(ped))
		{
			_flagsDone.Add(ped);
			OrgNoCriticals(ped);
		}
	}

	private bool IsBladeCached(uint w)
	{
		if (w == 0 || w == _unarmedHash)
		{
			return false;
		}
		if (IsGunWeapon(w) || N.IsFirearmOrBow(w))
		{
			return false;
		}
		if (_bladeCache.TryGetValue(w, out var value))
		{
			return value;
		}
		try
		{
			value = Function.Call<bool>(10778103317702656218uL, new InputArgument[1] { w });
		}
		catch
		{
			value = false;
		}
		if (_bladeCache.Count > 256)
		{
			_bladeCache.Clear();
		}
		_bladeCache[w] = value;
		return value;
	}

	private static int AnchorBoneFor(BodyPart part, Vector3 impact, int ped)
	{
		switch (part)
		{
		case BodyPart.Head:
			return 21030;
		case BodyPart.Neck:
			return 14283;
		case BodyPart.RUpperArm:
			return 46065;
		case BodyPart.LUpperArm:
			return 37873;
		case BodyPart.RForearm:
			return 54187;
		case BodyPart.LForearm:
			return 53675;
		case BodyPart.RHand:
			return 22798;
		case BodyPart.LHand:
			return 34606;
		case BodyPart.RThigh:
			return 6884;
		case BodyPart.LThigh:
			return 65478;
		case BodyPart.RCalf:
			return 43312;
		case BodyPart.LCalf:
			return 55120;
		case BodyPart.RFoot:
			return 33646;
		case BodyPart.LFoot:
			return 45454;
		default:
		{
			int result = 14412;
			float num = float.MaxValue;
			for (int i = 14410; i <= 14416; i++)
			{
				Vector3 vector = N.BoneCoords(ped, i);
				float num2 = (vector - impact).Length();
				if (vector != Vector3.Zero && num2 < num)
				{
					num = num2;
					result = i;
				}
			}
			return result;
		}
		}
	}

	private static int ChildBone(int bone)
	{
		return bone switch
		{
			46065 => 54187, 
			37873 => 53675, 
			54187 => 22798, 
			53675 => 34606, 
			6884 => 43312, 
			65478 => 55120, 
			43312 => 33646, 
			55120 => 45454, 
			_ => 0, 
		};
	}

	private static Vector3 BoneOff(int ped, int bone, float x, float y, float z)
	{
		return Function.Call<Vector3>(1711508347870014286uL, new InputArgument[5] { ped, bone, x, y, z });
	}

	private static Vector3 ToBone(int ped, int bone, Vector3 world)
	{
		Vector3 vector = BoneOff(ped, bone, 0f, 0f, 0f);
		Vector3 right = BoneOff(ped, bone, 1f, 0f, 0f) - vector;
		Vector3 right2 = BoneOff(ped, bone, 0f, 1f, 0f) - vector;
		Vector3 right3 = BoneOff(ped, bone, 0f, 0f, 1f) - vector;
		Vector3 left = world - vector;
		return new Vector3(Vector3.Dot(left, right), Vector3.Dot(left, right2), Vector3.Dot(left, right3));
	}

	private void RememberWoundAnchor(int ped, Wound w, BodyPart part, Vec3 impact)
	{
		if (w == null || w.HasAnchor || impact.IsZero || (!Cfg.PropsEnabled && !Cfg.BloodEnabled))
		{
			return;
		}
		try
		{
			Vector3 vector = default(Vector3);
			vector = new Vector3(impact.X, impact.Y, impact.Z);
			int num = AnchorBoneFor(part, vector, ped);
			Vector3 vector2 = ToBone(ped, num, vector);
			if (!(vector2.Length() > 0.6f))
			{
				w.AnchorBone = num;
				w.AX = vector2.X;
				w.AY = vector2.Y;
				w.AZ = vector2.Z;
				w.HasAnchor = true;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("anchor: " + ex.Message);
		}
	}

	private static Dictionary<Wound, TreatSnap> SnapTreat(Patient p)
	{
		Dictionary<Wound, TreatSnap> dictionary = new Dictionary<Wound, TreatSnap>();
		foreach (Wound wound in p.Wounds)
		{
			dictionary[wound] = new TreatSnap
			{
				B = wound.Bandaged,
				T = wound.Tourniquet,
				S = wound.Sealed,
				Sp = wound.Splinted
			};
		}
		return dictionary;
	}

	private void DressAfterTreat(Patient p, Dictionary<Wound, TreatSnap> before)
	{
		if (!Cfg.PropsEnabled || p == null || before == null)
		{
			return;
		}
		foreach (Wound wound in p.Wounds)
		{
			if (!before.TryGetValue(wound, out var value))
			{
				value = default(TreatSnap);
			}
			if (wound.Tourniquet && !value.T)
			{
				QueueDressing(p.Ped, wound, TreatKind.Tourniquet);
			}
			if (wound.Sealed && !value.S)
			{
				QueueDressing(p.Ped, wound, TreatKind.ChestSeal);
			}
			else if (wound.Bandaged && !value.B)
			{
				QueueDressing(p.Ped, wound, TreatKind.Bandage);
			}
			if (wound.Splinted && !value.Sp)
			{
				QueueDressing(p.Ped, wound, TreatKind.Splint);
			}
		}
	}

	private List<string> ModelsFor(TreatKind k)
	{
		object obj = k switch
		{
			TreatKind.Splint => Cfg.PropSplint, 
			TreatKind.ChestSeal => Cfg.PropChestSeal, 
			TreatKind.Tourniquet => Cfg.PropTourniquet, 
			_ => Cfg.PropBandage, 
		};
		List<string> list = new List<string>();
		if (obj == null)
		{
			obj = "";
		}
		string[] array = ((string)obj).Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length > 0)
			{
				list.Add(text);
			}
		}
		return list;
	}

	private void QueueDressing(int ped, Wound w, TreatKind k)
	{
		if (!DressingRule09974.ShowDressings)
		{
			DressingOff09974(k);
			return;
		}
		foreach (Dressing dressing in _dressings)
		{
			if (dressing.W == w && dressing.Kind == k)
			{
				return;
			}
		}
		foreach (PendingDressing item in _dressPending)
		{
			if (item.W == w && item.Kind == k)
			{
				return;
			}
		}
		List<string> list = ModelsFor(k);
		if (list.Count == 0)
		{
			Log.Info("props: no model listed for " + k);
			return;
		}
		_dressPending.Add(new PendingDressing
		{
			Ped = ped,
			W = w,
			Kind = k,
			Models = list,
			Idx = -1
		});
	}

	private bool NextModel(PendingDressing q, int now)
	{
		while (++q.Idx < q.Models.Count)
		{
			uint num = CaliberTable.Joaat(q.Models[q.Idx]);
			if (!Function.Call<bool>(15488924579894460302uL, new InputArgument[1] { num }) || !Function.Call<bool>(4119823400291471100uL, new InputArgument[1] { num }))
			{
				Log.Info("props: model '" + q.Models[q.Idx] + "' not in the game archives - next fallback");
				continue;
			}
			q.Hash = num;
			q.Until = now + 3000;
			Function.Call(18025937035260787760uL, num, false);
			return true;
		}
		return false;
	}

	private void PropsTick(int now)
	{
		DressingProbeTick09974(now);
		if (!DressingRule09974.ShowDressings)
		{
			if (_dressings.Count > 0 || _dressPending.Count > 0)
			{
				DeleteAllDressings("[Props] ShowDressings=false");
			}
			return;
		}
		if (!Cfg.PropsEnabled)
		{
			if (_dressings.Count > 0 || _dressPending.Count > 0)
			{
				DeleteAllDressings("props off");
			}
			return;
		}
		for (int num = _dressPending.Count - 1; num >= 0; num--)
		{
			PendingDressing pendingDressing = _dressPending[num];
			try
			{
				if (!N.Exists(pendingDressing.Ped))
				{
					_dressPending.RemoveAt(num);
				}
				else if (pendingDressing.Idx < 0 && !NextModel(pendingDressing, now))
				{
					Log.Info("props: none of [" + string.Join(", ", pendingDressing.Models) + "] exists for " + pendingDressing.Kind.ToString() + " - decal only");
					_dressPending.RemoveAt(num);
				}
				else if (!Function.Call<bool>(1334113017693327798uL, new InputArgument[1] { pendingDressing.Hash }))
				{
					Function.Call(18025937035260787760uL, pendingDressing.Hash, false);
					if (now - pendingDressing.Until > 0 && !NextModel(pendingDressing, now))
					{
						Log.Info("props: models didn't stream in for " + pendingDressing.Kind);
						_dressPending.RemoveAt(num);
					}
				}
				else
				{
					_dressPending.RemoveAt(num);
					SpawnDressing(pendingDressing);
				}
			}
			catch (Exception ex)
			{
				Log.Error("props pending: " + ex.Message);
				_dressPending.RemoveAt(num);
			}
		}
		if (now - _dressNextScan < 0)
		{
			return;
		}
		_dressNextScan = now + 500;
		for (int num2 = _dressings.Count - 1; num2 >= 0; num2--)
		{
			Dressing dressing = _dressings[num2];
			string text = null;
			try
			{
				if (!Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { dressing.Obj }))
				{
					_dressings.RemoveAt(num2);
					continue;
				}
				Patient value;
				if (!N.Exists(dressing.Ped))
				{
					text = "he despawned";
				}
				else if (!Patients.TryGetValue(dressing.Ped, out value) || !value.Wounds.Contains(dressing.W))
				{
					text = "untracked";
				}
				else if (!StillDressed(dressing))
				{
					text = "wound re-opened";
				}
				else if (value.State == PatientState.Dead || N.IsDead(dressing.Ped))
				{
					if (dressing.DeadAt == 0)
					{
						dressing.DeadAt = now;
					}
					else if (now - dressing.DeadAt > (int)(Cfg.PropDeleteAfterDeathSec * 1000f))
					{
						text = "dead " + Cfg.PropDeleteAfterDeathSec.ToString("0", CultureInfo.InvariantCulture) + " s";
					}
				}
				else
				{
					dressing.DeadAt = 0;
				}
			}
			catch (Exception ex2)
			{
				text = "error " + ex2.Message;
			}
			if (text == null && OversizedDressing(dressing.Model))
			{
				text = "oversized " + dressing.Model;
			}
			if (text == null)
			{
				text = DressingSanityReason09974(dressing, now);
			}
			if (text != null)
			{
				DeleteDressing(dressing, text);
				_dressings.RemoveAt(num2);
			}
		}
	}

	private static bool OversizedDressing(string model)
	{
		if (string.IsNullOrEmpty(model))
		{
			return false;
		}
		string text = model.ToLowerInvariant();
		if (!(text == "p_cs_bandage02x") && !(text == "p_bandage02x"))
		{
			return text == "p_rag02x";
		}
		return true;
	}

	private static bool StillDressed(Dressing d)
	{
		switch (d.Kind)
		{
		case TreatKind.Tourniquet:
			return d.W.Tourniquet;
		case TreatKind.ChestSeal:
			return d.W.Sealed;
		case TreatKind.Splint:
			return d.W.Splinted;
		default:
			if (!d.W.Bandaged)
			{
				return d.W.Sealed;
			}
			return true;
		}
	}

	private static Vector3 Rot(string s)
	{
		string[] array = (s ?? "").Split(',');
		float result = 0f;
		float result2 = 0f;
		float result3 = 0f;
		if (array.Length == 3)
		{
			float.TryParse(array[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
			float.TryParse(array[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result2);
			float.TryParse(array[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result3);
		}
		return new Vector3(result, result2, result3);
	}

	private unsafe void SpawnDressing(PendingDressing q)
	{
		int ped = q.Ped;
		Wound w = q.W;
		int num = (w.HasAnchor ? w.AnchorBone : AnchorBoneFor(w.Part, N.Coords(ped), ped));
		Vector3 vector = BoneOff(ped, num, 0f, 0f, 0f);
		Vector3 vector2 = (w.HasAnchor ? BoneOff(ped, num, w.AX, w.AY, w.AZ) : vector);
		int num2 = ChildBone(num);
		bool num3 = num2 != 0;
		Vector3 world = vector2;
		Vector3 vector3 = Rot(num3 ? Cfg.PropLimbRot : Cfg.PropTorsoRot);
		if (num3)
		{
			Vector3 vector4 = BoneOff(ped, num2, 0f, 0f, 0f) - vector;
			float num4 = vector4.Length();
			if (num4 > 0.05f)
			{
				vector4 *= 1f / num4;
				float num5 = Vector3.Dot(vector2 - vector, vector4);
				if (q.Kind == TreatKind.Tourniquet)
				{
					num5 -= Cfg.PropTourniquetAboveM;
				}
				num5 = Math.Max(0.03f, Math.Min(num4 - 0.03f, num5));
				world = vector + vector4 * num5;
				if (q.Kind == TreatKind.Splint)
				{
					world += vector2 - (vector + vector4 * Vector3.Dot(vector2 - vector, vector4));
				}
			}
		}
		Vector3 vector5 = ToBone(ped, num, world);
		int num6 = Function.Call<int>(4558360841545231921uL, new InputArgument[2] { ped, num });
		Vector3 zero = Vector3.Zero;
		Vector3 zero2 = Vector3.Zero;
		try
		{
			Function.Call(15904705994451888103uL, q.Hash, new InputArgument((ulong)(long)(IntPtr)(&zero)), new InputArgument((ulong)(long)(IntPtr)(&zero2)));
		}
		catch
		{
		}
		float val = Math.Abs(zero2.X - zero.X);
		float val2 = Math.Abs(zero2.Y - zero.Y);
		float val3 = Math.Abs(zero2.Z - zero.Z);
		float num7 = Math.Max(val, Math.Max(val2, val3));
		if (num7 > 0.3f)
		{
			Log.Info("props: model " + q.Models[q.Idx] + " too big (" + num7.ToString("0.000", CultureInfo.InvariantCulture) + " m) for a dressing - skipped");
			Function.Call(5393464045162287002uL, q.Hash);
			if (!NextModel(q, Now))
			{
				_dressPending.RemoveAll((PendingDressing x) => x == q);
			}
			return;
		}
		if (DressingRule09974.BoneInvalid(num6))
		{
			DressingBadBone09974(q, num, num6);
			return;
		}
		Vector3 vector6 = N.Coords(ped);
		int num8 = Function.Call<int>(5808896370743568450uL, new InputArgument[9]
		{
			q.Hash,
			vector6.X,
			vector6.Y,
			vector6.Z + 2f,
			false,
			false,
			false,
			false,
			false
		});
		Function.Call(5393464045162287002uL, q.Hash);
		if (num8 == 0)
		{
			Log.Info("props: CREATE_OBJECT failed for " + q.Models[q.Idx]);
			return;
		}
		Function.Call(15859921452270508142uL, num8, true, true);
		Function.Call(17757554831067003788uL, num8, false, false);
		Function.Call(7753999234533660383uL, num8, ped, num6, vector5.X, vector5.Y, vector5.Z, vector3.X, vector3.Y, vector3.Z, false, false, false, false, 2, true, false, false);
		Dressing dressing = new Dressing
		{
			Obj = num8,
			Ped = ped,
			W = w,
			Kind = q.Kind,
			Model = q.Models[q.Idx]
		};
		dressing.Bone = num;
		dressing.BornAt = Now;
		_dressings.Add(dressing);
		string model = dressing.Model;
		if (_dressDimsLogged.Add(model))
		{
			Log.Info("props: model " + model + " size " + val.ToString("0.000", CultureInfo.InvariantCulture) + " x " + val2.ToString("0.000", CultureInfo.InvariantCulture) + " x " + val3.ToString("0.000", CultureInfo.InvariantCulture) + " m");
		}
		Log.Info("props: " + q.Kind.ToString() + " '" + model + "' on ped " + ped + " bone " + num + " at " + vector5.X.ToString("0.000", CultureInfo.InvariantCulture) + "," + vector5.Y.ToString("0.000", CultureInfo.InvariantCulture) + "," + vector5.Z.ToString("0.000", CultureInfo.InvariantCulture) + (w.HasAnchor ? "" : " (no remembered hole - bone origin)") + " [" + _dressings.Count + "/" + Cfg.PropMaxActive + "]");
		if (Cfg.PropClearBlood && q.Kind != TreatKind.Splint)
		{
			try
			{
				Function.Call(6261049720308292084uL, ped, HoleZone(w.Part));
			}
			catch
			{
			}
		}
		while (_dressings.Count > Math.Max(0, Cfg.PropMaxActive))
		{
			DeleteDressing(_dressings[0], "cap " + Cfg.PropMaxActive);
			_dressings.RemoveAt(0);
		}
	}

	private unsafe static void DeleteDressing(Dressing d, string why)
	{
		try
		{
			int obj = d.Obj;
			if (Function.Call<bool>(15288549665617679991uL, new InputArgument[1] { obj }))
			{
				Function.Call(15859921452270508142uL, obj, true, true);
				Function.Call(10599525353701687907uL, new InputArgument((ulong)(long)(IntPtr)(&obj)));
			}
			Log.Dbg("props: removed " + d.Kind.ToString() + " from ped " + d.Ped + " (" + why + ")");
		}
		catch
		{
		}
	}

	private void DeleteAllDressings(string why)
	{
		foreach (Dressing dressing in _dressings)
		{
			DeleteDressing(dressing, why);
		}
		if (_dressings.Count > 0)
		{
			Log.Info("props: removed " + _dressings.Count + " dressing prop(s) (" + why + ")");
		}
		_dressings.Clear();
		_dressPending.Clear();
	}

	private static bool IsSpurtArtery(WoundType t, bool chest)
	{
		switch (t)
		{
		case WoundType.NeckArtery:
		case WoundType.FemoralArtery:
		case WoundType.BrachialArtery:
			return true;
		case WoundType.Heart:
		case WoundType.Aorta:
			return chest;
		default:
			return false;
		}
	}

	private static float VesselMult(WoundType t)
	{
		return t switch
		{
			WoundType.NeckArtery => 1f, 
			WoundType.FemoralArtery => 1f, 
			WoundType.BrachialArtery => 0.7f, 
			WoundType.Aorta => 1.15f, 
			WoundType.Heart => 0.9f, 
			_ => 0.5f, 
		};
	}

	private static float OutsideShare(WoundType t)
	{
		switch (t)
		{
		case WoundType.Head:
		case WoundType.NeckArtery:
		case WoundType.FemoralArtery:
		case WoundType.BrachialArtery:
		case WoundType.Flesh:
			return 1f;
		case WoundType.Bruise:
		case WoundType.Concussion:
			return 0f;
		case WoundType.Fracture:
			return 0.5f;
		default:
			return 0.3f;
		}
	}

	private void BloodRememberHit(Wound w, HitResult r)
	{
		if (w == null || r == null || w.HasSoak || !Cfg.BloodEnabled || r.Part == BodyPart.None)
		{
			return;
		}
		try
		{
			int num = HoleZone(w.Part);
			bool flag = (r.Entry ?? "").IndexOf("back", StringComparison.OrdinalIgnoreCase) >= 0;
			w.SoakZone = num;
			w.SoakU = ((num <= 1) ? Frac(0.5f + Math.Max(-0.24f, Math.Min(0.24f, r.Lat)) + (flag ? 0.5f : 0f)) : (flag ? 0.75f : 0.25f));
			w.SoakV = ((num == 0) ? Math.Max(0.05f, Math.Min(0.95f, r.H)) : 0.5f);
			w.SoakRot = Math.Abs(r.H * 613f + r.Lat * 211f) % 360f;
			w.HasSoak = true;
		}
		catch (Exception ex)
		{
			Log.Dbg("blood hit: " + ex.Message);
		}
	}

	private static FxChain ParseChain(string s)
	{
		FxChain fxChain = new FxChain
		{
			Src = (s ?? "")
		};
		string[] array = (s ?? "").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0)
			{
				bool loop = false;
				int num = text.IndexOf('@');
				if (num >= 0)
				{
					loop = text.Substring(num + 1).Trim().Equals("loop", StringComparison.OrdinalIgnoreCase);
					text = text.Substring(0, num).Trim();
				}
				int num2 = text.IndexOf(':');
				string text2 = ((num2 > 0) ? text.Substring(0, num2).Trim() : "core");
				string text3 = ((num2 > 0) ? text.Substring(num2 + 1).Trim() : text);
				if (text3.Length != 0)
				{
					fxChain.Specs.Add(new FxSpec
					{
						Dict = text2,
						Name = text3,
						Loop = loop,
						DictHash = CaliberTable.Joaat(text2)
					});
				}
			}
		}
		return fxChain;
	}

	private void EnsureChains()
	{
		if (_fxSpurt == null || (object)_fxSpurtSrc != Cfg.BloodSpurtFx)
		{
			_fxSpurt = ParseChain(Cfg.BloodSpurtFx);
			_fxSpurtSrc = Cfg.BloodSpurtFx;
		}
		if (_fxDrip == null || (object)_fxDripSrc != Cfg.BloodDripFx)
		{
			_fxDrip = ParseChain(Cfg.BloodDripFx);
			_fxDripSrc = Cfg.BloodDripFx;
		}
	}

	private bool FxReady(FxChain c, int now, string role)
	{
		FxSpec cur = c.Cur;
		if (cur == null)
		{
			return false;
		}
		bool flag;
		try
		{
			flag = Function.Call<bool>(7330579204619695574uL, new InputArgument[1] { cur.DictHash });
		}
		catch
		{
			flag = false;
		}
		if (flag)
		{
			return true;
		}
		if (!_ptfxReq.TryGetValue(cur.Dict, out var value))
		{
			_ptfxReq[cur.Dict] = now;
			value = now;
		}
		try
		{
			Function.Call(17488098833707388559uL, cur.DictHash);
		}
		catch
		{
		}
		if (now - value > 8000)
		{
			FxFail(c, role, "asset '" + cur.Dict + "' never loaded");
			_ptfxReq.Remove(cur.Dict);
		}
		return false;
	}

	private void FxFail(FxChain c, string role, string why)
	{
		FxSpec cur = c.Cur;
		if (cur == null)
		{
			return;
		}
		cur.Fails++;
		if (cur.Fails >= 3 || why.IndexOf("never loaded", StringComparison.Ordinal) >= 0)
		{
			Log.Info("blood fx: " + role + " '" + cur.Dict + ":" + cur.Name + (cur.Loop ? "@loop" : "") + "' FAILED (" + why + ") - next fallback");
			c.Idx++;
			if (c.Cur == null)
			{
				c.Dead = true;
				Log.Info("blood fx: no working " + role + " effect left in [" + c.Src + "] - " + role + "s off");
			}
		}
	}

	private void FxOk(FxSpec f, string role)
	{
		f.Fails = 0;
		if (Cfg.BloodLogFx && _fxOkLogged.Add(role + f.Name))
		{
			Log.Info("blood fx: " + role + " '" + f.Dict + ":" + f.Name + (f.Loop ? "@loop" : "") + "' OK (first spawn)");
		}
	}

	private bool WoundWorld(int ped, Wound w, out Vector3 pos, out Vector3 dir, out int bone)
	{
		bone = (w.HasAnchor ? w.AnchorBone : AnchorBoneFor(w.Part, N.Coords(ped), ped));
		Vector3 vector = BoneOff(ped, bone, 0f, 0f, 0f);
		pos = (w.HasAnchor ? BoneOff(ped, bone, w.AX, w.AY, w.AZ) : vector);
		dir = Vector3.Zero;
		if (vector == Vector3.Zero)
		{
			return false;
		}
		int num = ChildBone(bone);
		if (num != 0)
		{
			Vector3 vector2 = BoneOff(ped, num, 0f, 0f, 0f) - vector;
			float num2 = vector2.Length();
			if (num2 > 0.05f)
			{
				vector2 *= 1f / num2;
				Vector3 vector3 = vector + vector2 * Vector3.Dot(pos - vector, vector2);
				dir = pos - vector3;
			}
		}
		else
		{
			dir = pos - vector;
		}
		float num3 = dir.Length();
		if (num3 < 0.01f)
		{
			try
			{
				dir = Function.Call<Vector3>(2599379355141446551uL, new InputArgument[1] { ped });
			}
			catch
			{
				dir = new Vector3(0f, 1f, 0f);
			}
			num3 = dir.Length();
			if (num3 < 0.01f)
			{
				dir = new Vector3(0f, 1f, 0f);
				num3 = 1f;
			}
		}
		dir *= 1f / num3;
		return true;
	}

	private static Vector3 RotFor(Vector3 d, bool zAxis)
	{
		float z = (float)(Math.Atan2(0f - d.X, d.Y) * 180.0 / Math.PI);
		float num = (float)(Math.Asin(Math.Max(-1f, Math.Min(1f, d.Z))) * 180.0 / Math.PI);
		if (!zAxis)
		{
			return new Vector3(num, 0f, z);
		}
		return new Vector3(num - 90f, 0f, z);
	}

	private unsafe static float GroundZ(float x, float y, float z)
	{
		float num = 0f;
		try
		{
			if (Function.Call<bool>(2664515142838723633uL, new InputArgument[5]
			{
				x,
				y,
				z + 0.6f,
				new InputArgument((ulong)(long)(IntPtr)(&num)),
				false
			}) && num > z - 3f)
			{
				return num + 0.02f;
			}
		}
		catch
		{
		}
		return z - 0.9f;
	}

	private float Pressure(Patient p)
	{
		float cprMinBlood = R.CprMinBlood;
		float bloodMax = R.BloodMax;
		if (bloodMax - cprMinBlood < 1f)
		{
			return 0f;
		}
		return Math.Max(0f, Math.Min(1f, (p.Blood - cprMinBlood) / (bloodMax - cprMinBlood)));
	}

	private int BeatMs(Patient p)
	{
		float num = Math.Max(0f, Math.Min(1f, (R.BloodMax - p.Blood) / 60f));
		float num2 = (float)Cfg.BloodHeartRestBpm + (float)(Cfg.BloodHeartMaxBpm - Cfg.BloodHeartRestBpm) * num;
		if (p.StimUntilMs != 0 && Now < p.StimUntilMs)
		{
			num2 += 15f;
		}
		num2 = Math.Max(30f, Math.Min(220f, num2));
		return (int)(60000f / num2);
	}

	private bool HasPulse(Patient p)
	{
		if (p.State == PatientState.Alive && p.Blood > R.CprMinBlood)
		{
			return !N.IsDead(p.Ped);
		}
		return false;
	}

	private void BloodFrame(int now)
	{
		if (!BloodOn)
		{
			if (_bWasOn)
			{
				BloodStopAll(Cfg.BloodEnabled ? "intensity 0 / off" : "disabled");
			}
			return;
		}
		_bWasOn = true;
		try
		{
			EnsureChains();
			if (now - _bScanAt >= Cfg.BloodScanMs || now < _bScanAt - 5000)
			{
				_bScanAt = now;
				BloodScan(now);
			}
			if (_spurters.Count > 0)
			{
				SpurtFrame(now);
			}
			if (now - _bTrailAt >= Cfg.BloodTrailTickMs || now < _bTrailAt - 5000)
			{
				_bTrailAt = now;
				if (Cfg.BloodTrail)
				{
					TrailTick(now);
				}
			}
			if (now - _bPoolAt >= Cfg.BloodPoolTickMs || now < _bPoolAt - 5000)
			{
				_bPoolAt = now;
				if (Cfg.BloodPool)
				{
					PoolTick(now);
				}
			}
			if (now - _bSoakAt >= Cfg.BloodSoakTickMs || now < _bSoakAt - 5000)
			{
				_bSoakAt = now;
				// 0.9.9.109 (Mike 20:39 Q9: "remove the huge bloodstain thing ... lets just keep the bullet wounds"): the growing
				// body/clothes soak is off by default; per-bullet wound decals stay. Kill: [Blood] BigStainsOff=false.
				if (Cfg.BloodSoak && !Cfg.BigStainsOff099109)
				{
					SoakTick(now);
				}
			}
			GravityDripFrame(now);
			_bErr = 0;
		}
		catch (Exception ex)
		{
			_bErr++;
			if (now - _bErrLogAt > 5000)
			{
				_bErrLogAt = now;
				Log.Error("blood: " + ex.Message);
			}
			if (_bErr >= 30)
			{
				Log.Error("blood: 30 errors in a row - visible bleeding OFF until scripts reload (wounds unaffected)");
				_bOff = true;
				BloodStopAll("errors");
			}
		}
	}

	private bool OnScreen(int ped)
	{
		if (!Cfg.BloodOnScreenOnly || ped == _player)
		{
			return true;
		}
		if (_onScreen.TryGetValue(ped, out var value))
		{
			return value;
		}
		try
		{
			value = Function.Call<bool>(7006499128492128287uL, new InputArgument[1] { ped });
		}
		catch
		{
			value = true;
		}
		_onScreen[ped] = value;
		return value;
	}

	private void BloodScan(int now)
	{
		_cSp.Clear();
		_cDr.Clear();
		_cSpot.Clear();
		_onScreen.Clear();
		if (_player == 0)
		{
			return;
		}
		Vector3 vector = N.Coords(_player);
		float num = Cfg.BloodSpurtMaxDist * Cfg.BloodSpurtMaxDist;
		float num2 = Cfg.BloodFxMaxDist * Cfg.BloodFxMaxDist;
		float num3 = Cfg.BloodDecalMaxDist * Cfg.BloodDecalMaxDist;
		float num4 = Cfg.BloodDripAfterDeathSec * 1000f;
		float num5 = Cfg.BloodPoolAfterDeathSec * 1000f;
		foreach (Patient value3 in Patients.Values)
		{
			int ped = value3.Ped;
			if (ped == 0 || value3.Wounds.Count == 0 || (ped == _player && !Cfg.BloodOnPlayer) || !N.Exists(ped))
			{
				continue;
			}
			Vector3 obj = ((ped == _player) ? vector : N.Coords(ped));
			float num6 = obj.X - vector.X;
			float num7 = obj.Y - vector.Y;
			float num8 = obj.Z - vector.Z;
			float num9 = num6 * num6 + num7 * num7 + num8 * num8;
			if (num9 > num3)
			{
				continue;
			}
			bool flag = HasPulse(value3);
			_spots.TryGetValue(ped, out var value);
			bool flag2 = !flag;
			if (flag2 && value != null && value.DeadAt == 0)
			{
				value.DeadAt = now;
			}
			if (!flag2 && value != null)
			{
				value.DeadAt = 0;
			}
			int num10 = ((flag2 && value != null && value.DeadAt != 0) ? (now - value.DeadAt) : ((!flag2) ? (-1) : 0));
			Wound wound = null;
			float num11 = 0f;
			float num12 = 0f;
			foreach (Wound wound2 in value3.Wounds)
			{
				if (!wound2.Open)
				{
					continue;
				}
				float num13 = value3.WoundBleed(wound2, R);
				if (!(num13 <= 0.0001f))
				{
					float num14 = num13 * OutsideShare(wound2.Type);
					num12 += num14;
					if (flag && Cfg.BloodSpurts && num9 <= num && IsSpurtArtery(wound2.Type, Cfg.BloodChestVesselsSpurt))
					{
						_cSp.Add(new Cand
						{
							Ped = ped,
							P = value3,
							W = wound2,
							D2 = num9,
							Bleed = num13
						});
					}
					if (BleedVisualRules0957.ReplaceDripPick(Cfg.BleedVisualAllLocations, BleedVisualRules0957.IsGunshot(wound2.Caliber), BleedVisualRules0957.IsSurface(wound2.Type), num14, wound != null, wound != null && BleedVisualRules0957.IsGunshot(wound.Caliber), wound != null && BleedVisualRules0957.IsSurface(wound.Type), num11))
					{
						num11 = num14;
						wound = wound2;
					}
				}
			}
			if (wound != null && Cfg.BloodDrips && num9 <= num2 && (!flag2 || (float)num10 < num4))
			{
				_cDr.Add(new Cand
				{
					Ped = ped,
					P = value3,
					W = wound,
					D2 = num9,
					Bleed = num11
				});
			}
			if (num12 > 0.0001f || (value != null && flag2 && (float)num10 < num5))
			{
				_cSpot.Add(new Cand
				{
					Ped = ped,
					P = value3,
					W = wound,
					D2 = num9,
					Bleed = num12
				});
			}
		}
		_cSp.Sort(ByD2);
		foreach (Spurter spurter2 in _spurters)
		{
			spurter2.Keep = false;
		}
		int num15 = 0;
		for (int i = 0; i < _cSp.Count; i++)
		{
			if (num15 >= Cfg.BloodMaxSpurts)
			{
				break;
			}
			Cand cand = _cSp[i];
			if (!OnScreen(cand.Ped))
			{
				continue;
			}
			num15++;
			Spurter spurter = null;
			foreach (Spurter spurter3 in _spurters)
			{
				if (spurter3.W == cand.W && spurter3.Ped == cand.Ped)
				{
					spurter = spurter3;
					break;
				}
			}
			if (spurter == null)
			{
				spurter = new Spurter
				{
					Ped = cand.Ped,
					P = cand.P,
					W = cand.W,
					NextBeat = now + 30
				};
				_spurters.Add(spurter);
			}
			spurter.Keep = true;
		}
		for (int num16 = _spurters.Count - 1; num16 >= 0; num16--)
		{
			if (!_spurters[num16].Keep)
			{
				StopSpurtLoop(_spurters[num16]);
				_spurters.RemoveAt(num16);
			}
		}
		_cDr.Sort(ByD2);
		foreach (Dripper dripper2 in _drippers)
		{
			dripper2.Keep = false;
		}
		num15 = 0;
		for (int j = 0; j < _cDr.Count; j++)
		{
			if (num15 >= Cfg.BloodMaxDrips)
			{
				break;
			}
			Cand cand2 = _cDr[j];
			if (!OnScreen(cand2.Ped))
			{
				continue;
			}
			num15++;
			Dripper dripper = null;
			foreach (Dripper dripper3 in _drippers)
			{
				if (dripper3.Ped == cand2.Ped)
				{
					dripper = dripper3;
					break;
				}
			}
			if (dripper != null && dripper.W != cand2.W)
			{
				StopDrip(dripper);
				dripper.W = cand2.W;
			}
			if (dripper == null)
			{
				dripper = new Dripper
				{
					Ped = cand2.Ped,
					W = cand2.W
				};
				_drippers.Add(dripper);
			}
			dripper.Keep = true;
			if (GravityDripRule.UseBoneDrips(Cfg.BloodGravityDrips))
			{
				if (dripper.Handle == 0 || !LoopedAlive(dripper.Handle))
				{
					StartDrip(dripper, cand2.Bleed, now);
				}
			}
			else if (dripper.Handle != 0)
			{
				StopDrip(dripper);
			}
		}
		for (int num17 = _drippers.Count - 1; num17 >= 0; num17--)
		{
			if (!_drippers[num17].Keep)
			{
				StopDrip(_drippers[num17]);
				_drippers.RemoveAt(num17);
			}
		}
		_cSpot.Sort(ByD2);
		foreach (BleedSpot value4 in _spots.Values)
		{
			value4.Keep = false;
		}
		for (int k = 0; k < _cSpot.Count && k < Cfg.BloodMaxPeds; k++)
		{
			Cand cand3 = _cSpot[k];
			if (!_spots.TryGetValue(cand3.Ped, out var value2))
			{
				value2 = new BleedSpot
				{
					Ped = cand3.Ped
				};
				_spots[cand3.Ped] = value2;
			}
			value2.Keep = true;
			value2.LastExt = cand3.Bleed;
		}
		_tmpKeys.Clear();
		foreach (KeyValuePair<int, BleedSpot> spot in _spots)
		{
			if (!spot.Value.Keep)
			{
				_tmpKeys.Add(spot.Key);
			}
		}
		foreach (int tmpKey in _tmpKeys)
		{
			_spots.Remove(tmpKey);
		}
	}

	private void SpurtFrame(int now)
	{
		FxSpec cur = _fxSpurt.Cur;
		bool flag = cur != null && FxReadyCached(_fxSpurt, now, "spurt");
		for (int num = _spurters.Count - 1; num >= 0; num--)
		{
			Spurter spurter = _spurters[num];
			if (spurter.LoopHandle != 0 && now - spurter.LoopStopAt >= 0)
			{
				StopSpurtLoop(spurter);
			}
			if (now - spurter.NextBeat >= 0)
			{
				if (!N.Exists(spurter.Ped) || !HasPulse(spurter.P) || !spurter.W.Open)
				{
					StopSpurtLoop(spurter);
					_spurters.RemoveAt(num);
				}
				else
				{
					spurter.NextBeat = now + BeatMs(spurter.P);
					if (flag)
					{
						float num2 = Pressure(spurter.P);
						if (!(num2 < 0.08f))
						{
							float scale = Cfg.BloodSpurtScale * Cfg.BloodIntensity * (0.35f + 0.65f * num2) * VesselMult(spurter.W.Type);
							FireSpurt(spurter, cur, scale, now);
							cur = _fxSpurt.Cur;
							if (cur == null)
							{
								break;
							}
						}
					}
				}
			}
		}
	}

	private bool FxReadyCached(FxChain c, int now, string role)
	{
		if (_fxReadyChain == c && _fxReadyVal && now - _fxReadyAt < 2000)
		{
			return true;
		}
		_fxReadyChain = c;
		_fxReadyAt = now;
		_fxReadyVal = FxReady(c, now, role);
		return _fxReadyVal;
	}

	private void FireSpurt(Spurter s, FxSpec f, float scale, int now)
	{
		if (!WoundWorld(s.Ped, s.W, out var pos, out var dir, out var _))
		{
			return;
		}
		bool zAxis = !string.Equals((Cfg.BloodSpurtAxis ?? "Z").Trim(), "Y", StringComparison.OrdinalIgnoreCase);
		Vector3 vector = RotFor(dir, zAxis);
		Vector3 vector2 = pos + dir * 0.015f;
		Function.Call(11605125877569215762uL, f.Dict);
		if (f.Loop)
		{
			StopSpurtLoop(s);
			int num = Function.Call<int>(13416934117863480634uL, new InputArgument[12]
			{
				f.Name, vector2.X, vector2.Y, vector2.Z, vector.X, vector.Y, vector.Z, scale, false, false,
				false, false
			});
			if (num == 0)
			{
				FxFail(_fxSpurt, "spurt", "START_PARTICLE_FX_LOOPED_AT_COORD returned 0");
				return;
			}
			s.LoopHandle = num;
			s.LoopStopAt = now + Cfg.BloodSpurtLoopMs;
			FxOk(f, "spurt");
		}
		else if (!Function.Call<bool>(3350888623128741804uL, new InputArgument[11]
		{
			f.Name, vector2.X, vector2.Y, vector2.Z, vector.X, vector.Y, vector.Z, scale, false, false,
			false
		}))
		{
			FxFail(_fxSpurt, "spurt", "START_PARTICLE_FX_NON_LOOPED_AT_COORD returned false");
		}
		else
		{
			FxOk(f, "spurt");
		}
	}

	private static bool LoopedAlive(int h)
	{
		try
		{
			return h != 0 && Function.Call<bool>(11373189902438534954uL, new InputArgument[1] { h });
		}
		catch
		{
			return false;
		}
	}

	private static void StopLooped(int h)
	{
		if (h == 0)
		{
			return;
		}
		try
		{
			if (Function.Call<bool>(11373189902438534954uL, new InputArgument[1] { h }))
			{
				Function.Call(2492477660698710843uL, h, false);
				Function.Call(5014081940224575785uL, h, false);
			}
		}
		catch
		{
		}
	}

	private static void StopSpurtLoop(Spurter s)
	{
		if (s.LoopHandle != 0)
		{
			StopLooped(s.LoopHandle);
			s.LoopHandle = 0;
		}
	}

	private void StartDrip(Dripper d, float bleed, int now)
	{
		FxSpec cur = _fxDrip.Cur;
		if (cur != null && FxReady(_fxDrip, now, "drip"))
		{
			Wound w = d.W;
			int num = (w.HasAnchor ? w.AnchorBone : AnchorBoneFor(w.Part, N.Coords(d.Ped), d.Ped));
			int num2 = Function.Call<int>(4558360841545231921uL, new InputArgument[2] { d.Ped, num });
			float num3 = (w.HasAnchor ? w.AX : 0f);
			float num4 = (w.HasAnchor ? w.AY : 0f);
			float num5 = (w.HasAnchor ? w.AZ : 0f);
			float num6 = Cfg.BloodDripScale * Math.Max(0.5f, Math.Min(2.5f, Cfg.BloodIntensity * (0.8f + bleed * 2f)));
			Function.Call(11605125877569215762uL, cur.Dict);
			int num7 = Function.Call<int>(15256628492725114345uL, new InputArgument[13]
			{
				cur.Name, d.Ped, num3, num4, num5, 0f, 0f, 0f, num2, num6,
				false, false, false
			});
			if (num7 == 0)
			{
				FxFail(_fxDrip, "drip", "START_PARTICLE_FX_LOOPED_ON_ENTITY_BONE returned 0");
				return;
			}
			d.Handle = num7;
			FxOk(cur, "drip");
		}
	}

	private static void StopDrip(Dripper d)
	{
		StopLooped(d.Handle);
		d.Handle = 0;
	}

	private void TrailTick(int now)
	{
		float bloodTrailMinBleed = Cfg.BloodTrailMinBleed;
		int num = 0;
		foreach (BleedSpot value in _spots.Values)
		{
			if (num >= 6)
			{
				break;
			}
			if (!N.Exists(value.Ped))
			{
				continue;
			}
			Vector3 vector = N.Coords(value.Ped);
			if (!value.HasLast)
			{
				value.LX = vector.X;
				value.LY = vector.Y;
				value.LZ = vector.Z;
				value.HasLast = true;
				continue;
			}
			float num2 = vector.X - value.LX;
			float num3 = vector.Y - value.LY;
			float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
			value.LX = vector.X;
			value.LY = vector.Y;
			value.LZ = vector.Z;
			if (num4 > 8f)
			{
				value.Acc = 0f;
			}
			else
			{
				if (value.LastExt < bloodTrailMinBleed || num4 < 0.05f)
				{
					continue;
				}
				float num5 = Math.Max(0.6f, Math.Min(4f, value.LastExt / Math.Max(0.01f, bloodTrailMinBleed))) * Cfg.BloodIntensity;
				value.Acc += num4 * num5;
				if (value.Acc < Cfg.BloodTrailStepM)
				{
					continue;
				}
				value.Acc = 0f;
				float num6 = GroundZ(vector.X, vector.Y, vector.Z);
				string text = (Cfg.BloodTrailMode ?? "both").Trim().ToLowerInvariant();
				try
				{
					if (text != "pool")
					{
						Function.Call(17718388752744078637uL, vector.X, vector.Y, num6);
					}
					if (text == "pool" || text == "both")
					{
						Function.Call(18027571176963919183uL, vector.X + (value.Flip ? 0.06f : (-0.06f)), vector.Y, num6, false);
					}
					value.Flip = !value.Flip;
					num++;
					if (!_trailLogged)
					{
						_trailLogged = true;
						Log.Info("blood: first trail drop (" + text + ") ped " + value.Ped + " bleed " + value.LastExt.ToString("0.00", CultureInfo.InvariantCulture) + "%/s");
					}
				}
				catch (Exception ex)
				{
					Log.Dbg("trail splat: " + ex.Message);
				}
			}
		}
	}

	private void PoolTick(int now)
	{
		string text = (Cfg.BloodPoolMode ?? "pool2").Trim().ToLowerInvariant();
		if (text == "off")
		{
			return;
		}
		int num = 0;
		foreach (BleedSpot value2 in _spots.Values)
		{
			if (num >= 4)
			{
				break;
			}
			if (!N.Exists(value2.Ped) || !Patients.TryGetValue(value2.Ped, out var value))
			{
				continue;
			}
			Vector3 vector = N.Coords(value2.Ped);
			bool num2 = !HasPulse(value);
			bool flag = value2.LastExt >= Cfg.BloodPoolMinBleed;
			bool flag2 = num2 && value2.DeadAt != 0 && (float)(now - value2.DeadAt) < Cfg.BloodPoolAfterDeathSec * 1000f && value2.PoolLost > 0.5f;
			float num3 = vector.X - value2.SX;
			float num4 = vector.Y - value2.SY;
			bool num5 = value2.SZ != 0f && num3 * num3 + num4 * num4 < 0.0225f;
			value2.SX = vector.X;
			value2.SY = vector.Y;
			value2.SZ = vector.Z;
			if (!num5)
			{
				value2.HasPool = false;
				value2.PoolLost = 0f;
				value2.PoolBloodAt = value.Blood;
				value2.PoolSize = 0f;
			}
			else
			{
				if (!flag && !flag2)
				{
					continue;
				}
				if (!value2.HasPool)
				{
					Vector3 vector2 = vector;
					Wound wound = null;
					float num6 = 0f;
					foreach (Wound wound2 in value.Wounds)
					{
						if (wound2.Open)
						{
							float num7 = value.WoundBleed(wound2, R) * OutsideShare(wound2.Type);
							if (num7 > num6)
							{
								num6 = num7;
								wound = wound2;
							}
						}
					}
					if (wound != null && WoundWorld(value2.Ped, wound, out var pos, out var _, out var _))
					{
						vector2 = pos;
					}
					value2.PX = vector2.X;
					value2.PY = vector2.Y;
					value2.HasPool = true;
					value2.PoolBloodAt = value.Blood;
					value2.PoolLost = 0f;
					value2.PoolSize = 0f;
					if (text == "peds")
					{
						try
						{
							Function.Call(16126982252107917631uL, value2.Ped);
							num++;
						}
						catch
						{
						}
						continue;
					}
				}
				if (text == "peds")
				{
					continue;
				}
				bool flag3 = text == "both";
				value2.PoolLost = Math.Max(value2.PoolLost, value2.PoolBloodAt - value.Blood);
				float val = value2.PoolLost + (flag2 ? ((float)(now - value2.DeadAt) / 4000f) : 0f);
				float num8 = Math.Min(Cfg.BloodPoolMaxSize, (0.45f + 0.3f * (float)Math.Sqrt(Math.Max(0f, val))) * Math.Max(0.3f, Cfg.BloodIntensity));
				if (num8 < value2.PoolSize + 0.04f)
				{
					continue;
				}
				value2.PoolSize = num8;
				float num9 = GroundZ(value2.PX, value2.PY, vector.Z);
				try
				{
					Function.Call(17800523184658439274uL, value2.PX, value2.PY, num9, 0f, num8, 0f, false, 0f, false);
					if (flag3)
					{
						Function.Call(18027571176963919183uL, value2.PX, value2.PY, num9, false);
					}
					num++;
					if (!_poolLogged)
					{
						_poolLogged = true;
						Log.Info("blood: first pool (" + text + ") ped " + value2.Ped + " size " + num8.ToString("0.00", CultureInfo.InvariantCulture));
					}
				}
				catch (Exception ex)
				{
					Log.Dbg("pool: " + ex.Message);
				}
			}
		}
	}

	private string PackFor(Wound w)
	{
		switch (w.Part)
		{
		case BodyPart.LUpperArm:
		case BodyPart.LForearm:
		case BodyPart.LHand:
			return Cfg.BloodPackLeftArm;
		case BodyPart.RUpperArm:
		case BodyPart.RForearm:
		case BodyPart.RHand:
			return Cfg.BloodPackRightArm;
		case BodyPart.LThigh:
		case BodyPart.LCalf:
		case BodyPart.LFoot:
			return Cfg.BloodPackLeftLeg;
		case BodyPart.RThigh:
		case BodyPart.RCalf:
		case BodyPart.RFoot:
			return Cfg.BloodPackRightLeg;
		case BodyPart.Neck:
			return Cfg.BloodPackNeck;
		case BodyPart.Head:
			return Cfg.BloodPackHead;
		default:
			if ((!w.HasSoak || !(w.SoakU > 0.75f)) && (!w.HasSoak || !(w.SoakU < 0.25f)))
			{
				return Cfg.BloodPackChest;
			}
			return Cfg.BloodPackBack;
		}
	}

	private void SoakTick(int now)
	{
		try
		{
			BleedVisualTestTick(now);
		}
		catch (Exception ex)
		{
			Log.Dbg("bleedall test tick: " + ex.Message);
		}
		if (_player == 0)
		{
			return;
		}
		Vector3 vector = N.Coords(_player);
		float num = Cfg.BloodFxMaxDist * Cfg.BloodFxMaxDist;
		float num2 = Cfg.BloodSoakLayerPct / Math.Max(0.25f, Cfg.BloodIntensity);
		int num3 = 0;
		foreach (Patient value in Patients.Values)
		{
			if (num3 >= 8)
			{
				break;
			}
			int ped = value.Ped;
			if (ped == 0 || value.Wounds.Count == 0 || (ped == _player && !Cfg.BloodOnPlayer) || !N.Exists(ped))
			{
				continue;
			}
			Vector3 obj = ((ped == _player) ? vector : N.Coords(ped));
			float num4 = obj.X - vector.X;
			float num5 = obj.Y - vector.Y;
			float num6 = obj.Z - vector.Z;
			if (num4 * num4 + num5 * num5 + num6 * num6 > num)
			{
				continue;
			}
			foreach (Wound wound in value.Wounds)
			{
				if (!wound.HasSoak || OutsideShare(wound.Type) <= 0f)
				{
					continue;
				}
				float num7 = wound.BledPct * OutsideShare(wound.Type);
				bool gunshot = BleedVisualRules0957.IsGunshot(wound.Caliber);
				if (wound.Open && wound.SoakLayers < Cfg.BloodSoakMaxLayers && (wound.SoakLayers == 0 || num7 - wound.SoakBledAt >= num2 || BleedVisualRules0957.WantsForcedLayer(Cfg.BleedVisualAllLocations, gunshot, wound.Open, wound.SoakLayers, Cfg.BleedVisualMinLayers, Cfg.BloodSoakMaxLayers)))
				{
					wound.SoakBledAt = num7;
					if (wound.SoakZone == 0)
					{
						ArmTorsoRepaint09979(ped);
					}
					wound.SoakLayers++;
					float num8 = SmallEntryRules0953.SoakScale(Cfg.SmallEntryWounds, Cfg.BloodSoakBaseScale, Cfg.BloodSoakStepScale, wound.SoakLayers, Cfg.EntryWoundScale);
					float num9 = wound.SoakV - Cfg.BloodSoakRunDown * (float)wound.SoakLayers;
					if (num9 < 0.02f)
					{
						num9 = 0.02f;
					}
					try
					{
						Function.Call(17225521098971257615uL, ped, wound.SoakZone, wound.SoakU, num9, (wound.SoakRot + 37f * (float)wound.SoakLayers) % 360f, num8, -1, 0f, Cfg.BloodSoakName);
						num3++;
						if (wound.SoakLayers == 1 || Cfg.DebugLog)
						{
							Log.Info("blood soak: ped " + ped + " " + wound.Label + " layer " + wound.SoakLayers + " x" + num8.ToString("0.00", CultureInfo.InvariantCulture) + " ('" + Cfg.BloodSoakName + "', zone " + wound.SoakZone + ")");
						}
					}
					catch (Exception ex2)
					{
						Log.Dbg("soak: " + ex2.Message);
					}
				}
				bool flag = BleedVisualRules0957.WantsEarlyPack(Cfg.BleedVisualAllLocations, gunshot, wound.Open, Cfg.BloodSoakPackAtPct, wound.SoakPacked, wound.SoakLayers);
				if (wound.SoakPacked || (!flag && (!(Cfg.BloodSoakPackAtPct > 0f) || !(num7 >= Cfg.BloodSoakPackAtPct / Math.Max(0.25f, Cfg.BloodIntensity)))))
				{
					continue;
				}
				wound.SoakPacked = true;
				string text = PackFor(wound);
				if (!string.IsNullOrWhiteSpace(text) && !TorsoPackOk09979(ped, wound, text))
				{
					text = null;
				}
				if (text != null && wound.SoakZone == 0)
				{
					ArmTorsoRepaint09979(ped);
				}
				if (flag)
				{
					Log.Info("[BLEEDVIS] ped " + ped + " " + wound.Label + ": " + wound.SoakLayers + " stain layer(s), damage pack " + (string.IsNullOrWhiteSpace(text) ? "none configured for this area (stain + drip only)" : ("'" + text.Trim() + "' with the first layer")) + " (" + num7.ToString("0.0", CultureInfo.InvariantCulture) + "% lost there)");
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					try
					{
						Function.Call(5106960513763051839uL, ped, text.Trim(), Cfg.BloodSoakPackDamage, Cfg.BloodSoakPackMult);
						num3++;
						Log.Info("blood soak: ped " + ped + " " + wound.Label + " soaked through (" + num7.ToString("0.0", CultureInfo.InvariantCulture) + "% lost there) -> damage pack '" + text.Trim() + "'");
					}
					catch (Exception ex3)
					{
						Log.Dbg("soak pack: " + ex3.Message);
					}
				}
			}
		}
	}

	private void BloodStopAll(string why)
	{
		int num = 0;
		foreach (Spurter spurter in _spurters)
		{
			if (spurter.LoopHandle != 0)
			{
				num++;
			}
			StopSpurtLoop(spurter);
		}
		foreach (Dripper dripper in _drippers)
		{
			if (dripper.Handle != 0)
			{
				num++;
			}
			StopDrip(dripper);
		}
		if (_spurters.Count > 0 || _drippers.Count > 0 || num > 0)
		{
			Log.Info("blood: stopped " + _spurters.Count + " spurt(s), " + _drippers.Count + " drip(s) (" + why + ")");
		}
		_spurters.Clear();
		_drippers.Clear();
		_spots.Clear();
		GravityDripStopAll(why);
		_bWasOn = false;
	}

	private void HoldFrame(int now)
	{
		if (!Cfg.HoldWounded || Cfg.HoldMax <= 0)
		{
			if (_held.Count > 0)
			{
				HoldReleaseAll("off");
			}
		}
		else
		{
			if (now < _nextHold && now > _nextHold - 5000)
			{
				return;
			}
			_nextHold = now + 1000;
			if (_player == 0 || !N.Exists(_player))
			{
				return;
			}
			Vector3 vector = N.Coords(_player);
			float num = Cfg.HoldReleaseDist * Cfg.HoldReleaseDist;
			float num2 = Cfg.HoldRadius * Cfg.HoldRadius;
			_holdTmp.Clear();
			foreach (Held value3 in _held.Values)
			{
				if (!N.Exists(value3.Ped))
				{
					_holdTmp.Add(value3.Ped);
					continue;
				}
				bool flag = N.IsDead(value3.Ped);
				if (flag && value3.DeadSince == 0)
				{
					value3.DeadSince = now;
				}
				if (!flag)
				{
					value3.DeadSince = 0;
				}
				string text = null;
				Vector3 vector2 = N.Coords(value3.Ped);
				float num3 = vector2.X - vector.X;
				float num4 = vector2.Y - vector.Y;
				float num5 = vector2.Z - vector.Z;
				if (num3 * num3 + num4 * num4 + num5 * num5 > num)
				{
					if (value3.FarSince == 0)
					{
						value3.FarSince = now;
					}
					if (now - value3.FarSince >= Cfg.HoldFarGraceMs)
					{
						text = "you are far";
					}
				}
				else if ((value3.FarSince = 0) == 0)
				{
					Patient value;
					if (value3.DeadSince != 0 && (float)(now - value3.DeadSince) > Cfg.HoldDeadSec * 1000f)
					{
						text = "dead " + (int)Cfg.HoldDeadSec + "s";
					}
					else if (flag && Cfg.HoldReleaseDead && (!Patients.TryGetValue(value3.Ped, out value) || !value.PinnedByUs))
					{
						text = "dead - vanilla loot / pick up";
					}
					else if (!flag && !Patients.ContainsKey(value3.Ped))
					{
						text = "no longer tracked";
					}
					else if (Cfg.SkNoHoldLying && !flag && SkLying(value3.Ped))
					{
						text = "lying down - vanilla pick up / hogtie";
					}
				}
				if (text != null)
				{
					HoldRelease(value3.Ped, text);
					_holdTmp.Add(value3.Ped);
				}
				else if (!N.IsMissionEntity(value3.Ped))
				{
					try
					{
						N.SetMission(value3.Ped);
					}
					catch
					{
					}
				}
			}
			foreach (int item in _holdTmp)
			{
				_held.Remove(item);
			}
			if (_held.Count >= Cfg.HoldMax)
			{
				return;
			}
			_holdCand.Clear();
			foreach (Patient value4 in Patients.Values)
			{
				if (!value4.IsPlayer && value4.Ped != 0 && !_held.ContainsKey(value4.Ped) && value4.Wounds.Count != 0 && N.Exists(value4.Ped) && (!Cfg.SkNoHoldLying || N.IsDead(value4.Ped) || !SkLying(value4.Ped)))
				{
					Vector3 vector3 = N.Coords(value4.Ped);
					float num6 = vector3.X - vector.X;
					float num7 = vector3.Y - vector.Y;
					float num8 = vector3.Z - vector.Z;
					float num9 = num6 * num6 + num7 * num7 + num8 * num8;
					if (!(num9 > num2))
					{
						_holdCand.Add(new KeyValuePair<float, Patient>(num9, value4));
					}
				}
			}
			if (_holdCand.Count == 0)
			{
				return;
			}
			_holdCand.Sort(HoldByDist);
			foreach (KeyValuePair<float, Patient> item2 in _holdCand)
			{
				if (_held.Count >= Cfg.HoldMax)
				{
					break;
				}
				Patient value2 = item2.Value;
				if (value2.PinnedByUs)
				{
					_held[value2.Ped] = new Held
					{
						Ped = value2.Ped,
						Since = now
					};
				}
				else if (Cfg.HoldReleaseDead && N.IsDead(value2.Ped))
				{
					CorpseVanilla(value2.Ped);
				}
				else if (!N.IsMissionEntity(value2.Ped))
				{
					try
					{
						N.SetMission(value2.Ped);
						_held[value2.Ped] = new Held
						{
							Ped = value2.Ped,
							Since = now,
							DeadSince = (N.IsDead(value2.Ped) ? now : 0)
						};
						HasHitRecord(value2.Ped, out var why);
						Log.Info("hold: ped " + value2.Ped + " kept from despawning (" + (N.IsDead(value2.Ped) ? "dead" : "wounded/down") + ", reason: " + why + ", " + Math.Sqrt(item2.Key).ToString("0") + " m, holding " + _held.Count + ") | " + HoldInfo(value2.Ped));
					}
					catch (Exception ex)
					{
						Log.Dbg("hold: " + ex.Message);
					}
				}
				else
				{
					HoldOwnedLog(value2.Ped);
				}
			}
		}
	}

	private void HoldRelease(int ped, string why)
	{
		try
		{
			if (N.Exists(ped))
			{
				if (Patients.TryGetValue(ped, out var value) && value.PinnedByUs)
				{
					value.PinnedByUs = false;
				}
				N.NoLongerNeeded(ped);
				if (N.IsDead(ped))
				{
					CorpseVanilla(ped, release: false);
				}
			}
		}
		catch
		{
		}
		Log.Info("hold: ped " + ped + " released (" + why + ") | " + HoldInfo(ped));
	}

	private void HoldReleaseAll(string why)
	{
		if (_held.Count == 0)
		{
			return;
		}
		foreach (int item in new List<int>(_held.Keys))
		{
			try
			{
				if (N.Exists(item))
				{
					N.NoLongerNeeded(item);
				}
			}
			catch
			{
			}
		}
		Log.Info("hold: released " + _held.Count + " held men (" + why + ")");
		_held.Clear();
	}

	private void PlayerGuardTick(int now)
	{
		if (now < _pgNextTick && now > _pgNextTick - 5000)
		{
			return;
		}
		_pgNextTick = now + 200;
		if (_player != 0 && N.Exists(_player))
		{
			if (DownedModPresent(now) && PlayerDownedByMod())
			{
				_pgIgnoreUntil = Math.Max(_pgIgnoreUntil, now + 3000);
			}
			Vector3 vector = N.Coords(_player);
			if (_pgHasPos && Dist(vector, _pgLastPos) > 40f)
			{
				_pgIgnoreUntil = Math.Max(_pgIgnoreUntil, now + 3000);
				Log.Info("player guard: teleport " + Dist(vector, _pgLastPos).ToString("0") + " m - no-shooter hits ignored 3 s");
			}
			_pgLastPos = vector;
			_pgHasPos = true;
		}
	}

	private bool PlayerHitGuard(int damager, DamageKind kind, bool fromPoll)
	{
		if (damager != 0 && damager != _player)
		{
			return false;
		}
		if (kind == DamageKind.Fall || kind == DamageKind.Fire || kind == DamageKind.Animal)
		{
			return false;
		}
		int now = Now;
		string text = null;
		if (now < _pgIgnoreUntil)
		{
			text = "after heal / teleport / Downed";
		}
		else if (now - _playerHpWriteAt < 1500)
		{
			text = "our own health write";
		}
		else if (DownedModPresent(now) && (PlayerDownedByMod() || now - _downedSeenAt < 3000))
		{
			text = "Downed owns him";
		}
		if (text == null)
		{
			return false;
		}
		_pgSuppressed++;
		if (now - _pgLastLog > 2000)
		{
			_pgLastLog = now;
			Log.Info("player guard: ignored a no-shooter " + kind.ToString() + " hit (" + text + ", " + (fromPoll ? "poll" : "event") + ", " + _pgSuppressed + " so far)");
		}
		return true;
	}

	private void ClearPlayerDamageRecord()
	{
		try
		{
			Function.Call(13481996613686590735uL, _player);
			Function.Call(10301623148778549275uL, _player);
			Function.Call(611802680005716196uL, _player);
		}
		catch
		{
		}
	}

	private void HealPlayerFully(string why)
	{
		EndPlayerKo("full heal: " + why);
		int now = Now;
		_pgIgnoreUntil = Math.Max(_pgIgnoreUntil, now + 4000);
		_corpses.Remove(_player);
		foreach (Patient item in new List<Patient>(Patients.Values))
		{
			if (item.IsPlayer || item.Ped == _player)
			{
				Remove(item, "healed (" + why + ")");
			}
		}
		try
		{
			int hp = Math.Max(1, N.MaxHealth(_player));
			N.SetHealth(_player, hp, 0);
			_lastPlayerHp = N.Health(_player);
			_playerHpWriteAt = now;
			_playerDrainCarry = 0f;
			_snap[_player] = new Snap
			{
				Hp = _lastPlayerHp,
				Dead = false,
				SeenMs = now
			};
			ClearPlayerDamageRecord();
			Function.Call(10367891578892343319uL, _player);
			Log.Info("player fully healed (" + why + "): hp " + _lastPlayerHp + "/" + hp + ", all wounds cleared, 4 s hit guard");
		}
		catch (Exception ex)
		{
			Log.Error("heal player: " + ex.Message);
		}
	}

	private bool HasShotEvidence(int damager, bool allowPollWindow = false)
	{
		if (damager == 0)
		{
			return false;
		}
		int num = Math.Max(Cfg.GunBlowShotWindowMs, 250);
		if (allowPollWindow)
		{
			num = Math.Max(num, 700);
		}
		if (damager == _player)
		{
			return Now - _lastShotMs <= num;
		}
		try
		{
			if (!N.Exists(damager) || !N.IsPed(damager))
			{
				return false;
			}
			if (N.IsShooting(damager))
			{
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void GuardPlayerBlunt(int damager, float dmg, BodyPart part, Patient p)
	{
		int player = _player;
		if (player == 0 || !N.Exists(player) || (p != null && p.PlayerBrainGunshotKill))
		{
			return;
		}
		_bluntAt[player] = Now;
		bool flag = part == BodyPart.Head || part == BodyPart.Neck;
		int value = 0;
		if (flag)
		{
			PlayerHeadBlowDecay();
			_headBlows.TryGetValue(player, out value);
			value++;
			_headBlows[player] = value;
		}
		int num = Math.Max(100, N.MaxHealth(player));
		int num2 = Math.Max(2, (int)((float)num * Cfg.BluntFloorFraction));
		bool flag2 = false;
		try
		{
			flag2 = N.IsDead(player) || N.Health(player) <= 0;
		}
		catch
		{
		}
		if (flag2)
		{
			RestorePlayerFromMelee("guard", value, num2, num, flag);
			return;
		}
		int num3 = N.Health(player);
		Snap value2;
		int num4 = ((_snap.TryGetValue(player, out value2) && value2.Hp > num3) ? value2.Hp : (num3 + (int)Math.Ceiling(dmg)));
		if (_lastPlayerHp > num3)
		{
			num4 = Math.Max(num4, _lastPlayerHp);
		}
		int num5 = (flag ? Cfg.BluntHeadCap : Cfg.BluntBodyCap);
		int num6 = Math.Max(num4 - num5, num2);
		if (num3 < num6)
		{
			try
			{
				N.SetHealth(player, Math.Min(num, num6), 0);
			}
			catch
			{
			}
			int num7 = N.Health(player);
			_snap[player] = new Snap
			{
				Hp = num7,
				Dead = false,
				SeenMs = Now
			};
			_lastPlayerHp = num7;
			_playerHpWriteAt = Now;
			ClearPlayerDamageRecord();
			Log.Info("blunt: PLAYER game took " + (num4 - num3) + " hp, capped to " + num5 + " -> hp " + num6 + " (floor " + num2 + ", head blows " + value + ")");
		}
		if (flag && value >= Cfg.BluntKnockoutHeadBlows)
		{
			MaybePlayerHeadBlowKo(value);
		}
	}

	private void MaybePlayerHeadBlowKo(int blows)
	{
		int now = Now;
		if (now < _playerBluntKoUntil)
		{
			return;
		}
		int num = PlayerKoMs0965();
		_playerBluntKoUntil = now + num;
		_playerKoActive = true;
		try
		{
			if (!N.IsRagdoll(_player))
			{
				N.Ragdoll(_player, num, num + 1500);
			}
		}
		catch
		{
		}
		Log.Info("blunt: PLAYER knocked out / dazed (" + blows + " head blows) for " + num / 1000 + "s - not a kill");
		Hint("You're knocked out.");
	}

	private bool TryBlockPlayerMeleeDeath(Patient p)
	{
		if (p == null || !p.IsPlayer || p.PlayerBrainGunshotKill)
		{
			return false;
		}
		if (LastHitPenetrating(p.Ped))
		{
			return false;
		}
		if (!_bluntAt.TryGetValue(p.Ped, out var value) || Now - value >= 2500)
		{
			return false;
		}
		_headBlows.TryGetValue(p.Ped, out var value2);
		int num = 100;
		try
		{
			num = Math.Max(100, N.MaxHealth(p.Ped));
		}
		catch
		{
		}
		int floor = Math.Max(2, (int)((float)num * Cfg.BluntFloorFraction));
		return RestorePlayerFromMelee("death check", value2, floor, num, value2 > 0);
	}

	private bool RestorePlayerFromMelee(string where, int blows, int floor, int max, bool head)
	{
		try
		{
			bool gameDead = false;
			try
			{
				gameDead = N.IsDead(_player) || N.Health(_player) <= 0;
			}
			catch
			{
			}
			int hp = 0;
			try
			{
				hp = N.Health(_player);
			}
			catch
			{
			}
			if (!PlayerLifeVerdict.MayRestorePlayerFromMelee(gameDead, hp))
			{
				Log.Info("blunt: PLAYER already dead by the game (" + where + ", " + blows + " head blows) - NOT resurrecting (0.9.8.7), vanilla death/respawn proceeds, wounds clear on respawn");
				return false;
			}
			int hp2 = Math.Min(max, Math.Max(floor, 2));
			N.SetHealth(_player, hp2, 0);
			_lastPlayerHp = N.Health(_player);
			_playerHpWriteAt = Now;
			_snap[_player] = new Snap
			{
				Hp = _lastPlayerHp,
				Dead = false,
				SeenMs = Now
			};
			ClearPlayerDamageRecord();
			if (head && blows >= Cfg.BluntKnockoutHeadBlows)
			{
				MaybePlayerHeadBlowKo(blows);
			}
			else
			{
				int num = Math.Max(800, Cfg.BluntSoftRagdollMs);
				try
				{
					if (!N.IsRagdoll(_player))
					{
						N.Ragdoll(_player, num, num + 1500);
					}
				}
				catch
				{
				}
			}
			Log.Info("blunt: PLAYER melee/blunt death blocked (" + where + ", " + blows + " head blows) - restored hp " + _lastPlayerHp + ", KO/daze only");
			return true;
		}
		catch (Exception ex)
		{
			Log.Info("blunt: PLAYER melee death restore failed (" + where + "): " + ex.Message);
			return false;
		}
	}

	private float PedRange(int a, int b)
	{
		try
		{
			if (a == 0 || b == 0 || a == b || !N.Exists(a) || !N.Exists(b))
			{
				return 99f;
			}
			return Dist(N.Coords(a), N.Coords(b));
		}
		catch
		{
			return 99f;
		}
	}

	private void SetHitRange(HitInput hit, int victim, int damager)
	{
		if (hit != null)
		{
			float num = PedRange(victim, damager);
			hit.RangeM = ((num >= 99f) ? 0f : num);
		}
	}

	private bool FirearmInHand(int damager, uint eventWeapon, out uint held)
	{
		held = eventWeapon;
		try
		{
			if (damager != 0 && N.Exists(damager) && N.IsPed(damager))
			{
				uint num = N.HeldWeapon(damager);
				if (num != 0)
				{
					held = num;
				}
			}
		}
		catch
		{
		}
		uint num2 = ((held != 0) ? held : eventWeapon);
		if (num2 == 0 || num2 == 2725352035u)
		{
			return false;
		}
		if (N.IsMeleeWeapon(num2) && !IsGunWeapon(num2))
		{
			return false;
		}
		if (!IsGunWeapon(num2))
		{
			return N.IsFirearmOrBow(num2);
		}
		return true;
	}

	private bool InGrappleOrExecution(int victim, int damager)
	{
		try
		{
			if (damager == 0 || victim == 0)
			{
				return false;
			}
			if (N.Grappler(victim) == damager || N.Grappler(damager) == victim)
			{
				return true;
			}
			if (PedInMelee(damager) || N.InMelee(damager))
			{
				return PedRange(victim, damager) <= 2.05f;
			}
		}
		catch
		{
		}
		return false;
	}

	private bool IsHeadOrNeckBone(int bone)
	{
		if (bone == 0)
		{
			return false;
		}
		BoneTable.Map.TryGetValue(bone, out var value);
		if (value != BodyPart.Head)
		{
			return value == BodyPart.Neck;
		}
		return true;
	}

	private bool RecentGunHit(int ped, int windowMs = 5000)
	{
		if (_lastGunAt.TryGetValue(ped, out var value))
		{
			return Now - value <= windowMs;
		}
		return false;
	}

	private void RememberGunHit(int ped, int bone)
	{
		_lastGunBone[ped] = bone;
		NoteGunActivity09979();
		_lastGunAt[ped] = Now;
	}

	private bool IsExecutionHit(int victim, int damager, uint weapon, float dmg, DamageKind kind, HitInput hit)
	{
		if (!FirearmInHand(damager, weapon, out var _))
		{
			return false;
		}
		if (!HasShotEvidence(damager))
		{
			return false;
		}
		int num = hit?.DamageBone ?? 0;
		if (num == 0)
		{
			try
			{
				num = N.LastDamageBone(victim);
			}
			catch
			{
			}
		}
		bool flag = IsHeadOrNeckBone(num);
		if (InGrappleOrExecution(victim, damager) && (kind == DamageKind.Gun || flag))
		{
			return true;
		}
		if (!DelayedLethalRule0958.NeckBoneIsExecution(DelayedLethalRule0958.Enabled))
		{
			flag = IsHeadBoneOnly0958(num);
		}
		if (kind == DamageKind.Gun && flag && PedRange(victim, damager) <= 2.05f)
		{
			if (HeadBoneMissesBrain0956(hit, num, victim))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool TryApplyExecution(int victim, int damager, uint weapon, uint held, float dmg, DamageKind kind, HitInput hit, bool fromPoll, bool isPlayer)
	{
		if (!IsExecutionHit(victim, damager, (weapon != 0) ? weapon : held, dmg, kind, hit))
		{
			return false;
		}
		Patient value = null;
		Patients.TryGetValue(victim, out value);
		value = value ?? Track(victim, isPlayer);
		if (value == null)
		{
			return false;
		}
		int num = (value.LastHitMs = Now);
		if (damager != 0 && damager != victim)
		{
			value.Killer = damager;
		}
		_lastKind[victim] = DamageKind.Gun;
		_execAt[victim] = num;
		RememberGunHit(victim, hit?.DamageBone ?? 0);
		Wound wound = value.AddWound(WoundType.Head, BodyPart.Head, num);
		wound.TrackText = "brain (execution)";
		if (isPlayer)
		{
			value.ImmediateCritical = "brain destroyed (gunshot through the brain)";
			value.PlayerBrainGunshotKill = true;
		}
		if (OrgOn && !isPlayer)
		{
			try
			{
				OrgOf(value).PendingDeath = "brain destroyed (execution)";
			}
			catch
			{
			}
		}
		Log.Info((isPlayer ? "PLAYER" : ("ped " + victim)) + " execution - gunshot through the brain (weapon 0x" + ((weapon != 0) ? weapon : held).ToString("X8") + ", dmg=" + dmg.ToString("0.0") + ", bone=" + (hit?.DamageBone ?? 0) + (fromPoll ? ", poll" : "") + ")");
		RecordHit(victim, (held != 0) ? held : weapon, blunt: false, value, null, new Wound[1] { wound }, "execution");
		Raise("wounded", value, "Head", damager);
		if (!isPlayer)
		{
			Kill(value, "gunshot through the brain (execution)");
		}
		return true;
	}

	private bool AllowGameKill(Patient p)
	{
		if (p == null)
		{
			return false;
		}
		if (_execAt.TryGetValue(p.Ped, out var value) && Now - value <= 8000)
		{
			return true;
		}
		if (p.Has(WoundType.Head) && _lastKind.TryGetValue(p.Ped, out var value2) && value2 == DamageKind.Gun)
		{
			return true;
		}
		if (_lastKind.TryGetValue(p.Ped, out var value3) && value3 == DamageKind.Gun && _lastGunBone.TryGetValue(p.Ped, out var value4) && (DelayedLethalRule0958.NeckBoneIsExecution(DelayedLethalRule0958.Enabled) ? IsHeadOrNeckBone(value4) : IsHeadBoneOnly0958(value4)) && RecentGunHit(p.Ped, 8000) && !NonBrainHeadRecent0956(p.Ped))
		{
			return true;
		}
		if (p.PlayerBrainGunshotKill)
		{
			return true;
		}
		return false;
	}

	private void KeepDownAfterUndo(Patient p)
	{
		if (p != null && !p.IsPlayer && OrgOn && _org.TryGetValue(p.Ped, out var value) && value != null && value.PendingDeath == null && value.DownWhy != null && value.DownWhy.StartsWith("point-blank"))
		{
			try
			{
				OrgCollapse(p.Ped, forever: false);
			}
			catch
			{
			}
			Log.Info("organic: ped " + p.Ped + " game kill undone but kept down (point-blank)");
		}
	}

	private void LogBoneTrusted(int victim, bool isPlayer, HitResult hr, int bone)
	{
		if (hr != null && hr.BoneTrusted)
		{
			string text = (isPlayer ? "PLAYER" : ("ped " + victim));
			if (hr.Part == BodyPart.Head || hr.Part == BodyPart.Neck)
			{
				Log.Info("point-blank head: bone trusted (" + text + " bone=" + bone + ", geometry was " + Names.Part(hr.GeometryPart) + ")");
			}
			else
			{
				Log.Info("point-blank: bone trusted (" + text + " bone=" + bone + " " + Names.Part(hr.Part) + ", geometry was " + Names.Part(hr.GeometryPart) + ")");
			}
		}
	}

	private void ApplyPointBlankGunDrop(Patient p, Org o, List<HitResult> results, HitInput hit, List<string> effects)
	{
		if (p == null || o == null || results == null || o.PendingDeath != null || !NoKnockRule0967.RunPointBlankDrop(NoKnockRule0967.PointBlankDrop) || (Cfg.KnifeFromHeld && hit != null && hit.Melee))
		{
			return;
		}
		float num = ((hit != null && hit.RangeM > 0f) ? hit.RangeM : ((hit != null && !hit.Impact.IsZero && !hit.Shooter.IsZero) ? (hit.Impact - hit.Shooter).Length : 99f));
		if (num > 2.05f)
		{
			return;
		}
		bool num2 = !results.Any((HitResult x) => x != null && (x.Part == BodyPart.Torso || x.Part == BodyPart.Head || x.Part == BodyPart.Neck || (x.Wounds != null && x.Wounds.Any((WoundType t) => t == WoundType.Heart || t == WoundType.Aorta || t == WoundType.Lung || t == WoundType.Spine || t == WoundType.Liver || t == WoundType.Spleen || t == WoundType.VenaCava || t == WoundType.Kidney || t == WoundType.Gut || t == WoundType.Stomach || t == WoundType.Bladder || t == WoundType.NeckArtery)))) && results.Count > 0 && results.All((HitResult x) => x != null && Names.IsLimb(x.Part));
		int now = Now;
		if (num2)
		{
			try
			{
				OrgCollapse(p.Ped, forever: false);
			}
			catch
			{
			}
			effects.Add("point-blank limb: knocked down");
			Log.Info("organic: ped " + p.Ped + " point-blank limb hit at " + num.ToString("0.00") + " m - knocked down");
			return;
		}
		if (BodyShotRule.Enabled && !BodyShotRule.PointBlankDowns(on: true, p.Wounds.Any((Wound w) => w.Type == WoundType.Heart || w.Type == WoundType.Aorta || w.Type == WoundType.Spine)))
		{
			BodyShotStagger(p, p.Ped, "point-blank torso at " + num.ToString("0.00") + " m");
			effects.Add("point-blank torso: staggered (0.9.9.35)");
			return;
		}
		o.Down = true;
		o.DownWhy = "point-blank@" + now;
		try
		{
			OrgCollapse(p.Ped, forever: false);
		}
		catch
		{
		}
		effects.Add("point-blank: dropped (torso/vital)");
		Log.Info("organic: ped " + p.Ped + " point-blank torso/vital at " + num.ToString("0.00") + " m - dropped");
	}

	private static bool IsSelfCareText(string t)
	{
		if (string.IsNullOrEmpty(t))
		{
			return false;
		}
		if (!t.StartsWith("Examine yourself", StringComparison.OrdinalIgnoreCase) && !t.Equals("Treat wounds", StringComparison.OrdinalIgnoreCase))
		{
			return t.StartsWith("Checking yourself", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private void ForceSelfMenuTarget()
	{
		_menuSelf = true;
		_pKey = -1;
		if (!Patients.TryGetValue(_player, out var value) || value == null)
		{
			value = Track(_player, isPlayer: true);
		}
		if (value != null)
		{
			value.IsPlayer = true;
			_menuTarget = value;
		}
	}

	private void CoreIconsTick(int now)
	{
		if (!Cfg.HideCores)
		{
			if (_coresHidden)
			{
				CoreIconsRestore();
			}
		}
		else
		{
			if (_nextCores != 0 && now < _nextCores && now > _nextCores - 15000)
			{
				return;
			}
			_nextCores = now + 3000;
			try
			{
				SetCoreIcons(2);
				_coresHidden = true;
				if (!_coresLogged)
				{
					_coresLogged = true;
					Log.Info("hud: hiding health/stamina/deadeye CORE icons only (_UITUTORIAL_SET_RPG_ICON_VISIBILITY ALWAYS_HIDE); rings stay");
				}
			}
			catch (Exception ex)
			{
				Log.Error("hide cores: " + ex.Message);
			}
		}
	}

	private void CoreIconsRestore()
	{
		try
		{
			SetCoreIcons(0);
		}
		catch
		{
		}
		_coresHidden = false;
		_nextCores = 0;
	}

	private static void SetCoreIcons(int vis)
	{
		Function.Call(13913561946019128935uL, 5, vis);
		Function.Call(13913561946019128935uL, 1, vis);
		Function.Call(13913561946019128935uL, 3, vis);
	}

	private void ShotEvidenceFrame()
	{
		try
		{
			if (_player == 0)
			{
				return;
			}
			if (N.IsShooting(_player))
			{
				_lastShotMs = Now;
			}
			try
			{
				if (N.LastImpact(_player, out var v) && (v.X != 0f || v.Y != 0f || v.Z != 0f))
				{
					if (_playerImpactSeen)
					{
						float num = v.X - _playerImpact.X;
						float num2 = v.Y - _playerImpact.Y;
						float num3 = v.Z - _playerImpact.Z;
						if (num * num + num2 * num2 + num3 * num3 > 0.0001f)
						{
							_lastShotMs = Now;
						}
					}
					_playerImpact = v;
					_playerImpactSeen = true;
				}
			}
			catch
			{
			}
			uint num4 = N.HeldWeapon(_player);
			if (num4 != 0 && (IsGunWeapon(num4) || N.IsFirearmOrBow(num4)))
			{
				int num5 = AmmoInClip(_player, num4);
				if (num5 >= 0)
				{
					if (_playerClipWeapon == num4 && _playerClipAmmo >= 0 && num5 < _playerClipAmmo)
					{
						_lastShotMs = Now;
						if (Now - _shotEvLogged > 2000)
						{
							_shotEvLogged = Now;
							Log.Dbg("shot-evidence: ammo in clip " + _playerClipAmmo + " -> " + num5 + " (weapon 0x" + num4.ToString("X8") + ")");
						}
					}
					_playerClipWeapon = num4;
					_playerClipAmmo = num5;
					return;
				}
			}
			_playerClipWeapon = 0u;
			_playerClipAmmo = -1;
		}
		catch
		{
		}
	}

	private unsafe static int AmmoInClip(int ped, uint weapon)
	{
		if (ped == 0 || weapon == 0)
		{
			return -1;
		}
		try
		{
			int num = 0;
			int* ptr = &num;
			return Function.Call<bool>(3319718231269668700uL, new InputArgument[3]
			{
				ped,
				new InputArgument((ulong)(long)(IntPtr)ptr),
				weapon
			}) ? num : (-1);
		}
		catch
		{
			return -1;
		}
	}

	private void ApplyPistolWhipEffects(Patient p, BodyPart part)
	{
		if (p != null && !p.IsPlayer && OrgOn && (part == BodyPart.Head || part == BodyPart.Neck) && _org.TryGetValue(p.Ped, out var value) && value != null && value.PendingDeath == null)
		{
			Log.Info("blunt: ped " + p.Ped + " pistol-whip / butt to the head - counts as a head blow, not a gunshot (no dazed knock-over)");
		}
	}

	private static HashSet<uint> StackCtrl()
	{
		if (_stackCtrl == null)
		{
			_stackCtrl = new HashSet<uint>();
			string[] bodyStackControls = BodyStackControls;
			foreach (string s in bodyStackControls)
			{
				_stackCtrl.Add(Joaat(s));
			}
		}
		return _stackCtrl;
	}

	private static uint[] WheelCtrl()
	{
		if (_wheelCtrl == null)
		{
			_wheelCtrl = new uint[WheelControls.Length];
			for (int i = 0; i < WheelControls.Length; i++)
			{
				_wheelCtrl[i] = Joaat(WheelControls[i]);
			}
		}
		return _wheelCtrl;
	}

	private string ResolveNextControlName()
	{
		string text = (string.IsNullOrWhiteSpace(Cfg.NextControl) ? "INPUT_CONTEXT_B" : Cfg.NextControl.Trim());
		uint num = Joaat(string.IsNullOrWhiteSpace(Cfg.TreatControl) ? "INPUT_WHISTLE" : Cfg.TreatControl.Trim());
		uint num2 = Joaat(text);
		if (num2 != 0 && num2 != num && !StackCtrl().Contains(num2))
		{
			return text;
		}
		uint num3 = Joaat("INPUT_CONTEXT_B");
		if (num3 != 0 && num3 != num && !StackCtrl().Contains(num3))
		{
			if (!string.Equals(text, "INPUT_CONTEXT_B", StringComparison.OrdinalIgnoreCase))
			{
				Log.Info("0.7.9: NextControl " + text + " collides with Treat or the body stack (E/G/R/H) - using INPUT_CONTEXT_B");
			}
			return "INPUT_CONTEXT_B";
		}
		Log.Info("0.7.9: no safe Next control - Next prompt off");
		return "";
	}

	private void SyncCareSlots()
	{
		Wound wound = null;
		TreatKind treatKind = TreatKind.Bandage;
		bool flag = false;
		bool flag2 = false;
		if (_menuItems != null && _cursor >= 0 && _cursor < _menuItems.Count)
		{
			TreatOption treatOption = _menuItems[_cursor];
			wound = treatOption.Target;
			treatKind = treatOption.Kind;
			flag = treatOption.IsExamine;
			flag2 = treatOption.Target == null;
		}
		_careSlots.Clear();
		Dictionary<Wound, int> dictionary = new Dictionary<Wound, int>();
		if (_menuItems != null)
		{
			for (int i = 0; i < _menuItems.Count; i++)
			{
				TreatOption treatOption2 = _menuItems[i];
				if (treatOption2.Target != null)
				{
					if (!dictionary.TryGetValue(treatOption2.Target, out var value))
					{
						value = _careSlots.Count;
						dictionary[treatOption2.Target] = value;
						_careSlots.Add(new List<int>());
					}
					_careSlots[value].Add(i);
				}
				else
				{
					_careSlots.Add(new List<int> { i });
				}
			}
		}
		_slotI = 0;
		_actI = 0;
		if (_careSlots.Count == 0)
		{
			_cursor = 0;
			return;
		}
		if (wound != null && dictionary.TryGetValue(wound, out var value2))
		{
			_slotI = value2;
		}
		else if (flag2)
		{
			for (int j = 0; j < _careSlots.Count; j++)
			{
				TreatOption treatOption3 = _menuItems[_careSlots[j][0]];
				if (treatOption3.Target == null && treatOption3.IsExamine == flag && treatOption3.Kind == treatKind)
				{
					_slotI = j;
					break;
				}
			}
		}
		List<int> list = _careSlots[_slotI];
		for (int k = 0; k < list.Count; k++)
		{
			TreatOption treatOption4 = _menuItems[list[k]];
			if (treatOption4.Kind == treatKind && treatOption4.IsExamine == flag)
			{
				_actI = k;
				break;
			}
		}
		_cursor = list[_actI];
	}

	private int CareSlotCount()
	{
		return _careSlots.Count;
	}

	private int CareActionCount()
	{
		if (_slotI < 0 || _slotI >= _careSlots.Count)
		{
			return 0;
		}
		return _careSlots[_slotI].Count;
	}

	private void ApplyCareCursor()
	{
		if (_slotI < 0 || _slotI >= _careSlots.Count)
		{
			_cursor = 0;
			return;
		}
		List<int> list = _careSlots[_slotI];
		if (list.Count == 0)
		{
			_cursor = 0;
			return;
		}
		if (_actI < 0)
		{
			_actI = 0;
		}
		_actI %= list.Count;
		_cursor = list[_actI];
	}

	private void CycleCareSlot(int now)
	{
		if (_careSlots.Count != 0)
		{
			_slotI = (_slotI + 1) % _careSlots.Count;
			_actI = 0;
			ApplyCareCursor();
			_listTimeoutAt = now + Cfg.ListTimeoutMs;
			_nextPromptScan = 0;
		}
	}

	private void CycleCareAction(int now)
	{
		if (_careSlots.Count != 0)
		{
			List<int> list = _careSlots[_slotI];
			if (list.Count > 1)
			{
				_actI = (_actI + 1) % list.Count;
				ApplyCareCursor();
				_listTimeoutAt = now + Cfg.ListTimeoutMs;
				_nextPromptScan = 0;
			}
		}
	}

	private void ResetNextHold()
	{
		_nextDownAt = 0;
		_nextHoldFired = false;
		_nextIgnoreUntilUp = false;
	}

	private void ArmNextIgnoreIfDown()
	{
		ResetNextHold();
		if (_cF != 0 && (N.ControlPressed(_cF) || N.DisabledPressed(_cF)))
		{
			_nextIgnoreUntilUp = true;
		}
	}

	private void SuppressWeaponWheel()
	{
	}

	private bool _waitCtrlIsWhistle()
	{
		if (_cWhistle != 0)
		{
			return ((_pMain == _pMainR) ? _cR : ((_pMain == _pMainAlt) ? _cAlt : _cF)) == _cWhistle;
		}
		return false;
	}

	private void TapWhistle(int now)
	{
		if (_tapWhistleAt != int.MinValue && now - _tapWhistleAt < 800 && now >= _tapWhistleAt)
		{
			return;
		}
		_tapWhistleAt = now;
		int num = N.PlayerPed();
		if (num != 0 && !N.IsOnMount(num))
		{
			Function.Call(15438368226687565526uL, num, Joaat("WHISTLEHORSELONG"), Joaat("UNSPECIFIED"));
			int num2 = 0;
			try
			{
				num2 = Function.Call<int>(5114412290720694185uL, new InputArgument[1] { N.PlayerId() });
			}
			catch
			{
			}
			bool flag = false;
			if (num2 != 0 && N.Exists(num2) && !N.IsDead(num2))
			{
				Function.Call(13463040864562367086uL, num2, num, 3);
				flag = true;
			}
			try
			{
				AppDomain.CurrentDomain.SetData("KATHETO.Whistle.v1", now);
			}
			catch
			{
			}
			Log.Info("H tap: whistle (" + (flag ? ("horse " + num2 + " called") : "no horse found") + ")");
		}
	}

	private void NextTapHoldTick(int now)
	{
		if (!_menuOpen || _cF == 0)
		{
			ResetNextHold();
			return;
		}
		SuppressWeaponWheel();
		if (_cF == _cContextB)
		{
			N.DisableControl(_cMelee);
			N.DisableControl(_cMeleeAlt);
		}
		bool flag = N.ControlPressed(_cF) || N.DisabledPressed(_cF);
		if (_nextIgnoreUntilUp)
		{
			if (!flag)
			{
				_nextIgnoreUntilUp = false;
			}
		}
		else if (flag)
		{
			if (_nextDownAt == 0)
			{
				_nextDownAt = now;
				_nextHoldFired = false;
			}
			else if (!_nextHoldFired && now - _nextDownAt >= Cfg.NextHoldMs)
			{
				_nextHoldFired = true;
				CycleCareAction(now);
			}
		}
		else
		{
			if (_nextDownAt != 0 && !_nextHoldFired)
			{
				CycleCareSlot(now);
			}
			_nextDownAt = 0;
			_nextHoldFired = false;
		}
	}

	private void CarePromptsShow()
	{
		int num = ((CareSlotCount() > 1 && _pNextF != 0) ? _pNextF : 0);
		if (num != _pNext)
		{
			PShow(_pNext, on: false);
			_pNext = num;
		}
		if (_pNext != 0)
		{
			PSetText(_pNext, "Next (" + (_slotI + 1) + "/" + CareSlotCount() + ")");
			PShow(_pNext, on: true);
		}
		if (_pNextHold != 0 && _menuOpen && CareActionCount() > 1)
		{
			PSetText(_pNextHold, "Change action");
			PShow(_pNextHold, on: true);
		}
		else if (_pNextHold != 0)
		{
			PShow(_pNextHold, on: false);
		}
	}

	private void CarePagerGuard()
	{
		int[] array = new int[4] { _pNextF, _pNextR, _pWheel, _pNextHold };
		foreach (int num in array)
		{
			if (num != 0 && _pVisible.Contains(num))
			{
				bool flag = false;
				if (num == _pNextF)
				{
					flag = _menuOpen && CareSlotCount() > 1 && _pNext == num;
				}
				else if (num == _pNextHold)
				{
					flag = _menuOpen && CareActionCount() > 1;
				}
				if (!flag)
				{
					PShow(num, on: false, "pager: " + ((!_menuOpen) ? "no list open" : "not the active pager"));
				}
			}
		}
		if ((!_menuOpen || CareSlotCount() <= 1) && _pNext != 0 && !_pVisible.Contains(_pNext))
		{
			_pNext = 0;
		}
	}

	private bool HasActiveTreatableWound(Patient p)
	{
		if (p == null || p.State == PatientState.Dead || p.Wounds == null || p.Wounds.Count == 0)
		{
			return false;
		}
		Rules rules = RulesFor(p);
		foreach (Wound wound in p.Wounds)
		{
			if (wound.Bleed(rules) > 0.0001f)
			{
				return true;
			}
			WoundRule woundRule = rules.R(wound.Type);
			if (!wound.Tourniquet && (woundRule.CanTourniquet || Treatment.LimbNeedsTourniquet(wound, rules)))
			{
				return true;
			}
			if (woundRule.CanSeal && !wound.Sealed)
			{
				return true;
			}
			if (woundRule.CanBandage && !wound.Bandaged && !wound.Tourniquet && (wound.Type != WoundType.Fracture || !wound.Splinted) && (!woundRule.CanSeal || !wound.Sealed))
			{
				return true;
			}
			if (wound.Type == WoundType.Fracture && !wound.Splinted)
			{
				return true;
			}
			if (wound.Infected && !wound.Disinfected)
			{
				return true;
			}
			if (wound.Open && !wound.Disinfected && woundRule.Infects && wound.Type != WoundType.Fracture)
			{
				return true;
			}
		}
		if (!p.Stabilized && (p.Wounds.Exists((Wound w) => Patient.IsInternal(w.Type)) || p.InShock(rules)))
		{
			return true;
		}
		return false;
	}

	private bool SelfInCombatOrAiming()
	{
		if (_player == 0)
		{
			return true;
		}
		if (N.IsFreeAiming() || N.InMelee(_player) || N.IsShooting(_player))
		{
			return true;
		}
		try
		{
			return Function.Call<bool>(5213464110014277518uL, new InputArgument[2] { _player, 0 });
		}
		catch
		{
			return false;
		}
	}

	private bool SelfPromptAllowed(int now)
	{
		if (!Patients.TryGetValue(_player, out var value) || value == null || value.State == PatientState.Dead)
		{
			return false;
		}
		if (SelfInCombatOrAiming())
		{
			return false;
		}
		return HasActiveTreatableWound(value);
	}

	private void HiddenSelfExamTick(int now)
	{
		_selfHoldAt = 0;
		_selfHoldFired = false;
	}

	internal bool SkPoseBlocked(int ped)
	{
		try
		{
			return N.IsHogtied(ped) || N.IsBeingHogtied(ped) || IsHostage(ped) || PedIsCarried(ped) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped });
		}
		catch
		{
			return true;
		}
	}

	private KoRules SkRules()
	{
		if (_skRules == null)
		{
			_skRules = new KoRules();
		}
		_skRules.KoBlows = Cfg.BluntKnockoutHeadBlows;
		_skRules.LfdBlows = Cfg.BluntKillHeadBlows;
		return _skRules;
	}

	private KoObs ObserveKo(int ped, int now)
	{
		KoObs koObs = default(KoObs);
		koObs.Now = now;
		KoObs result = koObs;
		try
		{
			result.Hogtied = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
		}
		catch
		{
		}
		try
		{
			result.Attached = PedIsCarried(ped) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			result.CarryAnim = N.IsCarryPickupOrPutdownState(N.CarriableState(ped));
		}
		catch
		{
		}
		return result;
	}

	private string SkKnockOut(int ped)
	{
		if (Cfg.BluntKoAllowHogtie)
		{
			try
			{
				N.SetLassoHogtieFlag(ped, 0, value: true);
			}
			catch
			{
			}
		}
		bool dead = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		try
		{
			dead = N.DeadNpc(ped) || N.IsDead(ped);
		}
		catch
		{
		}
		try
		{
			flag2 = N.IsRagdoll(ped);
		}
		catch
		{
		}
		try
		{
			flag4 = N.IsGettingUp(ped);
		}
		catch
		{
		}
		try
		{
			flag3 = N.TaskRunning(ped, 17943510727269112360uL) || N.TaskRunning(ped, 4804324860836235237uL);
		}
		catch
		{
		}
		try
		{
			flag = flag2 || flag4 || !StandingUpright(ped);
		}
		catch
		{
			flag = flag2 || flag4;
		}
		KoDropRule.Kind kind = KoDropRule.Pick(Cfg.Org.CollapseStyle, dead, flag, flag2, flag3, flag4);
		KoDiagDrop(ped, kind, dead, flag2, flag4, flag3);
		KoFixRule0952.Plan plan = KoClipPlan(ped, dead, flag2, flag4, flag3);
		switch (plan)
		{
		case KoFixRule0952.Plan.Now:
			KoClipApply(ped, afterWait: false);
			kind = KoDropRule.Kind.FlagsOnly;
			break;
		case KoFixRule0952.Plan.Later:
			KoClipWait(ped, flag2, flag4);
			kind = KoDropRule.Kind.FlagsOnly;
			break;
		}
		switch (kind)
		{
		case KoDropRule.Kind.Ragdoll:
			try
			{
				ORagdoll(ped, Cfg.Org.KoRagdollMinMs, Cfg.Org.KoRagdollMaxMs, Cfg.Org.RagdollType);
			}
			catch
			{
			}
			break;
		case KoDropRule.Kind.KnockoutTask:
			try
			{
				N.KnockedOutRaw(ped, Cfg.SkKoPermanent);
			}
			catch
			{
			}
			break;
		}
		if (Cfg.SkKoBlockCombat)
		{
			try
			{
				N.BlockEvents(ped, on: true);
			}
			catch
			{
			}
		}
		_skPerm.Add(ped);
		return plan switch
		{
			KoFixRule0952.Plan.Now => "hostage: one non-permanent knock-out clip (flinch ignored)", 
			KoFixRule0952.Plan.Later => "hostage: knock-out clip waits for his flinch to end", 
			_ => KoDropRule.HowText(kind, Cfg.SkKoPermanent, Cfg.SkKoBlockCombat), 
		};
	}

	private void SkKoEnd(int ped, string why)
	{
		_koClipPending.Remove(ped);
		_koClipCheck.Remove(ped);
		if (!_skPerm.Remove(ped))
		{
			return;
		}
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				return;
			}
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped) || PedIsCarried(ped) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped }))
			{
				Log.Info("blunt: ped " + ped + " KO over (" + why + ") - tied / carried / held, the game keeps him");
				return;
			}
			if (Cfg.SkKoBlockCombat && !IsHostage(ped))
			{
				try
				{
					N.BlockEvents(ped, on: false);
				}
				catch
				{
				}
			}
			if (N.TaskRunning(ped, 17943510727269112360uL))
			{
				N.ClearTasks(ped);
			}
			Log.Info("blunt: ped " + ped + " KO over (" + why + ") - Wounds' knockout cleared, vanilla get-up");
		}
		catch
		{
		}
	}

	private void SkKoWatchdog(int now)
	{
		if (_skPerm.Count == 0 || (now - _skWatchAt < 2000 && now >= _skWatchAt))
		{
			return;
		}
		_skWatchAt = now;
		foreach (int item in _skPerm.ToList())
		{
			if (!_bluntKo.ContainsKey(item))
			{
				Log.Info("[STATE-MISMATCH] Wounds: ped " + item + " still had Wounds' knockout with no KO record - watchdog clears it");
				SkKoEnd(item, "watchdog: no Wounds record");
			}
		}
	}

	private bool SkLying(int ped)
	{
		try
		{
			if (InBluntKo(ped) || IsLeftForDead(ped) || N.IsHogtied(ped))
			{
				return true;
			}
			return N.CarriableState(ped) >= 3;
		}
		catch
		{
			return false;
		}
	}

	private void ResetListHold()
	{
		_listHoldAt = 0;
		_listHoldFired = false;
	}

	private void ListTapHoldTick(int now)
	{
		if (!_menuOpen || _cR == 0 || (_menuSelf && Cfg.SelfTScheme))
		{
			ResetListHold();
			return;
		}
		if (_hmWaitUp)
		{
			if (N.ControlPressed(_cR) || N.DisabledPressed(_cR))
			{
				ResetListHold();
				return;
			}
			_hmWaitUp = false;
		}
		bool flag = TreatTargetDead();
		if (!flag)
		{
			SuppressWeaponWheel();
		}
		if (Cfg.MenuKeysEnabled && !flag)
		{
			if (_cMenuNext != 0)
			{
				N.DisableControl(_cMenuNext);
			}
			if (_cMenuUse != 0)
			{
				N.DisableControl(_cMenuUse);
			}
			if (_cMenuNext != 0 && N.DisabledJustPressed(_cMenuNext))
			{
				StepCursor(1, now);
				_listTimeoutAt = now + Cfg.ListTimeoutMs;
				Log.Dbg("menu: next -> " + (_cursor + 1) + "/" + _menuItems.Count);
			}
			else if (_cMenuUse != 0 && N.DisabledJustPressed(_cMenuUse) && !_mainBlocked)
			{
				Log.Info("menu: use " + (_cursor + 1) + "/" + _menuItems.Count + " via " + Cfg.MenuUseControl);
				Select(_cursor);
				_listTimeoutAt = now + Cfg.ListTimeoutMs;
				_nextPromptScan = 0;
				return;
			}
		}
		if (_waitRelease && _waitCtrl == _cR)
		{
			ResetListHold();
			return;
		}
		if (N.ControlPressed(_cR) || N.DisabledPressed(_cR))
		{
			if (_listHoldAt == 0)
			{
				_listHoldAt = now;
				_listHoldFired = false;
			}
			else if (!_listHoldFired && now - _listHoldAt >= Cfg.TreatHoldMs)
			{
				_listHoldFired = true;
				_waitRelease = true;
				_waitCtrl = _cR;
				Select(_cursor);
				_listTimeoutAt = now + Cfg.ListTimeoutMs;
				_nextPromptScan = 0;
			}
			return;
		}
		if (_listHoldAt != 0 && !_listHoldFired)
		{
			if (flag)
			{
				Log.Info("death card: tap H - closed (read-only)");
				ResetListHold();
				CloseMenu();
				return;
			}
			StepCursor(1, now);
		}
		ResetListHold();
	}

	private void TreatListPromptsShow()
	{
		if (Cfg.MenuKeysEnabled && _menuOpen && !TreatTargetDead() && _menuItems != null && _menuItems.Count > 0)
		{
			PShow(_pMenuNext, _menuItems.Count > 1, "menu: next option");
			PShow(_pMenuUse, on: true, "menu: use");
			if (_pMenuUse != 0)
			{
				try
				{
					N.PromptEnabled(_pMenuUse, !_mainBlocked);
				}
				catch
				{
				}
			}
		}
		if (_pNext != 0)
		{
			PShow(_pNext, on: false);
			_pNext = 0;
		}
		if (_pNextF != 0)
		{
			PShow(_pNextF, on: false, "0.8.0: no F pager");
		}
		if (_pNextR != 0)
		{
			PShow(_pNextR, on: false, "0.8.0: next is tap H");
		}
		if (_pNextHold != 0)
		{
			PShow(_pNextHold, on: false, "0.8.0: no F change-action");
		}
		if (_pWheel != 0)
		{
			PShow(_pWheel, on: false, "0.8.0: no wheel pager");
		}
		if (_pMainF != 0)
		{
			PShow(_pMainF, on: false, "0.8.0: F is never a treat key");
		}
		if (_pMain == 0 || _menuItems == null || _menuItems.Count <= 1)
		{
			return;
		}
		if (!_pText.TryGetValue(_pMain, out var value) || value == null)
		{
			value = "";
		}
		string text = "  [" + (_cursor + 1) + "/" + _menuItems.Count + (string.IsNullOrWhiteSpace(Cfg.HMenuTagHint) ? "" : ("  " + Cfg.HMenuTagHint.Trim())) + "]";
		if (!value.EndsWith(text, StringComparison.Ordinal))
		{
			int num = value.LastIndexOf("  [", StringComparison.Ordinal);
			if (num >= 0 && value.EndsWith("]", StringComparison.Ordinal))
			{
				value = value.Substring(0, num);
			}
			PSetText(_pMain, value + text);
		}
	}

	private bool PromptExamineOk(int ped)
	{
		if (ped == 0 || !N.Exists(ped))
		{
			return false;
		}
		bool flag = false;
		try
		{
			flag = N.IsHogtied(ped) || N.IsBeingHogtied(ped) || IsHostage(ped) || PedIsCarried(ped);
		}
		catch
		{
		}
		if (!flag)
		{
			return true;
		}
		if (Cfg.ExamineAlwaysOnRestrained)
		{
			return true;
		}
		if (!Patients.TryGetValue(ped, out var value) || value == null)
		{
			return false;
		}
		if (value.State == PatientState.Dead)
		{
			return true;
		}
		return HasActiveTreatableWound(value);
	}

	private bool PedIsCarried(int ped)
	{
		if (_player == 0 || ped == 0)
		{
			return false;
		}
		try
		{
			if (!Function.Call<bool>(12182780296507596207uL, new InputArgument[1] { _player }))
			{
				return false;
			}
			return Function.Call<int>(15566354743653312918uL, new InputArgument[1] { _player }) == ped;
		}
		catch
		{
			return false;
		}
	}

	private void TalkDecision(string d)
	{
		if (!(d == _talkDecision))
		{
			_talkDecision = d;
			Log.Info("talk decision: " + d);
		}
	}

	private bool TalkTreatable(int target)
	{
		if (!Cfg.TalkTreatableWins || target <= 0 || target == _player)
		{
			return false;
		}
		if (DeadForTreat(target))
		{
			return false;
		}
		try
		{
			if (IsOutCold(target) || IsDowned(target) || IsRestrainedForExam(target))
			{
				return true;
			}
			if (!Patients.TryGetValue(target, out var value) || value == null)
			{
				return false;
			}
			if (value.State == PatientState.Dead)
			{
				return false;
			}
			if (value.Wounds != null && value.Wounds.Count > 0)
			{
				return true;
			}
			if (100f - value.Blood >= Cfg.TalkTreatableBloodLossPct)
			{
				return true;
			}
			return HasActiveTreatableWound(value);
		}
		catch
		{
			return false;
		}
	}

	internal bool DeadForTreat(int ped)
	{
		if (ped <= 0 || ped == _player)
		{
			return false;
		}
		try
		{
			if (N.Exists(ped) && N.IsDead(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		if (Patients.TryGetValue(ped, out var value) && value != null)
		{
			return value.State == PatientState.Dead;
		}
		return false;
	}

	internal bool TreatTargetDead()
	{
		int ped = ((_menuOpen && _menuTarget != null && !_menuSelf) ? _menuTarget.Ped : _pKey);
		return DeadForTreat(ped);
	}

	private bool IsRestrainedForExam(int ped)
	{
		if (!Cfg.ExamineAlwaysOnRestrained || ped == 0 || ped == _player)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped) || !N.IsPed(ped))
			{
				return false;
			}
			return N.IsHogtied(ped) || N.IsBeingHogtied(ped) || IsHostage(ped) || PedIsCarried(ped);
		}
		catch
		{
			return false;
		}
	}

	private uint[] TalkCtrls()
	{
		string text = Cfg.TalkControls ?? "";
		if (_talkCtrls == null || !string.Equals(text, _talkCtrlsSrc, StringComparison.Ordinal))
		{
			List<uint> list = new List<uint>();
			string[] array = text.Split(new char[4] { ',', ';', ' ', '|' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i].Trim();
				if (text2.Length != 0)
				{
					if (text2.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && uint.TryParse(text2.Substring(2), NumberStyles.HexNumber, null, out var result))
					{
						list.Add(result);
					}
					else
					{
						list.Add(PromptDraw.Joaat(text2.ToUpperInvariant()));
					}
				}
			}
			_talkCtrls = list.ToArray();
			_talkCtrlsSrc = text;
		}
		return _talkCtrls;
	}

	private unsafe int InteractionTargetPed()
	{
		int num = 0;
		try
		{
			if (!Function.Call<bool>(4531175004312642785uL, new InputArgument[4]
			{
				N.PlayerId(),
				new InputArgument((ulong)(long)(IntPtr)(&num)),
				false,
				false
			}) || num == 0 || !N.Exists(num) || !N.IsPed(num))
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

	private bool VanillaTalkNow(int now, int target, out string why)
	{
		why = null;
		bool flag = false;
		bool flag2 = (TalkTreatableNow = TalkTreatable(target));
		try
		{
			flag = flag2 || _menuOpen || (target > 0 && N.Exists(target) && (N.IsDead(target) || IsDowned(target) || IsOutCold(target) || N.IsHogtied(target) || N.IsBeingHogtied(target) || IsHostage(target) || PedIsCarried(target)));
		}
		catch
		{
		}
		if (!Cfg.IgnoreHWhenTalkPrompt || _player == 0)
		{
			return false;
		}
		if (Cfg.SkNoGlobalYield && !KatBody.MayYieldH(target, talkable: true, flag))
		{
			_talkStickTarget = 0;
			_talkSeenAt = int.MinValue;
			if (flag2)
			{
				TalkDecision("ped " + target + " is hurt - Treat wins H, vanilla talk suppressed on him");
			}
			else if (target <= 0)
			{
				TalkDecision("no target (ped 0) - H is never yielded globally");
			}
			else
			{
				TalkDecision("ped " + target + " is out / restrained / dead - H stays Check health");
			}
			return false;
		}
		bool flag3 = _pMain != 0 && _pVisible.Contains(_pMain);
		try
		{
			if (Cfg.TalkYieldLockOn && !flag)
			{
				int num = InteractionTargetPed();
				if (num != 0 && num != _player && !N.IsDead(num) && !N.IsHogtied(num) && !N.IsBeingHogtied(num) && !IsDowned(num) && !IsHostage(num) && !PedIsCarried(num))
				{
					why = "locked on to ped " + num;
				}
			}
			if (why == null && !flag)
			{
				uint[] array = TalkCtrls();
				for (int i = 0; i < array.Length; i++)
				{
					uint num2 = array[i];
					if (num2 != 0 && num2 != _cR && N.ControlActionInPrompt(num2))
					{
						why = "game prompt on 0x" + num2.ToString("X8");
						break;
					}
				}
			}
			if (why == null && !flag && !flag3 && _cR != 0 && N.ControlActionInPrompt(_cR))
			{
				why = "game prompt on H";
			}
		}
		catch
		{
		}
		if (flag2)
		{
			_talkStickTarget = 0;
			TalkDecision("ped " + target + " is hurt - Treat wins H, vanilla talk suppressed on him");
			return false;
		}
		if (why != null)
		{
			_talkSeenAt = now;
			_talkStickTarget = target;
			TalkDecision("yield to vanilla talk on ped " + target + " (" + why + ") - Treat hidden, sticky");
			return true;
		}
		if (_talkSeenAt != int.MinValue)
		{
			if (target != 0 && target == _talkStickTarget && now - _talkSeenAt < Cfg.TalkStickyMaxMs)
			{
				why = "sticky on same ped";
				return true;
			}
			if ((!Cfg.SkNoGlobalYield || target == _talkStickTarget) && now - _talkSeenAt < Cfg.TalkStickyMs)
			{
				why = "talk gone < " + Cfg.TalkStickyMs + " ms";
				return true;
			}
		}
		_talkStickTarget = 0;
		TalkDecision("no vanilla talk - Treat may show");
		return false;
	}

	private bool TalkYieldTick(int now, int target)
	{
		try
		{
			OutMuteTick(now, target);
		}
		catch
		{
		}
		try
		{
			KoCarryTick(now);
		}
		catch
		{
		}
		if (!Cfg.IgnoreHWhenTalkPrompt || _cR == 0)
		{
			_talkHoldBlock = false;
			return false;
		}
		bool flag = N.ControlPressed(_cR) || N.DisabledPressed(_cR);
		string why;
		bool num = VanillaTalkNow(now, target, out why);
		if (num && flag)
		{
			_talkHoldBlock = true;
			_talkHoldTgt = target;
		}
		if (!flag || (Cfg.SkNoGlobalYield && (target != _talkHoldTgt || TalkTreatableNow)))
		{
			_talkHoldBlock = false;
		}
		if (!num)
		{
			return _talkHoldBlock;
		}
		return true;
	}

	private void NoteHeadImpact(int ped, string why)
	{
		if (ped == 0)
		{
			return;
		}
		_headHitAt[ped] = Now;
		if (_headHitAt.Count > 256)
		{
			int num = Now - 120000;
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, int> item in _headHitAt)
			{
				if (item.Value < num)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				_headHitAt.Remove(item2);
			}
		}
		Log.Dbg("head impact: ped " + ped + " (" + why + ")");
	}

	private bool RecentHeadImpact(int ped)
	{
		if (ped != 0 && _headHitAt.TryGetValue(ped, out var value))
		{
			return Now - value <= Cfg.HeadImpactWindowMs;
		}
		return false;
	}

	private bool HeadEvidence(int ped)
	{
		if (RecentHeadImpact(ped))
		{
			return true;
		}
		if (_headBlows.TryGetValue(ped, out var value))
		{
			return value > 0;
		}
		return false;
	}

	private bool ApiConcussionAllowed(int ped)
	{
		if (!Cfg.ApiConcussionNeedsHeadHit || ped == _player)
		{
			return true;
		}
		if (RecentHeadImpact(ped))
		{
			return true;
		}
		if (!_apiConcussRefusedLog.TryGetValue(ped, out var value) || Now - value > 10000)
		{
			_apiConcussRefusedLog[ped] = Now;
			if (_apiConcussRefusedLog.Count > 128)
			{
				_apiConcussRefusedLog.Clear();
			}
			Log.Info("api concussion REFUSED for ped " + ped + ": no head impact in the last " + Cfg.HeadImpactWindowMs + " ms (leg / body blows never concuss)");
		}
		return false;
	}

	private bool FallHeadConcussion(int ped, float dmg)
	{
		if (dmg < Cfg.FallHeadConcussMinDamage)
		{
			return false;
		}
		float num = Math.Min(Cfg.FallHeadConcussMaxChance, (dmg - Cfg.FallHeadConcussMinDamage) * Cfg.FallHeadConcussPerDamage);
		bool flag = num > 0f && _orgRng.NextDouble() < (double)num;
		Log.Info("fall head impact: ped " + ped + " dmg=" + dmg.ToString("0.0") + " concussion chance " + (num * 100f).ToString("0") + "% -> " + (flag ? "CONCUSSED" : "no concussion"));
		return flag;
	}

	private bool ShouldDropPhantomMelee(int victim, int damager, float dmg, HitInput hit, uint weapon, out string why)
	{
		why = null;
		if (!Cfg.FleshDropInvalidAttacker)
		{
			return false;
		}
		if (AttackerCannotMelee(damager, victim, out why))
		{
			return true;
		}
		if (Cfg.FleshTinyDebounceMs > 0 && dmg > 0f && dmg < Cfg.FleshTinyMaxDmg && _fleshTinyAt != 0 && victim == _fleshTinyVictim && (damager == 0 || damager == _fleshTinyDamager))
		{
			int now = Now;
			if (now >= _fleshTinyAt && now - _fleshTinyAt < Cfg.FleshTinyDebounceMs)
			{
				why = "tiny residual " + dmg.ToString("0.0", Inv) + " within " + (now - _fleshTinyAt) + "ms (debounce " + Cfg.FleshTinyDebounceMs + "ms)";
				return true;
			}
		}
		return false;
	}

	private bool AttackerCannotMelee(int damager, int victim, out string why)
	{
		why = "absent";
		if (damager == 0)
		{
			return true;
		}
		try
		{
			if (!N.Exists(damager))
			{
				why = "absent";
				return true;
			}
		}
		catch
		{
			why = "absent";
			return true;
		}
		try
		{
			if (N.IsDead(damager))
			{
				why = "dead";
				return true;
			}
		}
		catch
		{
		}
		if (InBluntKo(damager))
		{
			why = "ko";
			return true;
		}
		if (IsLeftForDead(damager))
		{
			why = "left-for-dead";
			return true;
		}
		if (Patients.TryGetValue(damager, out var value) && value != null)
		{
			if (value.LeftForDead)
			{
				why = "left-for-dead";
				return true;
			}
			if (value.State == PatientState.Dead)
			{
				why = "dead";
				return true;
			}
		}
		if (OrgIsOut(damager))
		{
			why = "unconscious";
			return true;
		}
		try
		{
			if (N.IsInWrithe(damager) || N.IsIncapacitated(damager))
			{
				why = "down";
				return true;
			}
			if (N.IsHogtied(damager))
			{
				why = "hogtied";
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (victim != 0 && N.Exists(victim) && N.Exists(damager))
			{
				float fleshMeleeReachM = Cfg.FleshMeleeReachM;
				float num = Dist(N.Coords(damager), N.Coords(victim));
				if (num > fleshMeleeReachM)
				{
					why = "reach " + num.ToString("0.0", Inv) + "m>" + fleshMeleeReachM.ToString("0.0", Inv) + "m";
					return true;
				}
			}
		}
		catch
		{
		}
		why = null;
		return false;
	}

	private void NoteFleshHitAccepted(int victim, int damager)
	{
		_fleshTinyAt = Now;
		_fleshTinyVictim = victim;
		_fleshTinyDamager = damager;
	}

	private float FleshWeaponMult(CaliberProfile prof, bool melee)
	{
		if (prof != null && prof.Class == Caliber.Knife)
		{
			return Cfg.FleshWeaponKnife;
		}
		if (prof != null && prof.Class == Caliber.Arrow)
		{
			return Cfg.FleshWeaponArrow;
		}
		if (melee)
		{
			return Cfg.FleshWeaponMelee;
		}
		return Cfg.FleshWeaponDefault;
	}

	private float FleshForceMult(float dmg)
	{
		float num = 0f;
		if (Cfg.FleshForceRefDmg > 0f)
		{
			num = Math.Max(0f, Math.Min(1f, dmg / Cfg.FleshForceRefDmg));
		}
		return Cfg.FleshForceMinMult + (Cfg.FleshForceMaxMult - Cfg.FleshForceMinMult) * num;
	}

	private float FleshDepthMult(HitResult hit)
	{
		if (hit == null || hit.Depth <= 0f)
		{
			return Cfg.FleshDepthZeroMult;
		}
		float num = 0f;
		if (Cfg.FleshDepthRef > 0f)
		{
			num = Math.Max(0f, Math.Min(1f, hit.Depth / Cfg.FleshDepthRef));
		}
		return Cfg.FleshDepthMinMult + (Cfg.FleshDepthMaxMult - Cfg.FleshDepthMinMult) * num;
	}

	private float FleshPartMult(BodyPart part)
	{
		switch (part)
		{
		case BodyPart.Head:
			return Cfg.FleshPartHead;
		case BodyPart.Neck:
			return Cfg.FleshPartNeck;
		case BodyPart.Torso:
			return Cfg.FleshPartTorso;
		default:
			if (Names.IsLimb(part))
			{
				return Cfg.FleshPartLimb;
			}
			return Cfg.FleshPartDefault;
		}
	}

	private void ApplyFleshHit(Patient patient, Wound w, CaliberProfile prof, float dmg, HitResult hit, bool merged, bool melee)
	{
		if (w == null)
		{
			return;
		}
		float num = FleshWeaponMult(prof, melee);
		float num2 = FleshForceMult(dmg);
		float configured = FleshDepthMult(hit);
		bool flag = prof != null && prof.Class == Caliber.Knife;
		configured = KnifeFix.FleshDepth(Cfg.Knife, flag, hit != null && hit.Depth > 0f, configured);
		float num3 = FleshPartMult(w.Part);
		float num4 = num * num2 * configured * num3;
		if (num4 < 0f)
		{
			num4 = 0f;
		}
		float severity = w.Severity;
		float num5 = w.Bleed(RulesFor(patient));
		if (!merged)
		{
			if (w.Hits < 1)
			{
				w.Hits = 1;
			}
			w.Severity = ((num4 > 0f) ? num4 : w.Severity);
		}
		else
		{
			if (w.Hits < 1)
			{
				w.Hits = 1;
			}
			int hits = w.Hits;
			float num6 = num4 * Cfg.FleshRestabAdd;
			for (int i = 1; i < hits; i++)
			{
				num6 *= Cfg.FleshRestabDim;
			}
			w.Severity = Math.Min(Cfg.FleshRestabMaxMult, w.Severity + num6);
			w.Hits++;
			w.Bandaged = false;
			w.Sealed = false;
			w.Stabilized = false;
			w.Disinfected = false;
			w.Tourniquet = false;
			w.OpenGameMin = 0f;
		}
		if (flag && Cfg.Knife.Enabled)
		{
			float bleed = w.Bleed(RulesFor(patient));
			float num7 = KnifeFix.FloorSeverity(Cfg.Knife, w.Severity, bleed);
			if (num7 > w.Severity)
			{
				if (Cfg.Knife.DebugLines)
				{
					Log.Info("[KNIFE] flesh stab " + Names.Part(w.Part) + " bled " + bleed.ToString("0.000", Inv) + "/s - raised to the " + Cfg.Knife.MinBleedPerSec.ToString("0.00", Inv) + "/s floor (sev " + w.Severity.ToString("0.00", Inv) + " -> " + num7.ToString("0.00", Inv) + ")");
				}
				w.Severity = num7;
			}
		}
		float num8 = w.Bleed(RulesFor(patient));
		string text = (patient.IsPlayer ? "player" : ("ped " + patient.Ped));
		Log.Info("BUG-023 " + (merged ? "merge" : "new") + ": " + text + " flesh (" + Names.Part(w.Part) + ") hits=" + w.Hits + " sev " + severity.ToString("0.00", Inv) + " -> " + w.Severity.ToString("0.00", Inv) + " weapon x" + num.ToString("0.00", Inv) + " force x" + num2.ToString("0.00", Inv) + " depth x" + configured.ToString("0.00", Inv) + " part x" + num3.ToString("0.00", Inv) + " bleed " + num5.ToString("0.00", Inv) + " -> " + num8.ToString("0.00", Inv) + "/s dmg=" + dmg.ToString("0.0", Inv));
	}

	internal bool IsOutCold(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped))
			{
				return false;
			}
			if (N.IsDead(ped))
			{
				Patients.TryGetValue(ped, out var value);
				return VanillaFistKoNotDead(ped, value);
			}
			if (Cfg.SkKoStateMachine && (InBluntKo(ped) || IsLeftForDead(ped)))
			{
				return true;
			}
			if (UprightAwake(ped, "IsOutCold"))
			{
				return false;
			}
			if (InBluntKo(ped) || IsLeftForDead(ped) || (OrgOn && OrgIsOut(ped)))
			{
				return true;
			}
			if (Cfg.NoRecordAwake && ped != _player && !HasHitRecord(ped))
			{
				return false;
			}
			if (N.IsIncapacitated(ped) || N.IsInWrithe(ped))
			{
				return true;
			}
			if (N.TaskRunning(ped, 17943510727269112360uL))
			{
				return true;
			}
			int num = 0;
			try
			{
				num = N.CarriableState(ped);
			}
			catch
			{
			}
			bool flag = false;
			try
			{
				flag = N.IsGettingUp(ped);
			}
			catch
			{
			}
			if (num >= 3 && !flag)
			{
				return true;
			}
			if (N.IsRagdoll(ped) && !flag)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal bool IsUnresponsive(int ped, Patient p = null)
	{
		if (IsOutCold(ped))
		{
			return true;
		}
		if (p == null)
		{
			Patients.TryGetValue(ped, out p);
		}
		if (p == null)
		{
			return false;
		}
		if (p.LeftForDead)
		{
			return true;
		}
		if (Cfg.Org != null && 100f - p.Blood >= Cfg.Org.UnconsciousLoss)
		{
			return true;
		}
		return false;
	}

	internal string ConsciousnessLabel(Patient p, bool downed)
	{
		string why;
		string text = ConsciousnessLabelWhy(p, downed, out why);
		int num = p?.Ped ?? 0;
		if (num != 0)
		{
			string text2 = text + "|" + why;
			if (!_labelLogged.TryGetValue(num, out var value) || value != text2)
			{
				if (_labelLogged.Count > 256)
				{
					_labelLogged.Clear();
				}
				_labelLogged[num] = text2;
				Log.Info("label: ped " + num + " reads '" + text + "' because " + why);
			}
		}
		return text;
	}

	private string ConsciousnessLabelWhy(Patient p, bool downed, out string why)
	{
		if (p == null)
		{
			why = "no Wounds record";
			if (!downed)
			{
				return "awake";
			}
			return "down, responsive";
		}
		int ped = p.Ped;
		if (p.LeftForDead || IsLeftForDead(ped))
		{
			why = "Wounds left-for-dead";
			return "unconscious (looks dead)";
		}
		if (DeadNeverKoRule0963.Enabled)
		{
			bool gameDead = false;
			bool woundsKoRecord = false;
			try
			{
				gameDead = ped != _player && N.IsDead(ped);
			}
			catch
			{
			}
			try
			{
				woundsKoRecord = InBluntKo(ped);
			}
			catch
			{
			}
			if (DeadNeverKoRule0963.LabelDead(on: true, gameDead, woundsKoRecord, leftForDead: false))
			{
				why = "the game says he is dead and Wounds has no knock-out record of its own (0.9.9.63: a dead man is never read as knocked out)";
				return "dead";
			}
		}
		if (Cfg.SkKoStateMachine && InBluntKo(ped))
		{
			why = "Wounds KO record (skeleton1: out until he comes to; a stale record is ended and logged)";
			return "unconscious (knocked out)";
		}
		if (ped != _player && StandingUpright(ped))
		{
			why = "on his feet (head above hips, not ragdoll / carried / hogtied) - upright always reads awake";
			return "awake";
		}
		if (Cfg.LabelFollowsBody)
		{
			string text = "";
			try
			{
				text = BodyState(ped) ?? "";
			}
			catch
			{
				text = "";
			}
			switch (text)
			{
			case "writhing":
				why = "Wounds body state 'writhing' (body master)";
				return "writhing (awake)";
			case "awake":
			case "downed":
				why = "Wounds body state '" + text + "' (body master) - a KO task / carriable / incapacitated flag alone is not unconscious";
				if (!downed && !(text == "downed"))
				{
					return "awake";
				}
				return "down, responsive";
			}
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int num = 0;
		try
		{
			flag = InBluntKo(ped);
		}
		catch
		{
		}
		try
		{
			flag2 = N.TaskRunning(ped, 17943510727269112360uL);
		}
		catch
		{
		}
		try
		{
			num = N.CarriableState(ped);
		}
		catch
		{
		}
		try
		{
			flag3 = N.IsGettingUp(ped);
		}
		catch
		{
		}
		string text2 = "Wounds blunt KO=" + (flag ? "yes" : "no") + ", game KO task=" + (flag2 ? "yes" : "no") + ", carriable=" + num + ", getting up=" + (flag3 ? "yes" : "no");
		if (Cfg.NoRecordAwake && !HasHitRecord(ped))
		{
			why = "no hit record (fix812b)";
			if (!downed)
			{
				return "awake";
			}
			return "down, responsive";
		}
		if ((flag || flag2 || num >= 3) && flag3)
		{
			why = text2;
			return "unconscious (coming to)";
		}
		if (flag || flag2 || (num >= 3 && !flag3))
		{
			why = text2;
			return "unconscious (knocked out)";
		}
		if (OrgOn && OrgIsOut(ped))
		{
			why = "Wounds organ / shock out";
			return "unconscious";
		}
		if (Cfg.Org != null && 100f - p.Blood >= Cfg.Org.UnconsciousLoss)
		{
			why = "blood " + p.Blood.ToString("0") + "% (lost >= " + Cfg.Org.UnconsciousLoss + ")";
			return "unconscious (blood loss)";
		}
		try
		{
			if (N.IsInWrithe(ped))
			{
				why = "game writhe task";
				return "writhing (awake)";
			}
			if (N.IsIncapacitated(ped))
			{
				why = "game incapacitated flag";
				return "unconscious";
			}
			if (N.IsRagdoll(ped) && !flag3)
			{
				why = "ragdoll, not getting up";
				return "unresponsive";
			}
		}
		catch
		{
		}
		why = (downed ? "down, no out-cold check true" : "no out-cold check true");
		if (!downed)
		{
			return "awake";
		}
		return "down, responsive";
	}

	internal bool StandingUpright(int ped)
	{
		try
		{
			if (ped == 0 || !N.Exists(ped) || N.IsDead(ped) || N.IsRagdoll(ped) || N.IsInWrithe(ped))
			{
				return false;
			}
			if (N.IsHogtied(ped))
			{
				return false;
			}
			if (Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped }))
			{
				return false;
			}
			Vector3 vector = N.BoneCoords(ped, 21030);
			Vector3 vector2 = N.Coords(ped);
			if (vector.X == 0f && vector.Y == 0f && vector.Z == 0f)
			{
				return false;
			}
			return vector.Z - vector2.Z > 0.35f;
		}
		catch
		{
			return false;
		}
	}

	internal bool UprightAwake(int ped, string check)
	{
		if (ped == 0 || ped == _player || !StandingUpright(ped))
		{
			return false;
		}
		if (_standLogged.Add(ped))
		{
			if (_standLogged.Count > 256)
			{
				_standLogged.Clear();
			}
			Log.Info("body: ped " + ped + " is on his feet - " + check + " says awake (KO task / carriable / Wounds KO flags ignored while upright)");
		}
		return true;
	}

	internal void MarkJustPutDown(int ped, int now)
	{
		if (ped != 0)
		{
			_justPutDownUntil[ped] = now + 8000;
		}
	}

	internal bool JustPutDown(int ped, int now)
	{
		if (ped == 0)
		{
			return false;
		}
		if (_justPutDownUntil.TryGetValue(ped, out var value) && now < value)
		{
			return true;
		}
		return false;
	}

	internal bool IsNonLethalWipe(Patient p, DamageKind kind)
	{
		if (p == null)
		{
			return false;
		}
		if (kind == DamageKind.Fall)
		{
			return true;
		}
		if (JustPutDown(p.Ped, Now))
		{
			return true;
		}
		return false;
	}

	internal bool HasLethalWound(Patient p)
	{
		if (p == null || p.Wounds == null)
		{
			return false;
		}
		return p.Wounds.Exists(delegate(Wound w)
		{
			WoundRule woundRule = R.R(w.Type);
			return woundRule.DeathSeconds > 0f || woundRule.DeathGameHours > 0f || woundRule.BleedPerSec >= Cfg.LethalBleedPerSec || w.Type == WoundType.Head || w.Type == WoundType.Spine;
		});
	}

	internal void NotePromptApproach(int ped, int now)
	{
		if (ped > 0 && _approachPromptPed != ped)
		{
			_approachPromptPed = ped;
			_approachPromptAt = now;
		}
	}

	internal void LogNativePromptShown(int ped, int now, string name)
	{
		int num = ((_approachPromptPed == ped && _approachPromptAt != 0) ? Math.Max(0, now - _approachPromptAt) : 0);
		Log.Info("BUG-025 prompt: '" + name + "' native show ped=" + ped + " delay=" + num + "ms");
	}

	internal void SkipNextMainDebounce()
	{
		_pMainSkipDebounceUntil = Now + 800;
	}

	internal bool ShouldSkipMainDebounce()
	{
		return Now < _pMainSkipDebounceUntil;
	}

	internal bool IsRealCareTarget(int ped)
	{
		if (ped <= 0 || ped == _player)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped))
			{
				return false;
			}
			bool dead = N.IsDead(ped);
			bool downOrOut = IsDowned(ped) || IsOutCold(ped);
			bool restrained = IsRestrainedForExam(ped);
			bool hasWoundsOrStabilized = false;
			if (Patients.TryGetValue(ped, out var value) && value != null)
			{
				hasWoundsOrStabilized = value.State == PatientState.Dead || value.Stabilized || value.Wounds.Count > 0;
			}
			return CareWinsShop.IsRealCare(dead, hasWoundsOrStabilized, downOrOut, restrained);
		}
		catch
		{
		}
		return false;
	}

	internal bool CareWinsOverShop()
	{
		_careWinsWhy = null;
		try
		{
			if (_menuOpen || _action != null)
			{
				_careWinsWhy = (_menuOpen ? "treat menu open" : "treating");
				return true;
			}
			if (_docCarryPed != 0)
			{
				_careWinsWhy = "carrying to doctor";
				return true;
			}
			if (_talkTgt > 0 && (TalkTreatableNow || IsOutCold(_talkTgt) || IsDowned(_talkTgt) || IsRestrainedForExam(_talkTgt)))
			{
				_careWinsWhy = "care target talk ped " + _talkTgt;
				return true;
			}
			if (CareWinsShop.PedHidesShop(_pKey, IsRealCareTarget(_pKey)))
			{
				_careWinsWhy = "care target key " + _pKey;
				return true;
			}
			int ped = FindPromptTarget(Now);
			if (CareWinsShop.PedHidesShop(ped, IsRealCareTarget(ped)))
			{
				_careWinsWhy = "care target " + ped;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void LoadDoctorDebt()
	{
		try
		{
			if (_doctorDebtPath == null)
			{
				string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".";
				_doctorDebtPath = Path.Combine(path, "WoundsDoctorDebt.txt");
			}
			if (File.Exists(_doctorDebtPath) && int.TryParse(File.ReadAllText(_doctorDebtPath).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0)
			{
				_doctorDebtCents = result;
			}
		}
		catch
		{
		}
	}

	private void SaveDoctorDebt()
	{
		try
		{
			if (_doctorDebtPath == null)
			{
				LoadDoctorDebt();
			}
			if (_doctorDebtCents <= 0)
			{
				if (_doctorDebtPath != null && File.Exists(_doctorDebtPath))
				{
					File.Delete(_doctorDebtPath);
				}
			}
			else
			{
				File.WriteAllText(_doctorDebtPath, _doctorDebtCents.ToString(CultureInfo.InvariantCulture));
			}
		}
		catch
		{
		}
	}

	internal void AddDoctorDebt(int cents, string why)
	{
		if (cents > 0)
		{
			_doctorDebtCents += cents;
			SaveDoctorDebt();
			Log.Info("BUG-025 doctor debt: +" + Dollars(cents) + " (" + why + ") tab now " + Dollars(_doctorDebtCents));
		}
	}

	internal void DoctorDebtTick()
	{
		if (_doctorDebtCents <= 0)
		{
			return;
		}
		int num = 0;
		try
		{
			num = Cash();
		}
		catch
		{
		}
		if (num <= 0)
		{
			return;
		}
		int num2 = Math.Min(num, _doctorDebtCents);
		try
		{
			Function.Call(5074369816927824506uL, num2);
			_doctorDebtCents -= num2;
			SaveDoctorDebt();
			Log.Info("BUG-025 doctor debt: collected " + Dollars(num2) + ", tab left " + Dollars(_doctorDebtCents));
		}
		catch
		{
		}
	}

	internal bool PayDoctorFee(int fee, out string how, out int charged, out int deferred)
	{
		how = "cash";
		charged = 0;
		deferred = 0;
		if (fee <= 0)
		{
			return true;
		}
		int num = fee;
		int num2 = 0;
		if (Cfg.DoctorChestFirst && Cfg.DoctorUseCampTreasury)
		{
			num2 = TryTakeCampTreasury(num);
			if (num2 > 0)
			{
				charged += num2;
				num -= num2;
				how = "chest";
			}
		}
		int num3 = 0;
		try
		{
			num3 = Math.Max(0, Cash());
		}
		catch
		{
		}
		if (num3 > 0 && num > 0)
		{
			int num4 = Math.Min(num3, num);
			try
			{
				Function.Call(5074369816927824506uL, num4);
				charged += num4;
				num -= num4;
				how = ((num2 > 0) ? "chest+cash" : "cash");
			}
			catch (Exception ex)
			{
				Log.Error("doctor: cash charge failed " + ex.Message);
			}
		}
		if (num > 0 && Cfg.DoctorUseCampTreasury && !Cfg.DoctorChestFirst)
		{
			int num5 = TryTakeCampTreasury(num);
			if (num5 > 0)
			{
				charged += num5;
				num -= num5;
				how = ((charged > num5) ? "cash+chest" : "chest");
			}
		}
		if (num > 0 && Cfg.DoctorDeferFee)
		{
			deferred = num;
			AddDoctorDebt(num, "doctor fee short");
			how = ((charged > 0) ? (how + "+tab") : "tab");
			num = 0;
		}
		if (num > 0)
		{
			return Cfg.DoctorDeferFee;
		}
		return true;
	}

	private int TryTakeCampTreasury(int cents)
	{
		if (cents <= 0)
		{
			return 0;
		}
		try
		{
			object data = AppDomain.CurrentDomain.GetData("OutfitMod.v1.TakeCampCash");
			if (data is Func<int, int> func)
			{
				int num = func(cents);
				if (num > 0)
				{
					Log.Info("BUG-025 doctor: took " + Dollars(num) + " from Outfit camp treasury");
				}
				return Math.Max(0, num);
			}
			if (data is Func<int, bool> func2)
			{
				if (func2(cents))
				{
					Log.Info("BUG-025 doctor: took " + Dollars(cents) + " from Outfit camp treasury");
					return cents;
				}
				return 0;
			}
			if (!_treasuryBusLogged)
			{
				_treasuryBusLogged = true;
				string text = ((AppDomain.CurrentDomain.GetData("OutfitMod.v1.CampCashCents") != null) ? " CampCashCents is visible but read-only." : " OutfitMod.v1.TakeCampCash is not published.");
				Log.Info("BUG-025 doctor: " + text + " Fee goes on your tab (WoundsDoctorDebt.txt) until Outfit publishes Func<int,int> TakeCampCash(cents)->amountTaken.");
			}
		}
		catch (Exception ex)
		{
			Log.Info("BUG-025 doctor: treasury bus failed (" + ex.Message + ") - fee goes on your tab");
		}
		return 0;
	}

	internal bool IsPhantomPinWipe(int ped, float dmg, DamageKind kind)
	{
		if (ped == 0 || ped == _player)
		{
			return false;
		}
		float num = ((Cfg.Org != null) ? ((float)Cfg.Org.PinHealth) : 2000f);
		float num2 = ((Cfg.PinWipeMinDmg > 0f) ? Cfg.PinWipeMinDmg : 400f);
		if (dmg < num2 && dmg < num * 0.5f)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped))
			{
				return false;
			}
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped))
			{
				return true;
			}
			if (PedIsCarried(ped) || IsHostage(ped))
			{
				return true;
			}
			if ((InBluntKo(ped) || IsLeftForDead(ped) || IsOutCold(ped)) && (!Cfg.PinWipeNeedsDown || LyingOrLimp(ped)))
			{
				return true;
			}
			if (Patients.TryGetValue(ped, out var value) && value != null && value.LeftForDead)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal void RePinTracked(int ped, string why)
	{
		Log.Info("BUG-025 pin-wipe dropped: ped " + ped + " " + why);
	}

	internal bool DoctorDropOffered(int ped, out int fee, out string label)
	{
		fee = 0;
		label = null;
		if (ped <= 0)
		{
			return false;
		}
		try
		{
			if (_docCases.ContainsKey(ped))
			{
				return false;
			}
			if (!Patients.TryGetValue(ped, out var value) || value == null || value.State == PatientState.Dead)
			{
				return false;
			}
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				return false;
			}
			if (NearestDoctor(N.Coords(ped), out var dist) == null || dist > Cfg.DoctorDropRadius)
			{
				return false;
			}
			int num = ((value.Wounds != null) ? value.Wounds.Count : 0);
			float num2 = Math.Max(0f, 100f - value.Blood);
			fee = Cfg.DoctorFeeBaseCents + num * Cfg.DoctorFeePerWoundCents + (int)(num2 * Cfg.DoctorFeePerBloodPctCents);
			label = "Leave him with the doctor";
			if (fee > 0)
			{
				label = label + " (" + Dollars(fee) + ")";
			}
			int num3 = 0;
			try
			{
				num3 = Cash();
			}
			catch
			{
			}
			if (num3 < fee && Cfg.DoctorDeferFee)
			{
				label += " - on your tab";
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal bool TryTakeToDoctorFromPrompt(int ped)
	{
		if (!DoctorDropOffered(ped, out var _, out var _))
		{
			return false;
		}
		try
		{
			TryDoctorDrop(ped);
		}
		catch (Exception ex)
		{
			Log.Error("doctor prompt drop: " + ex.Message);
			return false;
		}
		if (_docCases.ContainsKey(ped))
		{
			Log.Info("BUG-025 doctor: native 'Leave him with the doctor' took ped " + ped);
			return true;
		}
		return false;
	}

	internal bool IsUnconscious(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				return false;
			}
			if (UprightAwake(ped, "IsUnconscious"))
			{
				return false;
			}
			if (InBluntKo(ped) || IsLeftForDead(ped) || (OrgOn && OrgIsOut(ped)))
			{
				return true;
			}
			if (Cfg.NoRecordAwake && !HasHitRecord(ped))
			{
				return false;
			}
			if (N.TaskRunning(ped, 17943510727269112360uL))
			{
				return true;
			}
			if (N.IsInWrithe(ped) || N.IsHogtied(ped))
			{
				return false;
			}
			bool flag = false;
			try
			{
				flag = N.IsGettingUp(ped);
			}
			catch
			{
			}
			int num = 0;
			try
			{
				num = N.CarriableState(ped);
			}
			catch
			{
			}
			if (num >= 3 && !flag)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static void MutePedTalk(int ped, bool mute)
	{
		try
		{
			Function.Call(11807092343317153333uL, N.PlayerId(), ped, 3, 1, mute ? 1 : 0);
		}
		catch
		{
		}
		try
		{
			Function.Call(11807092343317153333uL, N.PlayerId(), ped, 4, 1, mute ? 1 : 0);
		}
		catch
		{
		}
	}

	private void OutMuteTick(int now, int target)
	{
		if (!Cfg.MuteTalkOnOut || (now - _outMuteAt < 100 && now >= _outMuteAt))
		{
			return;
		}
		_outMuteAt = now;
		int num = 0;
		try
		{
			num = InteractionTargetPed();
		}
		catch
		{
		}
		int[] array = new int[2] { target, num };
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = array[i];
			if (num2 != 0 && num2 != _player && !_outMuted.Contains(num2) && IsUnconscious(num2))
			{
				MutePedTalk(num2, mute: true);
				_outMuted.Add(num2);
				Log.Info("out cold: vanilla greet / antagonize muted on ped " + num2 + " (H and F free)");
			}
		}
		if (_outMuted.Count == 0)
		{
			return;
		}
		_outTmp.Clear();
		_outTmp.AddRange(_outMuted);
		foreach (int item in _outTmp)
		{
			bool flag = false;
			try
			{
				flag = N.Exists(item) && IsUnconscious(item);
			}
			catch
			{
			}
			if (flag)
			{
				continue;
			}
			try
			{
				if (N.Exists(item) && !N.IsDead(item))
				{
					MutePedTalk(item, mute: false);
				}
			}
			catch
			{
			}
			_outMuted.Remove(item);
			Log.Info("vanilla greet / antagonize restored on ped " + item + " (awake / gone)");
		}
	}

	internal bool LyingOrLimp(int ped)
	{
		try
		{
			if (UprightAwake(ped, "LyingOrLimp"))
			{
				return false;
			}
			if (N.IsRagdoll(ped))
			{
				return true;
			}
			if (N.CarriableState(ped) >= 3)
			{
				return true;
			}
			if (N.TaskRunning(ped, 17943510727269112360uL))
			{
				return true;
			}
			if (N.IsInWrithe(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private bool KoEarlyWakeNow(int ped, BluntKo v, int now)
	{
		if (!Cfg.KoEarlyWake || Cfg.KoKeepDown || v.KoFallbackAt == 0)
		{
			return false;
		}
		if (now - v.KoFallbackAt < Cfg.KoEarlyWakeGraceMs)
		{
			return false;
		}
		try
		{
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped) || IsHostage(ped) || PedIsCarried(ped))
			{
				return false;
			}
			if (LyingOrLimp(ped))
			{
				return false;
			}
			if (N.IsGettingUp(ped))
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

	private void KoGroggy(int ped, int now)
	{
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
	}

	private bool KoKeepDownNow(int ped, BluntKo v, int now)
	{
		if (!Cfg.KoKeepDown)
		{
			return false;
		}
		if (now - v.KeepDownAt < Cfg.KoKeepDownMs)
		{
			return false;
		}
		try
		{
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped) || IsHostage(ped) || PedIsCarried(ped))
			{
				return false;
			}
			int num = N.CarriableState(ped);
			if (num >= 3 || N.IsCarryPickupOrPutdownState(num))
			{
				return false;
			}
			if (N.TaskRunning(ped, 17943510727269112360uL))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		v.KeepDownAt = now;
		return true;
	}

	internal string BodyState(int ped)
	{
		if (ped == 0)
		{
			return "";
		}
		try
		{
			if (!N.Exists(ped))
			{
				return "";
			}
			Patients.TryGetValue(ped, out var value);
			if (value != null && value.State == PatientState.Dead)
			{
				return "dead";
			}
			// Stability 14 Dec, owner rewrite part 3 (Wounds owns alive/dead): a death verdict is "dead" for every mod at once,
			// even in the moments before the game itself kills him. A revive clears the verdict. [Owner] VerdictIsDead
			if (Cfg.VerdictIsDead099125 && ped != _player && _deadFinal.ContainsKey(ped) && !VanillaFistKoNotDead(ped, value))
			{
				return "dead";
			}
			bool flag = ped == _player;
			if (!flag && _lfd.ContainsKey(ped))
			{
				return "lfd";
			}
			if (N.IsDead(ped))
			{
				return "dead";
			}
			if (flag)
			{
				if (FaintHanded099107())
				{
					return "bledout";
				}
				if (Now < _playerBluntKoUntil)
				{
					return "unconscious";
				}
				if (N.IsInWrithe(ped))
				{
					return "writhing";
				}
				return "awake";
			}
			if (Cfg.SkKoStateMachine && InBluntKo(ped))
			{
				return "unconscious";
			}
			if (UprightAwake(ped, "BodyState"))
			{
				return "awake";
			}
			if (Cfg.NoRecordAwake && !HasHitRecord(ped))
			{
				if (N.IsInWrithe(ped))
				{
					return "writhing";
				}
				if (LyingOrLimp(ped))
				{
					NoRecordLog(ped, "BodyState");
				}
				return "awake";
			}
			if (InBluntKo(ped) || (OrgOn && OrgIsOut(ped)))
			{
				return "unconscious";
			}
			if (value != null && Cfg.Org != null && 100f - value.Blood >= Cfg.Org.UnconsciousLoss)
			{
				return "unconscious";
			}
			if (N.IsInWrithe(ped))
			{
				return "writhing";
			}
			if (IsDowned(ped))
			{
				return "downed";
			}
			return "awake";
		}
		catch
		{
			return "";
		}
	}

	internal void PublishBodyState(bool on)
	{
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.BodyState", on ? new Func<int, string>(BodyState) : null);
		}
		catch
		{
		}
	}

	internal bool HasHitRecord(int ped, out string why)
	{
		why = null;
		if (ped == 0)
		{
			why = "no ped";
			return false;
		}
		if (ped == _player)
		{
			why = "player";
			return true;
		}
		try
		{
			if (InBluntKo(ped))
			{
				why = "Wounds blunt KO";
				return true;
			}
			if (IsLeftForDead(ped))
			{
				why = "left for dead";
				return true;
			}
			if (_deadFinal.ContainsKey(ped))
			{
				why = "death verdict";
				return true;
			}
			if (Patients.TryGetValue(ped, out var value) && value != null)
			{
				if (value.Wounds != null && value.Wounds.Count > 0)
				{
					why = value.Wounds.Count + " wound(s)";
					return true;
				}
				if (value.LeftForDead || value.State == PatientState.Dead)
				{
					why = "patient state";
					return true;
				}
				if (Cfg.Org != null && 100f - value.Blood >= Cfg.Org.UnconsciousLoss)
				{
					why = "blood loss";
					return true;
				}
			}
		}
		catch
		{
		}
		why = "no Wounds hit record";
		return false;
	}

	internal bool HasHitRecord(int ped)
	{
		string why;
		return HasHitRecord(ped, out why);
	}

	private void NoRecordLog(int ped, string what)
	{
		if (_noRecLogged.Count > 256)
		{
			_noRecLogged.Clear();
		}
		if (_noRecLogged.Add(ped))
		{
			Log.Info("body: ped " + ped + " limp/ragdoll but no Wounds hit record - awake (" + what + "), vanilla gets him up");
		}
	}

	internal void DeadVerdictInit()
	{
		Patient.OnDeadVerdict = delegate(int ped)
		{
			if (ped != 0 && ped != _player)
			{
				_deadFinal[ped] = Now;
			}
		};
		Patient.OnRevived = delegate(int ped)
		{
			_deadFinal.Remove(ped);
		};
	}

	private void DeadVerdictOnTrack(Patient p)
	{
		if (!Cfg.DeadVerdictFinal || p == null || p.IsPlayer)
		{
			return;
		}
		if (VanillaFistKoNotDead(p.Ped, p))
		{
			UnstampVanillaKoIfNeeded(p);
			Log.Info("dead verdict: ped " + p.Ped + " has TASK_KNOCKED_OUT and no fatal wound - not locked as dead (vanilla fist KO)");
			return;
		}
		bool flag = _deadFinal.ContainsKey(p.Ped);
		try
		{
			if (!flag && N.Exists(p.Ped) && N.IsDead(p.Ped))
			{
				flag = true;
			}
		}
		catch
		{
		}
		if (flag)
		{
			p.MarkDead("dead (verdict final)", byUs: false);
			Log.Info("dead verdict final: ped " + p.Ped + " re-tracked as a corpse, not a living man");
			CorpseVanilla(p.Ped, release: false);
		}
	}

	private void DeadFinalSweep()
	{
		if (_deadFinal.Count < 64)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in _deadFinal)
		{
			bool flag = false;
			try
			{
				flag = N.Exists(item.Key);
			}
			catch
			{
			}
			if (!flag)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			_deadFinal.Remove(item2);
		}
	}

	private void CorpseVanilla(int ped, bool release = true)
	{
		if (ped == 0 || ped == _player)
		{
			return;
		}
		try
		{
			if (N.Exists(ped))
			{
				SetCarry(ped, 2, on: true);
				SetCarry(ped, 3, on: true);
				SetCarry(ped, 7, on: true);
				SetCarry(ped, 17, on: true);
				if (release && N.IsMissionEntity(ped) && _held.ContainsKey(ped) && (!Patients.TryGetValue(ped, out var value) || !value.PinnedByUs))
				{
					N.NoLongerNeeded(ped);
					_held.Remove(ped);
					Log.Info("corpse " + ped + " given back to the game (vanilla pick up / loot)");
				}
			}
		}
		catch
		{
		}
	}

	private static void SetCarry(int ped, int flag, bool on)
	{
		if (N.DeadNpc(ped))
		{
			return;
		}
		try
		{
			Function.Call(1801212324238266717uL, ped, flag, on);
		}
		catch
		{
		}
	}

	private bool CprPinOk(Patient p)
	{
		if (p == null)
		{
			return false;
		}
		try
		{
			return p.Revivable(RulesFor(p));
		}
		catch
		{
			return false;
		}
	}

	private void KoCarryTick(int now)
	{
		if (!Cfg.KoCarryFlags || (now - _koCarryAt < 500 && now >= _koCarryAt))
		{
			return;
		}
		_koCarryAt = now;
		foreach (Patient value in Patients.Values)
		{
			if (!value.IsPlayer && value.Ped != 0 && !_koCarry.Contains(value.Ped))
			{
				string text = BodyState(value.Ped);
				if (!(text != "unconscious") || !(text != "lfd"))
				{
					SetCarry(value.Ped, 0, on: true);
					SetCarry(value.Ped, 2, on: true);
					SetCarry(value.Ped, 3, on: true);
					_koCarry.Add(value.Ped);
					Log.Info("out cold: ped " + value.Ped + " (" + text + ") hogtieable + carriable");
				}
			}
		}
		if (_koCarry.Count == 0)
		{
			return;
		}
		_koCarryTmp.Clear();
		_koCarryTmp.AddRange(_koCarry);
		foreach (int item in _koCarryTmp)
		{
			string text2 = "";
			try
			{
				text2 = (N.Exists(item) ? BodyState(item) : "");
			}
			catch
			{
			}
			if (!(text2 == "unconscious") && !(text2 == "lfd"))
			{
				_koCarry.Remove(item);
			}
		}
		DeadFinalSweep();
	}

	private void PlayerHeadBlowDecay()
	{
		int now = Now;
		if (_playerHeadBlowAt != 0 && now - _playerHeadBlowAt > 60000 && _headBlows.TryGetValue(_player, out var value) && value > 0)
		{
			_headBlows[_player] = 0;
			Log.Info("blunt: PLAYER head-blow count " + value + " -> 0 (no head hit for " + (now - _playerHeadBlowAt) / 1000 + " s)");
		}
		_playerHeadBlowAt = now;
	}

	private void EndPlayerKo(string why)
	{
		int value = 0;
		if (_player != 0)
		{
			_headBlows.TryGetValue(_player, out value);
		}
		bool num = _playerKoActive || Now < _playerBluntKoUntil;
		_playerBluntKoUntil = 0;
		_playerKoActive = false;
		if (_player != 0)
		{
			_headBlows[_player] = 0;
		}
		if (num || value > 0)
		{
			Log.Info("blunt: PLAYER knockout cleared (" + why + "), head-blow count " + value + " -> 0");
		}
	}

	private void PlayerKoTick(int now)
	{
		if (_playerKoActive && now >= _playerBluntKoUntil)
		{
			EndPlayerKo("knockout timer over");
		}
	}

	internal void ApiWake(int ped)
	{
		if (ped == _player || (_player != 0 && ped == 0))
		{
			EndPlayerKo("woke / got up (bus wake)");
			if (_faintOn0994 && Cfg.FaintHandToDowned099107)
			{
				FaintEnd0994(Now, "bus wake (Downed decided)", wake: true);
			}
		}
	}

	private void CprPinTick()
	{
		if (!Cfg.CprPinOnlyWhileCpr)
		{
			return;
		}
		Patient patient = ((_action != null && _action.Current != null && _action.Current.Kind == TreatKind.Cpr) ? _action.P : null);
		int num = ((patient != null && !patient.IsPlayer && patient.State == PatientState.Dead) ? patient.Ped : 0);
		if (_cprPinPed != 0 && _cprPinPed != num)
		{
			int cprPinPed = _cprPinPed;
			_cprPinPed = 0;
			try
			{
				if (Patients.TryGetValue(cprPinPed, out var value) && value.PinnedByUs)
				{
					value.PinnedByUs = false;
					if (N.Exists(cprPinPed))
					{
						N.NoLongerNeeded(cprPinPed);
					}
					_held.Remove(cprPinPed);
					bool flag = false;
					try
					{
						flag = N.Exists(cprPinPed) && N.IsDead(cprPinPed);
					}
					catch
					{
					}
					if (flag)
					{
						CorpseVanilla(cprPinPed, release: false);
					}
					Log.Info("cpr pin: ped " + cprPinPed + " released - revive not running (" + (flag ? "still dead, body back to the game" : "alive") + ") | " + HoldInfo(cprPinPed));
				}
			}
			catch
			{
			}
		}
		if (num == 0 || _cprPinPed != 0)
		{
			return;
		}
		try
		{
			if (N.Exists(num) && !N.IsMissionEntity(num))
			{
				N.SetMission(num);
				patient.PinnedByUs = true;
				_cprPinPed = num;
				Log.Info("cpr pin: ped " + num + " kept while you revive him | " + HoldInfo(num));
			}
			else if (N.Exists(num) && _ownedLogged.Add(num))
			{
				Log.Info("cpr pin: ped " + num + " already a mission entity, not ours - owned by another script | " + HoldInfo(num));
			}
		}
		catch
		{
		}
	}

	internal string HoldInfo(int ped)
	{
		string text = "";
		try
		{
			text = text + "carriable=" + N.CarriableState(ped);
		}
		catch
		{
			text += "carriable=?";
		}
		try
		{
			text = text + " carryflags 2/3/7=" + (CarryFlag(ped, 2) ? 1 : 0) + "/" + (CarryFlag(ped, 3) ? 1 : 0) + "/" + (CarryFlag(ped, 7) ? 1 : 0);
		}
		catch
		{
		}
		try
		{
			text = text + " mission=" + (N.IsMissionEntity(ped) ? "yes" : "no");
		}
		catch
		{
		}
		try
		{
			text = text + " dead=" + (N.IsDead(ped) ? "yes" : "no");
		}
		catch
		{
		}
		try
		{
			text = text + " KatHold=" + KatHold.Dump(ped);
		}
		catch
		{
		}
		return text;
	}

	private static bool CarryFlag(int ped, int flag)
	{
		try
		{
			return Function.Call<bool>(9259532107273133666uL, new InputArgument[2] { ped, flag });
		}
		catch
		{
			return false;
		}
	}

	private void HoldOwnedLog(int ped)
	{
		if (_ownedLogged.Count > 256)
		{
			_ownedLogged.Clear();
		}
		if (_ownedLogged.Add(ped))
		{
			Log.Info("hold: ped " + ped + " already a mission entity, not ours - owned by another script (Wounds leaves it) | " + HoldInfo(ped));
		}
	}

	private void CorpseNearTick(int now)
	{
		if (now - _corpseNearAt < 1000)
		{
			return;
		}
		_corpseNearAt = now;
		try
		{
			Vector3 b = N.Coords(_player);
			foreach (Patient value2 in Patients.Values)
			{
				if (value2.IsPlayer || value2.Ped == 0 || value2.State != PatientState.Dead || !N.Exists(value2.Ped) || Dist(N.Coords(value2.Ped), b) > 6f)
				{
					continue;
				}
				string text = HoldInfo(value2.Ped) + " pinnedByWounds=" + (value2.PinnedByUs ? "yes" : "no");
				if (!_corpseNearLogged.TryGetValue(value2.Ped, out var value) || !(value == text))
				{
					if (_corpseNearLogged.Count > 128)
					{
						_corpseNearLogged.Clear();
					}
					_corpseNearLogged[value2.Ped] = text;
					Log.Info("corpse near you: ped " + value2.Ped + " | " + text);
				}
			}
		}
		catch
		{
		}
	}

	internal void NoteDropSpot(int ped, string why)
	{
		try
		{
			Vector3 key = N.Coords(ped);
			_dropSpots.Add(new KeyValuePair<Vector3, int>(key, Now));
			if (_dropSpots.Count > 32)
			{
				_dropSpots.RemoveAt(0);
			}
			Log.Info("gun drop: " + ((ped == _player) ? "PLAYER" : ("ped " + ped)) + " dropped a weapon (" + why + ") at " + key.X.ToString("0.0") + "," + key.Y.ToString("0.0"));
		}
		catch
		{
		}
	}

	private void PickupWatchTick(int now)
	{
		if (!Cfg.PickupWatch)
		{
			return;
		}
		try
		{
			uint num = 0u;
			try
			{
				num = N.HeldWeapon(_player);
			}
			catch
			{
			}
			if (_plWeaponLast != 0 && _plWeaponLast != Unarmed && num == Unarmed && N.IsRagdoll(_player))
			{
				NoteDropSpot(_player, "knocked down");
			}
			_plWeaponLast = num;
			for (int num2 = _dropSpots.Count - 1; num2 >= 0; num2--)
			{
				if (now - _dropSpots[num2].Value > 300000 || now < _dropSpots[num2].Value)
				{
					_dropSpots.RemoveAt(num2);
				}
			}
			Vector3 b = N.Coords(_player);
			string text = null;
			foreach (KeyValuePair<Vector3, int> dropSpot in _dropSpots)
			{
				if (Dist(dropSpot.Key, b) <= 3f)
				{
					text = "dropped gun spot " + Dist(dropSpot.Key, b).ToString("0.0") + " m";
					break;
				}
			}
			if (text == null)
			{
				foreach (Patient value in Patients.Values)
				{
					if (!value.IsPlayer && value.State == PatientState.Dead && N.Exists(value.Ped) && Dist(N.Coords(value.Ped), b) <= 3f)
					{
						text = "corpse ped " + value.Ped + " " + Dist(N.Coords(value.Ped), b).ToString("0.0") + " m";
						break;
					}
				}
			}
			bool flag = false;
			try
			{
				flag = Function.Call<bool>(10497601588777486455uL, new InputArgument[2]
				{
					0,
					CtrlWatch.Pickup
				});
			}
			catch
			{
			}
			if (flag)
			{
				bool flag2 = true;
				bool flag3 = true;
				try
				{
					flag2 = Function.Call<bool>(2083596516048037337uL, new InputArgument[2]
					{
						0,
						CtrlWatch.Pickup
					});
				}
				catch
				{
				}
				try
				{
					flag3 = Function.Call<bool>(2083596516048037337uL, new InputArgument[2]
					{
						0,
						CtrlWatch.Wheel
					});
				}
				catch
				{
				}
				Log.Info("pickup watch: Tab pressed - pickup " + (flag2 ? "ENABLED" : "DISABLED") + ", wheel " + (flag3 ? "enabled" : "disabled") + " | recent disables: " + RecentDisables(500) + " | you: " + PlayerStateLine() + " | near: " + (text ?? "nothing tracked within 3 m"));
			}
			if (text != null && now - _pickupNearLogAt > 2000)
			{
				string text2 = RecentDisables(300);
				if (text2 != "none")
				{
					_pickupNearLogAt = now;
					Log.Info("pickup watch: within 3 m of " + text + " these controls are disabled by our mods: " + text2);
				}
			}
		}
		catch
		{
		}
	}

	private static string RecentDisables(int ms)
	{
		Dictionary<uint, object[]> dictionary = CtrlWatch.D();
		if (dictionary == null)
		{
			return "none";
		}
		List<string> list = new List<string>();
		int tickCount = Environment.TickCount;
		lock (dictionary)
		{
			foreach (KeyValuePair<uint, object[]> item in dictionary)
			{
				int num = (int)item.Value[0];
				if (tickCount - num <= ms)
				{
					list.Add(CtrlName(item.Key) + " by " + item.Value[1]);
				}
			}
		}
		if (list.Count != 0)
		{
			return string.Join(", ", list.ToArray());
		}
		return "none";
	}

	private static string CtrlName(uint c)
	{
		string[] ctrlNames = CtrlNames;
		foreach (string text in ctrlNames)
		{
			if (CtrlWatch.J(text) == c)
			{
				return text.Substring(6);
			}
		}
		return "0x" + c.ToString("X8");
	}

	private string PlayerStateLine()
	{
		string text = "";
		try
		{
			text = text + "ragdoll=" + (N.IsRagdoll(_player) ? 1 : 0);
		}
		catch
		{
		}
		try
		{
			text = text + " body=" + BodyState(_player);
		}
		catch
		{
		}
		text = text + " treatMenu=" + (_menuOpen ? "open" : "closed");
		try
		{
			text = text + " weapon=0x" + N.HeldWeapon(_player).ToString("X8");
		}
		catch
		{
		}
		return text;
	}

	private void FixD821Frame()
	{
		int now = Now;
		try
		{
			PlayerKoTick(now);
		}
		catch (Exception ex)
		{
			Log.Dbg("ko tick: " + ex.Message);
		}
		try
		{
			CprPinTick();
		}
		catch (Exception ex2)
		{
			Log.Dbg("cpr pin: " + ex2.Message);
		}
		try
		{
			CorpseNearTick(now);
		}
		catch
		{
		}
		try
		{
			PickupWatchTick(now);
		}
		catch
		{
		}
		try
		{
			GunDiagTick(now);
		}
		catch
		{
		}
		try
		{
			GunClearTick(now);
		}
		catch
		{
		}
		try
		{
			DisarmDropTick(now);
		}
		catch
		{
		}
		try
		{
			SmallEntryTick(now);
		}
		catch
		{
		}
		try
		{
			ExitHoleTick(now);
		}
		catch
		{
		}
		try
		{
			ChestEntryTick(now);
		}
		catch
		{
		}
		try
		{
			TorsoRepaintTick09979(now);
		}
		catch
		{
		}
		try
		{
			OrphanSweepTick09979(now);
		}
		catch
		{
		}
		try
		{
			HealCancelVerifyTick(now);
		}
		catch
		{
		}
		try
		{
			FallTick(now);
		}
		catch (Exception ex3)
		{
			Log.Dbg("fall tick: " + ex3.Message);
		}
		try
		{
			DragTick(now);
		}
		catch (Exception ex4)
		{
			Log.Dbg("drag tick: " + ex4.Message);
		}
	}

	private void KeepCorpse(Patient p)
	{
		if (p == null || p.IsPlayer)
		{
			return;
		}
		Vector3 vector = default(Vector3);
		try
		{
			if (N.Exists(p.Ped))
			{
				vector = N.Coords(p.Ped);
			}
		}
		catch
		{
		}
		if (_corpseRecs.TryGetValue(p.Ped, out var value) && vector == default(Vector3))
		{
			vector = value.Pos;
		}
		_corpseRecs[p.Ped] = new CorpseRec
		{
			P = p,
			Pos = vector,
			KeptAt = Now
		};
		_corpses[p.Ped] = p;
		if (_corpseRecs.Count > Cfg.CorpseRecordMax)
		{
			KeyValuePair<int, CorpseRec> keyValuePair = _corpseRecs.FirstOrDefault((KeyValuePair<int, CorpseRec> kv) => !N.Exists(kv.Key));
			int key = ((keyValuePair.Value != null) ? keyValuePair.Key : _corpseRecs.OrderBy((KeyValuePair<int, CorpseRec> kv) => kv.Value.KeptAt).First().Key);
			_corpseRecs.Remove(key);
			_corpses.Remove(key);
			Log.Info("corpse record evicted: ped " + key + " (store full " + Cfg.CorpseRecordMax + ")");
		}
		Log.Dbg("corpse record kept: ped " + p.Ped + " (" + p.Wounds.Count + " wounds, " + _corpseRecs.Count + " kept)");
	}

	private Patient FindCorpse(int ped)
	{
		if (_corpseRecs.TryGetValue(ped, out var value) && value.P != null)
		{
			return value.P;
		}
		if (_corpses.TryGetValue(ped, out var value2) && value2 != null)
		{
			return value2;
		}
		if (Cfg.CorpseMatchRadius <= 0f)
		{
			return null;
		}
		Vector3 b;
		try
		{
			b = N.Coords(ped);
		}
		catch
		{
			return null;
		}
		CorpseRec corpseRec = null;
		float num = Cfg.CorpseMatchRadius;
		foreach (KeyValuePair<int, CorpseRec> corpseRec2 in _corpseRecs)
		{
			if (!(corpseRec2.Value.Pos == default(Vector3)) && (!N.Exists(corpseRec2.Key) || corpseRec2.Key == ped || !N.IsDead(corpseRec2.Key)))
			{
				float num2 = Dist(corpseRec2.Value.Pos, b);
				if (num2 < num)
				{
					num = num2;
					corpseRec = corpseRec2.Value;
				}
			}
		}
		if (corpseRec != null)
		{
			Log.Info("corpse record: ped " + ped + " matched by position to kept record of ped " + corpseRec.P.Ped + " (" + num.ToString("0.0") + " m)");
		}
		return corpseRec?.P;
	}

	private void ForgetCorpse(Patient p)
	{
		if (p != null)
		{
			_corpseRecs.Remove(p.Ped);
			_corpses.Remove(p.Ped);
		}
	}

	private void CorpseSweep(int now)
	{
		if (now < _corpseSweepAt)
		{
			return;
		}
		_corpseSweepAt = now + Math.Max(1000, Cfg.CorpseGoneConfirmMs);
		foreach (KeyValuePair<int, CorpseRec> item in _corpseRecs.ToList())
		{
			bool flag = false;
			try
			{
				flag = N.Exists(item.Key);
			}
			catch
			{
			}
			if (flag)
			{
				item.Value.GoneSeenAt = 0;
				try
				{
					item.Value.Pos = N.Coords(item.Key);
				}
				catch
				{
				}
				continue;
			}
			if (item.Value.GoneSeenAt == 0)
			{
				item.Value.GoneSeenAt = now;
				continue;
			}
			_corpseRecs.Remove(item.Key);
			_corpses.Remove(item.Key);
			Log.Info("corpse record dropped: ped " + item.Key + " body really gone (checked twice " + Cfg.CorpseGoneConfirmMs + " ms apart)");
		}
	}

	// 0.9.9.103 (Mike 12 Dec 00:50 "make the rest" - the Infirmary camp upgrade): when Outfit says your camp has an infirmary
	// (OutfitMod.v1.InfirmaryAt -> x,y,z of its table, null when not built), that table is a doctor's counter for the buy
	// menu: N there opens the same doctor menu (supplies + doctor drugs, same prices). It is NOT added to Shops, so where the
	// nearest doctor is (doctor drop, IsAtDoctor, doctor visits) is unchanged. Kill switch: [Shop] CampInfirmary=false.
	private Shop _campInf099103;

	private bool _campInfLogged099103;

	private IEnumerable<Shop> ShopsWithCamp099103()
	{
		foreach (Shop s in Shops)
		{
			yield return s;
		}
		Shop c = null;
		try
		{
			if (Cfg.ShopCampInfirmary && AppDomain.CurrentDomain.GetData("OutfitMod.v1.InfirmaryAt") is Func<float[]> f)
			{
				float[] p = f();
				if (p != null && p.Length >= 3)
				{
					if (_campInf099103 == null)
					{
						_campInf099103 = new Shop
						{
							Name = "your camp infirmary",
							Doctor = true
						};
					}
					_campInf099103.Pos = new Vector3(p[0], p[1], p[2]);
					c = _campInf099103;
					if (!_campInfLogged099103)
					{
						_campInfLogged099103 = true;
						Log.Info("[CAMPINF] Outfit reports a camp infirmary at " + p[0].ToString("0.0", CultureInfo.InvariantCulture) + "," + p[1].ToString("0.0", CultureInfo.InvariantCulture) + " - doctor's counter for the buy menu (0.9.9.103)");
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[CAMPINF] " + ex.Message);
		}
		if (c != null)
		{
			yield return c;
		}
	}

	internal Shop NearestDoctor(Vector3 at, out float dist)
	{
		dist = float.MaxValue;
		Shop result = null;
		try
		{
			foreach (Shop shop in Shops)
			{
				if (shop.Doctor)
				{
					float num = Dist(shop.Pos, at);
					if (num < dist)
					{
						dist = num;
						result = shop;
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	internal string DoctorOptionHint(int ped)
	{
		Vector3 at = default(Vector3);
		try
		{
			at = N.Coords((ped != 0 && N.Exists(ped)) ? ped : _player);
		}
		catch
		{
		}
		float dist;
		Shop shop = NearestDoctor(at, out dist);
		if (shop == null)
		{
			return "Carry him to a doctor, or leave him.";
		}
		return "Carry him to the " + shop.Name + " (" + ((dist >= 1000f) ? ((dist / 1000f).ToString("0.0") + " km") : (dist.ToString("0") + " m")) + ") and put him down there - or leave him.";
	}

	private string DocName(int ped)
	{
		try
		{
			if (_org.TryGetValue(ped, out var value) && !string.IsNullOrEmpty(value.Name))
			{
				return value.Name;
			}
		}
		catch
		{
		}
		return "him";
	}

	private void DoctorTick(int now)
	{
		if (!Cfg.DoctorDropEnabled || now < _docTickAt)
		{
			return;
		}
		_docTickAt = now + 250;
		if (_doctorDebtPath == null)
		{
			LoadDoctorDebt();
		}
		int num = 0;
		try
		{
			if (_player != 0 && Function.Call<bool>(12182780296507596207uL, new InputArgument[1] { _player }))
			{
				num = Function.Call<int>(15566354743653312918uL, new InputArgument[1] { _player });
			}
		}
		catch
		{
		}
		if (num != 0 && Patients.ContainsKey(num))
		{
			_docCarryPed = num;
		}
		else if (num == 0 && _docCarryPed != 0)
		{
			int docCarryPed = _docCarryPed;
			_docCarryPed = 0;
			MarkJustPutDown(docCarryPed, now);
			try
			{
				TryDoctorDrop(docCarryPed);
			}
			catch (Exception ex)
			{
				Log.Error("doctor drop: " + ex.Message);
			}
		}
		try
		{
			DoctorDebtTick();
		}
		catch
		{
		}
		foreach (KeyValuePair<int, DocCase> item in _docCases.ToList())
		{
			DocCase value = item.Value;
			int key = item.Key;
			if (!N.Exists(key))
			{
				_docCases.Remove(key);
				Log.Info("doctor: ped " + key + " gone before he was healed (despawned)");
			}
			else if (N.IsDead(key))
			{
				_docCases.Remove(key);
				Log.Info("doctor: ped " + key + " died at the " + value.Doc);
				Hint(DocName(key) + " died at the doctor's.");
			}
			else if (now >= value.DoneAt)
			{
				_docCases.Remove(key);
				DoctorHealDone(value, key);
			}
		}
	}

	private void TryDoctorDrop(int ped)
	{
		if (!N.Exists(ped) || N.IsDead(ped) || !Patients.TryGetValue(ped, out var value) || value.State == PatientState.Dead || _docCases.ContainsKey(ped))
		{
			return;
		}
		float dist;
		Shop shop = NearestDoctor(N.Coords(ped), out dist);
		if (shop == null || dist > Cfg.DoctorDropRadius)
		{
			return;
		}
		int num = value.Wounds?.Count ?? 0;
		float num2 = Math.Max(0f, 100f - value.Blood);
		int num3 = Cfg.DoctorFeeBaseCents + num * Cfg.DoctorFeePerWoundCents + (int)(num2 * Cfg.DoctorFeePerBloodPctCents);
		int val = Cash();
		string text = DocName(ped);
		if (!PayDoctorFee(num3, out var how, out var charged, out var deferred))
		{
			Hint("The doctor wants " + Dollars(num3) + " to take " + text + " in. You have " + Dollars(Math.Max(0, val)) + ".");
			Log.Info("BUG-025 doctor: " + shop.Name + " could not take ped " + ped + " yet - fee " + Dollars(num3) + " how=" + how + " (he stays alive, drop still open)");
			_docPromptPed = ped;
			return;
		}
		int num4 = (int)(Cfg.DoctorHealBaseSec + (float)num * Cfg.DoctorHealPerWoundSec + num2 * Cfg.DoctorHealPerBloodPctSec);
		_docCases[ped] = new DocCase
		{
			P = value,
			Doc = shop.Name,
			Fee = num3,
			DoneAt = Now + num4 * 1000
		};
		_docPromptPed = 0;
		try
		{
			if (!value.Stabilized)
			{
				OnStabilized(value, "doctor");
			}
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
		string text2 = Dollars(num3);
		if (deferred > 0)
		{
			text2 = Dollars(charged) + " now, " + Dollars(deferred) + " on your tab";
		}
		else if (how != "cash")
		{
			text2 = Dollars(charged) + " (" + how + ")";
		}
		Hint("You leave " + text + " with the " + shop.Name + " (" + text2 + "). He'll be patched up in about " + Math.Max(1, num4 / 60) + " min.");
		Log.Info("BUG-025 doctor: drop-off ped " + ped + " at " + shop.Name + " (" + dist.ToString("0") + " m) fee " + Dollars(num3) + " via " + how + " charged " + Dollars(charged) + " tab " + Dollars(deferred) + " heal " + num4 + "s (wounds " + num + ", blood lost " + num2.ToString("0") + "%)");
	}

	private void DoctorHealDone(DocCase c, int ped)
	{
		Patient p = c.P;
		string text = DocName(ped);
		try
		{
			Raise("saved", p, "doctor", _player);
		}
		catch
		{
		}
		try
		{
			p.Wounds.Clear();
			p.Blood = 100f;
		}
		catch
		{
		}
		try
		{
			Remove(p, "healed (doctor)");
		}
		catch
		{
		}
		try
		{
			N.ReviveInjured(ped);
			N.SetHealth(ped, Math.Max(100, N.MaxHealth(ped)), 0);
			N.BlockEvents(ped, on: false);
			N.ClearTasks(ped);
			N.Wander(ped);
		}
		catch
		{
		}
		Hint(text + " walks out of the " + c.Doc + ", patched up.");
		Log.Info("doctor: ped " + ped + " healed at " + c.Doc + " -> 'saved' sent (Outfit goodwill outcome)");
	}

	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int vk);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern int GetWindowThreadProcessId(IntPtr h, out int pid);

	private static bool GameFocused()
	{
		if (AppDomain.CurrentDomain.GetData("BugMark.v1.Typing") is bool bmT && bmT)
		{
			return false;
		}
		try
		{
			if (_myPid == 0)
			{
				_myPid = Process.GetCurrentProcess().Id;
			}
			GetWindowThreadProcessId(GetForegroundWindow(), out var pid);
			return pid == _myPid;
		}
		catch
		{
			return true;
		}
	}

	private void SelfTKeyTick(int now)
	{
		if (!Cfg.SelfTScheme)
		{
			return;
		}
		int key = (int)Cfg.SelfTreatKey.Key;
		if (key == 0)
		{
			return;
		}
		if (GameFocused() && ((uint)GetAsyncKeyState(key) & 0x8000u) != 0)
		{
			if (_tDownAt == 0)
			{
				_tDownAt = now;
				_tHoldFired = false;
			}
			else
			{
				if (_tHoldFired || now - _tDownAt < Cfg.TreatHoldMs)
				{
					return;
				}
				_tHoldFired = true;
				if (_menuOpen && _menuSelf && _menuItems.Count > 0)
				{
					TreatOption treatOption = _menuItems[_cursor];
					if (treatOption.Blocked != null)
					{
						Hint(treatOption.Blocked);
						Log.Info("self T: hold on blocked entry " + (_cursor + 1) + "/" + _menuItems.Count + " (" + treatOption.Blocked + ")");
					}
					else
					{
						Log.Info("self T: hold -> use " + (_cursor + 1) + "/" + _menuItems.Count);
						_selfHintLast = null;
						Select(_cursor);
						_listTimeoutAt = now + Cfg.ListTimeoutMs;
						_nextPromptScan = 0;
					}
				}
				else if (!_menuOpen && _action == null)
				{
					SelfTOpen("hold");
				}
			}
		}
		else
		{
			if (_tDownAt == 0)
			{
				return;
			}
			bool num = !_tHoldFired;
			_tDownAt = 0;
			_tHoldFired = false;
			if (!num)
			{
				return;
			}
			if (_action != null)
			{
				CancelAction("cancelled");
				Log.Info("self T: tap -> cancelled the treatment");
				return;
			}
			if (_menuOpen && _menuSelf)
			{
				StepCursor(1, now);
				_selfHintLast = null;
				Log.Dbg("self T: tap -> next " + (_cursor + 1) + "/" + _menuItems.Count);
				return;
			}
			if (_menuOpen)
			{
				CloseMenu();
				PHideAll();
			}
			SelfTOpen("tap");
		}
	}

	private void SelfTOpen(string how)
	{
		if (_player == 0 || N.IsDead(_player) || PlayerDownedByMod())
		{
			return;
		}
		if (N.IsOnMount(_player) || N.IsInVehicle(_player) || N.IsSwimming(_player))
		{
			Hint("Get down first.");
			return;
		}
		if (_pVisible.Count > 0)
		{
			_hideWhy = "self menu (T)";
			PHideAll();
		}
		OpenSelfList();
		_cursor = 0;
		_hudUntil = Now + 1000;
		_selfHintLast = null;
		_nextPromptScan = 0;
		Log.Info("self T: " + how + " -> your menu open (" + _menuItems.Count + " entries, Examine first)");
	}

	private void SelfMenuHint(string line, string blocked)
	{
		string text = ((_menuItems.Count > 1) ? ("  [" + (_cursor + 1) + "/" + _menuItems.Count + "]") : "");
		string text2 = "You: " + line + text + ((blocked != null) ? (" - " + blocked) : "") + "   (tap T: next, hold T: use)";
		int now = Now;
		if (!(text2 == _selfHintLast) || now - _selfHintAt >= 2500)
		{
			_selfHintLast = text2;
			_selfHintAt = now;
			Hint(text2);
		}
	}

	internal static bool PostureBlocks(int ped)
	{
		if (ped != 0 && PostureOwned.Count > 0)
		{
			return PostureOwned.Contains(ped);
		}
		return false;
	}

	private void PostureInit()
	{
		_postReady = false;
		try
		{
			if (!Cfg.PostEnabled)
			{
				_postWhy = "off in ini";
			}
			else
			{
				string[] array = PostureSets();
				string path = Path.Combine(_dir, string.IsNullOrWhiteSpace(Cfg.PostMarkerFile) ? "WoundsPosture.marker" : Cfg.PostMarkerFile);
				if (!File.Exists(path))
				{
					_postWhy = "marker " + Path.GetFileName(path) + " missing (installer did not patch physicstasks.ymt)";
					_postReady = !Cfg.PostRequireMarker;
				}
				else
				{
					string text = (File.ReadAllLines(path).FirstOrDefault((string l) => l.Trim().Length > 0) ?? "").Trim();
					if (text.Length == 0 || !File.Exists(text))
					{
						_postWhy = "patched ymt not found: '" + text + "'";
						_postReady = !Cfg.PostRequireMarker;
					}
					else
					{
						string txt = File.ReadAllText(text);
						int num = array.Count((string s) => txt.IndexOf("key=\"" + s + "\"", StringComparison.OrdinalIgnoreCase) >= 0);
						bool flag = txt.IndexOf("WOUNDS_POSTURE v1", StringComparison.Ordinal) >= 0;
						_postReady = flag && num == array.Length;
						_postWhy = "sets found " + num + "/" + array.Length + (flag ? "" : ", marker tag missing") + " in " + text;
					}
				}
			}
		}
		catch (Exception ex)
		{
			_postWhy = "check failed: " + ex.Message;
			_postReady = false;
		}
		Log.Info("posture: " + (_postReady ? "ON" : "OFF") + ", " + _postWhy + (_postReady ? "" : " -> limp fallback"));
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.IsPosturing", new Func<int, bool>(PostureBlocks));
		}
		catch
		{
		}
	}

	private string[] PostureSets()
	{
		return new string[5] { Cfg.PostSetFenceLeft, Cfg.PostSetFenceRight, Cfg.PostSetBearHug, Cfg.PostSetDecerebrate, Cfg.PostSetFlaccid }.Where((string s) => !string.IsNullOrWhiteSpace(s)).ToArray();
	}

	private void PostureShutdown()
	{
		try
		{
			foreach (int item in _post.Keys.ToList())
			{
				PostureEnd(item, "unload", flaccid: false);
			}
		}
		catch
		{
		}
		_post.Clear();
		PostureOwned.Clear();
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.IsPosturing", null);
		}
		catch
		{
		}
	}

	private static bool RagdollWithSet(int ped, int ms, int type, string set)
	{
		if (N.DeadNpc(ped))
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(12581363652839441482uL, new InputArgument[7] { ped, ms, ms, type, false, false, set });
		}
		catch
		{
			return false;
		}
	}

	private int ActivePostures()
	{
		int num = 0;
		foreach (PostureRun value in _post.Values)
		{
			if (!value.Flaccid)
			{
				num++;
			}
		}
		return num;
	}

	private bool PostureStart(int ped, string set, int ms, string kind, Patient p, string killCause, string why)
	{
		if (!_postReady || string.IsNullOrWhiteSpace(set) || ped == 0)
		{
			return false;
		}
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped))
			{
				return false;
			}
			if (Cfg.PostNpcOnly && ped == _player)
			{
				return false;
			}
			if (N.IsHogtied(ped) || N.IsBeingHogtied(ped))
			{
				return false;
			}
			if (N.Grappler(ped) != 0)
			{
				return false;
			}
			if (N.IsInVehicle(ped) || N.IsOnMount(ped))
			{
				return false;
			}
			if (Cfg.IgnoreMissionPeds && N.IsMissionEntity(ped) && !N.BelongsToThisScript(ped))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		if (_post.TryGetValue(ped, out var value) && !value.Flaccid)
		{
			return false;
		}
		if (ActivePostures() >= Cfg.PostMaxConcurrent)
		{
			if (Cfg.PostDebugLog)
			{
				Log.Info("posture: ped " + ped + " " + kind + " skipped - " + ActivePostures() + " already posturing (MaxConcurrent " + Cfg.PostMaxConcurrent + ")");
			}
			return false;
		}
		ms = Math.Max(300, ms);
		if (!RagdollWithSet(ped, ms, Cfg.PostRagdollType, set))
		{
			Log.Info("posture: ped " + ped + " SET_PED_TO_RAGDOLL(" + set + ") refused - limp fallback");
			return false;
		}
		try
		{
			if (Cfg.PostBlockFlags > 0)
			{
				Function.Call(2767847656522943876uL, ped, Cfg.PostBlockFlags);
			}
		}
		catch
		{
		}
		int now = Now;
		_post[ped] = new PostureRun
		{
			Ped = ped,
			Set = set,
			Kind = kind,
			StartAt = now,
			EndAt = now + ms,
			P = p,
			KillCause = killCause
		};
		PostureOwned.Add(ped);
		Log.Info("posture: ped " + ped + " " + kind + " set=" + set + " T=" + ((float)ms / 1000f).ToString("0.0", CultureInfo.InvariantCulture) + "s (" + why + ")");
		return true;
	}

	private void PostureEnd(int ped, string why, bool flaccid)
	{
		if (!_post.TryGetValue(ped, out var value))
		{
			PostureOwned.Remove(ped);
			return;
		}
		try
		{
			if (Cfg.PostBlockFlags > 0)
			{
				Function.Call(15595138813470444107uL, ped, Cfg.PostBlockFlags);
			}
		}
		catch
		{
		}
		PostureOwned.Remove(ped);
		if (flaccid && N.Exists(ped) && !N.IsDead(ped) && !string.IsNullOrWhiteSpace(Cfg.PostSetFlaccid))
		{
			RagdollWithSet(ped, Cfg.PostFlaccidMs, Cfg.PostRagdollType, Cfg.PostSetFlaccid);
			value.Flaccid = true;
			value.FlaccidUntil = Now + Cfg.PostFlaccidMs;
			if (Cfg.PostDebugLog)
			{
				Log.Info("posture: ped " + ped + " " + value.Kind + " ends (" + why + ") -> limp");
			}
		}
		else
		{
			_post.Remove(ped);
			if (Cfg.PostDebugLog)
			{
				Log.Info("posture: ped " + ped + " " + value.Kind + " cleared (" + why + ")");
			}
		}
	}

	private void PostureTick(int now)
	{
		if (_post.Count == 0)
		{
			return;
		}
		foreach (PostureRun item in _post.Values.ToList())
		{
			int ped = item.Ped;
			bool flag = false;
			bool flag2 = false;
			try
			{
				flag = N.Exists(ped);
				flag2 = flag && N.IsDead(ped);
			}
			catch
			{
			}
			if (!flag)
			{
				PostureEnd(ped, "gone", flaccid: false);
				_post.Remove(ped);
				continue;
			}
			if (item.Flaccid)
			{
				if (flag2 || now >= item.FlaccidUntil || now < item.StartAt)
				{
					_post.Remove(ped);
				}
				continue;
			}
			if (flag2)
			{
				PostureEnd(ped, "died", flaccid: false);
				continue;
			}
			if (!item.Checked && now - item.StartAt > 250)
			{
				item.Checked = true;
				bool flag3 = false;
				bool flag4 = false;
				try
				{
					flag3 = Function.Call<bool>(16408312723812296350uL, new InputArgument[1] { ped });
					flag4 = N.IsRagdoll(ped);
				}
				catch
				{
				}
				if (Cfg.PostDebugLog)
				{
					Log.Info("posture: ped " + ped + " " + item.Set + " check: ragdoll=" + flag4 + " nmTask=" + flag3);
				}
			}
			if (now >= item.EndAt || now < item.StartAt)
			{
				if (item.Kind == "decerebrate")
				{
					PostureEnd(ped, "decerebrate done", flaccid: true);
					try
					{
						if (item.P != null && item.P.State != PatientState.Dead)
						{
							Kill(item.P, item.KillCause ?? "brain destroyed (brainstem)");
						}
					}
					catch (Exception ex)
					{
						Log.Error("posture kill: " + ex.Message);
					}
				}
				else
				{
					PostureEnd(ped, "time", flaccid: true);
				}
				continue;
			}
			bool flag5 = true;
			try
			{
				flag5 = N.IsRagdoll(ped);
			}
			catch
			{
			}
			if (!flag5 && item.Restarts < 3 && item.EndAt - now > 400)
			{
				item.Restarts++;
				RagdollWithSet(ped, item.EndAt - now, Cfg.PostRagdollType, item.Set);
				if (Cfg.PostDebugLog)
				{
					Log.Info("posture: ped " + ped + " left the ragdoll mid-posture - set again (#" + item.Restarts + ")");
				}
			}
		}
	}

	private float SaneBluntForce(float dmg, DamageKind kind, bool gunBlow)
	{
		bool flag = dmg >= 1f && dmg <= Cfg.ForceDamageCap;
		if (gunBlow)
		{
			return Math.Max(flag ? dmg : 0f, Cfg.GunBlowForce);
		}
		if (kind == DamageKind.Melee)
		{
			if (!flag)
			{
				return Cfg.PunchForce;
			}
			return dmg;
		}
		if (!flag)
		{
			return 0f;
		}
		return dmg;
	}

	private float PedTolerance(int ped)
	{
		if (Cfg.PedToleranceSpread <= 0f)
		{
			return 1f;
		}
		float num = (float)((uint)(ped * -1640531535) % 2001u) / 1000f - 1f;
		return Math.Max(0.1f, 1f + Cfg.PedToleranceSpread * num);
	}

	private void HitDirection(int victim, Vec3 from, out float fwd, out float right)
	{
		fwd = 1f;
		right = 0f;
		try
		{
			if (!from.IsZero)
			{
				Vec3 vec = V(N.Coords(victim));
				float num = from.X - vec.X;
				float num2 = from.Y - vec.Y;
				float num3 = (float)Math.Sqrt(num * num + num2 * num2);
				if (!(num3 < 0.01f))
				{
					num /= num3;
					num2 /= num3;
					float num4 = Function.Call<float>(13992927676108592391uL, new InputArgument[1] { victim }) * (float)Math.PI / 180f;
					float num5 = 0f - (float)Math.Sin(num4);
					float num6 = (float)Math.Cos(num4);
					float num7 = (float)Math.Cos(num4);
					float num8 = (float)Math.Sin(num4);
					fwd = num * num5 + num2 * num6;
					right = num * num7 + num2 * num8;
				}
			}
		}
		catch
		{
		}
	}

	private Vec3 PosOf(int ped)
	{
		try
		{
			if (ped != 0 && N.Exists(ped))
			{
				return V(N.Coords(ped));
			}
		}
		catch
		{
		}
		return default(Vec3);
	}

	private bool TryFence(int victim, Vec3 attackerPos, float force, float koForce, DamageKind kind, Patient p, string src, bool makeKo)
	{
		if (!_postReady || victim == 0 || victim == _player || force <= 0f)
		{
			return false;
		}
		if (Cfg.PostTestEveryHeadshot)
		{
			return false;
		}
		HitDirection(victim, attackerPos, out var fwd, out var right);
		bool flag = kind == DamageKind.Fall;
		float num = (flag ? Cfg.LocTop : ((fwd < -0.5f) ? Cfg.LocBack : ((Math.Abs(right) > 0.5f) ? Cfg.LocSide : Cfg.LocFront)));
		float num2 = (flag ? 1f : (1f + Cfg.RotationalGain * Math.Abs(right)));
		bool flag2 = p?.Wounds.Any((Wound w) => w.Type == WoundType.Concussion && w.AgeSec > 0.5f) ?? false;
		float num3 = 1f + (flag2 ? Cfg.StackPerConcussion : 0f);
		float num4 = PedTolerance(victim);
		float num5 = force * num * num2 * num3 / (Math.Max(1f, koForce) * num4);
		string text = (flag ? "top" : ((!(Math.Abs(right) > Cfg.SideThreshold)) ? "front(R)" : ((right > 0f) ? "R" : "L")));
		string text2 = "posture: ped " + victim + " blunt " + src + " force=" + force.ToString("0.0", CultureInfo.InvariantCulture) + " ko=" + koForce.ToString("0", CultureInfo.InvariantCulture) + " loc=" + num.ToString("0.00", CultureInfo.InvariantCulture) + " dir=" + num2.ToString("0.00", CultureInfo.InvariantCulture) + " stack=" + num3.ToString("0.00", CultureInfo.InvariantCulture) + " tol=" + num4.ToString("0.00", CultureInfo.InvariantCulture) + " load=" + num5.ToString("0.00", CultureInfo.InvariantCulture) + " (need " + Cfg.FenceThresholdRatio.ToString("0.00", CultureInfo.InvariantCulture) + ") side=" + text;
		if (num5 < Cfg.FenceThresholdRatio)
		{
			if (Cfg.PostDebugLog)
			{
				Log.Info(text2 + " -> no posture (limp KO)");
			}
			return false;
		}
		if (makeKo)
		{
			HoldDown(victim, BluntKoMs(), src + " (hard head impact, load " + num5.ToString("0.0", CultureInfo.InvariantCulture) + ")");
			if (!InBluntKo(victim) || SkPoseBlocked(victim))
			{
				if (Cfg.PostDebugLog)
				{
					Log.Info(text2 + " -> no posture (Wounds KO not taken / hostage / hogtied / held)");
				}
				return false;
			}
		}
		else if (Cfg.FenceNeedsKnockout && !InBluntKo(victim) && !IsOrgOut(victim))
		{
			if (Cfg.PostDebugLog)
			{
				Log.Info(text2 + " -> no posture (he is not knocked out)");
			}
			return false;
		}
		string set = (flag ? Cfg.PostSetBearHug : ((text == "L") ? Cfg.PostSetFenceLeft : Cfg.PostSetFenceRight));
		string kind2 = (flag ? "bearhug" : ((text == "L") ? "fence_l" : "fence_r"));
		float val = Cfg.FenceBaseSec * (float)Math.Pow(num5 / Cfg.FenceThresholdRatio, Cfg.FenceDurExp);
		val = Math.Max(Cfg.FenceMinSec, Math.Min(Cfg.FenceMaxSec, val));
		int num6 = (int)(val * 1000f);
		if (!PostureStart(victim, set, num6, kind2, p, null, text2))
		{
			return false;
		}
		try
		{
			int num7 = Now + num6 + Cfg.PostFlaccidMs;
			if (_bluntKo.TryGetValue(victim, out var value) && value.Until < num7)
			{
				value.Until = num7;
			}
		}
		catch
		{
		}
		return true;
	}

	private bool IsOrgOut(int ped)
	{
		try
		{
			Org value;
			return OrgOn && _org.TryGetValue(ped, out value) && value != null && (value.Unconscious || value.Down);
		}
		catch
		{
			return false;
		}
	}

	private float KoForceFor(DamageKind kind, bool gunBlow)
	{
		if (gunBlow)
		{
			return Cfg.KoForceGunBlow;
		}
		return kind switch
		{
			DamageKind.Fall => Cfg.KoForceFall, 
			DamageKind.Animal => Cfg.KoForceHorse, 
			_ => Cfg.KoForceMelee, 
		};
	}

	private void PostureOnBlunt(int victim, int damager, float dmg, DamageKind kind, bool gunBlow, BodyPart part, WoundType t, Patient p)
	{
		try
		{
			bool flag = part == BodyPart.Head || part == BodyPart.Neck;
			float force = SaneBluntForce(dmg, kind, gunBlow);
			_lastBlunt[victim] = new LastBlunt
			{
				Force = force,
				Kind = (gunBlow ? "gunblow" : kind.ToString().ToLowerInvariant()),
				Head = flag,
				At = Now,
				By = damager,
				Seq = ++_bluntSeq
			};
			if (_lastBlunt.Count > 300)
			{
				int cut = Now - 60000;
				foreach (int item in (from kv in _lastBlunt
					where kv.Value.At < cut
					select kv.Key).ToList())
				{
					_lastBlunt.Remove(item);
				}
			}
			if (Cfg.FenceFromFallHorse && flag && t == WoundType.Concussion && (kind == DamageKind.Fall || kind == DamageKind.Animal) && victim != _player)
			{
				TryFence(victim, (kind == DamageKind.Fall) ? default(Vec3) : PosOf(damager), force, KoForceFor(kind, gunBlow: false), kind, p, (kind == DamageKind.Fall) ? "head-first fall" : "horse to the head", makeKo: true);
			}
		}
		catch (Exception ex)
		{
			Log.Error("posture blunt: " + ex.Message);
		}
	}

	private void PostureOnBluntKo(int victim, int damager, float dmg, bool gunBlow, Patient p, string src)
	{
		try
		{
			float force = SaneBluntForce(dmg, DamageKind.Melee, gunBlow);
			TryFence(victim, PosOf(damager), force, KoForceFor(DamageKind.Melee, gunBlow), DamageKind.Melee, p, src, makeKo: false);
		}
		catch (Exception ex)
		{
			Log.Error("posture ko: " + ex.Message);
		}
	}

	private void PostureOnBulletBlunt(Patient p, HitInput hit, float energyFtLb, string src)
	{
		try
		{
			if (p != null && hit != null)
			{
				float force = energyFtLb * Cfg.BulletBluntPerFtLb;
				TryFence(p.Ped, hit.Shooter, force, Cfg.KoForceMelee, DamageKind.Gun, p, src, makeKo: false);
			}
		}
		catch (Exception ex)
		{
			Log.Error("posture bullet: " + ex.Message);
		}
	}

	private static float LineDist(Vec3 origin, Vec3 dir, Vec3 pt)
	{
		Vec3 vec = pt - origin;
		return (vec - dir * Vec3.Dot(vec, dir)).Length;
	}

	private void DecerebrateCheck(Patient p, Org o, HitInput hit, Vec3 head, Vec3 neckRef, float energy)
	{
		if (p != null)
		{
			_decPending.Remove(p.Ped);
		}
		if (!_postReady || !Cfg.DecerebrateEnabled || p == null || o == null || o.PendingDeath == null || p.IsPlayer)
		{
			return;
		}
		Vec3 up;
		Vec3 fwd;
		if (Cfg.PostTestEveryHeadshot)
		{
			_decPending[p.Ped] = new KeyValuePair<float, string>(Cfg.PostTestSec, Cfg.PostSetDecerebrate);
			Log.Info("posture TEST: ped " + p.Ped + " brain head shot -> " + Cfg.PostSetDecerebrate + " " + Cfg.PostTestSec.ToString("0.0", CultureInfo.InvariantCulture) + "s (TestEveryHeadshot=true; watch: stiff or limp?)");
		}
		else
		{
			if (hit.Impact.IsZero || hit.Shooter.IsZero)
			{
				return;
			}
			up = (head - neckRef).Normalized;
			if (up.IsZero)
			{
				return;
			}
			fwd = default(Vec3);
			try
			{
				float num = Function.Call<float>(13992927676108592391uL, new InputArgument[1] { p.Ped }) * (float)Math.PI / 180f;
				Vec3 vec = new Vec3(0f - (float)Math.Sin(num), (float)Math.Cos(num), 0f);
				fwd = (vec - up * Vec3.Dot(vec, up)).Normalized;
			}
			catch
			{
			}
			Vec3 normalized = (hit.Impact - hit.Shooter).Normalized;
			float num2 = LineDist(hit.Shooter, normalized, Col(Cfg.MedullaTop * 0.5f));
			float num3 = LineDist(hit.Shooter, normalized, Col((Cfg.MedullaTop + Cfg.PonsTop) * 0.5f));
			float num4 = LineDist(hit.Shooter, normalized, Col((Cfg.PonsTop + Cfg.MidbrainTop) * 0.5f));
			string text = "medulla " + (num2 * 100f).ToString("0.0", CultureInfo.InvariantCulture) + "cm, pons " + (num3 * 100f).ToString("0.0", CultureInfo.InvariantCulture) + "cm, midbrain " + (num4 * 100f).ToString("0.0", CultureInfo.InvariantCulture) + "cm, E " + energy.ToString("0", CultureInfo.InvariantCulture) + " ft-lb";
			if (num2 <= Cfg.MedullaRadius)
			{
				o.PendingDeath += " [medulla]";
				Log.Info("posture: ped " + p.Ped + " gunshot through the medulla (" + text + ") -> instant limp, no posture");
				return;
			}
			float num5 = Math.Min(num3, num4);
			float num6 = Cfg.StemRadius + Cfg.CavityRadiusPerSqrtFtLb * (float)Math.Sqrt(Math.Max(0f, energy));
			if (num5 > num6)
			{
				if (Cfg.PostDebugLog)
				{
					Log.Info("posture: ped " + p.Ped + " head shot misses the brainstem (" + text + ", reach " + (num6 * 100f).ToString("0.0", CultureInfo.InvariantCulture) + "cm) -> limp");
				}
				return;
			}
			float val = Cfg.DecerebrateBaseSec * (1f - num5 / Math.Max(0.001f, num6));
			val = Math.Max(Cfg.DecerebrateMinSec, Math.Min(Cfg.DecerebrateMaxSec, val));
			string text2 = ((num4 <= num3) ? "midbrain" : "pons");
			bool flag = num5 <= Cfg.StemRadius;
			string text3 = Cfg.PostSetDecerebrate;
			if (!flag)
			{
				HitDirection(p.Ped, hit.Shooter, out var _, out var right);
				text3 = ((right < 0f) ? Cfg.PostSetFenceLeft : Cfg.PostSetFenceRight);
			}
			o.PendingDeath = o.PendingDeath + " [" + text2 + (flag ? "" : " near miss") + "]";
			_decPending[p.Ped] = new KeyValuePair<float, string>(val, text3);
			Log.Info("posture: ped " + p.Ped + " gunshot " + (flag ? "through" : "next to") + " the " + text2 + " (" + text + ") -> " + text3 + " " + val.ToString("0.0", CultureInfo.InvariantCulture) + "s, then limp, dead");
		}
		Vec3 Col(float h)
		{
			return head + up * h + fwd * Cfg.StemDepth;
		}
	}

	private bool TryDecerebrate(Patient p, string cause)
	{
		if (p == null || !_decPending.TryGetValue(p.Ped, out var value))
		{
			return false;
		}
		_decPending.Remove(p.Ped);
		if (_post.ContainsKey(p.Ped))
		{
			return false;
		}
		return PostureStart(p.Ped, value.Value, (int)(value.Key * 1000f), "decerebrate", p, cause, Cfg.PostTestEveryHeadshot ? "TEST head shot" : "brainstem gunshot");
	}

	internal string PostureQuery(int ped)
	{
		string text = "";
		try
		{
			if (Patients.TryGetValue(ped, out var value) && value != null)
			{
				float num = 100f - value.Blood;
				int num2 = ((!(num < Cfg.Org.WeakLoss)) ? ((num < Cfg.Org.StumbleLoss) ? 1 : ((num < Cfg.Org.CollapseLoss) ? 2 : ((num < Cfg.Org.UnconsciousLoss) ? 3 : 4))) : 0);
				text = text + ";shock=" + num2 + ";concuss=" + (value.Wounds.Any((Wound w) => w.Type == WoundType.Concussion) ? 1 : 0);
			}
			if (_lastBlunt.TryGetValue(ped, out var value2))
			{
				text = text + ";lastblunt=" + value2.Force.ToString("0.0", CultureInfo.InvariantCulture) + "," + value2.Kind + "," + (value2.Head ? 1 : 0) + "," + Math.Max(0, Now - value2.At) + "," + ((value2.By != 0 && value2.By == _player) ? 1 : 0) + "," + value2.Seq;
			}
			if (_post.TryGetValue(ped, out var value3) && !value3.Flaccid)
			{
				text = text + ";posturing=1;posture=" + value3.Kind;
			}
		}
		catch
		{
		}
		return text;
	}

	private bool PostureTreatGuard(Patient target, bool self)
	{
		if (self || target == null || !PostureBlocks(target.Ped))
		{
			return false;
		}
		Hint("Wait till he goes limp.");
		Log.Info("treat on ped " + target.Ped + " waits: posturing");
		return true;
	}

	private unsafe bool PostureHandleKey(Keys k, bool ctrl, bool shift, bool alt)
	{
		if (!Cfg.PostDebugKey.Matches(k, ctrl, shift, alt))
		{
			return false;
		}
		if (!_postReady)
		{
			Hint("Posture sets missing: " + _postWhy);
			Log.Info("posture debug: off - " + _postWhy);
			return true;
		}
		int num = 0;
		try
		{
			int num2 = 0;
			if (Function.Call<bool>(11998007294941138605uL, new InputArgument[2]
			{
				N.PlayerId(),
				new InputArgument((ulong)(long)(IntPtr)(&num2))
			}) && num2 != 0 && N.IsPed(num2) && N.IsHuman(num2))
			{
				num = num2;
			}
		}
		catch
		{
		}
		if (num == 0 || num == _player)
		{
			Hint("Aim at a man first.");
			return true;
		}
		string[] array = PostureSets();
		if (array.Length == 0)
		{
			return true;
		}
		string text = array[_postDebugIdx % array.Length];
		_postDebugIdx++;
		if (_post.ContainsKey(num))
		{
			PostureEnd(num, "debug restart", flaccid: false);
		}
		_post.Remove(num);
		Patients.TryGetValue(num, out var value);
		bool flag = PostureStart(num, text, 6000, "debug", value, null, "debug key");
		Hint("Posture test: " + text + (flag ? "" : " (refused)"));
		return true;
	}

	private void HealerInit()
	{
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.SetData("WoundsMod.v1.ApplyTreatmentBy", new Func<int, int, string, float, bool>(ApplyTreatmentBy));
			currentDomain.SetData("WoundsMod.v1.GetSeverity", new Func<int, float>(GetSeverity));
			currentDomain.SetData("WoundsMod.v1.GetNeededTreatments", new Func<int, string[]>(GetNeededTreatments));
			currentDomain.SetData("WoundsMod.v1.HealerBusy", new Func<int, bool>(HealerBusy));
			currentDomain.SetData("WoundsMod.v1.HealerResult", new Func<int, string>(HealerResult));
			currentDomain.SetData("WoundsMod.v1.CancelTreatmentBy", new Func<int, string, bool>(CancelTreatmentBy));
		}
		catch (Exception ex)
		{
			Log.Info("npc healer: api publish failed: " + ex.Message);
		}
	}

	private void HealerShutdown()
	{
		try
		{
			foreach (HealJob item in _healJobs.Values.ToList())
			{
				HealStopAnim(item);
			}
			_healJobs.Clear();
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.SetData("WoundsMod.v1.ApplyTreatmentBy", null);
			currentDomain.SetData("WoundsMod.v1.GetSeverity", null);
			currentDomain.SetData("WoundsMod.v1.GetNeededTreatments", null);
			currentDomain.SetData("WoundsMod.v1.HealerBusy", null);
			currentDomain.SetData("WoundsMod.v1.HealerResult", null);
			currentDomain.SetData("WoundsMod.v1.CancelTreatmentBy", null);
		}
		catch
		{
		}
	}

	private static float HClamp01(float v)
	{
		if (!(v < 0f))
		{
			if (!(v > 1f))
			{
				return v;
			}
			return 1f;
		}
		return 0f;
	}

	private static bool PedInCombat(int ped)
	{
		try
		{
			if (Function.Call<bool>(5213464110014277518uL, new InputArgument[2] { ped, 0 }))
			{
				return true;
			}
			if (N.IsShooting(ped) || N.InMelee(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static float Dist(int a, int b)
	{
		Vector3 vector = N.Coords(a);
		Vector3 vector2 = N.Coords(b);
		float num = vector.X - vector2.X;
		float num2 = vector.Y - vector2.Y;
		float num3 = vector.Z - vector2.Z;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	internal bool HealerBusy(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		if (_healJobs.ContainsKey(ped))
		{
			return true;
		}
		foreach (HealJob value in _healJobs.Values)
		{
			if (value.Patient == ped)
			{
				return true;
			}
		}
		return false;
	}

	internal string HealerResult(int patient)
	{
		if (patient == 0 || !_healResult.TryGetValue(patient, out var value))
		{
			return "";
		}
		return value;
	}

	private Patient HealPatient(int ped, bool track)
	{
		if (ped == 0)
		{
			return null;
		}
		if (Patients.TryGetValue(ped, out var value))
		{
			return value;
		}
		if (!track)
		{
			return null;
		}
		try
		{
			return Track(ped, ped == _player);
		}
		catch
		{
			return null;
		}
	}

	private static int ShockClassOf(Patient p, Realism org)
	{
		float num = 100f - p.Blood;
		if (num >= org.DeathLoss)
		{
			return 4;
		}
		if (num >= org.UnconsciousLoss)
		{
			return 3;
		}
		if (num >= org.CollapseLoss)
		{
			return 2;
		}
		if (num >= org.WeakLoss)
		{
			return 1;
		}
		return 0;
	}

	private static bool IsOrganWound(WoundType t)
	{
		if (t != WoundType.Flesh && t != WoundType.Fracture && t != WoundType.Bruise)
		{
			return t != WoundType.Concussion;
		}
		return false;
	}

	internal float GetSeverity(int ped)
	{
		try
		{
			Patient patient = HealPatient(ped, track: false);
			if (patient == null)
			{
				return 0f;
			}
			if (patient.State == PatientState.Dead)
			{
				return 1f;
			}
			Realism org = Cfg.Org;
			float num = Math.Max(0f, 100f - patient.Blood);
			float num2 = ((org.DeathLoss > 0f) ? Math.Min(1f, num / org.DeathLoss) : 0f);
			float num3 = (float)ShockClassOf(patient, org) / 4f;
			int num4 = patient.Wounds.Count((Wound w) => IsOrganWound(w.Type) && !w.Stabilized);
			float num5 = Math.Min(1f, (float)num4 / Cfg.SevOrganCap);
			float num6 = Cfg.SevBloodWeight * num2 + Cfg.SevShockWeight * num3 + Cfg.SevOrganWeight * num5;
			return (num6 < 0f) ? 0f : ((num6 > 1f) ? 1f : num6);
		}
		catch
		{
			return 0f;
		}
	}

	private List<TreatOption> HealBleedPlan(Patient p, Rules r)
	{
		Supplies s = new Supplies
		{
			Infinite = true
		};
		try
		{
			return Treatment.StopBleedingPlan(p, r, s, Cfg.Durations);
		}
		catch
		{
			return new List<TreatOption>();
		}
	}

	private static List<Wound> HealBandageTargets(Patient p, Rules r)
	{
		return p.Wounds.Where(delegate(Wound w)
		{
			WoundRule woundRule = r.R(w.Type);
			return woundRule.CanBandage && !w.Bandaged && !w.Tourniquet && (!woundRule.CanSeal || !w.Sealed) && (w.Type != WoundType.Fracture || !w.Splinted) && !Treatment.LimbNeedsTourniquet(w, r);
		}).ToList();
	}

	private static List<Wound> HealSplintTargets(Patient p)
	{
		return p.Wounds.Where((Wound w) => w.Type == WoundType.Fracture && !w.Splinted).ToList();
	}

	internal string[] GetNeededTreatments(int ped)
	{
		try
		{
			Patient patient = HealPatient(ped, track: false);
			if (patient == null || patient.State == PatientState.Dead)
			{
				return new string[0];
			}
			Rules r = RulesFor(patient);
			List<string> list = new List<string>();
			if (HealBleedPlan(patient, r).Count > 0)
			{
				list.Add("stopbleed");
			}
			if (HealBandageTargets(patient, r).Count > 0)
			{
				list.Add("bandage");
			}
			if (HealSplintTargets(patient).Count > 0)
			{
				list.Add("splint");
			}
			if (list.Count > 0 || (!patient.Stabilized && patient.Wounds.Any((Wound w) => IsOrganWound(w.Type))))
			{
				list.Add("fieldpatch");
			}
			if (HasOrganWounds(patient))
			{
				list.Add("needsdoctor");
			}
			return list.ToArray();
		}
		catch
		{
			return new string[0];
		}
	}

	private string HealRefuse(int healer, int patient, string kind, string why)
	{
		Log.Info("npc healer: refused " + kind + " healer=" + healer + " patient=" + patient + " (" + why + ")");
		if (patient != 0)
		{
			_healResult[patient] = "refused:" + why;
		}
		return why;
	}

	internal bool ApplyTreatmentBy(int healer, int patient, string treatment, float skill01)
	{
		string text = (treatment ?? "").Trim().ToLowerInvariant();
		try
		{
			if (!Cfg.HealerEnabled)
			{
				HealRefuse(healer, patient, text, "disabled in ini");
				return false;
			}
			if (Array.IndexOf(HealKinds, text) < 0)
			{
				HealRefuse(healer, patient, text, "unknown treatment");
				return false;
			}
			if (healer == 0 || patient == 0 || healer == patient)
			{
				HealRefuse(healer, patient, text, "bad peds");
				return false;
			}
			if (healer == _player)
			{
				HealRefuse(healer, patient, text, "healer is the player (use T/H)");
				return false;
			}
			if (!N.Exists(healer) || N.IsDead(healer) || N.IsRagdoll(healer) || N.IsHogtied(healer) || N.IsOnMount(healer) || IsDowned(healer))
			{
				HealRefuse(healer, patient, text, "healer can't work");
				return false;
			}
			if (!N.Exists(patient) || N.IsDead(patient))
			{
				HealRefuse(healer, patient, text, "patient dead or gone");
				return false;
			}
			if (PedInCombat(healer))
			{
				HealRefuse(healer, patient, text, "healer in combat");
				return false;
			}
			if (PedInCombat(patient))
			{
				HealRefuse(healer, patient, text, "patient in combat");
				return false;
			}
			if (PostureBlocks(patient))
			{
				HealRefuse(healer, patient, text, "patient posturing");
				return false;
			}
			if (HealerBusy(healer) || HealerBusy(patient))
			{
				HealRefuse(healer, patient, text, "already busy");
				return false;
			}
			if (_healJobs.Count >= Cfg.HealerMaxJobs)
			{
				HealRefuse(healer, patient, text, "max jobs");
				return false;
			}
			if (_action != null && _action.P != null && _action.P.Ped == patient)
			{
				HealRefuse(healer, patient, text, "player is treating him");
				return false;
			}
			if (Dist(healer, patient) > Cfg.HealerRangeM)
			{
				HealRefuse(healer, patient, text, "out of range");
				return false;
			}
			Patient patient2 = HealPatient(patient, track: false);
			if (patient2 == null || patient2.State == PatientState.Dead)
			{
				HealRefuse(healer, patient, text, "no wounds tracked");
				return false;
			}
			if (Array.IndexOf(GetNeededTreatments(patient), text) < 0)
			{
				HealRefuse(healer, patient, text, "not needed");
				return false;
			}
			float num = ((skill01 < 0f) ? 0f : ((skill01 > 1f) ? 1f : skill01));
			float eff = HClamp01(Cfg.HealerBaseEff + Cfg.HealerSkillEffMult * num);
			float num2 = text switch
			{
				"splint" => Cfg.HealerTimeSplintMult, 
				"bandage" => Cfg.HealerTimeBandageMult, 
				"stopbleed" => Cfg.HealerTimeStopBleedMult, 
				_ => Cfg.HealerTimeFieldPatchMult, 
			};
			int num3 = (int)(Cfg.HealerTimeBase * 1000f * Math.Max(0.1f, 1f - Cfg.HealerTimeSkillMult * num) * num2);
			HealJob value = new HealJob
			{
				Healer = healer,
				Patient = patient,
				Kind = text,
				Skill = num,
				Eff = eff,
				StartAt = Now,
				EndAt = Now + num3,
				AnimTryUntil = Now + 2000
			};
			_healJobs[healer] = value;
			_healResult[patient] = "running";
			try
			{
				N.ClearTasks(healer);
				N.TurnToFace(healer, patient, 800);
				N.BlockEvents(healer, on: true);
			}
			catch
			{
			}
			try
			{
				if (!string.IsNullOrEmpty(Cfg.HealerDict))
				{
					N.RequestAnimDict(Cfg.HealerDict);
				}
			}
			catch
			{
			}
			Log.Info("npc healer: START " + text + " healer=" + healer + " patient=" + patient + ((patient == _player) ? " (player)" : "") + " skill=" + num.ToString("0.00", CultureInfo.InvariantCulture) + " eff=" + eff.ToString("0.00", CultureInfo.InvariantCulture) + " ms=" + num3 + " sev=" + GetSeverity(patient).ToString("0.00", CultureInfo.InvariantCulture));
			return true;
		}
		catch (Exception ex)
		{
			HealRefuse(healer, patient, text, "error " + ex.Message);
			return false;
		}
	}

	private void HealStopAnim(HealJob j)
	{
		try
		{
			if (j.AnimOn && N.Exists(j.Healer))
			{
				N.StopAnim(j.Healer, Cfg.HealerDict, Cfg.HealerAnim);
			}
			if (N.Exists(j.Healer) && !N.IsDead(j.Healer))
			{
				N.BlockEvents(j.Healer, on: false);
			}
		}
		catch
		{
		}
	}

	private void HealCancel(HealJob j, string why)
	{
		_healJobs.Remove(j.Healer);
		HealStopAnim(j);
		_healResult[j.Patient] = "cancelled:" + why;
		Log.Info("npc healer: CANCEL " + j.Kind + " healer=" + j.Healer + " patient=" + j.Patient + " (" + why + ")");
	}

	private void HealerTick(int now)
	{
		if (_healJobs.Count == 0)
		{
			return;
		}
		foreach (HealJob item in _healJobs.Values.ToList())
		{
			try
			{
				if (!N.Exists(item.Healer) || N.IsDead(item.Healer))
				{
					HealCancel(item, "healer gone");
					continue;
				}
				if (!N.Exists(item.Patient) || N.IsDead(item.Patient))
				{
					HealCancel(item, "patient died");
					continue;
				}
				if (N.IsRagdoll(item.Healer) || N.IsHogtied(item.Healer))
				{
					HealCancel(item, "healer knocked down");
					continue;
				}
				if (PedInCombat(item.Healer))
				{
					HealCancel(item, "healer in combat");
					continue;
				}
				if (PedInCombat(item.Patient))
				{
					HealCancel(item, "patient in combat");
					continue;
				}
				if (Dist(item.Healer, item.Patient) > Cfg.HealerRangeM + Cfg.HealerCancelExtraM)
				{
					HealCancel(item, "moved apart");
					continue;
				}
				if (!item.AnimOn && now <= item.AnimTryUntil && !string.IsNullOrEmpty(Cfg.HealerDict) && N.AnimDictLoaded(Cfg.HealerDict))
				{
					N.PlayAnim(item.Healer, Cfg.HealerDict, Cfg.HealerAnim, -1, 1);
					item.AnimOn = true;
				}
				if (now >= item.EndAt)
				{
					_healJobs.Remove(item.Healer);
					HealStopAnim(item);
					string text = HealApply(item);
					_healResult[item.Patient] = "done:" + text;
				}
			}
			catch (Exception ex)
			{
				HealCancel(item, "error " + ex.Message);
			}
		}
	}

	private bool HealBad(HealJob j)
	{
		float num = Cfg.HealerBadPatchMaxPct * (1f - j.Skill);
		if (num > 0f)
		{
			return _healRng.NextDouble() * 100.0 < (double)num;
		}
		return false;
	}

	private int HealOne(HealJob j, Patient p, Rules r, TreatOption opt, Supplies inf, List<string> log)
	{
		if (opt == null || opt.Target == null)
		{
			return 0;
		}
		if (HealBad(j))
		{
			float num = HClamp01(j.Eff * Cfg.HealerBadPatchCut);
			opt.Target.Severity *= 1f - num;
			log.Add("bad " + opt.Kind.ToString().ToLowerInvariant() + " " + opt.Target.Label);
			return 0;
		}
		Treatment.Apply(p, opt, r, inf);
		log.Add(opt.Kind.ToString().ToLowerInvariant() + " " + opt.Target.Label);
		return 1;
	}

	private string HealApply(HealJob j)
	{
		Patient patient = HealPatient(j.Patient, track: false);
		if (patient == null || patient.State == PatientState.Dead)
		{
			return "nothing";
		}
		Rules r = RulesFor(patient);
		Supplies inf = new Supplies
		{
			Infinite = true
		};
		List<string> list = new List<string>();
		int num = 0;
		bool flag = j.Kind == "fieldpatch";
		if (j.Kind == "stopbleed" || flag)
		{
			foreach (TreatOption item in HealBleedPlan(patient, r))
			{
				num += HealOne(j, patient, r, item, inf, list);
			}
		}
		if (j.Kind == "bandage" || flag)
		{
			foreach (Wound item2 in HealBandageTargets(patient, r))
			{
				num += HealOne(j, patient, r, new TreatOption
				{
					Kind = TreatKind.Bandage,
					Target = item2
				}, inf, list);
			}
		}
		if (j.Kind == "splint" || flag)
		{
			foreach (Wound item3 in HealSplintTargets(patient))
			{
				num += HealOne(j, patient, r, new TreatOption
				{
					Kind = TreatKind.Splint,
					Target = item3
				}, inf, list);
			}
		}
		if (flag)
		{
			foreach (Wound item4 in patient.Wounds.Where((Wound w) => (w.Infected || w.Open) && !w.Disinfected && w.Type != WoundType.Fracture && r.R(w.Type).Infects).ToList())
			{
				num += HealOne(j, patient, r, new TreatOption
				{
					Kind = TreatKind.Disinfect,
					Target = item4
				}, inf, list);
			}
			bool flag2 = HealBleedPlan(patient, r).Count > 0;
			if (Cfg.HealerFieldPatchStabilize && !patient.Stabilized && !flag2 && j.Eff >= Cfg.HealerStabilizeMinEff)
			{
				OnStabilized(patient, "npc healer");
				if (patient.IsPlayer)
				{
					OnPlayerPatchedByMod(patient);
				}
				list.Add("stabilized");
			}
		}
		try
		{
			patient.LastCareMs = Now;
		}
		catch
		{
		}
		string text = ((list.Count == 0) ? "nothing to do" : string.Join("; ", list));
		if (HasOrganWounds(patient))
		{
			text = ((text.Length == 0 || text == "nothing to do") ? "needs_doctor" : (text + "; needs_doctor"));
		}
		Log.Info("npc healer: DONE " + j.Kind + " healer=" + j.Healer + " patient=" + j.Patient + " good=" + num + " -> " + text + " sev=" + GetSeverity(j.Patient).ToString("0.00", CultureInfo.InvariantCulture));
		try
		{
			Raise("treated", patient, "npc " + j.Kind + " skill=" + j.Skill.ToString("0.00", CultureInfo.InvariantCulture) + " good=" + num, j.Healer);
		}
		catch
		{
		}
		return text;
	}

	private void FieldCareInit()
	{
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.SetData("WoundsMod.v1.NeedsDoctor", new Func<int, bool>(NeedsDoctor));
			currentDomain.SetData("WoundsMod.v1.HealAt", new Func<int, string, string>(HealAt));
			currentDomain.SetData("WoundsMod.v1.IsAtDoctor", new Func<int, bool>(IsAtDoctor));
			currentDomain.SetData("WoundsMod.v1.NearestDoctorM", new Func<int, float>(NearestDoctorM));
		}
		catch (Exception ex)
		{
			Log.Info("field care: api publish failed: " + ex.Message);
		}
	}

	private void FieldCareShutdown()
	{
		try
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.SetData("WoundsMod.v1.NeedsDoctor", null);
			currentDomain.SetData("WoundsMod.v1.HealAt", null);
			currentDomain.SetData("WoundsMod.v1.IsAtDoctor", null);
			currentDomain.SetData("WoundsMod.v1.NearestDoctorM", null);
		}
		catch
		{
		}
	}

	internal static bool IsOrganType(WoundType t)
	{
		if (t != WoundType.Flesh && t != WoundType.Fracture && t != WoundType.Bruise)
		{
			return t != WoundType.Concussion;
		}
		return false;
	}

	internal bool HasOrganWounds(Patient p)
	{
		if (p == null || p.Wounds == null)
		{
			return false;
		}
		return p.Wounds.Any((Wound w) => IsOrganType(w.Type));
	}

	internal bool NeedsDoctor(int ped)
	{
		try
		{
			Patient patient = HealPatient(ped, track: false);
			return patient != null && patient.State != PatientState.Dead && HasOrganWounds(patient);
		}
		catch
		{
			return false;
		}
	}

	internal float NearestDoctorM(int ped)
	{
		try
		{
			if (ped == 0 || !N.Exists(ped))
			{
				ped = _player;
			}
			Vector3 at = N.Coords((ped == 0) ? _player : ped);
			float dist;
			return (NearestDoctor(at, out dist) == null) ? 99999f : dist;
		}
		catch
		{
			return 99999f;
		}
	}

	internal bool IsAtDoctor(int ped)
	{
		try
		{
			return NearestDoctorM(ped) <= Math.Max(4f, Cfg.DoctorDropRadius);
		}
		catch
		{
			return false;
		}
	}

	internal string HealAt(int ped, string place)
	{
		string text = (place ?? "").Trim().ToLowerInvariant();
		try
		{
			if (text == "doctor")
			{
				if (ped == _player || ped == 0)
				{
					bool died09100 = false;
					try
					{
						died09100 = DoctorVisitDrugs09100();
					}
					catch (Exception exDv)
					{
						Log.Error("[DOCVISIT] " + exDv.Message);
					}
					if (died09100)
					{
						return "died:chloroform";
					}
					HealPlayerFully("doctor");
					return "healed:doctor";
				}
				if (Patients.TryGetValue(ped, out var value) && value != null)
				{
					value.Wounds.Clear();
					value.Blood = 100f;
					Remove(value, "healed (doctor)");
				}
				return "healed:doctor";
			}
			Patient patient = HealPatient(ped, track: false);
			if (patient == null)
			{
				return "no wounds";
			}
			ApplyFieldFirstAid(patient, "heal-at " + text);
			bool flag = HasOrganWounds(patient);
			if (text == "camp" && Cfg.CampCanRepairOrgans && flag)
			{
				ClearOrganWounds(patient, "camp cot");
				flag = HasOrganWounds(patient);
			}
			if (flag)
			{
				if (Cfg.FieldHintNeedsDoctor && patient.IsPlayer)
				{
					Hint("That'll hold. An organ still needs a doctor.");
				}
				return "needs_doctor";
			}
			return "firstaid";
		}
		catch (Exception ex)
		{
			Log.Error("HealAt(" + text + "): " + ex.Message);
			return "error";
		}
	}

	internal void ApplyFieldFirstAid(Patient p, string why)
	{
		if (p == null || p.State == PatientState.Dead)
		{
			return;
		}
		Rules r = RulesFor(p);
		Supplies s = new Supplies
		{
			Infinite = true
		};
		foreach (TreatOption item in HealBleedPlan(p, r))
		{
			try
			{
				Treatment.Apply(p, item, r, s);
			}
			catch
			{
			}
		}
		foreach (Wound item2 in HealBandageTargets(p, r))
		{
			try
			{
				Treatment.Apply(p, new TreatOption
				{
					Kind = TreatKind.Bandage,
					Target = item2
				}, r, s);
			}
			catch
			{
			}
		}
		foreach (Wound item3 in HealSplintTargets(p))
		{
			try
			{
				Treatment.Apply(p, new TreatOption
				{
					Kind = TreatKind.Splint,
					Target = item3
				}, r, s);
			}
			catch
			{
			}
		}
		if (!p.Stabilized)
		{
			try
			{
				Treatment.Apply(p, new TreatOption
				{
					Kind = TreatKind.Stabilize
				}, r, s);
				OnStabilized(p, why);
			}
			catch
			{
			}
		}
		Log.Info("field first aid (" + why + ") ped=" + p.Ped + (p.IsPlayer ? " (player)" : "") + " organs=" + (HasOrganWounds(p) ? "yes" : "no") + " blood=" + p.Blood.ToString("0", CultureInfo.InvariantCulture));
	}

	private void ClearOrganWounds(Patient p, string why)
	{
		int num = p.Wounds.RemoveAll((Wound w) => IsOrganType(w.Type));
		p.Blood = 100f;
		Log.Info("organs repaired (" + why + ") ped=" + p.Ped + " removed " + num + " organ wound(s)");
	}

	private void CampCareOrgans(Patient p, int now, float dtSec)
	{
		int ped = p.Ped;
		if (!_campCareSince.ContainsKey(ped))
		{
			_campCareSince[ped] = now;
		}
		if (Cfg.CampCanRepairOrgans && HasOrganWounds(p) && now - _campCareSince[ped] >= Cfg.CampOrganRepairSec * 1000)
		{
			ClearOrganWounds(p, "camp cot after " + Cfg.CampOrganRepairSec + "s");
			_campCareSince.Remove(ped);
		}
	}

	private void CampCareLeft(int ped)
	{
		_campCareSince.Remove(ped);
	}

	internal string OrganHint(Patient p)
	{
		if (p == null || !HasOrganWounds(p))
		{
			return "";
		}
		return "An organ still needs a doctor.";
	}

	private long ReadGameClockMin()
	{
		try
		{
			int year = Math.Max(1, Math.Min(9998, CLOCK.GET_CLOCK_YEAR()));
			int cLOCK_MONTH = CLOCK.GET_CLOCK_MONTH();
			cLOCK_MONTH = Math.Max(1, Math.Min(12, cLOCK_MONTH + 1));
			int cLOCK_DAY_OF_MONTH = CLOCK.GET_CLOCK_DAY_OF_MONTH();
			cLOCK_DAY_OF_MONTH = Math.Max(1, Math.Min(DateTime.DaysInMonth(year, cLOCK_MONTH), cLOCK_DAY_OF_MONTH));
			int hour = Math.Max(0, Math.Min(23, CLOCK.GET_CLOCK_HOURS()));
			int minute = Math.Max(0, Math.Min(59, CLOCK.GET_CLOCK_MINUTES()));
			return new DateTime(year, cLOCK_MONTH, cLOCK_DAY_OF_MONTH, hour, minute, 0).Ticks / 600000000;
		}
		catch
		{
			return -1L;
		}
	}

	private string ClockStamp()
	{
		try
		{
			return CLOCK.GET_CLOCK_YEAR() + "-" + (CLOCK.GET_CLOCK_MONTH() + 1).ToString("00") + "-" + CLOCK.GET_CLOCK_DAY_OF_MONTH().ToString("00") + " " + CLOCK.GET_CLOCK_HOURS().ToString("00") + ":" + CLOCK.GET_CLOCK_MINUTES().ToString("00");
		}
		catch
		{
			return "?";
		}
	}

	internal float BloodRegenMultFor(Patient p, int now, bool rest, out string why)
	{
		if (p == null)
		{
			why = "no-patient";
			return 1f;
		}
		float num = NeedsBridge.RegenMult(Cfg, now);
		StringBuilder stringBuilder = new StringBuilder();
		if (Cfg.NeedsBloodRegen && NeedsBridge.Source != "none" && NeedsBridge.LastHunger >= 0f)
		{
			stringBuilder.Append("needs=").Append(NeedsBridge.Source).Append(" hunger=")
				.Append(NeedsBridge.LastHunger.ToString("0", Inv))
				.Append(" thirst=")
				.Append(NeedsBridge.LastThirst.ToString("0", Inv))
				.Append(" x")
				.Append(num.ToString("0.00", Inv));
		}
		else if (Cfg.FoodFromCore0991 && p.Ped == _player && FoodCoreMult0991(out var fm0991, out var core0991))
		{
			num = fm0991;
			stringBuilder.Append("needs=health-core ").Append(core0991.ToString("0", Inv)).Append(" x").Append(num.ToString("0.00", Inv));
		}
		else
		{
			stringBuilder.Append("needs=none x").Append(num.ToString("0.00", Inv));
		}
		float num2 = 0f;
		try
		{
			num2 = p.TotalBleed(RulesFor(p));
		}
		catch
		{
		}
		if (num2 > 0.0001f)
		{
			num *= Cfg.BloodRegenBleedingMult;
			stringBuilder.Append(" bleeding=").Append(num2.ToString("0.00", Inv)).Append("/s x")
				.Append(Cfg.BloodRegenBleedingMult.ToString("0.00", Inv));
		}
		else if (p.Wounds != null && p.Wounds.Any((Wound w) => w.Open))
		{
			num *= Cfg.BloodRegenOpenWoundMult;
			stringBuilder.Append(" open-wound x").Append(Cfg.BloodRegenOpenWoundMult.ToString("0.00", Inv));
		}
		if (HasOrganWounds(p))
		{
			num *= Cfg.BloodRegenOrganMult;
			stringBuilder.Append(" organ x").Append(Cfg.BloodRegenOrganMult.ToString("0.00", Inv));
		}
		if (p.Infected)
		{
			stringBuilder.Append(" infected (regen blocked)");
		}
		if (rest)
		{
			num *= Cfg.BloodRegenRestMult;
			stringBuilder.Append(" rest x").Append(Cfg.BloodRegenRestMult.ToString("0.00", Inv));
		}
		if (PotionRule0970.Enabled)
		{
			num = PotionRegen0970(p, num, now, stringBuilder);
		}
		num = BodyLoadRegen09102(p, num, stringBuilder);
		num = HungerRegen099121(p, num, stringBuilder);
		if (num < 0f)
		{
			num = 0f;
		}
		stringBuilder.Append(" total x").Append(num.ToString("0.00", Inv));
		why = stringBuilder.ToString();
		return num;
	}

	private void ApplyClockSkip(int now, float frameGameMin)
	{
		if (!Cfg.BloodRegenSkipCatchUp)
		{
			return;
		}
		long num = ReadGameClockMin();
		if (num < 0)
		{
			return;
		}
		if (!_gameClockInit)
		{
			_gameClockMin = num;
			_gameClockInit = true;
			Log.Info("BUG-022 clock: armed at " + ClockStamp() + " (" + num.ToString(Inv) + " game min)");
			return;
		}
		long num2 = num - _gameClockMin;
		_gameClockMin = num;
		if (num2 <= 0)
		{
			return;
		}
		float num3 = (float)num2 - Math.Max(0f, frameGameMin);
		if (num3 < Cfg.BloodRegenSkipDetectGameMin)
		{
			return;
		}
		float num4 = Cfg.BloodRegenSkipMaxGameHours * 60f;
		bool flag = num3 > num4;
		if (flag)
		{
			num3 = num4;
		}
		bool flag2 = num3 >= Cfg.BloodRegenRestMinGameMin;
		float bloodRegenSkipMaxPct = Cfg.BloodRegenSkipMaxPct;
		int num5 = 0;
		Patient[] array = Patients.Values.ToArray();
		foreach (Patient patient in array)
		{
			if (patient == null || patient.State != 0 || (!patient.IsPlayer && !Cfg.BloodRegenSkipApplyToNpcs))
			{
				continue;
			}
			float blood = patient.Blood;
			patient.BloodRegenMult = BloodRegenMultFor(patient, now, flag2, out var why);
			patient.FieldStabilizeStopsWorsening = Cfg.FieldStabilizeStopsWorsening;
			string text = patient.Advance(0f, num3, RulesFor(patient), bloodRegenSkipMaxPct);
			num5++;
			if (patient.IsPlayer || Math.Abs(patient.Blood - blood) >= 0.05f || text != null)
			{
				Log.Info("BUG-022 skip: " + (patient.IsPlayer ? "player" : ("ped " + patient.Ped)) + " +" + num3.ToString("0", Inv) + " game min rest=" + (flag2 ? "1" : "0") + " cap=" + bloodRegenSkipMaxPct.ToString("0", Inv) + "%" + (flag ? " time-capped" : "") + " blood " + blood.ToString("0.0", Inv) + "% -> " + patient.Blood.ToString("0.0", Inv) + "% " + why + ((text != null) ? (" death=" + text) : ""));
			}
			if (text == null)
			{
				continue;
			}
			if (SkipSickRules.WakeSickInsteadOfDying(patient.IsPlayer, Cfg.SkipNoPlayerDeath, text))
			{
				try
				{
					WakePlayerSick(patient, text);
				}
				catch (Exception ex)
				{
					Log.Error("BUG-022 skip sick: " + ex.Message);
				}
			}
			else
			{
				try
				{
					Kill(patient, text);
				}
				catch (Exception ex2)
				{
					Log.Error("BUG-022 skip kill: " + ex2.Message);
				}
			}
		}
		if (num5 == 0)
		{
			Log.Info("BUG-022 skip: +" + num3.ToString("0", Inv) + " game min rest=" + (flag2 ? "1" : "0") + (flag ? " time-capped" : "") + " (no living patients)");
		}
	}

	private void LogAwakeRegen(Patient p, int now, float dtGameMin, float before, string why)
	{
		if (p != null && p.IsPlayer && (_bloodRegenLogAt == 0 || now >= _bloodRegenLogAt))
		{
			_bloodRegenLogAt = now + Math.Max(1000, Cfg.BloodRegenLogMs);
			if (Math.Abs(p.Blood - before) >= 0.01f)
			{
				Log.Info("BUG-022 regen: player " + before.ToString("0.0", Inv) + "% -> " + p.Blood.ToString("0.0", Inv) + "% dtGameMin=" + dtGameMin.ToString("0.00", Inv) + " " + why);
			}
			else if (p.Blood < RulesFor(p).BloodMax - 0.5f)
			{
				Log.Info("BUG-022 regen-held: player blood " + p.Blood.ToString("0.0", Inv) + "% dtGameMin=" + dtGameMin.ToString("0.00", Inv) + " " + why);
			}
		}
	}

	internal bool VanillaFistKoNotDead(int ped, Patient p)
	{
		if (ped == 0)
		{
			return false;
		}
		bool taskKnockedOut = false;
		try
		{
			taskKnockedOut = N.TaskRunning(ped, 17943510727269112360uL) || N.TaskRunning(ped, 4804324860836235237uL);
		}
		catch
		{
		}
		bool hasRealFatalWound = false;
		try
		{
			hasRealFatalWound = p != null && HasRealTrauma(p);
		}
		catch
		{
		}
		bool flag = KoVerdict.IsVanillaKoNotDead(taskKnockedOut, hasRealFatalWound);
		if (!flag || !DeadNeverKoRule0963.Enabled)
		{
			return flag;
		}
		bool gameDead = false;
		bool woundsKoRecord = false;
		try
		{
			gameDead = N.IsDead(ped);
		}
		catch
		{
		}
		try
		{
			woundsKoRecord = InBluntKo(ped) || IsLeftForDead(ped);
		}
		catch
		{
		}
		return DeadNeverKoRule0963.VanillaKoNotDead(on: true, gameDead, woundsKoRecord, flag);
	}

	internal void UnstampVanillaKoIfNeeded(Patient p)
	{
		if (p == null || p.IsPlayer || !VanillaFistKoNotDead(p.Ped, p))
		{
			return;
		}
		if (p.State == PatientState.Dead)
		{
			try
			{
				p.Revive(RulesFor(p));
			}
			catch
			{
				p.State = PatientState.Alive;
				p.Cause = null;
				p.DeadSec = 0f;
			}
			Log.Info("ko: ped " + p.Ped + " TASK_KNOCKED_OUT with no fatal wound - stale DEAD/external verdict cleared, card is unconscious (knocked out)");
		}
		_deadFinal.Remove(p.Ped);
		_killMoveAt.Remove(p.Ped);
		_killMoveLfd.Remove(p.Ped);
		_killMoveLfdGiveUp.Remove(p.Ped);
	}

	internal void ClearStaleKoBecauseUpright(int ped, string why, bool thenDrop)
	{
		if (ped == 0 || ped == _player)
		{
			return;
		}
		bool flag = _lfd.Remove(ped);
		if (Patients.TryGetValue(ped, out var value) && value != null)
		{
			value.LeftForDead = false;
		}
		bool flag2 = _bluntKo.Remove(ped);
		if (flag2)
		{
			try
			{
				SkKoEnd(ped, why);
			}
			catch
			{
			}
		}
		if (!thenDrop)
		{
			KoCountsReset(ped);
		}
		Log.Info("ko: ped " + ped + " is on his feet - stale " + (flag ? "left-for-dead" : (flag2 ? "KO" : "body")) + " record cleared (" + why + ")" + (thenDrop ? " - dropping him cleanly" : ", not a death"));
		if (!thenDrop)
		{
			return;
		}
		try
		{
			if (N.Exists(ped) && !N.IsDead(ped))
			{
				HoldDown(ped, BluntKoMs(), "fresh KO after stale upright record (" + why + ")");
			}
		}
		catch (Exception ex)
		{
			Log.Info("ko: ped " + ped + " fresh drop after stale upright record failed: " + ex.Message);
		}
	}

	private static bool V987Native(ulong hash)
	{
		try
		{
			return Function.Call<bool>(hash, Array.Empty<InputArgument>());
		}
		catch
		{
			return false;
		}
	}

	internal bool PlayerBleedPaused(out string why)
	{
		bool flag = false;
		bool flag2 = false;
		try
		{
			flag = Game.IsLoading || N.LoadingScreen();
		}
		catch
		{
		}
		bool flag3 = V987Native(17674144194650699847uL);
		bool flag4 = V987Native(212685062103665920uL);
		bool flag5 = V987Native(931343952821546788uL);
		if (FaintOwnFade099106())
		{
			flag3 = (flag4 = (flag5 = false));
		}
		try
		{
			flag2 = _player != 0 && N.Exists(_player) && (N.IsDead(_player) || N.Health(_player) <= 0);
		}
		catch
		{
		}
		why = (flag ? "loading screen" : (flag3 ? "screen faded out" : (flag4 ? "screen fading out" : (flag5 ? "screen fading in" : (flag2 ? "player dead" : null)))));
		return PlayerLifeVerdict.PausePlayerBleed(flag, flag3, flag4, flag5, flag2);
	}

	internal void V987PlayerLifeTick()
	{
		int player = _player;
		if (PlayerLifeVerdict.PlayerPedChanged(_v987LastPlayer, player))
		{
			if (Patients.TryGetValue(_v987LastPlayer, out var value) && value != null && value.IsPlayer)
			{
				Remove(value, "player ped changed (respawn / load)");
			}
			if (Patients.TryGetValue(player, out var value2) && value2 != null && value2.IsPlayer && value2.Wounds != null && value2.Wounds.Count > 0)
			{
				Remove(value2, "player ped changed (respawn / load)");
			}
			_playerWasDead = false;
			_playerDrainCarry = 0f;
			_lastPlayerHp = -1;
			StopPlayerFx();
			Log.Info("0.9.8.7: player ped changed " + _v987LastPlayer + " -> " + player + " (respawn / load) - player wounds cleared, blood 100%.");
		}
		if (player != 0)
		{
			_v987LastPlayer = player;
		}
		bool num = V987Native(17674144194650699847uL) || V987Native(212685062103665920uL);
		int tickCount = Environment.TickCount;
		if (num)
		{
			if (_v987FadeSince == 0)
			{
				_v987FadeSince = ((tickCount == 0) ? 1 : tickCount);
			}
		}
		else if (_v987FadeSince != 0)
		{
			int num2 = tickCount - _v987FadeSince;
			_v987FadeSince = 0;
			Patient value3 = null;
			bool playerHasWounds = player != 0 && Patients.TryGetValue(player, out value3) && value3 != null && value3.IsPlayer && value3.State == PatientState.Alive && ((value3.Wounds != null && value3.Wounds.Count > 0) || value3.Blood < 99.5f);
			if (PlayerLifeVerdict.ClearAfterLongFade(num2, 10000, playerHasWounds))
			{
				Remove(value3, "long fade ended (respawn / load / stuck death screen)");
				_playerDrainCarry = 0f;
				_lastPlayerHp = -1;
				Log.Info("0.9.8.7: screen was dark " + num2 / 1000 + "s (respawn / load) - player wounds cleared, blood 100%.");
			}
		}
	}

	internal bool V987FreezePlayer(Patient p)
	{
		if (p == null || !p.IsPlayer)
		{
			return false;
		}
		if (PlayerBleedPaused(out var why))
		{
			_playerDrainCarry = 0f;
			if (!_v987PauseLogged)
			{
				_v987PauseLogged = true;
				Log.Info("0.9.8.7: player bleed paused (" + why + ") - blood " + p.Blood.ToString("0") + "%, no HP writes");
			}
			return true;
		}
		if (_v987PauseLogged)
		{
			_v987PauseLogged = false;
			Log.Info("0.9.8.7: player bleed resumed - blood " + p.Blood.ToString("0") + "%");
		}
		return false;
	}

	private void HmTick(int now)
	{
		if (_shopMenuOpen)
		{
			_hmDownAt = 0;
			_hmFired = false;
		}
		else if (_menuOpen)
		{
			_hmDownAt = 0;
			HmNavTick(now);
		}
		else if (_action != null || _cR == 0 || _waitRelease || !Cfg.Enabled)
		{
			_hmDownAt = 0;
		}
		else if (!N.ControlPressed(_cR) && !N.DisabledPressed(_cR))
		{
			_hmDownAt = 0;
			_hmFired = false;
		}
		else if (_hmDownAt == 0)
		{
			_hmDownAt = now;
			_hmFired = false;
		}
		else if (!_hmFired && now - _hmDownAt >= Cfg.TreatHoldMs)
		{
			_hmFired = true;
			HmOpen(now);
		}
	}

	private void HmNavTick(int now)
	{
		N.DisableControl(_hmUp);
		N.DisableControl(_hmDown);
		N.DisableControl(_hmOk);
		N.DisableControl(_hmBack);
		if (N.DisabledJustPressed(_hmUp) || N.DisabledJustPressed(_hmDown) || N.DisabledJustPressed(_hmOk))
		{
			CardCloseKey(now);
		}
		else if (CardCloseTick(now))
		{
			return;
		}
		if (N.DisabledJustPressed(_hmUp))
		{
			HmStep(-1, now);
		}
		else if (N.DisabledJustPressed(_hmDown))
		{
			HmStep(1, now);
		}
		else if (N.DisabledJustPressed(_hmOk))
		{
			if (now - _hmEnterAt >= 250)
			{
				_hmEnterAt = now;
				Select(_cursor);
			}
		}
		else if (N.DisabledJustPressed(_hmBack))
		{
			CloseMenu();
		}
	}

	private void HmStep(int d, int now)
	{
		if (now - _hmStepAt >= 90 || now < _hmStepAt)
		{
			_hmStepAt = now;
			StepCursor(d, now);
			_listTimeoutAt = now + Math.Max(Cfg.ListTimeoutMs, 30000);
		}
	}

	private void HmOpen(int now)
	{
		int num = 0;
		try
		{
			num = HmPick();
		}
		catch (Exception ex)
		{
			OnError("hmenu pick", ex);
		}
		_hmWaitUp = true;
		_waitRelease = true;
		_waitCtrl = _cR;
		if (num == 0 || HmMenuPick.DoesNothing(num))
		{
			if (now - _hmNoTgtLogAt >= 2500 || now < _hmNoTgtLogAt)
			{
				_hmNoTgtLogAt = now;
				Log.Info("hmenu: no valid target within " + Cfg.MenuRangeM + " m - H does nothing");
				NotHurtToast();
			}
			return;
		}
		_pKey = num;
		if (_hmPick != null)
		{
			_hmPick.Keep = num;
		}
		if (!Patients.TryGetValue(num, out var value))
		{
			if (Patients.Count >= Cfg.MaxPatients)
			{
				Hint("Too many wounded tracked right now.");
				return;
			}
			value = Track(num, isPlayer: false);
			if (value == null)
			{
				Log.Info("hmenu: could not track ped " + num + " - H does nothing");
				return;
			}
			if (N.IsDead(num))
			{
				value.MarkDead("unknown", byUs: false);
				value.DeadSec = R.CprWindowSeconds + 1f;
			}
		}
		Log.Info("hmenu: hold H opened on ped " + num + " (" + (int)Dist(N.Coords(num), N.Coords(_player)) + " m)" + (N.IsDead(num) ? " dead" : "") + (IsHostage(num) ? " hostage" : "") + ((_hmPick != null && _hmPick.LastWhy.Length > 0) ? (" via " + _hmPick.LastWhy) : ""));
		BeginCare(value, self: false);
		SetCareTimeout(now, value, self: false);
		_listTimeoutAt = Math.Max(_listTimeoutAt, now + 30000);
	}

	private int HmPick()
	{
		if (_hmPick == null)
		{
			_hmPick = new HmMenuPick
			{
				AimedOrLocked = HmNativeAimedOrLocked,
				Exists = delegate(int ped)
				{
					try
					{
						return N.Exists(ped);
					}
					catch
					{
						return false;
					}
				},
				IsDead = delegate(int ped)
				{
					try
					{
						return N.IsDead(ped);
					}
					catch
					{
						return false;
					}
				},
				Qualifies = HmQualifies,
				AimedAt = HmAimedAt,
				Dist = (int ped) => Dist(N.Coords(ped), N.Coords(_player)),
				Nearby = HmNearby,
				GetPos = delegate(int ped, out float x, out float y, out float z)
				{
					Vector3 vector = N.Coords(ped);
					x = vector.X;
					y = vector.Y;
					z = vector.Z;
				}
			};
		}
		_hmPick.Player = _player;
		_hmPick.Range = Cfg.MenuRangeM;
		_hmPick.StandOverM = Cfg.HStandOverM;
		HmFillCam(_hmPick);
		return _hmPick.Pick();
	}

	private unsafe int HmNativeAimedOrLocked()
	{
		int num = 0;
		try
		{
			num = AimedOrLockedPed();
		}
		catch
		{
			num = 0;
		}
		if (num != 0)
		{
			return num;
		}
		try
		{
			int num2 = 0;
			if (Function.Call<bool>(12566799832201078384uL, new InputArgument[2]
			{
				N.PlayerId(),
				new InputArgument((ulong)(long)(IntPtr)(&num2))
			}) && num2 != 0 && num2 != _player && N.Exists(num2) && N.IsPed(num2) && N.IsHuman(num2))
			{
				return num2;
			}
		}
		catch
		{
		}
		return 0;
	}

	private bool HmAimedAt(int ped)
	{
		if (ped == 0 || ped == _player)
		{
			return false;
		}
		try
		{
			int num = N.PlayerId();
			if (Function.Call<bool>(10117267415666605349uL, new InputArgument[2] { num, ped }))
			{
				return true;
			}
			if (Function.Call<bool>(2880227729321003642uL, new InputArgument[3] { num, ped, false }))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private List<int> HmNearby()
	{
		List<int> list = new List<int>();
		Vector3 b = N.Coords(_player);
		float menuRangeM = Cfg.MenuRangeM;
		try
		{
			foreach (int key in Patients.Keys)
			{
				if (key != 0 && key != _player && N.Exists(key) && Dist(N.Coords(key), b) <= menuRangeM)
				{
					list.Add(key);
				}
			}
		}
		catch
		{
		}
		try
		{
			foreach (int key2 in _corpses.Keys)
			{
				if (key2 != 0 && key2 != _player && !list.Contains(key2) && N.Exists(key2) && Dist(N.Coords(key2), b) <= menuRangeM)
				{
					list.Add(key2);
				}
			}
		}
		catch
		{
		}
		Ped[] array = PedPool(Now);
		if (array == null)
		{
			return list;
		}
		int num = 0;
		Ped[] array2 = array;
		foreach (Ped ped in array2)
		{
			if (ped == null)
			{
				continue;
			}
			int handle = ped.Handle;
			if (handle == 0 || handle == _player)
			{
				continue;
			}
			if (++num > 400)
			{
				break;
			}
			try
			{
				if (!list.Contains(handle) && !(Dist(N.Coords(handle), b) > menuRangeM) && N.IsHuman(handle))
				{
					list.Add(handle);
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private void HmFillCam(HmMenuPick pick)
	{
		pick.CamOk = false;
		try
		{
			Vector3 vector = Function.Call<Vector3>(6436523614448146798uL, Array.Empty<InputArgument>());
			Vector3 vector2 = Function.Call<Vector3>(167427812476147622uL, new InputArgument[1] { 2 });
			HmMenuPick.Forward(vector2.X, vector2.Z, out var dx, out var dy, out var dz);
			pick.CamOX = vector.X;
			pick.CamOY = vector.Y;
			pick.CamOZ = vector.Z;
			pick.CamDX = dx;
			pick.CamDY = dy;
			pick.CamDZ = dz;
			pick.CamOk = true;
		}
		catch
		{
			pick.CamOk = false;
		}
	}

	private bool HmQualifies(int ped)
	{
		try
		{
			if (IsHostage(ped) || N.IsHogtied(ped) || IsDowned(ped) || IsOutCold(ped) || IsRestrainedForExam(ped))
			{
				return true;
			}
			if (Patients.TryGetValue(ped, out var value) && value != null && value.Wounds.Count > 0)
			{
				return true;
			}
			return N.Health(ped) < N.MaxHealth(ped);
		}
		catch
		{
			return false;
		}
	}

	private void HmFarGate()
	{
		if (_menuSelf || _menuTarget == null || _menuItems == null || !N.Exists(_menuTarget.Ped))
		{
			return;
		}
		float num = Dist(N.Coords(_menuTarget.Ped), N.Coords(_player));
		if (num <= Cfg.TreatRange + 0.5f)
		{
			return;
		}
		string blocked = "get closer (" + (int)Math.Ceiling(num) + " m)";
		foreach (TreatOption menuItem in _menuItems)
		{
			if (menuItem.Blocked == null)
			{
				menuItem.Blocked = blocked;
			}
		}
	}

	private static string HmReason(string b)
	{
		if (b == null)
		{
			return null;
		}
		int num = b.IndexOf("NEED ", StringComparison.Ordinal);
		if (num < 0)
		{
			return b;
		}
		string text = b.Substring(num + 5).Trim().TrimEnd('.')
			.ToLowerInvariant();
		if (text.StartsWith("an "))
		{
			text = text.Substring(3);
		}
		else if (text.StartsWith("a "))
		{
			text = text.Substring(2);
		}
		string text2 = ((text == "disinfectant") ? text : (text + "s"));
		return b.Substring(0, num) + "No " + text2 + " - buy at doctor/general store";
	}

	private static string HmCut(string s, int n)
	{
		if (s == null)
		{
			return "";
		}
		if (s.Length > n)
		{
			return s.Substring(0, n - 1) + "~";
		}
		return s;
	}

	private static string HmTargetName(int ped)
	{
		if (ped == 0)
		{
			return null;
		}
		string text = HmNameFrom("OutfitMod.v1.NameOf", ped);
		if (text != null)
		{
			return text;
		}
		text = HmNameFrom("NemesisMod.v1.NameOf", ped);
		if (text != null)
		{
			return text;
		}
		return HmNameFrom("OutfitMod.v1.ClaimedName", ped);
	}

	private static string HmNameFrom(string key, int ped)
	{
		try
		{
			if (!(AppDomain.CurrentDomain.GetData(key) is Func<int, string> func))
			{
				return null;
			}
			string text = func(ped);
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			return text.Trim();
		}
		catch
		{
			return null;
		}
	}

	private void DrawMenuBig()
	{
		Patient menuTarget = _menuTarget;
		if (menuTarget == null)
		{
			return;
		}
		bool flag = !_menuSelf && menuTarget.State == PatientState.Dead;
		string state = HmMenuLayout.StateLabel(_menuSelf, flag, menuTarget.Stabilized, flag ? menuTarget.DeadHeadline(RulesFor(menuTarget)) : null);
		string source;
		string who = HmMenuLayout.TitleLine(_menuSelf ? null : HmNameFor(menuTarget.Ped, flag, out source), state, !_menuSelf && IsHostage(menuTarget.Ped), _menuSelf);
		string text = (flag ? (Cfg.CardTidy099125 ? "Dead." : "no pulse - read-only card") : ("blood " + (int)menuTarget.Blood + "%   bleeding " + menuTarget.TotalBleed(R).ToString("0.00") + "/s"));
		if (!_menuSelf && N.Exists(menuTarget.Ped) && !Cfg.CardTidy099125)
		{
			text = text + "   " + (int)Math.Round(Dist(N.Coords(menuTarget.Ped), N.Coords(_player))) + " m";
		}
		List<string> list = new List<string>();
		TriageCard card = menuTarget.Card;
		if (card != null && !Cfg.SkipExamine)
		{
			// 0.9.9.125 card tidy: no second blood line, no pulse lines on the dead, at most 4 detail lines.
			foreach (string item in (Cfg.CardTidy099125 ? card.Lines().Where((string ln) => ln != null && !ln.StartsWith("Blood ") && !(flag && (ln.StartsWith("Pulse ") || ln.StartsWith("Consciousness")))).Take(4) : card.Lines().Take(5)))
			{
				list.Add(item);
			}
		}
		else
		{
			foreach (Wound item2 in menuTarget.Wounds.Take(5))
			{
				list.Add("- " + WoundLine(item2));
			}
			if (menuTarget.Wounds.Count == 0)
			{
				list.Add("(no wounds seen)");
			}
		}
		if (_menuSelf && Cfg.CardTidy099125)
		{
			string wd099125 = WdCardLine099125();
			if (wd099125 != null)
			{
				list.Insert(0, wd099125);
			}
		}
		int count = _menuItems.Count;
		List<HmMenuRow> list2 = new List<HmMenuRow>(count);
		for (int i = 0; i < count; i++)
		{
			TreatOption treatOption = _menuItems[i];
			bool flag2 = treatOption.Blocked != null;
			string line = ((i == _cursor) ? "> " : "   ") + ((i < 9) ? (i + 1 + "  ") : "") + treatOption.Label + (flag2 ? ("  -  " + HmReason(treatOption.Blocked)) : "");
			list2.Add(new HmMenuRow(line, flag2));
		}
		int r = 235;
		int g = 205;
		int b = 140;
		if (card != null && !Cfg.SkipExamine)
		{
			TriageRgb(card.Color, out r, out g, out b);
		}
		HmMenuPaint hmMenuPaint = HmMenuPaint.Build(who, text, "Supplies: " + Sup.Summary(), list, list2, _cursor, Cfg.HMenuWidth, Cfg.HMenuX, Cfg.HMenuY, Cfg.HMenuTextScale, Cfg.HMenuRowH, 0.02f, 0.06f, r, g, b, HmCardStyle.From(Cfg.HCardClassic, Cfg.HCardShade, Cfg.HCardAlpha));
		for (int j = 0; j < hmMenuPaint.Rects.Count; j++)
		{
			HmMenuQuad hmMenuQuad = hmMenuPaint.Rects[j];
			Gfx.Rect(hmMenuQuad.X, hmMenuQuad.Y, hmMenuQuad.W, hmMenuQuad.H, hmMenuQuad.R, hmMenuQuad.G, hmMenuQuad.B, hmMenuQuad.A);
		}
		for (int k = 0; k < hmMenuPaint.Texts.Count; k++)
		{
			HmMenuGlyph hmMenuGlyph = hmMenuPaint.Texts[k];
			UiText.Draw(hmMenuGlyph.Text, hmMenuGlyph.X, hmMenuGlyph.Y, hmMenuGlyph.Scale, hmMenuGlyph.R, hmMenuGlyph.G, hmMenuGlyph.B, hmMenuGlyph.A);
		}
	}

	private string ShopMenuKeyLabel()
	{
		return Cfg.ShopMenuKey.ToString();
	}

	private bool ShopMenuTryOpen(int now)
	{
		if (_shopMenuOpen)
		{
			return true;
		}
		if (_shopHere == null)
		{
			return false;
		}
		string text = ShopMenuOpenCore(now);
		if (text != null)
		{
			if (now - _shopMenuNoLogAt >= 2000 || now < _shopMenuNoLogAt)
			{
				_shopMenuNoLogAt = now;
				Log.Info("shop menu: not opened (" + text + ")");
			}
			return true;
		}
		return true;
	}

	private void ShopMenuClose(string why)
	{
		if (_shopMenuOpen)
		{
			_shopMenuOpen = false;
			UiLane.Release("Wounds shop");
			Log.Info("shop menu: closed (" + why + ")");
		}
	}

	private bool ShopMenuKey(Keys k)
	{
		if (!_shopMenuOpen)
		{
			return false;
		}
		switch (k)
		{
		case Keys.Up:
			ShopMenuCmd("up", Now);
			return true;
		case Keys.Down:
			ShopMenuCmd("down", Now);
			return true;
		case Keys.Return:
			ShopMenuCmd("enter", Now);
			return true;
		case Keys.Back:
		case Keys.Escape:
			ShopMenuCmd("back", Now);
			return true;
		default:
			return false;
		}
	}

	private void ShopMenuCmd(string cmd, int now)
	{
		if (!_shopMenuOpen)
		{
			return;
		}
		int num = ((cmd == "enter") ? 250 : 90);
		if (!(cmd == _shopMenuCmdLast) || now - _shopMenuCmdAt >= num || now < _shopMenuCmdAt)
		{
			_shopMenuCmdLast = cmd;
			_shopMenuCmdAt = now;
			int n = ((_shopMenuKinds != null) ? _shopMenuKinds.Length : 0);
			switch (cmd)
			{
			case "up":
				_shopMenuCursor = ShopMenuModel.Step(_shopMenuCursor, -1, n);
				_shopMenuDirty = true;
				break;
			case "down":
				_shopMenuCursor = ShopMenuModel.Step(_shopMenuCursor, 1, n);
				_shopMenuDirty = true;
				break;
			case "back":
				ShopMenuClose("Backspace");
				break;
			case "enter":
				ShopMenuEnter();
				break;
			}
		}
	}

	private void ShopMenuNavTick(int now)
	{
		N.DisableControl(_smUp);
		N.DisableControl(_smDown);
		N.DisableControl(_smOk);
		N.DisableControl(_smBack);
		if (N.DisabledJustPressed(_smUp))
		{
			ShopMenuCmd("up", now);
		}
		else if (N.DisabledJustPressed(_smDown))
		{
			ShopMenuCmd("down", now);
		}
		else if (N.DisabledJustPressed(_smOk))
		{
			ShopMenuCmd("enter", now);
		}
		else if (N.DisabledJustPressed(_smBack))
		{
			ShopMenuCmd("back", now);
		}
	}

	private void ShopMenuEnter()
	{
		if (_shopMenuKinds != null && _shopMenuCursor >= 0 && _shopMenuCursor < _shopMenuKinds.Length)
		{
			ShopMenuRefresh(Now, force: true);
			TreatKind k = _shopMenuKinds[_shopMenuCursor];
			string text = ((_shopMenuReasons != null && _shopMenuCursor < _shopMenuReasons.Count) ? _shopMenuReasons[_shopMenuCursor] : null);
			string text2 = Supplies.ItemName(k);
			if (text != null)
			{
				Hint("Can't buy a " + text2 + ": " + text + ".");
				Log.Info("shop menu: Enter on " + text2 + " refused - " + text);
			}
			else
			{
				Log.Info("shop menu: Enter on " + text2 + " -> buying");
				Buy(k);
				_shopMenuDirty = true;
			}
		}
	}

	private void ShopMenuRefresh(int now, bool force)
	{
		if (_shopMenuKinds != null && (force || _shopMenuDirty || now - _shopMenuRowsAt >= 250 || now < _shopMenuRowsAt))
		{
			_shopMenuRowsAt = now;
			_shopMenuDirty = false;
			int num = Cash();
			int num2 = 0;
			try
			{
				num2 = DownedDebtCents();
			}
			catch
			{
				num2 = 0;
			}
			List<ShopMenuModel.Entry> list = new List<ShopMenuModel.Entry>(_shopMenuKinds.Length);
			List<string> list2 = new List<string>(_shopMenuKinds.Length);
			TreatKind[] shopMenuKinds = _shopMenuKinds;
			foreach (TreatKind k in shopMenuKinds)
			{
				string text = Supplies.ItemName(k);
				text = char.ToUpperInvariant(text[0]) + text.Substring(1);
				ShopMenuModel.Entry entry = new ShopMenuModel.Entry
				{
					Name = text,
					Price = PriceCents(k),
					Own = Sup.Own(k),
					Max = ((k == TreatKind.TraumaKit) ? Cfg.TraumaKitMaxCarry108 : Cfg.MaxCarry),
					Service = (k == TreatKind.Checkup)
				};
				list.Add(entry);
				list2.Add(ShopMenuModel.BlockReason(entry.Price, entry.Own, entry.Max, num, num2));
			}
			_shopMenuEntries = list;
			_shopMenuReasons = list2;
			_shopMenuCash = num;
		}
	}

	private void DrawShopMenu(int now)
	{
		if (_shopMenuOpen)
		{
			ShopMenuRefresh(now, force: false);
			if (_shopMenuEntries != null && _shopHere != null)
			{
				string supplies = "Supplies: " + Sup.Summary();
				HmMenuPaint hmMenuPaint = ShopMenuModel.Paint(_shopHere.Name, _shopMenuCash, supplies, _shopMenuEntries, _shopMenuReasons, _shopMenuCursor, Cfg.HMenuWidth, Cfg.HMenuX, Cfg.HMenuY, Cfg.HMenuTextScale, Cfg.HMenuRowH);
				for (int i = 0; i < hmMenuPaint.Rects.Count; i++)
				{
					HmMenuQuad hmMenuQuad = hmMenuPaint.Rects[i];
					Gfx.Rect(hmMenuQuad.X, hmMenuQuad.Y, hmMenuQuad.W, hmMenuQuad.H, hmMenuQuad.R, hmMenuQuad.G, hmMenuQuad.B, hmMenuQuad.A);
				}
				for (int j = 0; j < hmMenuPaint.Texts.Count; j++)
				{
					HmMenuGlyph hmMenuGlyph = hmMenuPaint.Texts[j];
					UiText.Draw(hmMenuGlyph.Text, hmMenuGlyph.X, hmMenuGlyph.Y, hmMenuGlyph.Scale, hmMenuGlyph.R, hmMenuGlyph.G, hmMenuGlyph.B, hmMenuGlyph.A);
				}
			}
		}
		else if (_shopOffer && _shopHere != null && !OutfitOwnsNow())
		{
			string text = ShopMenuModel.HintText(ShopMenuKeyLabel(), _shopHere.Name);
			ShopMenuModel.HintBox(text, out var x, out var y, out var w, out var h, out var tx, out var ty);
			Gfx.Rect(x, y, w, h, 0, 0, 0, 215);
			Gfx.Rect(x, y, 0.004f, h, 200, 40, 30, 255);
			UiText.Draw(text, tx, ty, 0.3f, 255, 255, 255, 255);
		}
	}

	private string ShopVanillaUiWhy(int now)
	{
		if (!Cfg.ShopHideUnderVanillaUi)
		{
			return null;
		}
		bool pauseMenuActive = false;
		try
		{
			pauseMenuActive = Function.Call<bool>(6004288782981637166uL, Array.Empty<InputArgument>());
		}
		catch
		{
		}
		string note = null;
		bool flag = ControlOffTrusted(now, out note);
		bool playerControlOn = !flag;
		string text = ShopUiGate.HideWhy(enabled: true, pauseMenuActive, playerControlOn);
		string text2 = ((_shopHere != null) ? _shopHere.Name : "-") + "|" + pauseMenuActive + "|" + _ctrlRaw + "|" + flag;
		if (text2 != _shopUiSig)
		{
			_shopUiSig = text2;
			if (_shopHere != null)
			{
				Log.Info(ShopUiGate.Line(_shopHere.Name, pauseMenuActive, _ctrlRaw, text));
				if (note != null)
				{
					Log.Info("[SHOPN] " + note + " (on-reads " + _ctrlGate.OnSamples + ", off-reads " + _ctrlGate.OffSamples + ") - the Wounds [N] hint stays");
				}
			}
		}
		return text;
	}

	private void ShopFrame(int now)
	{
		if (!Cfg.ShopEnabled || _player == 0)
		{
			_shopOffer = false;
			_shopOpenPendAt = -1;
			ShopMenuClose("shop disabled / no player");
			return;
		}
		try
		{
			ControlSample(now);
			ShopNWatch();
			if (now >= _shopNextScan)
			{
				_shopNextScan = now + Cfg.ShopScanMs;
				Shop shop = null;
				Vector3 vector = N.Coords(_player);
				float num = Cfg.ShopRadius * Cfg.ShopRadius;
				foreach (Shop shop2 in ShopsWithCamp099103())
				{
					float num2 = vector.X - shop2.Pos.X;
					float num3 = vector.Y - shop2.Pos.Y;
					float num4 = vector.Z - shop2.Pos.Z;
					float num5 = num2 * num2 + num3 * num3 + num4 * num4 * 4f;
					if (num5 < num)
					{
						num = num5;
						shop = shop2;
					}
				}
				if (shop != _shopHere)
				{
					_shopHere = shop;
					_shopIdx = 0;
					if (shop != null)
					{
						Log.Info("shop: at " + shop.Name + (shop.Doctor ? " (doctor)" : " (general store)") + ", cash " + Dollars(Math.Max(0, Cash())));
					}
				}
			}
			ShopYieldToCare = CareWinsOverShop();
			bool flag = CareWinsShop.VisibleHidesShop(_pVisible.Count, _pKey, IsRealCareTarget(_pKey));
			string text = null;
			_shopHideLane = false;
			if (_shopHere == null)
			{
				text = "not at a shop";
			}
			else if ((text = ShopVanillaUiWhy(now)) == null)
			{
				if (_menuOpen)
				{
					text = "treat menu open";
				}
				else if (flag)
				{
					text = ((_pKey == -1) ? "self-care prompt up" : ("care prompt up on " + _pKey));
				}
				else if (ShopYieldToCare)
				{
					text = _careWinsWhy ?? "care wins";
				}
				else if (!N.IsOnFoot(_player))
				{
					text = "not on foot";
				}
				else if (N.IsDead(_player))
				{
					text = "player dead";
				}
				else if (_shopMenuOpen && !UiLane.Mine("Wounds shop"))
				{
					text = UiLane.Owner + " opened its menu";
				}
				else if (!_shopMenuOpen && ShopMenuModel.OwnerBlock(UiLane.Owner, iOpen: false) != null)
				{
					text = ShopMenuModel.OwnerBlock(UiLane.Owner, iOpen: false);
					_shopHideLane = ShopNRules.IsOutfitLane(UiLane.Owner);
				}
			}
			if (text != null)
			{
				ShopOpenPendTick(now, text);
				if (_shopHere != null && text != _shopHideLogged)
				{
					_shopHideLogged = text;
					Log.Info("shop hidden: " + text);
				}
				if (_shopHere == null)
				{
					_shopHideLogged = null;
				}
				_shopOffer = false;
				_shopOfferWhyNot = text;
				_shopOfferLogged = null;
				if (_shopMenuOpen)
				{
					ShopMenuClose(text);
				}
				_shopHoldStart = 0;
				_shopHoldFired = false;
				return;
			}
			if (_shopHideLogged != null)
			{
				Log.Info("shop: Buy supplies may show");
				_shopHideLogged = null;
			}
			_shopOffer = true;
			_shopOfferWhyNot = null;
			ShopOpenPendTick(now, null);
			string name = _shopHere.Name;
			if (_shopOfferLogged != name)
			{
				_shopOfferLogged = name;
				if (OutfitOwnsNow())
				{
					Log.Info("shop hint: not drawn at " + _shopHere.Name + " - Outfit owns N and offers 'Buy medical supplies' ([SHOPN])");
				}
				else
				{
					Log.Info("shop hint: drawn at " + _shopHere.Name + " - press " + ShopMenuKeyLabel() + " to open the buy menu (own drawn text, no native prompt)");
				}
			}
			if (_shopMenuOpen)
			{
				ShopMenuNavTick(now);
			}
		}
		catch (Exception ex)
		{
			Log.Error("shop frame: " + ex.Message);
			_shopNextScan = now + 2000;
			_shopOffer = false;
			ShopMenuClose("error");
		}
	}

	private void HHintTick(int now)
	{
		DnPublish();
		if (_player == 0 || !Cfg.HHintEnabled)
		{
			_hhPed = 0;
		}
		else
		{
			if (now < _hhNextPick && now >= _hhNextPick - 1000)
			{
				return;
			}
			_hhNextPick = now + 250;
			int num = 0;
			float dist = 99f;
			bool helpless = false;
			bool flag = false;
			if (!_menuOpen && _action == null)
			{
				try
				{
					num = HmPick();
				}
				catch
				{
					num = 0;
				}
				if (num != 0)
				{
					try
					{
						dist = Dist(N.Coords(num), N.Coords(_player));
					}
					catch
					{
						dist = 99f;
					}
					try
					{
						flag = N.IsDead(num);
					}
					catch
					{
					}
					try
					{
						helpless = flag || IsDowned(num) || IsOutCold(num) || N.IsHogtied(num) || IsHostage(num) || IsRestrainedForExam(num);
						if (helpless && !flag && Cfg.HHideCardBus099124 && N.IsOnMount(num))
						{
							helpless = false;
						}
					}
					catch
					{
					}
				}
			}
			bool flag2 = false;
			bool flag3 = true;
			bool onFoot = true;
			try
			{
				flag2 = Function.Call<bool>(6004288782981637166uL, Array.Empty<InputArgument>());
			}
			catch
			{
			}
			flag3 = !ControlOffTrusted(now, out var _);
			try
			{
				onFoot = N.IsOnFoot(_player) && !N.IsDead(_player);
			}
			catch
			{
			}
			string text = HHint.HideWhy(Cfg.HHintEnabled, num, dist, Cfg.HHintRangeM, helpless, _menuOpen, _action != null, _shopMenuOpen, flag2 || !flag3, onFoot);
			if (text == null)
			{
				text = OtherMenuWhy099113(now);
			}
			if (text == null)
			{
				if (num != _hhPed)
				{
					_hhText = HHint.Text(flag, HmNameFor(num, flag, out _hhSrc09950));
				}
				else if (flag != _hhDead)
				{
					_hhText = HHint.Text(flag, HmNameFor(num, flag, out _hhSrc09950));
				}
				else if (NameSync09981.Enabled && NameSync09981.Due(now, _hhNameAt))
				{
					_hhNameAt = now + NameSync09981.EveryMs;
					string text2 = HHint.Text(flag, HmNameFor(num, flag, out _hhSrc09950));
					if (text2 != _hhText)
					{
						Log.Info("[NAMESYNC] H prompt on ped " + num + " label changed to the table's name: " + text2);
						_hhText = text2;
					}
				}
				_hhPed = num;
				_hhDead = flag;
				_hhShownAt = now;
				if (_hmPick != null)
				{
					_hmPick.Keep = num;
				}
			}
			else if (!HHint.Linger(_hhPed, _hhShownAt, now, text))
			{
				_hhPed = 0;
			}
			string text3 = ((_hhPed != 0) ? ("SHOW " + _hhPed + (_hhDead ? " dead" : "")) : ("HIDE " + text));
			if (text3 != _hhLogged && (_hhPed != 0 || (_hhLogged != null && _hhLogged.StartsWith("SHOW", StringComparison.Ordinal))))
			{
				Log.Info("[HHINT] " + ((_hhPed != 0) ? ("shown on ped " + _hhPed + (_hhDead ? " (dead)" : "") + " via " + ((_hmPick != null) ? _hmPick.LastWhy : "?") + " - own drawn line, vanilla prompts untouched") : ("hidden: " + text)));
				_hhLogged = text3;
			}
		}
	}

	private void DrawHHint()
	{
		if (_hhPed != 0 && _hhText != null && !_menuOpen)
		{
			float num = HmMenuLayout.Measure(_hhText, 0.3f);
			float num2 = Math.Min(0.6f, num + 0.03f);
			float h = 0.04f;
			float num3 = 0.5f - num2 * 0.5f;
			float hHintY = Cfg.HHintY;
			Gfx.Rect(num3, hHintY, num2, h, 0, 0, 0, 200);
			Gfx.Rect(num3, hHintY, 0.004f, h, 200, 40, 30, 255);
			UiText.Draw(_hhText, num3 + 0.015f, hHintY + 0.008f, 0.3f, 255, 255, 255, 255);
		}
	}

	private void KnifeHandTick(int now)
	{
		if (!Cfg.KnifeCut.Enabled || _player == 0 || (now - _knifeHandAt < 15 && now >= _knifeHandAt))
		{
			return;
		}
		_knifeHandAt = now;
		bool flag = false;
		try
		{
			uint num = N.HeldWeapon(_player);
			flag = num != 0 && num != 2725352035u && Cfg.Calibers.ForWeapon(num).Class == Caliber.Knife;
		}
		catch
		{
		}
		if (!flag)
		{
			if (_knifeHeld)
			{
				_knifeHand.Clear();
			}
			_knifeHeld = false;
			return;
		}
		_knifeHeld = true;
		try
		{
			Vector3 vector = N.BoneCoords(_player, 22798);
			if (vector.X != 0f || vector.Y != 0f || vector.Z != 0f)
			{
				_knifeHand.Add(now, vector.X, vector.Y, vector.Z);
			}
		}
		catch
		{
		}
	}

	private KnifeMove KnifeMoveOf(Patient p, BodyPart part, int damager, bool helpless, int now, out string why)
	{
		int value;
		bool killMove = _killMoveAt.TryGetValue(p.Ped, out value) && BlowLedger.KillMoveSkipsBluntGuard(stamped: true, value, now);
		bool havePath = false;
		float forward = 0f;
		float across = 0f;
		if (damager != 0 && damager == _player && _knifeHeld)
		{
			try
			{
				Vector3 vector = ((part == BodyPart.Head || part == BodyPart.Neck) ? N.BoneCoords(p.Ped, 21030) : N.Coords(p.Ped));
				if (part != BodyPart.Head && part != BodyPart.Neck)
				{
					vector = new Vector3(vector.X, vector.Y, vector.Z + 0.25f);
				}
				havePath = _knifeHand.Measure(now, Cfg.KnifeCut.WindowMs, vector.X, vector.Y, vector.Z, out forward, out across);
			}
			catch
			{
				havePath = false;
			}
		}
		return KnifeCut.Classify(Cfg.KnifeCut, killMove, helpless, havePath, forward, across, out why);
	}

	private void FistHandTick(int now)
	{
		if (!Cfg.Fist.Enabled || !Cfg.Fist.UpperEnabled || _player == 0 || (now - _fistHandAt < 12 && now >= _fistHandAt))
		{
			return;
		}
		_fistHandAt = now;
		bool flag = false;
		try
		{
			uint num = N.HeldWeapon(_player);
			flag = num == 0 || num == 2725352035u;
		}
		catch
		{
		}
		if (!flag)
		{
			if (_fistHandsOn)
			{
				_fistRHand.Clear();
				_fistLHand.Clear();
			}
			_fistHandsOn = false;
			return;
		}
		_fistHandsOn = true;
		try
		{
			Vector3 vector = N.BoneCoords(_player, 22798);
			if (vector.X != 0f || vector.Y != 0f || vector.Z != 0f)
			{
				_fistRHand.Add(now, vector.X, vector.Y, vector.Z);
			}
		}
		catch
		{
		}
		try
		{
			Vector3 vector2 = N.BoneCoords(_player, 34606);
			if (vector2.X != 0f || vector2.Y != 0f || vector2.Z != 0f)
			{
				_fistLHand.Add(now, vector2.X, vector2.Y, vector2.Z);
			}
		}
		catch
		{
		}
	}

	private void UpperRead(int damager, bool leftHand, ref FistHit h)
	{
		if (!Cfg.Fist.UpperEnabled || damager == 0 || damager != _player || !_fistHandsOn)
		{
			return;
		}
		try
		{
			if ((leftHand ? _fistLHand : _fistRHand).Rise(Now, Cfg.Fist.UpperWindowMs, out var rise, out var pathLen))
			{
				h.UpperKnown = true;
				h.UpperRiseM = rise;
				h.UpperPathM = pathLen;
			}
		}
		catch
		{
		}
	}

	private void UpperLog(int victim, FistHit fh, FistOutcome fo)
	{
		if (Cfg.Fist.UpperEnabled && fh.HeadOrNeckBone && fh.FistKnown)
		{
			if (FistDaze.IsUppercut(Cfg.Fist, fh, out var why))
			{
				Log.Info("[UPPERCUT] ped " + victim + ": " + why + " | F=" + fo.F.ToString("0.00", CultureInfo.InvariantCulture) + " A=" + fo.A.ToString("0.00", CultureInfo.InvariantCulture) + " knockdown chance " + fo.ChinChance.ToString("0.00", CultureInfo.InvariantCulture) + (fo.UpperKo ? " -> KNOCKED DOWN" : (" -> no, daze " + fo.Daze.ToString("0.0", CultureInfo.InvariantCulture))));
			}
			else if (fh.UpperKnown && fh.UpperRiseM >= 0.1f)
			{
				Log.Info("[UPPERCUT] ped " + victim + ": not an uppercut - " + why);
			}
		}
	}

	private void ControlSample(int now)
	{
		if (now >= _ctrlSampleAt && now - _ctrlSampleAt < 100)
		{
			return;
		}
		_ctrlSampleAt = now;
		if (Cfg.ShopControlGiveUp && _ctrlGate.DeadNative(Cfg.ShopControlGiveUpSamples))
		{
			_ctrlSkipped++;
			if (!_ctrlGaveUp)
			{
				_ctrlGaveUp = true;
				Log.Info("[SHOPUI] IS_PLAYER_CONTROL_ON has read OFF at all " + _ctrlGate.OffSamples + " samples and never ON: the native is dead on this build, no longer asked this session ([Shop] ControlGiveUp=false asks again)");
			}
			return;
		}
		_ctrlCalls++;
		bool flag = true;
		try
		{
			flag = (Cfg.RealControlNative099119 ? PLAYER.IS_PLAYER_CONTROL_ON(N.PlayerId()) : Function.Call<bool>(5315141875575487047uL, new InputArgument[1] { N.PlayerId() }));
		}
		catch
		{
		}
		_ctrlRaw = flag;
		_ctrlGate.Note(now, flag);
	}

	private bool ControlOffTrusted(int now, out string note)
	{
		note = null;
		ControlSample(now);
		if (!Cfg.ShopControlProof)
		{
			return !_ctrlRaw;
		}
		return _ctrlGate.Why(now, enabled: true, pause: false, Cfg.ShopControlDebounceMs, Cfg.ShopControlProofMs, needProof: true, out note) != null;
	}

	private bool OutfitOwnsNow()
	{
		if (!Cfg.ShopStepAside)
		{
			return false;
		}
		object busValue = null;
		try
		{
			busValue = AppDomain.CurrentDomain.GetData("OutfitMod.v1.ShopKeyOwnsN");
		}
		catch
		{
		}
		return ShopNRules.StepAside(enabled: true, busValue, Cfg.ShopMenuKey.Matches(Keys.N, ctrl: false, shift: false, alt: false));
	}

	private void ShopNWatch()
	{
		bool flag = OutfitOwnsNow();
		if (_ownsNKnown && flag == _ownsNPrev)
		{
			return;
		}
		bool num = !_ownsNKnown;
		_ownsNKnown = true;
		_ownsNPrev = flag;
		if (!num || flag)
		{
			if (_shopHere != null)
			{
				Log.Info(ShopNRules.AsideLine(_shopHere.Name, flag));
			}
			else
			{
				Log.Info("[SHOPN] Outfit " + (flag ? "now owns N (away from a counter)" : "no longer owns N"));
			}
		}
	}

	private bool ShopNKeyStandAside(int now)
	{
		if (!OutfitOwnsNow())
		{
			return false;
		}
		if (_shopHere != null && (now - _shopNKeyLogAt >= 2000 || now < _shopNKeyLogAt))
		{
			_shopNKeyLogAt = now;
			Log.Info("[SHOPN] " + ShopMenuKeyLabel() + " pressed at " + _shopHere.Name + ": Outfit owns N - Wounds does not open its own menu (use Outfit's 'Buy medical supplies')");
		}
		return _shopHere != null;
	}

	private string ShopMenuOpenCore(int now)
	{
		string text = ((!_shopOffer) ? (_shopOfferWhyNot ?? "no counter offer") : ShopMenuModel.OwnerBlock(UiLane.Owner, iOpen: false));
		if (text != null)
		{
			return text;
		}
		_shopMenuKinds = (_shopHere.Doctor ? DoctorItemsNow0999() : StoreItems);
		_shopMenuCursor = 0;
		_shopMenuCmdAt = 0;
		_shopMenuCmdLast = null;
		_shopMenuDirty = true;
		_shopMenuRowsAt = 0;
		_shopMenuOpen = true;
		UiLane.Claim("Wounds shop");
		Log.Info("shop menu: opened at " + _shopHere.Name + " (owner None -> Wounds shop), " + _shopMenuKinds.Length + " items, cash " + Dollars(Math.Max(0, Cash())));
		return null;
	}

	internal bool ApiOpenShop(bool allowWait)
	{
		int now = Now;
		try
		{
			if (!Cfg.ShopOpenApi)
			{
				Log.Info("[SHOPN] OpenShop refused: [Shop] OpenShopApi=false");
				return false;
			}
			if (_shopMenuOpen)
			{
				Log.Info("[SHOPN] OpenShop: the buy menu is already open");
				return true;
			}
			if (!Cfg.ShopEnabled || _player == 0 || _shopHere == null)
			{
				Log.Info("[SHOPN] OpenShop refused: not at a doctor / general store counter");
				return false;
			}
			if (!_shopOffer && _shopHideLane && ShopNRules.IsOutfitLane(UiLane.Owner))
			{
				if (!allowWait)
				{
					Log.Info("[SHOPN] OpenShop not opened: '" + UiLane.Owner + "' still holds the keys (command path does not wait)");
					return false;
				}
				_shopOpenPendAt = now;
				Log.Info("[SHOPN] OpenShop at " + _shopHere.Name + ": '" + UiLane.Owner + "' still holds the keys - retrying for up to " + Cfg.ShopOpenRetryMs + " ms");
				return true;
			}
			string text = ShopMenuOpenCore(now);
			if (text != null)
			{
				Log.Info("[SHOPN] OpenShop not opened: " + text);
				return false;
			}
			Log.Info("[SHOPN] OpenShop: buy menu opened at " + _shopHere.Name + " from the bus (not from N" + (OutfitOwnsNow() ? ", Outfit owns N" : "") + ")");
			return true;
		}
		catch (Exception ex)
		{
			Log.Error("[SHOPN] OpenShop: " + ex.Message);
			return false;
		}
	}

	private void ShopOpenPendTick(int now, string hideWhy)
	{
		if (_shopOpenPendAt < 0)
		{
			return;
		}
		if (_shopMenuOpen)
		{
			_shopOpenPendAt = -1;
			return;
		}
		if (!ShopNRules.PendFresh(now, _shopOpenPendAt, Cfg.ShopOpenRetryMs))
		{
			Log.Info("[SHOPN] OpenShop gave up after " + Cfg.ShopOpenRetryMs + " ms: " + (hideWhy ?? ShopMenuModel.OwnerBlock(UiLane.Owner, iOpen: false) ?? "lane still busy"));
			_shopOpenPendAt = -1;
			return;
		}
		if (hideWhy != null)
		{
			if (!_shopHideLane)
			{
				Log.Info("[SHOPN] OpenShop dropped: " + hideWhy);
				_shopOpenPendAt = -1;
			}
			return;
		}
		int num = now - _shopOpenPendAt;
		string text = ShopMenuOpenCore(now);
		_shopOpenPendAt = -1;
		Log.Info((text == null) ? ("[SHOPN] OpenShop: buy menu opened at " + _shopHere.Name + " after " + num + " ms (the Outfit lane let go)") : ("[SHOPN] OpenShop not opened: " + text));
	}

	private bool ApiSellsHere()
	{
		if (Cfg.ShopOpenApi && Cfg.ShopEnabled && _player != 0)
		{
			return _shopHere != null;
		}
		return false;
	}

	private void ShopNPublish(bool on)
	{
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.OpenShop", (on && Cfg.ShopOpenApi) ? ((Func<bool>)(() => ApiOpenShop(allowWait: true))) : null);
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.CrewLootedBody", (on && Cfg.CrewLootMeds) ? new Action<int>(CrewLootedBody099104) : null);
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.SellsHere", (on && Cfg.ShopOpenApi) ? new Func<bool>(ApiSellsHere) : null);
			Log.Info("[SHOPN] " + ((!on) ? "OpenShop / SellsHere withdrawn" : (Cfg.ShopOpenApi ? "published WoundsMod.v1.OpenShop + SellsHere + Command 'openshop'" : "OpenShop API off ([Shop] OpenShopApi=false)")) + "; step aside for Outfit N " + (Cfg.ShopStepAside ? "on" : "off") + ", control proof gate " + (Cfg.ShopControlProof ? ("on (" + Cfg.ShopControlDebounceMs + " ms debounce, " + Cfg.ShopControlProofMs / 1000 + " s proof)") : "off"));
		}
		catch
		{
		}
	}

	private void GunDiagLine(string s)
	{
		if (_gdLines < 700)
		{
			_gdLines++;
			Log.Info("[GUNDIAG] " + s + ((_gdLines == 700) ? "  (line budget used - no more [GUNDIAG] lines this session)" : ""));
		}
	}

	private static bool GdJust(uint ctrl)
	{
		try
		{
			return Function.Call<bool>(10497601588777486455uL, new InputArgument[2] { 0, ctrl });
		}
		catch
		{
			return false;
		}
	}

	private void GunDiagTick(int now)
	{
		if (!Cfg.GunDiag || _player == 0)
		{
			return;
		}
		bool flag = GdJust(CtrlWatch.Pickup) || GdJust(GdLoot) || GdJust(GdLoot2);
		bool bodyNearPlayer = false;
		if (!flag && now - _gdLastScan < 1500 && now >= _gdLastScan)
		{
			return;
		}
		Vector3 b2 = N.Coords(_player);
		List<GdBody> list = new List<GdBody>();
		try
		{
			Ped[] array = World.GetAllPeds() ?? new Ped[0];
			for (int i = 0; i < array.Length; i++)
			{
				int handle = array[i].Handle;
				if (handle == 0 || handle == _player || !N.Exists(handle))
				{
					continue;
				}
				Vector3 vector = N.Coords(handle);
				float num = Dist(vector, b2);
				if (num > 8f)
				{
					continue;
				}
				bool dead = false;
				bool hogtied = false;
				bool flag2 = false;
				bool writhing = false;
				bool carried = false;
				try
				{
					dead = N.IsDead(handle);
				}
				catch
				{
				}
				try
				{
					hogtied = N.IsHogtied(handle);
				}
				catch
				{
				}
				try
				{
					flag2 = N.IsRagdoll(handle);
				}
				catch
				{
				}
				try
				{
					writhing = IsDowned(handle);
				}
				catch
				{
				}
				try
				{
					if (!flag2 && IsOutCold(handle))
					{
						flag2 = true;
					}
				}
				catch
				{
				}
				try
				{
					carried = N.CarriableState(handle) >= 4 && N.CarriableState(handle) <= 7;
				}
				catch
				{
				}
				if (!GunDiagRules.IsBody(dead, hogtied, flag2, writhing))
				{
					continue;
				}
				GdBody gdBody = new GdBody
				{
					Ped = handle,
					D = num,
					P = vector,
					Kind = GunDiagRules.BodyKind(dead, hogtied, flag2, writhing, carried)
				};
				gdBody.Info = SafeHoldInfo(handle);
				try
				{
					gdBody.Group = N.TargetPromptGroup(handle);
					if (gdBody.Group != 0)
					{
						gdBody.Page = N.GroupActivePage(gdBody.Group);
					}
					else
					{
						gdBody.Page = -9;
					}
				}
				catch
				{
					gdBody.Group = -1;
				}
				list.Add(gdBody);
				if (num <= 5f)
				{
					bodyNearPlayer = true;
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("gundiag peds: " + ex.Message);
		}
		if (!GunDiagRules.ShouldScan(enabled: true, flag, bodyNearPlayer, now, _gdLastScan, _gdLines))
		{
			return;
		}
		_gdLastScan = now;
		list.Sort((GdBody a, GdBody b) => a.D.CompareTo(b.D));
		List<GdGun> list2 = new List<GdGun>();
		int num2 = 0;
		float num3 = 99f;
		try
		{
			Prop[] array2 = World.GetAllObjects() ?? new Prop[0];
			for (int i = 0; i < array2.Length; i++)
			{
				int handle2 = array2[i].Handle;
				if (handle2 == 0)
				{
					continue;
				}
				Vector3 vector2;
				try
				{
					vector2 = N.Coords(handle2);
				}
				catch
				{
					continue;
				}
				float num4 = Dist(vector2, b2);
				if (num4 > 5f)
				{
					continue;
				}
				bool flag3 = false;
				bool flag4 = false;
				try
				{
					flag3 = OBJECT.IS_OBJECT_A_PORTABLE_PICKUP(handle2);
				}
				catch
				{
				}
				try
				{
					flag4 = OBJECT.DOES_PICKUP_OBJECT_EXIST(handle2);
				}
				catch
				{
				}
				uint model = 0u;
				try
				{
					model = ENTITY.GET_ENTITY_MODEL(handle2);
				}
				catch
				{
				}
				if (!flag3 && !flag4)
				{
					num2++;
					if (num4 < num3)
					{
						num3 = num4;
					}
					continue;
				}
				GdGun gdGun = new GdGun
				{
					H = handle2,
					Model = model,
					D = num4,
					P = vector2,
					Portable = flag3,
					PickupObj = flag4
				};
				try
				{
					gdGun.Mission = ENTITY.IS_ENTITY_A_MISSION_ENTITY(handle2);
				}
				catch
				{
				}
				try
				{
					gdGun.Attached = ENTITY.IS_ENTITY_ATTACHED(handle2);
				}
				catch
				{
				}
				try
				{
					gdGun.Visible = ENTITY.IS_ENTITY_VISIBLE(handle2);
				}
				catch
				{
				}
				try
				{
					gdGun.Static = ENTITY.IS_ENTITY_STATIC(handle2);
				}
				catch
				{
				}
				foreach (GdBody item in list)
				{
					float num5 = Dist(item.P, vector2);
					if (gdGun.ToBody < 0f || num5 < gdGun.ToBody)
					{
						gdGun.ToBody = num5;
						gdGun.BodyPed = item.Ped;
					}
				}
				list2.Add(gdGun);
			}
		}
		catch (Exception ex2)
		{
			Log.Dbg("gundiag objects: " + ex2.Message);
		}
		list2.Sort((GdGun a, GdGun b) => a.D.CompareTo(b.D));
		int target = 0;
		try
		{
			target = PED.GET_LOOTING_PICKUP_TARGET_ENTITY(_player);
		}
		catch
		{
		}
		List<int> list3 = new List<int>();
		foreach (GdGun item2 in list2)
		{
			list3.Add(item2.H);
		}
		List<int> list4 = new List<int>();
		foreach (GdBody item3 in list)
		{
			list4.Add(item3.Ped);
		}
		string text = GunDiagRules.LootTargetKind(target, list3, list4);
		bool anyBodyOnOrNextToGun = false;
		foreach (GdGun item4 in list2)
		{
			if (GunDiagRules.BodyCloseToGun(item4.ToBody))
			{
				anyBodyOnOrNextToGun = true;
			}
		}
		List<string> list5 = new List<string> { text };
		foreach (GdGun item5 in list2)
		{
			list5.Add("g" + item5.H + "@" + GunDiagRules.Round(item5.P.X) + "," + GunDiagRules.Round(item5.P.Y));
		}
		foreach (GdBody item6 in list)
		{
			list5.Add("b" + item6.Ped + item6.Kind + "@" + GunDiagRules.Round(item6.P.X) + "," + GunDiagRules.Round(item6.P.Y));
		}
		string text2 = GunDiagRules.SceneSig(list5);
		if (!flag && text2 == _gdSceneSig)
		{
			return;
		}
		_gdSceneSig = text2;
		GunDiagLine((flag ? "KEY (pickup/loot pressed)" : "scan") + " me=" + GunDiagRules.Pos(b2.X, b2.Y, b2.Z) + " | " + GunDiagRules.Reading(list2.Count, anyBodyOnOrNextToGun, list.Count, text));
		int num6 = 0;
		foreach (GdGun item7 in list2)
		{
			if (++num6 > 6)
			{
				GunDiagLine("  ... " + (list2.Count - 6) + " more pickup object(s) not listed");
				break;
			}
			GunDiagLine("  gun obj " + item7.H + " model " + GunDiagRules.Hex(item7.Model) + " " + GunDiagRules.Meters(item7.D) + " away | portablePickup=" + (item7.Portable ? 1 : 0) + " pickupObjectExists=" + (item7.PickupObj ? 1 : 0) + " missionEntity=" + (item7.Mission ? 1 : 0) + " attached=" + (item7.Attached ? 1 : 0) + " visible=" + (item7.Visible ? 1 : 0) + " static=" + (item7.Static ? 1 : 0) + " | nearest body: " + ((item7.ToBody < 0f) ? "none" : ("ped " + item7.BodyPed + " " + GunDiagRules.Meters(item7.ToBody) + " = " + GunDiagRules.Relation(item7.ToBody))));
		}
		num6 = 0;
		foreach (GdBody item8 in list)
		{
			if (++num6 > 4)
			{
				GunDiagLine("  ... " + (list.Count - 4) + " more body(ies) not listed");
				break;
			}
			string text3 = "";
			try
			{
				if (Patients.TryGetValue(item8.Ped, out var value))
				{
					text3 = " | Wounds state=" + value.State.ToString() + " pinnedByWounds=" + (value.PinnedByUs ? "yes" : "no");
				}
			}
			catch
			{
			}
			string text4 = "";
			try
			{
				Vector3 vector3 = PED.GET_DEAD_PED_PICKUP_COORDS(item8.Ped, 0f, 0f);
				text4 = " | deadPedPickupCoords=" + GunDiagRules.Pos(vector3.X, vector3.Y, vector3.Z);
			}
			catch
			{
			}
			GunDiagLine("  body ped " + item8.Ped + " " + item8.Kind + " " + GunDiagRules.Meters(item8.D) + " | " + item8.Info + " | ownPromptGroup=" + item8.Group + " activePage=" + item8.Page + text3 + text4);
		}
		GunDiagLine("  prompts: " + GunDiagPromptState());
	}

	private string SafeHoldInfo(int ped)
	{
		try
		{
			return HoldInfo(ped);
		}
		catch
		{
			return "hold info n/a";
		}
	}

	private string GunDiagPromptState()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Wounds H hint=" + ((_hhPed != 0) ? ("ON ped " + _hhPed + (_hhDead ? " (dead)" : "")) : "off") + ", treat menu=" + (_menuOpen ? "open" : "closed") + ", shop menu=" + (_shopMenuOpen ? "open" : "closed"));
		stringBuilder.Append(" | our mods disabled in the last 500 ms: " + RecentDisables(500));
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("KATHETO.PromptCtrls.v1") is Dictionary<uint, int> dictionary))
			{
				stringBuilder.Append(" | in-use registry: none");
			}
			else
			{
				List<string> list = new List<string>();
				int tickCount = Environment.TickCount;
				lock (dictionary)
				{
					foreach (KeyValuePair<uint, int> item in dictionary)
					{
						int num = tickCount - item.Value;
						if (num >= 0 && num <= 1000)
						{
							list.Add(CtrlName(item.Key) + " " + num + "ms");
						}
					}
				}
				stringBuilder.Append(" | controls our prompts marked in use (<=1 s): " + ((list.Count == 0) ? "none" : string.Join(", ", list.ToArray())));
			}
		}
		catch
		{
			stringBuilder.Append(" | in-use registry n/a");
		}
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("KATHETO.BodyStack.v1") is IDictionary dictionary2))
			{
				stringBuilder.Append(" | body stack: none");
			}
			else
			{
				List<string> list2 = new List<string>();
				lock (dictionary2)
				{
					foreach (DictionaryEntry item2 in dictionary2)
					{
						list2.Add(item2.Key?.ToString() + "=" + item2.Value);
					}
				}
				stringBuilder.Append(" | shared body stack: " + string.Join(", ", list2.ToArray()));
			}
		}
		catch
		{
			stringBuilder.Append(" | body stack n/a");
		}
		return stringBuilder.ToString();
	}

	private bool FallHandledRecently(int ped)
	{
		if (Cfg.Falls == null || !Cfg.Falls.Enabled)
		{
			return false;
		}
		if (_fallLandAt.TryGetValue(ped, out var value) && Now - value >= 0)
		{
			return Now - value < 1500;
		}
		return false;
	}

	private void FallTick(int now)
	{
		FallTuning falls = Cfg.Falls;
		if (falls == null || !falls.Enabled || _player == 0)
		{
			return;
		}
		if (now - _fallScanAt >= 250 || now < _fallScanAt)
		{
			_fallScanAt = now;
			_fallCands.Clear();
			if (falls.Npcs && Cfg.AffectNpcs && falls.MaxNpcs > 0)
			{
				Vector3 b = N.Coords(_player);
				try
				{
					Ped[] array = World.GetAllPeds() ?? new Ped[0];
					for (int i = 0; i < array.Length; i++)
					{
						int handle = array[i].Handle;
						if (handle != 0 && handle != _player && N.Exists(handle) && N.IsHuman(handle) && !(Dist(N.Coords(handle), b) > falls.NpcRadiusM))
						{
							_fallCands.Add(handle);
							if (_fallCands.Count >= falls.MaxNpcs)
							{
								break;
							}
						}
					}
				}
				catch
				{
				}
			}
			if (_fallWatch.Count > 0)
			{
				List<int> list = new List<int>();
				foreach (int key in _fallWatch.Keys)
				{
					if (key != _player && !_fallCands.Contains(key))
					{
						list.Add(key);
					}
				}
				foreach (int item in list)
				{
					_fallWatch.Remove(item);
				}
			}
		}
		FallFeed(_player, now, falls, isPlayer: true);
		foreach (int fallCand in _fallCands)
		{
			FallFeed(fallCand, now, falls, isPlayer: false);
		}
		for (int num = _fallPending.Count - 1; num >= 0; num--)
		{
			FallPending fallPending = _fallPending[num];
			if (now - fallPending.At >= 250 || now < fallPending.At)
			{
				_fallPending.RemoveAt(num);
				try
				{
					FallApply(fallPending, now, falls);
				}
				catch (Exception ex)
				{
					Log.Dbg("fall apply: " + ex.Message);
				}
			}
		}
	}

	private int _fallVault099111;

	private void FallFeed(int ped, int now, FallTuning t, bool isPlayer)
	{
		if (!N.Exists(ped))
		{
			return;
		}
		if (!_fallWatch.TryGetValue(ped, out var value))
		{
			value = new FallRules.Watch();
			_fallWatch[ped] = value;
		}
		Vector3 vector = N.Coords(ped);
		bool flag = false;
		try
		{
			flag = N.IsDead(ped) || N.IsOnMount(ped) || N.IsInVehicle(ped) || N.IsSwimming(ped);
		}
		catch
		{
			flag = true;
		}
		if (flag)
		{
			value.Reset(vector.X, vector.Y, vector.Z, now);
			return;
		}
		if (isPlayer && Cfg.FallVaultSafe099111)
		{
			try
			{
				if (PED.IS_PED_VAULTING(ped) || PED.IS_PED_CLIMBING(ped))
				{
					_fallVault099111 = now;
				}
			}
			catch
			{
			}
		}
		float num = value.Feed(vector.X, vector.Y, vector.Z, now, t);
		if (value.PhantomSpeed > 0f)
		{
			FallPhantom09976(ped, isPlayer, value);
		}
		if (value.Air)
		{
			try
			{
				float foot = Math.Min(N.BoneCoords(ped, 45454).Z, N.BoneCoords(ped, 33646).Z);
				float hand = Math.Min(N.BoneCoords(ped, 34606).Z, N.BoneCoords(ped, 22798).Z);
				float shoulder = Math.Min(N.BoneCoords(ped, 30226).Z, N.BoneCoords(ped, 54802).Z);
				value.SetBones(foot, N.BoneCoords(ped, 56200).Z, N.BoneCoords(ped, 21030).Z, hand, shoulder);
			}
			catch
			{
			}
		}
		if (num < 0f)
		{
			return;
		}
		// 0.9.9.111 (Mike 12 Dec 21:45: "i keep getting fucking leg bruises from jumping over fucking fences"): 21:39:36 and
		// 21:45:20 read as 8.2-8.3 m/s landings ("~3.4 m drop") and bruised an ankle - the speed comes from frame-to-frame height
		// changes, and a vault's animation plus your run speed fakes a big fall. For you: no fall wound when you came off a vault or
		// climb in the last 2 s, or when the real height you dropped is under FallMinRealDrop (2.0 m). Real falls still hurt.
		// NPCs unchanged. Kill: Wounds.ini [Realism] FallVaultSafe=false.
		if (isPlayer && Cfg.FallVaultSafe099111)
		{
			float realDrop = (float.IsNaN(value.StartZ) ? 99f : (value.StartZ - vector.Z));
			bool vaulted = _fallVault099111 != 0 && now - _fallVault099111 < 2000;
			if (vaulted || realDrop < Cfg.FallMinRealDrop099111)
			{
				Log.Info("[FALL] PLAYER landed " + num.ToString("0.0") + " m/s but " + (vaulted ? "came off a vault / climb" : ("the real drop was only " + realDrop.ToString("0.0") + " m")) + " - no wound (0.9.9.111)");
				return;
			}
		}
		if (FallRules.Index(num, t) <= 0f)
		{
			Log.Dbg("[FALL] " + (isPlayer ? "PLAYER" : ("ped " + ped)) + " landed at " + num.ToString("0.0") + " m/s - nothing");
			return;
		}
		_fallLandAt[ped] = now;
		if (_fallLandAt.Count > 64)
		{
			_fallLandAt.Clear();
		}
		FallZone zone = value.FirstContact();
		_fallPending.Add(new FallPending
		{
			Ped = ped,
			V = num,
			Zone = zone,
			Drop = FallRules.HeightFor(num),
			At = now
		});
	}

	private void FallApply(FallPending p, int now, FallTuning t)
	{
		int ped = p.Ped;
		bool flag = ped == _player;
		string text = (flag ? "PLAYER" : ("ped " + ped));
		if (!N.Exists(ped) || (flag ? (!Cfg.AffectPlayer) : (!Cfg.AffectNpcs)))
		{
			return;
		}
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		try
		{
			flag2 = N.IsDead(ped);
		}
		catch
		{
		}
		try
		{
			flag3 = !flag && IsOutCold(ped);
		}
		catch
		{
		}
		try
		{
			flag4 = N.IsSwimming(ped);
		}
		catch
		{
		}
		if (flag2 || flag3 || flag4)
		{
			Log.Info("[FALL] " + text + " landed " + p.V.ToString("0.0") + " m/s (~" + p.Drop.ToString("0.0") + " m) - skipped (" + (flag2 ? "dead" : (flag3 ? "knocked out" : "water")) + ")");
			return;
		}
		_fallLeft = !_fallLeft;
		List<FallInjury> list = FallRules.Evaluate(p.V, p.Zone, _fallLeft, t, () => _orgRng.NextDouble());
		if (list.Count == 0)
		{
			return;
		}
		Patients.TryGetValue(ped, out var value);
		if (value == null)
		{
			value = Track(ped, flag);
		}
		if (value == null)
		{
			return;
		}
		value.LastHitMs = now;
		List<string> list2 = new List<string>();
		foreach (FallInjury item in list)
		{
			Wound wound = value.AddWound(item.Type, item.Part, now);
			if (item.Type == WoundType.Fracture)
			{
				wound.Bone = item.Bone;
				wound.Shattered = wound.Shattered || item.Severity >= 2f;
			}
			else if (item.Type == WoundType.Flesh || item.Type == WoundType.Bruise)
			{
				wound.Severity = Math.Max(wound.Severity, item.Severity);
			}
			if (item.Type == WoundType.Concussion)
			{
				try
				{
					NoteHeadImpact(ped, "fall " + p.V.ToString("0.0") + " m/s");
				}
				catch
				{
				}
			}
			list2.Add(item.Label);
		}
		string text2 = string.Join(", ", list2);
		Log.Info("[FALL] " + text + " landed " + p.V.ToString("0.0") + " m/s (~" + p.Drop.ToString("0.0") + " m drop), " + p.Zone.ToString().ToLowerInvariant() + " first, energy " + FallRules.Index(p.V, t).ToString("0.00") + " -> " + text2);
		if (flag)
		{
			_hudUntil = now + (int)(Cfg.WoundNotifySeconds * 1000f);
			Hint("Hard landing: " + text2);
		}
	}

	private static bool DragLassoed(int ped)
	{
		try
		{
			return PED.IS_PED_LASSOED(ped);
		}
		catch
		{
			return false;
		}
	}

	private static int DragLassoer(int ped)
	{
		try
		{
			return PED._GET_LASSOER_OF_PED(ped);
		}
		catch
		{
			return 0;
		}
	}

	private void DragTick(int now)
	{
		DragTuning drag = Cfg.Drag;
		if (drag == null || !drag.Enabled || _player == 0)
		{
			return;
		}
		if (now - _dragScanAt >= 250 || now < _dragScanAt)
		{
			_dragScanAt = now;
			_dragCands.Clear();
			if (drag.Npcs && Cfg.AffectNpcs && drag.MaxNpcs > 0)
			{
				Vector3 b = N.Coords(_player);
				try
				{
					Ped[] array = World.GetAllPeds() ?? new Ped[0];
					for (int i = 0; i < array.Length; i++)
					{
						int handle = array[i].Handle;
						if (handle == 0 || handle == _player || !N.Exists(handle) || !N.IsHuman(handle) || Dist(N.Coords(handle), b) > drag.NpcRadiusM)
						{
							continue;
						}
						bool flag = false;
						try
						{
							flag = N.IsRagdoll(handle) || N.IsHogtied(handle);
						}
						catch
						{
						}
						if (flag || _dragWatch.ContainsKey(handle))
						{
							_dragCands.Add(handle);
							if (_dragCands.Count >= drag.MaxNpcs)
							{
								break;
							}
						}
					}
				}
				catch
				{
				}
			}
			if (_dragWatch.Count > 0)
			{
				List<int> list = new List<int>();
				foreach (int key in _dragWatch.Keys)
				{
					if (key != _player && !_dragCands.Contains(key))
					{
						list.Add(key);
					}
				}
				foreach (int item in list)
				{
					DragEnd(item, _dragWatch[item], lostSight: true);
					_dragWatch.Remove(item);
				}
			}
		}
		DragFeed(_player, now, drag);
		foreach (int dragCand in _dragCands)
		{
			DragFeed(dragCand, now, drag);
		}
	}

	private void DragFeed(int ped, int now, DragTuning t)
	{
		if (!N.Exists(ped))
		{
			return;
		}
		bool flag = ped == _player;
		if (!_dragWatch.TryGetValue(ped, out var value))
		{
			value = new DragRules.Watch();
			_dragWatch[ped] = value;
		}
		Vector3 vector = N.Coords(ped);
		bool flag2 = DragLassoed(ped);
		bool flag3 = false;
		bool flag4 = false;
		bool carried = false;
		bool attached = false;
		bool mounted = false;
		bool vehicle = false;
		bool water = false;
		bool dead = false;
		bool ko = false;
		bool airborne = false;
		try
		{
			flag3 = N.IsRagdoll(ped);
		}
		catch
		{
		}
		try
		{
			flag4 = N.IsHogtied(ped);
		}
		catch
		{
		}
		bool flag5 = flag3 || flag4;
		if (flag5)
		{
			try
			{
				dead = N.IsDead(ped);
			}
			catch
			{
			}
			try
			{
				ko = !flag && IsOutCold(ped);
			}
			catch
			{
			}
			try
			{
				int num = N.CarriableState(ped);
				carried = num >= 4 && num <= 7;
			}
			catch
			{
			}
			try
			{
				attached = ENTITY.IS_ENTITY_ATTACHED(ped);
			}
			catch
			{
			}
			try
			{
				mounted = N.IsOnMount(ped);
			}
			catch
			{
			}
			try
			{
				vehicle = N.IsInVehicle(ped);
			}
			catch
			{
			}
			try
			{
				water = N.IsSwimming(ped);
			}
			catch
			{
			}
			try
			{
				if (_fallWatch.TryGetValue(ped, out var value2) && value2.Air)
				{
					airborne = true;
				}
			}
			catch
			{
			}
		}
		bool canDrag = DragRules.CanBeDragged(flag5, airborne, carried, attached, mounted, vehicle, water, dead, ko);
		bool dragging = value.Dragging;
		float speed;
		int num2 = value.Feed(vector.X, vector.Y, now, canDrag, t, out speed);
		if (!dragging && value.Dragging)
		{
			int num3 = (flag2 ? DragLassoer(ped) : 0);
			bool flag6 = false;
			try
			{
				flag6 = num3 != 0 && N.Exists(num3) && N.IsOnMount(num3);
			}
			catch
			{
			}
			string text = ((!flag2) ? (flag4 ? "tied and dragged" : "sliding on the ground") : (flag6 ? "lassoed behind a horse" : "lassoed"));
			if (num3 == _player)
			{
				text += " (by you)";
			}
			_dragWhy[ped] = text;
			_dragHurt[ped] = new List<string>();
			Log.Info("[DRAG] " + (flag ? "PLAYER" : ("ped " + ped)) + " is being dragged: " + text + ", " + speed.ToString("0.0") + " m/s");
		}
		if (value.Ended)
		{
			value.Ended = false;
			DragEnd(ped, value, lostSight: false);
		}
		if (num2 <= 0 || (flag ? (!Cfg.AffectPlayer) : (!Cfg.AffectNpcs)))
		{
			return;
		}
		Patients.TryGetValue(ped, out var value3);
		if (value3 == null)
		{
			value3 = Track(ped, flag);
		}
		if (value3 == null)
		{
			return;
		}
		value3.LastHitMs = now;
		for (int i = 0; i < num2; i++)
		{
			int step = value.Steps - num2 + i + 1;
			foreach (DragRules.Step item in DragRules.StepInjuries(step, speed, t, () => _orgRng.NextDouble()))
			{
				Wound wound;
				if (item.Type == WoundType.Flesh)
				{
					wound = null;
					foreach (Wound wound2 in value3.Wounds)
					{
						if (wound2.Type == WoundType.Flesh && wound2.Part == item.Part && wound2.Caliber == "road rash (dragged)")
						{
							wound = wound2;
							break;
						}
					}
					if (wound == null)
					{
						wound = value3.AddWound(item.Type, item.Part, now);
						wound.Caliber = "road rash (dragged)";
						wound.Severity = item.Severity;
					}
					else
					{
						wound.Hits++;
						wound.Severity = Math.Min(t.MaxScrapeSeverity, wound.Severity + item.Severity);
						wound.Bandaged = false;
					}
				}
				else
				{
					wound = value3.AddWound(item.Type, item.Part, now);
				}
				if (item.Type == WoundType.Fracture)
				{
					if (item.Bone.Length > 0)
					{
						wound.Bone = item.Bone;
					}
				}
				else if (item.Type == WoundType.Concussion)
				{
					try
					{
						NoteHeadImpact(ped, "dragged " + speed.ToString("0.0") + " m/s");
					}
					catch
					{
					}
				}
				if (_dragHurt.TryGetValue(ped, out var value4) && !value4.Contains(item.Label))
				{
					value4.Add(item.Label);
				}
				Log.Info("[DRAG] " + (flag ? "PLAYER" : ("ped " + ped)) + " step " + step + " at " + speed.ToString("0.0") + " m/s, " + value.Dist.ToString("0") + " m so far: " + item.Label);
			}
		}
		if (flag)
		{
			_hudUntil = now + (int)(Cfg.WoundNotifySeconds * 1000f);
			Hint("Dragged: " + (_dragHurt.TryGetValue(ped, out var value5) ? string.Join(", ", value5) : "scrapes"));
		}
	}

	private void DragEnd(int ped, DragRules.Watch w, bool lostSight)
	{
		if (!w.Ended && !w.Dragging)
		{
			_dragWhy.Remove(ped);
			_dragHurt.Remove(ped);
			return;
		}
		float num = (w.Ended ? w.EndDist : w.Dist);
		float num2 = (w.Ended ? w.EndTop : w.TopSpeed);
		int num3 = (w.Ended ? w.EndSteps : w.Steps);
		w.Ended = false;
		_dragWhy.TryGetValue(ped, out var value);
		_dragHurt.TryGetValue(ped, out var value2);
		Log.Info("[DRAG] " + ((ped == _player) ? "PLAYER" : ("ped " + ped)) + " drag over" + (lostSight ? " (out of range)" : "") + ": " + (value ?? "dragged") + ", " + num.ToString("0") + " m, top " + num2.ToString("0.0") + " m/s, " + num3 + " scrape step(s)" + ((value2 != null && value2.Count > 0) ? (" -> " + string.Join(", ", value2)) : ""));
		_dragWhy.Remove(ped);
		_dragHurt.Remove(ped);
	}

	private void CardCloseKey(int now)
	{
		_ccLastKey = now;
	}

	private bool CardCloseTick(int now)
	{
		if (!Cfg.CardClose)
		{
			return false;
		}
		Vector3 vector = N.Coords(_player);
		if (_ccOpenAt == 0)
		{
			_ccOpenAt = now;
			_ccLastKey = now;
			_ccPos = vector;
			return false;
		}
		if (_action != null)
		{
			_ccLastKey = now;
			return false;
		}
		float movedM = Dist(vector, _ccPos);
		int num = now - _ccLastKey;
		if (num < 0)
		{
			_ccLastKey = now;
			num = 0;
		}
		string text = CardCloseRules.Reason(Cfg.CardClose, _action != null, movedM, num, Cfg.CardCloseDistance, Cfg.CardAutoCloseSeconds * 1000);
		if (text == null)
		{
			return false;
		}
		Log.Info("hmenu: card closed - " + text + " (0.9.9.25)");
		CloseMenu();
		PHideAll();
		return true;
	}

	private void GunClearTick(int now)
	{
		if (!Cfg.GunClear || _player == 0 || (now - _gcLastScan < 750 && now >= _gcLastScan))
		{
			return;
		}
		_gcLastScan = now;
		Vector3 b = N.Coords(_player);
		List<Vector3> list = new List<Vector3>();
		List<int> list2 = new List<int>();
		Ped[] array = World.GetAllPeds() ?? new Ped[0];
		for (int i = 0; i < array.Length; i++)
		{
			int handle = array[i].Handle;
			if (handle == 0 || handle == _player || !N.Exists(handle))
			{
				continue;
			}
			Vector3 vector = N.Coords(handle);
			if (Dist(vector, b) > Cfg.GunClearNearYouM + 3f)
			{
				continue;
			}
			bool dead = false;
			bool hogtied = false;
			bool flag = false;
			bool writhing = false;
			bool flag2 = false;
			try
			{
				dead = N.IsDead(handle);
			}
			catch
			{
			}
			try
			{
				hogtied = N.IsHogtied(handle);
			}
			catch
			{
			}
			try
			{
				flag = N.IsRagdoll(handle);
			}
			catch
			{
			}
			try
			{
				writhing = IsDowned(handle);
			}
			catch
			{
			}
			try
			{
				if (!flag && IsOutCold(handle))
				{
					flag = true;
				}
			}
			catch
			{
			}
			try
			{
				flag2 = N.CarriableState(handle) >= 4 && N.CarriableState(handle) <= 7;
			}
			catch
			{
			}
			if (!flag2 && GunDiagRules.IsBody(dead, hogtied, flag, writhing))
			{
				list.Add(vector);
				list2.Add(handle);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Prop[] array2 = World.GetAllObjects() ?? new Prop[0];
		for (int i = 0; i < array2.Length; i++)
		{
			int handle2 = array2[i].Handle;
			if (handle2 == 0 || _gcMoved.Contains(handle2))
			{
				continue;
			}
			Vector3 vector2;
			try
			{
				vector2 = N.Coords(handle2);
			}
			catch
			{
				continue;
			}
			float num = Dist(vector2, b);
			if (num > Cfg.GunClearNearYouM)
			{
				continue;
			}
			bool flag3 = false;
			try
			{
				flag3 = OBJECT.IS_OBJECT_A_PORTABLE_PICKUP(handle2) || OBJECT.DOES_PICKUP_OBJECT_EXIST(handle2);
			}
			catch
			{
			}
			if (!flag3)
			{
				continue;
			}
			bool flag4 = false;
			try
			{
				flag4 = ENTITY.IS_ENTITY_ATTACHED(handle2);
			}
			catch
			{
				flag4 = true;
			}
			int index = -1;
			float num2 = -1f;
			for (int j = 0; j < list.Count; j++)
			{
				float num3 = Dist(list[j], vector2);
				if (num2 < 0f || num3 < num2)
				{
					num2 = num3;
					index = j;
				}
			}
			if (!GunClearRules.ShouldMove(isPickup: true, flag4, alreadyMoved: false, num2, num, Cfg.GunClearOnGunM, Cfg.GunClearNearYouM))
			{
				continue;
			}
			(float, float) tuple = GunClearRules.Target(list[index].X, list[index].Y, vector2.X, vector2.Y, b.X, b.Y, Cfg.GunClearToM);
			_gcMoved.Add(handle2);
			if (_gcMoved.Count > 400)
			{
				_gcMoved.Clear();
			}
			try
			{
				ENTITY.SET_ENTITY_COORDS_NO_OFFSET(handle2, tuple.Item1, tuple.Item2, vector2.Z + 0.15f, xAxis: false, yAxis: false, zAxis: false);
				try
				{
					OBJECT.PLACE_OBJECT_ON_GROUND_PROPERLY(handle2, p1: false);
				}
				catch
				{
				}
				Log.Info("[GUNCLEAR] gun obj " + handle2 + " was " + num2.ToString("0.00") + " m from body ped " + list2[index] + " - slid out to " + Cfg.GunClearToM.ToString("0.0") + " m so the game offers its pickup (body untouched)");
			}
			catch (Exception ex)
			{
				Log.Dbg("gunclear move: " + ex.Message);
			}
		}
	}

	private void QueueVanillaExits(int ped, List<HitResult> results, CaliberProfile prof)
	{
		if (!Cfg.VanillaExitHoles || results == null || results.Count == 0 || HolesRepaint)
		{
			return;
		}
		bool pellets = prof != null && prof.Pellets > 1;
		bool aliveAtHit = false;
		try
		{
			aliveAtHit = N.Exists(ped) && !N.IsDead(ped);
		}
		catch
		{
		}
		foreach (HitResult result in results)
		{
			if (result != null && result.Part != 0 && ExitHoleRules.Wants(vanillaMode: true, enabled: true, result.Lodged, result.Exit, pellets, aliveAtHit))
			{
				int zone = HoleZone(result.Part);
				ExitHoleRules.Place(zone, result.Entry, result.Lat, result.H, out var u, out var v, out var rot);
				if (_exitPending.Count >= 64)
				{
					_exitPending.RemoveAt(0);
				}
				_exitPending.Add((ped, new Hole
				{
					Zone = zone,
					U = u,
					V = v,
					Rot = rot,
					Scale = Cfg.ExitHoleScale,
					Name = Cfg.ExitHoleName
				}, Now + Cfg.HoleRepaintDelayMs));
			}
		}
	}

	private void ExitHoleTick(int now)
	{
		if (_exitPending.Count == 0)
		{
			return;
		}
		for (int num = _exitPending.Count - 1; num >= 0; num--)
		{
			(int, Hole, int) tuple = _exitPending[num];
			if (now >= tuple.Item3)
			{
				_exitPending.RemoveAt(num);
				try
				{
					if (N.Exists(tuple.Item1))
					{
						PaintHole(tuple.Item1, tuple.Item2);
						Log.Info("holes: vanilla mode exit hole on ped " + tuple.Item1 + " zone " + tuple.Item2.Zone + " '" + tuple.Item2.Name + "' x" + tuple.Item2.Scale.ToString("0.00"));
					}
				}
				catch (Exception ex)
				{
					Log.Error("exit hole: " + ex.Message);
				}
			}
		}
	}

	private float ShockEff(Patient p)
	{
		return p.Blood + p.StimMaskLoss + TonicShockMask();
	}

	private bool ShockWalk(Patient p)
	{
		if (PlayerShock(p))
		{
			return LowBloodRules.ShockCap(ShockEff(p), R.ShockBlood, Cfg.LowBloodRunCapBlood, Cfg.LowBloodRunSoft) == 1;
		}
		return false;
	}

	private bool ShockJog(Patient p)
	{
		if (PlayerShock(p))
		{
			return LowBloodRules.ShockCap(ShockEff(p), R.ShockBlood, Cfg.LowBloodRunCapBlood, Cfg.LowBloodRunSoft) == 2;
		}
		return false;
	}

	private bool ShockVision(Patient p)
	{
		if (PlayerShock(p))
		{
			return LowBloodRules.Vision(ShockEff(p), R.ShockBlood, Cfg.LowBloodVisionBlood, Cfg.LowBloodVisionSoft);
		}
		return false;
	}

	private void WakePlayerSick(Patient p, string cause)
	{
		if (p == null || !p.IsPlayer)
		{
			return;
		}
		try
		{
			ClampSkipSickClocks(p);
		}
		catch
		{
		}
		int num = 0;
		try
		{
			num = ((p.Ped != 0) ? p.Ped : _player);
		}
		catch
		{
			num = _player;
		}
		try
		{
			if (num != 0 && N.Exists(num) && !N.IsDead(num))
			{
				int maxHp = 100;
				try
				{
					maxHp = Math.Max(10, N.MaxHealth(num));
				}
				catch
				{
				}
				int num2 = SkipSickRules.SickHealth(maxHp);
				N.SetHealth(num, num2, 0);
				_lastPlayerHp = num2;
				try
				{
					if (_snap.TryGetValue(num, out var value))
					{
						value.Hp = num2;
						_snap[num] = value;
					}
				}
				catch
				{
				}
				SetSickCores(num);
			}
		}
		catch (Exception ex)
		{
			Log.Error("skip-sick cores/hp: " + ex.Message);
		}
		string msg = SkipSickRules.SickMessage(cause);
		Log.Info("BUG-022 skip: player woke SICK (SkipNoPlayerDeath) cause=" + cause + " clocks clamped just short of lethal, cores low - still needs a doctor");
		Hint(msg);
	}

	private void ClampSkipSickClocks(Patient p)
	{
		if (p?.Wounds == null)
		{
			return;
		}
		Rules rules = RulesFor(p);
		foreach (Wound wound in p.Wounds)
		{
			if (wound != null)
			{
				WoundRule woundRule = rules.R(wound.Type);
				if (woundRule.DeathGameHours > 0f && (!rules.GutStabilizeCures || !wound.Stabilized))
				{
					wound.GameMin = SkipSickRules.ClampClock(wound.GameMin, woundRule.DeathGameHours * 60f);
				}
				if (rules.InfectionKills && wound.Infected && !wound.Disinfected)
				{
					wound.InfectedGameMin = SkipSickRules.ClampClock(wound.InfectedGameMin, rules.InfectionLethalGameHours * 60f);
				}
			}
		}
	}

	private static void SetSickCores(int ped)
	{
		int value = 8;
		try
		{
			ATTRIBUTE._SET_ATTRIBUTE_CORE_VALUE(ped, 0, value);
		}
		catch
		{
		}
		try
		{
			ATTRIBUTE._SET_ATTRIBUTE_CORE_VALUE(ped, 1, value);
		}
		catch
		{
		}
	}

	private void NotHurtToast()
	{
		if (!NotHurtRule.Enabled || _hmPick == null || _hmPick.AimedOrLocked == null)
		{
			return;
		}
		try
		{
			int num = _hmPick.AimedOrLocked();
			if (num != 0)
			{
				bool flag = N.Exists(num);
				bool flag2 = flag && N.IsDead(num);
				float dist = (flag ? Dist(N.Coords(num), N.Coords(_player)) : (-1f));
				if (NotHurtRule.Say(on: true, num, _player, flag, flag2, flag && !flag2 && HmQualifies(num), dist, Cfg.MenuRangeM))
				{
					Hint("He's not hurt.");
					Log.Info("hmenu: hold H on healthy ped " + num + " (" + dist.ToString("0.0") + " m) - toast He's not hurt (0.9.9.33)");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("hmenu not-hurt: " + ex.Message);
		}
	}

	private void DisarmDropTick(int now)
	{
		if (!DisarmDropRule.Enabled || _player == 0 || (now - _ddAt < 120 && now >= _ddAt))
		{
			return;
		}
		_ddAt = now;
		bool flag = false;
		try
		{
			flag = N.InMelee(_player);
		}
		catch
		{
		}
		if (!flag && _dd.Count == 0)
		{
			return;
		}
		Vector3 b = N.Coords(_player);
		if (flag)
		{
			try
			{
				Ped[] allPeds = World.GetAllPeds();
				for (int i = 0; i < allPeds.Length; i++)
				{
					int handle = allPeds[i].Handle;
					if (handle == 0 || handle == _player || !N.Exists(handle) || N.IsDead(handle) || Dist(N.Coords(handle), b) > DisarmDropRule.WatchM)
					{
						continue;
					}
					uint num = 0u;
					try
					{
						num = N.HeldWeapon(handle);
					}
					catch
					{
					}
					DdSeen value2;
					if (DisarmDropRule.IsGunHash(num, SafeMelee(num), SafeProj(num)))
					{
						if (!_dd.TryGetValue(handle, out var value))
						{
							value = new DdSeen();
							_dd[handle] = value;
						}
						value.Gun = num;
						value.SeenAt = now;
						value.EmptyAt = 0;
						try
						{
							value.YouHad = WEAPON.HAS_PED_GOT_WEAPON(_player, num, 0, p3: false);
						}
						catch
						{
							value.YouHad = true;
						}
					}
					else if (_dd.TryGetValue(handle, out value2) && value2.EmptyAt == 0 && now - value2.SeenAt <= DisarmDropRule.WindowMs)
					{
						value2.EmptyAt = now;
					}
				}
			}
			catch
			{
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DdSeen> item in _dd)
		{
			int key = item.Key;
			DdSeen value3 = item.Value;
			if (value3.EmptyAt == 0)
			{
				if (now - value3.SeenAt > 4000 || now < value3.SeenAt)
				{
					list.Add(key);
				}
				continue;
			}
			bool flag2 = N.Exists(key);
			bool flag3 = flag2 && !N.IsDead(key);
			bool awake = flag3;
			if (flag3)
			{
				try
				{
					awake = !IsOutCold(key) && !IsDowned(key) && !PED.IS_PED_RAGDOLL(key);
				}
				catch
				{
					awake = false;
				}
			}
			bool stillOwns = false;
			try
			{
				stillOwns = flag2 && WEAPON.HAS_PED_GOT_WEAPON(key, value3.Gun, 0, p3: false);
			}
			catch
			{
			}
			bool flag4 = false;
			try
			{
				flag4 = !value3.YouHad && WEAPON.HAS_PED_GOT_WEAPON(_player, value3.Gun, 0, p3: false);
			}
			catch
			{
			}
			int num2 = DisarmDropRule.Decide(on: true, now - value3.EmptyAt, stillOwns, flag4, flag3, awake);
			if (num2 == 0)
			{
				continue;
			}
			list.Add(key);
			switch (num2)
			{
			case 2:
				Log.Info("[DISARMDROP] ped " + key + " gun 0x" + value3.Gun.ToString("X8") + ": nothing to do (" + (flag4 ? "you got it" : "it left him already") + ")");
				continue;
			case 3:
				Log.Info("[DISARMDROP] ped " + key + " gun 0x" + value3.Gun.ToString("X8") + " still on him but he is " + (flag3 ? "down / out cold" : "dead") + " - hands off (loot him the vanilla way)");
				continue;
			}
			int num3 = 0;
			try
			{
				num3 = Math.Max(0, WEAPON.GET_AMMO_IN_PED_WEAPON(key, value3.Gun));
			}
			catch
			{
			}
			try
			{
				Function.Call(2344713528402755814uL, key, value3.Gun, 0f, 0.6f, 0f, num3);
			}
			catch (Exception ex)
			{
				Log.Error("[DISARMDROP] drop: " + ex.Message);
			}
			bool flag5 = true;
			try
			{
				flag5 = !WEAPON.HAS_PED_GOT_WEAPON(key, value3.Gun, 0, p3: false);
			}
			catch
			{
			}
			Log.Info("[DISARMDROP] ped " + key + " was disarmed in a fist fight and kept gun 0x" + value3.Gun.ToString("X8") + " in his pocket - dropped it as a ground pickup with " + num3 + " rounds -> " + (flag5 ? "on the ground" : "STILL ON HIM (the game refused)"));
		}
		foreach (int item2 in list)
		{
			_dd.Remove(item2);
		}
		if (_dd.Count > 64)
		{
			_dd.Clear();
		}
	}

	private static bool SafeMelee(uint w)
	{
		try
		{
			return N.IsMeleeWeapon(w);
		}
		catch
		{
			return true;
		}
	}

	private static bool SafeProj(uint w)
	{
		try
		{
			return N.IsProjectileWeapon(w);
		}
		catch
		{
			return true;
		}
	}

	private void BodyShotStagger(Patient p, int ped, string why)
	{
		if (!BodyShotRule.Enabled || p == null || ped == 0 || !StaggerByBullet09976(ped))
		{
			return;
		}
		try
		{
			bool flag = N.Exists(ped) && !N.IsDead(ped);
			bool flag2 = flag && !IsOutCold(ped) && !IsDowned(ped);
			bool standing = flag2 && !N.IsRagdoll(ped) && !N.IsHogtied(ped);
			_bsStag.TryGetValue(ped, out var value);
			if (BodyShotRule.StaggerNow(on: true, p.Wounds.Count, value, flag, flag2, standing))
			{
				_bsStag[ped] = p.Wounds.Count;
				if (_bsStag.Count > 128)
				{
					_bsStag.Clear();
				}
				ORagdoll(ped, BodyShotRule.StaggerMinMs, BodyShotRule.StaggerMaxMs, Cfg.Org.RagdollType);
				Log.Info("organic: ped " + ped + " body shot (" + why + ") - staggers on the spot " + BodyShotRule.StaggerMinMs + "-" + BodyShotRule.StaggerMaxMs + " ms, stays up (0.9.9.35 [BodyShot] StaggerFirst)");
			}
		}
		catch (Exception ex)
		{
			Log.Error("body shot stagger: " + ex.Message);
		}
	}

	private void PlayerHpNote0937(int before, int after, int now, bool woundsHit)
	{
		if (PlayerHitLog.Due(now, _phLogAt, PlayerHitLog.MinGapMs))
		{
			_phLogAt = now;
			Log.Info(PlayerHitLog.Line(before, after, woundsHit));
		}
	}

	private void PlayerHitWho0937(int damager, uint weapon, string kind, int dmg)
	{
		int now = Now;
		if (PlayerHitLog.Due(now, _phWhoAt, PlayerHitLog.MinGapMs))
		{
			_phWhoAt = now;
			string attacker = ((damager == 0) ? null : ((damager == _player) ? "you" : ("ped " + damager)));
			string weapon2 = ((weapon == 0) ? null : (Cfg.Calibers.NameOf(weapon) + " 0x" + weapon.ToString("X8")));
			Log.Info(PlayerHitLog.Who(attacker, weapon2, kind, dmg));
		}
	}

	private void NoteTorsoShot0938(bool isPlayer, int victim, List<HitResult> list, HitInput hit)
	{
		if (!TorsoShotLog.On || list == null || hit.Melee)
		{
			return;
		}
		string who = (isPlayer ? "PLAYER" : ("ped " + victim));
		float torsoHeight = 0f;
		try
		{
			if (hit.Bones != null && hit.Bones.ContainsKey(56200) && hit.Bones.ContainsKey(14283))
			{
				torsoHeight = Anatomy.TorsoFrame(hit.Bones).Height;
			}
		}
		catch
		{
		}
		for (int i = 0; i < list.Count; i++)
		{
			HitResult hitResult = list[i];
			if (hitResult != null && hitResult.Part == BodyPart.Torso)
			{
				Log.Info(TorsoShotLog.Line(who, hitResult.H, hitResult.Lat, hitResult.Depth, hit.DamageBone, hitResult.Part, hitResult.Wounds, hitResult.Method, torsoHeight));
			}
		}
	}

	internal string GravityDripsStatus()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < _grav.Count; i++)
		{
			GravDrip gravDrip = _grav[i];
			if (gravDrip.State == GravityDripRule.State.OnBody)
			{
				num++;
			}
			else if (gravDrip.State == GravityDripRule.State.Falling)
			{
				num2++;
			}
			num3 += gravDrip.Stains;
		}
		bool flag = Cfg != null && Cfg.BloodGravityDrips && BloodOn;
		return "gravitydrips on=" + (flag ? "1" : "0") + " default=1 switch=[Blood] GravityDrips active=" + _grav.Count + " onbody=" + num + " falling=" + num2 + " stains=" + num3 + " cap=" + ((Cfg != null) ? Cfg.BloodGravityDripMax : 8) + " testhook=" + ((Cfg != null && Cfg.TestBenchHookEnabled) ? "1" : "0");
	}

	private void GravityDripFrame(int now)
	{
		try
		{
			GravityDripDrain();
			if (Cfg == null || !GravityDripRule.Enabled(Cfg.BloodGravityDrips, BloodOn))
			{
				if (_grav.Count > 0 || _gravDrain.Count > 0)
				{
					GravityDripStopAll("off");
				}
				return;
			}
			GravityDripSync(now);
			for (int num = _grav.Count - 1; num >= 0; num--)
			{
				GravDrip gravDrip = _grav[num];
				if (gravDrip.State == GravityDripRule.State.Stopped || gravDrip.State == GravityDripRule.State.Pooled)
				{
					GravityDripEnd(gravDrip, (gravDrip.State == GravityDripRule.State.Pooled) ? "pooled" : "stopped");
					_grav.RemoveAt(num);
				}
				else
				{
					GravityDripTick(gravDrip, now);
				}
			}
			if (Cfg.BloodLogFx && (_gravLogAt == 0 || now - _gravLogAt >= 5000))
			{
				_gravLogAt = now;
				if (_grav.Count > 0)
				{
					Log.Info(GravityDripsStatus());
				}
			}
			_gravErr = 0;
		}
		catch (Exception ex)
		{
			_gravErr++;
			if (now - _gravErrLogAt > 5000)
			{
				_gravErrLogAt = now;
				Log.Error("gravdrip: " + ex.Message);
			}
			if (_gravErr >= 30)
			{
				Log.Error("gravdrip: 30 errors in a row - gravity drips stopped (bleed state unchanged)");
				GravityDripStopAll("errors");
			}
		}
	}

	private void GravityDripSync(int now)
	{
		for (int i = 0; i < _grav.Count; i++)
		{
			_grav[i].Keep = false;
		}
		if (_player == 0)
		{
			GravityDripCullEnded();
			return;
		}
		int bloodGravityDripMax = Cfg.BloodGravityDripMax;
		int num = GravityDripRule.PerPedCap(bloodGravityDripMax);
		List<Cand> cDr = _cDr;
		int num2 = 0;
		for (int j = 0; j < cDr.Count; j++)
		{
			Cand c = cDr[j];
			if (c.Ped == 0 || c.W == null || c.Bleed <= 0.0001f || (c.Ped == _player && !Cfg.BloodOnPlayer))
			{
				continue;
			}
			int num3 = GravityDripRule.LodBand((float)Math.Sqrt(c.D2), Cfg.BloodGravityDripNearM, Cfg.BloodGravityDripFarM);
			if (num3 >= 2)
			{
				continue;
			}
			int num4 = 0;
			GravDrip gravDrip = null;
			for (int k = 0; k < _grav.Count; k++)
			{
				GravDrip gravDrip2 = _grav[k];
				if (gravDrip2.Ped == c.Ped && gravDrip2.W == c.W)
				{
					gravDrip2.Keep = true;
					gravDrip2.BleedEnded = false;
					gravDrip2.Lod = num3;
					num4++;
					if (gravDrip == null)
					{
						gravDrip = gravDrip2;
					}
				}
			}
			num2++;
			if (num4 < num && !GravityDripRule.AtCap(_grav.Count, bloodGravityDripMax) && num3 == 0 && (num4 <= 0 || now >= _gravNextSpawnAt))
			{
				if (num4 > 0)
				{
					_gravNextSpawnAt = now + GravityDripRule.SpawnIntervalMs(c.Bleed, Cfg.BloodGravitySpawnMinMs, Cfg.BloodGravitySpawnMaxMs);
				}
				GravityDripSpawn(c, num3, now);
			}
		}
		GravityDripCullEnded();
	}

	private void GravityDripCullEnded()
	{
		for (int i = 0; i < _grav.Count; i++)
		{
			GravDrip gravDrip = _grav[i];
			if (!gravDrip.Keep)
			{
				gravDrip.BleedEnded = true;
				if (gravDrip.State == GravityDripRule.State.OnBody)
				{
					gravDrip.State = GravityDripRule.State.Falling;
					gravDrip.Vz = 0f;
				}
			}
		}
	}

	private bool GravityDripSpawn(Cand c, int lod, int now)
	{
		if (!N.Exists(c.Ped))
		{
			return false;
		}
		if (!WoundWorld(c.Ped, c.W, out var pos, out var _, out var _))
		{
			return false;
		}
		if (pos.X == 0f && pos.Y == 0f && pos.Z == 0f)
		{
			return false;
		}
		GravDrip gravDrip = new GravDrip
		{
			Ped = c.Ped,
			W = c.W,
			State = GravityDripRule.State.OnBody,
			X = pos.X,
			Y = pos.Y,
			Z = pos.Z,
			Lod = lod,
			Keep = true,
			LastMs = now,
			LastZone = HoleZone(c.W.Part)
		};
		_grav.Add(gravDrip);
		GravityDripStartFx(gravDrip, c.Bleed, now);
		if (!_gravFirst)
		{
			_gravFirst = true;
			Log.Info(GravityDripRule.Line(gravDrip.Ped, "OnBody", gravDrip.Handle, 0, "start"));
		}
		return true;
	}

	private void GravityDripTick(GravDrip d, int now)
	{
		if (d.LastMs <= 0)
		{
			d.LastMs = now;
		}
		float num = (float)(now - d.LastMs) / 1000f;
		d.LastMs = now;
		if (num < 0f)
		{
			num = 0f;
		}
		if (num > 0.05f)
		{
			num = 0.05f;
		}
		bool flag = false;
		bool dead = false;
		bool knockedOut = false;
		bool leftForDead = false;
		try
		{
			flag = N.Exists(d.Ped);
		}
		catch
		{
		}
		if (!flag)
		{
			d.State = GravityDripRule.State.Stopped;
			return;
		}
		try
		{
			dead = N.IsDead(d.Ped) || N.DeadNpc(d.Ped) || N.Health(d.Ped) <= 0;
		}
		catch
		{
		}
		try
		{
			knockedOut = InBluntKo(d.Ped) || N.TaskRunning(d.Ped, 17943510727269112360uL) || N.TaskRunning(d.Ped, 4804324860836235237uL);
		}
		catch
		{
		}
		try
		{
			leftForDead = IsLeftForDead(d.Ped);
		}
		catch
		{
		}
		bool canWrite = GravityDripRule.CanWriteBody(flag, dead, knockedOut, leftForDead);
		if (d.State == GravityDripRule.State.OnBody)
		{
			GravityDripOnBody(d, num, now, canWrite);
		}
		else if (d.State == GravityDripRule.State.Falling)
		{
			GravityDripFall(d, num, now);
		}
	}

	private void GravityDripOnBody(GravDrip d, float dt, int now, bool canWrite)
	{
		GravityDripRule.Probe probe = GravityDripRule.Probe.Pending;
		float hx = 0f;
		float hy = 0f;
		float hz = 0f;
		float nx = 0f;
		float ny = 0f;
		float nz = 0f;
		int ent = 0;
		if (d.Probe != 0)
		{
			bool hit;
			int num = GravityDripPoll(d.Probe, out hit, out hx, out hy, out hz, out nx, out ny, out nz, out ent);
			if (num == 1)
			{
				probe = GravityDripRule.Probe.Pending;
			}
			else
			{
				d.Probe = 0;
				probe = ((num != 2) ? GravityDripRule.Probe.Invalid : ((!hit) ? GravityDripRule.Probe.Miss : ((ent == d.Ped) ? GravityDripRule.Probe.HitSamePed : GravityDripRule.Probe.HitOther)));
			}
		}
		if (d.Probe != 0 && probe == GravityDripRule.Probe.Pending)
		{
			GravityDripMoveFx(d);
			return;
		}
		if (d.Probe == 0 && d.BleedEnded)
		{
			d.State = GravityDripRule.State.Falling;
			d.Vz = 0f;
			GravityDripMoveFx(d);
			return;
		}
		if (d.Probe != 0)
		{
			switch (GravityDripRule.PickOnBody(enabled: true, probe, d.BleedEnded, d.Lod))
			{
			case GravityDripRule.Act.WaitProbe:
			case GravityDripRule.Act.Freeze:
				GravityDripMoveFx(d);
				return;
			case GravityDripRule.Act.Stop:
				d.State = GravityDripRule.State.Stopped;
				return;
			case GravityDripRule.Act.LeaveLip:
				d.State = GravityDripRule.State.Falling;
				d.Vz = 0f;
				GravityDripMoveFx(d);
				return;
			}
		}
		else if (d.Lod >= 1)
		{
			if (d.Lod >= 2)
			{
				d.State = GravityDripRule.State.Stopped;
			}
			else
			{
				GravityDripMoveFx(d);
			}
			return;
		}
		float x = d.X;
		float y = d.Y;
		float z = d.Z;
		if (d.Probe != 0 && probe == GravityDripRule.Probe.HitSamePed)
		{
			GravityDripRule.Snap(hx, hy, hz, nx, ny, nz, 0.012f, out d.X, out d.Y, out d.Z);
			d.DistSinceStain += GravityDripRule.Dist3(x, y, z, d.X, d.Y, d.Z);
			if (GravityDripRule.ShouldStain(canWrite, GravityDripStainsOf(d.Ped), Cfg.BloodGravityStainCapPed, d.DistSinceStain, Cfg.BloodGravityStainStepM) && GravityDripStain(d))
			{
				d.DistSinceStain = 0f;
			}
		}
		float num2 = Cfg.BloodGravityDripSpeed * dt;
		if (num2 < Cfg.BloodGravityDripStepM)
		{
			num2 = Cfg.BloodGravityDripStepM;
		}
		Vector3 vector = N.Coords(d.Ped);
		d.Z -= num2;
		GravityDripRule.BodyProbe(d.X, d.Y, d.Z, vector.X, vector.Y, vector.Z, Cfg.BloodGravityDripStepM, Cfg.BloodGravityDripInwardM, out var x2, out var y2, out var z2, out var x3, out var y3, out var z3);
		if (d.Probe == 0)
		{
			d.Probe = GravityDripStartProbe(x2, y2, z2, x3, y3, z3);
		}
		GravityDripMoveFx(d);
	}

	private void GravityDripFall(GravDrip d, float dt, int now)
	{
		float num = GroundZ(d.X, d.Y, d.Z);
		switch (GravityDripRule.PickFalling(enabled: true, hitGround: false, d.Z, num, d.Lod))
		{
		case GravityDripRule.Act.Freeze:
			GravityDripMoveFx(d);
			return;
		case GravityDripRule.Act.Stop:
			d.State = GravityDripRule.State.Stopped;
			return;
		case GravityDripRule.Act.HitGround:
			GravityDripPool(d, num);
			d.State = GravityDripRule.State.Pooled;
			return;
		}
		GravityDripRule.FallIntegrate(dt, Cfg.BloodGravityFallGravity, ref d.Vx, ref d.Vy, ref d.Vz, ref d.X, ref d.Y, ref d.Z);
		if (d.Z <= num + 0.04f)
		{
			GravityDripPool(d, num);
			d.State = GravityDripRule.State.Pooled;
		}
		else
		{
			GravityDripMoveFx(d);
		}
	}

	private int GravityDripStainsOf(int ped)
	{
		if (!_gravStains.TryGetValue(ped, out var value))
		{
			return 0;
		}
		return value;
	}

	private bool GravityDripStain(GravDrip d)
	{
		if (d.W == null)
		{
			return false;
		}
		string text = PackFor(d.W);
		if (!string.IsNullOrWhiteSpace(text) && !TorsoPackOk09979(d.Ped, d.W, text))
		{
			text = null;
		}
		int num = HoleZone(d.W.Part);
		if (num == 0)
		{
			ArmTorsoRepaint09979(d.Ped);
		}
		bool flag = false;
		try
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				Function.Call(5106960513763051839uL, d.Ped, text.Trim(), Cfg.BloodSoakPackDamage, Cfg.BloodSoakPackMult);
				flag = true;
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("gravdrip pack: " + ex.Message);
		}
		try
		{
			float num2 = (d.W.HasSoak ? d.W.SoakU : 0.5f);
			float num3 = (d.W.HasSoak ? Math.Max(0.02f, d.W.SoakV - 0.04f * (float)(d.Stains + 1)) : 0.5f);
			Function.Call(17225521098971257615uL, d.Ped, num, num2, num3, (d.W.HasSoak ? d.W.SoakRot : 0f) + 17f * (float)(d.Stains + 1), Math.Min(1f, Cfg.BloodSoakBaseScale + Cfg.BloodSoakStepScale * 0.5f), -1, 0f, Cfg.BloodSoakName);
			flag = true;
		}
		catch (Exception ex2)
		{
			Log.Dbg("gravdrip soak: " + ex2.Message);
		}
		if (flag)
		{
			d.Stains++;
			int value = GravityDripStainsOf(d.Ped) + 1;
			_gravStains[d.Ped] = value;
			d.LastZone = num;
		}
		return flag;
	}

	private void GravityDripPool(GravDrip d, float ground)
	{
		try
		{
			Function.Call(18027571176963919183uL, d.X, d.Y, ground, false);
		}
		catch (Exception ex)
		{
			Log.Dbg("gravdrip pool: " + ex.Message);
		}
		if (Cfg.BloodLogFx)
		{
			Log.Info(GravityDripRule.Line(d.Ped, "Pooled", d.Handle, d.Stains, "ground"));
		}
	}

	private void GravityDripStartFx(GravDrip d, float bleed, int now)
	{
		EnsureChains();
		FxSpec fxSpec = ((_fxDrip != null) ? _fxDrip.Cur : null);
		if (fxSpec == null || !FxReady(_fxDrip, now, "gravdrip"))
		{
			return;
		}
		float num = Cfg.BloodDripScale * Math.Max(0.5f, Math.Min(2.5f, Cfg.BloodIntensity * (0.8f + bleed * 2f)));
		try
		{
			Function.Call(11605125877569215762uL, fxSpec.Dict);
			int num2 = Function.Call<int>(13416934117863480634uL, new InputArgument[12]
			{
				fxSpec.Name, d.X, d.Y, d.Z, 0f, 0f, 0f, num, false, false,
				false, false
			});
			if (num2 == 0)
			{
				FxFail(_fxDrip, "gravdrip", "START_PARTICLE_FX_LOOPED_AT_COORD returned 0");
				return;
			}
			d.Handle = num2;
			FxOk(fxSpec, "gravdrip");
		}
		catch (Exception ex)
		{
			Log.Dbg("gravdrip fx start: " + ex.Message);
		}
	}

	private void GravityDripMoveFx(GravDrip d)
	{
		if (d.Handle == 0)
		{
			return;
		}
		if (!LoopedAlive(d.Handle))
		{
			d.Handle = 0;
			return;
		}
		try
		{
			Function.Call(15250500467047786555uL, d.Handle, d.X, d.Y, d.Z, 0f, 0f, 0f);
		}
		catch
		{
		}
	}

	private int GravityDripStartProbe(float x1, float y1, float z1, float x2, float y2, float z2)
	{
		try
		{
			return Function.Call<int>(9145110827451611406uL, new InputArgument[9] { x1, y1, z1, x2, y2, z2, 12, 0, 7 });
		}
		catch
		{
			return 0;
		}
	}

	private unsafe int GravityDripPoll(int handle, out bool hit, out float hx, out float hy, out float hz, out float nx, out float ny, out float nz, out int ent)
	{
		hit = false;
		hx = (hy = (hz = (nx = (ny = (nz = 0f)))));
		ent = 0;
		if (handle == 0)
		{
			return 0;
		}
		int num = 0;
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		int num2 = 0;
		int num3;
		try
		{
			num3 = Function.Call<int>(17143141631521258269uL, new InputArgument[5]
			{
				handle,
				new InputArgument((ulong)(long)(IntPtr)(&num)),
				new InputArgument((ulong)(long)(IntPtr)(&vector)),
				new InputArgument((ulong)(long)(IntPtr)(&vector2)),
				new InputArgument((ulong)(long)(IntPtr)(&num2))
			});
		}
		catch
		{
			return 0;
		}
		if (num3 == 2)
		{
			hit = num != 0;
			hx = vector.X;
			hy = vector.Y;
			hz = vector.Z;
			nx = vector2.X;
			ny = vector2.Y;
			nz = vector2.Z;
			ent = num2;
		}
		return num3;
	}

	private void GravityDripEnd(GravDrip d, string why)
	{
		if (d.Handle != 0)
		{
			StopLooped(d.Handle);
			d.Handle = 0;
		}
		if (d.Probe != 0)
		{
			_gravDrain.Add(d.Probe);
			d.Probe = 0;
		}
	}

	private void GravityDripDrain()
	{
		for (int num = _gravDrain.Count - 1; num >= 0; num--)
		{
			int handle = _gravDrain[num];
			if (GravityDripPoll(handle, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _) != 1)
			{
				_gravDrain.RemoveAt(num);
			}
		}
		if (_gravDrain.Count > 16)
		{
			_gravDrain.RemoveRange(0, _gravDrain.Count - 16);
		}
	}

	private void GravityDripStopAll(string why)
	{
		int count = _grav.Count;
		for (int i = 0; i < _grav.Count; i++)
		{
			GravityDripEnd(_grav[i], why);
		}
		_grav.Clear();
		_gravStains.Clear();
		if (count > 0)
		{
			Log.Info("gravdrip: stopped " + count + " drip(s) (" + why + ")");
		}
		GravityDripDrain();
	}

	private string DnWoundsName(int ped)
	{
		try
		{
			Org value;
			return (_org.TryGetValue(ped, out value) && value != null && !string.IsNullOrWhiteSpace(value.Name)) ? value.Name : null;
		}
		catch
		{
			return null;
		}
	}

	private string HmNameFor(int ped, bool dead, out string source)
	{
		source = "";
		if (ped == 0)
		{
			return null;
		}
		string text2 = HmNameFrom("NemesisMod.v1.NameOf", ped);
		string text = ((text2 != null && DeadNameCore.NemesisFirst) ? null : HmNameFrom("OutfitMod.v1.NameOf", ped));
		string claimed = ((text != null || text2 != null) ? null : HmNameFrom("OutfitMod.v1.ClaimedName", ped));
		string text3 = DeadNameCore.Pick(DeadNameCore.Enabled, dead, text, text2, claimed, dead ? DnWoundsName(ped) : null, out source);
		if (dead && DeadNameCore.Enabled && _dnLogged.Add(ped))
		{
			if (_dnLogged.Count > 256)
			{
				_dnLogged.Clear();
			}
			Log.Info(DeadNameCore.Line(ped, text3, source));
		}
		return text3;
	}

	private void DnPublish()
	{
		if (_dnBus)
		{
			return;
		}
		_dnBus = true;
		try
		{
			AppDomain.CurrentDomain.SetData("WoundsMod.v1.DeadCardName", (Func<int, string>)delegate(int p)
			{
				string source;
				string text = HmNameFor(p, dead: true, out source);
				return (text != null) ? (text + "|" + source) : "";
			});
		}
		catch
		{
		}
	}

	private static bool ORagdollRet(int ped, int minMs, int maxMs, int type, out bool postureBlocked)
	{
		postureBlocked = PostureBlocks(ped);
		if (postureBlocked)
		{
			return false;
		}
		try
		{
			return Function.Call<bool>(12581363652839441482uL, new InputArgument[7]
			{
				ped,
				minMs,
				maxMs,
				type,
				false,
				false,
				new InputArgument(N.NullPtrArg)
			});
		}
		catch
		{
			return false;
		}
	}

	private KoDiagRule0951.State KoDiagRead(int ped)
	{
		KoDiagRule0951.State state = new KoDiagRule0951.State();
		try
		{
			state.Rag = N.IsRagdoll(ped);
		}
		catch
		{
		}
		try
		{
			state.Getting = N.IsGettingUp(ped);
		}
		catch
		{
		}
		try
		{
			state.Upright = StandingUpright(ped);
		}
		catch
		{
		}
		try
		{
			state.CanRagdoll = Function.Call<bool>(1337421676636164053uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			state.RagTask = Function.Call<bool>(16408312723812296350uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			state.KoStatus = N.TaskStatus(ped, 17943510727269112360uL);
		}
		catch
		{
			state.KoStatus = -1;
		}
		try
		{
			state.KoHogStatus = N.TaskStatus(ped, 4804324860836235237uL);
		}
		catch
		{
			state.KoHogStatus = -1;
		}
		try
		{
			state.Hogtied = N.IsHogtied(ped);
		}
		catch
		{
		}
		try
		{
			state.BeingHogtied = N.IsBeingHogtied(ped);
		}
		catch
		{
		}
		try
		{
			state.Carried = PedIsCarried(ped);
		}
		catch
		{
		}
		try
		{
			state.Attached = Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			state.Cuffed = Function.Call<bool>(8423237306564019845uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			state.Hostage = IsHostage(ped);
		}
		catch
		{
		}
		try
		{
			state.Posture = PostureBlocks(ped);
		}
		catch
		{
		}
		try
		{
			state.InKo = InBluntKo(ped);
		}
		catch
		{
		}
		int num = Math.Max(0, Math.Min(1200, Cfg.Org.KoDiagTaskScanMax));
		if (num > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < num; i++)
			{
				bool flag = false;
				try
				{
					flag = Function.Call<bool>(12715354110265278805uL, new InputArgument[2] { ped, i });
				}
				catch
				{
					break;
				}
				if (flag)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(i);
				}
			}
			state.Tasks = stringBuilder.ToString();
		}
		return state;
	}

	private void KoDiagOrder(int ped, int now, bool took, bool postureBlocked, int ageMs)
	{
		_koOrders.TryGetValue(ped, out var value);
		value++;
		_koOrders[ped] = value;
		_koOrdersEver.TryGetValue(ped, out var value2);
		_koOrdersEver[ped] = value2 + 1;
		if (!Cfg.Org.KoDiag)
		{
			return;
		}
		try
		{
			_koDiagCount.TryGetValue(ped, out var value3);
			_koDiagLast.TryGetValue(ped, out var value4);
			if (KoDiagRule0951.MayOpen(enabled: true, _koDiag.ContainsKey(ped), value3, Cfg.Org.KoDiagMaxPerPed, _koDiagTotal, Cfg.Org.KoDiagMaxTotal, value4, now, Cfg.Org.KoDiagGapMs))
			{
				_koDiagCount[ped] = value3 + 1;
				_koDiagLast[ped] = ((now == 0) ? 1 : now);
				_koDiagTotal++;
				_koDiag[ped] = new KoDiagWin
				{
					Ped = ped,
					Order = value,
					Start = now,
					Idx = 0,
					Offs = KoDiagRule0951.Offsets(Cfg.Org.KoDiagSec)
				};
				Log.Info(KoDiagRule0951.OrderLine(ped, value, took, postureBlocked, ageMs));
			}
		}
		catch (Exception ex)
		{
			Log.Error("kodiag order: " + ex.Message);
		}
	}

	private void KoDiagTick(int now)
	{
		if (_koDiag.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (KoDiagWin value in _koDiag.Values)
		{
			try
			{
				if (!N.Exists(value.Ped) || N.IsDead(value.Ped))
				{
					(list ?? (list = new List<int>())).Add(value.Ped);
					continue;
				}
				if (value.Idx < value.Offs.Length && now - value.Start >= value.Offs[value.Idx])
				{
					Log.Info(KoDiagRule0951.Line(value.Ped, value.Offs[value.Idx], value.Order, KoDiagRead(value.Ped)));
					value.Idx++;
				}
				if (value.Idx >= value.Offs.Length)
				{
					(list ?? (list = new List<int>())).Add(value.Ped);
				}
			}
			catch (Exception ex)
			{
				Log.Error("kodiag tick: " + ex.Message);
				(list ?? (list = new List<int>())).Add(value.Ped);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			_koDiag.Remove(item);
		}
	}

	private void KoDiagDrop(int ped, KoDropRule.Kind kind, bool dead, bool rag, bool getting, bool koTask)
	{
		if (!Cfg.Org.KoDiag || _koDropLines >= Math.Max(1, Cfg.Org.KoDiagMaxTotal) * 2)
		{
			return;
		}
		_koDropLines++;
		try
		{
			bool upright = false;
			bool hostage = false;
			try
			{
				upright = StandingUpright(ped);
			}
			catch
			{
			}
			try
			{
				hostage = IsHostage(ped);
			}
			catch
			{
			}
			Log.Info(KoDiagRule0951.DropLine(ped, kind.ToString(), dead, rag, getting, upright, koTask, hostage));
		}
		catch
		{
		}
	}

	private void KoOrdersForget(int ped)
	{
		_koOrders.Remove(ped);
		KoClipForget(ped);
	}

	private bool KoClipSwitch()
	{
		if (Cfg != null && Cfg.Org != null)
		{
			return Cfg.Org.HostageKoClip;
		}
		return false;
	}

	private KoFixRule0952.Plan KoClipPlan(int ped, bool dead, bool rag, bool getting, bool koTask)
	{
		if (!KoClipSwitch())
		{
			return KoFixRule0952.Plan.None;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			flag = IsHostage(ped);
		}
		catch
		{
		}
		try
		{
			flag2 = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
		}
		catch
		{
			flag2 = true;
		}
		try
		{
			flag3 = PedIsCarried(ped) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { ped });
		}
		catch
		{
			flag3 = true;
		}
		bool num = KoFix2();
		if (num)
		{
			koTask = KoFixRule0952.KoTaskReal(fix2: true, koTask, rag, getting, KoUpright(ped));
		}
		KoFixRule0952.Plan plan = KoFixRule0952.PlanFor(enabled: true, flag, dead, flag2, flag3, koTask, rag, getting);
		if (num && flag && plan == KoFixRule0952.Plan.None)
		{
			Log.Info(KoFixRule0952.NoClipLine(ped, KoFixRule0952.NoClipWhy(dead, flag2, flag3, koTask), KoRawFor(ped)));
		}
		return plan;
	}

	private void KoClipApply(int ped, bool afterWait)
	{
		try
		{
			string raw = KoRawFor(ped);
			N.ClearTasks(ped);
			N.KnockedOutRaw(ped, permanently: false);
			_koClipCheck[ped] = ((Now == 0) ? 1 : Now);
			Log.Info(KoFixRule0952.ClipLine(ped, afterWait, raw));
		}
		catch (Exception ex)
		{
			Log.Error("koclip apply: " + ex.Message);
		}
	}

	private void KoClipWait(int ped, bool rag, bool getting)
	{
		_koClipPending[ped] = ((Now == 0) ? 1 : Now);
		Log.Info(KoFixRule0952.WaitLine(ped, rag, getting, KoRawFor(ped)));
	}

	private void KoClipForget(int ped)
	{
		_koClipPending.Remove(ped);
		_koClipCheck.Remove(ped);
		_koRetry.Remove(ped);
	}

	private void KoFail(string line)
	{
		_kofailCount++;
		Log.Info(line);
	}

	private void KoRetryObserve(int ped, int now, bool rag)
	{
		if (KoClipSwitch() && _koRetry.TryGetValue(ped, out var value))
		{
			bool flag = false;
			try
			{
				flag = N.TaskRunning(ped, 17943510727269112360uL) || N.TaskRunning(ped, 4804324860836235237uL);
			}
			catch
			{
			}
			if (KoFix2())
			{
				flag = KoFixRule0952.KoTaskReal(fix2: true, flag, rag, KoGetting(ped), KoUpright(ped));
			}
			if (KoFixRule0952.Took(value.LastAt, now, rag, flag))
			{
				_koRetry.Remove(ped);
			}
		}
	}

	private bool KoRetryGate(int ped, int now)
	{
		int koRagdollRetryCap = Cfg.Org.KoRagdollRetryCap;
		if (KoFixRule0952.OrdersHeld(KoFix2(), _koClipPending.ContainsKey(ped), _koClipCheck.ContainsKey(ped)))
		{
			return false;
		}
		if (!KoClipSwitch() || koRagdollRetryCap <= 0)
		{
			return true;
		}
		if (!_koRetry.TryGetValue(ped, out var value))
		{
			value = new KoRetry();
			_koRetry[ped] = value;
		}
		if (value.GaveUp)
		{
			return false;
		}
		if (!KoFixRule0952.OrderAllowed(enabled: true, koRagdollRetryCap, value.Fails, value.GaveUp))
		{
			value.GaveUp = true;
			KoFail(KoFixRule0952.CapLine(ped, value.Fails, KoRawFor(ped)));
			return false;
		}
		value.Fails++;
		value.LastAt = ((now == 0) ? 1 : now);
		return true;
	}

	private void KoClipTick(int now)
	{
		if (_koClipPending.Count == 0 && _koClipCheck.Count == 0)
		{
			return;
		}
		List<int> list = null;
		foreach (KeyValuePair<int, int> item in new List<KeyValuePair<int, int>>(_koClipPending))
		{
			int key = item.Key;
			try
			{
				if (!N.Exists(key) || N.IsDead(key) || !InBluntKo(key) || KoFixRule0952.PendingExpired(now, item.Value))
				{
					(list ?? (list = new List<int>())).Add(key);
					continue;
				}
				bool ragdoll = N.IsRagdoll(key);
				bool gettingUp = N.IsGettingUp(key);
				bool flag = N.IsHogtied(key) || N.IsBeingHogtied(key);
				bool flag2 = PedIsCarried(key) || Function.Call<bool>(17179779276364955831uL, new InputArgument[1] { key });
				bool flag3 = N.TaskRunning(key, 17943510727269112360uL) || N.TaskRunning(key, 4804324860836235237uL);
				if (KoFix2())
				{
					flag3 = KoFixRule0952.KoTaskReal(fix2: true, flag3, ragdoll, gettingUp, KoUpright(key));
				}
				if (flag || flag2 || flag3)
				{
					(list ?? (list = new List<int>())).Add(key);
				}
				else if (KoFixRule0952.PendingReady(now, item.Value, ragdoll, gettingUp))
				{
					KoClipApply(key, afterWait: true);
					(list ?? (list = new List<int>())).Add(key);
				}
			}
			catch
			{
				(list ?? (list = new List<int>())).Add(key);
			}
		}
		if (list != null)
		{
			foreach (int item2 in list)
			{
				_koClipPending.Remove(item2);
			}
			list = null;
		}
		foreach (KeyValuePair<int, int> item3 in new List<KeyValuePair<int, int>>(_koClipCheck))
		{
			int key2 = item3.Key;
			try
			{
				if (!N.Exists(key2) || N.IsDead(key2) || !InBluntKo(key2))
				{
					(list ?? (list = new List<int>())).Add(key2);
				}
				else
				{
					if (!KoFixRule0952.VerifyDue(now, item3.Value))
					{
						continue;
					}
					bool flag4 = N.IsRagdoll(key2);
					bool flag5 = N.IsGettingUp(key2);
					bool upright = StandingUpright(key2);
					bool flag6 = N.TaskRunning(key2, 17943510727269112360uL) || N.TaskRunning(key2, 4804324860836235237uL);
					if (N.IsHogtied(key2) || N.IsBeingHogtied(key2))
					{
						(list ?? (list = new List<int>())).Add(key2);
						continue;
					}
					bool num = KoFix2();
					if (num)
					{
						flag6 = KoFixRule0952.KoTaskReal(fix2: true, flag6, flag4, flag5, upright);
					}
					if (KoFixRule0952.ClipFailedFor(num, flag6, flag4, flag5, upright))
					{
						KoFail(KoFixRule0952.FailLine(key2, upright, flag5, KoRawFor(key2)));
					}
					else
					{
						Log.Info(KoFixRule0952.OkLine(key2, flag6, flag4, KoRawFor(key2)));
					}
					(list ?? (list = new List<int>())).Add(key2);
					continue;
				}
			}
			catch
			{
				(list ?? (list = new List<int>())).Add(key2);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item4 in list)
		{
			_koClipCheck.Remove(item4);
		}
	}

	private void QueueSmallEntries(int ped, List<HitResult> results, CaliberProfile prof)
	{
		if (!Cfg.SmallEntryWounds || !Cfg.SmallEntryHoles || results == null || results.Count == 0)
		{
			return;
		}
		bool pellets = prof != null && prof.Pellets > 1;
		bool aliveAtHit = false;
		try
		{
			aliveAtHit = N.Exists(ped) && !N.IsDead(ped);
		}
		catch
		{
		}
		int num = SmallEntryRules0953.Pass1Due(Now, Cfg.HoleRepaintDelayMs);
		int num2 = SmallEntryRules0953.Pass2Due(num, Cfg.SmallEntrySecondPassMs);
		foreach (HitResult result in results)
		{
			if (result == null || !SmallEntryRules0953.WantsHole(Cfg.SmallEntryWounds, Cfg.SmallEntryHoles, HolesRepaint, pellets, result.Part == BodyPart.None))
			{
				continue;
			}
			int num3 = HoleZone(result.Part);
			SmallEntryRules0953.PlaceEntry(num3, result.Entry, result.Lat, result.H, out var u, out var v, out var rot);
			if (!_seRec.TryGetValue(ped, out var value))
			{
				if (_seRec.Count >= 64)
				{
					_seRec.Clear();
				}
				value = new Dictionary<int, List<SeRec>>();
				_seRec[ped] = value;
			}
			if (!value.TryGetValue(num3, out var value2))
			{
				value2 = (value[num3] = new List<SeRec>());
			}
			value2.Add(new SeRec
			{
				H = new Hole
				{
					Zone = num3,
					U = u,
					V = v,
					Rot = rot,
					Scale = Cfg.EntryWoundScale,
					Name = Cfg.EntryHoleName
				}
			});
			if (Cfg.VanillaExitHoles && ExitHoleRules.Wants(vanillaMode: true, enabled: true, result.Lodged, result.Exit, pellets, aliveAtHit))
			{
				ExitHoleRules.Place(num3, result.Entry, result.Lat, result.H, out var u2, out var v2, out var rot2);
				value2.Add(new SeRec
				{
					H = new Hole
					{
						Zone = num3,
						U = u2,
						V = v2,
						Rot = rot2,
						Scale = Cfg.ExitHoleScale,
						Name = Cfg.ExitHoleName
					},
					ExitDue = num
				});
			}
			while (value2.Count > 12)
			{
				value2.RemoveAt(0);
			}
			SeAddJob(ped, num3, num, 1);
			if (num2 >= 0)
			{
				SeAddJob(ped, num3, num2, 2);
			}
		}
	}

	private void SeAddJob(int ped, int zone, int due, int pass)
	{
		foreach (SeJob seJob in _seJobs)
		{
			if (seJob.Ped == ped && seJob.Zone == zone && seJob.Due == due && seJob.Pass == pass)
			{
				return;
			}
		}
		if (_seJobs.Count >= 128)
		{
			_seJobs.RemoveAt(0);
		}
		_seJobs.Add(new SeJob
		{
			Ped = ped,
			Zone = zone,
			Due = due,
			Pass = pass
		});
	}

	private void SmallEntryTick(int now)
	{
		int sePrevNow = _sePrevNow;
		_sePrevNow = now;
		try
		{
			DelayedLethalTick0958(now);
		}
		catch (Exception ex)
		{
			Log.Dbg("delayedlethal tick: " + ex.Message);
		}
		if (BlastRule0969.Enabled)
		{
			try
			{
				BlastTick0969(now);
			}
			catch (Exception ex2)
			{
				Log.Dbg("blast tick: " + ex2.Message);
			}
		}
		try
		{
			DelayedLethalTestTick(now);
		}
		catch (Exception ex3)
		{
			Log.Dbg("delayedlethal test tick: " + ex3.Message);
		}
		try
		{
			DeadGunDropTick0959(now);
		}
		catch (Exception ex4)
		{
			Log.Dbg("deadgundrop tick: " + ex4.Message);
		}
		try
		{
			DeadGunDropTestTick(now);
		}
		catch (Exception ex5)
		{
			Log.Dbg("deadgundrop test tick: " + ex5.Message);
		}
		try
		{
			KnifeLootTestTick(now);
		}
		catch (Exception ex6)
		{
			Log.Dbg("knifeloot test tick: " + ex6.Message);
		}
		try
		{
			DeadNeverKoTestTick(now);
		}
		catch (Exception ex7)
		{
			Log.Dbg("deadneverko test tick: " + ex7.Message);
		}
		try
		{
			PlayerKoTestTick(now);
		}
		catch (Exception ex8)
		{
			Log.Dbg("playerko test tick: " + ex8.Message);
		}
		try
		{
			RespawnFallTestTick(now);
		}
		catch (Exception ex9)
		{
			Log.Dbg("respawnfall test tick: " + ex9.Message);
		}
		try
		{
			SmallEntryTestTick(now);
		}
		catch (Exception ex10)
		{
			Log.Dbg("smallentry test tick: " + ex10.Message);
		}
		try
		{
			BrainSplitTestTick(now);
		}
		catch (Exception ex11)
		{
			Log.Dbg("brainsplit test tick: " + ex11.Message);
		}
		try
		{
			LfdReviveTestTick(now);
		}
		catch (Exception ex12)
		{
			Log.Dbg("lfdrevive test tick: " + ex12.Message);
		}
		if (_seJobs.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		while (num2 < _seJobs.Count && num < 4)
		{
			SeJob seJob = _seJobs[num2];
			if (!SmallEntryRules0953.Due(now, seJob.Due))
			{
				num2++;
				continue;
			}
			_seJobs.RemoveAt(num2);
			num++;
			try
			{
				RunSeJob(seJob, sePrevNow);
			}
			catch (Exception ex13)
			{
				_seErr++;
				Log.Error("small entry: " + ex13.Message);
			}
		}
	}

	private void RunSeJob(SeJob j, int prevNow)
	{
		if (!Cfg.SmallEntryWounds || !Cfg.SmallEntryHoles)
		{
			return;
		}
		if (!N.Exists(j.Ped))
		{
			_seRec.Remove(j.Ped);
		}
		else
		{
			if (!_seRec.TryGetValue(j.Ped, out var value) || !value.TryGetValue(j.Zone, out var value2))
			{
				return;
			}
			if (!ChestHoleRule09977.MayWipe(ChestHoleRule09977.NoWipe, j.Zone))
			{
				RunSeJobNoWipe09977(j, value2);
				return;
			}
			Function.Call(6261049720308292084uL, j.Ped, j.Zone);
			_seWipes++;
			int num = 0;
			foreach (SeRec item in value2)
			{
				if (item.ExitDue < 0 || SmallEntryRules0953.ExitPainted(item.ExitDue, prevNow))
				{
					PaintHole(j.Ped, item.H);
					if (item.ExitDue < 0)
					{
						num++;
						_seEntryPaints++;
					}
				}
			}
			int num2 = SeReplaySoak(j.Ped, j.Zone);
			if (Cfg.DebugLog)
			{
				Log.Info("small entry: ped " + j.Ped + " zone " + j.Zone + " pass " + j.Pass + " wiped, " + num + " entry hole(s) x" + Cfg.EntryWoundScale.ToString("0.00") + " back, soak items " + num2);
			}
			else if (j.Pass == 1)
			{
				Log.Info("holes: small entry on ped " + j.Ped + " zone " + j.Zone + " '" + Cfg.EntryHoleName + "' x" + Cfg.EntryWoundScale.ToString("0.00"));
			}
		}
	}

	private int SeReplaySoak(int ped, int zone)
	{
		int num = 0;
		if (!Patients.TryGetValue(ped, out var value) || value == null)
		{
			return 0;
		}
		foreach (Wound wound in value.Wounds)
		{
			if (wound == null || !wound.HasSoak || wound.SoakZone != zone || !wound.Open || OutsideShare(wound.Type) <= 0f)
			{
				continue;
			}
			for (int i = 1; i <= wound.SoakLayers; i++)
			{
				float num2 = SmallEntryRules0953.SoakScale(Cfg.SmallEntryWounds, Cfg.BloodSoakBaseScale, Cfg.BloodSoakStepScale, i, Cfg.EntryWoundScale);
				float num3 = wound.SoakV - Cfg.BloodSoakRunDown * (float)i;
				if (num3 < 0.02f)
				{
					num3 = 0.02f;
				}
				try
				{
					Function.Call(17225521098971257615uL, ped, wound.SoakZone, wound.SoakU, num3, (wound.SoakRot + 37f * (float)i) % 360f, num2, -1, 0f, Cfg.BloodSoakName);
					num++;
				}
				catch (Exception ex)
				{
					Log.Dbg("small entry soak: " + ex.Message);
				}
			}
			if (!wound.SoakPacked)
			{
				continue;
			}
			string text = PackFor(wound);
			if (!string.IsNullOrWhiteSpace(text))
			{
				try
				{
					Function.Call(5106960513763051839uL, ped, text.Trim(), Cfg.BloodSoakPackDamage, Cfg.BloodSoakPackMult);
					num++;
				}
				catch (Exception ex2)
				{
					Log.Dbg("small entry pack: " + ex2.Message);
				}
			}
		}
		return num;
	}

	private bool KoFix2()
	{
		if (KoClipSwitch())
		{
			return Cfg.Org.HostageKoClip2;
		}
		return false;
	}

	private bool KoUpright(int ped)
	{
		try
		{
			return StandingUpright(ped);
		}
		catch
		{
			return false;
		}
	}

	private bool KoGetting(int ped)
	{
		try
		{
			return N.IsGettingUp(ped);
		}
		catch
		{
			return false;
		}
	}

	private string KoRawFor(int ped)
	{
		if (!KoFix2())
		{
			return "";
		}
		int num = -1;
		int num2 = -1;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool canRagdoll = false;
		bool shotBlock = false;
		try
		{
			num = N.TaskStatus(ped, 17943510727269112360uL);
		}
		catch
		{
		}
		try
		{
			num2 = N.TaskStatus(ped, 4804324860836235237uL);
		}
		catch
		{
		}
		try
		{
			flag = N.IsRagdoll(ped);
		}
		catch
		{
		}
		flag2 = KoGetting(ped);
		flag3 = KoUpright(ped);
		try
		{
			canRagdoll = Function.Call<bool>(1337421676636164053uL, new InputArgument[1] { ped });
		}
		catch
		{
		}
		try
		{
			shotBlock = _shotBlock.Contains(ped);
		}
		catch
		{
		}
		bool koTaskReal = KoFixRule0952.KoTaskReal(fix2: true, num != 7 || num2 != 7, flag, flag2, flag3);
		return KoFixRule0952.RawText(num, num2, flag, flag2, flag3, canRagdoll, shotBlock, koTaskReal);
	}

	private bool NonBrainHeadRecent0956(int ped)
	{
		if (!_nonBrainHeadAt.TryGetValue(ped, out var value))
		{
			return false;
		}
		return Now - value <= 8000;
	}

	private static Vec3 HsBone(HitInput hit, int bone)
	{
		if (hit == null || hit.Bones == null || !hit.Bones.TryGetValue(bone, out var value))
		{
			return default(Vec3);
		}
		return value;
	}

	private bool _hsByPlayer099110;

	private Dictionary<int, int> _carryWritheSaid099112;

	private bool HsMiss(HitInput hit, out float miss)
	{
		miss = 0f;
		if (hit == null || hit.Melee)
		{
			return false;
		}
		return HeadBrainRule0956.TryMiss(HsBone(hit, 21030), HsBone(hit, 14283), hit.Impact, hit.Shooter, out miss);
	}

	private float HsRadius()
	{
		return HeadBrainRule0956.EffectiveRadius(HeadBrainRule0956.Radius, (Cfg != null && Cfg.Org != null) ? Cfg.Org.HeadBrainMaxMiss : 0.13f);
	}

	private bool HeadBoneMissesBrain0956(HitInput hit, int bone, int victim)
	{
		if (!HeadBrainRule0956.Enabled || bone == 0)
		{
			return false;
		}
		if (!BoneTable.Map.TryGetValue(bone, out var value) || value != BodyPart.Head)
		{
			return false;
		}
		float miss;
		bool geometryKnown = HsMiss(hit, out miss);
		if (HeadBrainRule0956.Judge(enabled: true, geometryKnown, miss, HsRadius()) != HeadBrainRule0956.Verdict.NonBrain)
		{
			return false;
		}
		Log.Info(HeadBrainRule0956.Line("INFO", "ped " + victim + " point-blank head-bone hit, line " + F1(miss * 100f) + "cm from the brain centre (brain radius " + F1(HsRadius() * 100f) + "cm) - not an execution, classified as a head wound that missed the brain"));
		return true;
	}

	private void HeadSplit0956(HitInput hit, List<HitResult> results, bool isPlayer, int victim)
	{
		if (!HeadBrainRule0956.Enabled || hit == null || results == null || hit.Melee || (hit.Profile != null && hit.Profile.Class == Caliber.Knife))
		{
			return;
		}
		foreach (HitResult result in results)
		{
			if (result == null || result.Part != BodyPart.Head || !result.Wounds.Contains(WoundType.Head))
			{
				continue;
			}
			float miss;
			bool geometryKnown = HsMiss(hit, out miss);
			float num = HsRadius();
			HeadBrainRule0956.Verdict verdict = HeadBrainRule0956.Judge(enabled: true, geometryKnown, miss, num);
			string text = (isPlayer ? "PLAYER" : ("ped " + victim));
			HsNote(victim, verdict, miss);
			if (verdict == HeadBrainRule0956.Verdict.Unknown)
			{
				Log.Info(HeadBrainRule0956.Line("INFO", text + " head hit: geometry unknown (no head/neck bone, impact or shooter point) - kept as a brain hit, as 0.9.9.55"));
				continue;
			}
			result.BrainMissM = miss;
			// 0.9.9.110 (Mike 12 Dec 21:39: "i just died from a mother fucking headshot ... that guy was not going down"): at 21:38:15
			// his face shot on a Laramie raider was ruled 7.8 cm off a 7.5 cm brain (3 mm) and the man only got a concussion, while
			// the raider's face shot killed Mike. He confirmed long ago that headshots drop men instantly (Wounds 0.9.9.46 keeper).
			// Now YOUR bullet that goes through an NPC's skull is an instant kill again; grazes that never reach the skull still
			// only cut and concuss. Shots on you are unchanged. Kill: Wounds.ini [Realism] PlayerSkullShotKills=false.
			if (verdict == HeadBrainRule0956.Verdict.NonBrain && !isPlayer && _hsByPlayer099110 && Cfg.PlayerSkullShotKills099110 && result.Track != null && result.Track.Exists((string t) => string.Equals(t, "skull", StringComparison.OrdinalIgnoreCase)))
			{
				Log.Info(HeadBrainRule0956.Line("BRAIN", text + " head hit by YOU through the skull: line " + F1(miss * 100f) + "cm from the brain centre (radius " + F1(num * 100f) + "cm) - your skull shot, instant kill stands (0.9.9.110)"));
				continue;
			}
			if (verdict == HeadBrainRule0956.Verdict.Brain)
			{
				Log.Info(HeadBrainRule0956.Line("BRAIN", text + " head hit: line " + F1(miss * 100f) + "cm from the brain centre (radius " + F1(num * 100f) + "cm) - through the brain, instant kill stands"));
				continue;
			}
			result.Wounds.RemoveAll((WoundType w) => w == WoundType.Head);
			result.Wounds.Add(WoundType.Flesh);
			result.Wounds.Add(WoundType.Concussion);
			result.NonBrainHead = true;
			result.Track.RemoveAll((string t) => string.Equals(t, "brain", StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(result.TrackText))
			{
				string text2 = result.TrackText.Replace(", brain", "").Replace("brain, ", "").Replace("brain", "");
				result.TrackText = text2.Replace(" ,", ",").Replace("  ", " ").TrimEnd() + " Missed the brain (" + F1(miss * 100f) + " cm off centre).";
			}
			_nonBrainHeadAt[victim] = Now;
			ConcussKdQueue0990(victim);
			if (_nonBrainHeadAt.Count > 128)
			{
				_nonBrainHeadAt.Clear();
			}
			Log.Info(HeadBrainRule0956.Line("NONBRAIN", text + " head hit: line " + F1(miss * 100f) + "cm from the brain centre (radius " + F1(num * 100f) + "cm) - missed the brain: no instant kill, Flesh + Concussion instead of the brain wound"));
		}
	}

	private bool IsHeadBoneOnly0958(int bone)
	{
		if (bone == 0)
		{
			return false;
		}
		if (BoneTable.Map.TryGetValue(bone, out var value))
		{
			return value == BodyPart.Head;
		}
		return false;
	}

	private string DlWounds0958(Patient p)
	{
		try
		{
			return string.Join(",", p.Wounds.Select((Wound w) => w.Type.ToString()));
		}
		catch
		{
			return "?";
		}
	}

	private int DelayedLethalGuard0958(Patient p, bool recentGun)
	{
		if (!DelayedLethalRule0958.Enabled || p == null)
		{
			return 0;
		}
		Org value = null;
		bool organicDecides = OrgOn && Cfg.Org.BlockGameKills && _org.TryGetValue(p.Ped, out value) && value != null && value.PendingDeath == null;
		if (!DelayedLethalRule0958.Applies(DelayedLethalRule0958.Enabled, p.IsPlayer, recentGun, p.Has(WoundType.Head), organicDecides))
		{
			return 0;
		}
		int num = DelayedLethalRule0958.ClampTries(DelayedLethalRule0958.Tries);
		if (!_dl0958.TryGetValue(p.Ped, out var value2))
		{
			if (_dl0958.Count > 64)
			{
				_dl0958.Clear();
			}
			value2 = new DlUndo0958
			{
				StartAt = Now
			};
			_dl0958[p.Ped] = value2;
			Log.Info(DelayedLethalRule0958.Line("INFO", "ped " + p.Ped + " game-killed " + (Now - p.LastHitMs) + " ms after a gun hit, brain NOT hit (wounds: " + DlWounds0958(p) + ") - not an instant death: undoing it (up to " + num + " tries), Wounds' own bleed / death timers decide"));
		}
		switch (DelayedLethalRule0958.Next(value2.SentAt, value2.Tries, num, Now, gameDead: true))
		{
		case DelayedLethalRule0958.Act.Wait:
			return 1;
		case DelayedLethalRule0958.Act.GiveUp:
			Log.Info(DelayedLethalRule0958.Line("FAIL", "ped " + p.Ped + ": the game still reports him dead after " + value2.Tries + " RESURRECT_PED tries - the death stands (ordinary corpse)"));
			_dl0958.Remove(p.Ped);
			return 2;
		default:
			try
			{
				N.ResurrectRaw(p.Ped);
				N.ReviveInjuredRaw(p.Ped);
			}
			catch (Exception ex)
			{
				Log.Info(DelayedLethalRule0958.Line("FAIL", "ped " + p.Ped + ": RESURRECT_PED failed (" + ex.Message + ") - the death stands"));
				_dl0958.Remove(p.Ped);
				return 2;
			}
			value2.Tries++;
			value2.SentAt = ((Now == 0) ? 1 : Now);
			p.ReviveVerifyAt = ((value2.Tries >= num) ? (Now + 1200 + 300) : 0);
			Log.Info(DelayedLethalRule0958.Line("INFO", "ped " + p.Ped + ": RESURRECT_PED + REVIVE_INJURED_PED sent (try " + value2.Tries + " of " + num + "), waiting up to " + 1200 + " ms for the game to clear the dead flag"));
			return 1;
		}
	}

	private void DelayedLethalTick0958(int now)
	{
		if (_dl0958.Count == 0)
		{
			return;
		}
		int[] array = _dl0958.Keys.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			DlUndo0958 dlUndo = _dl0958[num];
			if (!N.Exists(num))
			{
				_dl0958.Remove(num);
				continue;
			}
			Patients.TryGetValue(num, out var value);
			if (value == null || value.State == PatientState.Dead)
			{
				_dl0958.Remove(num);
				continue;
			}
			bool flag = false;
			try
			{
				flag = N.IsDead(num);
			}
			catch
			{
			}
			if (flag)
			{
				if (now - dlUndo.StartAt > 15000)
				{
					_dl0958.Remove(num);
				}
				continue;
			}
			if (dlUndo.SentAt == 0)
			{
				_dl0958.Remove(num);
				continue;
			}
			value.ReviveVerifyAt = 0;
			int num2 = 0;
			try
			{
				N.ReviveInjured(num);
				int pinHealth = Cfg.Org.PinHealth;
				if (N.MaxHealth(num) < pinHealth)
				{
					OSetMaxHealth(num, pinHealth);
				}
				N.SetHealth(num, pinHealth, 0);
				num2 = N.Health(num);
			}
			catch (Exception ex)
			{
				Log.Dbg("delayedlethal revive: " + ex.Message);
			}
			bool flag2 = false;
			try
			{
				flag2 = IsDowned(num);
			}
			catch
			{
			}
			if (!flag2)
			{
				try
				{
					OrgCollapse(num, forever: false);
				}
				catch
				{
				}
			}
			KeepDownAfterUndo(value);
			Log.Info(DelayedLethalRule0958.Line("INFO", "ped " + num + ": the game cleared the dead flag " + (now - dlUndo.SentAt) + " ms after RESURRECT_PED (try " + dlUndo.Tries + ") - undone, health " + num2 + ", " + (flag2 ? "already down" : "dropped") + ", ALIVE; Wounds decides (" + DlWounds0958(value) + ")"));
			_dl0958.Remove(num);
		}
	}

	private void PinOnHit0958(int victim, int damager, DamageKind kind, uint weapon, float dmg)
	{
		if (!DelayedLethalRule0958.Enabled || kind != DamageKind.Gun || victim == 0 || victim == _player || damager == 0 || !OrgOn || !Cfg.AffectNpcs)
		{
			return;
		}
		bool flag = damager == _player || IsPosse(damager);
		if (!flag || !N.Exists(victim) || !N.IsPed(victim) || !N.IsHuman(victim))
		{
			return;
		}
		int pinHealth = Cfg.Org.PinHealth;
		bool flag2 = !N.IsDead(victim);
		int num = 0;
		int num2 = 0;
		try
		{
			num = N.Health(victim);
			num2 = N.MaxHealth(victim);
		}
		catch
		{
		}
		bool flag3 = false;
		bool flag4 = false;
		try
		{
			flag3 = N.IsMissionEntity(victim);
			flag4 = N.BelongsToThisScript(victim);
		}
		catch
		{
		}
		bool flag5 = flag3 && !flag4;
		bool flag6 = KatHold.IsStory(victim);
		bool flag7 = false;
		try
		{
			flag7 = N.IsInVehicle(victim);
		}
		catch
		{
		}
		bool flag8 = _pinReleased.Contains(victim);
		bool flag9 = DelayedLethalRule0958.ShouldPinOnHit(DelayedLethalRule0958.PinMission, flag, gun: true, flag2, flag6, flag7, flag8, num2 >= pinHealth, flag5);
		string text = "ped " + victim + " gun hit by " + ((damager == _player) ? "you" : ("crew ped " + damager)) + ": health " + num + " max " + num2 + " mission=" + (flag3 ? "yes" : "no") + " ours=" + (flag4 ? "yes" : "no") + " pinReleased=" + (flag8 ? "yes" : "no") + " story=" + (flag6 ? "yes" : "no") + " dmg=" + dmg.ToString("0.0", CultureInfo.InvariantCulture) + " weapon=0x" + weapon.ToString("X8");
		if (flag9)
		{
			try
			{
				if (num2 < pinHealth)
				{
					if (!_origMax.ContainsKey(victim))
					{
						_origMax[victim] = num2;
					}
					OSetMaxHealth(victim, pinHealth);
				}
				N.SetHealth(victim, pinHealth, 0);
				text = text + " -> health pin written (" + (flag5 ? "mission-flagged by another script: this is the only pin he gets" : "not pinned yet") + ")";
			}
			catch (Exception ex)
			{
				text = text + " -> pin failed: " + ex.Message;
			}
		}
		else
		{
			text = text + " -> no pin (" + ((!DelayedLethalRule0958.PinMission) ? "PinMissionPedsOnHit=false" : ((!flag2) ? "already dead" : (flag6 ? "story ped" : (flag7 ? "in a vehicle" : (flag8 ? "pin released" : "normal pin tick covers him"))))) + ")";
		}
		Log.Info("[PINHIT] " + text);
	}

	private static uint DgGunOf(int p)
	{
		uint num = 0u;
		try
		{
			num = N.HeldWeapon(p);
		}
		catch
		{
		}
		if (DeadGunDropRule0959.IsGun(num, SafeMelee(num), SafeProj(num)))
		{
			return num;
		}
		try
		{
			num = Function.Call<uint>(9548732433391192802uL, new InputArgument[3] { p, false, false });
		}
		catch
		{
			num = 0u;
		}
		if (!DeadGunDropRule0959.IsGun(num, SafeMelee(num), SafeProj(num)))
		{
			return 0u;
		}
		return num;
	}

	private bool DgPickupNear(Vector3 c, float r)
	{
		try
		{
			Prop[] array = World.GetAllObjects() ?? new Prop[0];
			for (int i = 0; i < array.Length; i++)
			{
				int handle = array[i].Handle;
				if (handle == 0)
				{
					continue;
				}
				Vector3 a;
				try
				{
					a = N.Coords(handle);
				}
				catch
				{
					continue;
				}
				if (!(Dist(a, c) > r))
				{
					bool flag = false;
					bool flag2 = false;
					try
					{
						flag = OBJECT.IS_OBJECT_A_PORTABLE_PICKUP(handle);
					}
					catch
					{
					}
					try
					{
						flag2 = OBJECT.DOES_PICKUP_OBJECT_EXIST(handle);
					}
					catch
					{
					}
					if (flag || flag2)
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

	private void DeadGunDropTick0959(int now)
	{
		if (KnifeLootRule0972.Enabled)
		{
			KnifeLootTick0972(now);
		}
		else
		{
			if (!DeadGunDropRule0959.Enabled || _player == 0 || (now - _dgAt < 500 && now >= _dgAt))
			{
				return;
			}
			_dgAt = now;
			Vector3 vector = N.Coords(_player);
			try
			{
				Ped[] allPeds = World.GetAllPeds();
				for (int i = 0; i < allPeds.Length; i++)
				{
					int handle = allPeds[i].Handle;
					if (handle == 0 || handle == _player || !N.Exists(handle))
					{
						continue;
					}
					if (N.IsDead(handle))
					{
						if (_dg.TryGetValue(handle, out var value) && value.DeadAt == 0)
						{
							value.DeadAt = ((now == 0) ? 1 : now);
						}
						continue;
					}
					float num = Dist(N.Coords(handle), vector);
					if (num > DeadGunDropRule0959.RangeM)
					{
						continue;
					}
					bool flag = false;
					try
					{
						flag = N.IsHuman(handle);
					}
					catch
					{
					}
					if (!flag)
					{
						continue;
					}
					uint num2 = DgGunOf(handle);
					if (num2 == 0)
					{
						continue;
					}
					if (!_dg.TryGetValue(handle, out var value2))
					{
						value2 = new DgSeen();
						_dg[handle] = value2;
					}
					value2.Gun = num2;
					if (DeadGunDropRule0959.ShouldFlag(on: true, isPlayer: false, human: true, alive: true, _dgFlagged.Contains(handle), num))
					{
						try
						{
							Function.Call(5146179700877021608uL, handle, true);
							_dgFlagged.Add(handle);
							_dgFlags++;
						}
						catch (Exception ex)
						{
							Log.Dbg("[DEADGUNDROP] flag: " + ex.Message);
						}
					}
				}
			}
			catch
			{
			}
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, DgSeen> item in _dg)
			{
				int key = item.Key;
				DgSeen value3 = item.Value;
				if (value3.DeadAt == 0)
				{
					if (!N.Exists(key))
					{
						list.Add(key);
					}
					continue;
				}
				bool flag2 = N.Exists(key);
				bool stillOwnsGun = false;
				try
				{
					stillOwnsGun = flag2 && WEAPON.HAS_PED_GOT_WEAPON(key, value3.Gun, 0, p3: false);
				}
				catch
				{
				}
				Vector3 c = (flag2 ? N.Coords(key) : vector);
				int num3 = now - value3.DeadAt;
				bool flag3 = false;
				if (num3 >= DeadGunDropRule0959.SettleMs && !value3.Tried && flag2)
				{
					flag3 = DgPickupNear(c, DeadGunDropRule0959.PickupNearM);
				}
				switch (flag2 ? DeadGunDropRule0959.AfterDeath(on: true, num3, stillOwnsGun, flag3, value3.Tried) : 3)
				{
				case 3:
					list.Add(key);
					continue;
				case 2:
					if (!value3.Tried)
					{
						value3.Tried = true;
						if (flag3)
						{
							_dgVanilla++;
						}
						Log.Info("[DEADGUNDROP] ped " + key + " gun 0x" + value3.Gun.ToString("X8") + ": " + (flag3 ? "a pickup lies by him (vanilla drop)" : "no longer on him") + " - nothing to do");
					}
					continue;
				case 0:
					continue;
				}
				value3.Tried = true;
				int num4 = 0;
				try
				{
					num4 = Math.Max(0, WEAPON.GET_AMMO_IN_PED_WEAPON(key, value3.Gun));
				}
				catch
				{
				}
				bool flag4 = false;
				try
				{
					flag4 = N.IsMissionEntity(key);
				}
				catch
				{
				}
				try
				{
					Function.Call(2344713528402755814uL, key, value3.Gun, 0f, 0.6f, 0f, num4);
				}
				catch (Exception ex2)
				{
					Log.Error("[DEADGUNDROP] drop: " + ex2.Message);
				}
				bool flag5 = true;
				try
				{
					flag5 = !WEAPON.HAS_PED_GOT_WEAPON(key, value3.Gun, 0, p3: false);
				}
				catch
				{
				}
				if (flag5)
				{
					_dgDrops++;
				}
				Log.Info("[DEADGUNDROP] dead ped " + key + " (mission=" + (flag4 ? "yes" : "no") + ") still had gun 0x" + value3.Gun.ToString("X8") + " " + num3 + " ms after death, no pickup by him - dropped it as a ground pickup with his " + num4 + " rounds -> " + (flag5 ? "on the ground" : "STILL ON HIM (the game refused)"));
			}
			foreach (int item2 in list)
			{
				_dg.Remove(item2);
				_dgFlagged.Remove(item2);
			}
			if (_dg.Count > 256)
			{
				_dg.Clear();
				_dgFlagged.Clear();
			}
		}
	}

	private int MsSinceWeaponHit(int ped, int now)
	{
		if (!_lastWeaponHit.TryGetValue(ped, out var value))
		{
			return -1;
		}
		return Math.Max(0, now - value);
	}

	internal int StabsOf(int ped)
	{
		if (!_org.TryGetValue(ped, out var value) || value == null)
		{
			return 0;
		}
		return value.Stabs;
	}

	private bool KnifeHelpless(int ped, Org o)
	{
		try
		{
			if (o != null && (o.Down || o.Unconscious))
			{
				return true;
			}
			return IsOutCold(ped) || IsDowned(ped) || IsLeftForDead(ped) || InBluntKo(ped) || N.IsHogtied(ped) || N.IsBeingHogtied(ped) || IsHostage(ped) || PedIsCarried(ped);
		}
		catch
		{
			return false;
		}
	}

	private void OrgKnifeStab(Patient p, Org o, List<HitResult> results, int now, HitInput hit = null, int damager = 0, bool tbFinisher = false)
	{
		HitResult hr = results.FirstOrDefault();
		BodyPart part = ((hr != null && hr.Part != 0) ? hr.Part : BodyPart.Torso);
		bool flag = false;
		bool enabled = ThroatSlitRule0960.Enabled;
		if (enabled && GrabCutRule09971.Enabled && !GrabCutRule09971.AllowNeckRemap(enabled: true, GrabCutExecute09971(p.Ped, damager, tbFinisher), testBenchFinisher: false))
		{
			ThroatSlitRule0960.Enabled = false;
		}
		if (ThroatSlitRule0960.Enabled)
		{
			try
			{
				bool noImpact = (hr != null && hr.Method != null && hr.Method.StartsWith("bone(no impact)")) || (hit?.Impact.IsZero ?? false);
				bool flag2 = damager != 0 && InGrappleOrExecution(p.Ped, damager);
				bool flag3 = _chokeOpen && _chokePed == p.Ped;
				if (ThroatSlitRule0960.Remap(on: true, damager != 0 && damager == _player, noImpact, KnifeHelpless(p.Ped, o) || tbFinisher, flag2, flag3, part))
				{
					Log.Info("[THROATSLIT] ped " + p.Ped + ": your knife, no impact point, " + (flag2 ? "grapple" : (flag3 ? "from behind" : "helpless man")) + " - the game named " + Names.Part(part) + ", it is a throat cut (neck)");
					part = BodyPart.Neck;
					flag = true;
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("throatslit: " + ex.Message);
			}
		}
		ThroatSlitRule0960.Enabled = enabled;
		bool flag4 = KnifeHelpless(p.Ped, o);
		string why;
		KnifeMove knifeMove = KnifeMoveOf(p, part, damager, flag4, now, out why);
		Log.Info("[KNIFE] ped " + p.Ped + " " + Names.Part(part) + ": " + ((knifeMove == KnifeMove.Slash) ? "SLASH" : "STAB") + " - " + why);
		if (knifeMove == KnifeMove.Slash)
		{
			KnifeRule.Stab stab = KnifeCut.Slash(Cfg.KnifeCut, part, flag4);
			p.Wounds.RemoveAll((Wound w) => w != null && w.AgeSec < 0.5f && w.Part == part && (w.Type == WoundType.Flesh || w.Type == WoundType.Head || w.Type == WoundType.Concussion || w.Type == WoundType.Bruise));
			foreach (KnifeRule.Add wound3 in stab.Wounds)
			{
				Wound wound = p.AddWound(wound3.Type, wound3.Part, now);
				wound.Severity = wound3.Sev;
				if (Cfg.Knife.Enabled)
				{
					float bleed = wound.Bleed(RulesFor(p));
					float num = KnifeFix.FloorSeverity(Cfg.Knife, wound.Severity, bleed);
					if (num > wound.Severity)
					{
						wound.Severity = num;
					}
				}
			}
			KnifeDecals(p, part, damager);
			float num2 = 0f;
			try
			{
				num2 = p.TotalBleed(RulesFor(p));
			}
			catch
			{
			}
			Log.Info("SLASH ped=" + p.Ped + ((o.Name != null && o.Name.Length > 0) ? (" (" + o.Name + ")") : "") + " " + Names.Part(part) + (flag4 ? " helpless" : "") + ": " + stab.Effect + " | bleed " + num2.ToString("0.00") + "%/s, blood " + p.Blood.ToString("0") + "%");
			return;
		}
		o.Stabs++;
		float num3 = ((hr != null && part == BodyPart.Torso) ? hr.H : 0f);
		if (num3 <= 0f && part == BodyPart.Torso && Cfg.Knife.Enabled && Cfg.Knife.BoneHeight && hit != null)
		{
			num3 = KnifeFix.TorsoHeightFromBone(hit.DamageBone);
			if (num3 > 0f && Cfg.Knife.DebugLines)
			{
				Log.Info("[KNIFE] torso stab: no impact point, height " + num3.ToString("0.00", Inv) + " from damage bone " + hit.DamageBone);
			}
		}
		bool flag5 = KnifeHelpless(p.Ped, o);
		KnifeRule.Stab stab2 = KnifeRule.Score(part, num3, flag5, o.Stabs, _orgRng.NextDouble());
		if (flag && hr != null)
		{
			p.Wounds.RemoveAll((Wound w) => w != null && w.AgeSec < 0.5f && w.Part == hr.Part && (w.Type == WoundType.Flesh || w.Type == WoundType.Head || w.Type == WoundType.Concussion || w.Type == WoundType.Bruise));
		}
		p.Wounds.RemoveAll((Wound w) => w != null && w.AgeSec < 0.5f && w.Part == part && (w.Type == WoundType.Flesh || w.Type == WoundType.Head || w.Type == WoundType.Concussion || w.Type == WoundType.Bruise));
		foreach (KnifeRule.Add a in stab2.Wounds)
		{
			bool flag6 = p.Wounds.Any((Wound w) => w != null && w.Type == a.Type && w.Part == a.Part && a.Type != WoundType.Flesh);
			Wound wound2 = p.AddWound(a.Type, a.Part, now);
			wound2.Severity = (flag6 ? (wound2.Severity + a.Sev) : a.Sev);
			if (!Cfg.Knife.Enabled)
			{
				continue;
			}
			float bleed2 = wound2.Bleed(RulesFor(p));
			float num4 = KnifeFix.FloorSeverity(Cfg.Knife, wound2.Severity, bleed2);
			if (num4 > wound2.Severity)
			{
				if (Cfg.Knife.DebugLines)
				{
					string[] obj2 = new string[13]
					{
						"[KNIFE] ", null, null, null, null, null, null, null, null, null,
						null, null, null
					};
					WoundType type = a.Type;
					obj2[1] = type.ToString();
					obj2[2] = " (";
					obj2[3] = Names.Part(a.Part);
					obj2[4] = ") bled ";
					obj2[5] = bleed2.ToString("0.000", Inv);
					obj2[6] = "/s - raised to the ";
					obj2[7] = Cfg.Knife.MinBleedPerSec.ToString("0.00", Inv);
					obj2[8] = "/s floor (sev ";
					obj2[9] = wound2.Severity.ToString("0.00", Inv);
					obj2[10] = " -> ";
					obj2[11] = num4.ToString("0.00", Inv);
					obj2[12] = ")";
					Log.Info(string.Concat(obj2));
				}
				wound2.Severity = num4;
			}
		}
		KnifeDecals(p, part, damager);
		float num5 = 0f;
		try
		{
			num5 = p.TotalBleed(RulesFor(p));
		}
		catch
		{
		}
		Log.Info("STAB ped=" + p.Ped + ((o.Name != null && o.Name.Length > 0) ? (" (" + o.Name + ")") : "") + " #" + o.Stabs + " " + Names.Part(part) + (flag5 ? " helpless" : "") + ": " + stab2.Effect + " | bleed " + num5.ToString("0.00") + "%/s, blood " + p.Blood.ToString("0") + "%");
		if (stab2.Kill != null)
		{
			if (flag)
			{
				stab2.Kill = ThroatSlitRule0960.Cause(stab2.Kill);
			}
			Kill(p, stab2.Kill);
		}
	}

	private void KnifeDecals(Patient p, BodyPart part, int damager)
	{
		if (!Cfg.Knife.Enabled || !Cfg.Knife.Decals || p == null || Cfg.BigStainsOff099109)
		{
			return;
		}
		try
		{
			bool fromBehind = false;
			if (part == BodyPart.Torso && damager != 0 && damager != p.Ped && N.Exists(damager))
			{
				Vector3 vector = N.Coords(p.Ped);
				Vector3 vector2 = N.Coords(damager);
				float num = vector2.X - vector.X;
				float num2 = vector2.Y - vector.Y;
				float num3 = (float)Math.Sqrt(num * num + num2 * num2);
				if (num3 > 0.01f)
				{
					float num4 = ENTITY.GET_ENTITY_HEADING(p.Ped) * (float)Math.PI / 180f;
					fromBehind = num / num3 * (0f - (float)Math.Sin(num4)) + num2 / num3 * (float)Math.Cos(num4) < 0f;
				}
			}
			KnifeFix.Pack pack = KnifeFix.PackFor(part, fromBehind);
			string text = null;
			switch (pack)
			{
			case KnifeFix.Pack.Neck:
				text = Cfg.BloodPackNeck;
				break;
			case KnifeFix.Pack.Chest:
				text = Cfg.BloodPackChest;
				break;
			case KnifeFix.Pack.Back:
				text = Cfg.BloodPackBack;
				break;
			case KnifeFix.Pack.LeftArm:
				text = Cfg.BloodPackLeftArm;
				break;
			case KnifeFix.Pack.RightArm:
				text = Cfg.BloodPackRightArm;
				break;
			case KnifeFix.Pack.RightLeg:
				text = Cfg.BloodPackRightLeg;
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (!_decalsDone.TryGetValue(p.Ped, out var value))
			{
				if (_decalsDone.Count > 200)
				{
					_decalsDone.Clear();
				}
				value = new HashSet<string>();
				_decalsDone[p.Ped] = value;
			}
			if (value.Add("knife:" + text))
			{
				Function.Call(5106960513763051839uL, p.Ped, text, Cfg.Org.DecalDamage, 1f);
				if (Cfg.Knife.DebugLines)
				{
					Log.Info("[KNIFE] vanilla blood pack '" + text + "' on ped " + p.Ped + " (" + Names.Part(part) + ")");
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("knife decal: " + ex.Message);
		}
	}

	private void DeathFinishTrack(int ped, int killer)
	{
		if (ped != 0 && ped != _player)
		{
			_finish[ped] = new Finish
			{
				Killer = killer
			};
		}
	}

	private void DeathFinishTick()
	{
		if (_finish.Count == 0)
		{
			return;
		}
		_finishTmp.Clear();
		_finishTmp.AddRange(_finish.Keys);
		foreach (int item in _finishTmp)
		{
			Finish finish = _finish[item];
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			try
			{
				flag = N.Exists(item);
			}
			catch
			{
			}
			if (flag)
			{
				try
				{
					flag2 = N.IsDead(item);
				}
				catch
				{
				}
			}
			if (flag)
			{
				try
				{
					flag3 = N.TaskRunning(item, 17943510727269112360uL);
				}
				catch
				{
				}
			}
			DeathFinish.Step step = DeathFinish.Next(flag, flag2, flag3, finish.Frames, finish.Forced, finish.KoCleared);
			finish.Frames++;
			switch (step)
			{
			case DeathFinish.Step.ForceKill:
				finish.Forced = true;
				if (flag3)
				{
					try
					{
						N.ClearTasks(item);
					}
					catch
					{
					}
				}
				try
				{
					N.SetHealth(item, 0, finish.Killer);
				}
				catch
				{
				}
				Log.Info("death finish: ped " + item + " still alive for the game 2 frames after Wounds' death - " + (flag3 ? "KO task cleared, " : "") + "health 0 again");
				break;
			case DeathFinish.Step.Done:
				_finish.Remove(item);
				if (flag && !flag2)
				{
					Log.Info("death finish: ped " + item + " NOT dead for the game after 30 frames - left to Wounds' verdict");
				}
				else if (flag)
				{
					Log.Dbg("death finish: ped " + item + " is a game corpse - no mod touches him again");
				}
				break;
			}
		}
	}

	internal float VestTorsoMult(int ped)
	{
		if (!Cfg.VestBusEnabled)
		{
			return 1f;
		}
		try
		{
			if (!(AppDomain.CurrentDomain.GetData("OutfitMod.v1.Vest") is Func<int, float> func))
			{
				return 1f;
			}
			return VestRule.Clamp(func(ped));
		}
		catch
		{
			return 1f;
		}
	}

	private static bool VestListIsTorso(List<HitResult> list)
	{
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null && list[i].Part == BodyPart.Torso)
			{
				return true;
			}
		}
		return false;
	}

	internal List<HitResult> VestAdjustShot(int ped, HitInput hit, List<HitResult> list, ref float dmg)
	{
		if (!VestListIsTorso(list))
		{
			return list;
		}
		float vest = VestTorsoMult(ped);
		if (!VestRule.Applies(isTorso: true, vest))
		{
			return list;
		}
		dmg = VestRule.Scale(dmg, vest);
		if (hit != null && hit.Profile != null)
		{
			CaliberProfile caliberProfile = hit.Profile.Clone();
			caliberProfile.Penetration = VestRule.Scale(caliberProfile.Penetration, vest);
			hit.Profile = caliberProfile;
			try
			{
				list = Anatomy.ClassifyShot(hit, Cfg.Anatomy);
			}
			catch (Exception ex)
			{
				Log.Error("vest reclassify: " + ex.Message);
			}
		}
		Log.Info(VestRule.LogLine(ped, vest));
		return list;
	}

	internal HitResult VestAdjustOne(int ped, HitInput hit, HitResult first)
	{
		if (first == null || first.Part != BodyPart.Torso)
		{
			return first;
		}
		float vest = VestTorsoMult(ped);
		if (!VestRule.Applies(isTorso: true, vest))
		{
			return first;
		}
		if (hit != null && hit.Profile != null)
		{
			CaliberProfile caliberProfile = hit.Profile.Clone();
			caliberProfile.Penetration = VestRule.Scale(caliberProfile.Penetration, vest);
			hit.Profile = caliberProfile;
			try
			{
				first = Anatomy.Classify(hit, Cfg.Anatomy);
			}
			catch (Exception ex)
			{
				Log.Error("vest xray reclassify: " + ex.Message);
			}
		}
		Log.Info(VestRule.LogLine(ped, vest));
		return first;
	}

	internal float VestAdjustBlunt(int ped, BodyPart part, DamageKind kind, float dmg)
	{
		if (kind != DamageKind.Melee || part != BodyPart.Torso)
		{
			return dmg;
		}
		float vest = VestTorsoMult(ped);
		if (!VestRule.Applies(isTorso: true, vest))
		{
			return dmg;
		}
		Log.Info(VestRule.LogLine(ped, vest));
		return VestRule.Scale(dmg, vest);
	}
}
