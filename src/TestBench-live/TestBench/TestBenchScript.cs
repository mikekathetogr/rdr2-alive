using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace TestBench;

public class TestBenchScript : Script
{
	private enum ApPhase
	{
		Idle,
		WaitDict,
		WaitPeds,
		Verify,
		Chain,
		Active
	}

	private sealed class ApPed
	{
		public int H;

		public bool Mine;

		public bool Borrowed;

		public bool IsPlayer;

		public string Role;

		public bool Playing;

		public int Reissue;
	}

	private sealed class GritFoe
	{
		public int Ped;

		public string Label;

		public GritLogCore.Track T;

		public string LastState = "fight";
	}

	private sealed class GritRider
	{
		public int Ped;

		public string Label;

		public string LastState = "";
	}

	private sealed class GritSession
	{
		public string Name;

		public string RowId;

		public bool OwnsScene;

		public int StartedAt;

		public int NextLogAt;

		public int NextRiderAt;

		public int FightEndedAt;

		public readonly List<GritFoe> Foes = new List<GritFoe>();

		public readonly List<GritRider> Riders = new List<GritRider>();

		public readonly HashSet<string> Shots = new HashSet<string>();

		public readonly Dictionary<int, GritLogCore.Decision> Dec = new Dictionary<int, GritLogCore.Decision>();

		public long LogOffset;

		public int ExclCfg = -1;

		public bool NoteLogged;

		public bool FightDone;
	}

	private sealed class CombatPending
	{
		public string Code;

		public string RowId;

		public int WantE;

		public int WantR;

		public int QueuedAt;

		public readonly List<int> E = new List<int>();

		public readonly List<int> R = new List<int>();
	}

	private sealed class CrewDropScene
	{
		public string RowId;

		public string Last;

		public int Crew;

		public int Enemy;

		public int Phase;

		public int StartedAt;

		public int WoundAt;

		public int QueryAt;

		public bool Far;

		public float WoundDist;

		public bool Attached;

		public bool Row9Restore;

		public bool WoundGiven;

		public bool CantStand;

		public bool GunAtWound;

		public int Row9Was;
	}

	private sealed class DspItem
	{
		public int Ped;

		public string Role = "?";

		public string Origin = "?";

		public double Dist;

		public string PersistId;

		public bool Tracked;

		public int Member;

		public string Released = "";

		public string Result;

		public bool Done;

		public bool Removed;

		public DespawnCore.Rec OldRec;

		public bool Bound;
	}

	private sealed class DspBatch
	{
		public string Scope = "test";

		public List<DspItem> Items = new List<DspItem>();

		public int ArmedAt;

		public int StartedAt;

		public int ReleaseAt;

		public int Phase;

		public int Skipped;

		public bool Auto;

		public Action<DspBatch> OnDone;

		public string Key = "test";
	}

	private sealed class GbRun
	{
		public GritBenchCore.Case C;

		public string RowId;

		public int StartedAt;

		public int FirstLineAt;

		public int Subject;

		public int LastPoll;

		public int DeadAt;

		public long Offset;

		public readonly List<string> Lines = new List<string>();

		public HashSet<int> Before;

		public bool Counted;

		public string HostageVer;
	}

	private sealed class KillCmpScene
	{
		public int StartedAt;

		public int ReadyAt;

		public int Kill1At;

		public int Kill2At;

		public int NextPollAt;

		public int Phase;

		public readonly List<int> Men = new List<int>();

		public int Crew;

		public string Reply1;

		public string Reply2;

		public string Last;

		public string Line1;

		public string Line2;
	}

	private sealed class RangeScene
	{
		public float Dist;

		public float HealM;

		public float TieM;

		public int Cap;

		public int Sur;

		public int Phase;

		public int StartedAt;

		public int NextAt;

		public int T0;

		public int BaseTreated;

		public int ChoiceWas;

		public int NextShow;

		public bool ChoiceRestore;

		public bool HealStarted;

		public bool HealDone;

		public bool Tied;

		public bool PostFight;

		public bool TieFired;

		public bool ExpectHeal;

		public bool ExpectTie;

		public int HealSec;

		public int TieSec;

		public string Last;
	}

	private sealed class RoeWatch
	{
		public int Mode;

		public int Row9Was;

		public int Enemy;

		public int Crew;

		public int Started;

		public int NextAt;

		public int Settled;

		public bool Row9Set;

		public bool OutfitOk;

		public string OutfitVer;

		public string OutfitNote;

		public int SimEndedAt;

		public long LogOffset;

		public RoeRowsCore.State S = new RoeRowsCore.State();

		public int LastStatusAt;
	}

	private sealed class SqLeaver
	{
		public int Ped;

		public int StartAt;

		public int OrderAt;

		public int Index;

		public int Count;

		public string Name;
	}

	private sealed class SqRider
	{
		public int Ped;

		public int RegAt;

		public int Tries;

		public string Name;

		public bool Gave;
	}

	private sealed class Job
	{
		public string Role;

		public string RowId;

		public int Count;

		public int Made;

		public float Dist;

		public float SideDeg;

		public List<string> Models;

		public int ModelIdx;

		public uint Model;

		public int Deadline;

		public int Settled;

		public int Tries;

		public int NextAt;

		public bool Cleared;

		public bool Exact;
	}

	private sealed class Man
	{
		public int Ped;

		public int ReleaseAt;

		public string Role;

		public int Blip;
	}

	private sealed class Scene
	{
		public string Kind;

		public string RowId;

		public string Last;

		public string GritKey;

		public int Crew;

		public int Enemy;

		public int Threat;

		public int Phase;

		public int StartedAt;

		public int NextWound;

		public int Wounds;

		public int HogWatchAt;

		public bool RoeRow;

		public bool Attached;

		public bool HogtieRestore;

		public bool HogtieWas;

		public bool Row9Restore;

		public bool Row9KillWas;

		public bool GaveUp;

		public bool HogWatch;

		public bool StoppedShots;

		public bool HogLogged;

		public int Row9Was;

		public Vector3 PlPrev;

		public int PlPrevAt;

		public bool PlJump;

		public bool HoldFire;

		public bool HoldReleased;

		public bool SgChecked;
	}

	private sealed class HoldScene
	{
		public string RowId;

		public string Last;

		public int Crew;

		public int Enemy;

		public int Phase;

		public int StartedAt;

		public int HeldSince;

		public bool Attached;

		public bool Row9Restore;

		public bool Row9KillWas;

		public bool WasHeld;

		public bool Dropped;

		public bool Disarmed;

		public bool HitAfterHold;

		public bool Done;

		public int Row9Was;
	}

	private sealed class GiveUpWatch
	{
		public int Ped;

		public int Count;

		public int StartedAt;

		public int ConfirmedAt;

		public bool ConfirmedAlive;

		public bool Done;
	}

	private sealed class HealScene
	{
		public string RowId;

		public string Last;

		public string Key;

		public int Healer;

		public int Hurt;

		public int Patient;

		public int Phase;

		public int StartedAt;

		public int NextAct;

		public bool ChoiceRestore;

		public int ChoiceWas;

		public bool SawGang;

		public bool SawCaptive;

		public bool WoundHurt;

		public bool WoundPatient;

		public bool Captured;

		public bool TimedOut;

		public bool Attached;

		public int BaseTreated;
	}

	private sealed class LeadScene
	{
		public string RowId;

		public string Last;

		public string Key;

		public int Ped;

		public int Phase;

		public int StartedAt;

		public int NextAct;

		public bool Captured;

		public bool Started;

		public bool TimedOut;

		public int KeptSeen;

		public int KeptBase;
	}

	private sealed class CarryScene
	{
		public string RowId;

		public string Last;

		public string Key;

		public int Carrier;

		public int Carrier2;

		public int Captive;

		public int Phase;

		public int StartedAt;

		public int NextAct;

		public bool Captured;

		public bool Pressed;

		public bool CarryRestore;

		public bool CarryWasCfg;

		public bool TimedOut;

		public bool StartedRun;

		public bool? CarryWasLive;

		public HashSet<string> EscortKeep;
	}

	private sealed class CprScene
	{
		public string RowId;

		public string Last;

		public string Key;

		public int Helper;

		public int Patient;

		public int Phase;

		public int StartedAt;

		public int NextAct;

		public int WoundsGiven;

		public bool Attached;

		public bool WoundTried;

		public bool HandsOff;

		public bool TimedOut;

		public bool StartedRun;
	}

	private sealed class TieAllScene
	{
		public string RowId;

		public string Last;

		public int StartedAt;

		public int ReadyAt;

		public int HookAt;

		public int Phase;

		public readonly List<int> Crew = new List<int>();

		public readonly List<int> Enemy = new List<int>();

		public bool HookFired;

		public bool HookOk;

		public string HookWhy;
	}

	private ApPed _apA;

	private ApPed _apB;

	private AnimPlayerCore.Clip _apClip;

	private string _apMode = "spawn";

	private ApPhase _apPhase;

	private int _apLastCmd;

	private int _apSince;

	private int _apNextPoll;

	private int _apOverlayUntil;

	private int _apStage;

	private int _apAttempt;

	private int _apIssuedAt;

	private int _apLastPlayAt;

	private int _apNextCheck;

	private bool _apEverPlayed;

	private float _apOx;

	private float _apOy;

	private float _apOz;

	private float _apOh;

	private float _apSx;

	private float _apSy;

	private float _apSz;

	private float _apSh;

	private uint _apModel;

	private int _apModelIdx;

	private int _apModelAt;

	private int _apTries;

	private int _apNextTry;

	private bool _apModelAsked;

	private string _apDictLoaded;

	private string _apState = "";

	private string _apFail;

	private List<string> _apLines = new List<string>();

	private GritSession _gs;

	private CombatPending _cgp;

	private CrewDropScene _cd;

	private DspBatch _dsp;

	private int _dspNextReg;

	private string _dspSelfResult = "";

	private int _dspSelfAt;

	private int _dspSelfPhase;

	private HashSet<int> _dspSelfBefore;

	private List<int> _dspSelfMen;

	private List<int> _dspSelfReal;

	private int _dspAutoStart;

	private int _dspAutoNext;

	private int _dspAutoTries;

	private int _dspJsonCheckAt;

	private DspBatch _dspJsonBatch;

	internal int DspLastJsonLeft;

	private GbRun _gb;

	private readonly Queue<string> _gbQueue = new Queue<string>();

	private readonly List<GritBenchCore.Result> _gbResults = new List<GritBenchCore.Result>();

	private int _gbNextAt;

	private bool _gbAll;

	private int _h30Asked;

	private int _h30SpawnedBase;

	private KillCmpScene _kc;

	private RangeScene _rt;

	private RoeWatch _rw;

	private string _guardRowId = "";

	private int _guardStartAt;

	private bool _guardHasStart;

	private int _guardIgnored;

	private int _mfAt;

	private string _lastRowId = "";

	private int _lastRowAt;

	private readonly List<SquadHorseCore.Job> _sqHorseJobs = new List<SquadHorseCore.Job>();

	private readonly HashSet<int> _sqHorses = new HashSet<int>();

	private readonly List<SqLeaver> _sqLeaving = new List<SqLeaver>();

	private int _sqLeaveCheck;

	private readonly List<SqRider> _squad = new List<SqRider>();

	private readonly List<int> _sqPending = new List<int>();

	private int _sqWant;

	private int _sqStartedAt;

	private int _sqLastCheck;

	private string _sqLast = "";

	private string _sqRowId = "";

	private SubdueTestCore.Tracker _sdt;

	private int _sdtBrawler;

	private int _sdtRider;

	private int _sdtT0;

	private int _sdtRun;

	private int _sdtLogAt;

	private bool _sdtDone;

	private string _sdtStartLine = "";

	private readonly Config _cfg;

	private readonly Queue<KeyEventArgs> _keys = new Queue<KeyEventArgs>();

	private bool _open;

	private int _level;

	private int _gi;

	private int _ri;

	private int _top;

	private string _armedId;

	private int _armedAt;

	private string _status = "";

	private int _statusAt;

	private string _hint;

	private int _hintUntil;

	private readonly HashSet<string> _ran = new HashSet<string>();

	private const float PX = 0.018f;

	private const float PY = 0.042f;

	private const float PW = 0.36f;

	private const float RH = 0.028f;

	private const int Visible = 12;

	private static readonly int[] Bg = new int[4] { 48, 48, 48, 200 };

	private static readonly int[] Hi = new int[4] { 80, 80, 80, 220 };

	private static readonly string[] MenuControls = new string[8] { "INPUT_FRONTEND_UP", "INPUT_FRONTEND_DOWN", "INPUT_FRONTEND_ACCEPT", "INPUT_FRONTEND_CANCEL", "INPUT_GAME_MENU_UP", "INPUT_GAME_MENU_DOWN", "INPUT_GAME_MENU_ACCEPT", "INPUT_GAME_MENU_CANCEL" };

	private Vector3? _tpTo;

	private int _tpUntil;

	private bool _tpProbe;

	private readonly Queue<Job> _jobs = new Queue<Job>();

	private Job _job;

	private readonly List<Man> _men = new List<Man>();

	private uint _foes;

	private int _lastBlip;

	private static readonly string[] TownModels = new string[3] { "A_M_M_VALTOWNFOLK_01", "A_M_M_VALTOWNFOLK_02", "A_M_M_VALFARMER_01" };

	private bool _lastFailCrowded;

	private int _crewGroupsAt;

	private List<uint> _crewGroups = new List<uint>();

	private Scene _sim;

	private HoldScene _hold;

	private GiveUpWatch _giveup;

	private readonly List<(int at, Action a)> _later = new List<(int, Action)>();

	private int _nextRelease;

	private static readonly HashSet<string> MenuOpeners = new HashSet<string> { "ob:f3", "ob:squads", "ob:held", "ob:talk", "nem:gang", "nem:callout", "nem:ambush", "fav:force" };

	private const string FuneralMan = "Test Rider (TestBench)";

	private HealScene _heal;

	private LeadScene _lead;

	private CarryScene _carry;

	private CprScene _cpr;

	private TieAllScene _tieall;

	private int Now => Game.GameTime;

	private string[] ShownGroups
	{
		get
		{
			if (!PatchMenuCore.Enabled)
			{
				return ShownGroups0182;
			}
			return PatchMenuCore.Groups(Rows.All, Rows.Groups);
		}
	}

	private string[] ShownGroups0182 => (from g in Rows.MenuGroups(_cfg.FullMenu)
		where (AnimPlayerCore.Enabled || g != "Animation player") && (GritBenchCore.Enabled || g != "Grit bench")
		select g).ToArray();

	private string[] ShownGroupsWas01572
	{
		get
		{
			if (!AnimPlayerCore.Enabled)
			{
				return (from g in Rows.MenuGroups(_cfg.FullMenu)
					where g != "Animation player"
					select g).ToArray();
			}
			return Rows.MenuGroups(_cfg.FullMenu);
		}
	}

	private string ApStep(string cmd)
	{
		if (!AnimPlayerCore.Enabled)
		{
			return "Animation player is off (TestBench.ini [AnimPlayer] Enabled=false).";
		}
		if (cmd == "stop")
		{
			return ApStop("menu");
		}
		if (AnimPlayerCore.Debounced(Now, _apLastCmd))
		{
			return "(ignored: pressed twice in 0.3 s)";
		}
		_apLastCmd = Now;
		switch (cmd)
		{
		case "group":
			return AnimPlayerCore.NextFilter();
		case "next":
		{
			AnimPlayerCore.Clip clip2 = AnimPlayerCore.Move(1);
			if (clip2 != null)
			{
				return "Clip " + AnimPlayerCore.Position() + ": " + AnimPlayerCore.Short(clip2) + " - " + AnimPlayerCore.CertText(clip2) + ".";
			}
			return "No clips in this list.";
		}
		case "prev":
		{
			AnimPlayerCore.Clip clip = AnimPlayerCore.Move(-1);
			if (clip != null)
			{
				return "Clip " + AnimPlayerCore.Position() + ": " + AnimPlayerCore.Short(clip) + " - " + AnimPlayerCore.CertText(clip) + ".";
			}
			return "No clips in this list.";
		}
		case "nextplay":
			AnimPlayerCore.Move(1);
			return ApStart("spawn");
		case "prevplay":
			AnimPlayerCore.Move(-1);
			return ApStart("spawn");
		case "play":
			return ApStart("spawn");
		case "me":
			return ApStart("me");
		case "near":
			return ApStart("near");
		default:
			return "unknown animation player command " + cmd;
		}
	}

	private string ApStart(string mode)
	{
		AnimPlayerCore.Clip clip = AnimPlayerCore.Current();
		if (clip == null)
		{
			return "No clip selected.";
		}
		int num = N.PlayerPed();
		if (!N.Alive(num))
		{
			return "No living player.";
		}
		bool isPair = clip.IsPair;
		int num2 = 0;
		if (mode == "me" && (N.OnMount(num) || N.InVehicle(num)))
		{
			return "Get off your horse / vehicle first (or use PLAY in front of me).";
		}
		if (mode == "near")
		{
			num2 = ApNearest(num, 12f);
			if (num2 == 0)
			{
				return "No ordinary townsman within 12 m (crew, held, hurt, mounted and mission men are never used). Use PLAY in front of me.";
			}
		}
		bool flag = mode == "spawn" && _apMode == "spawn" && _apA != null && _apA.Mine;
		ApReleaseTargets(!flag, clear: true);
		_apMode = mode;
		_apClip = clip;
		_apStage = 1;
		_apAttempt = 0;
		_apFail = null;
		_apEverPlayed = false;
		_apTries = 0;
		_apModelAsked = false;
		_apModelIdx = 0;
		if (mode == "me")
		{
			_apA = new ApPed
			{
				H = num,
				IsPlayer = true,
				Role = clip.RoleA
			};
		}
		else if (mode == "near")
		{
			_apA = new ApPed
			{
				H = num2,
				Borrowed = true,
				Role = clip.RoleA
			};
			N.BlockEventsOff(num2, on: true);
		}
		else if (_apA != null)
		{
			_apA.Role = clip.RoleA;
		}
		if (_apB != null)
		{
			_apB.Role = clip.RoleB;
		}
		if (!isPair && _apB != null)
		{
			ApDelete(_apB.H);
			_apB = null;
		}
		Vector3 vector = N.Coords(num);
		float num3 = N.Heading(num);
		if (mode == "spawn")
		{
			Core.Ahead(vector.X, vector.Y, num3, AnimPlayerCore.ClampDist(AnimPlayerCore.SpawnDistM), 0f, out _apSx, out _apSy);
			_apSz = N.GroundZ(_apSx, _apSy, vector.Z);
			_apSh = (num3 + 180f) % 360f;
			_apOx = _apSx;
			_apOy = _apSy;
			_apOz = _apSz;
			_apOh = _apSh;
		}
		else if (mode == "me")
		{
			_apOx = vector.X;
			_apOy = vector.Y;
			_apOz = vector.Z - 1f;
			_apOh = num3;
		}
		else
		{
			Vector3 vector2 = N.Coords(num2);
			_apOx = vector2.X;
			_apOy = vector2.Y;
			_apOz = vector2.Z - 1f;
			_apOh = N.Heading(num2);
		}
		_apSince = Now;
		_apLastPlayAt = Now;
		_apOverlayUntil = Now + 30000;
		_apPhase = ApPhase.WaitDict;
		if (!N.AnimDictExists(clip.Dict))
		{
			return ApFail("Dictionary not in this game: " + clip.Dict + " (clip not found, nothing played).");
		}
		N.RequestAnimDict(clip.Dict);
		ApLines("loading the dictionary");
		Log.Info(AnimPlayerCore.LogLine(clip.Dict, clip.Clip1 + (clip.IsChain ? (">" + clip.Then) : ""), ApTargetText(), "requested (mode " + mode + (isPair ? ", pair" : ", solo") + ")"));
		return "Loading " + clip.Dict + " ...";
	}

	private string ApStop(string why)
	{
		bool flag = _apA != null || _apB != null || _apPhase != ApPhase.Idle;
		string text = _apClip?.Dict;
		ApReleaseTargets(delete: true, clear: true);
		if (text != null && _apDictLoaded == text)
		{
			N.RemoveAnimDict(text);
			_apDictLoaded = null;
		}
		if (_apModelAsked)
		{
			try
			{
				N.ReleaseModel(_apModel);
			}
			catch
			{
			}
			_apModelAsked = false;
		}
		_apPhase = ApPhase.Idle;
		_apOverlayUntil = 0;
		_apState = "";
		Log.Info(AnimPlayerCore.LogLine(text ?? "-", _apClip?.Clip1 ?? "-", "all", "stopped (" + why + ")"));
		if (!flag)
		{
			return "Nothing was playing.";
		}
		return "Animation player stopped: tasks cleared, spawned peds removed.";
	}

	private string ApFail(string msg)
	{
		_apFail = msg;
		_apPhase = ApPhase.Active;
		_apState = msg;
		_apOverlayUntil = Now + 30000;
		if (_apClip != null)
		{
			AnimPlayerCore.Results[_apClip.Id] = "failed";
		}
		Log.Error(AnimPlayerCore.LogLine(_apClip?.Dict ?? "-", _apClip?.Clip1 ?? "-", ApTargetText(), "FAIL " + msg));
		Status(msg);
		ApLines(msg);
		return msg;
	}

	private void ApReleaseTargets(bool delete, bool clear)
	{
		ApPed[] array = new ApPed[2] { _apA, _apB };
		foreach (ApPed apPed in array)
		{
			if (apPed == null)
			{
				continue;
			}
			if (apPed.IsPlayer)
			{
				if (clear)
				{
					N.ClearTasksNow(apPed.H);
				}
			}
			else if (apPed.Borrowed)
			{
				if (clear)
				{
					N.ClearTasksNow(apPed.H);
				}
				N.BlockEventsOff(apPed.H, on: false);
			}
			else if (apPed.Mine)
			{
				if (delete)
				{
					ApDelete(apPed.H);
				}
				else if (clear)
				{
					N.ClearTasksNow(apPed.H);
				}
			}
		}
		if (delete)
		{
			_apA = null;
			_apB = null;
			return;
		}
		if (_apA != null && !_apA.Mine)
		{
			_apA = null;
		}
		if (_apB != null && !_apB.Mine)
		{
			_apB = null;
		}
	}

	private void ApDelete(int h)
	{
		try
		{
			if (N.Exists(h) && !N.DeleteMine(h) && N.Exists(h))
			{
				N.Release(h);
			}
		}
		catch
		{
		}
	}

	private string ApTargetText()
	{
		if (!(_apMode == "spawn"))
		{
			if (!(_apMode == "me"))
			{
				return "nearest ped" + ((_apClip != null && _apClip.IsPair) ? " + spawned partner" : "");
			}
			return "player" + ((_apClip != null && _apClip.IsPair) ? " + spawned partner" : "");
		}
		return "spawned ped" + ((_apClip != null && _apClip.IsPair) ? "s A+B" : "");
	}

	private int ApNearest(int pl, float maxM)
	{
		int result = 0;
		float num = maxM * maxM;
		Vector3 vector = N.Coords(pl);
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped ped in allPeds)
			{
				int h = ped.Handle;
				if (h == pl || !N.Alive(h) || !N.IsHuman(h) || N.IsPlayer(h) || (_apA != null && _apA.H == h) || (_apB != null && _apB.H == h) || _men.Any((Man m) => m.Ped == h) || N.IsMission(h) || N.IsRagdoll(h) || N.OnMount(h) || N.InVehicle(h) || N.InCombat(h) || N.IsHogtied(h) || N.IsAttached(h))
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				try
				{
					flag = Bridges.IsMember(h);
					flag2 = Bridges.HeldByHostage(h) || Bridges.BoundByHostage(h);
				}
				catch
				{
				}
				if (!(flag || flag2))
				{
					Vector3 vector2 = N.Coords(h);
					float num2 = vector2.X - vector.X;
					float num3 = vector2.Y - vector.Y;
					float num4 = vector2.Z - vector.Z;
					float num5 = num2 * num2 + num3 * num3 + num4 * num4;
					if (num5 < num)
					{
						num = num5;
						result = h;
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private void ApSetUp(int ped, int pl)
	{
		N.SetMission(ped);
		N.SetInvincible(ped, on: true);
		N.SetCanBeDamaged(ped, on: false);
		N.BlockEventsOff(ped, on: true);
		N.CanRagdoll(ped, on: false);
		N.CanRagdollFromPlayer(ped, on: false);
		N.CanBeTargetted(ped, on: false);
		try
		{
			N.SetRelGroup(ped, N.RelGroup(pl));
		}
		catch
		{
		}
		try
		{
			N.FleeAttr(ped, 0, on: false);
		}
		catch
		{
		}
		try
		{
			N.CombatAttr(ped, 5, on: false);
		}
		catch
		{
		}
	}

	private void AnimPlayerTick(int now)
	{
		if (!AnimPlayerCore.Enabled || (_apPhase == ApPhase.Idle && _apA == null && _apB == null))
		{
			return;
		}
		try
		{
			int num = N.PlayerPed();
			if (now - _apNextCheck >= 0)
			{
				_apNextCheck = now + 1000;
				if (!N.Alive(num))
				{
					ApStop("you died");
					return;
				}
				Vector3 vector = N.Coords(num);
				ApPed[] array = new ApPed[2] { _apA, _apB };
				foreach (ApPed apPed in array)
				{
					if (apPed == null || apPed.IsPlayer)
					{
						continue;
					}
					if (!N.Exists(apPed.H))
					{
						Log.Info(AnimPlayerCore.LogLine(_apClip?.Dict ?? "-", _apClip?.Clip1 ?? "-", "ped " + apPed.H, "ped is gone"));
						if (apPed == _apA)
						{
							_apA = null;
						}
						else
						{
							_apB = null;
						}
						if (_apA == null && _apB == null)
						{
							_apPhase = ApPhase.Idle;
							return;
						}
					}
					else
					{
						Vector3 vector2 = N.Coords(apPed.H);
						float num2 = vector2.X - vector.X;
						float num3 = vector2.Y - vector.Y;
						if (apPed.Mine && num2 * num2 + num3 * num3 > 6400f)
						{
							ApStop("you left (80 m)");
							return;
						}
					}
				}
				if (_apMode != "spawn" && _apPhase != 0 && now - _apLastPlayAt > 90000)
				{
					ApStop("auto-stop " + 90 + " s after play on me / nearest ped, so nobody stays stuck in a clip");
					return;
				}
				if (_apA != null && _apA.Mine && now - _apLastPlayAt > 600000)
				{
					ApStop("10 minutes since the last play");
					return;
				}
			}
			if (_apOverlayUntil != 0 && now < _apOverlayUntil)
			{
				ApDraw();
			}
			switch (_apPhase)
			{
			case ApPhase.WaitDict:
				ApWaitDict(now);
				break;
			case ApPhase.WaitPeds:
				ApWaitPeds(now, num);
				break;
			case ApPhase.Verify:
				if (now - _apNextPoll >= 0)
				{
					ApVerify(now);
				}
				break;
			case ApPhase.Chain:
				if (now - _apNextPoll >= 0)
				{
					ApChain(now);
				}
				break;
			case ApPhase.Active:
				if (_apFail == null && _apClip != null && _apClip.Loop && now - _apNextPoll >= 0)
				{
					ApKeepAlive(now);
				}
				break;
			}
		}
		catch (Exception ex)
		{
			Log.Error("[ANIMPLAY] tick: " + ex.Message);
		}
	}

	private void ApWaitDict(int now)
	{
		AnimPlayerCore.Clip apClip = _apClip;
		if (apClip == null)
		{
			_apPhase = ApPhase.Idle;
			return;
		}
		N.RequestAnimDict(apClip.Dict);
		if (N.AnimDictLoaded(apClip.Dict))
		{
			_apDictLoaded = apClip.Dict;
			ApLines("dictionary loaded");
			_apSince = now;
			_apPhase = ApPhase.WaitPeds;
		}
		else if (now - _apSince > 4000)
		{
			ApFail("Dictionary did not load in " + 4 + " s: " + apClip.Dict + " (not loaded, nothing played).");
		}
	}

	private bool ApNeedA()
	{
		if (_apMode == "spawn")
		{
			if (_apA != null)
			{
				return !N.Alive(_apA.H);
			}
			return true;
		}
		return false;
	}

	private bool ApNeedB()
	{
		if (_apClip != null && _apClip.IsPair)
		{
			if (_apB != null)
			{
				return !N.Alive(_apB.H);
			}
			return true;
		}
		return false;
	}

	private void ApWaitPeds(int now, int pl)
	{
		bool flag = ApNeedA();
		bool flag2 = ApNeedB();
		if (!flag && !flag2)
		{
			if (_apModelAsked)
			{
				N.ReleaseModel(_apModel);
				_apModelAsked = false;
			}
			ApIssue(now);
			return;
		}
		if (!_apModelAsked)
		{
			while (_apModelIdx < AnimPlayerCore.Models.Length)
			{
				_apModel = N.Hash(AnimPlayerCore.Models[_apModelIdx]);
				if (N.ModelUsable(_apModel))
				{
					break;
				}
				Log.Error("[ANIMPLAY] model " + AnimPlayerCore.Models[_apModelIdx] + " not usable");
				_apModelIdx++;
			}
			if (_apModelIdx >= AnimPlayerCore.Models.Length)
			{
				ApFail("No ped model loaded - cannot spawn (TestBench.log).");
				return;
			}
			N.RequestModel(_apModel);
			_apModelAt = now;
			_apModelAsked = true;
			ApLines("spawning ped(s)");
		}
		if (!N.ModelLoaded(_apModel))
		{
			N.RequestModel(_apModel);
			if (now - _apModelAt > 5000)
			{
				Log.Error("[ANIMPLAY] model " + AnimPlayerCore.Models[_apModelIdx] + " did not load in 5 s");
				N.ReleaseModel(_apModel);
				_apModelIdx++;
				_apModelAsked = false;
			}
		}
		else
		{
			if (now - _apNextTry < 0)
			{
				return;
			}
			Vector3 vector = N.Coords(pl);
			float headingDeg = N.Heading(pl);
			bool isPair = _apClip.IsPair;
			float num = ((!flag) ? 8f : (isPair ? (-8f) : 0f));
			SpawnCore.Jitter(_apTries, out var side, out var fwd, out var lift);
			float ox;
			float oy;
			if (_apMode == "spawn")
			{
				Core.Ahead(vector.X, vector.Y, headingDeg, AnimPlayerCore.ClampDist(AnimPlayerCore.SpawnDistM) + fwd, num + ((side != 0f) ? (side * 2f) : 0f), out ox, out oy);
			}
			else
			{
				Core.Ahead(_apOx, _apOy, _apOh, 1.2f + fwd, 90f + num * 4f, out ox, out oy);
			}
			float z = N.GroundZ(ox, oy, (_apMode == "spawn") ? vector.Z : (_apOz + 1f)) + lift;
			int num2 = N.CreatePed(_apModel, ox, oy, z, (_apMode == "spawn") ? _apSh : _apOh);
			_apTries++;
			if (!N.Alive(num2))
			{
				Log.Info("[ANIMPLAY] spawn try " + _apTries + "/" + 6 + " failed (CREATE_PED returned " + num2 + ") at " + ox.ToString("0.0") + "," + oy.ToString("0.0"));
				if (_apTries >= 6)
				{
					N.ReleaseModel(_apModel);
					_apModelAsked = false;
					ApFail("Spawn failed after " + _apTries + " tries (town too crowded? ride out of town and try again).");
				}
				else
				{
					_apNextTry = now + 600;
				}
				return;
			}
			ApSetUp(num2, pl);
			ApPed apPed = new ApPed
			{
				H = num2,
				Mine = true,
				Role = (flag ? _apClip.RoleA : _apClip.RoleB)
			};
			if (flag)
			{
				_apA = apPed;
			}
			else
			{
				_apB = apPed;
			}
			Log.Info("[ANIMPLAY] spawned " + (flag ? "A" : "B") + " ped=" + num2 + " model=" + AnimPlayerCore.Models[_apModelIdx] + " at " + ox.ToString("0.0") + "," + oy.ToString("0.0") + "," + z.ToString("0.0"));
			_apTries = 0;
			_apNextTry = now + 120;
		}
	}

	private void ApIssue(int now)
	{
		AnimPlayerCore.Clip apClip = _apClip;
		if (apClip == null)
		{
			return;
		}
		string text = ((_apStage == 2) ? apClip.Then : apClip.Clip1);
		string text2 = ((_apStage == 2) ? apClip.ThenPartner : apClip.Partner);
		int flags = AnimPlayerCore.FlagsFor(apClip, _apStage);
		bool flag = (apClip.IsPair ? (_apAttempt == 0) : (_apAttempt == 1));
		if (_apStage == 1 || _apAttempt == 1)
		{
			if (_apA != null)
			{
				N.ClearTasksNow(_apA.H);
			}
			if (_apB != null && apClip.IsPair)
			{
				N.ClearTasksNow(_apB.H);
			}
		}
		if (_apMode == "spawn" && _apStage == 1 && _apAttempt == 0 && _apA != null && !apClip.IsPair)
		{
			N.SetCoords(_apA.H, new Vector3(_apSx, _apSy, _apSz));
			N.SetHeading(_apA.H, _apSh);
		}
		if (_apStage == 1 && _apAttempt == 0 && apClip.IsPair && _apMode == "spawn")
		{
			if (_apA != null)
			{
				N.SetCoords(_apA.H, new Vector3(_apOx, _apOy, _apOz));
				N.SetHeading(_apA.H, _apOh);
			}
			if (_apB != null)
			{
				N.SetCoords(_apB.H, new Vector3(_apOx, _apOy, _apOz));
				N.SetHeading(_apB.H, _apOh);
			}
		}
		if (_apA != null)
		{
			if (flag)
			{
				float[] array = ((!apClip.IsPair) ? new float[3]
				{
					N.Coords(_apA.H).X,
					N.Coords(_apA.H).Y,
					N.Coords(_apA.H).Z - 1f
				} : new float[3] { _apOx, _apOy, _apOz });
				N.PlayAnimAt(_apA.H, apClip.Dict, text, array[0], array[1], array[2], apClip.IsPair ? _apOh : N.Heading(_apA.H), flags);
			}
			else
			{
				N.PlayAnim(_apA.H, apClip.Dict, text, flags);
			}
		}
		if (_apB != null && apClip.IsPair && !string.IsNullOrEmpty(text2))
		{
			if (flag)
			{
				N.PlayAnimAt(_apB.H, apClip.Dict, text2, _apOx, _apOy, _apOz, _apOh, flags);
			}
			else
			{
				N.PlayAnim(_apB.H, apClip.Dict, text2, flags);
			}
		}
		_apIssuedAt = now;
		_apNextPoll = now + ((_apStage == 1 && apClip.IsChain) ? 200 : 900);
		_apPhase = ((_apStage == 1 && apClip.IsChain) ? ApPhase.Chain : ApPhase.Verify);
		_apLastPlayAt = now;
		ApLines((_apStage == 1 && apClip.IsChain) ? "playing the enter clip, loop follows" : "clip issued, checking it plays");
		Log.Info(AnimPlayerCore.LogLine(apClip.Dict, text + ((text2 != null && apClip.IsPair) ? ("+" + text2) : ""), ApTargetText(), "issued stage " + _apStage + " attempt " + _apAttempt + " flags " + flags + (flag ? " (play-at-origin)" : " (plain)")));
	}

	private void ApChain(int now)
	{
		AnimPlayerCore.Clip apClip = _apClip;
		if (apClip == null || _apA == null)
		{
			_apPhase = ApPhase.Idle;
			return;
		}
		bool num = N.IsPlayingAnim(_apA.H, apClip.Dict, apClip.Clip1);
		if (num)
		{
			_apEverPlayed = true;
		}
		int num2 = now - _apIssuedAt;
		if ((!num && (_apEverPlayed || num2 >= 900) && num2 >= 400) || num2 >= 5000)
		{
			Log.Info(AnimPlayerCore.LogLine(apClip.Dict, apClip.Clip1, ApTargetText(), (_apEverPlayed ? "enter clip finished" : "enter clip never reported playing (going on to the loop anyway)") + " after " + num2 + " ms"));
			_apStage = 2;
			_apAttempt = 0;
			ApIssue(now);
		}
		else
		{
			_apNextPoll = now + 200;
		}
	}

	private void ApVerify(int now)
	{
		AnimPlayerCore.Clip apClip = _apClip;
		if (apClip == null)
		{
			_apPhase = ApPhase.Idle;
			return;
		}
		string text = ((_apStage == 2) ? apClip.Then : apClip.Clip1);
		string text2 = ((_apStage == 2) ? apClip.ThenPartner : apClip.Partner);
		bool flag = _apA == null || N.IsPlayingAnim(_apA.H, apClip.Dict, text);
		bool flag2 = _apB == null || !apClip.IsPair || string.IsNullOrEmpty(text2) || N.IsPlayingAnim(_apB.H, apClip.Dict, text2);
		if (_apA != null)
		{
			_apA.Playing = flag;
		}
		if (_apB != null)
		{
			_apB.Playing = flag2;
		}
		if (!flag || !flag2)
		{
			if (_apAttempt == 0)
			{
				Log.Info(AnimPlayerCore.LogLine(apClip.Dict, text, ApTargetText(), "not playing yet (A " + (flag ? "yes" : "NO") + (apClip.IsPair ? (", B " + (flag2 ? "yes" : "NO")) : "") + ") - retrying once with the other play call"));
				_apAttempt = 1;
				ApIssue(now);
				return;
			}
			string text3 = ((!flag) ? "ped A" : "ped B") + " is not playing " + ((!flag) ? text : text2) + " (the dictionary loaded, so the clip name is wrong or this clip refuses a human ped)";
			AnimPlayerCore.Results[apClip.Id] = "failed";
			_apState = "NOT PLAYING: " + text3;
			ApLines(_apState);
			Log.Error(AnimPlayerCore.LogLine(apClip.Dict, text, ApTargetText(), "NOT-PLAYING " + text3));
			Status("Clip did not play: " + text3);
			_apPhase = ApPhase.Active;
			_apFail = text3;
		}
		else
		{
			AnimPlayerCore.Results[apClip.Id] = "played";
			_apAttempt = 0;
			_apPhase = ApPhase.Active;
			_apNextPoll = now + 1500;
			string text4 = (_apState = "playing" + (apClip.IsPair ? " on both peds" : "") + " (IS_ENTITY_PLAYING_ANIM says yes)");
			ApLines(text4);
			Log.Info(AnimPlayerCore.LogLine(apClip.Dict, text + (apClip.IsPair ? ("+" + text2) : ""), ApTargetText(), "PLAYING stage " + _apStage));
			Status(AnimPlayerCore.Short(apClip) + ": " + text4 + ". A pose that looks like a T-pose is a clip that needs a prop / other skeleton - tell me which one.");
		}
	}

	private void ApKeepAlive(int now)
	{
		AnimPlayerCore.Clip apClip = _apClip;
		if (apClip == null)
		{
			return;
		}
		string lastClip = apClip.LastClip;
		string lastPartner = apClip.LastPartner;
		_apNextPoll = now + 1500;
		bool flag = false;
		if (_apA != null && N.Alive(_apA.H) && !N.IsPlayingAnim(_apA.H, apClip.Dict, lastClip) && _apA.Reissue < 3)
		{
			_apA.Reissue++;
			flag = true;
			Log.Info(AnimPlayerCore.LogLine(apClip.Dict, lastClip, "ped A", "dropped by the ped, re-issue " + _apA.Reissue + "/" + 3));
		}
		if (_apB != null && apClip.IsPair && N.Alive(_apB.H) && !string.IsNullOrEmpty(lastPartner) && !N.IsPlayingAnim(_apB.H, apClip.Dict, lastPartner) && _apB.Reissue < 3)
		{
			_apB.Reissue++;
			flag = true;
			Log.Info(AnimPlayerCore.LogLine(apClip.Dict, lastPartner, "ped B", "dropped by the ped, re-issue " + _apB.Reissue + "/" + 3));
		}
		if (!flag)
		{
			return;
		}
		int flags = AnimPlayerCore.FlagsFor(apClip, (!apClip.IsChain) ? 1 : 2);
		if (_apA != null)
		{
			if (apClip.IsPair)
			{
				N.PlayAnimAt(_apA.H, apClip.Dict, lastClip, _apOx, _apOy, _apOz, _apOh, flags);
			}
			else
			{
				N.PlayAnim(_apA.H, apClip.Dict, lastClip, flags);
			}
		}
		if (_apB != null && apClip.IsPair && !string.IsNullOrEmpty(lastPartner))
		{
			N.PlayAnimAt(_apB.H, apClip.Dict, lastPartner, _apOx, _apOy, _apOz, _apOh, flags);
		}
	}

	private void ApLines(string state)
	{
		AnimPlayerCore.Clip apClip = _apClip;
		_apState = state;
		_apLines = new List<string>();
		if (apClip != null)
		{
			_apLines.Add("ANIM PLAYER: " + apClip.Dict + " / " + apClip.Clip1 + (apClip.IsChain ? (" > " + apClip.Then) : "") + "   [" + AnimPlayerCore.CertText(apClip) + "]");
			if (apClip.IsPair)
			{
				_apLines.Add("Ped A = " + apClip.RoleA + " plays " + apClip.Clip1 + (apClip.IsChain ? (" > " + apClip.Then) : ""));
				_apLines.Add("Ped B = " + apClip.RoleB + " plays " + apClip.Partner + (apClip.IsChain ? (" > " + apClip.ThenPartner) : "") + "   (partner clip found)");
			}
			else if (apClip.Group == "Two-person pairs")
			{
				_apLines.Add("NO partner clip exists for this one: only ped A plays it.");
			}
			else
			{
				_apLines.Add("One ped plays it (" + ((_apMode == "spawn") ? "spawned in front of you" : ((_apMode == "me") ? "you" : "nearest ped")) + ").");
			}
			_apLines.Add("state: " + state);
			_apLines.Add("Stop: menu > Animation player > STOP / RESET");
		}
	}

	private void ApDraw()
	{
		for (int i = 0; i < _apLines.Count; i++)
		{
			Gfx.Text(_apLines[i], 0.02f, 0.8f + (float)i * 0.024f, 0.27f, (i == 0) ? 255 : 245, (i == 0) ? 255 : 225, (i == 0) ? 255 : 160, 255);
		}
	}

	private bool CombatSceneRunning()
	{
		if (_cgp == null)
		{
			if (_gs != null)
			{
				return _gs.OwnsScene;
			}
			return false;
		}
		return true;
	}

	private string GritDir()
	{
		try
		{
			return Path.GetDirectoryName(Log.FilePath);
		}
		catch
		{
			return null;
		}
	}

	private void GritWrite(string line)
	{
		Log.Info(line);
		try
		{
			string text = GritDir();
			if (text != null)
			{
				File.AppendAllText(Path.Combine(text, "TestBench-grit.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + line + Environment.NewLine);
			}
		}
		catch
		{
		}
	}

	private void EndGritSession(string why)
	{
		if (_gs != null)
		{
			GritSession gs = _gs;
			try
			{
				GritFinish(gs, why, Now);
			}
			catch (Exception ex)
			{
				Log.Error("[GRITLOG] finish: " + ex.Message);
			}
			_gs = null;
		}
	}

	private string StartCombat(string code, string rowId)
	{
		if (!GritLogCore.Enabled)
		{
			return GritLogCore.OffText();
		}
		if (!GritLogCore.Scenario(code, out var enemies, out var riders))
		{
			return "unknown combat scene " + code;
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		_cgp = null;
		ClearEarlierSpawns("combat", legacy: false);
		if (_jobs.Count + 2 > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		float num = SetupCore.Dist(28f);
		float dist = Math.Min(7f, num / 2f);
		_cgp = new CombatPending
		{
			Code = code,
			RowId = rowId,
			WantE = enemies,
			WantR = riders,
			QueuedAt = Now
		};
		Queue("crew", riders, dist, rowId, 0f, exact: true);
		Queue("gritfoe", enemies, num, rowId, 0f, exact: true);
		Log.Info("[GRITLOG] start combat " + code + " row=" + rowId + " " + enemies + " enemies at " + num.ToString("0") + " m, " + riders + " riders at " + dist.ToString("0") + " m. Outfit=" + Bridges.OutfitUp + " Hostage=" + Bridges.HostageUp + " Wounds=" + Bridges.WoundsUp + " SpawnArmed=" + SpawnCore.Armed + " " + SetupCore.Describe() + " | Row 9 is not changed, no forced surrender, no scripted hit");
		string text = ((!Bridges.HostageUp) ? " Hostage is not running: there is no grit to read." : "");
		string text2 = ((Bridges.HostageExcludeTestRiders() != 0) ? (" " + GritLogCore.ExcludedNote()) : "");
		return "Spawning the " + GritLogCore.StartNote(code) + " scene..." + text + text2;
	}

	private void NoteCombatPed(string role, int ped, string rowId)
	{
		if (_cgp != null && !(rowId != _cgp.RowId) && N.Alive(ped))
		{
			if (role == "crew" && !_cgp.R.Contains(ped))
			{
				_cgp.R.Add(ped);
			}
			else if (role == "gritfoe" && !_cgp.E.Contains(ped))
			{
				_cgp.E.Add(ped);
			}
		}
	}

	private string RiderLabel(int ped, int idx)
	{
		string text = "";
		try
		{
			text = RiderNames.Who(ped, RiderNames.Enabled);
		}
		catch
		{
		}
		return "R" + (idx + 1) + (string.IsNullOrEmpty(text) ? "" : (" " + text));
	}

	private void CombatTick(int now)
	{
		CombatPending cgp = _cgp;
		if (cgp != null)
		{
			if (cgp.E.Count >= cgp.WantE && cgp.R.Count >= cgp.WantR)
			{
				_cgp = null;
				int pl = N.PlayerPed();
				foreach (int item in cgp.R)
				{
					string text = Bridges.RideTemp(item, "Test rider");
					Log.Info("[GRITLOG] RideTemp ped=" + item + " -> " + text);
				}
				_crewGroupsAt = 0;
				RelinkFoes(pl);
				for (int i = 0; i < cgp.E.Count; i++)
				{
					if (cgp.R.Count > 0)
					{
						N.CombatPed(cgp.E[i], cgp.R[i % cgp.R.Count]);
					}
				}
				for (int j = 0; j < cgp.R.Count; j++)
				{
					if (cgp.E.Count > 0)
					{
						N.CombatPed(cgp.R[j], cgp.E[j % cgp.E.Count]);
					}
				}
				StartGritSession("combat " + cgp.Code + " (" + cgp.WantE + " enemies v " + cgp.WantR + " riders)", cgp.RowId, ownsScene: true, cgp.R, cgp.E, now);
			}
			else if (now - cgp.QueuedAt > 40000)
			{
				Log.Info("[GRITLOG] combat " + cgp.Code + " aborted: spawned " + cgp.E.Count + "/" + cgp.WantE + " enemies and " + cgp.R.Count + "/" + cgp.WantR + " riders in 40 s");
				Status("Combat grit: the men did not all spawn (TestBench.log).");
				_cgp = null;
			}
		}
		else if (_gs != null)
		{
			GritTick(_gs, now);
		}
	}

	private void StartGritSession(string name, string rowId, bool ownsScene, List<int> riders, List<int> foes, int now)
	{
		if (GritLogCore.Enabled)
		{
			if (_gs != null)
			{
				EndGritSession("a new scene started");
			}
			GritSession gritSession = new GritSession
			{
				Name = name,
				RowId = rowId,
				OwnsScene = ownsScene,
				StartedAt = now,
				NextLogAt = now + 1000,
				NextRiderAt = now
			};
			for (int i = 0; i < foes.Count; i++)
			{
				gritSession.Foes.Add(new GritFoe
				{
					Ped = foes[i],
					Label = "E" + (i + 1),
					T = new GritLogCore.Track
					{
						Label = "E" + (i + 1),
						Ped = foes[i]
					}
				});
			}
			for (int j = 0; j < riders.Count; j++)
			{
				gritSession.Riders.Add(new GritRider
				{
					Ped = riders[j],
					Label = RiderLabel(riders[j], j)
				});
			}
			try
			{
				string text = Path.Combine(GritDir() ?? "", "Hostage.log");
				gritSession.LogOffset = (File.Exists(text) ? new FileInfo(text).Length : 0);
			}
			catch
			{
				gritSession.LogOffset = 0L;
			}
			gritSession.ExclCfg = Bridges.HostageExcludeTestRiders();
			_gs = gritSession;
			GritWrite("[GRITLOG] ==== SCENE START " + name + " row=" + rowId + " | " + foes.Count + " enemies, " + riders.Count + " riders | " + SetupCore.Describe() + " | Hostage=" + Bridges.HostageUp + " Wounds=" + Bridges.WoundsUp + " Outfit=" + Bridges.OutfitUp + " grit Mode=" + Bridges.LiveGrit(0).Mode + " | Hostage ExcludeTestRiders=" + ((gritSession.ExclCfg == 1) ? "ON" : ((gritSession.ExclCfg == 0) ? "off" : "unknown")));
			GritWrite("[GRITLOG] who: " + string.Join(", ", gritSession.Foes.Select((GritFoe f) => f.Label + "=ped " + f.Ped)) + " | " + string.Join(", ", gritSession.Riders.Select((GritRider r) => r.Label + "=ped " + r.Ped)));
			if (gritSession.ExclCfg != 0)
			{
				GritWrite("[GRITLOG] " + GritLogCore.ExcludedNote());
				gritSession.NoteLogged = true;
			}
			Status("Combat grit running: " + foes.Count + " enemies vs " + riders.Count + " riders. [GRITLOG] lines in TestBench-grit.log." + ((gritSession.ExclCfg != 0) ? " Hostage does not count Test riders as crew pressure: crew / surround / outnumbered read 0." : ""));
		}
	}

	private void GritReadHostageLog(GritSession s, int now)
	{
		try
		{
			string path = Path.Combine(GritDir() ?? "", "Hostage.log");
			if (!File.Exists(path))
			{
				return;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			if (fileStream.Length < s.LogOffset)
			{
				s.LogOffset = 0L;
			}
			long num = fileStream.Length - s.LogOffset;
			if (num <= 0)
			{
				return;
			}
			fileStream.Seek(s.LogOffset, SeekOrigin.Begin);
			byte[] array = new byte[(int)Math.Min(num, 262144L)];
			int n = fileStream.Read(array, 0, array.Length);
			int consumed;
			List<string> list = GritLogCore.WholeLines(array, n, out consumed);
			s.LogOffset += consumed;
			foreach (string item in list)
			{
				GritLogCore.Decision d = GritLogCore.ParseDecision(item);
				if (d != null)
				{
					d.ReadAt = now;
					GritFoe gritFoe = s.Foes.FirstOrDefault((GritFoe x) => x.Ped == d.Ped);
					if (gritFoe != null)
					{
						s.Dec[d.Ped] = d;
						GritWrite("[GRITLOG] hostage decided " + gritFoe.Label + " ped=" + d.Ped + ": " + ((d.Kind == "gave") ? "GAVE UP" : "holds out") + " | " + d.Verdict + " | health " + d.Health.ToString("0.00", CultureInfo.InvariantCulture) + ", pressure " + d.PressureHave + "/" + d.PressureNeed + ", crew " + d.Crew + " within " + d.RangeM + " m, allies " + d.Allies + " (" + d.Healthy + " healthy), ratio " + d.RatioCrew + ":" + d.RatioHealthy + ", surround +" + d.Surround + (d.Outnumbered ? ", outnumbered +3" : "") + ", bar " + d.Bar + " vs th " + d.Th + (d.TestRiderExcluded ? " | a test rider was excluded from the crew count" : ""));
					}
				}
			}
		}
		catch
		{
		}
	}

	private int CountWounds(string q)
	{
		if (string.IsNullOrEmpty(q))
		{
			return -1;
		}
		int num = q.IndexOf("wounds=", StringComparison.Ordinal);
		if (num < 0)
		{
			return 0;
		}
		string text = q.Substring(num + 7);
		int num2 = text.IndexOf(';');
		if (num2 >= 0)
		{
			text = text.Substring(0, num2);
		}
		if (text.Length != 0)
		{
			return text.Split('|').Length;
		}
		return 0;
	}

	private void GritTick(GritSession s, int now)
	{
		if (now - s.NextLogAt < 0)
		{
			return;
		}
		s.NextLogAt = now + 1000;
		int tSec = (now - s.StartedAt) / 1000;
		GritReadHostageLog(s, now);
		int num = N.PlayerPed();
		float x;
		float y;
		float z;
		bool flag = Bridges.LiveCamp(out x, out y, out z);
		List<GritRider> list = s.Riders.Where((GritRider r) => N.Alive(r.Ped)).ToList();
		foreach (GritFoe fo in s.Foes)
		{
			int ped = fo.Ped;
			bool flag2 = N.Exists(ped);
			bool flag3 = flag2 && N.IsDead(ped);
			int hp = (flag2 ? N.Health(ped) : 0);
			int num2 = ((!flag2) ? 1 : Math.Max(1, N.MaxHealth(ped)));
			string text = ((flag2 && !flag3) ? Bridges.BodyState(ped) : "");
			bool down = (flag2 && !flag3 && N.IsRagdoll(ped)) || (text != "" && text != "awake");
			bool num3 = flag2 && !flag3 && (N.IsHogtied(ped) || N.IsBeingHogtied(ped));
			bool flag4 = flag2 && !flag3 && Bridges.BoundByHostage(ped);
			bool flag5 = flag2 && !flag3 && Bridges.HeldByHostage(ped);
			bool flag6 = num3 || flag4;
			bool handsUp = flag5 && !flag6;
			bool fleeing = flag2 && !flag3 && N.IsFleeing(ped);
			string text2 = GritLogCore.ClassifyState(flag2, flag3, flag6, handsUp, fleeing, down);
			double num4 = GritLogCore.HpFrac(hp, num2);
			bool heldList = flag2 && !flag3 && Bridges.FindHostage(ped) != null;
			LeadCore.Snap snap = ((flag2 && !flag3 && (flag6 || flag5)) ? Bridges.LiveLead(ped) : null);
			bool flag7 = false;
			if (flag && flag2 && !flag3)
			{
				Vector3 vector = N.Coords(ped);
				float num5 = vector.X - x;
				float num6 = vector.Y - y;
				flag7 = num5 * num5 + num6 * num6 <= 400f;
			}
			fo.T.Observe(tSec, text2, num4, flag6, heldList, snap?.Leading ?? false, flag7 || (snap?.Arrived ?? false));
			GritLogCore.Sample sample = new GritLogCore.Sample
			{
				TSec = tSec,
				Label = fo.Label,
				Ped = ped,
				State = text2,
				Hp = hp,
				MaxHp = num2,
				ExclCfg = s.ExclCfg
			};
			if (flag2 && !flag3)
			{
				sample.Wounds = (Bridges.WoundsUp ? CountWounds(Bridges.WoundsQuery(ped)) : (-1));
			}
			if (s.Dec.TryGetValue(ped, out var value))
			{
				sample.D = value;
				sample.DAgeSec = Math.Max(0, (now - value.ReadAt) / 1000);
			}
			if (flag2 && !flag3)
			{
				GritCore.Snap snap2 = Bridges.LiveGrit(ped);
				if (snap2.HasEval)
				{
					sample.LiveBar = snap2.Grit;
					sample.LiveTh = snap2.Threshold;
					sample.LiveGate = snap2.Gate;
				}
				Vector3 vector2 = N.Coords(ped);
				foreach (GritRider item in list)
				{
					if (N.HasWeaponInHand(item.Ped))
					{
						Vector3 vector3 = N.Coords(item.Ped);
						float num7 = vector3.X - vector2.X;
						float num8 = vector3.Y - vector2.Y;
						if (num7 * num7 + num8 * num8 <= 400f)
						{
							sample.RidersNear++;
						}
					}
				}
				foreach (GritFoe fo2 in s.Foes)
				{
					if (fo2 == fo || !N.Alive(fo2.Ped))
					{
						continue;
					}
					Vector3 vector4 = N.Coords(fo2.Ped);
					float num9 = vector4.X - vector2.X;
					float num10 = vector4.Y - vector2.Y;
					if (!(num9 * num9 + num10 * num10 > 400f))
					{
						sample.AlliesNear++;
						if (GritLogCore.HpFrac(N.Health(fo2.Ped), Math.Max(1, N.MaxHealth(fo2.Ped))) >= 0.6499999761581421)
						{
							sample.HealthyNear++;
						}
					}
				}
			}
			if (!s.NoteLogged && GritLogCore.TestRidersHidden(sample))
			{
				GritWrite("[GRITLOG] " + GritLogCore.ExcludedNote());
				s.NoteLogged = true;
			}
			if (fo.LastState != text2)
			{
				Status(GritLogCore.StatusEvent(fo.Label, text2, num4, tSec));
				fo.LastState = text2;
			}
			if (!(text2 == "gone") || tSec % 5 == 0)
			{
				GritWrite(GritLogCore.Format(sample));
			}
			for (int i = 0; i < s.Riders.Count; i++)
			{
				GritRider gritRider = s.Riders[i];
				if (N.DamagedBy(ped, gritRider.Ped))
				{
					s.Shots.Add(gritRider.Label.Split(' ')[0] + " hit " + fo.Label);
				}
				if (N.DamagedBy(gritRider.Ped, ped))
				{
					s.Shots.Add(fo.Label + " hit " + gritRider.Label.Split(' ')[0]);
				}
			}
			if (num != 0 && N.DamagedBy(ped, num))
			{
				s.Shots.Add("you hit " + fo.Label);
			}
		}
		if (now - s.NextRiderAt >= 0)
		{
			s.NextRiderAt = now + 5000;
			foreach (GritRider rider in s.Riders)
			{
				bool flag8 = N.Exists(rider.Ped);
				bool flag9 = flag8 && N.IsDead(rider.Ped);
				object obj;
				if (flag8)
				{
					if (!flag9)
					{
						string text3 = Bridges.BodyState(rider.Ped);
						obj = (((text3 != null && text3 != "" && text3 != "awake") || N.IsRagdoll(rider.Ped)) ? "down" : "fighting");
					}
					else
					{
						obj = "dead";
					}
				}
				else
				{
					obj = "gone";
				}
				string text4 = (string)obj;
				GritWrite("[GRITLOG] t=" + tSec + "s " + rider.Label + " ped=" + rider.Ped + " state=" + text4 + " hp=" + (flag8 ? (N.Health(rider.Ped) + "/" + N.MaxHealth(rider.Ped)) : "-"));
			}
		}
		bool flag10 = list.Any(delegate(GritRider r)
		{
			string text5 = Bridges.BodyState(r.Ped);
			return text5 == "" || text5 == "awake";
		});
		if (!s.FightDone)
		{
			bool flag11 = s.Foes.All((GritFoe f) => f.T.Resolved(tSec));
			if (flag11 || !flag10 || now - s.StartedAt > 180000)
			{
				s.FightDone = true;
				s.FightEndedAt = now;
				GritWrite("[GRITLOG] fight over at t=" + tSec + " s (" + (flag11 ? "every enemy resolved" : ((!flag10) ? "no rider left standing" : ("time limit " + 180 + " s"))) + "). Now watching the after-fight steps (tie / hold / camp) for up to " + 150 + " s.");
				Status("Fight over. Watching tie / hold / camp for the men who gave up. Summary in TestBench-grit.log.");
			}
		}
		else if (GritLogCore.AfterDone(s.Foes.Select((GritFoe f) => f.T), now - s.FightEndedAt))
		{
			EndGritSession("after-fight watch done");
		}
		else if (now - s.StartedAt > 360000)
		{
			EndGritSession("time limit");
		}
	}

	private void GritFinish(GritSession s, string why, int now)
	{
		int durationSec = (now - s.StartedAt) / 1000;
		List<GritLogCore.Track> list = s.Foes.Select((GritFoe f) => f.T).ToList();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (GritRider rider in s.Riders)
		{
			if (!N.Exists(rider.Ped) || N.IsDead(rider.Ped))
			{
				num3++;
				continue;
			}
			string text = Bridges.BodyState(rider.Ped);
			if ((text != "" && text != "awake") || N.IsRagdoll(rider.Ped))
			{
				num2++;
			}
			else
			{
				num++;
			}
		}
		GritWrite(GritLogCore.SummaryLine(s.Name, durationSec, list, num, num2, num3, s.Shots));
		foreach (GritLogCore.Track item in list)
		{
			GritWrite("[GRITLOG] steps " + GritLogCore.StepsLine(item));
		}
		if (s.ExclCfg != 0)
		{
			GritWrite("[GRITLOG] " + GritLogCore.ExcludedNote());
		}
		GritWrite("[GRITLOG] ==== SCENE END " + s.Name + " (" + why + ")");
		string text2 = list.Count((GritLogCore.Track t) => t.GaveUp) + " of " + list.Count + " enemies gave up, " + list.Count((GritLogCore.Track t) => t.Outcome() == "died fighting") + " died fighting, " + list.Count((GritLogCore.Track t) => t.Outcome() == "fled") + " fled.";
		Status("Combat grit done: " + text2 + " Details: TestBench-grit.log [GRITLOG].");
	}

	private void SimOnCombatBegin(Scene s, int now)
	{
		if (!SetupCore.OnCombat() || !GritLogCore.Enabled)
		{
			return;
		}
		if (N.Alive(s.Enemy))
		{
			N.CanRagdoll(s.Enemy, on: true);
			N.FleeAttr(s.Enemy, 0, on: true);
			N.CombatMove(s.Enemy, 1);
			if (N.Alive(s.Crew))
			{
				N.CombatPed(s.Enemy, s.Crew);
			}
		}
		List<int> list = new List<int>();
		if (s.Enemy != 0)
		{
			list.Add(s.Enemy);
		}
		if (s.Threat != 0)
		{
			list.Add(s.Threat);
		}
		List<int> list2 = new List<int>();
		if (s.Crew != 0)
		{
			list2.Add(s.Crew);
		}
		StartGritSession("surrender row " + s.RowId + " (" + s.Kind + ") under Setup: on combat", s.RowId, ownsScene: false, list2, list, now);
		Log.Info("[GRITLOG] Setup 'on combat': no scripted hit, no hold fire, the enemy fights back; Hostage's grit decides");
	}

	private void EndCrewDrop()
	{
		if (_cd != null && _cd.Row9Restore)
		{
			if (!Bridges.TrySetCrewPriority(_cd.Row9Was, out var _, out var _, out var err))
			{
				Log.Info("[CREWDROPTEST] could not put F3 row 9 back: " + err);
			}
			else
			{
				Log.Info("[CREWDROPTEST] F3 row 9 restored to " + SimCore.PrioName(_cd.Row9Was));
			}
		}
		_cd = null;
	}

	private string StartCrewDrop(string rowId, bool far = false)
	{
		if (!CrewDropTestCore.Enabled)
		{
			return CrewDropTestCore.Off();
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		if (_cd != null)
		{
			EndCrewDrop();
		}
		ClearEarlierSpawns("crewdrop", legacy: false);
		if (_jobs.Count + CrewDropTestCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		_cd = new CrewDropScene
		{
			RowId = rowId,
			Phase = 0,
			Far = far
		};
		string text = "";
		if (SimCore.SceneSetsRow9)
		{
			if (Bridges.TrySetCrewPriority(0, out var previous, out var _, out var err))
			{
				_cd.Row9Restore = true;
				_cd.Row9Was = previous;
				text = " " + SimCore.Row9Toast(previous, set: true);
				Log.Info("[CREWDROPTEST] F3 row 9 set to " + SimCore.PrioName(0) + " for this test (was " + SimCore.PrioName(previous) + ")");
			}
			else
			{
				text = " " + SimCore.Row9Toast(0, set: false) + ((err != null) ? (" " + err) : "");
				Log.Info("[CREWDROPTEST] could not set F3 row 9: " + err);
			}
		}
		if (far)
		{
			float dist = 6f;
			float sideDeg = 0f;
			Queue("crew", 1, dist, rowId, sideDeg, exact: true);
			dist = 31f;
			sideDeg = 0f;
			Queue("planted", 1, dist, rowId, sideDeg, exact: true);
		}
		else
		{
			float dist = 5f;
			float sideDeg = -20f;
			Queue("crew", 1, dist, rowId, sideDeg, exact: true);
			dist = 9f;
			sideDeg = 20f;
			Queue("planted", 1, dist, rowId, sideDeg, exact: true);
		}
		Log.Info("[CREWDROPTEST] start crewdrop row=" + rowId + " far=" + far + " Outfit=" + Bridges.OutfitUp + " Hostage=" + Bridges.HostageUp + " SceneSetsRow9=" + SimCore.SceneSetsRow9 + " SpawnArmed=" + SpawnCore.Armed);
		string text2 = ((!Bridges.OutfitUp || !Bridges.HostageUp) ? " Need Outfit and Hostage 0.6.105 for the real path." : "");
		return "Spawning the " + CrewDropTestCore.StartNote() + " scene..." + text2 + text;
	}

	private void NoteCrewDropPed(string role, int ped, string rowId)
	{
		if (_cd != null && (!(rowId != "crewdrop") || !(rowId != "crewdropfar")) && N.Alive(ped))
		{
			if (role == "crew")
			{
				_cd.Crew = ped;
			}
			else if (role == "planted")
			{
				_cd.Enemy = ped;
			}
		}
	}

	private void CrewDropSay(CrewDropScene s, string msg)
	{
		if (!(s.Last == msg))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[CREWDROPTEST] " + msg);
		}
	}

	private static float CdDist(int a, int b)
	{
		try
		{
			Vector3 vector = N.Coords(a);
			Vector3 vector2 = N.Coords(b);
			float num = vector.X - vector2.X;
			float num2 = vector.Y - vector2.Y;
			float num3 = vector.Z - vector2.Z;
			return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		}
		catch
		{
			return -1f;
		}
	}

	private void CrewDropTick(int now)
	{
		CrewDropScene cd = _cd;
		if (cd == null)
		{
			return;
		}
		if (cd.Phase == 0)
		{
			if (cd.Crew == 0 || cd.Enemy == 0)
			{
				return;
			}
			if (!N.Alive(cd.Crew) || !N.Alive(cd.Enemy))
			{
				Log.Info("[CREWDROPTEST] spawn did not leave a living crew or enemy - aborted");
				EndCrewDrop();
				return;
			}
			cd.Phase = 1;
			cd.StartedAt = now;
			int pl = N.PlayerPed();
			PlantEnemy(cd.Enemy);
			string text = Bridges.RideTemp(cd.Crew, "Test rider");
			Log.Info("[CREWDROPTEST] begin crew=" + cd.Crew + " enemy=" + cd.Enemy + " RideTemp=" + text + " SpawnArmed=" + SpawnCore.Armed);
			switch (text)
			{
			case "ok":
			case "already":
			case "ok-pending":
				cd.Attached = true;
				_crewGroupsAt = 0;
				RelinkFoes(pl);
				break;
			}
			if (N.Alive(cd.Crew) && N.Alive(cd.Enemy))
			{
				N.CombatPed(cd.Crew, cd.Enemy);
			}
			Status(CrewDropTestCore.WatchIntro());
			return;
		}
		if (cd.Phase == 1 && !cd.Attached && N.Alive(cd.Crew) && N.Alive(cd.Enemy))
		{
			string text2 = Bridges.RideTemp(cd.Crew, "Test rider");
			Log.Info("[CREWDROPTEST] RideTemp ped=" + cd.Crew + " -> " + text2);
			switch (text2)
			{
			case "ok":
			case "already":
			case "ok-pending":
				cd.Attached = true;
				_crewGroupsAt = 0;
				RelinkFoes(N.PlayerPed());
				N.CombatPed(cd.Crew, cd.Enemy);
				break;
			default:
				if (now - cd.StartedAt > 4000)
				{
					CrewDropSay(cd, "FAIL: Outfit did not take the test rider (" + text2 + ").");
					EndCrewDrop();
				}
				break;
			}
			return;
		}
		bool flag = !N.Exists(cd.Enemy) || N.IsDead(cd.Enemy);
		bool flag2 = !N.Alive(cd.Crew) || CrewDropCrewDown();
		string bodyState = (flag ? "" : Bridges.BodyState(cd.Enemy));
		bool crewGun = N.Alive(cd.Crew) && N.HasWeaponInHand(cd.Crew);
		bool flag3 = !flag && N.HasWeaponInHand(cd.Enemy);
		bool held = !flag && Bridges.HeldByHostage(cd.Enemy);
		if (!cd.WoundGiven && !flag && !flag2 && cd.Attached && CrewDropTestCore.MayWound(N.Exists(cd.Enemy), flag, bodyState, N.IsRagdoll(cd.Enemy), N.IsHogtied(cd.Enemy), N.IsAttached(cd.Enemy), held) && CrewDropTestCore.ReadyToWound(CdDist(cd.Crew, cd.Enemy), crewGun, flag3, cd.Far))
		{
			bool flag4 = Bridges.WoundsCmd("wound", cd.Enemy, "Fracture@LThigh");
			cd.WoundGiven = true;
			cd.WoundAt = now;
			cd.GunAtWound = flag3;
			cd.WoundDist = CdDist(cd.Crew, cd.Enemy);
			Log.Info("[CREWDROPTEST] standing wound Fracture@LThigh on ped=" + cd.Enemy + " -> " + (flag4 ? "ok" : "Wounds not running / refused") + " crewDist=" + CdDist(cd.Crew, cd.Enemy).ToString("0.0") + " crewGun=" + crewGun + " enemyGun=" + flag3);
			if (!flag4)
			{
				CrewDropSay(cd, "FAIL: Wounds is not running - cannot give the fracture.");
				EndCrewDrop();
				return;
			}
			CrewDropSay(cd, "He has a thigh fracture. Do not aim. Waiting for the crew drop...");
		}
		if (cd.WoundGiven && !cd.CantStand && !flag && now - cd.QueryAt >= 500)
		{
			cd.QueryAt = now;
			if (CrewDropTestCore.QueryCantStand(Bridges.WoundsQuery(cd.Enemy)))
			{
				cd.CantStand = true;
				Log.Info("[CREWDROPTEST] Wounds says cantstand=1 ped=" + cd.Enemy + " after " + (now - cd.WoundAt) + " ms");
			}
		}
		CrewDropTestCore.Snap s = new CrewDropTestCore.Snap
		{
			CrewDown = flag2,
			EnemyDead = flag,
			WoundGiven = cd.WoundGiven,
			CantStand = cd.CantStand,
			Held = held,
			EnemyGun = flag3,
			GunAtWound = cd.GunAtWound,
			CrewGun = crewGun,
			SinceWoundMs = (cd.WoundGiven ? (now - cd.WoundAt) : 0),
			SinceStartMs = now - cd.StartedAt
		};
		string text3 = CrewDropTestCore.Judge(s);
		if (text3 != null)
		{
			if (cd.Far && text3.StartsWith("PASS:"))
			{
				text3 = text3 + " Your rider was " + cd.WoundDist.ToString("0") + " m away when he was downed" + (CrewDropTestCore.FarProof(cd.WoundDist) ? " (more than the old 12 m)." : " (not far enough to prove the new range - run again).");
			}
			CrewDropSay(cd, text3);
			if (text3.StartsWith("PASS:") || text3.StartsWith("FAIL:"))
			{
				EndCrewDrop();
				return;
			}
		}
		if (now - cd.StartedAt > 60000 && cd.Last != "timeout")
		{
			CrewDropSay(cd, CrewDropTestCore.TimeoutText(s));
			cd.Last = "timeout";
			EndCrewDrop();
		}
	}

	private bool CrewDropCrewDown()
	{
		CrewDropScene cd = _cd;
		if (cd == null || !N.Exists(cd.Crew))
		{
			return true;
		}
		try
		{
			string text = Bridges.BodyState(cd.Crew);
			return N.IsRagdoll(cd.Crew) || (!string.IsNullOrEmpty(text) && text != "awake");
		}
		catch
		{
			return false;
		}
	}

	private string DspJsonPath()
	{
		try
		{
			object o = Bridges.HostageScript();
			string text = null;
			try
			{
				text = Bridges.Field(Bridges.Field(o, "Cfg"), "CuffSaveDir") as string;
			}
			catch
			{
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rockstar Games", "Red Dead Redemption 2", "Hostage");
			}
			return Path.Combine(text.Trim(), "hostages.json");
		}
		catch
		{
			return null;
		}
	}

	private string DspReadJson()
	{
		try
		{
			string text = DspJsonPath();
			return (text != null && File.Exists(text)) ? File.ReadAllText(text) : "";
		}
		catch
		{
			return "";
		}
	}

	private List<int> DspTrackedPeds()
	{
		List<int> list = new List<int>();
		try
		{
			object obj = Bridges.HostageScript();
			if (obj == null)
			{
				return list;
			}
			if (!(Bridges.Field(obj, "List") is IEnumerable enumerable))
			{
				return list;
			}
			foreach (object item in enumerable)
			{
				if (item == null)
				{
					continue;
				}
				object obj2 = Bridges.Field(item, "Finished");
				if (obj2 == null || !Convert.ToBoolean(obj2))
				{
					object obj3 = Bridges.Field(item, "Ped");
					if (obj3 != null)
					{
						list.Add(Convert.ToInt32(obj3));
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private bool DspStillTracked(int ped)
	{
		return DspTrackedPeds().Contains(ped);
	}

	private int DspMemberKind(int ped)
	{
		try
		{
			if (!Bridges.IsMember(ped))
			{
				return 0;
			}
			if (Bridges.Field(Bridges.Outfit(), "_posse") is IEnumerable enumerable)
			{
				foreach (object item in enumerable)
				{
					object obj = Bridges.Field(item, "Ped");
					if (obj != null && Convert.ToInt32(obj) == ped)
					{
						return ((Bridges.Field(Bridges.Field(item, "M"), "Id") as string) ?? "").StartsWith("tb-sim-", StringComparison.Ordinal) ? 1 : 2;
					}
				}
			}
			return 2;
		}
		catch
		{
			return 2;
		}
	}

	private bool DspOutfitCaptive(int ped)
	{
		try
		{
			return Bridges.Get("OutfitMod.v1.IsCaptive") is Func<int, bool> func && func(ped);
		}
		catch
		{
			return false;
		}
	}

	private string DspRoleOf(int ped)
	{
		Man man = _men.FirstOrDefault((Man x) => x.Ped == ped);
		if (man != null && !string.IsNullOrEmpty(man.Role))
		{
			return man.Role;
		}
		if (_squad.Any((SqRider s) => s.Ped == ped) || _sqPending.Contains(ped))
		{
			return "squad-rider";
		}
		return "test-spawn";
	}

	private DspBatch DspBuild(string scope, float radius, HashSet<int> only = null)
	{
		DspBatch dspBatch = new DspBatch
		{
			Scope = scope,
			Key = scope + ":" + radius.ToString("0")
		};
		int num = N.PlayerPed();
		Vector3 pp = N.Coords(num);
		int pid = N.PlayerId();
		HashSet<int> cand = new HashSet<int>();
		List<int> order = new List<int>();
		int num2;
		switch (scope)
		{
		default:
			num2 = ((scope == "pick") ? 1 : 0);
			break;
		case "test":
		case "rad":
		case "radall":
			num2 = 1;
			break;
		}
		bool flag = (byte)num2 != 0;
		List<int> list = DspTrackedPeds();
		try
		{
			if (scope != "pick")
			{
				foreach (int item in DspReg.Mine.Keys.ToList())
				{
					Add(item);
				}
			}
			if (flag)
			{
				Ped[] allPeds = World.GetAllPeds();
				for (int j = 0; j < allPeds.Length; j++)
				{
					int handle = allPeds[j].Handle;
					if (handle == 0 || handle == num)
					{
						continue;
					}
					float num3 = N.Coords(handle).DistanceTo(pp);
					if (scope == "test" && num3 > 400f)
					{
						continue;
					}
					switch (scope)
					{
					case "pick":
						if (num3 <= DespawnCore.PickRangeM && (only?.Contains(handle) ?? DspN.AimedAt(pid, handle)))
						{
							Add(handle);
						}
						continue;
					case "rad":
					case "radall":
						if (num3 > radius)
						{
							continue;
						}
						break;
					}
					Add(handle);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[DESPAWN] scan: " + ex.Message);
		}
		if (scope == "pick" && order.Count > 1)
		{
			order = order.OrderBy((int h) => N.Coords(h).DistanceTo(pp)).Take(1).ToList();
		}
		foreach (int item2 in order)
		{
			DespawnCore.Facts facts = new DespawnCore.Facts();
			facts.Exists = N.Exists(item2);
			if (facts.Exists)
			{
				facts.Player = N.IsPlayer(item2);
				facts.Dead = N.IsDead(item2);
				facts.Human = N.IsHuman(item2);
				uint num4 = DspN.Model(item2);
				Vector3 vector = N.Coords(item2);
				DspReg.Mine.TryGetValue(item2, out var value);
				facts.ThisSession = value != null && value.Model == num4;
				DespawnCore.Rec rec = null;
				if (!facts.ThisSession && DespawnCore.OldSessions && scope != "pick")
				{
					rec = DespawnCore.OldMatch(DspReg.Old, DspReg.Session, num4, vector.X, vector.Y, vector.Z);
				}
				facts.OldMatch = rec != null;
				bool flag2 = N.IsHogtied(item2);
				bool flag3 = DspN.IsCuffed(item2);
				bool flag4 = false;
				try
				{
					flag4 = Bridges.BoundByHostage(item2);
				}
				catch
				{
				}
				facts.Bound = flag2 || flag3 || flag4;
				facts.Member = DspMemberKind(item2);
				facts.OutfitCaptive = DspOutfitCaptive(item2);
				facts.Picked = scope == "pick" || (scope == "radall" && !list.Contains(item2) && (!N.IsMission(item2) || facts.ThisSession) && !N.OnMount(item2) && !N.InVehicle(item2));
				DespawnCore.Verdict verdict = DespawnCore.Decide(facts);
				bool flag5 = facts.ThisSession || facts.OldMatch || scope == "pick";
				if (verdict == DespawnCore.Verdict.Remove)
				{
					DspItem dspItem = new DspItem
					{
						Ped = item2,
						Role = DspRoleOf(item2),
						Origin = DespawnCore.Origin(facts),
						Dist = vector.DistanceTo(pp),
						Member = facts.Member,
						OldRec = rec,
						Bound = facts.Bound
					};
					if (scope == "radall" && !facts.ThisSession && !facts.OldMatch)
					{
						dspItem.Role = "stranger";
					}
					if (scope == "pick")
					{
						dspItem.Role = ((facts.Member == 1) ? "test-rider" : (list.Contains(item2) ? "hostage" : "picked"));
					}
					dspBatch.Items.Add(dspItem);
				}
				else
				{
					dspBatch.Skipped++;
					if (flag5)
					{
						Log.Info("[DESPAWN] skip ped=" + item2 + " origin=" + DespawnCore.Origin(facts) + ": " + DespawnCore.VerdictText(verdict));
					}
				}
			}
			else if (DspReg.Mine.ContainsKey(item2))
			{
				DspReg.Forget(item2, rewrite: false);
			}
		}
		if (dspBatch.Items.Count > DespawnCore.MaxPerRun)
		{
			Log.Info("[DESPAWN] cap: " + dspBatch.Items.Count + " found, only the nearest " + DespawnCore.MaxPerRun + " this run (MaxPerRun)");
			dspBatch.Skipped += dspBatch.Items.Count - DespawnCore.MaxPerRun;
			dspBatch.Items = dspBatch.Items.OrderBy((DspItem i) => i.Dist).Take(DespawnCore.MaxPerRun).ToList();
		}
		return dspBatch;
		void Add(int h)
		{
			if (h != 0 && cand.Add(h))
			{
				order.Add(h);
			}
		}
	}

	private string DespawnStep(string a1, string a2)
	{
		if (!DespawnCore.Enabled)
		{
			return DespawnCore.OffText();
		}
		string text = (string.IsNullOrEmpty(a1) ? "test" : a1);
		if (text == "self")
		{
			return DspSelfStart();
		}
		if (text != "test" && text != "pick" && text != "rad" && text != "radall")
		{
			return "despawn: give test, pick, rad:<m>, radall:<m> or self.";
		}
		float result = 0f;
		if ((text == "rad" || text == "radall") && !float.TryParse(a2, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			result = 25f;
		}
		result = Math.Max(3f, Math.Min(150f, result));
		if (_dsp != null && _dsp.Phase == 1)
		{
			return "A removal is still running - wait for its result.";
		}
		string text2 = text + ":" + result.ToString("0");
		DspBatch dspBatch = ((_dsp != null && _dsp.Phase == 0 && _dsp.Key == text2 && Now - _dsp.ArmedAt <= DespawnCore.ConfirmMs) ? _dsp : null);
		DspBatch dspBatch2 = DspBuild(text, result, (dspBatch != null && text == "pick") ? new HashSet<int>(dspBatch.Items.Select((DspItem i) => i.Ped)) : null);
		if (dspBatch2.Items.Count == 0)
		{
			_dsp = null;
			Log.Info("[DESPAWN] scope=" + dspBatch2.Key + " nothing to remove (skipped " + dspBatch2.Skipped + ")");
			return DespawnCore.NothingText(text);
		}
		if (dspBatch == null)
		{
			dspBatch2.ArmedAt = Now;
			dspBatch2.Phase = 0;
			_dsp = dspBatch2;
			Log.Info("[DESPAWN] preview scope=" + dspBatch2.Key + " " + dspBatch2.Items.Count + " man(men): " + string.Join(", ", dspBatch2.Items.Select((DspItem i) => i.Ped + "(" + i.Role + "," + i.Origin + "," + i.Dist.ToString("0") + "m)")));
			return DespawnCore.PreviewText(dspBatch2.Items.Count, text, dspBatch2.Skipped, DespawnCore.ConfirmMs / 1000);
		}
		HashSet<int> ids = new HashSet<int>(dspBatch.Items.Select((DspItem i) => i.Ped));
		dspBatch2.Items = dspBatch2.Items.Where((DspItem i) => ids.Contains(i.Ped)).ToList();
		if (dspBatch2.Items.Count == 0)
		{
			_dsp = null;
			return DespawnCore.NothingText(text);
		}
		DspExecute(dspBatch2);
		return "Removing " + dspBatch2.Items.Count + "... (release first, then delete; nobody is shot)";
	}

	private void DspExecute(DspBatch b)
	{
		b.StartedAt = Now;
		b.Phase = 1;
		_dsp = b;
		Log.Info("[DESPAWN] CONFIRMED scope=" + b.Key + " men=" + b.Items.Count + (b.Auto ? " (auto)" : ""));
		foreach (DspItem it in b.Items)
		{
			List<string> list = new List<string>();
			try
			{
				object obj = Bridges.FindHostage(it.Ped);
				it.Tracked = obj != null && DspStillTracked(it.Ped);
				if (obj != null)
				{
					try
					{
						it.PersistId = Bridges.Field(obj, "PersistId") as string;
					}
					catch
					{
					}
				}
				if (it.Member == 1)
				{
					string text = Bridges.DropTempRider(it.Ped);
					list.Add("outfit-temp-rider:" + text);
				}
				if (it.Tracked)
				{
					bool flag = Bridges.HostageCmd("release", it.Ped, "");
					list.Add("hostage-release:" + (flag ? "sent" : "refused"));
				}
				else
				{
					list.Add("hostage:not-tracked");
				}
				Man man = _men.FirstOrDefault((Man x) => x.Ped == it.Ped);
				if (man != null && man.Blip != 0)
				{
					N.RemoveBlip(man.Blip);
					man.Blip = 0;
				}
				string text2 = "";
				try
				{
					text2 = Bridges.BodyState(it.Ped);
				}
				catch
				{
				}
				list.Add("pre:cuffed=" + (DspN.IsCuffed(it.Ped) ? "Y" : "N") + ",hogtied=" + (N.IsHogtied(it.Ped) ? "Y" : "N") + ",ragdoll=" + (N.IsRagdoll(it.Ped) ? "Y" : "N") + ",body=" + (string.IsNullOrEmpty(text2) ? "?" : text2));
			}
			catch (Exception ex)
			{
				list.Add("error:" + ex.Message);
			}
			it.Released = string.Join(" ", list);
		}
		b.ReleaseAt = Now + 1500;
	}

	private void DspFinishItem(DspItem it, DspBatch b)
	{
		List<string> list = new List<string>();
		try
		{
			if (!N.Exists(it.Ped))
			{
				it.Result = "gone already";
				it.Removed = true;
				list.Add("already-gone");
			}
			else if (N.IsDead(it.Ped))
			{
				it.Result = "KEPT: he died meanwhile - dead body handed back to the game";
				N.Release(it.Ped);
			}
			else
			{
				N.BlockEvents(it.Ped, on: false);
				if (DspN.IsCuffed(it.Ped))
				{
					DspN.Uncuff(it.Ped);
					list.Add("uncuffed");
				}
				N.ClearTasksNow(it.Ped);
				list.Add("tasks-cleared");
				if (N.DeleteMine(it.Ped) || !N.Exists(it.Ped))
				{
					it.Removed = true;
					it.Result = "REMOVED (deleted, not shot)";
					list.Add("deleted");
				}
				else
				{
					N.Release(it.Ped);
					it.Result = "KEPT: the game refused the delete - handed back (no longer needed)";
					list.Add("delete-refused");
				}
			}
			if (it.Member == 1)
			{
				_squad.RemoveAll((SqRider s) => s.Ped == it.Ped);
				_sqPending.Remove(it.Ped);
			}
			if (it.Removed)
			{
				_men.RemoveAll((Man m) => m.Ped == it.Ped);
				DspReg.Forget(it.Ped, rewrite: false);
				if (it.OldRec != null)
				{
					DspReg.ForgetOld(it.OldRec);
				}
			}
		}
		catch (Exception ex)
		{
			it.Result = "KEPT: error " + ex.Message;
		}
		it.Done = true;
		Log.Info(DespawnCore.Line(it.Ped, it.Role, it.Origin, it.Dist, it.Released + ((list.Count > 0) ? (" then " + string.Join(",", list)) : ""), it.Result));
	}

	private void DspAutoOld(int now)
	{
		if (!DespawnCore.AutoOnLoad || !DespawnCore.OldSessions || _dspAutoTries >= DespawnCore.AutoTries)
		{
			return;
		}
		if (_dspAutoStart == 0)
		{
			_dspAutoStart = ((now == 0) ? 1 : now);
			_dspAutoNext = _dspAutoStart + DespawnCore.AutoDelayMs;
		}
		else
		{
			if (now - _dspAutoNext < 0)
			{
				return;
			}
			_dspAutoNext = now + DespawnCore.AutoEveryMs;
			if (_dsp != null || DspReg.Old.Count == 0)
			{
				if (DspReg.Old.Count == 0)
				{
					_dspAutoTries = DespawnCore.AutoTries;
				}
			}
			else if (N.PlayerPed() != 0)
			{
				_dspAutoTries++;
				DspBatch dspBatch = DspBuild("test", 0f);
				dspBatch.Items = dspBatch.Items.Where((DspItem i) => i.OldRec != null).ToList();
				if (dspBatch.Items.Count == 0)
				{
					Log.Info("[DESPAWN] auto-on-load try " + _dspAutoTries + "/" + DespawnCore.AutoTries + ": no leftover test man found near you (" + DspReg.Old.Count + " old record(s))");
				}
				else
				{
					dspBatch.Auto = true;
					dspBatch.Key = "auto-old";
					Log.Info("[DESPAWN] auto-on-load try " + _dspAutoTries + ": removing " + dspBatch.Items.Count + " leftover test man(men) from earlier sessions");
					DspExecute(dspBatch);
				}
			}
		}
	}

	private void DespawnTick(int now)
	{
		if (!DespawnCore.Enabled)
		{
			_dsp = null;
			return;
		}
		if (now - _dspNextReg >= 0)
		{
			_dspNextReg = now + 3000;
			try
			{
				foreach (KeyValuePair<int, DespawnCore.Rec> item in DspReg.Mine.ToList())
				{
					if (N.Exists(item.Key))
					{
						item.Value.Seen = true;
					}
					else if (item.Value.Seen)
					{
						DspReg.Forget(item.Key, rewrite: false);
					}
				}
			}
			catch
			{
			}
		}
		DspSelfTick(now);
		try
		{
			DspAutoOld(now);
		}
		catch (Exception ex)
		{
			Log.Error("[DESPAWN] auto: " + ex.Message);
		}
		DspBatch dsp = _dsp;
		if (dsp == null)
		{
			return;
		}
		if (dsp.Phase == 0)
		{
			if (now - dsp.ArmedAt > DespawnCore.ConfirmMs)
			{
				Log.Info("[DESPAWN] preview expired scope=" + dsp.Key);
				_dsp = null;
			}
		}
		else if (dsp.Phase == 1)
		{
			if (now - dsp.ReleaseAt < 0)
			{
				return;
			}
			bool flag = now - dsp.StartedAt > 5500;
			foreach (DspItem item2 in dsp.Items)
			{
				if (!item2.Done && (!item2.Tracked || flag || !N.Exists(item2.Ped) || !DspStillTracked(item2.Ped)))
				{
					if (item2.Tracked && flag && DspStillTracked(item2.Ped))
					{
						item2.Released += " hostage-release:NOT-PROCESSED-in-5s";
					}
					DspFinishItem(item2, dsp);
				}
			}
			if (dsp.Items.All((DspItem i) => i.Done))
			{
				dsp.Phase = 2;
				_dspJsonBatch = dsp;
				_dspJsonCheckAt = now + 1200;
			}
		}
		else
		{
			if (dsp.Phase != 2 || _dspJsonBatch != dsp || now - _dspJsonCheckAt < 0)
			{
				return;
			}
			string json = DspReadJson();
			int num = 0;
			foreach (DspItem item3 in dsp.Items)
			{
				if (!string.IsNullOrEmpty(item3.PersistId) && DespawnCore.JsonHasId(json, item3.PersistId))
				{
					num++;
					Log.Info("[DESPAWN] ped=" + item3.Ped + " hostages.json STILL has id " + item3.PersistId);
				}
			}
			int num2 = dsp.Items.Count((DspItem i) => i.Removed);
			int kept = dsp.Items.Count - num2;
			Log.Info(DespawnCore.Summary(dsp.Key, dsp.Items.Count, num2, kept, dsp.Skipped, num));
			DspReg.SaveCurrent();
			string s = DespawnCore.DoneText(num2, kept, dsp.Items.Count) + ((num > 0) ? (" hostages.json still lists " + num + " (see log).") : "");
			if (!dsp.Auto)
			{
				Status(s);
			}
			_dsp = null;
			_dspJsonBatch = null;
			DspLastJsonLeft = num;
			try
			{
				dsp.OnDone?.Invoke(dsp);
			}
			catch (Exception ex2)
			{
				Log.Error("[DESPAWN] onDone: " + ex2.Message);
			}
		}
	}

	private string DspSelfStart()
	{
		if (!Bridges.HostageUp)
		{
			_dspSelfResult = "INFO: Hostage is not running - nothing to test.";
			Log.Info("[DESPAWN-SELFTEST] " + _dspSelfResult);
			return _dspSelfResult;
		}
		if (_dspSelfPhase != 0 || _dsp != null)
		{
			return "Busy - a despawn or its self-test is running.";
		}
		if (_jobs.Count > 2)
		{
			return "Busy - wait for the last spawn.";
		}
		_dspSelfResult = "";
		_dspSelfBefore = new HashSet<int>(_men.Select((Man m) => m.Ped));
		_dspSelfMen = null;
		_dspSelfReal = null;
		Queue("captive", 2, 6f, "dspself");
		_dspSelfPhase = 1;
		_dspSelfAt = Now;
		Log.Info("[DESPAWN-SELFTEST] start: 2 test captives are being spawned and tied");
		return "Despawn self-test: spawning 2 tied test men, removal in about 14 s.";
	}

	private void DspSelfTick(int now)
	{
		if (_dspSelfPhase == 0 || _dspSelfPhase != 1)
		{
			return;
		}
		if (now - _dspSelfAt < 14000)
		{
			return;
		}
		List<int> list = (from m in _men
			where m.Role == "captive" && !_dspSelfBefore.Contains(m.Ped) && N.Alive(m.Ped)
			select m.Ped).ToList();
		List<int> bound = list.Where(delegate(int p)
		{
			try
			{
				return Bridges.BoundByHostage(p);
			}
			catch
			{
				return false;
			}
		}).ToList();
		if (bound.Count == 0)
		{
			_dspSelfResult = "INFO: " + list.Count + " test men spawned but none is tied by Hostage yet - cannot judge (run it again).";
			Log.Info("[DESPAWN-SELFTEST] " + _dspSelfResult);
			Status(_dspSelfResult);
			if (list.Count > 0)
			{
				N.Release(list[0]);
			}
			_dspSelfPhase = 0;
			return;
		}
		_dspSelfMen = bound;
		_dspSelfReal = (from p in DspTrackedPeds()
			where !bound.Contains(p)
			select p).ToList();
		DspBatch dspBatch = new DspBatch
		{
			Scope = "self",
			Key = "self",
			Auto = true
		};
		foreach (int item in bound)
		{
			dspBatch.Items.Add(new DspItem
			{
				Ped = item,
				Role = "captive",
				Origin = "test-spawn",
				Dist = N.Coords(item).DistanceTo(N.Coords(N.PlayerPed())),
				Member = DspMemberKind(item),
				Bound = true
			});
		}
		dspBatch.OnDone = DspSelfJudge;
		Log.Info("[DESPAWN-SELFTEST] " + bound.Count + " tied test men found; real hostages tracked by Hostage right now (must stay): " + _dspSelfReal.Count);
		_dspSelfPhase = 2;
		DspExecute(dspBatch);
	}

	private void DspSelfJudge(DspBatch b)
	{
		List<string> list = new List<string>();
		foreach (DspItem item in b.Items)
		{
			if (N.Exists(item.Ped))
			{
				list.Add("ped " + item.Ped + " still exists");
			}
			if (DspStillTracked(item.Ped))
			{
				list.Add("ped " + item.Ped + " still tracked by Hostage");
			}
		}
		foreach (int item2 in _dspSelfReal ?? new List<int>())
		{
			if (!N.Exists(item2))
			{
				list.Add("real hostage " + item2 + " vanished");
			}
			else if (!DspStillTracked(item2))
			{
				list.Add("real hostage " + item2 + " lost its Hostage tracking");
			}
		}
		if (DspLastJsonLeft > 0)
		{
			list.Add(DspLastJsonLeft + " test id(s) still in hostages.json");
		}
		string text = (_dspSelfResult = ((list.Count == 0) ? ("PASS: " + b.Items.Count + " tied test men removed, none left in Hostage tracking or hostages.json, " + (_dspSelfReal?.Count ?? 0) + " real hostage(s) untouched. (Not checked by code: loot / bounty / honor - nothing was killed, so none can be raised.)") : ("FAIL: " + string.Join("; ", list))));
		_dspSelfPhase = 0;
		Log.Info("[DESPAWN-SELFTEST] " + text);
		Status(text);
	}

	private void GbWrite(string line)
	{
		Log.Info(line);
		try
		{
			string text = GritDir();
			if (text != null)
			{
				File.AppendAllText(Path.Combine(text, "TestBench-gritbench.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + line + Environment.NewLine);
			}
		}
		catch
		{
		}
	}

	private string GritBenchStep(string cmd, string arg, string rowId)
	{
		if (!GritBenchCore.Enabled)
		{
			return GritBenchCore.OffText;
		}
		if (cmd == "all")
		{
			if (_gb != null || _gbQueue.Count > 0)
			{
				return "A GritBench run is already going.";
			}
			_gbAll = true;
			_gbResults.Clear();
			string[] autoIds = GritBenchCore.AutoIds;
			foreach (string item in autoIds)
			{
				_gbQueue.Enqueue(item);
			}
			_gbNextAt = Now;
			GbWrite("[GRITBENCH] START all " + string.Join(",", GritBenchCore.AutoIds));
			return "GritBench: running " + GritBenchCore.AutoIds.Length + " cases, one at a time. Results in TestBench-gritbench.log.";
		}
		if (cmd != "run")
		{
			return "gb: unknown step " + cmd;
		}
		GritBenchCore.Case @case = GritBenchCore.Find(arg);
		if (@case == null)
		{
			return "gb: unknown case " + arg;
		}
		if (_gb != null || _gbQueue.Count > 0)
		{
			return "A GritBench case is already running.";
		}
		_gbAll = false;
		_gbResults.Clear();
		return GbStart(@case, rowId);
	}

	private string GbStart(GritBenchCore.Case c, string rowId)
	{
		string text = null;
		try
		{
			text = HostageHookRun.LiveVersion();
		}
		catch
		{
		}
		if (!Bridges.HostageUp || text == null || !GritBenchCore.AtLeast(text, "0.6.123.0"))
		{
			GritBenchCore.Result result = new GritBenchCore.Result
			{
				Case = c.Id,
				Status = "SKIP",
				Summary = "needs Hostage 0.6.123 or newer for [GRIT-ALL] (live " + (text ?? "not running") + "); nothing was spawned"
			};
			result.Lines.Add("[GRITBENCH] SKIP " + c.Id + " " + result.Summary);
			foreach (string line in result.Lines)
			{
				GbWrite(line);
			}
			_gbResults.Add(result);
			Status(result.Summary);
			return result.Summary;
		}
		if (c.Riders > 0 && !Bridges.OutfitUp)
		{
			GritBenchCore.Result result2 = new GritBenchCore.Result
			{
				Case = c.Id,
				Status = "SKIP",
				Summary = "Outfit is not running: no test riders can join, nothing was spawned"
			};
			GbWrite("[GRITBENCH] SKIP " + c.Id + " " + result2.Summary);
			_gbResults.Add(result2);
			return result2.Summary;
		}
		if (_jobs.Count > 0)
		{
			return "Busy - wait for the last spawn.";
		}
		try
		{
			ClearEarlierSpawns("gritbench", legacy: false);
		}
		catch
		{
		}
		GbRun gbRun = new GbRun
		{
			C = c,
			RowId = rowId,
			StartedAt = Now,
			Before = new HashSet<int>(_men.Select((Man m) => m.Ped)),
			HostageVer = text
		};
		try
		{
			string text2 = Path.Combine(GritDir() ?? "", "Hostage.log");
			gbRun.Offset = (File.Exists(text2) ? new FileInfo(text2).Length : 0);
		}
		catch
		{
			gbRun.Offset = 0L;
		}
		int num = Bridges.HostageExcludeTestRiders();
		gbRun.Counted = c.Count || num == 0;
		HostageHookRun.Do("clear", "go");
		if (!string.IsNullOrEmpty(c.Kind))
		{
			HostageHookRun.Do("force", c.Kind);
		}
		if (c.Count)
		{
			HostageHookRun.Do("count", "go");
		}
		Row r = new Row("Grit bench", rowId ?? c.Id, c.Label, "", confirm: true, "", "");
		List<string> list = new List<string>();
		try
		{
			if (c.Riders > 0)
			{
				list.Add(Step("ridersquad:" + c.Riders, r));
			}
		}
		catch (Exception ex)
		{
			list.Add("riders failed: " + ex.Message);
		}
		try
		{
			list.Add(Step((c.Subject == "gunman") ? "gunman:18" : c.Subject, r));
		}
		catch (Exception ex2)
		{
			list.Add("man failed: " + ex2.Message);
		}
		_gb = gbRun;
		GbWrite("[GRITBENCH] START " + c.Id + " kind=" + (string.IsNullOrEmpty(c.Kind) ? "-" : c.Kind) + " riders=" + c.Riders + (gbRun.Counted ? " counted" : " excluded") + " subject=" + c.Subject + " path=" + c.Path + " window=" + c.WindowSec + "s Hostage=" + text + " TestBench=" + typeof(TestBenchScript).Assembly.GetName().Version?.ToString() + " ExcludeTestRiders=" + num);
		string text3 = (c.Manual ? (" NOW DO YOUR PART: " + c.Do.Replace("Press Enter twice. ", "")) : "");
		string text4 = "GritBench " + c.Id + ": " + string.Join(" ", list) + text3;
		Status(text4);
		return text4;
	}

	private void GritBenchTick(int now)
	{
		GbRun g = _gb;
		if (g == null)
		{
			if (_gbQueue.Count <= 0 || now - _gbNextAt < 0)
			{
				return;
			}
			GritBenchCore.Case @case = GritBenchCore.Find(_gbQueue.Dequeue());
			if (@case != null)
			{
				GbStart(@case, @case.Id);
				if (_gb == null)
				{
					_gbNextAt = now + 1000;
				}
			}
			if (_gbQueue.Count == 0 && _gb == null)
			{
				GbFinishAll();
			}
		}
		else
		{
			if (now - g.LastPoll < 1000)
			{
				return;
			}
			g.LastPoll = now;
			try
			{
				GbReadLog(g);
			}
			catch
			{
			}
			if (g.Subject == 0)
			{
				Man man = _men.FirstOrDefault((Man x) => x.Role == g.C.Subject && !g.Before.Contains(x.Ped));
				if (man != null)
				{
					g.Subject = man.Ped;
					GbWrite("[GRITBENCH] subject " + g.C.Id + " ped=" + g.Subject);
				}
				else if (now - g.StartedAt > 40000)
				{
					GbEnd(g, spawned: false);
					return;
				}
			}
			if (g.Subject != 0)
			{
				if ((!N.Exists(g.Subject) || N.IsDead(g.Subject)) && g.DeadAt == 0)
				{
					g.DeadAt = now;
				}
				if (g.Lines.Any((string l) => l.Contains("[GRIT-ALL] path=" + g.C.Path + " ped=" + g.Subject + " ")) && g.FirstLineAt == 0)
				{
					g.FirstLineAt = now;
				}
				bool num = g.FirstLineAt != 0 && now - g.FirstLineAt >= 6000;
				bool flag = g.DeadAt != 0 && now - g.DeadAt >= 5000;
				if (num || flag || now - g.StartedAt > g.C.WindowSec * 1000)
				{
					GbEnd(g, spawned: true);
				}
			}
		}
	}

	private void GbReadLog(GbRun g)
	{
		string path = Path.Combine(GritDir() ?? "", "Hostage.log");
		if (!File.Exists(path))
		{
			return;
		}
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		if (fileStream.Length < g.Offset)
		{
			g.Offset = 0L;
		}
		long num = fileStream.Length - g.Offset;
		if (num <= 0)
		{
			return;
		}
		fileStream.Seek(g.Offset, SeekOrigin.Begin);
		byte[] array = new byte[(int)Math.Min(num, 524288L)];
		int n = fileStream.Read(array, 0, array.Length);
		int consumed;
		List<string> list = GritLogCore.WholeLines(array, n, out consumed);
		g.Offset += consumed;
		foreach (string item in list)
		{
			if (g.Lines.Count < 6000 && (item.Contains("[GRIT-ALL]") || item.Contains("[GRIT]") || item.Contains("[UNARMED-BEH]") || item.Contains("[CREWHOSTAGE]")))
			{
				g.Lines.Add(item);
			}
		}
	}

	private void GbEnd(GbRun g, bool spawned)
	{
		_gb = null;
		try
		{
			GbReadLog(g);
		}
		catch
		{
		}
		GritBenchCore.Expect(g.C, g.Counted, out var mine, out var excl);
		GritBenchCore.Result result = GritBenchCore.Judge(g.C, g.Lines, new GritBenchCore.Ctx
		{
			Subject = g.Subject,
			HostageVersion = g.HostageVer,
			ExpectMine = mine,
			ExpectExcl = excl,
			ExpectHis = 1,
			SubjectSeen = (spawned && g.Subject != 0)
		});
		foreach (string line in result.Lines)
		{
			GbWrite(line);
		}
		_gbResults.Add(result);
		Status("GritBench " + g.C.Id + ": " + result.Status + " - " + result.Summary);
		try
		{
			HostageHookRun.Do("clear", "go");
		}
		catch
		{
		}
		try
		{
			Step("ridersquad:dismiss", new Row("Grit bench", g.RowId ?? g.C.Id, "", "", confirm: true, "", ""));
		}
		catch
		{
		}
		After(1500, delegate
		{
			try
			{
				ClearMen(all: true);
			}
			catch
			{
			}
		});
		if (_gbQueue.Count > 0)
		{
			_gbNextAt = Now + 6000;
		}
		else
		{
			GbFinishAll();
		}
	}

	private void GbFinishAll()
	{
		if (_gbResults.Count != 0)
		{
			List<string> ran = _gbResults.Select((GritBenchCore.Result r) => r.Case).ToList();
			List<string> notRun = (_gbAll ? GritBenchCore.AutoIds : ran.ToArray()).Where((string id) => !ran.Contains(id)).ToList();
			string text = GritBenchCore.SummaryLine(_gbResults, notRun, (_gbResults.Count > 0) ? null : null, typeof(TestBenchScript).Assembly.GetName().Version.ToString());
			try
			{
				text = text.Replace("Hostage ? ", "Hostage " + (HostageHookRun.LiveVersion() ?? "?") + " ");
			}
			catch
			{
			}
			GbWrite(text);
			Status(text);
		}
	}

	private string Hostage30(string arg, string rowId)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		if (!Bridges.HostageUp)
		{
			return "Hostage is not running - nothing was spawned.";
		}
		if (Hostage30Core.IsClean(arg))
		{
			return Hostage30Clean();
		}
		if (_jobs.Count > 0)
		{
			return "Busy - wait for the last spawn.";
		}
		int n = (_h30Asked = Hostage30Core.Count(arg));
		_h30SpawnedBase = _men.Count((Man m) => m.Role == "captive");
		for (int i = 0; i < Hostage30Core.Batches(n); i++)
		{
			int bi = i;
			int cnt = Hostage30Core.BatchSize(n, i);
			After(i * 6000, delegate
			{
				try
				{
					Queue("captive", cnt, 6f + (float)bi * 2.5f, rowId, (float)bi * 30f);
				}
				catch (Exception ex2)
				{
					Log.Info("[HOSTAGE30] batch " + bi + " failed: " + ex2.Message);
				}
			});
		}
		After(Hostage30Core.ReportAt(n), delegate
		{
			try
			{
				List<Man> list = _men.Where((Man m) => m.Role == "captive").ToList();
				int alive = list.Count((Man m) => N.Exists(m.Ped) && !N.IsDead(m.Ped));
				int tied = list.Count((Man m) => N.Exists(m.Ped) && !N.IsDead(m.Ped) && Bridges.BoundByHostage(m.Ped));
				int worldPeds = 0;
				try
				{
					worldPeds = World.GetAllPeds().Length;
				}
				catch
				{
				}
				string s = Hostage30Core.Report(_h30Asked, list.Count, tied, alive, worldPeds, -1);
				Log.Info(s);
				Status(s);
			}
			catch (Exception ex)
			{
				Log.Info("[HOSTAGE30] report failed: " + ex.Message);
			}
		});
		string text = Hostage30Core.Warning(n);
		Log.Info("[HOSTAGE30] start n=" + n + " " + text);
		return text;
	}

	private string Hostage30Clean()
	{
		int num = 0;
		foreach (Man item in _men.Where((Man x) => x.Role == "captive").ToList())
		{
			try
			{
				if (N.Exists(item.Ped) && !N.IsDead(item.Ped) && Bridges.HostageCmd("release", item.Ped, ""))
				{
					num++;
				}
			}
			catch
			{
			}
		}
		After(3000, delegate
		{
			try
			{
				ClearMen(all: true);
			}
			catch
			{
			}
		});
		string text = Hostage30Core.CleanText(num, _men.Count((Man x) => x.Role == "captive") - num);
		Log.Info(text);
		return text;
	}

	private void EndKillCmp()
	{
		_kc = null;
	}

	private string StartKillCmp(string rowId)
	{
		if (!KillCmpCore.Enabled)
		{
			return "Kill test is off (TestBench.ini KillCompare=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_sim != null)
		{
			EndSim();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		ClearEarlierSpawns("killcmp", legacy: false);
		if (_jobs.Count + KillCmpCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		_kc = new KillCmpScene
		{
			Phase = 0
		};
		Queue("stranger", 1, 9f, rowId, -7f, exact: true);
		Queue("stranger", 1, 9f, rowId, 7f, exact: true);
		Queue("crew", 1, 6f, rowId, 25f, exact: true);
		Log.Info("[KILLTEST] start row=" + rowId + " SpawnArmed=" + SpawnCore.Armed + " " + Bridges.Hook("WoundsMod", "killstatus", ""));
		return "Spawning the " + KillCmpCore.StartNote() + " scene...";
	}

	private void NoteKillPed(string role, int ped, string rowId)
	{
		if (_kc != null && !(rowId != "killcmp") && N.Alive(ped))
		{
			if (role == "stranger" && _kc.Men.Count < 2 && !_kc.Men.Contains(ped))
			{
				_kc.Men.Add(ped);
			}
			else if (role == "crew")
			{
				_kc.Crew = ped;
			}
		}
	}

	private string KillModeNext()
	{
		if (!KillCmpCore.Enabled)
		{
			return "Kill test is off (TestBench.ini KillCompare=false).";
		}
		string text = Bridges.Hook("WoundsMod", "killstatus", "");
		if (KillCmpCore.HookMissing(text))
		{
			return KillCmpCore.FailHook(text);
		}
		string text2 = KillCmpCore.NextMode(text);
		string text3 = Bridges.Hook("WoundsMod", "killmode", text2);
		Log.Info("[KILLTEST] mode row: " + text + " -> " + text2 + ": " + text3);
		if (KillCmpCore.HookMissing(text3) || text3.IndexOf("not in this build", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return KillCmpCore.FailHook(text3);
		}
		if (text3.StartsWith("unknown mode", StringComparison.OrdinalIgnoreCase))
		{
			return text3 + " - this Wounds build is older than the " + text2 + " mode (needs 0.9.9.45 for ragdoll / both).";
		}
		return KillCmpCore.ModeLine(text3);
	}

	private void KillCmpSay(KillCmpScene s, string msg)
	{
		if (!(s.Last == msg))
		{
			s.Last = msg;
			Status(msg);
		}
	}

	private void KillCmpTick(int now)
	{
		KillCmpScene kc = _kc;
		if (kc == null)
		{
			return;
		}
		if (kc.Phase == 0)
		{
			if (kc.Men.Count < 2 || kc.Crew == 0)
			{
				if (kc.StartedAt == 0)
				{
					kc.StartedAt = now;
				}
				if (now - kc.StartedAt > 30000)
				{
					Status("FAIL: the men did not all spawn. Try again in open country.");
					Log.Info("[KILLTEST] FAIL spawn men=" + kc.Men.Count + " crew=" + kc.Crew);
					EndKillCmp();
				}
			}
			else
			{
				kc.Phase = 1;
				kc.ReadyAt = now;
				kc.StartedAt = now;
				kc.Kill1At = now + 4000;
				kc.Kill2At = kc.Kill1At + 3000;
				KillCmpSay(kc, KillCmpCore.WatchIntro());
			}
			return;
		}
		if (kc.Phase == 1 && now - kc.Kill1At >= 0)
		{
			if (!N.Alive(kc.Men[0]))
			{
				Status("FAIL: the first man is gone before the kill.");
				Log.Info("[KILLTEST] FAIL victim 1 gone");
				EndKillCmp();
				return;
			}
			kc.Reply1 = Bridges.Hook("WoundsMod", "killtest", kc.Men[0] + ",player,me");
			Log.Info("[KILLTEST] killtest me ped=" + kc.Men[0] + " -> " + kc.Reply1);
			if (!KillCmpCore.IsOk(kc.Reply1))
			{
				Status(KillCmpCore.HookMissing(kc.Reply1) ? KillCmpCore.FailHook(kc.Reply1) : ("FAIL: " + kc.Reply1));
				EndKillCmp();
			}
			else
			{
				kc.Phase = 2;
				KillCmpSay(kc, "First man killed as you. The crew man's kill follows in 3 s.");
			}
			return;
		}
		if (kc.Phase == 2 && now - kc.Kill2At >= 0)
		{
			if (!N.Alive(kc.Men[1]) || !N.Alive(kc.Crew))
			{
				Status("FAIL: the second man or the crew man is gone before the kill.");
				Log.Info("[KILLTEST] FAIL victim 2 / crew gone");
				EndKillCmp();
				return;
			}
			kc.Reply2 = Bridges.Hook("WoundsMod", "killtest", kc.Men[1] + "," + kc.Crew + ",crew");
			if (kc.Reply2 != null && kc.Reply2.StartsWith("busy", StringComparison.Ordinal))
			{
				kc.Kill2At = now + 700;
				return;
			}
			Log.Info("[KILLTEST] killtest crew ped=" + kc.Men[1] + " killer=" + kc.Crew + " -> " + kc.Reply2);
			if (!KillCmpCore.IsOk(kc.Reply2))
			{
				Status("FAIL: " + kc.Reply2);
				EndKillCmp();
			}
			else
			{
				kc.Phase = 3;
				kc.NextPollAt = now + 1500;
				KillCmpSay(kc, "Second man killed as the crew man. Reading the results...");
			}
			return;
		}
		if (kc.Phase == 3 && now - kc.NextPollAt >= 0)
		{
			kc.NextPollAt = now + 500;
			string results = Bridges.Hook("WoundsMod", "killresult", "");
			if (kc.Line1 == null)
			{
				kc.Line1 = KillCmpCore.FindLine(results, kc.Men[0]);
			}
			if (kc.Line2 == null)
			{
				kc.Line2 = KillCmpCore.FindLine(results, kc.Men[1]);
			}
			if (kc.Line1 != null && kc.Line2 != null)
			{
				string text = KillCmpCore.Summarize(kc.Line1);
				string text2 = KillCmpCore.Summarize(kc.Line2);
				Log.Info("[KILLTEST] RESULT " + text);
				Log.Info("[KILLTEST] RESULT " + text2);
				Status(text + "   //   " + text2);
				EndKillCmp();
				return;
			}
		}
		if (kc.Phase >= 1 && now - kc.StartedAt > 29000)
		{
			string text3 = ((kc.Line1 != null) ? KillCmpCore.Summarize(kc.Line1) : ((kc.Line2 != null) ? KillCmpCore.Summarize(kc.Line2) : null));
			Log.Info("[KILLTEST] " + KillCmpCore.FailTimeout() + ((text3 != null) ? (" partial: " + text3) : ""));
			Status((text3 != null) ? (text3 + "   //   " + KillCmpCore.FailTimeout()) : KillCmpCore.FailTimeout());
			EndKillCmp();
		}
	}

	private static void RangeRanges(out float healM, out float tieM)
	{
		healM = 0f;
		tieM = 0f;
		try
		{
			object obj = Bridges.Outfit();
			if (obj != null)
			{
				Type type = obj.GetType().Assembly.GetType("OutfitMod.HealRules");
				object obj2 = ((type == null) ? null : Bridges.Field(type, "RadiusM"));
				if (obj2 != null)
				{
					healM = Convert.ToSingle(obj2);
				}
				object obj3 = Bridges.Field(Bridges.Field(obj, "Cfg"), "F3TieAllRangeM");
				if (obj3 != null)
				{
					tieM = Convert.ToSingle(obj3);
				}
			}
		}
		catch
		{
		}
	}

	private string RangeStep(string arg)
	{
		if (!RangeTestCore.Enabled)
		{
			return "Range rows are off (TestBench.ini [TestBench] RangeRows=false).";
		}
		float num = RangeTestCore.ParseDist(arg);
		if (num < 0f)
		{
			return "rangetest: give the distance in metres, e.g. rangetest:45.";
		}
		if (!Bridges.OutfitUp)
		{
			return "Outfit is not running. The range rows need Outfit 0.7.373.";
		}
		if (!Bridges.HostageUp || !Bridges.WoundsUp)
		{
			return "Hostage and Wounds must both be running for the range rows.";
		}
		if (_rt != null)
		{
			EndRange("a new range test started");
		}
		if (_jobs.Count + ((_job != null) ? 1 : 0) > 2)
		{
			return "Busy - wait for the last spawn.";
		}
		HealCore.Snap snap = Bridges.LiveHeal();
		if (!snap.HealOn || !snap.MedicUp)
		{
			return HealCore.ModeLine(snap.HealOn, snap.MedicUp, snap.Choice, toggled: false);
		}
		int previous;
		string err;
		bool choiceRestore = Bridges.TrySetHealChoice(1, out previous, out err);
		RangeScene rangeScene = new RangeScene
		{
			Dist = num,
			StartedAt = Now,
			ChoiceRestore = choiceRestore,
			ChoiceWas = previous
		};
		RangeRanges(out rangeScene.HealM, out rangeScene.TieM);
		rangeScene.ExpectHeal = RangeTestCore.ExpectHeal(num, rangeScene.HealM);
		rangeScene.ExpectTie = RangeTestCore.ExpectTie(num, rangeScene.TieM);
		_rt = rangeScene;
		Queue("rngcap", 1, num, "rangetest", -8f, exact: true);
		Queue("rngsur", 1, num, "rangetest", 8f, exact: true);
		string text = RangeTestCore.StartText(num, rangeScene.HealM, rangeScene.TieM);
		Log.Info("[RANGETEST] begin " + text + " heal choice set to hostages=" + choiceRestore + " (was " + previous + ")");
		return text;
	}

	private void NoteRangePed(string role, int ped)
	{
		if (_rt != null && N.Alive(ped))
		{
			if (role == "rngcap")
			{
				_rt.Cap = ped;
			}
			else if (role == "rngsur")
			{
				_rt.Sur = ped;
			}
		}
	}

	private void EndRange(string why)
	{
		RangeScene rt = _rt;
		if (rt == null)
		{
			return;
		}
		_rt = null;
		if (rt.ChoiceRestore)
		{
			if (!Bridges.TrySetHealChoice(rt.ChoiceWas, out var _, out var err))
			{
				Log.Info("[RANGETEST] could not restore the F3 heal choice: " + err);
			}
			else
			{
				Log.Info("[RANGETEST] F3 heal choice restored (" + why + ")");
			}
		}
		int[] array = new int[2] { rt.Cap, rt.Sur };
		foreach (int num in array)
		{
			try
			{
				if (num != 0 && N.Alive(num) && !N.IsHogtied(num))
				{
					Bridges.HostageCmd("release", num, "");
				}
			}
			catch
			{
			}
		}
	}

	private void RangeFinish(int now, string note)
	{
		RangeScene rt = _rt;
		if (rt != null)
		{
			bool flag = (rt.ExpectHeal ? rt.HealDone : (!rt.HealStarted));
			bool flag2 = (rt.ExpectTie ? rt.Tied : (!rt.Tied));
			bool flag3 = note == null && flag && flag2;
			string s = RangeTestCore.Line(flag3, rt.Dist, rt.HealM, rt.TieM, rt.HealStarted, rt.HealDone, rt.HealSec, rt.Tied, rt.TieSec, rt.ExpectHeal, rt.ExpectTie, rt.PostFight, note ?? (flag3 ? null : ((!flag) ? "the heal side did not match the range" : "the tie side did not match the range")));
			Log.Info(s);
			Status(s);
			EndRange("finished");
		}
	}

	private void RangeTick(int now)
	{
		RangeScene s = _rt;
		if (s == null)
		{
			return;
		}
		if (!N.Alive(N.PlayerPed()))
		{
			EndRange("you died");
		}
		else if (s.Phase == 0)
		{
			if (s.Cap == 0 || s.Sur == 0)
			{
				if (now - s.StartedAt > 45000)
				{
					RangeFinish(now, "the men did not spawn");
				}
			}
			else if (_job == null && _jobs.Count <= 0)
			{
				if (!N.Alive(s.Cap) || !N.Alive(s.Sur))
				{
					RangeFinish(now, "a test man did not survive the spawn");
					return;
				}
				s.Phase = 1;
				s.NextAt = now + 1500;
			}
		}
		else
		{
			if (now - s.NextAt < 0)
			{
				return;
			}
			if (!N.Exists(s.Cap) || !N.Exists(s.Sur) || N.IsDead(s.Cap) || N.IsDead(s.Sur))
			{
				RangeFinish(now, "a test man died (a body is never touched)");
				return;
			}
			if (s.Phase == 1)
			{
				string woundsState = Bridges.BodyState(s.Cap);
				if (!SimCore.MayWound(exists: true, dead: false, woundsState, N.IsHogtied(s.Cap), N.IsAttached(s.Cap), Bridges.HeldByHostage(s.Cap), N.IsRagdoll(s.Cap)))
				{
					RangeFinish(now, "cannot wound the test man safely (standing, awake, free only)");
					return;
				}
				if (!Bridges.WoundsCmd("wound", s.Cap, "Flesh@LUpperArm"))
				{
					RangeFinish(now, "Wounds did not take the wound");
					return;
				}
				Bridges.HostageCmd("capture", s.Cap, "handsup");
				Bridges.HostageCmd("capture", s.Sur, "handsup");
				s.Phase = 2;
				s.NextAt = now + 3000;
				return;
			}
			if (s.Phase == 2)
			{
				s.BaseTreated = Bridges.LiveHeal().Treated;
				string text = Bridges.Hook("OutfitMod", "pfcheck", "fight");
				s.PostFight = text?.StartsWith("Pretend fight", StringComparison.Ordinal) ?? false;
				Log.Info("[RANGETEST] " + s.Dist.ToString("0") + " m: wounded captive ped=" + s.Cap + ", surrendered man ped=" + s.Sur + "; pfcheck hook: " + text);
				s.Phase = 3;
				s.T0 = now;
				s.NextAt = now;
				return;
			}
			s.NextAt = now + 1000;
			int num = (now - s.T0) / 1000;
			if (!s.TieFired && now - s.T0 >= 5000)
			{
				s.TieFired = true;
				string text2 = Bridges.FireTieAll();
				Log.Info("[RANGETEST] tie-all order fired: " + text2);
			}
			HealCore.Snap snap = Bridges.LiveHeal();
			if (!s.HealStarted && snap.Jobs.Any((HealCore.Job j) => j.Patient == s.Cap))
			{
				s.HealStarted = true;
				Log.Info("[RANGETEST] a medic was sent to the wounded captive after " + num + " s");
			}
			if (!s.HealDone && snap.Treated > s.BaseTreated)
			{
				s.HealDone = true;
				s.HealStarted = true;
				s.HealSec = num;
			}
			if (!s.Tied)
			{
				bool flag = N.IsHogtied(s.Sur);
				if (!flag)
				{
					string text3 = null;
					try
					{
						text3 = (AppDomain.CurrentDomain.GetData("HostageMod.v1.Held") as Func<int, string>)?.Invoke(s.Sur);
					}
					catch
					{
					}
					flag = text3 != null && text3.IndexOf("tied", StringComparison.OrdinalIgnoreCase) >= 0;
				}
				if (flag)
				{
					s.Tied = true;
					s.TieSec = num;
					Log.Info("[RANGETEST] the surrendered man was tied after " + num + " s");
				}
			}
			string text4 = RangeTestCore.Screen(s.Dist, num, s.HealStarted, s.HealDone, s.Tied, s.HealM, s.TieM);
			if (text4 != s.Last && now - s.NextShow >= 0)
			{
				s.Last = text4;
				s.NextShow = now + 5000;
				Status(text4);
			}
			if (((!s.ExpectHeal || s.HealDone) && (!s.ExpectTie || s.Tied) && (s.ExpectHeal || s.ExpectTie) && num >= 8) || now - s.T0 >= 95000)
			{
				RangeFinish(now, null);
			}
		}
	}

	private bool RoeKeeps(int h)
	{
		if (_rw != null && (h == _rw.Enemy || h == _rw.Crew))
		{
			return h != 0;
		}
		return false;
	}

	private void RoeWatchStart(int mode, int row9Was, bool row9Set, int now)
	{
		RoeWatch roeWatch = new RoeWatch
		{
			Mode = mode,
			Row9Was = row9Was,
			Row9Set = row9Set,
			NextAt = now,
			Started = now,
			LastStatusAt = now
		};
		roeWatch.S.Mode = mode;
		roeWatch.OutfitVer = Bridges.OutfitVersion();
		roeWatch.OutfitOk = Bridges.OutfitUp && RoeRowsCore.OutfitOk(roeWatch.OutfitVer);
		roeWatch.OutfitNote = RoeRowsCore.OutfitNote(roeWatch.OutfitVer, Bridges.OutfitUp);
		try
		{
			string text = Path.Combine(GritDir() ?? "", "Hostage.log");
			roeWatch.LogOffset = (File.Exists(text) ? new FileInfo(text).Length : 0);
		}
		catch
		{
			roeWatch.LogOffset = 0L;
		}
		_rw = roeWatch;
		Log.Info(RoeRowsCore.StartLine(mode, row9Was, row9Set, RoeRowsCore.NameOfPrio(row9Was), roeWatch.OutfitNote, roeWatch.OutfitOk));
		try
		{
			string text2 = Bridges.Hook("OutfitMod", "roe", "status");
			Log.Info("[ROE] Outfit says: " + text2);
			Log.Info(RoeRowsCore.HookLine(mode, text2));
		}
		catch
		{
		}
	}

	private bool RoeReadClaim(RoeWatch w)
	{
		bool result = false;
		try
		{
			string path = Path.Combine(GritDir() ?? "", "Hostage.log");
			if (!File.Exists(path))
			{
				return false;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			if (fileStream.Length < w.LogOffset)
			{
				w.LogOffset = 0L;
			}
			long num = fileStream.Length - w.LogOffset;
			if (num <= 0)
			{
				return false;
			}
			fileStream.Seek(w.LogOffset, SeekOrigin.Begin);
			byte[] array = new byte[(int)Math.Min(num, 262144L)];
			int n = fileStream.Read(array, 0, array.Length);
			int consumed;
			List<string> list = GritLogCore.WholeLines(array, n, out consumed);
			w.LogOffset += consumed;
			foreach (string item in list)
			{
				GritLogCore.Decision decision = GritLogCore.ParseDecision(item);
				if (decision != null && decision.Kind == "gave" && decision.Ped == w.Enemy && w.Enemy != 0)
				{
					result = true;
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private void RoeTick(int now)
	{
		RoeWatch rw = _rw;
		if (rw == null || now - rw.NextAt < 0)
		{
			return;
		}
		rw.NextAt = now + 500;
		if (rw.Enemy == 0)
		{
			if (_sim != null && _sim.Enemy != 0 && _sim.Crew != 0 && _sim.Phase >= 1)
			{
				rw.Enemy = _sim.Enemy;
				rw.Crew = _sim.Crew;
				rw.S.StartAt = now;
				Log.Info("[ROE] watching " + RoeRowsCore.ModeName(rw.Mode) + ": enemy ped=" + rw.Enemy + ", crew ped=" + rw.Crew);
			}
			else if (_sim == null || now - rw.Started >= 40000)
			{
				EndRoeWatch("the scene did not spawn a living crew man and enemy", now);
			}
			return;
		}
		RoeRowsCore.Obs obs = new RoeRowsCore.Obs
		{
			Now = now
		};
		obs.Exists = N.Exists(rw.Enemy);
		obs.Dead = obs.Exists && N.IsDead(rw.Enemy);
		if (obs.Exists && !obs.Dead)
		{
			obs.Hp = N.Health(rw.Enemy);
			obs.MaxHp = Math.Max(1, N.MaxHealth(rw.Enemy));
			obs.Hogtied = N.IsHogtied(rw.Enemy);
			obs.BeingHogtied = N.IsBeingHogtied(rw.Enemy);
			obs.Bound = Bridges.BoundByHostage(rw.Enemy);
			obs.Held = Bridges.HeldByHostage(rw.Enemy);
			obs.Wounds = (Bridges.WoundsUp ? CountWounds(Bridges.WoundsQuery(rw.Enemy)) : (-1));
		}
		if (!N.Exists(rw.Crew) || N.IsDead(rw.Crew))
		{
			obs.CrewDead = true;
		}
		else if (obs.Exists)
		{
			Vector3 vector = N.Coords(rw.Crew);
			Vector3 vector2 = N.Coords(rw.Enemy);
			float num = vector.X - vector2.X;
			float num2 = vector.Y - vector2.Y;
			float num3 = vector.Z - vector2.Z;
			obs.CrewDist = (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		}
		obs.ClaimLine = RoeReadClaim(rw);
		if (!obs.Exists && !rw.S.GaveUp && rw.S.DeadAt < 0)
		{
			EndRoeWatch("the enemy disappeared before he gave up", now);
			return;
		}
		RoeRowsCore.Observe(rw.S, obs);
		RoeRowsCore.Result result = RoeRowsCore.Judge(rw.S, now, rw.OutfitOk, rw.OutfitNote, rw.Row9Set);
		if (result.Done)
		{
			RoeFinish(rw, result, now);
			return;
		}
		if (_sim != null)
		{
			rw.SimEndedAt = 0;
		}
		else if (rw.SimEndedAt == 0)
		{
			rw.SimEndedAt = now;
		}
		else if (!rw.S.GaveUp && now - rw.SimEndedAt >= 3000)
		{
			EndRoeWatch("the shoot scene ended before he gave up (he died, went down or the scene timed out)", now);
			return;
		}
		if (now - rw.LastStatusAt >= 5000)
		{
			rw.LastStatusAt = now;
			Status(RoeRowsCore.Waiting(rw.Mode, rw.S, now));
		}
		if (now - rw.Started >= 150000)
		{
			EndRoeWatch("150 s without a verdict", now);
		}
	}

	private void RoeFinish(RoeWatch w, RoeRowsCore.Result r, int now)
	{
		if (_rw == w)
		{
			Log.Info(RoeRowsCore.ResultLine(w.Mode, r));
			Status(RoeRowsCore.StatusText(w.Mode, r));
			RoeRestoreRow9(w);
			_rw = null;
			if (SimCore.SceneCleanup && _sim == null)
			{
				ClearLeftovers("RoeWatch");
			}
		}
	}

	private void RoeRestoreRow9(RoeWatch w)
	{
		if (w.Row9Set)
		{
			if (!Bridges.TrySetCrewPriority(w.Row9Was, out var _, out var _, out var err))
			{
				Log.Info("[ROE] could not put F3 row 9 back: " + err);
			}
			else
			{
				Log.Info("[ROE] F3 row 9 restored to " + RoeRowsCore.NameOfPrio(w.Row9Was));
			}
		}
	}

	private void EndRoeWatch(string why, int now = 0)
	{
		RoeWatch rw = _rw;
		if (rw != null)
		{
			if (now == 0)
			{
				now = Now;
			}
			RoeRowsCore.Result r = RoeRowsCore.Abort(rw.S, now, why);
			Log.Info(RoeRowsCore.ResultLine(rw.Mode, r));
			Status(RoeRowsCore.StatusText(rw.Mode, r));
			RoeRestoreRow9(rw);
			_rw = null;
		}
	}

	private bool SceneRunning()
	{
		if (_sim == null && _hold == null && _heal == null && _lead == null && _carry == null && _cpr == null && _tieall == null && _kc == null && _cd == null && (_giveup == null || _giveup.Done) && !CombatSceneRunning())
		{
			return _rw != null;
		}
		return true;
	}

	private bool SpawnPending()
	{
		if (_job == null)
		{
			return _jobs.Count > 0;
		}
		return true;
	}

	private bool SceneRowGate(Row r)
	{
		if (!SceneGuardCore.IsSceneRow(r))
		{
			return true;
		}
		long num = (_guardHasStart ? (Now - _guardStartAt) : (-1));
		if (num > 1073741823 || (num < 0 && _guardHasStart))
		{
			num = 120000L;
		}
		SceneGuardCore.Verdict verdict = SceneGuardCore.Decide(SceneGuardCore.Enabled, isScene: true, r.Id == _guardRowId, SceneRunning(), SpawnPending(), num);
		if (verdict != 0)
		{
			_guardIgnored++;
			Log.Info(SceneGuardCore.IgnoreLine(r.Id, verdict, (int)Math.Max(0L, num), _guardIgnored));
			Status(SceneGuardCore.IgnoreStatus(verdict));
			return false;
		}
		if (SceneGuardCore.Enabled)
		{
			Log.Info(SceneGuardCore.AcceptLine(r.Id, _guardIgnored));
		}
		_guardRowId = r.Id;
		_guardStartAt = Now;
		_guardHasStart = true;
		_guardIgnored = 0;
		return true;
	}

	private string ClearEarlierSpawns(string why, bool legacy)
	{
		if (_gs != null)
		{
			EndGritSession("a new scene started");
		}
		if (_cd != null)
		{
			EndCrewDrop();
		}
		if (_rt != null)
		{
			EndRange("a new scene started");
		}
		if (_rw != null)
		{
			EndRoeWatch("a new scene started");
		}
		if (!SceneGuardCore.Enabled)
		{
			if (!legacy || !SimCore.SceneCleanup)
			{
				return "";
			}
			return ClearLeftovers(why);
		}
		SceneGuardCore.Counts counts = new SceneGuardCore.Counts();
		counts.DroppedJobs = _jobs.Count + ((_job != null) ? 1 : 0);
		_jobs.Clear();
		if (_job != null)
		{
			try
			{
				N.ReleaseModel(_job.Model);
			}
			catch
			{
			}
			_job = null;
		}
		ClearLeftoversCounted(why, counts);
		Log.Info(SceneGuardCore.ClearLine(why, counts));
		return "";
	}

	private string SetupStep(string arg)
	{
		if (arg == "reset")
		{
			string text = SetupCore.Reset();
			Log.Info("[SETUP] " + text);
			return text;
		}
		string result = SetupCore.Next(arg);
		Log.Info("[SETUP] " + arg + " -> " + SetupCore.Describe());
		return result;
	}

	private bool QueueMany(string role, int total, float dist, string rowId)
	{
		List<int> list = new List<int>();
		int num = Math.Max(1, Math.Min(10, total));
		while (num > 0)
		{
			int num2 = Math.Min(5, num);
			list.Add(num2);
			num -= num2;
		}
		if (_jobs.Count + list.Count > 5)
		{
			return false;
		}
		float num3 = dist;
		float num4 = 0f;
		foreach (int item in list)
		{
			Queue(role, item, num3, rowId, num4);
			num3 += 4f;
			num4 += 20f;
		}
		return true;
	}

	private void MissionFlipTick(int now)
	{
		if (MissionFlip.Enabled && now - _mfAt >= 250)
		{
			_mfAt = now;
			bool flag = false;
			try
			{
				flag = Game.IsMissionActive;
			}
			catch
			{
				return;
			}
			string text = MissionFlip.Decide(enabled: true, flag, now);
			if (text != null)
			{
				Log.Info(MissionFlip.Line(text, MissionContext(now)));
			}
		}
	}

	private string MissionContext(int now)
	{
		List<string> list = new List<string>();
		if (_sim != null)
		{
			list.Add("sim:" + _sim.Kind + "/phase" + _sim.Phase);
		}
		if (_hold != null)
		{
			list.Add("hold");
		}
		if (_tieall != null)
		{
			list.Add("tieall");
		}
		if (_kc != null)
		{
			list.Add("killcmp");
		}
		if (_lead != null)
		{
			list.Add("lead");
		}
		if (_heal != null)
		{
			list.Add("heal");
		}
		if (_carry != null)
		{
			list.Add("carry");
		}
		if (_cpr != null)
		{
			list.Add("cpr");
		}
		if (_squad.Count > 0 || _sqPending.Count > 0)
		{
			list.Add("squad:" + _squad.Count + "+" + _sqPending.Count);
		}
		string text = (string.IsNullOrEmpty(_lastRowId) ? "none" : (_lastRowId + " " + MissionFlip.Span(now - _lastRowAt) + " ago"));
		string text2 = "?";
		bool flag = false;
		int num = 0;
		try
		{
			num = N.PlayerPed();
			Vector3 vector = N.Coords(num);
			text2 = (int)vector.X + "," + (int)vector.Y + "," + (int)vector.Z;
			flag = N.OnMount(num);
		}
		catch
		{
		}
		string text3 = "?";
		try
		{
			if (Bridges.Field(Bridges.Outfit(), "_posse") is IEnumerable enumerable)
			{
				int num2 = 0;
				foreach (object item in enumerable)
				{
					_ = item;
					num2++;
				}
				text3 = num2.ToString();
			}
		}
		catch
		{
		}
		string text4 = "?";
		try
		{
			text4 = Bridges.TownHere();
		}
		catch
		{
		}
		return "scenes=" + ((list.Count == 0) ? "none" : string.Join("+", list)) + " men=" + _men.Count + " jobs=" + _jobs.Count + " lastRow=" + text + " menuOpen=" + _open + " mods(Outfit=" + Bridges.OutfitUp + " Hostage=" + Bridges.HostageUp + " Wounds=" + Bridges.WoundsUp + ") posse=" + text3 + " town=" + text4 + " pos=" + text2 + " onMount=" + flag + " " + SetupCore.Describe();
	}

	private void SquadHorseNote(int ped, string role, string rowId)
	{
		try
		{
			if (SquadHorseCore.Wants(SquadHorseCore.Enabled, role, SquadCore.IsSquadRow(rowId)) && !_sqHorseJobs.Any((SquadHorseCore.Job j) => j.Ped == ped))
			{
				SquadHorseCore.Job job = SquadHorseCore.Start(ped, Now);
				_sqHorseJobs.Add(job);
				N.RequestModel(N.Hash(job.Model));
				Log.Info(SquadHorseCore.StartLog(ped, _sqHorseJobs.Count((SquadHorseCore.Job j) => !SquadHorseCore.Settled(j))));
			}
		}
		catch (Exception ex)
		{
			Log.Error("[SQUADHORSE] could not start for ped " + ped + ": " + ex.Message + " - he stays on foot");
		}
	}

	private void SquadHorseTick(int now)
	{
		if (_sqHorseJobs.Count == 0)
		{
			return;
		}
		foreach (SquadHorseCore.Job item in _sqHorseJobs.ToList())
		{
			if (!SquadHorseCore.Settled(item))
			{
				try
				{
					SquadHorseStep(item, now);
				}
				catch (Exception ex)
				{
					item.Stage = SquadHorseCore.Stage.Fallback;
					item.Why = "error: " + ex.Message;
					SquadHorseFall(item, now);
				}
			}
		}
		if (_sqHorseJobs.All(SquadHorseCore.Settled))
		{
			SquadHorseReleaseModels();
		}
	}

	private void SquadHorseStep(SquadHorseCore.Job j, int now)
	{
		uint num = N.Hash(j.Model);
		bool flag = N.Alive(j.Ped);
		bool flag2 = N.ModelValid(num);
		bool modelLoaded = flag2 && N.ModelLoaded(num);
		bool horseAlive = j.Horse != 0 && N.Alive(j.Horse);
		bool riderOnMount = flag && N.OnMount(j.Ped);
		SquadHorseCore.Act act = SquadHorseCore.Next(j, now, flag, flag2, modelLoaded, horseAlive, riderOnMount);
		SquadHorseAct(j, act, now, num);
	}

	private void SquadHorseAct(SquadHorseCore.Job j, SquadHorseCore.Act act, int now, uint hm)
	{
		for (int i = 0; i < 4; i++)
		{
			switch (act)
			{
			default:
				return;
			case SquadHorseCore.Act.RequestModel:
				N.RequestModel(N.Hash(j.Model));
				return;
			case SquadHorseCore.Act.CreateHorse:
			{
				Vector3 vector = N.Coords(j.Ped);
				float heading = N.Heading(j.Ped);
				int num = N.CreatePed(N.Hash(j.Model), vector.X, vector.Y, vector.Z, heading);
				act = SquadHorseCore.OnCreated(j, num, num != 0 && N.Alive(num));
				switch (act)
				{
				case SquadHorseCore.Act.Fall:
					SquadHorseFall(j, now);
					return;
				default:
					return;
				case SquadHorseCore.Act.CreateHorse:
					break;
				}
				break;
			}
			case SquadHorseCore.Act.SetOntoMount:
				N.SetOntoMount(j.Ped, j.Horse, -1);
				return;
			case SquadHorseCore.Act.Finish:
				_sqHorses.Add(j.Horse);
				Log.Info(SquadHorseCore.DoneLog(j, now));
				return;
			case SquadHorseCore.Act.Fall:
				SquadHorseFall(j, now);
				return;
			}
		}
	}

	private void SquadHorseFall(SquadHorseCore.Job j, int now)
	{
		int horse = j.Horse;
		Log.Info(SquadHorseCore.FallbackLog(j, now));
		try
		{
			if (horse != 0)
			{
				N.DeleteHorse(horse);
			}
		}
		catch
		{
		}
		_sqHorses.Remove(horse);
		Status("Squad: a horse did not work out - that rider stays on foot (TestBench.log [SQUADHORSE]).");
	}

	private void SquadHorseReleaseModels()
	{
		string[] models = SquadHorseCore.Models;
		foreach (string s in models)
		{
			try
			{
				N.ReleaseModel(N.Hash(s));
			}
			catch
			{
			}
		}
	}

	private void SquadHorseReset()
	{
		foreach (SquadHorseCore.Job item in _sqHorseJobs.ToList())
		{
			if (SquadHorseCore.Settled(item))
			{
				continue;
			}
			try
			{
				if (item.Horse != 0)
				{
					N.DeleteHorse(item.Horse);
				}
			}
			catch
			{
			}
		}
		_sqHorseJobs.Clear();
	}

	private void SquadHorseLetGo(int ped)
	{
		SquadHorseCore.Job job = _sqHorseJobs.FirstOrDefault((SquadHorseCore.Job x) => x.Ped == ped);
		if (job != null)
		{
			if (job.Horse != 0 && _sqHorses.Contains(job.Horse))
			{
				N.Release(job.Horse);
				_sqHorses.Remove(job.Horse);
			}
			_sqHorseJobs.Remove(job);
		}
	}

	private string SquadLeaveStart(List<SqRider> men)
	{
		if (!SquadLeaveCore.Enabled || men == null || men.Count == 0)
		{
			return "";
		}
		int num = N.PlayerPed();
		Vector3 pc = N.Coords(num);
		int num2 = 0;
		int num3 = 0;
		foreach (SqRider man in men)
		{
			int index = num3++;
			if (N.Alive(man.Ped))
			{
				SqLeaver sqLeaver = new SqLeaver
				{
					Ped = man.Ped,
					Name = man.Name,
					StartAt = Now,
					OrderAt = Now,
					Index = index,
					Count = men.Count
				};
				_sqLeaving.Add(sqLeaver);
				if (SquadWalk(sqLeaver, pc, num))
				{
					num2++;
				}
			}
		}
		if (num2 > 0)
		{
			Log.Info(SquadLeaveCore.StartLog(num2));
		}
		return SquadLeaveCore.Tail(num2);
	}

	private bool SquadWalk(SqLeaver lv, Vector3 pc, int pl)
	{
		try
		{
			Vector3 vector = N.Coords(lv.Ped);
			float[] array = SquadLeaveCore.FanTarget(pc.X, pc.Y, vector.X, vector.Y, N.Heading(pl), lv.Index, lv.Count);
			if (!N.GroundAt(array[0], array[1], out var z))
			{
				z = vector.Z;
			}
			N.WalkTo(lv.Ped, array[0], array[1], z, 1.6f);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void SquadLeaveTick(int now)
	{
		if (_sqLeaving.Count == 0 || now - _sqLeaveCheck < 1000)
		{
			return;
		}
		_sqLeaveCheck = now;
		int num = N.PlayerPed();
		Vector3 pc = N.Coords(num);
		foreach (SqLeaver item in _sqLeaving.ToList())
		{
			bool flag = N.Exists(item.Ped);
			bool flag2 = flag && N.IsDead(item.Ped);
			bool free = false;
			bool onScreen = true;
			float num2 = 0f;
			if (flag && !flag2)
			{
				string woundsState = "";
				try
				{
					woundsState = Bridges.BodyState(item.Ped);
				}
				catch
				{
				}
				free = Core.ReleaseOk(exists: true, dead: false, woundsState, N.IsHogtied(item.Ped), N.IsAttached(item.Ped), Bridges.HeldByHostage(item.Ped), N.IsRagdoll(item.Ped)) && !N.InVehicle(item.Ped);
				Vector3 vector = N.Coords(item.Ped);
				num2 = (float)Math.Sqrt((vector.X - pc.X) * (vector.X - pc.X) + (vector.Y - pc.Y) * (vector.Y - pc.Y));
				onScreen = N.OnScreen(item.Ped);
			}
			SquadLeaveCore.Verdict verdict = SquadLeaveCore.Decide(flag, flag2, free, num2, onScreen, now - item.StartAt, now - item.OrderAt);
			if (verdict != 0)
			{
				switch (verdict)
				{
				case SquadLeaveCore.Verdict.Reissue:
					item.OrderAt = now;
					SquadWalk(item, pc, num);
					continue;
				case SquadLeaveCore.Verdict.Delete:
				{
					bool flag3 = N.DeleteLeaver(item.Ped);
					Log.Info(SquadLeaveCore.EndLog(item.Name, item.Ped, flag3 ? ("removed at " + (int)num2 + " m, out of sight") : ("could not remove at " + (int)num2 + " m, left to the game")));
					break;
				}
				default:
					Log.Info(SquadLeaveCore.EndLog(item.Name, item.Ped, (flag && !flag2) ? "no longer free (hurt, tied, held or carried): let go" : "gone or dead: let go"));
					break;
				}
				_sqLeaving.Remove(item);
			}
		}
	}

	private bool IsSquadPed(int ped)
	{
		if (!_sqPending.Contains(ped))
		{
			return _squad.Any((SqRider s) => s.Ped == ped);
		}
		return true;
	}

	private string WoundTestRider(string arg)
	{
		if (!PatchCheckCore.WoundSetup)
		{
			return PatchCheckCore.WoundOff();
		}
		if (!PatchCheckCore.WoundArgOk(arg))
		{
			return "woundtest: only Flesh@LUpperArm is allowed.";
		}
		int num = 0;
		SqRider[] array = _squad.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			int ped = array[i].Ped;
			if (ped != 0 && N.Alive(ped) && Bridges.IsMember(ped) && !N.IsHogtied(ped) && !N.IsRagdoll(ped))
			{
				num = ped;
				break;
			}
		}
		if (num == 0)
		{
			return PatchCheckCore.NoRider();
		}
		if (!Bridges.WoundsCmd("wound", num, arg))
		{
			return "Wounds is not running.";
		}
		Log.Info("[PATCHCHECK] woundtest: " + arg + " on test rider " + num);
		return "Your test rider got a " + arg.Replace("@", " wound on ") + ".";
	}

	private string SquadStep(string arg, string rowId)
	{
		if (!SquadCore.Enabled)
		{
			return "Squad rows are off (TestBench.ini SquadRiders=false).";
		}
		if (arg == "dismiss")
		{
			return SquadDismiss();
		}
		if (arg == "status")
		{
			return SquadSummary();
		}
		int num = SquadCore.CountOf(arg);
		if (num == 0)
		{
			return "bad squad step " + arg;
		}
		if (!Bridges.OutfitUp)
		{
			return "Outfit is not running - no gang to join.";
		}
		if (_squad.Count > 0 || _sqPending.Count > 0)
		{
			SquadDismiss();
		}
		List<int[]> list = SquadCore.Plan(num);
		if (_jobs.Count + list.Count > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		RiderNames.Reset();
		SquadHorseReset();
		_sqWant = num;
		_sqStartedAt = Now;
		_sqPending.Clear();
		_sqLast = "";
		_sqRowId = rowId ?? "";
		float num2 = 0f;
		foreach (int[] item in list)
		{
			Queue("crew", item[0], item[1], rowId, num2);
			num2 += 25f;
		}
		Log.Info("[SQUAD] start " + num + " riders (" + string.Join("+", list.Select((int[] p) => p[0].ToString())) + ") Outfit=" + Bridges.OutfitUp);
		return "Spawning " + num + " test rider" + ((num == 1) ? "" : "s") + " into your gang...";
	}

	private void NoteSquadPed(string role, int ped, string rowId)
	{
		if (_sqWant != 0 && !(role != "crew") && SquadCore.JobRowOk(rowId, _sqRowId) && N.Alive(ped))
		{
			if (!_sqPending.Contains(ped))
			{
				_sqPending.Add(ped);
			}
			SquadHorseNote(ped, role, rowId);
		}
	}

	private List<SquadCore.Entry> SquadEntries()
	{
		Vector3 vector = N.Coords(N.PlayerPed());
		List<SquadCore.Entry> list = new List<SquadCore.Entry>();
		foreach (SqRider item in _squad)
		{
			bool flag = N.Exists(item.Ped) && !N.IsDead(item.Ped);
			string mode = (flag ? Bridges.PosseMode(item.Ped) : null);
			int distM = 0;
			try
			{
				if (flag)
				{
					Vector3 vector2 = N.Coords(item.Ped);
					distM = (int)Math.Sqrt((vector2.X - vector.X) * (vector2.X - vector.X) + (vector2.Y - vector.Y) * (vector2.Y - vector.Y));
				}
			}
			catch
			{
			}
			list.Add(new SquadCore.Entry
			{
				Name = item.Name,
				Alive = flag,
				Member = (flag && Bridges.IsMember(item.Ped)),
				Mode = mode,
				DistM = distM,
				Tries = item.Tries,
				Gave = item.Gave
			});
		}
		return list;
	}

	private string SquadSummary()
	{
		return SquadCore.Summary(SquadEntries(), _sqWant);
	}

	private void SquadTick(int now)
	{
		if (_sqWant == 0)
		{
			return;
		}
		if (_sqPending.Count > 0 && (_sqPending.Count >= _sqWant || now - _sqStartedAt > 25000) && SquadHorseCore.RegistrationMayGo(_sqHorseJobs, now - _sqStartedAt, 25000))
		{
			foreach (int item in _sqPending.ToList())
			{
				if (N.Alive(item))
				{
					string result = Bridges.RideTemp(item, "Test rider");
					string name = Bridges.NameOf(item) ?? RiderNames.Decorate(item, "Test rider", RiderNames.Enabled);
					_squad.Add(new SqRider
					{
						Ped = item,
						Name = RiderNames.Decorate(item, "Test rider", RiderNames.Enabled),
						RegAt = now
					});
					Log.Info(SquadCore.RegLog(name, item, result, 0));
				}
			}
			_sqPending.Clear();
			_sqLastCheck = now;
		}
		if (_squad.Count == 0 || now - _sqLastCheck < 2000)
		{
			return;
		}
		_sqLastCheck = now;
		foreach (SqRider item2 in _squad)
		{
			bool flag = N.Exists(item2.Ped) && !N.IsDead(item2.Ped);
			bool flag2 = flag && Bridges.IsMember(item2.Ped);
			if (SquadCore.NeedsReRegister(flag, flag2, now - item2.RegAt, item2.Tries))
			{
				item2.Tries++;
				Log.Info(SquadCore.LostLog(item2.Name, item2.Ped, item2.Tries));
				string result2 = Bridges.RideTemp(item2.Ped, "Test rider");
				item2.RegAt = now;
				Log.Info(SquadCore.RegLog(item2.Name, item2.Ped, result2, item2.Tries));
			}
			else if (flag && !flag2 && item2.Tries >= 3 && !item2.Gave && now - item2.RegAt >= 2500)
			{
				item2.Gave = true;
				Log.Info("[SQUAD] GAVE UP " + item2.Name + " ped=" + item2.Ped + ": Outfit keeps dropping him (story-mission flag? needs Outfit 0.7.357)");
			}
			else if (flag2 && item2.Tries > 0)
			{
				_ = item2.Gave;
			}
		}
		string text = SquadSummary();
		if (text != _sqLast)
		{
			_sqLast = text;
			Status(text);
		}
	}

	private string SquadDismiss()
	{
		int num = 0;
		int num2 = 0;
		List<SqRider> list = new List<SqRider>();
		foreach (SqRider item in _squad.ToList())
		{
			int h = item.Ped;
			if (!N.Exists(h))
			{
				_squad.Remove(item);
				continue;
			}
			if (N.IsDead(h))
			{
				_squad.Remove(item);
				num2++;
				continue;
			}
			string woundsState = "";
			try
			{
				woundsState = Bridges.BodyState(h);
			}
			catch
			{
			}
			if (!Core.ReleaseOk(exists: true, dead: false, woundsState, N.IsHogtied(h), N.IsAttached(h), Bridges.HeldByHostage(h), N.IsRagdoll(h)))
			{
				num2++;
				continue;
			}
			string text = Bridges.DropTempRider(h);
			if (text != "ok" && text != "not-member" && text != "not-temp" && text != "not-in-posse")
			{
				Log.Info("[SQUAD] dismiss " + item.Name + ": " + text);
				num2++;
				continue;
			}
			SquadHorseLetGo(h);
			N.Release(h);
			num++;
			_squad.Remove(item);
			list.Add(item);
			Man man = _men.FirstOrDefault((Man x) => x.Ped == h);
			if (man != null)
			{
				if (man.Blip != 0)
				{
					N.RemoveBlip(man.Blip);
				}
				_men.Remove(man);
			}
		}
		foreach (int item2 in _sqPending.ToList())
		{
			if (N.Alive(item2))
			{
				SquadHorseLetGo(item2);
				N.Release(item2);
				num++;
			}
		}
		_sqPending.Clear();
		if (_squad.Count == 0)
		{
			_sqWant = 0;
		}
		string text2 = SquadCore.DismissText(num, num2);
		text2 += SquadLeaveStart(list);
		Log.Info("[SQUAD] dismiss: " + text2);
		return text2;
	}

	private string SubdueTestStep(string arg, string rowId)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		if (arg == "stop")
		{
			_sdtRun++;
			_sdtDone = true;
			return "Subdue test watcher stopped.";
		}
		if (arg != "go")
		{
			return "sd: give go or stop.";
		}
		try
		{
			string text = Bridges.OutfitVersion();
			if (text == null || !SubdueTestCore.VersionOk(text))
			{
				string text2 = SubdueTestCore.NeedText(text);
				Log.Info("[SUBDUE-TEST] " + text2);
				return text2;
			}
			Type type = Bridges.HostageType("OutfitMod.Subdue");
			if (!(type != null) || !Convert.ToBoolean(Bridges.Field(type, "Enabled") ?? ((object)false)))
			{
				string text3 = SubdueTestCore.OffText();
				Log.Info("[SUBDUE-TEST] " + text3);
				return text3;
			}
			if (_jobs.Count > 0)
			{
				return "Busy - wait for the last spawn.";
			}
			string text4 = SquadStep("1", rowId);
			if (text4 == null || !text4.StartsWith("Spawning"))
			{
				Log.Info("[SUBDUE-TEST] INFO not started: " + text4);
				return text4;
			}
			float dist = SetupCore.Dist(5f);
			Queue("brawler", 1, dist, rowId);
			_sdt = new SubdueTestCore.Tracker();
			_sdtBrawler = 0;
			_sdtRider = 0;
			_sdtDone = false;
			_sdtT0 = Now;
			_sdtLogAt = -1000;
			_sdtStartLine = "";
			int run = ++_sdtRun;
			After(2000, delegate
			{
				SdtPoll(run);
			});
			Log.Info("[SUBDUE-TEST] INFO start: one test rider with a gun + ONE unarmed man at " + dist.ToString("0") + " m who attacks you; Outfit " + text + "; watching " + 52 + " s");
			return "Spawning one test rider and one unarmed man who attacks you. Do not shoot or tie him. Watching " + 52 + " s...";
		}
		catch (Exception ex)
		{
			return "could not start the subdue test (" + ex.Message + ")";
		}
	}

	private void SdtPoll(int run)
	{
		if (run != _sdtRun || _sdtDone || _sdt == null)
		{
			return;
		}
		try
		{
			int num = Now - _sdtT0;
			if (_sdtBrawler == 0)
			{
				Man man = _men.LastOrDefault((Man x) => x.Role == "brawler" && N.Exists(x.Ped));
				if (man != null)
				{
					_sdtBrawler = man.Ped;
					Log.Info("[SUBDUE-TEST] INFO unarmed man is ped " + _sdtBrawler);
				}
			}
			if (_sdtRider == 0 || !N.Alive(_sdtRider))
			{
				_sdtRider = _squad.FirstOrDefault((SqRider x) => N.Alive(x.Ped))?.Ped ?? 0;
			}
			if (_sdtBrawler != 0 && num - _sdtLogAt >= 1000)
			{
				_sdtLogAt = num;
				SdtReadLog(num);
			}
			if (_sdtBrawler != 0 && _sdtRider != 0)
			{
				int sdtBrawler = _sdtBrawler;
				int sdtRider = _sdtRider;
				SubdueTestCore.Sample sample = new SubdueTestCore.Sample
				{
					T = num,
					Alive = N.Alive(sdtBrawler),
					RiderAlive = N.Alive(sdtRider)
				};
				if (sample.Alive)
				{
					sample.Hp = N.Health(sdtBrawler);
					sample.Held = Bridges.HeldByHostage(sdtBrawler);
					sample.Bound = Bridges.BoundByHostage(sdtBrawler);
					sample.Hogtied = N.IsHogtied(sdtBrawler);
					sample.BeingHogtied = N.IsBeingHogtied(sdtBrawler);
					sample.TargetGun = N.HasWeaponInHand(sdtBrawler);
					sample.RiderGun = N.HasWeaponInHand(sdtRider);
					sample.DamagedByRider = N.DamagedBy(sdtBrawler, sdtRider);
					Vector3 vector = N.Coords(sdtBrawler);
					Vector3 vector2 = N.Coords(sdtRider);
					float num2 = vector.X - vector2.X;
					float num3 = vector.Y - vector2.Y;
					float num4 = vector.Z - vector2.Z;
					sample.RiderNear = Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4) <= 3.5;
				}
				bool violation = _sdt.Violation;
				bool num5 = _sdt.GaveUpAt >= 0;
				_sdt.Feed(sample);
				if (!num5 && _sdt.GaveUpAt >= 0)
				{
					Log.Info("[SUBDUE-TEST] INFO he gave up (" + _sdt.GaveUpKind + ") at " + num / 1000 + " s");
				}
				if (!violation && _sdt.Violation)
				{
					Log.Info("[SUBDUE-TEST] INFO violation seen (the verdict line will say FAIL): " + string.Join("; ", _sdt.Reasons()));
				}
			}
			if (_sdt.ShouldConclude(num))
			{
				SdtConclude(num);
				return;
			}
		}
		catch (Exception ex)
		{
			Log.Info("[SUBDUE-TEST] INFO watcher error: " + ex.Message);
		}
		int rr = run;
		After(250, delegate
		{
			SdtPoll(rr);
		});
	}

	private void SdtReadLog(int t)
	{
		bool flag = _sdt.Started;
		string text = _sdt.EndReason;
		int endBlows = _sdt.EndBlows;
		foreach (string item in SdtTail("Outfit.log"))
		{
			int num = PatchCheckCore.LineAgeSec(item, DateTime.Now.TimeOfDay);
			if (num < 0 || num > t / 1000 + 6)
			{
				continue;
			}
			if (SubdueTestCore.ParseStart(item, _sdtBrawler))
			{
				if (!flag)
				{
					_sdtStartLine = ((item.Length > 160) ? item.Substring(0, 160) : item);
				}
				flag = true;
			}
			if (SubdueTestCore.ParseEnd(item, _sdtBrawler, out var reason, out var blows))
			{
				text = reason;
				endBlows = blows;
			}
		}
		bool num2 = flag && !_sdt.Started;
		bool flag2 = text != null && _sdt.EndReason == null;
		_sdt.NoteLog(t, flag, text, endBlows);
		if (num2)
		{
			Log.Info("[SUBDUE-TEST] INFO beating started: " + _sdtStartLine);
		}
		if (flag2)
		{
			Log.Info("[SUBDUE-TEST] INFO beating ended: \"" + text + "\", Outfit counted " + endBlows + " blows");
		}
	}

	private void SdtConclude(int t)
	{
		_sdtDone = true;
		try
		{
			OutfitHookRun.Do("subdue", "go");
		}
		catch
		{
		}
		string text = _sdt.Line(t);
		Log.Info(text);
		Status((text.Length > 200) ? text.Substring(0, 200) : text);
	}

	private static IEnumerable<string> SdtTail(string file)
	{
		List<string> list = new List<string>();
		try
		{
			string path = Path.Combine(Path.GetDirectoryName(Log.FilePath) ?? "", file);
			if (!File.Exists(path))
			{
				return list;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			fileStream.Seek(Math.Max(0L, fileStream.Length - 400000), SeekOrigin.Begin);
			using StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
			string item;
			while ((item = streamReader.ReadLine()) != null)
			{
				list.Add(item);
			}
		}
		catch
		{
		}
		return list;
	}

	public TestBenchScript()
	{
		string text = ResolveDir();
		Log.FilePath = Path.Combine(text, "TestBench.log");
		_cfg = Config.Load(Path.Combine(text, "TestBench.ini"));
		SimCore.OutfitIniPath = Path.Combine(text, "Outfit.ini");
		DspReg.Init(text);
		Log.Info("---- session start, TestBench v" + typeof(TestBenchScript).Assembly.GetName().Version?.ToString() + " Enabled=" + _cfg.Enabled + " FullMenu=" + _cfg.FullMenu + " MenuKey=" + _cfg.Combo?.Text + " rows=" + Rows.All.Count + " SpawnRetry=" + SpawnCore.Enabled + " tries=" + SpawnCore.Tries + " gap=" + SpawnCore.GapMs + "ms crowd=" + SpawnCore.CrowdPool + "/" + SpawnCore.CrowdNear + " clear=" + SpawnCore.ClearAmbient + "x" + SpawnCore.ClearCount + " SpawnSpread=" + SpreadCore.Enabled + " SurrenderSims=" + SimCore.Enabled + " HealSims=" + HealCore.Enabled + " LeadSims=" + LeadCore.Enabled + " CarrySims=" + CarryCore.Enabled + " CprSims=" + CprCore.Enabled + " ExchangeSims=" + XchgCore.Enabled + " SurrenderSpawnFar=" + SimCore.SpawnFar + " SurrenderSpawnMinM=" + SimCore.SpawnMinM + " SceneSetsRow9=" + SimCore.SceneSetsRow9 + " SpawnArmed=" + SpawnCore.Armed + " SceneCleanup=" + SimCore.SceneCleanup + " EnemyGivesUpReport=" + GiveUpCore.Enabled);
		Log.Info("[ANIMPLAY] AnimPlayer=" + AnimPlayerCore.Enabled + " SpawnDistM=" + AnimPlayerCore.SpawnDistM + " HoldLastFrame=" + AnimPlayerCore.HoldLastFrame + " clips=" + AnimPlayerCore.All.Length);
		Log.Info("[HIDDEN] " + HiddenCore.Describe() + " | SquadRiders=" + SquadCore.Enabled + " | SceneDebounce=" + SceneGuardCore.Enabled + " | RoeRows=" + RoeRowsCore.Enabled + " RoeNames=" + RoeRowsCore.NewNames + " CombatGrit=" + GritLogCore.Enabled + " | " + RowCleanupCore.Describe() + " | " + PatchMenuCore.Describe());
		if (_cfg.KeyNote != null)
		{
			Log.Error(_cfg.KeyNote);
		}
		if (!_cfg.Enabled)
		{
			Log.Info("TestBench off (TestBench.ini Enabled=false) - no key, no menu, no spawns");
			return;
		}
		base.Tick += OnTick;
		base.KeyDown += delegate(object s, KeyEventArgs e)
		{
			lock (_keys)
			{
				if (_keys.Count < 16)
				{
					_keys.Enqueue(e);
				}
			}
		};
	}

	private string ResolveDir()
	{
		try
		{
			string baseDirectory = base.BaseDirectory;
			if (!string.IsNullOrEmpty(baseDirectory) && Directory.Exists(baseDirectory))
			{
				return baseDirectory;
			}
		}
		catch
		{
		}
		try
		{
			string directoryName = Path.GetDirectoryName(new Uri(typeof(TestBenchScript).Assembly.CodeBase).LocalPath);
			if (Directory.Exists(directoryName))
			{
				return directoryName;
			}
		}
		catch
		{
		}
		return Path.Combine(Environment.CurrentDirectory, "scripts");
	}

	private void Status(string s)
	{
		_status = s ?? "";
		_statusAt = Now;
		Log.Info("status: " + _status);
	}

	private List<Row> GroupRows(int gi)
	{
		string[] g = ShownGroups;
		if (gi < 0 || gi >= g.Length)
		{
			return new List<Row>();
		}
		if (PatchMenuCore.Enabled)
		{
			return PatchMenuCore.RowsFor(g[gi], Rows.All);
		}
		return Rows.All.Where((Row r) => r.Group == g[gi] && !HiddenCore.IsHidden(r.Id) && !RowCleanupCore.IsCleaned(r.Id) && !RoeRowsCore.HidesOldRow(r.Id)).ToList();
	}

	private void ClampMenu()
	{
		int num = ShownGroups.Length;
		if (num <= 0)
		{
			_level = 0;
			_gi = 0;
			_ri = 0;
			_top = 0;
			return;
		}
		if (_gi < 0 || _gi >= num)
		{
			_gi = 0;
			_ri = 0;
			_top = 0;
			if (_level == 1)
			{
				_level = 0;
			}
		}
		List<Row> list = GroupRows(_gi);
		if (_ri < 0 || (_level == 1 && list.Count > 0 && _ri >= list.Count))
		{
			_ri = 0;
			_top = 0;
		}
	}

	private static string RowLabel(Row r)
	{
		if (!AnimPlayerCore.IsRow(r.Id))
		{
			if (!(r.Id == "surany"))
			{
				if (!SetupCore.IsSetupRow(r.Id))
				{
					return r.Label;
				}
				return SetupCore.RowLabel(r.Id);
			}
			return SimCore.AnyMeansLabel(SimCore.LiveAnyMeans());
		}
		return AnimPlayerCore.RowLabel(r.Id);
	}

	private static string RowDo(Row r)
	{
		if (!AnimPlayerCore.IsRow(r.Id))
		{
			if (!(r.Id == "surany"))
			{
				return r.Do;
			}
			return SimCore.AnyMeansDo(SimCore.LiveAnyMeans());
		}
		return AnimPlayerCore.RowDo(r.Id);
	}

	private static string RowSee(Row r)
	{
		if (!AnimPlayerCore.IsRow(r.Id))
		{
			if (!(r.Id == "surany"))
			{
				return r.See;
			}
			return SimCore.AnyMeansSee(SimCore.LiveAnyMeans());
		}
		return AnimPlayerCore.RowSee(r.Id);
	}

	private void OnTick(object sender, EventArgs e)
	{
		try
		{
			int now = Now;
			KeyEventArgs[] array;
			lock (_keys)
			{
				array = _keys.ToArray();
				_keys.Clear();
			}
			KeyEventArgs[] array2 = array;
			foreach (KeyEventArgs k in array2)
			{
				HandleKey(k);
			}
			SpawnTick(now);
			SimTick(now);
			HoldTick(now);
			CrewDropTick(now);
			GiveUpTick(now);
			TieAllTick(now);
			CombatTick(now);
			GritBenchTick(now);
			RoeTick(now);
			KillCmpTick(now);
			SquadHorseTick(now);
			SquadTick(now);
			SquadLeaveTick(now);
			MissionFlipTick(now);
			HealTick(now);
			LeadTick(now);
			CarryTick(now);
			CprTick(now);
			TeleportTick(now);
			DelayedTick(now);
			ReleaseTick(now);
			DespawnTick(now);
			AnimPlayerTick(now);
			RangeTick(now);
			int num = N.PlayerPed();
			if (_open && (num == 0 || N.IsDead(num)))
			{
				_open = false;
				Log.Info("menu closed: you died");
			}
			if (_open)
			{
				string[] menuControls = MenuControls;
				for (int i = 0; i < menuControls.Length; i++)
				{
					N.DisableControl(menuControls[i]);
				}
				Draw();
			}
			else if (_hint != null && now < _hintUntil)
			{
				Gfx.Text(_hint, 0.026f, 0.046f, 0.3f, 230, 230, 230, 255);
			}
		}
		catch (Exception ex)
		{
			Log.Error("tick: " + ex.Message);
		}
	}

	private void HandleKey(KeyEventArgs k)
	{
		int keyCode = (int)k.KeyCode;
		if (Core.Matches(_cfg.Combo, keyCode, k.Control, k.Shift, k.Alt))
		{
			if (_open)
			{
				_open = false;
				Log.Info("menu closed (hotkey)");
				return;
			}
			if (Bridges.OtherMenuOpen())
			{
				_hint = "Test bench: close the other menu first.";
				_hintUntil = Now + 3000;
				return;
			}
			_open = true;
			_armedId = null;
			ClampMenu();
			Log.Info("menu open FullMenu=" + _cfg.FullMenu + " groups=" + string.Join(",", ShownGroups));
		}
		else
		{
			if (!_open || k.Control || k.Alt)
			{
				return;
			}
			List<Row> list = ((_level == 0) ? null : GroupRows(_gi));
			int count = ((_level == 0) ? ShownGroups.Length : (list?.Count ?? 0));
			switch (k.KeyCode)
			{
			case Keys.Up:
				Move(-1, count);
				break;
			case Keys.Down:
				Move(1, count);
				break;
			case Keys.Back:
				_armedId = null;
				if (_level == 1)
				{
					_level = 0;
					_top = 0;
				}
				else
				{
					_open = false;
					Log.Info("menu closed (Backspace)");
				}
				break;
			case Keys.Return:
				if (_level == 0)
				{
					_level = 1;
					_ri = 0;
					_top = 0;
					_armedId = null;
				}
				else if (list != null && _ri >= 0 && _ri < list.Count)
				{
					Run(list[_ri]);
				}
				break;
			}
		}
	}

	private void Move(int d, int count)
	{
		_armedId = null;
		if (count != 0)
		{
			if (_level == 0)
			{
				_gi = (_gi + d + count) % count;
			}
			else
			{
				_ri = (_ri + d + count) % count;
			}
		}
	}

	private void Draw()
	{
		new List<(string, float, int, int, int, bool)>();
		string text;
		List<string> list;
		int num;
		if (_level == 0)
		{
			text = "TEST BENCH " + typeof(TestBenchScript).Assembly.GetName().Version.ToString(3) + (_cfg.FullMenu ? " - pick a mod" : " - Hostage / Wounds / Test options");
			list = ShownGroups.Select((string g, int i) => g + "  (" + GroupRows(i).Count + ")").ToList();
			num = _gi;
		}
		else
		{
			text = ShownGroups[_gi];
			list = (from r in GroupRows(_gi)
				select (Core.Armed(_armedId, _armedAt, r.Id, Now) ? "Press Enter again: " : "") + RowLabel(r) + ((_ran.Contains(r.Id) && r.Group != "Test options" && r.Group != "Animation player") ? "   - done" : "")).ToList();
			num = _ri;
		}
		_top = Core.ScrollTop(num, _top, 12, list.Count);
		int num2 = Math.Min(12, list.Count);
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		if (_level == 1)
		{
			Row r2 = GroupRows(_gi)[_ri];
			list2 = Core.Wrap("Do: " + RowDo(r2), 74, 5);
			list3 = Core.Wrap("You should see: " + RowSee(r2), 74, 5);
		}
		else
		{
			list2 = Core.Wrap(_cfg.FullMenu ? "Up/Down to pick a mod, Enter to open it. Each row sets up one test; the lines under it say what to do and what you should see. Easiest tests are at the top." : "Up/Down to pick Hostage or Wounds, Enter to open it. Each row sets up one test; the lines under it say what to do and what you should see. Easiest tests are at the top. Set [TestBench] FullMenu=true to show every menu again.", 74, 3);
		}
		List<string> list4 = Core.Wrap((Now - _statusAt < 20000) ? _status : "", 74, 2);
		float num3 = (float)(list2.Count + list3.Count + list4.Count) * 0.022f + 0.012f;
		float h = 0.028f * (float)(num2 + 2) + num3 + 0.01f;
		Gfx.Rect(0.018f, 0.042f, 0.36f, h, Bg[0], Bg[1], Bg[2], Bg[3]);
		Gfx.Text(text + ((list.Count > 12) ? ("   " + (num + 1) + "/" + list.Count) : ""), 0.026f, 0.046f, 0.32f, 230, 230, 230, 255);
		for (int j = 0; j < num2; j++)
		{
			int num4 = _top + j;
			float num5 = 0.042f + 0.028f * (float)(j + 1) + 0.004f;
			if (num4 == num)
			{
				Gfx.Rect(0.021f, num5 - 0.002f, 0.354f, 0.026f, Hi[0], Hi[1], Hi[2], Hi[3]);
			}
			bool flag = _level == 1 && _ran.Contains(GroupRows(_gi)[num4].Id) && GroupRows(_gi)[num4].Group != "Test options" && GroupRows(_gi)[num4].Group != "Animation player";
			Gfx.Text(list[num4], 0.026f, num5, 0.29f, flag ? 170 : 255, flag ? 200 : 255, flag ? 170 : 255, 255);
		}
		float num6 = 0.042f + 0.028f * (float)(num2 + 1) + 0.008f;
		foreach (string item in list2)
		{
			Gfx.Text(item, 0.026f, num6, 0.25f, 235, 235, 235, 255);
			num6 += 0.022f;
		}
		foreach (string item2 in list3)
		{
			Gfx.Text(item2, 0.026f, num6, 0.25f, 190, 220, 190, 255);
			num6 += 0.022f;
		}
		foreach (string item3 in list4)
		{
			Gfx.Text(item3, 0.026f, num6, 0.25f, 240, 210, 150, 255);
			num6 += 0.022f;
		}
		Gfx.Text((_level == 0) ? "Up/Down move   Enter open   Backspace close" : "Up/Down move   Enter run   Backspace back", 0.026f, num6 + 0.002f, 0.24f, 180, 180, 180, 255);
	}

	private void Run(Row r)
	{
		if (!r.HasTrigger)
		{
			Status("Nothing to spawn for this one - follow the lines below.");
			_ran.Add(r.Id);
			Log.Info("[ROW] " + r.Id + " (info only)");
			return;
		}
		if (r.Confirm && !Core.Armed(_armedId, _armedAt, r.Id, Now))
		{
			_armedId = r.Id;
			_armedAt = Now;
			return;
		}
		_armedId = null;
		if (!SceneRowGate(r))
		{
			return;
		}
		Log.Info("[ROW] " + r.Id + " trigger " + r.Trigger);
		_lastRowId = r.Id;
		_lastRowAt = Now;
		List<string> list = new List<string>();
		string[] steps = r.Steps;
		foreach (string text in steps)
		{
			if (HostageRowsCore.IsGate(text))
			{
				string text2 = HostageHookRun.Gate(text);
				if (text2 != null)
				{
					Status(text2);
					_ran.Add(r.Id);
					Log.Info("[ROW] " + r.Id + " skipped: " + text2);
					return;
				}
				continue;
			}
			if (LfdReviveTestRun.IsGate(text))
			{
				string text3 = LfdReviveTestRun.Gate();
				if (text3 != null)
				{
					Status(text3);
					_ran.Add(r.Id);
					Log.Info("[ROW] " + r.Id + " skipped: " + text3);
					return;
				}
				continue;
			}
			if (HonorCountsTestRun.IsGate(text))
			{
				string text4 = HonorCountsTestRun.Gate();
				if (text4 != null)
				{
					Status(text4);
					_ran.Add(r.Id);
					Log.Info("[ROW] " + r.Id + " skipped: " + text4);
					return;
				}
				continue;
			}
			if (DelayedLethalTestRun.IsGate(text))
			{
				string text5 = DelayedLethalTestRun.Gate(r.Id);
				if (text5 != null)
				{
					Status(text5);
					_ran.Add(r.Id);
					Log.Info("[ROW] " + r.Id + " skipped: " + text5);
					return;
				}
				continue;
			}
			if (SmallEntryTestRun.IsGate(text))
			{
				string text6 = SmallEntryTestRun.Gate();
				if (text6 != null)
				{
					Status(text6);
					_ran.Add(r.Id);
					Log.Info("[ROW] " + r.Id + " skipped: " + text6);
					return;
				}
				continue;
			}
			try
			{
				string text7 = Step(text, r);
				if (!string.IsNullOrEmpty(text7))
				{
					list.Add(text7);
				}
			}
			catch (Exception ex)
			{
				list.Add("failed: " + (ex.InnerException?.Message ?? ex.Message));
				Log.Error("[ROW] " + r.Id + " " + text + ": " + ex);
			}
		}
		_ran.Add(r.Id);
		Status(string.Join(" ", list));
	}

	private string Step(string step, Row r)
	{
		int ped = N.PlayerPed();
		string text = Core.StepVerb(step);
		string text2 = Core.StepArg(step, 1);
		string text3 = Core.StepArg(step, 2);
		switch (text)
		{
		case "cash":
		{
			int num4 = int.Parse(text2 ?? "100");
			if (!N.AddCash(num4 * 100))
			{
				return "Cash: the game refused.";
			}
			return "+$" + num4 + ".";
		}
		case "guns":
			N.GiveWeapon(ped, "WEAPON_REVOLVER_SCHOFIELD", 60, equip: false);
			N.GiveWeapon(ped, "WEAPON_REPEATER_CARBINE", 100, equip: false);
			return "Schofield + Carbine Repeater given.";
		case "heal":
			if (!Bridges.WoundsCmd("heal", ped, ""))
			{
				return "Wounds is not running.";
			}
			return "Wounds: healed.";
		case "woundme":
			if (!Bridges.WoundsCmd("wound", ped, text2))
			{
				return "Wounds is not running.";
			}
			return "Wounds: " + text2.Replace("@", " wound on ") + ".";
		case "woundcrew":
			return WoundCrew(text2);
		case "clock":
		{
			int h = int.Parse(text2 ?? "6");
			N.AddClockHours(h);
			return "Clock +" + h + " h.";
		}
		case "weather":
			N.Weather((text2 == "snow") ? "SNOW" : "SUNNY");
			if (!(text2 == "snow"))
			{
				return "Clear weather.";
			}
			return "Snow.";
		case "clear":
			return ClearMen(all: true);
		case "tp":
			return Teleport(text2);
		case "brawler":
		case "captive":
		case "armed":
		case "stranger":
		case "robber":
		{
			float dist3 = SetupCore.Dist((text == "robber") ? 8f : 4f);
			int num3 = ((!(text == "armed") && !(text == "brawler")) ? 1 : SetupCore.Count(1));
			if (num3 > 1)
			{
				if (!QueueMany(text, num3, dist3, r.Id))
				{
					return "Busy - wait for the last spawn.";
				}
				return "Spawning " + num3 + "...";
			}
			Queue(text, 1, dist3, r.Id);
			return "Spawning...";
		}
		case "gunman":
		{
			ClearEarlierSpawns("gunman", legacy: true);
			float dist = SetupCore.Dist((text2 != null) ? float.Parse(text2, CultureInfo.InvariantCulture) : 20f);
			int num = ((r.Id == "giveup") ? 1 : SetupCore.Count(1));
			if (num > 1)
			{
				if (!QueueMany("gunman", num, dist, r.Id))
				{
					return "Busy - wait for the last spawn.";
				}
				return "Spawning " + num + " gunmen...";
			}
			Queue("gunman", 1, dist, r.Id);
			return "Spawning a gunman...";
		}
		case "squad":
		{
			ClearEarlierSpawns("squad", legacy: false);
			int num2 = SetupCore.Count(int.Parse(text2 ?? "3"));
			float dist2 = SetupCore.Dist((text3 != null) ? float.Parse(text3, CultureInfo.InvariantCulture) : 35f);
			if (num2 > 5)
			{
				if (!QueueMany("squad", num2, dist2, r.Id))
				{
					return "Busy - wait for the last spawn.";
				}
				return "Spawning " + num2 + " armed men " + dist2.ToString("0") + " m out...";
			}
			Queue("squad", num2, dist2, r.Id);
			return "Spawning " + num2 + " armed men " + dist2.ToString("0") + " m out...";
		}
		case "outfit":
			return OutfitStep(text2);
		case "heat":
			return HeatStep(text2);
		case "gift":
		case "ob":
		case "fav":
		case "nem":
			return HookStep(text, step);
		case "sl":
			return StrictLawStep(text2);
		case "intel":
			return IntelStep(text2);
		case "fun":
			return FuneralStep(text2);
		case "sim":
			return StartSim(text2, r.Id);
		case "healcap":
			return StartHeal(r.Id);
		case "holdcap":
			return StartHold(r.Id);
		case "deadname":
			return DeadNameTestRun.Do(text2);
		case "pfcheck":
			return PfCheckTestRun.Do(text2);
		case "stayput":
			return StayPutTestRun.Do(text2);
		case "flee":
			return FleeTestRun.Do(text2);
		case "personality":
			return PersonalityTestRun.Do(text2);
		case "events":
			return EventsTestRun.Do(text2);
		case "woundtest":
			return WoundTestRider(text2);
		case "patchcheck":
			return PatchCheckRun.Run(text2);
		case "owners":
			return OwnersTestRun.Do(text2);
		case "grittune":
			return GritTuneTestRun.Run();
		case "crewdrop":
			return StartCrewDrop(r.Id, CrewDropTestCore.IsFar(text2));
		case "killcmp":
			return StartKillCmp(r.Id);
		case "animp":
			return ApStep(text2);
		case "rangetest":
			return RangeStep(text2);
		case "letgo":
			return LetGoTestRun.Do(text2);
		case "ohook":
			return OutfitHookRun.Do(text2, text3);
		case "hrows":
			return HostageHookRun.Do(text2, text3);
		case "h30":
			return Hostage30(text2, r.Id);
		case "sd":
			return SubdueTestStep(text2, r.Id);
		case "gw2":
			return Gw2ProbeRun.Do(text2);
		case "chron":
			return ChronicleRun.Do(text2);
		case "dlife":
			return DlifeRun.Do(text2);
		case "gb":
			return GritBenchStep(text2, text3, r.Id);
		case "smallentry":
			return SmallEntryTestRun.Do(text2);
		case "despawn":
			return DespawnStep(text2, text3);
		case "persistclean":
			return PersistCleanRun.Do();
		case "lfdrevive":
			return LfdReviveTestRun.Do(text2);
		case "honorcounts":
			return HonorCountsTestRun.Do(text2);
		case "dlethal":
			return DelayedLethalTestRun.Do(text2, text3, Core.StepArg(step, 3));
		case "persistdup":
			return PersistDupRun.Do(text2);
		case "xhook":
			return XHookRun.Do(text2, text3, XHookRun.ArgFor(step, text3, Core.StepArg(step, 3)));
		case "kopunch":
			return KoPunchTestRun.Do(text2);
		case "setup":
			return SetupStep(text2);
		case "ridersquad":
			return SquadStep(text2, r.Id);
		case "killmode":
			return KillModeNext();
		case "tieall":
			return StartTieAll(r.Id);
		case "combat":
			return StartCombat(text2, r.Id);
		case "leadbase":
			return StartLead(r.Id);
		case "crewcarry":
			return StartCarry(r.Id);
		case "crewcpr":
			return StartCpr(r.Id);
		case "swapguys":
			return StartXchg();
		case "norows":
			return StartGap();
		case "after":
		{
			(int, string)? tuple = Core.After(step);
			if (!tuple.HasValue)
			{
				return "bad step " + step;
			}
			string rest = tuple.Value.Item2;
			string rid = r.Id;
			After(tuple.Value.Item1 * 1000, delegate
			{
				string text4;
				try
				{
					text4 = Step(rest, r);
				}
				catch (Exception ex)
				{
					text4 = "failed: " + ex.Message;
				}
				Status(text4);
				Log.Info("[ROW] " + rid + " later " + rest + ": " + text4);
			});
			return "(result in " + tuple.Value.Item1 + " s)";
		}
		case "status":
			if (text2 == "heat")
			{
				return "Heat: alert " + Nz(Bridges.HeatQuery("alert")) + " | squads " + Nz(Bridges.HeatQuery("hitsquads"));
			}
			return "Favors: " + Nz(Bridges.FavorsQuery("state")) + " " + Nz(Bridges.FavorsQuery("title"));
		default:
			return "unknown step " + step;
		}
	}

	private static string Nz(string s)
	{
		if (!string.IsNullOrWhiteSpace(s))
		{
			return s;
		}
		return "none";
	}

	private string OutfitStep(string what)
	{
		object obj = Bridges.Outfit();
		if (obj == null)
		{
			return "Outfit is not running.";
		}
		switch (what)
		{
		case "caravan":
			Bridges.Call(obj, "TkCaravan");
			return "Outfit: caravan tip sent (see its message).";
		case "parley":
		{
			string text2 = Bridges.OutfitRivalHere();
			if (text2 == null)
			{
				return "Outfit: no rival gang for where you stand - go into a district a gang works (e.g. Valentine).";
			}
			_open = false;
			Bridges.Call(obj, "TkParley", text2);
			return "Outfit: a " + text2 + " man steps up.";
		}
		case "hit":
		case "dirty":
		{
			object obj2 = Bridges.Field(obj, "Here");
			string text = Bridges.OutfitRivalHere();
			if (obj2 == null)
			{
				return "Outfit: you're not in a district.";
			}
			if (text == null)
			{
				return "Outfit: no rival gang for this town.";
			}
			Bridges.Call(obj, "StartHit", obj2, text, what);
			return "Outfit: " + text + " " + what + " on this town started.";
		}
		case "patrol":
			if (!Bridges.SetField(obj, "_nextPatrolMin", 1L))
			{
				return "Outfit: patrol timer not found (version changed?).";
			}
			if (!(Bridges.Field(obj, "_riders") is ICollection { Count: >0 } collection))
			{
				return "Outfit: patrol check runs within 2 s - watch for riders; Outfit.log 'PATROL' line says why if none.";
			}
			return "Outfit: a patrol is already out (" + collection.Count + " riders) - a new one comes after they leave.";
		default:
			return "unknown Outfit step " + what;
		}
	}

	private string HeatStep(string what)
	{
		string text = Bridges.OutfitRivalHere();
		if (text != "laramie" && text != "odriscoll")
		{
			text = "laramie";
		}
		return what switch
		{
			"take_town" => "Heat (" + text + "): " + Bridges.HeatTurn(text, "take_town", "TestBench trigger"), 
			"kill_boss" => "Heat (" + text + "): " + Bridges.HeatTurn(text, "kill_boss", "TestBench boss"), 
			"lookouts" => "Heat: " + Bridges.HeatLookouts(on: true), 
			_ => "unknown Heat step " + what, 
		};
	}

	private string WoundCrew(string arg)
	{
		int num = N.PlayerPed();
		Vector3 vector = N.Coords(num);
		int num2 = 0;
		float num3 = 25f;
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (handle == num || !N.Alive(handle) || !Bridges.IsMember(handle))
				{
					continue;
				}
				string text = Bridges.BodyState(handle);
				if ((!(text != "") || !(text != "awake")) && !N.IsHogtied(handle) && !N.IsRagdoll(handle))
				{
					float num4 = vector.DistanceTo(N.Coords(handle));
					if (num4 < num3)
					{
						num3 = num4;
						num2 = handle;
					}
				}
			}
		}
		catch
		{
		}
		if (num2 == 0)
		{
			return "No man of yours awake within 25 m - call one (F3) and stand next to him.";
		}
		if (!Bridges.WoundsCmd("wound", num2, arg))
		{
			return "Wounds is not running.";
		}
		return (Bridges.NameOf(num2) ?? "Your man") + " got a " + arg.Replace("@", " wound on ") + ".";
	}

	private string Teleport(string where)
	{
		int e = N.PlayerPed();
		float num = -1f;
		bool flag = false;
		Vector3 vector2;
		switch (where)
		{
		case "gunsmith":
			vector2 = new Vector3(-281.2f, 780.7f, 119.5f);
			num = 90f;
			break;
		case "doctor":
			vector2 = new Vector3(-286.83f, 806.38f, 119.39f);
			break;
		case "camp":
		{
			float[] array = Bridges.CampPos();
			if (array == null || array.Length < 3)
			{
				return "Outfit has no camp set (or Outfit is not running).";
			}
			vector2 = new Vector3(array[0], array[1], array[2]);
			if (array.Length > 3)
			{
				num = array[3];
			}
			break;
		}
		case "rescue":
		{
			(string, float, float, float)? tuple = Bridges.HeldSite();
			if (!tuple.HasValue)
			{
				return "None of your men is held at a known site right now.";
			}
			Vector3 vector = N.Coords(e);
			float num2 = vector.X - tuple.Value.Item2;
			float num3 = vector.Y - tuple.Value.Item3;
			float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 < 1f)
			{
				num2 = 1f;
				num3 = 0f;
				num4 = 1f;
			}
			vector2 = new Vector3(tuple.Value.Item2 + num2 / num4 * 180f, tuple.Value.Item3 + num3 / num4 * 180f, tuple.Value.Item4 + 1f);
			flag = true;
			Log.Info("[TP] rescue site of " + tuple.Value.Item1 + " at " + tuple.Value.Item2.ToString("0") + "," + tuple.Value.Item3.ToString("0"));
			break;
		}
		default:
			return "unknown place " + where;
		}
		N.SetCoords(e, vector2);
		if (num >= 0f)
		{
			N.SetHeading(e, num);
		}
		if (flag)
		{
			N.Freeze(e, on: true);
			_tpTo = vector2;
			_tpUntil = Now + 4000;
			_tpProbe = true;
		}
		Log.Info("[TP] " + where + " -> " + vector2.X.ToString("0.0") + "," + vector2.Y.ToString("0.0") + "," + vector2.Z.ToString("0.0"));
		if (!(where == "rescue"))
		{
			return "Moved to " + where + ".";
		}
		return "You're about 180 m from where your man is held - ride in slowly.";
	}

	private void TeleportTick(int now)
	{
		if (_tpProbe && _tpTo.HasValue)
		{
			int e = N.PlayerPed();
			Vector3 value = _tpTo.Value;
			if (N.GroundAt(value.X, value.Y, out var z))
			{
				N.SetCoords(e, new Vector3(value.X, value.Y, z));
				N.Freeze(e, on: false);
				_tpProbe = false;
				_tpTo = null;
			}
			else if (now - _tpUntil >= 0)
			{
				N.Freeze(e, on: false);
				_tpProbe = false;
				_tpTo = null;
				Log.Info("[TP] no ground found - left at the guessed height");
			}
		}
	}

	private void Queue(string role, int count, float dist, string rowId, float sideDeg = 0f, bool exact = false)
	{
		if (_jobs.Count > 4)
		{
			Status("Busy - wait for the last spawn.");
			return;
		}
		List<string> list = new List<string>();
		switch (role)
		{
		case "robber":
			list.AddRange(new string[3] { "G_M_M_UNIDUSTER_01", "G_M_M_UNIDUSTER_02", "G_M_M_UNIDUSTER_03" });
			break;
		case "gunman":
		case "squad":
		case "planted":
		case "gunright":
		case "gritfoe":
		{
			string text = GangModel(Bridges.OutfitRivalHere());
			if (text != null)
			{
				list.Add(text);
			}
			list.AddRange(new string[3] { "G_M_M_UNIDUSTER_01", "G_M_M_UNIDUSTER_02", "G_M_M_UNIDUSTER_03" });
			break;
		}
		default:
			list.AddRange(TownModels);
			break;
		}
		_jobs.Enqueue(new Job
		{
			Role = role,
			RowId = rowId,
			Count = Math.Max(1, Math.Min(6, count)),
			Dist = dist,
			SideDeg = sideDeg,
			Exact = exact,
			Models = list.Distinct().ToList()
		});
		Log.Info("[SPAWN] queued " + role + " x" + count + " at " + dist + " m side " + sideDeg.ToString("0") + (exact ? " exact" : "") + " (" + string.Join(",", list) + ")");
	}

	private static string GangModel(string gang)
	{
		if (gang == null)
		{
			return null;
		}
		try
		{
			if (Bridges.Field(Bridges.Field(Bridges.Outfit(), "Cfg"), "FactionModels") is IDictionary dictionary && dictionary.Contains(gang))
			{
				string text = dictionary[gang] as string;
				return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
			}
		}
		catch
		{
		}
		return null;
	}

	private void SpawnTick(int now)
	{
		if (_job == null)
		{
			if (_jobs.Count != 0)
			{
				_job = _jobs.Dequeue();
				if (!AskModel(_job, now))
				{
					_job = null;
					Status("Spawn failed: no usable model (TestBench.log).");
				}
			}
			return;
		}
		Job job = _job;
		int num = N.PlayerPed();
		if (!N.Alive(num))
		{
			N.ReleaseModel(job.Model);
			_job = null;
		}
		else if (!N.ModelLoaded(job.Model))
		{
			job.Settled = 0;
			N.RequestModel(job.Model);
			if (now - job.Deadline >= 0)
			{
				Log.Error("[SPAWN] model " + job.Models[job.ModelIdx] + " did not load in 5 s");
				N.ReleaseModel(job.Model);
				job.ModelIdx++;
				if (!AskModel(job, now))
				{
					_job = null;
					Status("Spawn failed: model did not load (TestBench.log).");
				}
			}
		}
		else
		{
			if (++job.Settled < 2 || (SpawnCore.Enabled && job.NextAt != 0 && now - job.NextAt < 0))
			{
				return;
			}
			Vector3 vector = N.Coords(num);
			float num2 = N.Heading(num);
			float num3 = ((job.Count == 1) ? job.SideDeg : (((float)job.Made - (float)(job.Count - 1) / 2f) * 12f + job.SideDeg));
			float side = 0f;
			float fwd = 0f;
			float lift = 0f;
			if (SpawnCore.Enabled)
			{
				SpawnCore.Jitter(job.Tries, out side, out fwd, out lift);
			}
			float sideDeg = 0f;
			float fwdM = 0f;
			if (SpreadCore.Enabled && !job.Exact)
			{
				List<float[]> list = new List<float[]>();
				foreach (Man man in _men)
				{
					try
					{
						if (N.Alive(man.Ped))
						{
							Vector3 vector2 = N.Coords(man.Ped);
							list.Add(new float[2] { vector2.X, vector2.Y });
						}
					}
					catch
					{
					}
				}
				int num4 = SpreadCore.Pick(vector.X, vector.Y, num2, job.Dist, num3, list);
				if (num4 > 0)
				{
					SpreadCore.Slot(num4, out sideDeg, out fwdM);
				}
			}
			Core.Ahead(vector.X, vector.Y, num2, job.Dist + fwd + fwdM, num3 + side + sideDeg, out var ox, out var oy);
			float z = N.GroundZ(ox, oy, vector.Z) + lift;
			int num5 = N.CreatePed(job.Model, ox, oy, z, (num2 + 180f) % 360f);
			job.Tries++;
			if (SpawnCore.Enabled && !N.Alive(num5))
			{
				if (RetryFail(job, num5, ox, oy, z, now))
				{
					return;
				}
				num5 = 0;
			}
			if (!N.Alive(num5))
			{
				if (SpawnCore.Enabled || job.Tries >= 3 + job.Count)
				{
					Log.Error("[SPAWN] CREATE_PED gave no living man (" + job.Models[job.ModelIdx] + ")" + (SpawnCore.Enabled ? (" after " + job.Tries + " tries on the last model" + (_lastFailCrowded ? " - town too crowded" : "")) : ""));
					N.ReleaseModel(job.Model);
					_job = null;
					if (GiveUpCore.Enabled && job.RowId == "giveup")
					{
						Status(GiveUpCore.SpawnedNothing());
						Log.Info(GiveUpCore.NothingLog(0));
					}
					else
					{
						Status((SpawnCore.Enabled && _lastFailCrowded) ? "Spawn failed: town too crowded - ride out of town a bit and try again." : "Spawn failed (TestBench.log).");
					}
				}
				return;
			}
			SetUp(num5, job.Role, num, job.Made);
			int lastBlip = _lastBlip;
			_lastBlip = 0;
			_men.Add(new Man
			{
				Ped = num5,
				Role = job.Role,
				ReleaseAt = now + _cfg.AutoReleaseMin * 60000,
				Blip = lastBlip
			});
			if (GiveUpCore.Enabled && job.RowId == "giveup" && job.Role == "gunman")
			{
				StartGiveUpWatch(num5, job.Count);
			}
			else if (SimCore.SceneCleanup && job.Role == "gunman")
			{
				int gp = num5;
				After(SimCore.GunmanConfirmMs, delegate
				{
					ConfirmGunman(gp);
				});
			}
			Log.Info("[SPAWN] " + job.Role + " ped=" + num5 + " model=" + job.Models[job.ModelIdx] + " at " + ox.ToString("0.0") + "," + oy.ToString("0.0") + "," + z.ToString("0.0") + " for row " + job.RowId);
			NoteSimPed(job.Role, num5);
			NoteHoldPed(job.Role, num5);
			NoteCrewDropPed(job.Role, num5, job.RowId);
			NoteTieAllPed(job.Role, num5);
			NoteHealPed(job.Role, num5);
			NoteRangePed(job.Role, num5);
			NoteLeadPed(job.Role, num5);
			NoteCarryPed(job.Role, num5);
			NoteCprPed(job.Role, num5);
			NoteKillPed(job.Role, num5, job.RowId);
			NoteSquadPed(job.Role, num5, job.RowId);
			NoteCombatPed(job.Role, num5, job.RowId);
			if (++job.Made >= job.Count)
			{
				N.ReleaseModel(job.Model);
				_job = null;
				if (GiveUpCore.Enabled && job.RowId == "giveup")
				{
					Status(GiveUpCore.SpawnPending(job.Count));
				}
				else
				{
					Status(RoleDone(job.Role, job.Count));
				}
			}
		}
	}

	private bool RetryFail(Job j, int ped, float x, float y, float z, int now)
	{
		int pool = 0;
		int near = 0;
		Crowd(out pool, out near);
		bool flag = SpawnCore.Crowded(pool, near);
		Log.Info("[SPAWN] try " + j.Tries + "/" + SpawnCore.Tries + " " + j.Models[j.ModelIdx] + ": " + ((ped == 0) ? "CREATE_PED returned 0 (no free ped slot / spot refused)" : ("handle " + ped + " but not a living man")) + " at " + x.ToString("0.0") + "," + y.ToString("0.0") + "," + z.ToString("0.0") + " | pool " + pool + ", within " + (int)SpawnCore.CrowdNearM + " m " + near + (flag ? " = CROWDED" : ""));
		SpawnCore.Next next = SpawnCore.AfterFail(j.Tries, flag, j.Cleared, j.ModelIdx + 1 < j.Models.Count);
		if (next == SpawnCore.Next.Clear)
		{
			j.Cleared = true;
			Log.Info("[SPAWN] town too crowded - cleared " + MakeRoom() + " far, unseen ambient townsfolk to make room");
			next = SpawnCore.Next.Wait;
		}
		switch (next)
		{
		case SpawnCore.Next.Wait:
			j.NextAt = now + SpawnCore.GapMs;
			Status(SpawnCore.RetryStatus(flag, j.Tries, SpawnCore.Tries));
			return true;
		case SpawnCore.Next.NextModel:
			Log.Info("[SPAWN] " + j.Models[j.ModelIdx] + " failed " + j.Tries + " times - trying the next model");
			N.ReleaseModel(j.Model);
			j.ModelIdx++;
			j.Tries = 0;
			j.NextAt = now + SpawnCore.GapMs;
			if (AskModel(j, now))
			{
				Status(SpawnCore.RetryStatus(flag, 0, SpawnCore.Tries).Replace("(0/", "(new model, 0/"));
				return true;
			}
			_job = null;
			Status("Spawn failed: no other model (TestBench.log).");
			return true;
		default:
			_lastFailCrowded = flag;
			return false;
		}
	}

	private void Crowd(out int pool, out int near)
	{
		pool = 0;
		near = 0;
		try
		{
			Vector3 position = N.Coords(N.PlayerPed());
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped obj in allPeds)
			{
				pool++;
				if (N.Coords(obj.Handle).DistanceTo(position) <= SpawnCore.CrowdNearM)
				{
					near++;
				}
			}
		}
		catch
		{
		}
	}

	private int MakeRoom()
	{
		List<KeyValuePair<float, int>> list = new List<KeyValuePair<float, int>>();
		try
		{
			int num = N.PlayerPed();
			Vector3 position = N.Coords(num);
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (handle != num)
				{
					bool flag = N.Alive(handle);
					float num2 = (flag ? N.Coords(handle).DistanceTo(position) : 0f);
					if (flag && !(num2 < SpawnCore.ClearMinDistM) && SpawnCore.MayClear(flag, N.IsHuman(handle), N.IsPlayer(handle), N.IsMission(handle), Bridges.IsMember(handle), hostage: false, N.InCombat(handle), N.OnMount(handle), N.InVehicle(handle), N.IsRagdoll(handle), N.OnScreen(handle), num2))
					{
						list.Add(new KeyValuePair<float, int>(num2, handle));
					}
				}
			}
		}
		catch
		{
		}
		int num3 = 0;
		foreach (KeyValuePair<float, int> item in list.OrderByDescending((KeyValuePair<float, int> k) => k.Key))
		{
			if (num3 >= SpawnCore.ClearCount)
			{
				break;
			}
			if (N.DeleteAmbient(item.Value))
			{
				num3++;
			}
		}
		return num3;
	}

	private bool AskModel(Job j, int now)
	{
		while (j.ModelIdx < j.Models.Count)
		{
			uint num = N.Hash(j.Models[j.ModelIdx]);
			if (N.ModelUsable(num))
			{
				j.Model = num;
				j.Deadline = now + 5000;
				j.Settled = 0;
				N.RequestModel(num);
				return true;
			}
			Log.Error("[SPAWN] model " + j.Models[j.ModelIdx] + " not usable");
			j.ModelIdx++;
		}
		return false;
	}

	private static string RoleDone(string role, int n)
	{
		return role switch
		{
			"stranger" => "A man stands in front of you.", 
			"armed" => "An armed man stands in front of you (not hostile until you start it).", 
			"brawler" => "A man comes at you with his fists.", 
			"captive" => "A man in front of you is being made your hostage...", 
			"robber" => "A robber comes at you - press K to surrender.", 
			"gunman" => "A gunman comes for you.", 
			"squad" => n + " armed men attack.", 
			"crew" => "Your test rider is here.", 
			"planted" => "An enemy stands in front of you.", 
			"gritfoe" => n + " armed enemies are here.", 
			"gunright" => "A second enemy is to the right.", 
			"healer" => "Your test healer is here.", 
			"hurtcrew" => "Your wounded rider is here.", 
			"patient" => "A man stands in front of you (to capture, then heal).", 
			"carrier" => "Your first carrier is here.", 
			"carrier2" => "Your second carrier is here.", 
			_ => "Spawned.", 
		};
	}

	private void SetUp(int ped, string role, int pl, int idx)
	{
		int num;
		switch (role)
		{
		default:
			num = ((role == "gritfoe") ? 1 : 0);
			break;
		case "gunman":
		case "squad":
		case "robber":
		case "brawler":
		case "planted":
		case "gunright":
			num = 1;
			break;
		}
		if (SpawnCore.Armed)
		{
			if (SpawnCore.IsRiderRole(role) || role == "armed")
			{
				N.GiveWeapon(ped, "WEAPON_REPEATER_CARBINE", 80, equip: false);
				N.GiveWeapon(ped, "WEAPON_REVOLVER_CATTLEMAN", 60, equip: true);
			}
			switch (role)
			{
			case "gunman":
			case "robber":
			case "planted":
			case "gunright":
			case "gritfoe":
				if (SetupCore.EnemiesArmed(rowDefault: true))
				{
					N.GiveWeapon(ped, "WEAPON_REVOLVER_CATTLEMAN", 60, equip: true);
				}
				break;
			}
			if (role == "squad" && SetupCore.EnemiesArmed(rowDefault: true))
			{
				N.GiveWeapon(ped, (idx % 2 == 0) ? "WEAPON_REVOLVER_CATTLEMAN" : "WEAPON_REPEATER_CARBINE", 80, equip: true);
			}
		}
		if (role == "captive")
		{
			Bridges.HostageCmd("capture", ped, "");
			After(1500, delegate
			{
				if (N.Alive(ped))
				{
					Bridges.HostageCmd("capture", ped, "");
				}
				Status(Bridges.HostageUp ? "He's your tied hostage now (Hostage)." : "Hostage is not running.");
			});
		}
		switch (role)
		{
		case "crew":
		case "healer":
		case "hurtcrew":
		case "carrier":
		case "carrier2":
			N.SetMission(ped);
			break;
		}
		if (role == "planted")
		{
			PlantEnemy(ped);
		}
		if (SimCore.SceneCleanup && role == "gunman")
		{
			N.SetMission(ped);
			_lastBlip = N.AddBlip(ped, "BLIP_STYLE_ENEMY", "Gunman");
			Log.Info("[SPAWN] gunman ped=" + ped + " SetMission blip=" + _lastBlip);
		}
		if (num == 0)
		{
			return;
		}
		if (_foes == 0)
		{
			_foes = N.NewRelGroup("TESTBENCH_FOES");
		}
		uint num2 = N.RelGroup(pl);
		N.SetRel(5, _foes, num2);
		N.SetRel(5, num2, _foes);
		foreach (uint item in CrewGroups())
		{
			N.SetRel(5, _foes, item);
			N.SetRel(5, item, _foes);
		}
		uint g = _foes;
		if (role == "robber")
		{
			uint num3 = N.Hash("REL_GANG_ODRISCOLL");
			if (num3 != 0)
			{
				g = num3;
				N.SetRel(5, num3, num2);
			}
		}
		N.SetRelGroup(ped, g);
		N.CombatAttr(ped, 5, on: true);
		N.CombatAttr(ped, 46, on: true);
		if (role == "gritfoe")
		{
			N.SetMission(ped);
		}
		else if (role == "planted")
		{
			N.CombatMove(ped, 0);
			N.Accuracy(ped, 20);
		}
		else
		{
			N.CombatPed(ped, pl);
		}
	}

	private static void PlantEnemy(int ped)
	{
		if (N.Alive(ped))
		{
			N.SetMission(ped);
			N.CanRagdoll(ped, on: false);
			N.CombatMove(ped, 0);
			N.FleeAttr(ped, 0, on: false);
			N.Accuracy(ped, 20);
		}
	}

	private List<uint> CrewGroups()
	{
		if (Now - _crewGroupsAt < 10000 && _crewGroupsAt != 0)
		{
			return _crewGroups;
		}
		_crewGroupsAt = Now;
		HashSet<uint> hashSet = new HashSet<uint>();
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (Bridges.IsMember(handle) && N.Alive(handle))
				{
					uint num = N.RelGroup(handle);
					if (num != 0)
					{
						hashSet.Add(num);
					}
				}
			}
		}
		catch
		{
		}
		_crewGroups = hashSet.ToList();
		return _crewGroups;
	}

	private void EndSim()
	{
		if (_sim != null && _sim.HogtieRestore)
		{
			if (!Bridges.TrySetHogtieOnly(_sim.HogtieWas, out var _, out var err))
			{
				Log.Info("[SIM] could not put HogtieOnly back: " + err);
			}
			else
			{
				Log.Info("[SIM] HogtieOnly restored to " + _sim.HogtieWas);
			}
		}
		if (_sim != null && _sim.Row9Restore)
		{
			if (!Bridges.TrySetCrewPriority(_sim.Row9Was, out var _, out var _, out var err2))
			{
				Log.Info("[SIM] could not put F3 row 9 back: " + err2);
			}
			else
			{
				Log.Info("[SIM] F3 row 9 restored to " + SimCore.PrioName(_sim.Row9Was));
			}
		}
		if (SimCore.SceneCleanup)
		{
			ClearLeftovers("EndSim");
		}
		_sim = null;
	}

	private string StartSim(string kind, string rowId)
	{
		if (!SimCore.Enabled)
		{
			return "Surrender scenes are off (TestBench.ini SurrenderSims=false).";
		}
		bool flag = false;
		int num = -1;
		if (RoeRowsCore.IsRowKind(kind))
		{
			if (!RoeRowsCore.Enabled)
			{
				return RoeRowsCore.OffText();
			}
			if (!RoeCore.Enabled)
			{
				return RoeCore.OffText();
			}
			num = RoeRowsCore.ModeOf(kind);
			flag = true;
			kind = "tie";
		}
		else if (kind == "roe" && RoeRowsCore.Enabled)
		{
			return RoeRowsCore.OldRowMoved();
		}
		if (kind == "roe")
		{
			if (!RoeCore.Enabled)
			{
				return RoeCore.OffText();
			}
			flag = true;
			kind = "tie";
		}
		if (!SimCore.Known(kind))
		{
			return "unknown scene " + kind;
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("StartSim", legacy: true);
		if (kind == "anymeans")
		{
			string text = SimCore.AnyMeansBlocked(SimCore.LiveAnyMeans());
			if (text != null)
			{
				Log.Info("[SIM] anymeans blocked: " + text);
				return text;
			}
		}
		if (_jobs.Count + SimCore.Jobs(kind) > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		_sim = new Scene
		{
			Kind = kind,
			RowId = rowId,
			Phase = 0,
			RoeRow = (num >= 0)
		};
		string text2 = "";
		if (kind == "hogonly")
		{
			HogtieCore.Ini ini = HogtieCore.LiveIni();
			if (Bridges.TrySetHogtieOnly(on: true, out var previous, out var err))
			{
				_sim.HogtieRestore = true;
				_sim.HogtieWas = previous;
				text2 = " " + HogtieCore.ModeLine(liveOn: true, toggled: true, ini);
				Log.Info("[SIM] HogtieOnly live on for this test (was " + previous + ", ini " + ini.ToString() + ")");
			}
			else
			{
				if (!Bridges.LiveHogtieOnly().GetValueOrDefault())
				{
					_sim = null;
					Log.Info("[SIM] hogonly blocked: " + err);
					return HogtieCore.ModeLine(liveOn: false, toggled: false, ini) + ((err != null) ? (" " + err) : "");
				}
				text2 = " " + HogtieCore.ModeLine(liveOn: true, toggled: false, ini);
			}
		}
		string text3 = "";
		bool row9Set = false;
		int row9Was = 0;
		if ((SimCore.SceneSetsRow9 || flag) && SimCore.SetsRow9(kind))
		{
			int num2 = ((num >= 0) ? RoeRowsCore.PrioOf(num) : (flag ? RoeCore.Peek() : 0));
			if (Bridges.TrySetCrewPriority(num2, out var previous2, out var prevKillAll, out var err2))
			{
				_sim.Row9Restore = true;
				_sim.Row9Was = previous2;
				_sim.Row9KillWas = prevKillAll;
				text3 = " " + SimCore.Row9Toast(previous2, set: true);
				Log.Info("[SIM] F3 row 9 set to " + SimCore.PrioName(num2) + " for this test (was " + SimCore.PrioName(previous2) + ")");
				if (num >= 0)
				{
					_sim.Row9Restore = false;
					row9Set = true;
					row9Was = previous2;
					text3 = " ROE " + RoeRowsCore.ModeName(num) + ": F3 row 9 set for this scene only; the verdict (PASS / FAIL / UNKNOWN) comes in the status line and [ROE] log.";
				}
				else if (flag)
				{
					int run = RoeCore.RunNo();
					RoeCore.Take();
					text3 = " " + RoeCore.Toast(num2, set: true);
					Log.Info(RoeCore.StartLine(run, num2, previous2, set: true, SimCore.PrioName(previous2)));
					try
					{
						Log.Info("[ROE-TEST] Outfit says: " + Bridges.Hook("OutfitMod", "roe", "status"));
					}
					catch
					{
					}
				}
			}
			else
			{
				text3 = " " + SimCore.Row9Toast(0, set: false) + ((err2 != null) ? (" " + err2) : "");
				if (num >= 0)
				{
					text3 = " ROE " + RoeRowsCore.ModeName(num) + ": could not set F3 row 9 (" + (err2 ?? "Outfit not ready") + ") - the verdict will be UNKNOWN.";
				}
				else if (flag)
				{
					text3 = " " + RoeCore.Toast(num2, set: false);
					Log.Info(RoeCore.StartLine(RoeCore.RunNo(), num2, 0, set: false, "?"));
				}
				Log.Info("[SIM] could not set F3 row 9: " + err2);
			}
		}
		if (num >= 0)
		{
			RoeWatchStart(num, row9Was, row9Set, Now);
			if (_rw != null)
			{
				Log.Info("[ROE] follow-up-shot stop is NOT used in the ROE rows: the crew is left to the rule");
			}
		}
		float num3;
		switch (kind)
		{
		default:
			num3 = SetupCore.Dist(0f);
			break;
		case "tie25":
		case "tie50":
		case "threat50":
			num3 = 0f;
			break;
		}
		float num4 = num3;
		SimCore.Place(kind, "crew", out var dist, out var sideDeg);
		Queue("crew", 1, (num4 > 0f) ? num4 : dist, rowId, sideDeg, exact: true);
		SimCore.Place(kind, "planted", out dist, out sideDeg);
		Queue("planted", 1, (num4 > 0f) ? (num4 + SimCore.GapM(kind)) : dist, rowId, sideDeg, exact: true);
		Log.Info(SetupCore.SceneLog(kind));
		if (SimCore.NeedsThreat(kind))
		{
			SimCore.Place(kind, "gunright", out dist, out sideDeg);
			Queue("gunright", 1, dist, rowId, sideDeg, exact: true);
		}
		Log.Info("[SIM] start " + kind + " row=" + rowId + " gap=" + SimCore.GapM(kind).ToString("0") + "m Outfit=" + Bridges.OutfitUp + " Hostage=" + Bridges.HostageUp + " Wounds=" + Bridges.WoundsUp + " SceneSetsRow9=" + SimCore.SceneSetsRow9 + " SpawnArmed=" + SpawnCore.Armed);
		string text4 = ((!Bridges.OutfitUp || !Bridges.HostageUp) ? " Need Outfit 0.7.283+ and Hostage 0.6.82 for the real tie path." : "");
		if (kind == "grit")
		{
			GritCore.Snap s = Bridges.LiveGrit(0);
			text4 = text4 + " " + GritCore.Format(s);
		}
		return "Spawning the " + SimCore.StartNote(kind) + " scene..." + text4 + text2 + text3;
	}

	private void NoteSimPed(string role, int ped)
	{
		if (_sim != null && N.Alive(ped))
		{
			switch (role)
			{
			case "crew":
				_sim.Crew = ped;
				break;
			case "planted":
				_sim.Enemy = ped;
				break;
			case "gunright":
				_sim.Threat = ped;
				break;
			}
		}
	}

	private void SimTick(int now)
	{
		Scene sim = _sim;
		if (sim == null)
		{
			return;
		}
		if (sim.Phase == 0)
		{
			if (sim.Crew != 0 && sim.Enemy != 0 && (!SimCore.NeedsThreat(sim.Kind) || sim.Threat != 0))
			{
				if (!N.Alive(sim.Crew) || !N.Alive(sim.Enemy))
				{
					Log.Info("[SIM] spawn did not leave a living crew or enemy - aborted");
					EndSim();
					return;
				}
				sim.Phase = 1;
				sim.StartedAt = now;
				sim.NextWound = now + SimCore.WoundDelayMs();
				BeginSim(sim, now);
			}
			return;
		}
		if (!N.Exists(sim.Enemy) || N.IsDead(sim.Enemy))
		{
			if (SimCore.SceneCleanup && SimCore.WantsRealTie(sim.Kind) && sim.GaveUp && !sim.HogLogged)
			{
				sim.HogLogged = true;
				Log.Info("[HOGTIE] FAIL ped=" + sim.Enemy + " crew=" + sim.Crew + " (killed after surrender)");
			}
			SimSay(sim, "The enemy is dead - this run is over (a body is never touched).");
			EndSim();
			return;
		}
		CrewSideWatch(sim, now);
		string text = Bridges.BodyState(sim.Enemy);
		bool flag = text != "" && text != "awake";
		bool flag2 = N.IsRagdoll(sim.Enemy);
		bool flag3 = N.IsHogtied(sim.Enemy);
		bool flag4 = Bridges.BoundByHostage(sim.Enemy);
		bool flag5 = Bridges.HeldByHostage(sim.Enemy);
		if (SimCore.SceneCleanup && (flag5 || sim.GaveUp) && !sim.StoppedShots && !sim.RoeRow)
		{
			StopFollowUpShots(sim);
			sim.StoppedShots = true;
		}
		if (sim.HoldFire && !sim.HoldReleased && (flag5 || sim.GaveUp))
		{
			HoldRelease(sim);
		}
		if (flag5 && !sim.SgChecked)
		{
			sim.SgChecked = true;
			SurrenderGrpReport(sim);
		}
		if (!sim.GaveUp)
		{
			GritCore.Snap snap = Bridges.LiveGrit(sim.Enemy);
			if (flag5 || flag3 || (snap.HasEval && snap.Gives))
			{
				sim.GaveUp = true;
			}
		}
		if (flag3 || (SimCore.SceneCleanup && flag4 && SimCore.WantsRealTie(sim.Kind)))
		{
			if (!sim.HogLogged)
			{
				sim.HogLogged = true;
				Log.Info(SimCore.RealTiePassLog(sim.Enemy, sim.Crew, flag4, flag3));
			}
			if (flag3 && (sim.HogWatch || (sim.GaveUp && (flag || flag2))))
			{
				SimSay(sim, SimCore.HogPassText());
			}
			else if (sim.Kind == "hogonly")
			{
				SimSay(sim, HogtieCore.PassText());
			}
			else if (sim.Kind == "grit")
			{
				GritCore.Snap snap2 = Bridges.LiveGrit(sim.Enemy);
				SimSay(sim, (snap2.HasEval ? (GritCore.Format(snap2) + " ") : "") + SimCore.TiedText(sim.Kind));
			}
			else
			{
				SimSay(sim, SimCore.TiedText(sim.Kind));
			}
			if (flag4 && !flag3)
			{
				CrewSideReport(sim);
			}
			EndSim();
			return;
		}
		if (flag || flag2)
		{
			if (sim.GaveUp || flag5)
			{
				if (!sim.HogWatch)
				{
					sim.HogWatch = true;
					sim.HogWatchAt = now;
					Log.Info("[HOGTIE] watching ped=" + sim.Enemy + " (gave up, then went down) - waiting for a crew hogtie");
					SimSay(sim, "He gave up and went down. Watching for a crew man to hogtie him. A downed body is never written to by this row.");
				}
				else if (now - sim.HogWatchAt > 20000)
				{
					Log.Info("[HOGTIE] FAIL ped=" + sim.Enemy + " crew=" + sim.Crew + " (no hogtie in " + 20 + " s)");
					SimSay(sim, SimCore.HogFailText());
					EndSim();
				}
			}
			else
			{
				SimSay(sim, "He went down before he could give up - a downed body is never written to. Try again.");
				EndSim();
			}
			return;
		}
		if (!N.Alive(sim.Crew) || (!string.IsNullOrEmpty(Bridges.BodyState(sim.Crew)) && Bridges.BodyState(sim.Crew) != "awake") || N.IsRagdoll(sim.Crew))
		{
			SimSay(sim, RiderNames.Who(sim.Crew, RiderNames.Enabled) + " is down - the scene stops. A downed body is never written to.");
			EndSim();
			return;
		}
		if (sim.Phase == 1 && !sim.Attached)
		{
			string text2 = Bridges.RideTemp(sim.Crew, "Test rider");
			Log.Info("[SIM] RideTemp ped=" + sim.Crew + " -> " + text2);
			switch (text2)
			{
			case "ok":
			case "already":
			case "ok-pending":
				sim.Attached = true;
				_crewGroupsAt = 0;
				RelinkFoes(N.PlayerPed());
				if (HogHold.HoldsFire(HogHold.Enabled, sim.Kind))
				{
					HoldAimStart(sim);
				}
				else
				{
					N.CombatPed(sim.Crew, sim.Enemy);
				}
				break;
			default:
				if (now - sim.StartedAt > 4000)
				{
					SimSay(sim, "Outfit did not take the test rider (" + text2 + "). The scene needs Outfit 0.7.283+.");
					EndSim();
				}
				break;
			}
			return;
		}
		if (sim.Kind == "hogonly" && flag5 && !flag3)
		{
			SimSay(sim, HogtieCore.HandsTiedText());
		}
		else if (sim.Kind != "hogonly" && flag5)
		{
			if (SimCore.PassOnHold(SimCore.SceneCleanup, sim.Kind, flag4, flag3, flag5))
			{
				if (sim.Kind == "grit")
				{
					GritCore.Snap snap3 = Bridges.LiveGrit(sim.Enemy);
					SimSay(sim, (snap3.HasEval ? (GritCore.Format(snap3) + " ") : "") + SimCore.TiedText(sim.Kind));
				}
				else
				{
					SimSay(sim, SimCore.TiedText(sim.Kind));
				}
				EndSim();
				return;
			}
			if (sim.Last != "waiting-tie")
			{
				SimSay(sim, SimCore.WaitingHandsUp());
				sim.Last = "waiting-tie";
				Log.Info("[SIM] ped=" + sim.Enemy + " hands up - waiting for Bound or hogtie (not passing on Held)");
			}
		}
		if ((sim.Kind == "threat" || sim.Kind == "threat50") && sim.Threat != 0 && N.Exists(sim.Threat) && N.IsDead(sim.Threat))
		{
			SimSay(sim, "The second enemy is down. If your man now walks over to tie the surrenderer, that is expected once the threat is gone.");
		}
		if (sim.Wounds < SetupCore.MaxWounds(SimCore.MaxWounds()) && now - sim.NextWound >= 0 && !flag5 && SimCore.MayWound(exists: true, dead: false, text, flag3, N.IsAttached(sim.Enemy), flag5, flag2))
		{
			string text3 = SetupCore.WoundSpec(sim.Wounds, SimCore.WoundSpec(sim.Wounds));
			bool flag6 = Bridges.WoundsCmd("wound", sim.Enemy, text3);
			sim.Wounds++;
			sim.NextWound = now + 7000;
			Log.Info("[SIM] standing wound " + text3 + " on ped=" + sim.Enemy + " -> " + (flag6 ? "ok" : "Wounds not running / refused") + " (" + SimCore.WoundWhy() + ")");
		}
		if (sim.Kind == "grit")
		{
			GritCore.Snap s = Bridges.LiveGrit(sim.Enemy);
			string text4 = GritCore.StatusKey(s);
			if (text4 != sim.GritKey)
			{
				sim.GritKey = text4;
				SimSay(sim, GritCore.Format(s));
			}
		}
		if (now - sim.StartedAt <= SimCore.WatchMsFor(sim.Kind) || !(sim.Last != "timeout"))
		{
			return;
		}
		string text5 = SimCore.TimeoutText(sim.Kind);
		if (sim.Kind == "grit")
		{
			GritCore.Snap snap4 = Bridges.LiveGrit(sim.Enemy);
			if (snap4.HasEval)
			{
				text5 = GritCore.Format(snap4) + " " + text5;
			}
		}
		if (SimCore.SceneCleanup && SimCore.WantsRealTie(sim.Kind) && !SimCore.ReallyTied(flag4, flag3))
		{
			if (!sim.HogLogged)
			{
				sim.HogLogged = true;
				Log.Info(SimCore.RealTieFailLog(sim.Enemy, sim.Crew, SimCore.WatchMsFor(sim.Kind) / 1000));
			}
			SimSay(sim, text5);
			sim.Last = "timeout";
			EndSim();
		}
		else
		{
			SimSay(sim, text5);
			sim.Last = "timeout";
		}
	}

	private void CrewSideWatch(Scene s, int now)
	{
		if (!CrewSideCore.Enabled)
		{
			return;
		}
		try
		{
			int num = N.PlayerPed();
			if (num != 0)
			{
				Vector3 plPrev = N.Coords(num);
				if (s.PlPrevAt != 0 && CrewSideCore.Jumped(plPrev.X - s.PlPrev.X, plPrev.Y - s.PlPrev.Y, plPrev.Z - s.PlPrev.Z, now - s.PlPrevAt, N.OnMount(num)))
				{
					s.PlJump = true;
					Log.Info("[CREWSIDE] you moved " + Math.Sqrt((plPrev.X - s.PlPrev.X) * (plPrev.X - s.PlPrev.X) + (plPrev.Y - s.PlPrev.Y) * (plPrev.Y - s.PlPrev.Y)).ToString("0.0") + " m in " + (now - s.PlPrevAt) + " ms");
				}
				s.PlPrev = plPrev;
				s.PlPrevAt = now;
			}
		}
		catch
		{
		}
	}

	private void HoldAimStart(Scene s)
	{
		if (s != null && N.Alive(s.Crew) && N.Alive(s.Enemy))
		{
			try
			{
				N.BlockEvents(s.Crew, on: true);
			}
			catch
			{
			}
			try
			{
				TASK.TASK_AIM_GUN_AT_ENTITY(s.Crew, s.Enemy, 120000, p3: false, 0);
			}
			catch
			{
			}
			s.HoldFire = true;
			string who = RiderNames.Who(s.Crew, RiderNames.Enabled);
			Log.Info("[HOGHOLD] " + HogHold.Note(who) + " ped=" + s.Crew);
			Status(HogHold.Note(who));
		}
	}

	private void HoldRelease(Scene s)
	{
		if (s == null)
		{
			return;
		}
		s.HoldReleased = true;
		try
		{
			if (N.Alive(s.Crew))
			{
				N.ClearTasksNow(s.Crew);
				N.BlockEvents(s.Crew, on: false);
			}
		}
		catch
		{
		}
		Log.Info("[HOGHOLD] " + HogHold.Released(RiderNames.Who(s.Crew, RiderNames.Enabled)));
	}

	private void SurrenderGrpReport(Scene s)
	{
		if (!SurrenderGrp.Enabled || s == null)
		{
			return;
		}
		string hostageLog = null;
		try
		{
			if (!string.IsNullOrEmpty(Log.FilePath))
			{
				string directoryName = Path.GetDirectoryName(Log.FilePath);
				string text = (string.IsNullOrEmpty(directoryName) ? null : Path.Combine(directoryName, "Hostage.log"));
				if (text != null && File.Exists(text))
				{
					hostageLog = File.ReadAllText(text);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Info("[SURRENDERGRP] could not read Hostage.log: " + ex.Message);
		}
		bool stillInEnemyGroup = false;
		try
		{
			stillInEnemyGroup = _foes != 0 && N.Exists(s.Enemy) && N.RelGroup(s.Enemy) == _foes;
		}
		catch
		{
		}
		string text2 = SurrenderGrp.Verdict(enabled: true, stillInEnemyGroup, SurrenderGrp.LogHasMove(hostageLog, s.Enemy));
		if (text2 != null)
		{
			Log.Info(text2);
			SimSay(s, text2);
		}
	}

	private void CrewSideReport(Scene s)
	{
		if (!CrewSideCore.Enabled)
		{
			return;
		}
		string text = null;
		try
		{
			if (!string.IsNullOrEmpty(Log.FilePath))
			{
				string directoryName = Path.GetDirectoryName(Log.FilePath);
				string text2 = (string.IsNullOrEmpty(directoryName) ? null : Path.Combine(directoryName, "Hostage.log"));
				if (text2 != null && File.Exists(text2))
				{
					text = File.ReadAllText(text2);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Info("[CREWSIDE] could not read Hostage.log: " + ex.Message);
		}
		string text3 = CrewSideCore.Verdict(enabled: true, s.PlJump, CrewSideCore.ParseHostageLog(text));
		if (text3 != null)
		{
			Log.Info(text3);
			SimSay(s, text3);
		}
	}

	private void BeginSim(Scene s, int now)
	{
		int num = N.PlayerPed();
		PlantEnemy(s.Enemy);
		if (s.Threat != 0 && N.Alive(s.Threat))
		{
			N.CombatPed(s.Threat, (s.Crew != 0) ? s.Crew : num);
		}
		string text = Bridges.RideTemp(s.Crew, "Test rider");
		Log.Info("[SIM] begin " + s.Kind + " crew=" + s.Crew + " enemy=" + s.Enemy + " threat=" + s.Threat + " RideTemp=" + text);
		switch (text)
		{
		case "ok":
		case "already":
		case "ok-pending":
			s.Attached = true;
			_crewGroupsAt = 0;
			RelinkFoes(num);
			break;
		}
		bool flag = (!SetupCore.OnCombat() || !GritLogCore.Enabled) && (HogHold.HoldsFire(HogHold.Enabled, s.Kind) || SetupCore.AimOnly());
		if (N.Alive(s.Crew) && N.Alive(s.Enemy))
		{
			if (flag)
			{
				HoldAimStart(s);
			}
			else
			{
				N.CombatPed(s.Crew, s.Enemy);
			}
		}
		if (SimCore.SceneCleanup)
		{
			AppointedOnlyFire(s.Crew, s.Enemy, !flag);
		}
		SimOnCombatBegin(s, now);
		if (s.Kind == "grit")
		{
			GritCore.Snap s2 = Bridges.LiveGrit(s.Enemy);
			s.GritKey = GritCore.StatusKey(s2);
			Status(GritCore.Format(s2));
		}
		else if (s.Kind == "hogonly")
		{
			Status(HogtieCore.ModeLine(liveOn: true, s.HogtieRestore, HogtieCore.LiveIni()) + " " + HogtieCore.WatchIntro());
		}
		else
		{
			Status(SimCore.WatchText(s.Kind));
		}
	}

	private void RelinkFoes(int pl)
	{
		if (_foes == 0)
		{
			return;
		}
		uint num = N.RelGroup(pl);
		N.SetRel(5, _foes, num);
		N.SetRel(5, num, _foes);
		foreach (uint item in CrewGroups())
		{
			N.SetRel(5, _foes, item);
			N.SetRel(5, item, _foes);
		}
	}

	private void SimSay(Scene s, string msg)
	{
		if (!(s.Last == msg))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[SIM] " + s.Kind + ": " + msg);
		}
	}

	private void EndHold()
	{
		if (_hold != null && _hold.Row9Restore)
		{
			if (!Bridges.TrySetCrewPriority(_hold.Row9Was, out var _, out var _, out var err))
			{
				Log.Info("[HOLD] could not put F3 row 9 back: " + err);
			}
			else
			{
				Log.Info("[HOLD] F3 row 9 restored to " + SimCore.PrioName(_hold.Row9Was));
			}
		}
		_hold = null;
	}

	private string StartHold(string rowId)
	{
		if (!HoldCore.Enabled)
		{
			return "Crew-holds-a-captive is off (TestBench.ini HoldSims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("hold", legacy: false);
		if (_jobs.Count + HoldCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		_hold = new HoldScene
		{
			RowId = rowId,
			Phase = 0
		};
		string text = "";
		if (SimCore.SceneSetsRow9)
		{
			if (Bridges.TrySetCrewPriority(0, out var previous, out var prevKillAll, out var err))
			{
				_hold.Row9Restore = true;
				_hold.Row9Was = previous;
				_hold.Row9KillWas = prevKillAll;
				text = " " + SimCore.Row9Toast(previous, set: true);
				Log.Info("[HOLD] F3 row 9 set to " + SimCore.PrioName(0) + " for this test (was " + SimCore.PrioName(previous) + ")");
			}
			else
			{
				text = " " + SimCore.Row9Toast(0, set: false) + ((err != null) ? (" " + err) : "");
				Log.Info("[HOLD] could not set F3 row 9: " + err);
			}
		}
		SimCore.Place("tie", "crew", out var dist, out var sideDeg);
		Queue("crew", 1, dist, rowId, sideDeg, exact: true);
		SimCore.Place("tie", "planted", out dist, out sideDeg);
		Queue("planted", 1, dist, rowId, sideDeg, exact: true);
		Log.Info("[HOLD] start holdcap row=" + rowId + " gap=" + SimCore.GapM("tie").ToString("0") + "m Outfit=" + Bridges.OutfitUp + " Hostage=" + Bridges.HostageUp + " SceneSetsRow9=" + SimCore.SceneSetsRow9 + " SpawnArmed=" + SpawnCore.Armed);
		string text2 = ((!Bridges.OutfitUp || !Bridges.HostageUp) ? " Need Outfit 0.7.283+ and Hostage 0.6.82 for the real hold path." : "");
		return "Spawning the " + HoldCore.StartNote() + " scene..." + text2 + text;
	}

	private void NoteHoldPed(string role, int ped)
	{
		if (_hold != null && N.Alive(ped))
		{
			if (role == "crew")
			{
				_hold.Crew = ped;
			}
			else if (role == "planted")
			{
				_hold.Enemy = ped;
			}
		}
	}

	private void HoldSay(HoldScene s, string msg)
	{
		if (!(s.Last == msg))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[HOLD] " + msg);
		}
	}

	private void HoldTick(int now)
	{
		HoldScene hold = _hold;
		if (hold == null)
		{
			return;
		}
		if (hold.Phase == 0)
		{
			if (hold.Crew == 0 || hold.Enemy == 0)
			{
				return;
			}
			if (!N.Alive(hold.Crew) || !N.Alive(hold.Enemy))
			{
				Log.Info("[HOLD] spawn did not leave a living crew or enemy - aborted");
				EndHold();
				return;
			}
			hold.Phase = 1;
			hold.StartedAt = now;
			int pl = N.PlayerPed();
			PlantEnemy(hold.Enemy);
			string text = Bridges.RideTemp(hold.Crew, "Test rider");
			Log.Info("[HOLD] begin crew=" + hold.Crew + " enemy=" + hold.Enemy + " RideTemp=" + text + " SpawnArmed=" + SpawnCore.Armed);
			switch (text)
			{
			case "ok":
			case "already":
			case "ok-pending":
				hold.Attached = true;
				_crewGroupsAt = 0;
				RelinkFoes(pl);
				break;
			}
			if (N.Alive(hold.Crew) && N.Alive(hold.Enemy))
			{
				N.CombatPed(hold.Crew, hold.Enemy);
			}
			Status(HoldCore.WatchIntro());
			return;
		}
		if (N.Exists(hold.Enemy) && !N.IsDead(hold.Enemy) && N.Alive(hold.Crew) && hold.Phase == 1 && !hold.Attached)
		{
			string text2 = Bridges.RideTemp(hold.Crew, "Test rider");
			Log.Info("[HOLD] RideTemp ped=" + hold.Crew + " -> " + text2);
			switch (text2)
			{
			case "ok":
			case "already":
			case "ok-pending":
				hold.Attached = true;
				_crewGroupsAt = 0;
				RelinkFoes(N.PlayerPed());
				N.CombatPed(hold.Crew, hold.Enemy);
				break;
			default:
				if (now - hold.StartedAt > 4000)
				{
					HoldSay(hold, "FAIL: Outfit did not take the test rider (" + text2 + "). The scene needs Outfit 0.7.283+.");
					EndHold();
				}
				break;
			}
			return;
		}
		string bodyState = Bridges.BodyState(hold.Enemy);
		bool flag = HoldCore.IsDown(bodyState, N.IsRagdoll(hold.Enemy));
		bool flag2 = !N.Exists(hold.Enemy) || N.IsDead(hold.Enemy);
		string bodyState2 = Bridges.BodyState(hold.Crew);
		bool crewDown = !N.Alive(hold.Crew) || HoldCore.IsDown(bodyState2, N.Exists(hold.Crew) && N.IsRagdoll(hold.Crew));
		bool flag3 = !flag2 && Bridges.HeldByHostage(hold.Enemy);
		bool flag4 = !flag2 && N.Exists(hold.Enemy) && N.IsHogtied(hold.Enemy);
		bool flag5 = false;
		if (!flag2 && N.Exists(hold.Enemy))
		{
			try
			{
				flag5 = Bridges.LiveLead(hold.Enemy).Leading;
			}
			catch
			{
			}
		}
		bool flag6 = !flag2 && N.Exists(hold.Enemy) && N.HasWeaponInHand(hold.Enemy);
		if (flag3)
		{
			hold.WasHeld = true;
			if (hold.HeldSince == 0)
			{
				hold.HeldSince = now;
			}
			if (HoldCore.MayDisarm(N.Exists(hold.Enemy), flag2, bodyState, N.IsRagdoll(hold.Enemy), held: true, flag6))
			{
				N.SetUnarmed(hold.Enemy);
				hold.Disarmed = true;
				flag6 = N.HasWeaponInHand(hold.Enemy);
				Log.Info("[HOLD] disarmed ped=" + hold.Enemy + " gunInHand=" + flag6);
			}
			else if (!flag6)
			{
				hold.Disarmed = true;
			}
		}
		if (hold.WasHeld && !flag3 && !flag4 && !flag5 && !flag && !flag2)
		{
			hold.Dropped = true;
		}
		if (hold.WasHeld && (flag || flag2))
		{
			hold.HitAfterHold = true;
		}
		HoldCore.Snap s = new HoldCore.Snap
		{
			EnemyDead = flag2,
			EnemyDown = flag,
			CrewDown = crewDown,
			Held = flag3,
			Hogtied = flag4,
			Escorting = flag5,
			GunInHand = flag6,
			WasHeld = hold.WasHeld,
			Dropped = hold.Dropped,
			HitAfterHold = hold.HitAfterHold,
			HeldMs = ((hold.HeldSince != 0) ? (now - hold.HeldSince) : 0)
		};
		string text3 = HoldCore.Judge(s);
		if (text3 != null)
		{
			if (text3.IndexOf("[HOGTIE]", StringComparison.Ordinal) >= 0)
			{
				Log.Info(((text3.IndexOf("PASS", StringComparison.Ordinal) >= 0) ? "[HOGTIE] PASS" : "[HOGTIE] FAIL") + " ped=" + hold.Enemy + " crew=" + hold.Crew + " " + text3);
			}
			HoldSay(hold, text3);
			if (text3.StartsWith("PASS:") || text3.StartsWith("FAIL:") || text3.StartsWith("[HOGTIE]"))
			{
				EndHold();
				return;
			}
		}
		if (now - hold.StartedAt > 90000 && hold.Last != "timeout")
		{
			string text4 = HoldCore.TimeoutText(s);
			if (text4.IndexOf("[HOGTIE]", StringComparison.Ordinal) >= 0)
			{
				Log.Info("[HOGTIE] FAIL ped=" + hold.Enemy + " crew=" + hold.Crew + " " + text4);
			}
			HoldSay(hold, text4);
			hold.Last = "timeout";
			EndHold();
		}
	}

	private void After(int ms, Action a)
	{
		_later.Add((Now + ms, a));
	}

	private void DelayedTick(int now)
	{
		for (int num = _later.Count - 1; num >= 0; num--)
		{
			if (now - _later[num].at >= 0)
			{
				Action item = _later[num].a;
				_later.RemoveAt(num);
				try
				{
					item();
				}
				catch (Exception ex)
				{
					Log.Error("later: " + ex.Message);
				}
			}
		}
	}

	private string ClearMen(bool all)
	{
		int num = 0;
		int num2 = 0;
		for (int num3 = _men.Count - 1; num3 >= 0; num3--)
		{
			Man man = _men[num3];
			if (!all && Now - man.ReleaseAt < 0)
			{
				continue;
			}
			int ped = man.Ped;
			if (IsSquadPed(ped))
			{
				continue;
			}
			if (!N.Exists(ped))
			{
				if (man.Blip != 0)
				{
					N.RemoveBlip(man.Blip);
				}
				_men.RemoveAt(num3);
			}
			else if (N.IsDead(ped))
			{
				if (man.Blip != 0)
				{
					N.RemoveBlip(man.Blip);
				}
				_men.RemoveAt(num3);
				num2++;
			}
			else if (Core.ReleaseOk(exists: true, dead: false, Bridges.BodyState(ped), N.IsHogtied(ped), N.IsAttached(ped), Bridges.HeldByHostage(ped), N.IsRagdoll(ped)))
			{
				if (man.Role == "crew" || man.Role == "healer" || man.Role == "hurtcrew" || man.Role == "carrier" || man.Role == "carrier2")
				{
					string text = Bridges.DropTempRider(ped);
					if (text != "ok" && text != "not-member" && text != "not-temp" && text != "not-in-posse")
					{
						Log.Info("[SIM] detach on clear: " + text);
						if (all)
						{
							num2++;
						}
						continue;
					}
				}
				if (man.Blip != 0)
				{
					N.RemoveBlip(man.Blip);
				}
				N.Release(ped);
				_men.RemoveAt(num3);
				num++;
			}
			else if (all)
			{
				num2++;
			}
		}
		if (num > 0 || all)
		{
			Log.Info("[CLEAR] released " + num + " living test men, left " + num2 + " alone (dead / down / tied / held)");
		}
		return "Sent away " + num + " test men" + ((num2 > 0) ? ("; left " + num2 + " alone (dead, down, tied or held).") : ".");
	}

	private string ClearLeftovers(string why)
	{
		if (!SimCore.SceneCleanup)
		{
			return "";
		}
		return ClearLeftoversCounted(why, null);
	}

	private string ClearLeftoversCounted(string why, SceneGuardCore.Counts cc)
	{
		int num = 0;
		int num2 = 0;
		HashSet<int> hashSet = new HashSet<int>();
		for (int num3 = _men.Count - 1; num3 >= 0; num3--)
		{
			Man man = _men[num3];
			int ped = man.Ped;
			hashSet.Add(ped);
			if (IsSquadPed(ped))
			{
				continue;
			}
			if (RoeKeeps(ped))
			{
				num2++;
				continue;
			}
			bool flag = N.Exists(ped);
			bool flag2 = flag && N.IsDead(ped);
			bool hogtied = flag && !flag2 && N.IsHogtied(ped);
			bool bound = flag && !flag2 && Bridges.BoundByHostage(ped);
			string text = "";
			try
			{
				if (flag && !flag2)
				{
					text = Bridges.BodyState(ped);
				}
			}
			catch
			{
			}
			bool flag3 = text != "" && text != "awake";
			bool flag4 = flag && !flag2 && N.IsRagdoll(ped);
			if (man.Blip != 0)
			{
				N.RemoveBlip(man.Blip);
				man.Blip = 0;
			}
			if (!flag)
			{
				_men.RemoveAt(num3);
				continue;
			}
			if (!SimCore.MayClearLeftover(flag, flag2, hogtied, bound, flag3, flag4))
			{
				num2++;
				cc?.Kept(flag2, hogtied, bound, flag3 || flag4);
				continue;
			}
			if (SimCore.IsRiderRole(man.Role))
			{
				string text2 = Bridges.DropTempRider(ped);
				if (text2 != "ok" && text2 != "not-member" && text2 != "not-temp" && text2 != "not-in-posse")
				{
					Log.Info("[CLEAR] detach leftover " + man.Role + " ped=" + ped + ": " + text2);
					num2++;
					if (cc != null)
					{
						cc.Stuck++;
					}
					continue;
				}
			}
			if (SimCore.MayDeleteLeftoverRider(SimCore.DeleteLeftoverRiders, SimCore.IsRiderRole(man.Role), flag, flag2, flag4, hogtied, bound) && N.DeleteLeaver(ped))
			{
				Log.Info(SimCore.DeletedRiderLog(ped, why));
			}
			else
			{
				N.Release(ped);
			}
			_men.RemoveAt(num3);
			num++;
			cc?.Released(man.Role);
		}
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (hashSet.Contains(handle) || !N.Alive(handle) || !Bridges.IsMember(handle) || IsSquadPed(handle))
				{
					continue;
				}
				string text3 = null;
				try
				{
					text3 = Bridges.NameOf(handle);
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(text3) || text3.IndexOf("Test rider", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				if (N.IsHogtied(handle) || N.IsRagdoll(handle))
				{
					num2++;
					continue;
				}
				string text4 = "";
				try
				{
					text4 = Bridges.BodyState(handle);
				}
				catch
				{
				}
				if (text4 != "" && text4 != "awake")
				{
					num2++;
					continue;
				}
				string text5 = Bridges.DropTempRider(handle);
				Log.Info("[CLEAR] leftover Test rider not on the list ped=" + handle + " -> " + text5);
				switch (text5)
				{
				case "ok":
				case "not-member":
				case "not-temp":
				case "not-in-posse":
					if (SimCore.DeleteLeftoverRiders && N.DeleteLeaver(handle))
					{
						Log.Info(SimCore.DeletedRiderLog(handle, why + ", not on the list"));
					}
					else
					{
						N.Release(handle);
					}
					num++;
					if (cc != null)
					{
						cc.Released("crew");
						cc.Unlisted++;
					}
					break;
				default:
					num2++;
					if (cc != null)
					{
						cc.Stuck++;
					}
					break;
				}
			}
		}
		catch
		{
		}
		Log.Info("[CLEAR] leftovers (" + why + "): sent " + num + ", left " + num2 + " (dead / down / bound / hogtied)");
		if (num == 0 && num2 == 0)
		{
			return "";
		}
		return "Cleared " + num + " leftover test men" + ((num2 > 0) ? ("; left " + num2 + " alone (dead, down, bound or hogtied).") : ".");
	}

	private void ConfirmGunman(int ped)
	{
		if (SimCore.SceneCleanup)
		{
			if (N.Alive(ped))
			{
				Status(SimCore.GunmanHere());
				Log.Info("[SPAWN] gunman ped=" + ped + " still alive 1 s after CREATE_PED");
			}
			else
			{
				Status(SimCore.GunmanGone());
				Log.Info("[SPAWN] gunman ped=" + ped + " vanished within 1 s of CREATE_PED (no living man)");
			}
		}
	}

	private void StartGiveUpWatch(int ped, int count)
	{
		_giveup = new GiveUpWatch
		{
			Ped = ped,
			Count = Math.Max(1, count),
			StartedAt = Now
		};
		Log.Info("[GIVEUP] watching ped=" + ped + " x" + count + " (alive confirm in " + 1000 + " ms, then Hands Up / surrender)");
	}

	private void GiveUpTick(int now)
	{
		if (!GiveUpCore.Enabled)
		{
			_giveup = null;
			return;
		}
		GiveUpWatch giveup = _giveup;
		if (giveup == null || giveup.Done)
		{
			return;
		}
		bool flag = N.Alive(giveup.Ped);
		bool flag2 = false;
		try
		{
			if (flag)
			{
				flag2 = N.OnScreen(giveup.Ped);
			}
		}
		catch
		{
			flag2 = flag;
		}
		if (!giveup.ConfirmedAlive)
		{
			if (now - giveup.StartedAt >= 1000)
			{
				string text = GiveUpCore.AfterConfirm(flag, flag2, giveup.Count, alreadyConfirmed: false);
				if (GiveUpCore.IsNothingResult(text))
				{
					giveup.Done = true;
					Status(text);
					Log.Info(GiveUpCore.NothingLog(giveup.Ped));
					return;
				}
				giveup.ConfirmedAlive = true;
				giveup.ConfirmedAt = now;
				Status(text);
				Log.Info("[GIVEUP] ped=" + giveup.Ped + " spawned " + giveup.Count + " " + GiveUpCore.EnemyWord(giveup.Count) + ", visible/alive confirmed" + (flag2 ? "" : " (off-screen)") + " - waiting for Hands Up");
			}
			return;
		}
		bool held = false;
		bool flag3 = false;
		bool flag4 = false;
		try
		{
			if (flag)
			{
				held = Bridges.HeldByHostage(giveup.Ped);
			}
		}
		catch
		{
		}
		try
		{
			if (flag)
			{
				flag3 = Bridges.BoundByHostage(giveup.Ped);
			}
		}
		catch
		{
		}
		try
		{
			if (flag)
			{
				flag4 = N.IsHogtied(giveup.Ped);
			}
		}
		catch
		{
		}
		if (GiveUpCore.IsSurrendered(held, flag3, flag4))
		{
			giveup.Done = true;
			Status(GiveUpCore.PassText());
			Log.Info(GiveUpCore.PassLog(giveup.Ped) + (flag3 ? " (bound)" : (flag4 ? " (hogtied)" : "")));
		}
		else if (!flag)
		{
			giveup.Done = true;
			string reasons = ReadGiveUpReasons(giveup.Ped);
			Status(GiveUpCore.FailText(reasons));
			Log.Info(GiveUpCore.FailLog(giveup.Ped, reasons) + " (died or vanished after confirm)");
		}
		else if (now - giveup.ConfirmedAt >= 90000)
		{
			giveup.Done = true;
			string reasons2 = ReadGiveUpReasons(giveup.Ped);
			Status(GiveUpCore.FailText(reasons2));
			Log.Info(GiveUpCore.FailLog(giveup.Ped, reasons2) + " (no Hands Up in " + 90 + " s)");
		}
	}

	private string ReadGiveUpReasons(int ped)
	{
		try
		{
			string text = null;
			if (!string.IsNullOrEmpty(Log.FilePath))
			{
				string directoryName = Path.GetDirectoryName(Log.FilePath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					text = Path.Combine(directoryName, "Hostage.log");
				}
			}
			if (text == null || !File.Exists(text))
			{
				return GiveUpCore.FormatReasons(null);
			}
			return GiveUpCore.FormatReasons(GiveUpCore.ParseHostageLog(File.ReadAllText(text), ped));
		}
		catch (Exception ex)
		{
			Log.Info("[GIVEUP] could not read Hostage.log: " + ex.Message);
			return GiveUpCore.FormatReasons(null);
		}
	}

	private void AppointedOnlyFire(int crew, int enemy, bool shoot = true)
	{
		int num = 0;
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (handle != crew && N.Alive(handle) && Bridges.IsMember(handle))
				{
					N.ClearTasksNow(handle);
					num++;
				}
			}
		}
		catch
		{
		}
		if (shoot && N.Alive(crew) && N.Alive(enemy))
		{
			N.CombatPed(crew, enemy);
		}
		Log.Info("[SIM] appointed rider ped=" + crew + (shoot ? " shoots" : " HOLDS FIRE (0.1.26)") + "; held fire on " + num + " other posse men");
	}

	private void StopFollowUpShots(Scene s)
	{
		if (s == null)
		{
			return;
		}
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (N.Alive(handle) && Bridges.IsMember(handle))
				{
					N.ClearTasksNow(handle);
				}
			}
		}
		catch
		{
		}
		Log.Info("[SIM] stopped follow-up shots ped=" + s.Enemy + " (hands up / grit broke); fire restored after the scene ends");
	}

	private void ReleaseTick(int now)
	{
		if (now - _nextRelease >= 0)
		{
			_nextRelease = now + 5000;
			if (_men.Count > 0)
			{
				ClearMen(all: false);
			}
		}
	}

	private string HookStep(string verb, string step)
	{
		string[] array = step.Split(new char[1] { ':' }, 3);
		string text = ((array.Length > 1) ? array[1] : "");
		string arg = ((array.Length > 2) ? array[2] : "");
		object mod = verb switch
		{
			"fav" => "Favors", 
			"nem" => "NemesisMod", 
			"ob" => "OutfitMod", 
			_ => "GiftCash", 
		};
		if (MenuOpeners.Contains(verb + ":" + text))
		{
			_open = false;
			Log.Info("menu closed for " + step);
		}
		return Bridges.Hook((string)mod, text, arg);
	}

	private string StrictLawStep(string what)
	{
		string town = Bridges.TownHere();
		switch (what)
		{
		case "men":
			return "StrictLaw " + town + " - alone: " + Ask(0) + " | with 3 men: " + Ask(3);
		case "bribe1":
		{
			string text = Bridges.Bus("StrictLaw.v1.Bribe", (Func<string, int, int, string> f) => f(town, 0, 1), "StrictLaw is not running.");
			int need = Core.Dollars(text);
			if (need <= 0)
			{
				return "StrictLaw: " + text;
			}
			return "StrictLaw: " + Bridges.Bus("StrictLaw.v1.Bribe", (Func<string, int, int, string> f) => f(town, need, 1), "StrictLaw is not running.") + " - now use 'Next day + check the bribe'.";
		}
		case "bribecheck":
			return "StrictLaw bribe: " + Bridges.Bus("StrictLaw.v1.Query", (Func<string, string, string> f) => f("bribe", town), "StrictLaw is not running.") + " (active=false / state=expired = it ran out)";
		default:
			return "unknown StrictLaw step " + what;
		}
		string Ask(int men)
		{
			return Bridges.Bus("StrictLaw.v1.CheckLawmenResponse", (Func<string, int, int, string> f) => f(town, men, -1), "StrictLaw is not running.");
		}
	}

	private string IntelStep(string what)
	{
		string town = Bridges.TownHere();
		switch (what)
		{
		case "rumor2":
		{
			string text = Ask();
			string text2 = Ask();
			return "Intel " + town + " - 1st ask: " + text + " | 2nd ask same day: " + text2;
		}
		case "ask":
			return "Intel interrogation: " + Bridges.Bus("Intel.v1.Interrogate", (Func<string, int, int, string> f) => f("TestBench man", 40, 70), "Intel is not running.");
		case "letter":
			return "Intel letter: " + Bridges.Bus("Intel.v1.CorpseLetter", (Func<string, string> f) => f(Bridges.OutfitRivalHere() ?? "laramie"), "Intel is not running.");
		default:
			return "unknown Intel step " + what;
		}
		string Ask()
		{
			return Bridges.Bus("Intel.v1.Rumor", (Func<string, bool, string> f) => f(town, arg2: false), "Intel is not running.");
		}
	}

	private string FuneralStep(string what)
	{
		switch (what)
		{
		case "record":
			return "Funerals: " + Bridges.Bus("Funerals.v1.RecordDeath", (Func<string, string, string, string, string> f) => f("Test Rider (TestBench)", "crew", "TestBench test death (no body)", "your gang"), "Funerals is not running.");
		case "wake":
		case "quiet":
		{
			string text = Bridges.Bus("Funerals.v1.HoldService", (Func<string, string, string, string> f) => f("Test Rider (TestBench)", "churchyard", what), "Funerals is not running.");
			string text2 = Bridges.Bus("Funerals.v1.Query", (Func<string, string, string> f) => f("status", ""), "Funerals is not running.");
			return "Funerals " + what + " for Test Rider (TestBench): " + text + " | now " + text2;
		}
		default:
			return "unknown Funerals step " + what;
		}
	}

	private void EndHeal()
	{
		if (_heal != null && _heal.ChoiceRestore)
		{
			if (!Bridges.TrySetHealChoice(_heal.ChoiceWas, out var _, out var err))
			{
				Log.Info("[HEAL] could not restore F3 heal choice: " + err);
			}
			else
			{
				Log.Info("[HEAL] F3 heal choice restored to " + HealCore.ChoiceName(_heal.ChoiceWas));
			}
		}
		if (_heal != null)
		{
			TryDropHealRider(_heal.Healer);
			TryDropHealRider(_heal.Hurt);
		}
		_heal = null;
	}

	private void TryDropHealRider(int ped)
	{
		if (ped != 0 && N.Alive(ped) && Core.ReleaseOk(exists: true, dead: false, Bridges.BodyState(ped), N.IsHogtied(ped), N.IsAttached(ped), Bridges.HeldByHostage(ped), N.IsRagdoll(ped)))
		{
			string text = Bridges.DropTempRider(ped);
			if (text != "ok" && text != "not-member" && text != "not-temp" && text != "not-in-posse")
			{
				Log.Info("[HEAL] drop rider " + ped + ": " + text);
			}
		}
	}

	private string StartHeal(string rowId)
	{
		if (!HealCore.Enabled)
		{
			return "Capture-then-heal is off (TestBench.ini HealSims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("heal", legacy: false);
		if (_jobs.Count + HealCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		if (!Bridges.OutfitUp)
		{
			return "Outfit is not running. Need Outfit 0.7.285+ (live 0.7.322).";
		}
		HealCore.Snap snap = Bridges.LiveHeal();
		if (!snap.HealOn || !snap.MedicUp)
		{
			return HealCore.ModeLine(snap.HealOn, snap.MedicUp, snap.Choice, toggled: false);
		}
		int previous = snap.Choice;
		string err;
		bool flag = Bridges.TrySetHealChoice(1, out previous, out err);
		int num = (flag ? 1 : snap.Choice);
		if (!flag && num != 1)
		{
			Log.Info("[HEAL] healcap blocked: " + err);
			return HealCore.ModeLine(healOn: true, medicUp: true, num, toggled: false) + ((err != null) ? (" " + err) : "");
		}
		_heal = new HealScene
		{
			RowId = rowId,
			Phase = 0,
			ChoiceRestore = flag,
			ChoiceWas = previous,
			StartedAt = Now
		};
		HealCore.Place("healer", out var dist, out var side);
		Queue("healer", 1, dist, rowId, side, exact: true);
		HealCore.Place("hurtcrew", out dist, out side);
		Queue("hurtcrew", 1, dist, rowId, side, exact: true);
		HealCore.Place("patient", out dist, out side);
		Queue("patient", 1, dist, rowId, side, exact: true);
		HealSay(_heal, HealCore.StartNote() + " " + HealCore.ModeLine(healOn: true, medicUp: true, num, flag));
		Log.Info("[HEAL] begin healcap choice=" + HealCore.ChoiceName(num) + " was=" + HealCore.ChoiceName(previous) + " toggled=" + flag);
		return HealCore.WatchIntro();
	}

	private void NoteHealPed(string role, int ped)
	{
		if (_heal != null && N.Alive(ped))
		{
			switch (role)
			{
			case "healer":
				_heal.Healer = ped;
				break;
			case "hurtcrew":
				_heal.Hurt = ped;
				break;
			case "patient":
				_heal.Patient = ped;
				break;
			}
		}
	}

	private void HealSay(HealScene s, string msg)
	{
		if (s != null && !(msg == s.Last))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[HEAL] " + msg);
		}
	}

	private void HealTick(int now)
	{
		HealScene heal = _heal;
		if (heal == null)
		{
			return;
		}
		if (heal.Phase == 0)
		{
			if (heal.Healer != 0 && heal.Hurt != 0 && heal.Patient != 0 && _job == null && _jobs.Count <= 0)
			{
				if (!N.Alive(heal.Healer) || !N.Alive(heal.Hurt) || !N.Alive(heal.Patient))
				{
					Log.Info("[HEAL] spawn did not leave three living men - aborted");
					EndHeal();
				}
				else
				{
					heal.Phase = 1;
					heal.NextAct = now + 500;
				}
			}
			return;
		}
		if (!N.Exists(heal.Patient) || N.IsDead(heal.Patient) || !N.Exists(heal.Hurt) || N.IsDead(heal.Hurt))
		{
			HealSay(heal, "A test man is dead - this run is over (a body is never touched).");
			EndHeal();
			return;
		}
		if (!N.Exists(heal.Healer) || N.IsDead(heal.Healer))
		{
			HealSay(heal, "Your test healer is gone - the scene stops.");
			EndHeal();
			return;
		}
		string text = Bridges.BodyState(heal.Hurt);
		string text2 = Bridges.BodyState(heal.Patient);
		string text3 = Bridges.BodyState(heal.Healer);
		bool flag = (!string.IsNullOrEmpty(text) && text != "awake") || N.IsRagdoll(heal.Hurt);
		bool flag2 = (!string.IsNullOrEmpty(text2) && text2 != "awake") || N.IsRagdoll(heal.Patient);
		if ((!string.IsNullOrEmpty(text3) && text3 != "awake") || N.IsRagdoll(heal.Healer))
		{
			HealSay(heal, "Your test healer is down - the scene stops. A downed body is never written to.");
			EndHeal();
		}
		else if ((flag || flag2) && heal.Phase < 4)
		{
			HealSay(heal, "A test man went down before the heal could start - a downed body is never written to. Try again.");
			EndHeal();
		}
		else if (heal.Phase == 1)
		{
			if (now - heal.NextAct < 0)
			{
				return;
			}
			if (!heal.Attached)
			{
				string text4 = Bridges.RideTemp(heal.Healer, "Test healer");
				string text5 = Bridges.RideTemp(heal.Hurt, "Test wounded rider");
				Log.Info("[HEAL] RideTemp healer=" + heal.Healer + " -> " + text4 + " hurt=" + heal.Hurt + " -> " + text5);
				heal.Attached = true;
				heal.StartedAt = now;
				return;
			}
			bool flag3 = Bridges.IsMember(heal.Healer);
			bool flag4 = Bridges.IsMember(heal.Hurt);
			if (flag3 && flag4)
			{
				heal.Phase = 2;
				heal.NextAct = now;
			}
			else if (now - heal.StartedAt > 4000)
			{
				HealSay(heal, "Outfit did not take the test riders (" + (flag3 ? "healer ok" : "healer no") + ", " + (flag4 ? "rider ok" : "rider no") + "). The scene needs Outfit 0.7.283+.");
				EndHeal();
			}
		}
		else if (heal.Phase == 2)
		{
			if (now - heal.NextAct < 0)
			{
				return;
			}
			bool num = SimCore.MayWound(exists: true, dead: false, text, N.IsHogtied(heal.Hurt), N.IsAttached(heal.Hurt), Bridges.HeldByHostage(heal.Hurt), N.IsRagdoll(heal.Hurt));
			bool flag5 = SimCore.MayWound(exists: true, dead: false, text2, N.IsHogtied(heal.Patient), N.IsAttached(heal.Patient), Bridges.HeldByHostage(heal.Patient), N.IsRagdoll(heal.Patient));
			if (!num || !flag5)
			{
				HealSay(heal, "Cannot wound a test man safely (standing, awake, free only). A downed or held body is never written to. Try again.");
				EndHeal();
				return;
			}
			if (!heal.WoundHurt)
			{
				if (!Bridges.WoundsCmd("wound", heal.Hurt, "Flesh@LUpperArm"))
				{
					HealSay(heal, "Wounds is not running - cannot wound the rider.");
					EndHeal();
					return;
				}
				heal.WoundHurt = true;
			}
			if (!heal.WoundPatient)
			{
				if (!Bridges.WoundsCmd("wound", heal.Patient, "Flesh@LUpperArm"))
				{
					HealSay(heal, "Wounds is not running - cannot wound the stranger.");
					EndHeal();
					return;
				}
				heal.WoundPatient = true;
			}
			HealSay(heal, "Both men are wounded (standing flesh). Capturing the stranger next...");
			heal.Phase = 3;
			heal.NextAct = now + 2000;
			heal.StartedAt = now;
		}
		else if (heal.Phase == 3)
		{
			if (now - heal.NextAct < 0)
			{
				return;
			}
			if (Bridges.HeldByHostage(heal.Patient) || N.IsHogtied(heal.Patient))
			{
				heal.Captured = true;
				heal.Phase = 4;
				heal.StartedAt = now;
				heal.Key = "";
				heal.BaseTreated = Bridges.LiveHeal().Treated;
				HealSay(heal, HealCore.WaitingQuiet());
			}
			else if (!Bridges.HostageUp)
			{
				HealSay(heal, "Hostage is not running - cannot capture the stranger, so he cannot be healed (capture first, then heal).");
				EndHeal();
			}
			else
			{
				Bridges.HostageCmd("capture", heal.Patient, "");
				heal.NextAct = now + 2000;
				if (now - heal.StartedAt > 20000)
				{
					HealSay(heal, "Could not capture the stranger. Healing will not start (capture first, then heal).");
					EndHeal();
				}
			}
		}
		else
		{
			_ = flag || flag2;
			HealCore.Snap snap = Bridges.LiveHeal();
			if (HealHasGang(snap))
			{
				heal.SawGang = true;
			}
			if (HealHasCaptive(snap))
			{
				heal.SawCaptive = true;
			}
			int num2 = snap.Treated - heal.BaseTreated;
			if (num2 < 0)
			{
				num2 = 0;
			}
			string msg = HealCore.Format(snap, heal.SawGang, heal.SawCaptive, heal.WoundHurt && heal.WoundPatient, heal.Captured, num2);
			string text6 = HealCore.StatusKey(snap, heal.SawGang, heal.SawCaptive, heal.WoundHurt && heal.WoundPatient, heal.Captured, num2);
			if (text6 != heal.Key)
			{
				heal.Key = text6;
				HealSay(heal, msg);
			}
			if (heal.SawGang && heal.SawCaptive && num2 >= 2)
			{
				HealSay(heal, HealCore.PassBoth());
				EndHeal();
			}
			else if (!heal.TimedOut && now - heal.StartedAt > 90000)
			{
				heal.TimedOut = true;
				HealSay(heal, (string.IsNullOrEmpty(heal.Last) ? HealCore.WaitingQuiet() : heal.Last) + " timeout");
				EndHeal();
			}
		}
	}

	private static bool HealHasGang(HealCore.Snap live)
	{
		if (live?.Jobs == null)
		{
			return false;
		}
		foreach (HealCore.Job job in live.Jobs)
		{
			if (HealCore.IsGang(job.Who))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HealHasCaptive(HealCore.Snap live)
	{
		if (live?.Jobs == null)
		{
			return false;
		}
		foreach (HealCore.Job job in live.Jobs)
		{
			if (HealCore.IsCaptive(job.Who))
			{
				return true;
			}
		}
		return false;
	}

	private void EndLead()
	{
		_lead = null;
	}

	private string StartLead(string rowId)
	{
		if (!LeadCore.Enabled)
		{
			return "Go-back-to-base is off (TestBench.ini LeadSims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("lead", legacy: false);
		if (_jobs.Count + LeadCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		if (!Bridges.HostageUp)
		{
			return LeadCore.NoHostage();
		}
		if (!Bridges.LiveCamp(out var x, out var y, out var _))
		{
			return LeadCore.NoCamp();
		}
		int e = N.PlayerPed();
		float num = 0f;
		try
		{
			Vector3 vector = N.Coords(e);
			float num2 = vector.X - x;
			float num3 = vector.Y - y;
			num = (float)Math.Sqrt(num2 * num2 + num3 * num3);
		}
		catch
		{
		}
		if (num <= 30f)
		{
			return LeadCore.TooClose((int)num);
		}
		_lead = new LeadScene
		{
			RowId = rowId,
			Phase = 0,
			StartedAt = Now
		};
		LeadCore.Place(out var dist, out var side);
		Queue("captive", 1, dist, rowId, side, exact: true);
		LeadSay(_lead, LeadCore.StartNote() + " Camp is about " + LeadCore.DistBand(num) + " m away.");
		Log.Info("[LEAD] begin leadbase campDist=" + (int)num);
		return LeadCore.WatchIntro();
	}

	private void NoteLeadPed(string role, int ped)
	{
		if (_lead != null && N.Alive(ped) && role == "captive")
		{
			_lead.Ped = ped;
		}
	}

	private void LeadSay(LeadScene s, string msg)
	{
		if (s != null && !(msg == s.Last))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[LEAD] " + msg);
		}
	}

	private void LeadTick(int now)
	{
		LeadScene lead = _lead;
		if (lead == null)
		{
			return;
		}
		if (lead.Phase == 0)
		{
			if (lead.Ped != 0 && _job == null && _jobs.Count <= 0)
			{
				if (!N.Exists(lead.Ped) || N.IsDead(lead.Ped))
				{
					LeadSay(lead, "The test man is dead - this run is over (a body is never touched).");
					EndLead();
				}
				else
				{
					lead.Phase = 1;
					lead.NextAct = now + 1500;
					lead.StartedAt = now;
				}
			}
			return;
		}
		if (!N.Exists(lead.Ped) || N.IsDead(lead.Ped))
		{
			LeadSay(lead, "The test man is dead - this run is over (a body is never touched).");
			EndLead();
			return;
		}
		string text = Bridges.BodyState(lead.Ped);
		if ((!string.IsNullOrEmpty(text) && text != "awake") || N.IsRagdoll(lead.Ped))
		{
			LeadSay(lead, "He went down - a downed body is never written to. The lead stops.");
			EndLead();
			return;
		}
		if (lead.Phase == 1)
		{
			if (now - lead.NextAct >= 0)
			{
				if (Bridges.HeldByHostage(lead.Ped) || N.IsHogtied(lead.Ped))
				{
					lead.Captured = true;
					lead.Phase = 2;
					lead.NextAct = now + 500;
				}
				else if (now - lead.StartedAt > 20000)
				{
					LeadSay(lead, "Could not capture him, so the lead cannot start.");
					EndLead();
				}
			}
			return;
		}
		if (lead.Phase == 2)
		{
			if (now - lead.NextAct < 0)
			{
				return;
			}
			if (lead.KeptBase == 0)
			{
				lead.KeptBase = Bridges.LiveLead(lead.Ped).Kept;
			}
			if (!Bridges.TryLeadToCamp(lead.Ped, out var err))
			{
				if (now - lead.StartedAt > 25000)
				{
					LeadSay(lead, err ?? "Lead to camp did not start.");
					EndLead();
				}
				else
				{
					lead.NextAct = now + 1500;
				}
				return;
			}
			lead.Started = true;
			lead.Phase = 3;
			lead.StartedAt = now;
			lead.Key = "";
			Log.Info("[LEAD] LeadToCamp started ped=" + lead.Ped);
		}
		float x;
		float y;
		float z;
		bool flag = Bridges.LiveCamp(out x, out y, out z);
		LeadCore.Snap snap = Bridges.LiveLead(lead.Ped);
		if (flag)
		{
			try
			{
				Vector3 vector = N.Coords(N.PlayerPed());
				float num = vector.X - x;
				float num2 = vector.Y - y;
				snap.CampDist = (float)Math.Sqrt(num * num + num2 * num2);
			}
			catch
			{
			}
		}
		snap.CampKnown = flag;
		snap.Kept = Math.Max(0, snap.Kept - lead.KeptBase);
		if (snap.Kept > lead.KeptSeen)
		{
			lead.KeptSeen = snap.Kept;
		}
		string msg = LeadCore.Format(snap);
		string text2 = LeadCore.StatusKey(snap);
		if (text2 != lead.Key)
		{
			lead.Key = text2;
			LeadSay(lead, msg);
		}
		if (snap.Arrived)
		{
			LeadSay(lead, LeadCore.PassArrived());
			EndLead();
		}
		else if (lead.Started && !snap.Leading && !snap.Arrived)
		{
			LeadSay(lead, string.IsNullOrEmpty(snap.Error) ? (LeadCore.Lag() + LeadCore.EndedNote(lead.KeptSeen)) : snap.Error);
			EndLead();
		}
		else if (!lead.TimedOut && now - lead.StartedAt > 1800000)
		{
			lead.TimedOut = true;
			LeadSay(lead, (string.IsNullOrEmpty(lead.Last) ? LeadCore.WatchIntro() : lead.Last) + " timeout");
			EndLead();
		}
	}

	private void EndCarry()
	{
		if (_carry != null && _carry.CarryRestore)
		{
			if (!Bridges.TryRestoreGoCampCarry(_carry.CarryWasCfg, _carry.CarryWasLive, out var err))
			{
				Log.Info("[CARRY] could not restore carry switch: " + err);
			}
			else
			{
				Log.Info("[CARRY] carry switch restored (cfg=" + _carry.CarryWasCfg + ", live=" + (_carry.CarryWasLive.HasValue ? _carry.CarryWasLive.Value.ToString() : "default") + ")");
			}
		}
		if (_carry != null && !_carry.StartedRun && _carry.EscortKeep != null)
		{
			int num = Bridges.DropTestEscorts(_carry.EscortKeep);
			if (num > 0)
			{
				Log.Info("[CARRY] removed " + num + " test escort record(s) (the run did not start)");
			}
		}
		if (_carry != null)
		{
			TryDropHealRider(_carry.Carrier);
			TryDropHealRider(_carry.Carrier2);
		}
		_carry = null;
	}

	private string StartCarry(string rowId)
	{
		if (!CarryCore.Enabled)
		{
			return "Crew carry is off (TestBench.ini CarrySims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("carry", legacy: false);
		if (_jobs.Count + CarryCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		if (!Bridges.OutfitUp)
		{
			return CarryCore.NoOutfit();
		}
		CarryCore.Snap snap = Bridges.LiveCarry();
		if (!snap.Enabled)
		{
			return CarryCore.Off();
		}
		if (!snap.CampSet)
		{
			return CarryCore.NoCamp();
		}
		if (!Bridges.TrySetGoCampCarry(on: true, out var previousCfg, out var previousLive, out var err))
		{
			Log.Info("[CARRY] could not set carry on: " + err);
			return "Could not turn carry on in memory. " + err + " Outfit.ini is not edited.";
		}
		_carry = new CarryScene
		{
			RowId = rowId,
			Phase = 0,
			StartedAt = Now,
			CarryRestore = true,
			CarryWasCfg = previousCfg,
			CarryWasLive = previousLive,
			EscortKeep = Bridges.EscortIds()
		};
		CarryCore.Place("carrier", out var dist, out var side);
		Queue("carrier", 1, dist, rowId, side, exact: true);
		CarryCore.Place("carrier2", out dist, out side);
		Queue("carrier2", 1, dist, rowId, side, exact: true);
		CarryCore.Place("captive", out dist, out side);
		Queue("captive", 1, dist, rowId, side, exact: true);
		CarrySay(_carry, CarryCore.StartNote() + " Carry is on for this test only (live switch; Outfit.ini is not edited).");
		Log.Info("[CARRY] begin crewcarry");
		return CarryCore.WatchIntro();
	}

	private void NoteCarryPed(string role, int ped)
	{
		if (_carry != null && N.Alive(ped))
		{
			switch (role)
			{
			case "carrier":
				_carry.Carrier = ped;
				break;
			case "carrier2":
				_carry.Carrier2 = ped;
				break;
			case "captive":
				_carry.Captive = ped;
				break;
			}
		}
	}

	private void CarrySay(CarryScene s, string msg)
	{
		if (s != null && !(msg == s.Last))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[CARRY] " + msg);
		}
	}

	private void CarryTick(int now)
	{
		CarryScene carry = _carry;
		if (carry == null)
		{
			return;
		}
		if (carry.Phase == 0)
		{
			if (carry.Carrier != 0 && carry.Carrier2 != 0 && carry.Captive != 0 && _job == null && _jobs.Count <= 0)
			{
				if (!N.Alive(carry.Carrier) || !N.Alive(carry.Carrier2) || !N.Alive(carry.Captive))
				{
					Log.Info("[CARRY] spawn did not leave three living men - aborted");
					EndCarry();
				}
				else
				{
					carry.Phase = 1;
					carry.NextAct = now + 500;
				}
			}
			return;
		}
		if (!N.Exists(carry.Captive) || N.IsDead(carry.Captive))
		{
			CarrySay(carry, "The captive is dead - this run is over (a body is never touched).");
			EndCarry();
			return;
		}
		if (!N.Exists(carry.Carrier) || N.IsDead(carry.Carrier) || !N.Exists(carry.Carrier2) || N.IsDead(carry.Carrier2))
		{
			CarrySay(carry, "A test rider is gone - the scene stops. A downed body is never written to.");
			EndCarry();
			return;
		}
		string text = Bridges.BodyState(carry.Carrier);
		string text2 = Bridges.BodyState(carry.Carrier2);
		string text3 = Bridges.BodyState(carry.Captive);
		bool num = (!string.IsNullOrEmpty(text) && text != "awake") || N.IsRagdoll(carry.Carrier) || (!string.IsNullOrEmpty(text2) && text2 != "awake") || N.IsRagdoll(carry.Carrier2);
		bool flag = (!string.IsNullOrEmpty(text3) && text3 != "awake") || N.IsRagdoll(carry.Captive);
		if (num && carry.Phase < 4)
		{
			CarrySay(carry, "A test rider went down - a downed body is never written to. Try again.");
			EndCarry();
			return;
		}
		if (flag && carry.Phase < 3)
		{
			CarrySay(carry, "The captive went down before the trip could start - a downed body is never written to. Try again.");
			EndCarry();
			return;
		}
		if (carry.Phase == 1)
		{
			if (now - carry.NextAct >= 0)
			{
				string text4 = Bridges.RideTemp(carry.Carrier, "Test carrier");
				string text5 = Bridges.RideTemp(carry.Carrier2, "Test carrier 2");
				Log.Info("[CARRY] RideTemp " + carry.Carrier + " -> " + text4 + " " + carry.Carrier2 + " -> " + text5);
				carry.Phase = 2;
				carry.StartedAt = now;
				carry.NextAct = now + 500;
			}
			return;
		}
		if (carry.Phase == 2)
		{
			if (now - carry.NextAct >= 0)
			{
				bool num2 = Bridges.IsMember(carry.Carrier);
				bool flag2 = Bridges.IsMember(carry.Carrier2);
				if (num2 && flag2)
				{
					carry.Phase = 3;
					carry.NextAct = now + 1500;
					carry.StartedAt = now;
				}
				else if (now - carry.StartedAt > 4000)
				{
					CarrySay(carry, "Outfit did not take the test riders. The scene needs Outfit 0.7.283+.");
					EndCarry();
				}
			}
			return;
		}
		if (carry.Phase == 3)
		{
			if (now - carry.NextAct >= 0)
			{
				if (Bridges.HeldByHostage(carry.Captive) || N.IsHogtied(carry.Captive))
				{
					carry.Captured = true;
					carry.Phase = 4;
					carry.NextAct = now + 500;
				}
				else if (now - carry.StartedAt > 20000)
				{
					CarrySay(carry, "Could not capture him, so nobody can take him to camp.");
					EndCarry();
				}
			}
			return;
		}
		if (carry.Phase == 4 && !carry.Pressed)
		{
			if (now - carry.NextAct < 0)
			{
				return;
			}
			carry.EscortKeep = Bridges.EscortIds();
			if (!Bridges.TryGoCamp(out var err))
			{
				CarrySay(carry, err ?? "Go back to camp did not start.");
				EndCarry();
				return;
			}
			carry.Pressed = true;
			carry.StartedAt = now;
			carry.Key = "";
			Log.Info("[CARRY] GoCampPressed ped=" + carry.Captive);
		}
		CarryCore.Snap snap = Bridges.LiveCarry();
		snap.Pressed = carry.Pressed;
		if (snap.Jobs != null)
		{
			foreach (CarryCore.Job job in snap.Jobs)
			{
				if (job.Cargo == carry.Captive || CarryCore.IsLoad(job.Kind))
				{
					carry.StartedRun = true;
					break;
				}
			}
		}
		string msg = CarryCore.Format(snap);
		string text6 = CarryCore.StatusKey(snap);
		if (text6 != carry.Key)
		{
			carry.Key = text6;
			CarrySay(carry, msg);
		}
		if (carry.StartedRun && snap.Jobs != null)
		{
			foreach (CarryCore.Job job2 in snap.Jobs)
			{
				if (job2.Cargo == carry.Captive || CarryCore.IsLoad(job2.Kind))
				{
					string who = (string.IsNullOrEmpty(job2.Who) ? "Your man" : job2.Who);
					string what = (string.IsNullOrEmpty(job2.CargoName) ? CarryCore.KindWord(job2.Kind) : (job2.CargoName + " (" + CarryCore.KindWord(job2.Kind) + ")"));
					CarrySay(carry, CarryCore.PassCarry(who, what));
					carry.StartedRun = true;
					EndCarry();
					return;
				}
			}
		}
		if (!carry.TimedOut && carry.Pressed && now - carry.StartedAt > 180000)
		{
			carry.TimedOut = true;
			CarrySay(carry, (string.IsNullOrEmpty(carry.Last) ? CarryCore.Waiting() : carry.Last) + " timeout");
			EndCarry();
		}
	}

	private void EndCpr()
	{
		if (_cpr != null)
		{
			TryDropHealRider(_cpr.Helper);
			TryDropHealRider(_cpr.Patient);
		}
		_cpr = null;
	}

	private string StartCpr(string rowId)
	{
		if (!CprCore.Enabled)
		{
			return "Crew CPR is off (TestBench.ini CprSims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("cpr", legacy: false);
		if (_jobs.Count + CprCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		if (!Bridges.OutfitUp)
		{
			return CprCore.NoOutfit();
		}
		if (!Bridges.WoundsUp)
		{
			return CprCore.NoWounds();
		}
		if (!Bridges.LiveCpr().CprOn)
		{
			return CprCore.Off();
		}
		_cpr = new CprScene
		{
			RowId = rowId,
			Phase = 0,
			StartedAt = Now
		};
		CprCore.Place("helper", out var dist, out var side);
		Queue("healer", 1, dist, rowId, side, exact: true);
		CprCore.Place("patient", out dist, out side);
		Queue("hurtcrew", 1, dist, rowId, side, exact: true);
		CprSay(_cpr, CprCore.StartNote());
		Log.Info("[CPR] begin crewcpr");
		return CprCore.WatchIntro();
	}

	private void NoteCprPed(string role, int ped)
	{
		if (_cpr != null && N.Alive(ped))
		{
			if (role == "healer")
			{
				_cpr.Helper = ped;
			}
			else if (role == "hurtcrew")
			{
				_cpr.Patient = ped;
			}
		}
	}

	private void CprSay(CprScene s, string msg)
	{
		if (s != null && !(msg == s.Last))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[CPR] " + msg);
		}
	}

	private void CprTick(int now)
	{
		CprScene cpr = _cpr;
		if (cpr == null)
		{
			return;
		}
		if (cpr.Phase == 0)
		{
			if (cpr.Helper != 0 && cpr.Patient != 0 && _job == null && _jobs.Count <= 0)
			{
				if (!N.Alive(cpr.Helper) || !N.Alive(cpr.Patient))
				{
					Log.Info("[CPR] spawn did not leave two living men - aborted");
					EndCpr();
				}
				else
				{
					cpr.Phase = 1;
					cpr.NextAct = now + 500;
				}
			}
			return;
		}
		if (!N.Exists(cpr.Helper) || N.IsDead(cpr.Helper))
		{
			CprSay(cpr, "The helper is gone - the scene stops. A downed body is never written to.");
			EndCpr();
			return;
		}
		if (!N.Exists(cpr.Patient))
		{
			CprSay(cpr, "The patient is gone - this run is over (a body is never touched).");
			EndCpr();
			return;
		}
		string text = Bridges.BodyState(cpr.Patient);
		string text2 = Bridges.Revivable(cpr.Patient);
		if (CprCore.IsDeadFinal(text) || CprCore.IsDeadFinal(text2) || N.IsDead(cpr.Patient))
		{
			CprSay(cpr, CprCore.DeadFinal());
			EndCpr();
			return;
		}
		if (CprCore.NeedsCpr(text) || CprCore.NeedsCpr(text2) || (!string.IsNullOrEmpty(text) && text != "awake") || N.IsRagdoll(cpr.Patient))
		{
			cpr.HandsOff = true;
		}
		if (cpr.Phase == 1)
		{
			if (now - cpr.NextAct >= 0)
			{
				string text3 = Bridges.RideTemp(cpr.Helper, "Test helper");
				string text4 = Bridges.RideTemp(cpr.Patient, "Test patient");
				Log.Info("[CPR] RideTemp helper=" + cpr.Helper + " -> " + text3 + " patient=" + cpr.Patient + " -> " + text4);
				cpr.Attached = true;
				cpr.Phase = 2;
				cpr.StartedAt = now;
				cpr.NextAct = now + 500;
			}
			return;
		}
		if (cpr.Phase == 2)
		{
			if (now - cpr.NextAct >= 0)
			{
				bool num = Bridges.IsMember(cpr.Helper);
				bool flag = Bridges.IsMember(cpr.Patient);
				if (num && flag)
				{
					cpr.Phase = 3;
					cpr.NextAct = now;
					cpr.StartedAt = now;
				}
				else if (now - cpr.StartedAt > 4000)
				{
					CprSay(cpr, "Outfit did not take the test riders. The scene needs Outfit 0.7.283+.");
					EndCpr();
				}
			}
			return;
		}
		if (cpr.Phase == 3 && !cpr.HandsOff && !cpr.WoundTried)
		{
			if (now - cpr.NextAct < 0)
			{
				return;
			}
			if (SimCore.MayWound(exists: true, dead: false, text, N.IsHogtied(cpr.Patient), N.IsAttached(cpr.Patient), Bridges.HeldByHostage(cpr.Patient), N.IsRagdoll(cpr.Patient)))
			{
				Log.Info("[CPR] standing wound Concussion@Head -> " + Bridges.WoundsCmd("wound", cpr.Patient, "Concussion@Head"));
				cpr.WoundsGiven++;
			}
			cpr.WoundTried = true;
			cpr.Phase = 4;
			cpr.StartedAt = now;
			cpr.Key = "";
			if (cpr.HandsOff)
			{
				CprSay(cpr, CprCore.HandsOff());
			}
			else
			{
				CprSay(cpr, CprCore.StillUp());
			}
		}
		if (cpr.HandsOff && cpr.Phase < 4)
		{
			cpr.Phase = 4;
			cpr.StartedAt = now;
			cpr.Key = "";
		}
		CprCore.Snap snap = Bridges.LiveCpr();
		snap.Revivable = text2;
		string msg = CprCore.Format(snap, cpr.HandsOff, text);
		string text5 = CprCore.StatusKey(snap, cpr.HandsOff, text);
		if (text5 != cpr.Key)
		{
			cpr.Key = text5;
			CprSay(cpr, msg);
		}
		if (snap.Jobs != null)
		{
			foreach (CprCore.Job job in snap.Jobs)
			{
				if (job.Patient == cpr.Patient || job.Helper == cpr.Helper)
				{
					cpr.StartedRun = true;
					string helper = (string.IsNullOrEmpty(job.HelperName) ? "Your man" : job.HelperName);
					string patient = (string.IsNullOrEmpty(job.PatientName) ? "your man" : job.PatientName);
					if (job.Asked)
					{
						CprSay(cpr, CprCore.PassBack(helper, patient));
						EndCpr();
						return;
					}
					CprSay(cpr, CprCore.PassStart(helper, patient, string.IsNullOrEmpty(job.Pulse) ? "CPR" : job.Pulse));
					break;
				}
			}
		}
		if (!cpr.TimedOut && cpr.Phase >= 4 && now - cpr.StartedAt > 120000)
		{
			cpr.TimedOut = true;
			CprSay(cpr, (string.IsNullOrEmpty(cpr.Last) ? CprCore.Waiting() : cpr.Last) + " timeout");
			EndCpr();
		}
	}

	private string StartXchg()
	{
		if (!XchgCore.Enabled)
		{
			return "Hostage-for-my-guys is off (TestBench.ini ExchangeSims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		if (_sim != null)
		{
			EndSim();
		}
		ClearEarlierSpawns("swapguys", legacy: false);
		XchgCore.Snap snap = Bridges.LiveExchange();
		bool goingToCamp = false;
		if (XchgCore.HasPair(snap) && snap.CampSet)
		{
			float x;
			float y;
			float z;
			bool num = Bridges.LiveCamp(out x, out y, out z);
			float num2 = 9999f;
			if (num)
			{
				try
				{
					Vector3 vector = N.Coords(N.PlayerPed());
					float num3 = vector.X - x;
					float num4 = vector.Y - y;
					num2 = (float)Math.Sqrt(num3 * num3 + num4 * num4);
				}
				catch
				{
				}
			}
			if (num2 > 30f)
			{
				goingToCamp = true;
				string text = Teleport("camp");
				Log.Info("[XCHG] teleport camp: " + text);
			}
		}
		string text2 = XchgCore.Format(snap, goingToCamp);
		Log.Info("[XCHG] " + text2);
		return text2;
	}

	private string StartGap()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (Row item in Rows.All)
		{
			if (item != null && !string.IsNullOrEmpty(item.Id))
			{
				hashSet.Add(item.Id);
			}
		}
		string text = GapCore.Format(hashSet);
		Log.Info("[GAP] " + text);
		return text;
	}

	private void EndTieAll()
	{
		_tieall = null;
	}

	private string StartTieAll(string rowId)
	{
		if (!TieAllCore.Enabled)
		{
			return "Tie-them-all is off (TestBench.ini TieAllSims=false).";
		}
		if (_cpr != null)
		{
			EndCpr();
		}
		if (_carry != null)
		{
			EndCarry();
		}
		if (_lead != null)
		{
			EndLead();
		}
		if (_heal != null)
		{
			EndHeal();
		}
		if (_hold != null)
		{
			EndHold();
		}
		if (_sim != null)
		{
			EndSim();
		}
		if (_tieall != null)
		{
			EndTieAll();
		}
		ClearEarlierSpawns("tieall", legacy: false);
		if (_jobs.Count + TieAllCore.Jobs() > 5)
		{
			return "Busy - wait for the last spawn.";
		}
		_tieall = new TieAllScene
		{
			RowId = rowId,
			Phase = 0
		};
		SimCore.Place("tie", "crew", out var dist, out var sideDeg);
		Queue("crew", 1, dist, rowId, sideDeg, exact: true);
		SimCore.Place("tie", "crew", out dist, out sideDeg);
		Queue("crew", 2, dist + 3f, rowId, sideDeg + 2f, exact: true);
		SimCore.Place("tie", "planted", out dist, out sideDeg);
		Queue("planted", 1, dist, rowId, sideDeg, exact: true);
		SimCore.Place("threat", "threat", out dist, out sideDeg);
		Queue("planted", 2, dist, rowId, sideDeg, exact: true);
		Log.Info("[TIEALL] start row=" + rowId + " Outfit=" + Bridges.OutfitUp + " Hostage=" + Bridges.HostageUp + " SpawnArmed=" + SpawnCore.Armed);
		string text = ((!Bridges.OutfitUp) ? " Need Outfit 0.7.339+ for the order hook." : "");
		return "Spawning the " + TieAllCore.StartNote() + " scene..." + text;
	}

	private void NoteTieAllPed(string role, int ped)
	{
		if (_tieall != null && N.Alive(ped))
		{
			if (role == "crew" && !_tieall.Crew.Contains(ped))
			{
				_tieall.Crew.Add(ped);
			}
			else if ((role == "planted" || role == "threat") && !_tieall.Enemy.Contains(ped))
			{
				_tieall.Enemy.Add(ped);
			}
		}
	}

	private void TieAllSay(TieAllScene s, string msg)
	{
		if (!(s.Last == msg))
		{
			s.Last = msg;
			Status(msg);
			Log.Info("[TIEALL] " + msg);
		}
	}

	private void TieAllTick(int now)
	{
		TieAllScene tieall = _tieall;
		if (tieall == null)
		{
			return;
		}
		if (tieall.Phase == 0)
		{
			if (tieall.Crew.Count < 2 || tieall.Enemy.Count < 2)
			{
				return;
			}
			tieall.Phase = 1;
			tieall.StartedAt = now;
			int pl = N.PlayerPed();
			foreach (int item in tieall.Enemy)
			{
				PlantEnemy(item);
			}
			foreach (int item2 in tieall.Crew)
			{
				string text = Bridges.RideTemp(item2, "Test rider");
				Log.Info("[TIEALL] RideTemp ped=" + item2 + " -> " + text);
			}
			_crewGroupsAt = 0;
			RelinkFoes(pl);
			for (int i = 0; i < tieall.Crew.Count && i < tieall.Enemy.Count; i++)
			{
				if (N.Alive(tieall.Crew[i]) && N.Alive(tieall.Enemy[i]))
				{
					N.CombatPed(tieall.Crew[i], tieall.Enemy[i]);
				}
			}
			Status(TieAllCore.WatchIntro());
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag = false;
		foreach (int item3 in tieall.Enemy)
		{
			if (!N.Exists(item3) || N.IsDead(item3))
			{
				num3++;
				continue;
			}
			num++;
			bool flag2 = N.IsHogtied(item3);
			if (flag2)
			{
				num2++;
			}
			string text2 = Bridges.BodyState(item3);
			bool flag3 = N.IsRagdoll(item3) || (text2 != "" && text2 != "awake");
			bool num5 = Bridges.HeldByHostage(item3);
			GritCore.Snap snap = Bridges.LiveGrit(item3);
			if (num5 || flag2 || (snap.HasEval && snap.Gives) || flag3)
			{
				num4++;
				flag = true;
			}
		}
		if (flag && tieall.ReadyAt == 0)
		{
			tieall.ReadyAt = now;
		}
		if (!tieall.HookFired && TieAllCore.ReadyForHook(flag, (tieall.ReadyAt != 0) ? (now - tieall.ReadyAt) : 0))
		{
			string text3 = Bridges.FireTieAll();
			tieall.HookFired = true;
			tieall.HookAt = now;
			tieall.HookOk = text3 == "ok";
			tieall.HookWhy = text3;
			Log.Info("[TIEALL] fired Outfit order -> " + text3);
			TieAllSay(tieall, tieall.HookOk ? "Order sent. Watching for a crew hogtie on every living man." : TieAllCore.FailHook(text3));
			if (!tieall.HookOk)
			{
				EndTieAll();
				return;
			}
		}
		TieAllCore.Snap s = new TieAllCore.Snap
		{
			Living = num,
			Hogtied = num2,
			Dead = num3,
			DownOrHeld = num4,
			HookFired = tieall.HookFired,
			HookOk = tieall.HookOk,
			HookWhy = tieall.HookWhy
		};
		string text4 = TieAllCore.Judge(s);
		if (text4 != null)
		{
			if (text4.IndexOf("[TIEALL]", StringComparison.Ordinal) >= 0)
			{
				Log.Info(text4);
			}
			TieAllSay(tieall, text4);
			if (text4.StartsWith("PASS:") || text4.StartsWith("FAIL:"))
			{
				EndTieAll();
				return;
			}
		}
		if (now - tieall.StartedAt > 90000 && tieall.Last != "timeout")
		{
			string text5 = TieAllCore.TimeoutText(s);
			Log.Info(text5);
			TieAllSay(tieall, text5);
			tieall.Last = "timeout";
			EndTieAll();
		}
	}
}
