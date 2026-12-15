using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using HostageMod.Api;
using KathetoDiag;
using RDR2;
using RDR2.Math;
using RDR2.Native;
using RDR2.UI;

namespace HostageMod;

internal sealed partial class HoldUp
{
	private sealed class AssessSt
	{
		public int Start;

		public int PauseMs;

		public int Target;

		public int Health0;

		public bool CoverTried;

		public bool Stepped;

		public bool Looked;

		public bool Flip;
	}

	private sealed class EvRun
	{
		public string Id;

		public int Start;

		public int ModelIdx;

		public int DeadlineAt;

		public int Made;

		public int Want;

		public uint Model;

		public bool Loaded;

		public readonly List<int> Men = new List<int>();

		public bool Ready;

		public int VisDueAt;

		public bool VisDone;

		public readonly List<uint> OutfitBefore = new List<uint>();

		public readonly List<bool> VarCalled = new List<bool>();
	}

	private sealed class GritCache
	{
		public int At;

		public bool Gives;

		public int Grit;

		public string Why;
	}

	internal enum PedClass
	{
		Civilian,
		Armed,
		Enemy,
		Lawman,
		Friendly
	}

	private sealed class Session
	{
		public int Ped;

		public PedClass Class;

		public uint RelGroup;

		public string Temper;

		public float BaseMs;

		public float RemainingMs;

		public bool Demanded;

		public bool Frozen;

		public bool Refused;

		public bool InCombat;

		public bool HeadAim;

		public bool FreshKill;

		public bool Melee;

		public int Allies;

		public int UnarmedMates;

		public int CrewNear;

		public int HealthyAllies = -1;

		public string Personality;

		public string SurroundWho;

		public int Courage;

		public int LastAimedAt;

		public int StartedAt;

		public int RefuseMs;

		public int LastHintAt;

		public float HealthFrac = 1f;

		public float Dist;

		public bool WeaponInHand;

		public int OddsMine = -1;

		public int OddsHis = -1;

		public int OddsAt;

		public bool UnarmedGun;

		public string LastState;

		public NemInfo Nem = new NemInfo();

		public float NemFactor = 1f;

		public bool CourageUsed = true;

		public bool Behind;

		public bool Facing;

		public float Angle;

		public bool SureSurrender;

		public float DrawChance;

		public int DrawAt;

		public int PendingDrawMs;

		public int ReactAt;

		public int DismountTries;
	}

	private sealed class Mem
	{
		public float RemainingFrac;

		public int At;
	}

	private sealed class Sur
	{
		public int LastWalkBlock;

		public StayPutCore.State Stay = new StayPutCore.State();

		public int StayTestAt;

		public int StayKickAt;

		public bool StayKicked;

		public bool StayJudged;

		public Vector3 StayKickFrom;

		public int LastPlantAt;

		public int At;

		public int LastNear;

		public int Breaks;

		public bool AnimMode;

		public int LastRelock;

		public int DownSince;

		public int ShoveUntil;

		public int ShoveStartAt;

		public Vector3 ShoveFrom;

		public bool WalkIn;

		public int NextStandTry;

		public int StandTries;

		public bool HurtLogged;

		public int AnimLostSince;

		public int EnterUntil;

		public int KeepMs;

		public int LapseSkipLogAt;

		public int LastAimedAt;

		public bool Warned;

		public string Name;

		public bool Entering;

		public bool Kneeling;

		public int KneelLostSince;

		public bool InjuredHold;

		public bool LieStill;

		public int StoodUpAt;

		public int StayNextAt;

		public int StayCount;

		public int StayLogAt;

		public int PoseBadSince;

		public int PoseFixAt;

		public bool LapseLogged;

		public bool DownCaptive;

		public int DownCapAt;

		public int DownCapUpSince;

		public int DownCapLogAt;

		public int RearmSince;
	}

	private sealed class NPedOps : CarryRelease.IPedOps
	{
		public void BlockEvents(int ped, bool on)
		{
			N.BlockEvents(ped, on);
		}

		public void KeepTask(int ped, bool on)
		{
			N.KeepTask(ped, on);
		}

		public void CombatAttr(int ped, int attr, bool on)
		{
			N.CombatAttr(ped, attr, on);
		}

		public void SetFlag(int ped, int flag, bool on)
		{
			N.SetPedConfigFlag(ped, flag, on);
		}

		public bool GetFlag(int ped, int flag)
		{
			return N.GetPedConfigFlag(ped, flag);
		}

		public void FleeAttributesOff(int ped)
		{
			N.FleeAttributesOff(ped);
		}
	}

	private sealed class Qual
	{
		public bool Ok;

		public int Shock;

		public float Loss;

		public bool CantStand;

		public bool Down;

		public bool Writhe;

		public bool Crawl;

		public bool GunArm;

		public bool Ground;

		public string Why = "";

		public int At;
	}

	private sealed class PersRec
	{
		public uint Model;

		public int Roll;

		public int FleeRoll;

		public string Kind;

		public string Seed;
	}

	internal sealed class FleeSt
	{
		public int Start;

		public int FleeMs;

		public int Health0;

		public int Reissues;

		public int From;

		public int Target;

		public bool CancelOnHit;

		public float CancelNearM;

		public string Kind;

		public string Reason;

		public int Roll = -1;

		public float Dist0;
	}

	private struct UbDec
	{
		public int Phase;

		public UnarmedWeightsCore.Beh B;

		public int At;
	}

	private readonly Dictionary<int, AnimLogCore.PedState> _alStates = new Dictionary<int, AnimLogCore.PedState>();

	private readonly AnimLogCore.Rate _alRate = new AnimLogCore.Rate();

	private readonly List<int> _alOrder = new List<int>();

	private readonly HashSet<int> _alNear = new HashSet<int>();

	private readonly string[] _alDicts = AnimLogCore.Dicts();

	private int _alAt;

	private int _alScanAt;

	private int _alRound;

	private int _alCostAt;

	private int _alDropLogAt;

	private bool _alStarted;

	private readonly Dictionary<int, AssessSt> _as = new Dictionary<int, AssessSt>();

	private readonly Dictionary<int, int> _asCool = new Dictionary<int, int>();

	private int _asAt;

	private readonly Random _asRng = new Random();

	private const ulong NSeekCoverFromPed = 9571041169460368164uL;

	private const ulong NIsPedInCover = 6980527097275419528uL;

	private const ulong NIsPedGoingIntoCover = 11485828064771152597uL;

	private readonly Dictionary<int, string> _cdLastWhy = new Dictionary<int, string>();

	private int _chAt;

	private readonly Dictionary<int, int> _chNextRoll = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _chBy = new Dictionary<int, int>();

	private readonly List<int> _chCrew = new List<int>();

	private Func<int, bool> _chIsMember;

	private Func<int, string> _chNameOf;

	private int _chBusAt = int.MinValue;

	private readonly Random _chRng = new Random();

	private const ulong NSetGroup = 14414461841627274642uL;

	private readonly Dictionary<int, int> _chFirstSeen = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _chCrewReady = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _chHeldSince = new Dictionary<int, int>();

	private readonly Dictionary<int, string> _chLastWhy = new Dictionary<int, string>();

	private readonly HashSet<int> _chLaw = new HashSet<int>();

	private Func<int> _chMode;

	private int _chModeAt;

	private bool _chModeLogged;

	private bool _chLastAccepting = true;

	private readonly Dictionary<int, int> _chUnwatchedSince = new Dictionary<int, int>();

	private readonly Dictionary<int, uint> _chRel = new Dictionary<int, uint>();

	private readonly Dictionary<int, string> _chWatchLog = new Dictionary<int, string>();

	private readonly HashSet<int> _chRunning = new HashSet<int>();

	private int _do0137At;

	private EvRun _ev;

	private int _evAt;

	private int _evNextRoll;

	private int _evCoolUntil;

	private int _evLastFight = int.MinValue;

	private int _evCrowd;

	private bool _evLawFight;

	private uint _evGroup;

	private readonly Random _evRng = new Random();

	private Func<float[]> _evCampBus;

	private readonly Dictionary<int, int> _evMenAt = new Dictionary<int, int>();

	private readonly Dictionary<int, GritCache> _grit = new Dictionary<int, GritCache>();

	private readonly Dictionary<int, string> _gritLogged = new Dictionary<int, string>();

	private readonly GritLogCore.Limiter _glLim = new GritLogCore.Limiter();

	private int _exclSeen;

	private int _exclAllySeen;

	private readonly HostageScript _s;

	private Session _cur;

	private readonly Dictionary<int, Mem> _mem = new Dictionary<int, Mem>();

	private readonly Dictionary<int, int> _refusedUntil = new Dictionary<int, int>();

	private readonly Dictionary<int, Sur> _surrendered = new Dictionary<int, Sur>();

	private readonly Dictionary<int, int> _deadSeen = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _noHintUntil = new Dictionary<int, int>();

	private readonly HashSet<uint> _law = new HashSet<uint>();

	private readonly HashSet<uint> _civ = new HashSet<uint>();

	private uint _eCtrl;

	private int _lastFrame;

	private int _nextAcquire;

	private int _nextScan;

	private int _nextMaint;

	private int _lastAimed;

	private int _lastAimLog = -1;

	private int _gateUntilRelease;

	private bool _waitERelease;

	private int _courageIdx = 4;

	private readonly HashSet<uint> _notAWeapon = new HashSet<uint>();

	private uint _lastHeldLog = 1u;

	private TextElement _text;

	private static Func<int, bool> _outfitCaptive;

	private static int _outfitCaptiveAt;

	private readonly Dictionary<int, int> _apiReleasedAt = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _busyUntil = new Dictionary<int, int>();

	private readonly Dictionary<int, bool[]> _origOff = new Dictionary<int, bool[]>();

	private readonly HashSet<int> _endDown = new HashSet<int>();

	private static readonly NPedOps PedOps = new NPedOps();

	private static readonly Random _rng = new Random();

	private uint _robCtrl;

	private int _animPed;

	private int _animUntil;

	private static readonly string[] _handsUpLines = new string[3] { "HANDS_UP", "STOP_THAT", "WITNESS_WARNING_SHOT" };

	private const string ArrestDict = "mech_busted@arrest";

	private const string ArrestClip = "hands_up_transition";

	private const string UnapprovedDict = "mech_busted@unapproved";

	private const string EnterClip = "idle_2_hands_up";

	private const int AnimLostGraceMs = 400;

	private readonly HashSet<int> _cdQuiet = new HashSet<int>();

	private readonly Dictionary<int, int> _rearmUntil = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _sgNext = new Dictionary<int, int>();

	private readonly Dictionary<int, Qual> _ihQual = new Dictionary<int, Qual>();

	private readonly Dictionary<int, int> _ihNextRoll = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _ihFakeUntil = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _ihMoraleUntil = new Dictionary<int, int>();

	private readonly Random _ihRng = new Random();

	private int _ihAllyScanAt;

	private readonly List<(int ped, uint grp, Vector3 pos, bool armed)> _ihAllies = new List<(int, uint, Vector3, bool)>();

	private readonly Dictionary<int, PersRec> _pers = new Dictionary<int, PersRec>();

	private int _persCleanAt;

	private readonly HashSet<int> _persStubLogged = new HashSet<int>();

	internal readonly Dictionary<int, FleeSt> _fl = new Dictionary<int, FleeSt>();

	private readonly Dictionary<int, int> _flCool = new Dictionary<int, int>();

	private int _flAt;

	private const int FlTickMs = 1000;

	private const int FlMaxReissue = 3;

	private const int FlMaxPerScan = 3;

	private const int FlMaxAtOnce = 6;

	private readonly HashSet<int> _flStayLogged = new HashSet<int>();

	private readonly Dictionary<int, string> _ssLogged = new Dictionary<int, string>();

	private TextElement _ssText;

	private readonly Dictionary<int, int[]> _aimKept0135 = new Dictionary<int, int[]>();

	private readonly Dictionary<int, int> _unSince = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _unRuns = new Dictionary<int, int>();

	private readonly HashSet<int> _unStayLogged = new HashSet<int>();

	private readonly Dictionary<int, int> _ubPhase = new Dictionary<int, int>();

	private readonly Dictionary<int, UbDec> _ubDec = new Dictionary<int, UbDec>();

	private Config Cfg => _s.Cfg;

	internal int CurrentTarget
	{
		get
		{
			if (_cur == null)
			{
				return 0;
			}
			return _cur.Ped;
		}
	}

	internal int HandsUpTarget
	{
		get
		{
			if (_cur == null || _cur.Refused || _lastAimed != _cur.Ped)
			{
				return 0;
			}
			return _cur.Ped;
		}
	}

	private static int[] SuppressFlagsOn => CarryRelease.SuppressFlagsOn;

	private static int[] SuppressFlagsOff => CarryRelease.SuppressFlagsOff;

	internal int DiagLastAimed => _lastAimed;

	internal int DiagSurCount => _surrendered.Count;

	internal void AnimLogTick(int now)
	{
		if (!AnimLogCore.Enabled || now - _alAt < AnimLogCore.IntervalMs)
		{
			return;
		}
		_alAt = now;
		long t0 = Stopwatch.GetTimestamp();
		try
		{
			AnimLogRound(now);
		}
		catch (Exception ex)
		{
			Log.Dbg("[ANIMLOG] round: " + ex.Message);
		}
		long d = Stopwatch.GetTimestamp() - t0;
		AnimLogCore.CostTicks += d;
		if (d > AnimLogCore.WorstTicks)
		{
			AnimLogCore.WorstTicks = d;
		}
		AnimLogCore.Rounds++;
		if (!_alStarted)
		{
			_alStarted = true;
			_alCostAt = now;
			Log.Info("[ANIMLOG] on: " + AnimLogCore.Candidates.Length + " candidate clips in " + _alDicts.Length + " dictionaries, probe every " + AnimLogCore.IntervalMs + " ms, scan " + (AnimLogCore.ScanNear ? ("on (" + AnimLogCore.ScanM.ToString("0") + " m / " + AnimLogCore.ScanMs + " ms)") : "off") + ", max " + AnimLogCore.MaxPerMinute + " lines/min. Read-only.");
		}
		else if (AnimLogCore.Probes > 0 && now - _alCostAt >= 120000)
		{
			_alCostAt = now;
			string cl = AnimLogCore.CostLine(Stopwatch.Frequency);
			if (cl != null)
			{
				Log.Info(cl);
			}
		}
	}

	private void AnimLogRound(int now)
	{
		int pl = N.PlayerPed();
		if (pl == 0)
		{
			return;
		}
		List<int> ids = new List<int>(24);
		foreach (int j in _surrendered.Keys)
		{
			if (ids.Count >= 24)
			{
				break;
			}
			if (!ids.Contains(j))
			{
				ids.Add(j);
			}
		}
		try
		{
			foreach (Hostage h in _s.List)
			{
				if (ids.Count < 24)
				{
					if (h != null && !h.Finished && h.Ped != 0 && !ids.Contains(h.Ped))
					{
						ids.Add(h.Ped);
					}
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		int aimed = ((_cur != null) ? _cur.Ped : 0);
		if (aimed != 0 && ids.Count < 24 && !ids.Contains(aimed))
		{
			ids.Add(aimed);
		}
		if (AnimLogCore.ScanNear)
		{
			if (now - _alScanAt >= AnimLogCore.ScanMs)
			{
				_alScanAt = now;
				AnimLogScan(pl);
			}
			foreach (int e2 in _alNear)
			{
				if (ids.Count >= 24)
				{
					break;
				}
				if (!ids.Contains(e2))
				{
					ids.Add(e2);
				}
			}
		}
		if (ids.Count == 0)
		{
			if (_alStates.Count > 0)
			{
				AnimLogPrune(now);
			}
			return;
		}
		int k = Math.Min(3, ids.Count);
		for (int i = 0; i < k; i++)
		{
			int e = ids[(_alRound + i) % ids.Count];
			try
			{
				AnimLogProbe(e, pl, now, aimed);
			}
			catch (Exception ex)
			{
				Log.Dbg("[ANIMLOG] probe ped=" + e + ": " + ex.Message);
			}
		}
		_alRound = (_alRound + k) % Math.Max(1, ids.Count);
		AnimLogPrune(now);
	}

	private void AnimLogScan(int pl)
	{
		_alNear.Clear();
		Vector3 pp = N.Coords(pl);
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped p in allPeds)
		{
			if (p == null)
			{
				continue;
			}
			int e = p.Handle;
			if (e == 0 || e == pl || !N.Exists(e) || N.IsDead(e) || !N.IsHuman(e) || Dist(N.Coords(e), pp) > AnimLogCore.ScanM)
			{
				continue;
			}
			bool gate = false;
			try
			{
				gate = N.TaskStatus(e, 17503999823725459728uL) != 7 || N.IsHogtied(e) || N.IsCuffed(e);
			}
			catch
			{
			}
			if (gate)
			{
				_alNear.Add(e);
				if (_alNear.Count >= 24)
				{
					break;
				}
			}
		}
	}

	private void AnimLogProbe(int e, int pl, int now, int aimed)
	{
		if (!N.Exists(e))
		{
			return;
		}
		AnimLogCore.Probes++;
		List<string> playing = new List<string>();
		List<string> loaded = new List<string>();
		string curDict = null;
		bool curLoaded = false;
		string[][] candidates = AnimLogCore.Candidates;
		foreach (string[] c in candidates)
		{
			if (c[0] != curDict)
			{
				curDict = c[0];
				curLoaded = false;
				try
				{
					curLoaded = N.AnimDictLoaded(curDict);
				}
				catch
				{
				}
				if (curLoaded)
				{
					loaded.Add(curDict);
				}
			}
			if (!AnimLogCore.RequireLoaded || curLoaded)
			{
				bool yes = false;
				try
				{
					yes = N.IsPlayingAnim(e, c[0], c[1]);
				}
				catch
				{
				}
				if (yes)
				{
					playing.Add(c[0] + "/" + c[1]);
				}
			}
		}
		int hu = N.TaskStatus(e, 17503999823725459728uL);
		int pa = N.TaskStatus(e, 16881741240819145620uL);
		int hg = N.TaskStatus(e, 4804324860836235237uL);
		bool hogtied = false;
		bool cuffed = false;
		int scen = -1;
		try
		{
			hogtied = N.IsHogtied(e);
		}
		catch
		{
		}
		try
		{
			cuffed = N.IsCuffed(e);
		}
		catch
		{
		}
		try
		{
			scen = (Function.Call<bool>(6317224474499895619uL, new InputArgument[1] { e }) ? 1 : 0);
		}
		catch
		{
		}
		string sig = AnimLogCore.Signature(playing, hu, pa, hg, hogtied, cuffed, scen);
		if (!_alStates.TryGetValue(e, out var st))
		{
			st = new AnimLogCore.PedState();
			_alStates[e] = st;
		}
		st.LastSeen = now;
		if (!AnimLogCore.Observe(st, sig))
		{
			return;
		}
		if (!AnimLogCore.Allow(_alRate, now, AnimLogCore.MaxPerMinute))
		{
			if (now - _alDropLogAt >= 60000)
			{
				_alDropLogAt = now;
				Log.Info("[ANIMLOG] rate limit: " + _alRate.Dropped + " line(s) held back this minute (max " + AnimLogCore.MaxPerMinute + "/min)");
			}
			st.Logged = null;
			st.Lines = Math.Max(0, st.Lines - 1);
			return;
		}
		string name = null;
		Sur sur;
		bool inList = _surrendered.TryGetValue(e, out sur);
		if (inList && sur != null && !string.IsNullOrEmpty(sur.Name) && sur.Name != "He")
		{
			name = sur.Name;
		}
		if (name == null)
		{
			try
			{
				name = NemesisBridge.NameOf(e);
			}
			catch
			{
			}
		}
		string hs = null;
		try
		{
			Hostage h = _s.Find(e);
			if (h != null)
			{
				hs = h.State.ToString();
			}
		}
		catch
		{
		}
		string state = AnimLogCore.StateLabel(inList, inList && sur != null && sur.Kneeling, inList && sur != null && sur.Entering, inList && sur != null && sur.InjuredHold, inList && sur != null && sur.DownCaptive, hs, e == aimed, _alNear.Contains(e));
		float d = -1f;
		try
		{
			d = Dist(N.Coords(e), N.Coords(pl));
		}
		catch
		{
		}
		Log.Info(AnimLogCore.Line(e, name, state, AnimLogCore.CauseOf(e), playing, hu, pa, hg, hogtied, cuffed, scen, d, loaded, AnimLogCore.RequireLoaded));
	}

	private void AnimLogPrune(int now)
	{
		if (_alStates.Count <= 32)
		{
			return;
		}
		_alOrder.Clear();
		foreach (KeyValuePair<int, AnimLogCore.PedState> kv in _alStates)
		{
			if (now - kv.Value.LastSeen > 60000)
			{
				_alOrder.Add(kv.Key);
			}
		}
		foreach (int i in _alOrder)
		{
			_alStates.Remove(i);
			AnimLogCore.ForgetCause(i);
		}
		_alOrder.Clear();
	}

	internal void AssessTick(int now)
	{
		if (!AssessCore.Enabled || now - _asAt < 500)
		{
			return;
		}
		_asAt = now;
		int pl = N.PlayerPed();
		if (pl == 0 || N.IsDead(pl))
		{
			_as.Clear();
			return;
		}
		Vector3 pp = N.Coords(pl);
		Ped[] all = null;
		List<int> crew = null;
		if (_as.Count > 0)
		{
			foreach (int e2 in new List<int>(_as.Keys))
			{
				AssessSt st2 = _as[e2];
				try
				{
					AssessStep(e2, st2, now, pl, pp, ref all, ref crew);
				}
				catch (Exception ex3)
				{
					_as.Remove(e2);
					_asCool[e2] = now + 60000;
					Log.Info("[ASSESS] ped=" + e2 + " error: " + ex3.Message);
				}
			}
		}
		if (_as.Count >= 3)
		{
			return;
		}
		if (all == null)
		{
			all = World.GetAllPeds();
		}
		if (crew == null)
		{
			crew = AssessCrew(all, pp);
		}
		int costed = 0;
		Ped[] array = all;
		foreach (Ped p in array)
		{
			if (p == null)
			{
				continue;
			}
			int e = p.Handle;
			if (e == 0 || e == pl || _as.ContainsKey(e) || _fl.ContainsKey(e))
			{
				continue;
			}
			if (_as.Count >= 3 || costed >= 3)
			{
				break;
			}
			try
			{
				if ((_asCool.TryGetValue(e, out var cu) && now < cu) || !N.Exists(e) || N.IsDead(e) || !N.IsHuman(e))
				{
					continue;
				}
				Vector3 ec = N.Coords(e);
				float dpl = Dist(ec, pp);
				if (dpl > 45f || !N.HasWeaponInHand(e))
				{
					continue;
				}
				bool hostile = N.IsInCombatWith(e, pl);
				int target = (hostile ? pl : 0);
				if (!hostile)
				{
					foreach (int c in crew)
					{
						if (N.IsInCombatWith(e, c))
						{
							hostile = true;
							target = c;
							break;
						}
					}
				}
				if (!hostile)
				{
					continue;
				}
				uint rel;
				PedClass cls = Classify(e, pl, out rel);
				float near = dpl;
				foreach (int item in crew)
				{
					float dc = Dist(N.Coords(item), ec);
					if (dc < near)
					{
						near = dc;
					}
				}
				string why = AssessCore.WhyNot(enabled: true, exists: true, human: true, dead: false, N.IsPlayerPed(e), _surrendered.ContainsKey(e), _s.Find(e) != null || (_cur != null && _cur.Ped == e), N.IsHogtied(e) || N.IsRagdoll(e) || N.IsPedInWrithe(e) || N.IsIncapacitated(e), N.IsOnMount(e), armed: true, hostile: true, cls == PedClass.Enemy, cooling: false, busy: false, dpl, near);
				int enemies;
				int mine;
				bool flip;
				int oM;
				int oH;
				if (why == "you / crew on top of him" && AssessCore.ArmedOutnumbered && UnarmedWeightsCore.SingleDecision)
				{
					costed++;
					try
					{
						float hp = 1f;
						try
						{
							int mx = N.MaxHealth(e);
							if (mx > 0)
							{
								hp = (float)N.Health(e) / (float)mx;
							}
						}
						catch
						{
						}
						if (hp >= (float)UnarmedWeightsCore.HurtPct / 100f)
						{
							OddsFor(e, rel, pl, dpl <= Cfg.SurroundRangeM, out var sM, out var sH);
							if (AssessCore.BadlyOutnumbered(sH, sM, AssessCore.Ratio))
							{
								_asCool[e] = now + 60000;
								Log.Info("[ASSESS] ped=" + e + " ARMED, surrounded: he " + sH + " v " + sM + " yours, " + near.ToString("0.0") + " m from the nearest of you - no room to step back, weighted choice now");
								AssessFlipDecide(e, pl, now, ec, near, crew);
							}
							else
							{
								_asCool[e] = now + 8000;
							}
						}
					}
					catch (Exception ex2)
					{
						Log.Dbg("assess surrounded: " + ex2.Message);
					}
				}
				else
				{
					if (why != null)
					{
						continue;
					}
					costed++;
					enemies = 1 + CountAllies(e, rel, pl);
					mine = 1 + crew.Count;
					flip = false;
					oM = -1;
					oH = -1;
					// 0.6.151 (Q12/13 20:43 "i got 250 cops on me and they dont shoot"): this check was the wrong way round - it
					// fired when HIS side (him + his allies) was 3x yours, so 7 lawmen v you made every deputy step back and stand
					// around. The rule is: he steps back when YOUR side is 3x his. Kill: [Assess] SideFix=false (old check).
					if (Cfg.AssessSideFix06151 ? AssessCore.BadlyOutnumbered(enemies, mine, AssessCore.Ratio) : AssessCore.Outnumbered(enemies, mine, AssessCore.Ratio))
					{
						goto IL_053a;
					}
					if (AssessCore.ArmedOutnumbered && UnarmedWeightsCore.SingleDecision)
					{
						try
						{
							OddsFor(e, rel, pl, dpl <= Cfg.SurroundRangeM, out oM, out oH);
							flip = AssessCore.BadlyOutnumbered(oH, oM, AssessCore.Ratio);
						}
						catch
						{
							flip = false;
						}
					}
					if (flip)
					{
						goto IL_053a;
					}
					_asCool[e] = now + 8000;
					continue;
				}
				goto end_IL_0198;
				IL_053a:
				int pause = AssessCore.PauseMs(_asRng.Next(100), AssessCore.MinMs, AssessCore.MaxMs);
				AssessSt st = new AssessSt
				{
					Start = now,
					PauseMs = pause,
					Target = target,
					Health0 = N.Health(e),
					Flip = flip
				};
				_as[e] = st;
				Log.Info(flip ? AssessCore.FlipStartLine(e, oH, oM, AssessCore.Ratio, pause, dpl) : AssessCore.StartLine(e, enemies, mine, AssessCore.Ratio, pause, dpl));
				AssessStep(e, st, now, pl, pp, ref all, ref crew);
				end_IL_0198:;
			}
			catch (Exception ex)
			{
				_as.Remove(e);
				Log.Dbg("assess scan: " + ex.Message);
			}
		}
		if (_asCool.Count <= 200)
		{
			return;
		}
		List<int> old = new List<int>();
		foreach (KeyValuePair<int, int> kv in _asCool)
		{
			if (kv.Value < now)
			{
				old.Add(kv.Key);
			}
		}
		foreach (int i in old)
		{
			_asCool.Remove(i);
		}
	}

	private List<int> AssessCrew(Ped[] all, Vector3 pp)
	{
		List<int> i = new List<int>();
		if (_chIsMember == null)
		{
			return i;
		}
		foreach (Ped p in all)
		{
			if (p == null)
			{
				continue;
			}
			int h = p.Handle;
			if (h != 0 && !N.IsDead(h) && !N.IsPlayerPed(h))
			{
				bool j = false;
				try
				{
					j = _chIsMember(h);
				}
				catch
				{
				}
				if (j && Dist(N.Coords(h), pp) <= 60f)
				{
					i.Add(h);
				}
			}
		}
		return i;
	}

	private void AssessStep(int e, AssessSt st, int now, int pl, Vector3 pp, ref Ped[] all, ref List<int> crew)
	{
		int el = now - st.Start;
		if (!N.Exists(e) || N.IsDead(e) || _surrendered.ContainsKey(e) || _s.Find(e) != null || N.IsRagdoll(e) || N.IsHogtied(e))
		{
			_as.Remove(e);
			_asCool[e] = now + 60000;
			Log.Info(AssessCore.EndLine(e, el, "ended early", "gone / down / held / surrendered - nothing restarted"));
			return;
		}
		if (crew == null)
		{
			if (all == null)
			{
				all = World.GetAllPeds();
			}
			crew = AssessCrew(all, pp);
		}
		Vector3 ec = N.Coords(e);
		float near = Dist(ec, pp);
		int nearId = pl;
		foreach (int c in crew)
		{
			float dc = Dist(N.Coords(c), ec);
			if (dc < near)
			{
				near = dc;
				nearId = c;
			}
		}
		bool hurt = N.Health(e) < st.Health0;
		bool coverTaken = false;
		if (st.CoverTried)
		{
			try
			{
				coverTaken = Function.Call<bool>(6980527097275419528uL, new InputArgument[3] { e, false, false }) || Function.Call<bool>(11485828064771152597uL, new InputArgument[1] { e });
			}
			catch
			{
				coverTaken = false;
			}
		}
		string why;
		switch (AssessCore.Next(el, st.PauseMs, st.CoverTried, coverTaken, st.Stepped, hurt, near < 6f, out why))
		{
		case AssessCore.Act.Cover:
			st.CoverTried = true;
			N.ClearTasks(e);
			Function.Call(9571041169460368164uL, e, pl, st.PauseMs + 500, true);
			Log.Info("[ASSESS] ped=" + e + " looks for cover (15 m, from you)");
			break;
		case AssessCore.Act.StepBack:
		{
			st.Stepped = true;
			AssessCore.StepBackPoint(ec.X, ec.Y, N.Coords(nearId).X, N.Coords(nearId).Y, 3.5f, out var px, out var py);
			N.GoStraight(e, new Vector3(px, py, ec.Z), 1f, N.Heading(e), 0.6f);
			Log.Info("[ASSESS] ped=" + e + " no cover took hold - steps back " + 3.5f.ToString("0.0") + " m from the nearest threat and checks around");
			break;
		}
		case AssessCore.Act.Hold:
			if (st.Stepped && !st.Looked && el >= st.PauseMs / 2)
			{
				st.Looked = true;
				try
				{
					N.TurnToFace(e, pl, 700);
					N.LookAt(e, pl, 1200);
					break;
				}
				catch
				{
					break;
				}
			}
			break;
		case AssessCore.Act.Resume:
		{
			_as.Remove(e);
			_asCool[e] = now + 60000;
			N.ClearTasks(e);
			if (st.Flip && !hurt && near >= 6f)
			{
				try
				{
					if (AssessFlipDecide(e, pl, now, ec, near, crew))
					{
						break;
					}
				}
				catch (Exception ex)
				{
					Log.Info("[ASSESS] ped=" + e + " decision error: " + ex.Message);
				}
			}
			int tgt = ((st.Target != 0 && N.Exists(st.Target) && !N.IsDead(st.Target)) ? st.Target : pl);
			N.CombatPed(e, tgt);
			Log.Info(AssessCore.EndLine(e, el, (st.CoverTried && coverTaken) ? "took cover" : (st.Stepped ? "stepped back" : "paused"), why));
			break;
		}
		}
	}

	private bool CrewDrop0105(int e, int crew, float dist, int pl, int now)
	{
		if (!CrewDropCore.Enabled || !CrewDropCore.InRange(dist))
		{
			return false;
		}
		if (ReArmCooling(e, now))
		{
			return false;
		}
		bool mem = false;
		try
		{
			mem = _chIsMember(e);
		}
		catch
		{
		}
		uint rel;
		PedClass cls = Classify(e, pl, out rel);
		string bs;
		bool wout = HostageScript.WoundsOut(e, out bs);
		Qual q = (wout ? null : Qualify(e, now));
		bool armed = false;
		try
		{
			uint w = N.CurrentWeapon(e);
			armed = N.HasWeaponInHand(e) || (w != 0 && w != 2725352035u);
		}
		catch
		{
		}
		bool downed = q != null && CrewDropCore.Downed(q.Writhe, q.CantStand, q.Crawl);
		bool outnumbered = false;
		int mine135 = 0;
		int his135 = 0;
		if (DownedGivesUpRule.Enabled && q != null && q.CantStand && armed)
		{
			try
			{
				Vector3 ec = N.Coords(e);
				mine135 = 1;
				foreach (int c0 in _chCrew)
				{
					try
					{
						if (N.Exists(c0) && !N.IsDead(c0) && Dist(N.Coords(c0), ec) <= 30f)
						{
							mine135++;
						}
					}
					catch
					{
					}
				}
				his135 = 1 + CountAllies(e, rel, pl);
				outnumbered = DownedGivesUpRule.Applies(enabled: true, q.CantStand, armed, mine135, his135);
			}
			catch
			{
			}
		}
		string why = CrewDropCore.Block(enabled: true, accepting: true, dist, crewGunInHand: true, N.Exists(e), N.IsHuman(e), N.IsDead(e), N.IsPlayerPed(e), mem, cls == PedClass.Lawman && !CrewHoldUpCore.LawTie, N.IsOnMount(e), N.IsHogtied(e) || N.IsBeingHogtied(e), wout, _s.Find(e) != null, _surrendered.ContainsKey(e), KatHold.IsStory(e), IsOutfitCaptive(e), N.IsPlayerCarryingOrPickingUp(e, pl), cls == PedClass.Friendly, hostile: true, armed, (q?.Ok ?? false) || outnumbered, downed);
		if (why != null)
		{
			if ((downed || wout) && (!_cdLastWhy.TryGetValue(e, out var lw) || lw != why))
			{
				if (_cdLastWhy.Count > 128)
				{
					_cdLastWhy.Clear();
				}
				_cdLastWhy[e] = why;
				Log.Info("[CREWDROP] ped=" + e + " no drop: " + why);
			}
			return false;
		}
		_cdLastWhy.Remove(e);
		string crewName = null;
		try
		{
			if (_chNameOf != null)
			{
				crewName = _chNameOf(crew);
			}
		}
		catch
		{
		}
		if (outnumbered && !q.Ok)
		{
			Log.Info(DownedGivesUpRule.Line(e, mine135, his135));
		}
		Log.Info(CrewDropCore.Line(e, crew, crewName, dist, q.Why));
		InjuredSurrender(e, pl, now, q);
		return true;
	}

	internal void CrewTick(int now)
	{
		if (!CrewHoldUpCore.Enabled || now - _chAt < CrewHoldUpCore.TickMs)
		{
			return;
		}
		_chAt = now;
		if (now - _chBusAt > 5000 || _chIsMember == null)
		{
			_chBusAt = now;
			try
			{
				_chIsMember = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
			}
			catch
			{
				_chIsMember = null;
			}
			try
			{
				_chNameOf = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NameOf") as Func<int, string>;
			}
			catch
			{
				_chNameOf = null;
			}
		}
		_chCrew.Clear();
		if (_chIsMember == null)
		{
			return;
		}
		int pl = N.PlayerPed();
		if (pl == 0 || N.IsDead(pl))
		{
			return;
		}
		Vector3 pp = N.Coords(pl);
		Ped[] all = World.GetAllPeds();
		Ped[] array = all;
		foreach (Ped p2 in array)
		{
			if (p2 == null)
			{
				continue;
			}
			int h = p2.Handle;
			if (h != 0 && h != pl && !N.IsDead(h))
			{
				bool mem2 = false;
				try
				{
					mem2 = _chIsMember(h);
				}
				catch
				{
				}
				if (mem2 && HostageScript.DistTo(h, pp) <= CrewHoldUpCore.PlayerRangeM)
				{
					_chCrew.Add(h);
				}
			}
		}
		if (_chCrew.Count == 0 || !_s.HoldUpAllowed())
		{
			return;
		}
		if (CrewHostagesCore.Enabled)
		{
			CrewHostTick(now, pl, pp, all);
			return;
		}
		array = all;
		foreach (Ped p in array)
		{
			if (p == null)
			{
				continue;
			}
			int e = p.Handle;
			if (e == 0 || e == pl || _surrendered.ContainsKey(e) || HostageScript.DistTo(e, pp) > CrewHoldUpCore.PlayerRangeM)
			{
				continue;
			}
			Vector3 ec = N.Coords(e);
			int crew = 0;
			int crewNear = 0;
			float best = 9999f;
			foreach (int c in _chCrew)
			{
				float d = Dist(N.Coords(c), ec);
				if (!(d > CrewHoldUpCore.CrewRangeM) && N.HasWeaponInHand(c))
				{
					crewNear++;
					if (d < best)
					{
						best = d;
						crew = c;
					}
				}
			}
			if (crew == 0)
			{
				continue;
			}
			bool hostile = false;
			try
			{
				hostile = N.IsInCombatWith(e, pl) || N.IsInCombatWith(e, crew) || N.Relationship(e, pl) >= 4;
			}
			catch
			{
			}
			if (!hostile || (_chNextRoll.TryGetValue(e, out var nx) && now < nx))
			{
				continue;
			}
			_chNextRoll[e] = now + CrewHoldUpCore.RollEveryMs;
			bool mem = false;
			try
			{
				mem = _chIsMember(e);
			}
			catch
			{
			}
			uint rel;
			PedClass cls0 = Classify(e, pl, out rel);
			if (CrewHoldUpCore.WhyNot(N.Exists(e), N.IsHuman(e), N.IsDead(e), N.IsPlayerPed(e), mem, cls0 == PedClass.Lawman, N.IsOnMount(e), N.IsHogtied(e), N.IsPedInWrithe(e), N.IsRagdoll(e), _s.Find(e) != null, hostile: true) != null)
			{
				continue;
			}
			if (CrewHoldUpCore.JudgeAsLaw(CrewHoldUpCore.LawTie, cls0 == PedClass.Lawman))
			{
				if (_chLaw.Count > 64)
				{
					_chLaw.Clear();
				}
				_chLaw.Add(e);
			}
			else
			{
				_chLaw.Remove(e);
			}
			float hf = 1f;
			try
			{
				int mx = N.MaxHealth(e);
				if (mx > 0)
				{
					hf = Math.Max(0f, (float)N.Health(e) / (float)mx);
				}
			}
			catch
			{
			}
			int allies = 0;
			try
			{
				allies = CountAllies(e, rel, pl);
			}
			catch
			{
			}
			string temper = null;
			try
			{
				temper = ReadTemper(e);
			}
			catch
			{
			}
			int ch = CrewHoldUpCore.Chance(hf, allies, crewNear, temper);
			if (ch > 0)
			{
				int roll = _chRng.Next(100);
				if (!CrewHoldUpCore.Rolls(ch, roll))
				{
					Log.Info("[CREWHOLDUP] ped=" + e + " holds out (chance " + ch + "%, roll " + roll + "; health " + hf.ToString("0.00") + ", allies " + allies + ", crew near " + crewNear + ")");
				}
				else
				{
					CrewSurrender(e, crew, pl, now, ch, hf, allies, crewNear);
				}
			}
		}
	}

	private void CrewSurrender(int e, int crew, int pl, int now, int ch, float hf, int allies, int crewNear)
	{
		try
		{
			N.DropHeldWeapon(e);
		}
		catch
		{
		}
		try
		{
			N.ClearTasks(e);
		}
		catch
		{
		}
		try
		{
			N.BlockEvents(e, on: true);
		}
		catch
		{
		}
		if (CrewHoldUpCore.Neutralise)
		{
			try
			{
				Function.Call(14414461841627274642uL, e, PromptDraw.Joaat("REL_CIVMALE"));
			}
			catch
			{
			}
		}
		string crewName = null;
		try
		{
			if (_chNameOf != null)
			{
				crewName = _chNameOf(crew);
			}
		}
		catch
		{
		}
		Sur sur = new Sur
		{
			At = now,
			LastNear = now,
			LastAimedAt = now,
			KeepMs = Math.Max(Cfg.SurrenderKeepMinMs, Cfg.SurrenderKeepMs),
			Name = "He"
		};
		LockHandsUp(e, crew, sur, first: true);
		_surrendered[e] = sur;
		SgNow(e, "gave up to a crew man");
		_chBy[e] = crew;
		_mem.Remove(e);
		Log.Info("[CREWHOLDUP] SURRENDER ped=" + e + " to crew ped=" + crew + " (" + (crewName ?? "?") + "): chance " + ch + "% health " + hf.ToString("0.00") + " allies " + allies + " crew near " + crewNear + "; out of the fight=" + CrewHoldUpCore.Neutralise);
		if (_chLaw.Contains(e))
		{
			Log.Info(CrewHoldUpCore.LawLine(e, crew, "crew hold-up"));
		}
		_s.Hint(CrewHoldUpCore.Line(null, crewName));
		try
		{
			_s.RaisePed("crew_holdup", e, "crew");
		}
		catch
		{
		}
	}

	private float CrewCoverDist(int ped, Sur v, float toPlayer, int now)
	{
		if (!CrewHoldUpCore.Enabled || !_chBy.ContainsKey(ped))
		{
			return toPlayer;
		}
		float best = -1f;
		Vector3 c = N.Coords(ped);
		foreach (int i in _chCrew)
		{
			if (!N.IsDead(i))
			{
				float d = Dist(N.Coords(i), c);
				if (best < 0f || d < best)
				{
					best = d;
				}
			}
		}
		if (CrewHostagesCore.Enabled && _chHeldSince.ContainsKey(ped))
		{
			int pl = N.PlayerPed();
			if (CrewUnwatchedCheck(ped, v, pl, now))
			{
				v.LastAimedAt = 0;
				v.LastNear = now - 3600000;
				return 99999f;
			}
			if (!(best >= 0f))
			{
				return toPlayer;
			}
			return Math.Min(toPlayer, best);
		}
		float num = CrewHoldUpCore.CoverDist(toPlayer, best);
		if (num < toPlayer)
		{
			v.LastAimedAt = now;
			v.LastNear = now;
		}
		return num;
	}

	internal void CrewForget(int ped)
	{
		_chBy.Remove(ped);
		_chNextRoll.Remove(ped);
		_chHeldSince.Remove(ped);
		_chUnwatchedSince.Remove(ped);
		_chRel.Remove(ped);
		_chLaw.Remove(ped);
	}

	private int CrewMode(int now, out bool busUp)
	{
		if (now >= _chModeAt || _chModeAt - now > 10000)
		{
			_chModeAt = now + 5000;
			try
			{
				_chMode = AppDomain.CurrentDomain.GetData("OutfitMod.v1.CrewHostageMode") as Func<int>;
			}
			catch
			{
				_chMode = null;
			}
		}
		busUp = _chMode != null;
		if (!busUp)
		{
			return 1;
		}
		try
		{
			return _chMode();
		}
		catch
		{
			_chMode = null;
			busUp = false;
			return 1;
		}
	}

	internal int CrewHostageCount()
	{
		int i = 0;
		foreach (KeyValuePair<int, int> kv in _chBy)
		{
			if (_surrendered.ContainsKey(kv.Key) && N.Exists(kv.Key) && !N.IsDead(kv.Key))
			{
				i++;
			}
		}
		foreach (int p in _s.CrewTied)
		{
			if (_s.Find(p) != null && N.Exists(p) && !N.IsDead(p) && !_chBy.ContainsKey(p))
			{
				i++;
			}
		}
		return i;
	}

	private void CrewHostTick(int now, int pl, Vector3 pp, Ped[] all)
	{
		_s.CrewHogPendTick(now);
		bool busUp;
		bool accepting = CrewHostagesCore.Accepting(busUp: true, CrewMode(now, out busUp));
		if (!busUp)
		{
			accepting = true;
		}
		if (accepting != _chLastAccepting || !_chModeLogged)
		{
			_chModeLogged = true;
			_chLastAccepting = accepting;
			Log.Info("[CREWHOSTAGE] mode " + (accepting ? "TAKE HOSTAGES" : "CREW CLAIMS OFF (prioritize targets)") + " (Outfit F3 row 9" + (busUp ? "" : ": no Outfit bus, default take") + "); radius " + CrewHostagesCore.RadiusM.ToString("0") + " m, cap " + ((CrewHostagesCore.Cap > 0) ? CrewHostagesCore.Cap.ToString() : "none") + ", cooldown " + ((CrewHostagesCore.CooldownSec > 0) ? (CrewHostagesCore.CooldownSec + " s") : "none") + ", decides by " + (GritRules.Enabled ? ("grit bar < " + GritRules.SurrenderGritThreshold) : "0.6.70 rules + nerve"));
		}
		CrewHostExpire(now);
		if (!accepting)
		{
			return;
		}
		MindRules rules = MindRulesNow();
		int active = CrewHostageCount();
		foreach (Ped p in all)
		{
			if (p == null)
			{
				continue;
			}
			int e = p.Handle;
			if (e == 0 || e == pl || _surrendered.ContainsKey(e))
			{
				continue;
			}
			float toPl = HostageScript.DistTo(e, pp);
			if (toPl > CrewHostagesCore.PlayerRangeM)
			{
				continue;
			}
			Vector3 ec = N.Coords(e);
			int crew = 0;
			int crewNear = 0;
			float best = 9999f;
			foreach (int c in _chCrew)
			{
				float d = Dist(N.Coords(c), ec);
				if (CrewHostagesCore.InRange(d, toPl) && N.HasWeaponInHand(c))
				{
					crewNear++;
					if (d < best)
					{
						best = d;
						crew = c;
					}
				}
			}
			if (crew == 0)
			{
				AimKeepStore0135(e, now);
				_chFirstSeen.Remove(e);
				continue;
			}
			bool hostile = false;
			try
			{
				hostile = N.IsInCombatWith(e, pl) || N.IsInCombatWith(e, crew) || N.Relationship(e, pl) >= 4;
			}
			catch
			{
			}
			if (!hostile)
			{
				continue;
			}
			if (CrewDropCore.Enabled && CrewDrop0105(e, crew, best, pl, now))
			{
				active++;
				continue;
			}
			if (!_chFirstSeen.ContainsKey(e))
			{
				_chFirstSeen[e] = AimKeepStart0135(e, now);
			}
			if (_chNextRoll.TryGetValue(e, out var nx) && now < nx)
			{
				continue;
			}
			_chNextRoll[e] = now + CrewHostagesCore.RollEveryMs;
			bool mem = false;
			try
			{
				mem = _chIsMember(e);
			}
			catch
			{
			}
			uint rel;
			PedClass cls = Classify(e, pl, out rel);
			string why = CrewHoldUpCore.WhyNot(N.Exists(e), N.IsHuman(e), N.IsDead(e), N.IsPlayerPed(e), mem, cls == PedClass.Lawman, N.IsOnMount(e), N.IsHogtied(e) || N.IsBeingHogtied(e), N.IsPedInWrithe(e), N.IsRagdoll(e), _s.Find(e) != null, hostile: true);
			if (why == null && HostageScript.WoundsOut(e, out var bs))
			{
				why = "Wounds: " + bs;
			}
			if (why == null && HostageScript.WoundsCantStand(e, out var cw))
			{
				why = "can't stand (" + cw + ") - Wounds owns him";
			}
			if (why == null && KatHold.IsStory(e))
			{
				why = "story character";
			}
			if (why == null && _refusedUntil.TryGetValue(e, out var ru) && now < ru)
			{
				why = "refused recently";
			}
			if (why == null && IsOutfitCaptive(e))
			{
				why = "outfit captive";
			}
			if (why == null && N.IsPlayerCarryingOrPickingUp(e, pl))
			{
				why = "carried";
			}
			if (why == null && cls == PedClass.Friendly)
			{
				why = "friendly";
			}
			if (why != null)
			{
				continue;
			}
			if (CrewHoldUpCore.JudgeAsLaw(CrewHoldUpCore.LawTie, cls == PedClass.Lawman))
			{
				if (_chLaw.Count > 64)
				{
					_chLaw.Clear();
				}
				_chLaw.Add(e);
			}
			else
			{
				_chLaw.Remove(e);
			}
			if (!_chFirstSeen.ContainsKey(e))
			{
				_chFirstSeen[e] = AimKeepStart0135(e, now);
			}
			MindIn mi;
			bool wouldGiveUp;
			string facts;
			string brave = CrewMind(e, pl, now, best, now - _chFirstSeen[e], rules, rel, out mi, out wouldGiveUp, out facts);
			_chCrewReady.TryGetValue(crew, out var ready);
			string verdict = CrewHostagesCore.Verdict(accepting: true, active, CrewHostagesCore.Cooling(ready, now), wouldGiveUp, brave);
			if (verdict != null)
			{
				if (!_chLastWhy.TryGetValue(e, out var lw) || lw != verdict)
				{
					_chLastWhy[e] = verdict;
					Log.Info("[CREWHOSTAGE] ped=" + e + " holds out: " + verdict + " (" + facts + ")");
				}
			}
			else
			{
				_chLastWhy.Remove(e);
				_chRel[e] = rel;
				CrewHostSurrender(e, crew, now, brave, facts);
				active++;
			}
		}
	}

	private void CrewHostSurrender(int e, int crew, int now, string why, string facts)
	{
		try
		{
			N.DropHeldWeapon(e);
		}
		catch
		{
		}
		try
		{
			N.ClearTasks(e);
		}
		catch
		{
		}
		try
		{
			N.BlockEvents(e, on: true);
		}
		catch
		{
		}
		if (CrewHoldUpCore.Neutralise)
		{
			try
			{
				Function.Call(14414461841627274642uL, e, PromptDraw.Joaat("REL_CIVMALE"));
			}
			catch
			{
			}
		}
		string crewName = null;
		try
		{
			if (_chNameOf != null)
			{
				crewName = _chNameOf(crew);
			}
		}
		catch
		{
		}
		Sur sur = new Sur
		{
			At = now,
			LastNear = now,
			LastAimedAt = now,
			KeepMs = Math.Max(Cfg.SurrenderKeepMinMs, Cfg.SurrenderKeepMs),
			Name = (HostageScript.CrewSurrenderPlain0157 ? (_chLaw.Contains(e) ? "The lawman" : "The man") : "He")
		};
		LockHandsUp(e, crew, sur, first: true);
		_surrendered[e] = sur;
		AimKeepStore0135(e, now);
		GritKneel0135Apply(e);
		SgNow(e, "gave up to a crew man");
		_chBy[e] = crew;
		_chHeldSince[e] = now;
		_chCrewReady[crew] = now + CrewHostagesCore.CooldownSec * 1000;
		_mem.Remove(e);
		Log.Info("[CREWHOSTAGE] SURRENDER ped=" + e + " to crew ped=" + crew + " (" + (crewName ?? "?") + "): " + why + " (" + facts + ")");
		if (_chLaw.Contains(e))
		{
			Log.Info(CrewHoldUpCore.LawLine(e, crew, "crew hostage"));
		}
		_s.Hint(HostageScript.CrewSurrenderPlain0157 ? ((_chLaw.Contains(e) ? "A lawman" : "A man") + " gave up to " + (string.IsNullOrEmpty(crewName) ? "your man" : crewName) + " - " + HostageScript.PlainWhy0157(why) + ".") : CrewHostagesCore.Line(crewName, why));
		try
		{
			_s.RaisePed("crew_holdup", e, CrewHostagesCore.Detail(crew));
		}
		catch
		{
		}
	}

	private int LawMates06154(int e, float radius)
	{
		int n = 0;
		try
		{
			Vector3 c = N.Coords(e);
			Ped[] all = World.GetAllPeds();
			foreach (Ped p in all)
			{
				int h = p.Handle;
				if (h == e || h == 0 || N.IsDead(h))
				{
					continue;
				}
				Vector3 q = N.Coords(h);
				float dx = q.X - c.X;
				float dy = q.Y - c.Y;
				if (dx * dx + dy * dy <= radius * radius && _s.IsLawmanPublic06154(h))
				{
					n++;
				}
			}
		}
		catch
		{
		}
		return n;
	}

	private string CrewMind(int e, int pl, int now, float dist, int aimedMs, MindRules rules, uint rel, out MindIn mi, out bool wouldGiveUp, out string facts)
	{
		NemInfo nem = null;
		try
		{
			nem = NemesisBridge.Lookup(e, pl, now, Cfg);
		}
		catch
		{
		}
		string temper = null;
		try
		{
			temper = ReadTemper(e);
		}
		catch
		{
		}
		if (nem != null && nem.Temper != null)
		{
			temper = nem.Temper;
		}
		float hf = 1f;
		try
		{
			int mx = N.MaxHealth(e);
			if (mx > 0)
			{
				hf = Math.Max(0f, Math.Min(1f, (float)N.Health(e) / (float)mx));
			}
		}
		catch
		{
		}
		try
		{
			string wcWhy;
			float wc = HoldUpWounds.Condition(Cfg, e, now, out wcWhy);
			if (wc >= 0f)
			{
				hf = wc;
			}
		}
		catch
		{
		}
		int allies = 0;
		try
		{
			allies = CountAllies(e, rel, pl);
		}
		catch
		{
		}
		bool gun = false;
		bool armed = false;
		try
		{
			gun = N.HasWeaponInHand(e);
			armed = gun || N.IsArmed(e);
		}
		catch
		{
		}
		bool hitYou = false;
		try
		{
			hitYou = N.HasBeenDamagedBy(pl, e);
		}
		catch
		{
		}
		mi = new MindIn
		{
			Ped = e,
			Cls = ((CrewHoldUpCore.LawTie && _chLaw.Contains(e)) ? 3 : 2),
			WeaponInHand = gun,
			HeadAim = false,
			FreshKill = FreshKill(now),
			HealthFrac = hf,
			Dist = dist,
			Allies = allies,
			UnarmedMates = UnarmedMatesCount0135(e, rel, pl),
			AimedMs = aimedMs,
			Temper = (temper ?? "n/a"),
			HitYou = hitYou,
			Personality = PersonalityOf(e, pl, now),
			Unarmed = UnarmedCore.Eligible(UnarmedCore.Enabled, gun, armed, gunOnHim: true),
			Fear = (nem?.Fear ?? (-1)),
			Bravery = (nem?.Bravery ?? (-1)),
			Anger = (nem?.Anger ?? (-1)),
			Hate = (nem?.Hate ?? (-1)),
			Grudge = (nem?.Grudge ?? (-1))
		};
		string who = "";
		try
		{
			FillSurroundMind(e, rel, pl, mi, out who);
			allies = mi.Allies;
		}
		catch
		{
		}
		wouldGiveUp = GiveUpMind.WouldGiveUp(mi, rules, nem != null);
		string pain = "";
		try
		{
			pain = HostageScript.QValPublic(HostageScript.WoundsQueryPublic(e) ?? "", "pain") ?? "";
		}
		catch
		{
		}
		bool hurtBad = false;
		try
		{
			hurtBad = Qualify(e, now).Ok;
		}
		catch
		{
		}
		string brave = CrewHostagesCore.BraveryFails(mi.Temper, nem != null && GiveUpMind.Terrified(mi, rules), pain, hurtBad, !armed, allies);
		string gritWhy = null;
		if (GritRules.Enabled)
		{
			GritIn g = GritInputs(Cfg, e);
			AdrFade.Apply(e, now, g);
			int grit;
			bool gives = (wouldGiveUp = GiveUpGrit.GivesUp(mi, rules, g, nem != null, out grit, out gritWhy));
			brave = CrewHostagesCore.GritFails(gives, grit, GiveUpGrit.Threshold(mi, nem != null));
			try
			{
				GritLogEmit("crew", e, (mi.Cls == 3) ? "Lawman" : "Enemy", gun, armed, gives ? "GIVES UP" : "HOLDS", grit, GiveUpGrit.Threshold(mi, nem != null), gritWhy);
			}
			catch
			{
			}
		}
		// 0.6.154 (Mike 12 Dec 21:58: "these fucing guys of mine they hold up like 4 lawmen by themselves and tie them this isnt
		// fucking normal"): at 21:58:14 an unharmed lawman gave up to Griffin alone (grit 14: "0 friends", fists vs a gun) while
		// 17 more lawmen were within 150 m. A lawman now only gives up to your men if he's badly hurt, or no other lawman is
		// within 60 m. Surrendering to YOU is unchanged. Log [LAWBRAVE]. Kill: Hostage.ini [CrewHostages] LawBrave=false.
		if (Cfg.LawCrewBrave06154 && mi.Cls == 3 && brave != null && !hurtBad)
		{
			int mates06154 = LawMates06154(e, 60f);
			if (mates06154 > 0)
			{
				Log.Info("[LAWBRAVE] lawman ped " + e + " won't give up to your man: " + mates06154 + " other lawm" + ((mates06154 == 1) ? "an" : "en") + " within 60 m and he isn't badly hurt (would have: " + brave + ") (0.6.154)");
				brave = null;
				wouldGiveUp = false;
			}
		}
		facts = "health " + hf.ToString("0.00") + ", " + GiveUpMind.PressureFacts(mi, rules) + ((who.Length > 0) ? ("; " + who) : "") + ", gun " + (gun ? "in hand" : (armed ? "holstered" : "none")) + ", your man " + dist.ToString("0.0") + " m for " + aimedMs / 1000 + " s, temper " + mi.Temper + ", fear " + mi.Fear + ", pain " + ((pain.Length > 0) ? pain : "-") + ", badly hurt " + hurtBad + ", would give up to you " + wouldGiveUp + ((gritWhy != null) ? ("; [GRIT] " + gritWhy) : "");
		return brave;
	}

	private string CrewWatcher(int ped, int pl)
	{
		Vector3 c = N.Coords(ped);
		bool aimed = false;
		try
		{
			aimed = _lastAimed == ped || N.IsAimingAt(ped);
		}
		catch
		{
		}
		string w = WatchOf(pl, c, ped, aimed);
		if (w != null)
		{
			return "you: " + w;
		}
		foreach (int i in _chCrew)
		{
			if (i != 0 && !N.IsDead(i))
			{
				w = WatchOf(i, c, ped, aimed: false);
				if (w != null)
				{
					return "crew ped " + i + ": " + w;
				}
			}
		}
		return null;
	}

	private string WatchOf(int who, Vector3 c, int ped, bool aimed)
	{
		Vector3 wp;
		try
		{
			wp = N.Coords(who);
		}
		catch
		{
			return null;
		}
		float d = Dist(wp, c);
		if (!aimed && d > Math.Max(CrewHostagesCore.EyesRadiusM, CrewHostagesCore.LosRangeM))
		{
			return null;
		}
		float h = 0f;
		try
		{
			h = N.Heading(who);
		}
		catch
		{
		}
		bool gun = false;
		try
		{
			gun = N.HasWeaponInHand(who);
		}
		catch
		{
		}
		bool fg = CrewHostagesCore.Facing(wp.X, wp.Y, h, c.X, c.Y, CrewHostagesCore.GunConeDeg);
		bool fe = CrewHostagesCore.Facing(wp.X, wp.Y, h, c.X, c.Y, CrewHostagesCore.WatchConeDeg);
		bool los = false;
		if (aimed || fe)
		{
			try
			{
				los = ENTITY.HAS_ENTITY_CLEAR_LOS_TO_ENTITY(who, ped, 17);
			}
			catch
			{
			}
		}
		return CrewHostagesCore.Watches(aimed, gun, fg, fe, los, d);
	}

	private bool CrewUnwatchedCheck(int ped, Sur v, int pl, int now)
	{
		if (_chRunning.Contains(ped))
		{
			return true;
		}
		string w = null;
		try
		{
			w = CrewWatcher(ped, pl);
		}
		catch
		{
		}
		if (w != null)
		{
			if (_chUnwatchedSince.Remove(ped))
			{
				Log.Info("[CREWHOSTAGE] ped=" + ped + " watched again (" + w + ") - escape clock reset");
			}
			v.LastNear = now;
			v.LastAimedAt = now;
			return false;
		}
		if (!_chUnwatchedSince.TryGetValue(ped, out var since))
		{
			_chUnwatchedSince[ped] = now;
			Log.Info("[CREWHOSTAGE] ped=" + ped + " nobody watching him - " + CrewHostagesCore.FleeMs / 1000 + " s until he tests his nerve");
			since = now;
		}
		v.LastNear = now;
		int ms = now - since;
		if (!CrewHostagesCore.UnwatchedFlee || ms < CrewHostagesCore.FleeMs)
		{
			return false;
		}
		bool canStand = true;
		string cw = null;
		try
		{
			if (HostageScript.WoundsOut(ped, out cw) || HostageScript.WoundsCantStand(ped, out cw) || N.IsPedInWrithe(ped) || N.IsRagdoll(ped) || N.IsHogtied(ped))
			{
				canStand = false;
			}
		}
		catch
		{
		}
		string brave = null;
		string facts = "";
		if (canStand)
		{
			try
			{
				if (!_chRel.TryGetValue(ped, out var rel))
				{
					Classify(ped, pl, out rel);
				}
				brave = CrewMind(ped, pl, now, HostageScript.DistTo(ped, N.Coords(pl)), 0, MindRulesNow(), rel, out var _, out var _, out facts);
			}
			catch
			{
				brave = "unknown";
			}
		}
		string text = CrewHostagesCore.Unwatched(enabled: true, watched: false, ms, canStand, brave);
		_chUnwatchedSince[ped] = now;
		if (text == "run")
		{
			Log.Info("[CREWHOSTAGE] ped=" + ped + " unwatched " + ms / 1000 + " s - his nerve is back, he RUNS (" + facts + ")");
			_chRunning.Add(ped);
			return true;
		}
		Log.Info("[CREWHOSTAGE] ped=" + ped + " unwatched " + ms / 1000 + " s - stays put: " + (canStand ? brave : ("can't stand (" + (cw ?? "down") + ")")) + "; clock restarts");
		return false;
	}

	internal void CrewRunAfterRelease(int ped, int pl)
	{
		if (!_chRunning.Remove(ped))
		{
			return;
		}
		_chUnwatchedSince.Remove(ped);
		try
		{
			if (!N.Exists(ped) || N.IsDead(ped) || HostageScript.WoundsOut(ped, out var _))
			{
				return;
			}
			int from = pl;
			float bd = HostageScript.DistTo(ped, N.Coords(pl));
			foreach (int i in _chCrew)
			{
				float d = HostageScript.DistTo(ped, N.Coords(i));
				if (d < bd)
				{
					bd = d;
					from = i;
				}
			}
			N.SmartFlee(ped, from, 120f);
			_s.Hint("A hands-up man nobody was watching makes a run for it.");
			_s.RaisePed("crew_holdup_end", ped, "ran");
		}
		catch
		{
		}
	}

	private void CrewHostExpire(int now)
	{
		if (_chHeldSince.Count == 0)
		{
			return;
		}
		List<int> drop = null;
		foreach (KeyValuePair<int, int> kv in _chHeldSince)
		{
			if (!_surrendered.ContainsKey(kv.Key) || !N.Exists(kv.Key) || N.IsDead(kv.Key) || now - kv.Value > CrewHostagesCore.TieWaitSec * 1000)
			{
				(drop ?? (drop = new List<int>())).Add(kv.Key);
			}
		}
		if (drop == null)
		{
			return;
		}
		foreach (int p in drop)
		{
			_chHeldSince.Remove(p);
			if (_surrendered.ContainsKey(p) && _chBy.ContainsKey(p) && N.Exists(p) && !N.IsDead(p))
			{
				Log.Info("[CREWHOSTAGE] ped=" + p + " not tied by your man in " + CrewHostagesCore.TieWaitSec + " s - stays a normal hands-up man for you");
			}
		}
		_s.CrewTied.RemoveWhere((int x) => _s.Find(x) == null);
		if (_chFirstSeen.Count > 64)
		{
			_chFirstSeen.Clear();
		}
		if (_chLastWhy.Count > 64)
		{
			_chLastWhy.Clear();
		}
	}

	internal int HandsUpForCrew(int ped)
	{
		if (ped == 0 || !_surrendered.ContainsKey(ped) || !_chBy.TryGetValue(ped, out var c))
		{
			return 0;
		}
		return c;
	}

	internal void DownedOverrideTick(int now)
	{
		if (!DownedOverrideRule.Enabled || now - _do0137At < 400)
		{
			return;
		}
		_do0137At = now;
		EnsureCrewBus();
		if (_chIsMember == null)
		{
			return;
		}
		int pl = N.PlayerPed();
		if (pl == 0 || N.IsDead(pl))
		{
			return;
		}
		try
		{
			if (Game.IsMissionActive)
			{
				return;
			}
		}
		catch
		{
		}
		Vector3 pp = N.Coords(pl);
		Ped[] allPeds = World.GetAllPeds();
		List<Vector3> crew = new List<Vector3>();
		List<int> cand = new List<int>();
		Ped[] array = allPeds;
		foreach (Ped p in array)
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
			try
			{
				if (N.IsDead(h) || !N.IsHuman(h))
				{
					continue;
				}
				float dm = HostageScript.DistTo(h, pp);
				bool mem = false;
				try
				{
					mem = _chIsMember(h);
				}
				catch
				{
				}
				if (mem)
				{
					if (dm <= CrewHoldUpCore.PlayerRangeM)
					{
						crew.Add(N.Coords(h));
					}
				}
				else if (!(dm > 50f) && !_surrendered.ContainsKey(h))
				{
					cand.Add(h);
				}
			}
			catch
			{
			}
		}
		if (crew.Count == 0 || cand.Count == 0)
		{
			return;
		}
		foreach (int e in cand)
		{
			try
			{
				DownedOverrideOne(e, pl, now, crew);
			}
			catch
			{
			}
		}
	}

	private void DownedOverrideOne(int e, int pl, int now, List<Vector3> crew)
	{
		bool armed = false;
		try
		{
			uint w = N.CurrentWeapon(e);
			armed = N.HasWeaponInHand(e) || (w != 0 && w != 2725352035u);
		}
		catch
		{
		}
		if (ReArmCooling(e, now) || !armed)
		{
			return;
		}
		string bs;
		bool wout = HostageScript.WoundsOut(e, out bs);
		string reason = (wout ? null : DownedOverrideRule.Reason(HostageScript.WoundsQueryPublic(e)));
		int mine = 0;
		int his = 0;
		if (reason != null)
		{
			Vector3 ec = N.Coords(e);
			mine = 1;
			foreach (Vector3 item in crew)
			{
				if (Dist(item, ec) <= 30f)
				{
					mine++;
				}
			}
			if (mine <= 1)
			{
				return;
			}
			uint rel = N.RelGroup(e);
			his = 1 + CountAllies(e, rel, pl);
		}
		int relToMike = 3;
		try
		{
			relToMike = N.Relationship(e, pl);
		}
		catch
		{
		}
		bool friendly = false;
		try
		{
			friendly = (relToMike >= 0 && relToMike <= 2) || N.IsGroupMember(e, N.PlayerGroup());
		}
		catch
		{
		}
		if (DownedOverrideRule.Block(enabled: true, N.Exists(e), N.IsHuman(e), N.IsDead(e), wout, N.IsPlayerPed(e), isCrew: false, KatHold.IsStory(e), IsOutfitCaptive(e), _surrendered.ContainsKey(e), N.IsHogtied(e) || N.IsBeingHogtied(e), _s.Find(e) != null, N.IsPlayerCarryingOrPickingUp(e, pl), armed, friendly, reason, mine, his) == null)
		{
			bool writhe = false;
			bool rag = false;
			bool lying = false;
			try
			{
				writhe = N.IsPedInWrithe(e);
				rag = N.IsRagdoll(e);
				lying = IsLying(e);
			}
			catch
			{
			}
			Qual q = new Qual
			{
				Ok = true,
				At = now,
				CantStand = reason.StartsWith("can't stand"),
				Writhe = writhe,
				Ground = (writhe || rag || lying),
				Why = reason
			};
			Log.Info(DownedOverrideRule.Line(e, reason, his, mine));
			InjuredSurrender(e, pl, now, q);
		}
	}

	internal void EventsTick(int now)
	{
		if (now - _evAt < 1000)
		{
			return;
		}
		_evAt = now;
		string force = EventsCore.ForceRequest;
		if (force == "clear")
		{
			EventsCore.ForceRequest = null;
			if (_ev != null)
			{
				EvEnd("cleared by TestBench", now);
			}
		}
		else
		{
			if (!EventsCore.Enabled && force == null && _ev == null)
			{
				return;
			}
			int pl = N.PlayerPed();
			if (pl == 0 || N.IsDead(pl))
			{
				if (_ev != null)
				{
					EvEnd("player dead", now);
				}
			}
			else if (_ev != null)
			{
				EvStep(now, pl);
			}
			else
			{
				if (!EventsCore.Enabled && force == null)
				{
					return;
				}
				if (_evNextRoll == 0)
				{
					_evNextRoll = now + EventsCore.TimerSec * 1000;
				}
				bool forced = force != null && EventsCore.Find(force) != null;
				if (force != null && !forced)
				{
					EventsCore.ForceRequest = null;
					Log.Info(EventsCore.BlockLine("unknown forced event '" + force + "'"));
				}
				else
				{
					if (!forced && now < _evNextRoll)
					{
						return;
					}
					EvScan(pl, now);
					string why = EventsCore.WhyBlocked(EventsCore.Enabled, forced, _ev != null, playerDead: false, EvMission(), EvNearCamp(pl), _evLawFight, (_evLastFight == int.MinValue) ? (-1) : (now - _evLastFight), _evCrowd, now < _evCoolUntil);
					if (!forced)
					{
						_evNextRoll = now + EventsCore.TimerSec * 1000;
					}
					if (why != null)
					{
						Log.Info(EventsCore.BlockLine(why));
						if (forced)
						{
							EventsCore.ForceRequest = null;
						}
						return;
					}
					EventsCore.Def def;
					if (forced)
					{
						def = EventsCore.Find(force);
						EventsCore.ForceRequest = null;
					}
					else
					{
						int roll = _evRng.Next(100);
						if (!EventsCore.Rolls(EventsCore.ChancePct, roll))
						{
							Log.Info("[EVENT] roll " + roll + " >= " + EventsCore.ChancePct + "%: nothing happens");
							return;
						}
						def = EventsCore.Pick(_evRng.Next(100));
						Log.Info("[EVENT] roll " + roll + " < " + EventsCore.ChancePct + "%: " + ((def == null) ? "empty table" : def.Id));
					}
					if (def != null)
					{
						_ev = new EvRun
						{
							Id = def.Id,
							Start = now,
							Want = EventsCore.CountFor(def, _evRng.Next(100))
						};
						EvRequestModel(def, now);
						Log.Info(EventsCore.StartLine(def.Id, _ev.Want, EventsCore.SpawnM));
					}
				}
			}
		}
	}

	private bool EvMission()
	{
		try
		{
			return Game.IsMissionActive;
		}
		catch
		{
			return false;
		}
	}

	private bool EvNearCamp(int pl)
	{
		try
		{
			if (_evCampBus == null)
			{
				_evCampBus = AppDomain.CurrentDomain.GetData("OutfitMod.v1.CampPos") as Func<float[]>;
			}
			float[] c = ((_evCampBus == null) ? null : _evCampBus());
			if (c == null || c.Length < 3)
			{
				return false;
			}
			float hold = ((c.Length > 4) ? c[4] : 30f);
			Vector3 vector = N.Coords(pl);
			float dx = vector.X - c[0];
			float dy = vector.Y - c[1];
			return Math.Sqrt(dx * dx + dy * dy) < (double)(hold + 60f);
		}
		catch
		{
			return false;
		}
	}

	private void EvScan(int pl, int now)
	{
		_evCrowd = 0;
		_evLawFight = false;
		Vector3 pp = N.Coords(pl);
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped p in allPeds)
		{
			if (p == null)
			{
				continue;
			}
			int e = p.Handle;
			if (e == 0 || e == pl || N.IsDead(e) || (_ev != null && _ev.Men.Contains(e)) || Dist(N.Coords(e), pp) > 70f)
			{
				continue;
			}
			_evCrowd++;
			if (!N.IsHuman(e) || !N.IsInCombatWith(e, pl))
			{
				continue;
			}
			_evLastFight = now;
			try
			{
				if (Classify(e, pl, out var _) == PedClass.Lawman)
				{
					_evLawFight = true;
				}
			}
			catch
			{
			}
		}
	}

	private void EvRequestModel(EventsCore.Def def, int now)
	{
		_ev.Model = N.Hash(def.Models[_ev.ModelIdx]);
		N.RequestModel(_ev.Model);
		_ev.DeadlineAt = now + 5000;
	}

	private unsafe uint EvGroup(int pl)
	{
		if (_evGroup == 0)
		{
			uint g = 0u;
			try
			{
				PED.ADD_RELATIONSHIP_GROUP("EVENTS_FOES", &g);
			}
			catch
			{
			}
			_evGroup = g;
		}
		uint you = 0u;
		try
		{
			you = N.RelGroup(pl);
		}
		catch
		{
		}
		if (_evGroup != 0 && you != 0)
		{
			N.SetRel(5, _evGroup, you);
			N.SetRel(5, you, _evGroup);
		}
		return _evGroup;
	}

	private unsafe void EvStep(int now, int pl)
	{
		EvRun ev = _ev;
		EventsCore.Def def = EventsCore.Find(ev.Id);
		if (def == null)
		{
			EvEnd("unknown event", now);
			return;
		}
		Vector3 pp = N.Coords(pl);
		if (!ev.Ready)
		{
			if (!N.ModelLoaded(ev.Model))
			{
				if (now >= ev.DeadlineAt)
				{
					ev.ModelIdx++;
					if (ev.ModelIdx >= def.Models.Length)
					{
						EvEnd("model did not load", now);
					}
					else
					{
						EvRequestModel(def, now);
					}
				}
				return;
			}
			uint grp = EvGroup(pl);
			float ph = N.Heading(pl);
			for (int i = 0; i < ev.Want; i++)
			{
				float side = ((float)i - (float)(ev.Want - 1) / 2f) * 4f;
				EventsCore.Ahead(pp.X, pp.Y, ph, EventsCore.SpawnM, side, out var x, out var y);
				float z = pp.Z;
				try
				{
					float gz = 0f;
					if (MISC.GET_GROUND_Z_FOR_3D_COORD(x, y, pp.Z + 3f, &gz, p4: false) && Math.Abs(gz - pp.Z) < 15f)
					{
						z = gz + 0.1f;
					}
				}
				catch
				{
				}
				int ped = N.CreatePed(ev.Model, x, y, z, (ph + 180f) % 360f);
				if (ped == 0 || N.IsDead(ped))
				{
					Log.Info("[EVENT] " + ev.Id + ": CREATE_PED gave no man (" + (i + 1) + "/" + ev.Want + ")");
					continue;
				}
				ev.Men.Add(ped);
				if (_evMenAt.Count > 100)
				{
					_evMenAt.Clear();
				}
				_evMenAt[ped] = now;
				uint outBefore = 0u;
				try
				{
					outBefore = N.GetMetaOutfitHash(ped);
				}
				catch
				{
				}
				bool varCalled = false;
				if (EventsCore.OutfitVariation)
				{
					try
					{
						PED._SET_RANDOM_OUTFIT_VARIATION(ped, p1: true);
						varCalled = true;
					}
					catch
					{
					}
				}
				ev.OutfitBefore.Add(outBefore);
				ev.VarCalled.Add(varCalled);
				if (grp != 0)
				{
					N.SetRelGroup(ped, grp);
				}
				N.GiveWeapon(ped, N.Hash((i % 2 == 0) ? "WEAPON_REVOLVER_CATTLEMAN" : "WEAPON_REPEATER_CARBINE"), 60);
			}
			N.ReleaseModel(ev.Model);
			if (ev.Men.Count == 0)
			{
				EvEnd("spawn failed", now);
				return;
			}
			foreach (int j in ev.Men)
			{
				try
				{
					N.CombatPed(j, pl);
				}
				catch
				{
				}
			}
			ev.Ready = true;
			ev.Made = ev.Men.Count;
			ev.VisDueAt = now + 2000;
			Log.Info(EventsCore.ReadyLine(ev.Id, ev.Made));
			EvVisCheck(ev, "spawn", pp);
			return;
		}
		if (!ev.VisDone && now >= ev.VisDueAt)
		{
			ev.VisDone = true;
			EvVisCheck(ev, "+2s", pp);
		}
		int living = 0;
		float nearest = 99999f;
		int[] array = ev.Men.ToArray();
		foreach (int k in array)
		{
			if (N.Exists(k) && !N.IsDead(k))
			{
				living++;
				float d = Dist(N.Coords(k), pp);
				if (d < nearest)
				{
					nearest = d;
				}
			}
		}
		string why = EventsCore.CleanupWhy(living, now - ev.Start, nearest, modelsLost: false);
		if (why != null)
		{
			EvEnd(why, now);
		}
	}

	private void EvVisCheck(EvRun ev, string when, Vector3 pp)
	{
		try
		{
			for (int i = 0; i < ev.Men.Count; i++)
			{
				int j = ev.Men[i];
				if (!N.Exists(j))
				{
					Log.Info(EventsCore.VisGoneLine(ev.Id, when, i + 1, ev.Men.Count, j));
					continue;
				}
				uint model = 0u;
				try
				{
					model = N.EntityModel(j);
				}
				catch
				{
				}
				uint outNow = 0u;
				try
				{
					outNow = N.GetMetaOutfitHash(j);
				}
				catch
				{
				}
				int vis = -1;
				try
				{
					vis = (ENTITY.IS_ENTITY_VISIBLE(j) ? 1 : 0);
				}
				catch
				{
				}
				int alpha = -1;
				try
				{
					alpha = ENTITY.GET_ENTITY_ALPHA(j);
				}
				catch
				{
				}
				bool mounted = false;
				try
				{
					mounted = PED.IS_PED_ON_MOUNT(j);
				}
				catch
				{
				}
				float d = 0f;
				try
				{
					d = Dist(N.Coords(j), pp);
				}
				catch
				{
				}
				Log.Info(EventsCore.VisLine(ev.Id, when, i + 1, ev.Men.Count, j, model, EventsCore.OutfitVariation, i < ev.VarCalled.Count && ev.VarCalled[i], (i < ev.OutfitBefore.Count) ? ev.OutfitBefore[i] : 0u, outNow, vis, alpha, mounted, d));
			}
		}
		catch (Exception ex)
		{
			Log.Info("[EVENT] VISCHECK " + when + " could not read: " + ex.Message);
		}
	}

	private void EvEnd(string why, int now)
	{
		EvRun ev = _ev;
		_ev = null;
		_evCoolUntil = now + 600000;
		if (ev == null)
		{
			return;
		}
		int pl = N.PlayerPed();
		Vector3 pp = ((pl != 0) ? N.Coords(pl) : default(Vector3));
		int removed = 0;
		int kept = 0;
		foreach (int i in ev.Men)
		{
			try
			{
				if (N.Exists(i))
				{
					bool held = _surrendered.ContainsKey(i) || _s.Find(i) != null;
					bool far = pl == 0 || Dist(N.Coords(i), pp) > 120f;
					if (!N.IsDead(i) && !held && far)
					{
						N.DeleteEntity(i);
						removed++;
					}
					else
					{
						kept++;
					}
				}
			}
			catch
			{
			}
		}
		Log.Info(EventsCore.EndLine(ev.Id, why, now - ev.Start) + " (removed " + removed + " far leftovers, left " + kept + " near / held / dead)");
	}

	internal static GritIn GritInputs(Config cfg, int ped)
	{
		GritIn g = new GritIn
		{
			Shock = 1,
			Pain = ""
		};
		try
		{
			g.InCombat = N.IsInCombatWith(ped, 0);
		}
		catch
		{
		}
		string q = null;
		try
		{
			if (WoundsBridge.Available())
			{
				q = WoundsBridge.Query(ped);
			}
		}
		catch
		{
		}
		if (q == null)
		{
			g.Adrenaline = g.InCombat;
			return g;
		}
		g.WoundsKnown = true;
		float blood = 100f;
		bool wounds = false;
		string[] array = q.Split(';');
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
					wounds = true;
				}
				else if (i == "pain")
				{
					g.Pain = v.Trim().ToLowerInvariant();
				}
			}
		}
		g.BloodLostPct = Math.Max(0f, Math.Min(100f, 100f - blood));
		g.Shock = ((g.BloodLostPct < cfg.WcShock2) ? 1 : ((g.BloodLostPct < cfg.WcShock3) ? 2 : ((g.BloodLostPct < cfg.WcShock4) ? 3 : 4)));
		g.Hit = wounds || g.BloodLostPct > 0.5f;
		g.Adrenaline = (g.Hit ? (g.Pain.Length == 0) : g.InCombat);
		return g;
	}

	private bool GritGivesUp(Session s)
	{
		int now = _s.Now;
		if (_grit.TryGetValue(s.Ped, out var c) && now - c.At < 400 && now >= c.At)
		{
			return c.Gives;
		}
		MindIn mi = MindOf(s, now);
		try
		{
			int pl = N.PlayerPed();
			mi.HitYou = N.HasBeenDamagedBy(pl, s.Ped);
		}
		catch
		{
		}
		GritIn g = GritInputs(Cfg, s.Ped);
		AdrFade.Apply(s.Ped, now, g);
		int grit;
		string why;
		bool gives = GiveUpGrit.GivesUp(mi, MindRulesNow(), g, s.Nem != null, out grit, out why);
		_grit[s.Ped] = new GritCache
		{
			At = now,
			Gives = gives,
			Grit = grit,
			Why = why
		};
		if (_grit.Count > 64)
		{
			_grit.Clear();
		}
		string key = (gives ? "Y" : "N") + grit + why.Length;
		if (!_gritLogged.TryGetValue(s.Ped, out var lk) || lk != key)
		{
			_gritLogged[s.Ped] = key;
			if (_gritLogged.Count > 64)
			{
				_gritLogged.Clear();
			}
			Log.Info("[GRIT] ped=" + s.Ped + " " + s.Class.ToString() + " " + (gives ? "GIVES UP" : "HOLDS") + ": " + why);
		}
		try
		{
			int th = -1;
			try
			{
				th = GiveUpGrit.Threshold(mi, s.Nem != null);
			}
			catch
			{
			}
			GritLogEmit("hold-up", s.Ped, s.Class.ToString(), mi.WeaponInHand, mi.WeaponInHand, gives ? "GIVES UP" : "HOLDS", grit, th, why);
		}
		catch
		{
		}
		return gives;
	}

	private bool InjuredGritGivesUp(int ped, int player, Qual q, int now)
	{
		NemInfo nem = null;
		try
		{
			nem = NemesisBridge.Lookup(ped, player, now, Cfg);
		}
		catch
		{
		}
		PedClass cls = PedClass.Enemy;
		try
		{
			cls = Classify(ped, player, out var _);
		}
		catch
		{
		}
		if (cls != PedClass.Lawman)
		{
			cls = PedClass.Enemy;
		}
		float dist = 99f;
		try
		{
			dist = HostageScript.DistTo(ped, N.Coords(player));
		}
		catch
		{
		}
		bool behind = IsBehind(ped, player);
		MindIn mi = new MindIn
		{
			Cls = (int)cls,
			SureSurrender = (behind && dist <= Cfg.IhCloseM),
			WeaponInHand = false,
			HeadAim = AimingAtHead(ped),
			FreshKill = false,
			HealthFrac = Math.Max(0f, Math.Min(1f, 1f - q.Loss / 100f)),
			Dist = dist,
			Allies = CountArmedAllies(ped, player, now),
			AimedMs = 0,
			Temper = ((nem != null) ? (nem.Temper ?? "") : ""),
			Fear = (nem?.Fear ?? (-1)),
			Bravery = (nem?.Bravery ?? (-1)),
			Anger = (nem?.Anger ?? (-1)),
			Hate = (nem?.Hate ?? (-1)),
			Grudge = (nem?.Grudge ?? (-1))
		};
		GritIn g = GritInputs(Cfg, ped);
		AdrFade.Apply(ped, now, g);
		int until;
		bool morale = _ihMoraleUntil.TryGetValue(ped, out until) && now < until;
		bool hitYou = false;
		try
		{
			hitYou = N.HasBeenDamagedBy(player, ped);
		}
		catch
		{
		}
		mi.HitYou = hitYou;
		int grit;
		string why;
		bool gives = InjuredGrit.GivesUp(mi, MindRulesNow(), g, nem != null, morale, hitYou, out grit, out why);
		_grit[ped] = new GritCache
		{
			At = now,
			Gives = gives,
			Grit = grit,
			Why = why
		};
		if (_grit.Count > 64)
		{
			_grit.Clear();
		}
		Log.Info("[GRIT] injured-holdup ped=" + ped + " " + cls.ToString() + " " + (gives ? "GIVES UP" : "HOLDS") + ": " + why + " [" + q.Why + "]");
		try
		{
			int th = -1;
			try
			{
				th = GiveUpGrit.Threshold(mi, nem != null);
			}
			catch
			{
			}
			bool gunH = false;
			try
			{
				gunH = N.HasWeaponInHand(ped);
			}
			catch
			{
			}
			GritLogEmit("injured-aim", ped, cls.ToString(), gunH, gunH, gives ? "GIVES UP" : "HOLDS", grit, th, why + " [" + q.Why + "]");
		}
		catch
		{
		}
		return gives;
	}

	private int GritOf(int ped)
	{
		if (!_grit.TryGetValue(ped, out var c))
		{
			return -1;
		}
		return c.Grit;
	}

	internal void GritLogEmit(string path, int ped, string cls, bool gun, bool armed, string verdict, int grit, int thr, string why)
	{
		if (!GritLogCore.Unified)
		{
			return;
		}
		try
		{
			int now = _s.Now;
			if (!_glLim.Allow(ped, GritLogCore.Key(path, verdict, grit, thr), now, out var note))
			{
				if (note != null)
				{
					Log.Info(note);
				}
				return;
			}
			if (note != null)
			{
				Log.Info(note);
			}
			int pl = N.PlayerPed();
			int mine = -1;
			int his = -1;
			int excl = 0;
			try
			{
				_exclSeen = 0;
				_exclAllySeen = 0;
				OddsFor(ped, N.RelGroup(ped), pl, Dist(N.Coords(pl), N.Coords(ped)) <= Cfg.SurroundRangeM, out mine, out his);
				excl = _exclSeen + _exclAllySeen;
			}
			catch
			{
				mine = (his = -1);
			}
			string pers = null;
			try
			{
				if (_pers.TryGetValue(ped, out var r) && r != null)
				{
					pers = r.Kind + "(seed " + r.Roll + ")";
				}
			}
			catch
			{
			}
			Log.Info(GritLogCore.Line(path, ped, cls, gun ? "gun in hand" : (armed ? "holstered" : "no gun"), pers, verdict, grit, thr, mine, his, excl, why, GritLogCore.HoldGate));
		}
		catch (Exception ex)
		{
			Log.Dbg("[GRIT-ALL] " + ex.Message);
		}
	}

	private void OddsSides(int ped, uint rel, int player, int crewNear, bool mikeCounts, out int mine, out int his)
	{
		his = 1;
		Vector3 b = N.Coords(ped);
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped p in allPeds)
		{
			if (p == null)
			{
				continue;
			}
			int h = p.Handle;
			if (h == 0 || h == player || h == ped || Dist(N.Coords(h), b) > Cfg.ResAllyRadius)
			{
				continue;
			}
			try
			{
				if (N.IsDead(h) || !N.IsHuman(h) || N.RelGroup(h) != rel || _s.Find(h) != null || _surrendered.ContainsKey(h))
				{
					continue;
				}
				goto IL_00ac;
			}
			catch
			{
			}
			continue;
			IL_00ac:
			if (Cfg.ExcludeTestRiders && IsTestRiderPed(h))
			{
				continue;
			}
			bool fights = false;
			try
			{
				fights = N.HasWeaponInHand(h) || N.IsArmed(h) || N.IsInCombatWith(h, player);
			}
			catch
			{
			}
			if (!fights)
			{
				continue;
			}
			float hf = 1f;
			try
			{
				int mx = N.MaxHealth(h);
				if (mx > 0)
				{
					hf = Math.Max(0f, Math.Min(1f, (float)N.Health(h) / (float)mx));
				}
			}
			catch
			{
			}
			if (hf > Cfg.AlliesHealthyHealth)
			{
				his++;
			}
		}
		mine = Math.Max(0, crewNear) + (mikeCounts ? 1 : 0);
	}

	public HoldUp(HostageScript s)
	{
		_s = s;
		_eCtrl = PromptControls.Joaat(string.IsNullOrWhiteSpace(Cfg.HoldUpControl) ? "INPUT_CONTEXT_Y" : Cfg.HoldUpControl.Trim());
		string[] array = (Cfg.LawRelGroups ?? "").Split(',');
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				_law.Add(PromptControls.Joaat(text.Trim()));
			}
		}
		array = (Cfg.CivRelGroups ?? "").Split(',');
		foreach (string text2 in array)
		{
			if (text2.Trim().Length > 0)
			{
				_civ.Add(PromptControls.Joaat(text2.Trim()));
			}
		}
		try
		{
			_courageIdx = 3;
		}
		catch
		{
		}
		array = new string[12]
		{
			"WEAPON_UNARMED", "WEAPON_LASSO", "WEAPON_LASSO_REINFORCED", "WEAPON_FISHINGROD", "WEAPON_KIT_BINOCULARS", "WEAPON_KIT_BINOCULARS_IMPROVED", "WEAPON_KIT_CAMERA", "WEAPON_KIT_CAMERA_ADVANCED", "WEAPON_MELEE_LANTERN", "WEAPON_MELEE_DAVY_LANTERN",
			"WEAPON_MELEE_LANTERN_ELECTRIC", "WEAPON_MELEE_TORCH"
		};
		foreach (string s2 in array)
		{
			_notAWeapon.Add(PromptControls.Joaat(s2));
		}
		Log.Info("HoldUp ready: control=" + Cfg.HoldUpControl + " (0x" + _eCtrl.ToString("X8") + ") gate=" + Cfg.GateVanillaControl + " freeze=" + Cfg.FreezeOnAim + " meter=" + Cfg.ShowMeter + " law=" + Cfg.LawRelGroups + " civ=" + Cfg.CivRelGroups + " courageAttr=" + _courageIdx);
	}

	internal void FillHeld(Dictionary<int, string> d, int player, int now)
	{
		if (_surrendered.Count <= 0)
		{
			return;
		}
		Vector3 p = N.Coords(player);
		foreach (KeyValuePair<int, Sur> kv in _surrendered)
		{
			if (N.Exists(kv.Key) && !N.IsDead(kv.Key))
			{
				if (Covered(kv.Key, kv.Value, now))
				{
					d[kv.Key] = "hands up, your gun on him";
				}
				else if (HostageScript.DistTo(kv.Key, p) <= Cfg.TalkStayM)
				{
					d[kv.Key] = "hands up, you are right there";
				}
			}
		}
	}

	internal IEnumerable<int> SurrenderedPeds()
	{
		List<int> i = new List<int>();
		foreach (KeyValuePair<int, Sur> kv in _surrendered)
		{
			if (!kv.Value.DownCaptive)
			{
				i.Add(kv.Key);
			}
		}
		return i;
	}

	internal bool SetKneel(int ped, bool on)
	{
		if (ped == 0 || !_surrendered.TryGetValue(ped, out var r) || !N.Exists(ped) || N.IsDead(ped))
		{
			return false;
		}
		if (r.DownCaptive)
		{
			return false;
		}
		if (r.Kneeling == on)
		{
			return true;
		}
		r.Kneeling = on;
		r.KneelLostSince = 0;
		r.AnimLostSince = 0;
		r.Entering = false;
		r.LastNear = Environment.TickCount;
		if (on)
		{
			N.RequestAnimDict(Cfg.KneelDict);
			KneelLock(ped, r, force: true);
			Log.Info("holdup: hands-up man ped=" + ped + " kneels (Outfit order) - held on his knees with " + Cfg.KneelDict + "/" + Cfg.KneelAnim);
		}
		else
		{
			try
			{
				N.StopAnim(ped, Cfg.KneelDict, Cfg.KneelAnim);
			}
			catch
			{
			}
			r.AnimMode = true;
			LockHandsUp(ped, N.PlayerPed(), r, first: false, useEnter: true);
			Log.Info("holdup: hands-up man ped=" + ped + " stands back up, hands up (kneel order off)");
		}
		return true;
	}

	internal bool IsKneeling(int ped)
	{
		if (ped != 0 && _surrendered.TryGetValue(ped, out var r))
		{
			return r.Kneeling;
		}
		return false;
	}

	private bool IsKneelPlaying(int ped)
	{
		try
		{
			return N.IsPlayingAnim(ped, Cfg.KneelDict, Cfg.KneelAnim);
		}
		catch
		{
			return false;
		}
	}

	private void KneelLock(int ped, Sur r, bool force)
	{
		SuppressFlee(ped);
		if (!N.AnimDictLoaded(Cfg.KneelDict))
		{
			N.RequestAnimDict(Cfg.KneelDict);
			return;
		}
		if (force || !IsKneelPlaying(ped))
		{
			float sp = 0f;
			try
			{
				sp = N.Speed(ped);
			}
			catch
			{
			}
			if (sp > Cfg.HoldWalkSpeed || N.IsFleeing(ped))
			{
				try
				{
					N.ClearTasks(ped);
				}
				catch
				{
				}
				N.StandStill(ped, -1);
			}
			N.PlayAnim(ped, Cfg.KneelDict, Cfg.KneelAnim, -1, 1, null);
		}
		N.KeepTask(ped, on: true);
	}

	private void KneelTick(int ped, Sur r, int now)
	{
		if (IsKneelPlaying(ped))
		{
			r.KneelLostSince = 0;
		}
		else if (r.KneelLostSince == 0)
		{
			r.KneelLostSince = now;
		}
		else if (now - r.KneelLostSince >= Cfg.KneelLostGraceMs)
		{
			r.KneelLostSince = 0;
			KneelLock(ped, r, force: true);
			Log.Dbg("holdup: re-issued kneel on ped=" + ped + " (clip had stopped)");
		}
	}

	internal bool IsSurrendered(int ped)
	{
		if (ped != 0)
		{
			if (!ReArmGuardRule.Enabled)
			{
				return _surrendered.ContainsKey(ped);
			}
			return IsHandsUpTrusted(ped);
		}
		return false;
	}

	internal void Forget(int ped)
	{
		if (_surrendered.ContainsKey(ped))
		{
			_s.SgRestore(ped, "hold forgotten");
		}
		_surrendered.Remove(ped);
		CrewForget(ped);
		_mem.Remove(ped);
		if (_cur != null && _cur.Ped == ped)
		{
			_cur = null;
		}
	}

	internal int NearestSurrendered(Vector3 ppos, float maxDist)
	{
		int result = 0;
		float num = maxDist;
		foreach (int key in _surrendered.Keys)
		{
			if (N.Exists(key) && !N.IsDead(key) && !_surrendered[key].DownCaptive && !HostageScript.WoundsOut(key, out var _))
			{
				float num2 = HostageScript.DistTo(key, ppos);
				if (num2 <= num)
				{
					num = num2;
					result = key;
				}
			}
		}
		return result;
	}

	public void Tick(int now)
	{
		int num = ((_lastFrame != 0) ? (now - _lastFrame) : 0);
		if (num < 0 || num > 250)
		{
			num = 0;
		}
		_lastFrame = now;
		NemesisBridge.Poll(now, Cfg);
		RdrfrAnimTick(now);
		int num2 = N.PlayerPed();
		if (num2 == 0 || N.IsDead(num2))
		{
			if (_cur != null)
			{
				EndSession("player dead", unfreeze: true);
			}
			return;
		}
		try
		{
			InjuredHoldTick(now, num2);
			BraveTick0149(now, num2);
		}
		catch (Exception ex)
		{
			Log.Error("injured-holdup: " + ex.Message);
		}
		if (now >= _nextMaint || now < _nextMaint - 5000)
		{
			_nextMaint = now + 500;
			MaintainSurrendered(num2, now);
		}
		if (Cfg.BlockRobOnHandsUp && NearestSurrendered(N.Coords(num2), Cfg.BlockRobRadius + 1f) != 0)
		{
			_s.DisableRobControls();
		}
		if (_waitERelease && (Cfg.HoldUpEKey || Cfg.RdrfrMode))
		{
			N.DisableControl(_eCtrl);
			if (!N.DisabledPressed(_eCtrl) || now > _gateUntilRelease)
			{
				_waitERelease = false;
			}
		}
		bool flag = N.IsFreeAiming() || N.IsTargettingAnything();
		if (!flag && _cur == null)
		{
			if (_lastAimed != 0)
			{
				_lastAimed = 0;
				LogAim(0, "not aiming", null);
			}
			return;
		}
		Vector3 ppos = N.Coords(num2);
		if (flag && (now >= _nextScan || now < _nextScan - 10000))
		{
			_nextScan = now + Cfg.ScanIntervalMs;
			Scan(num2, ppos, now);
		}
		if (now >= _nextAcquire || now < _nextAcquire - 5000)
		{
			_nextAcquire = now + Cfg.AcquireIntervalMs;
			Acquire(num2, ppos, flag, now);
		}
		Session cur = _cur;
		if (cur == null)
		{
			return;
		}
		if (!N.Exists(cur.Ped) || N.IsDead(cur.Ped))
		{
			EndSession("target dead/gone", unfreeze: false);
			return;
		}
		if (N.IsPlayerCarryingOrPickingUp(cur.Ped, num2))
		{
			EndSession("target carried", unfreeze: false);
			return;
		}
		bool flag2 = _lastAimed == cur.Ped;
		if (flag2)
		{
			cur.LastAimedAt = now;
		}
		if (TryFinishHoldUp(cur, num2, now))
		{
			return;
		}
		if (!flag2 && now - cur.LastAimedAt > (cur.Frozen ? Math.Max(Cfg.AimGraceMs, Cfg.FrozenAimGraceMs) : Cfg.AimGraceMs) && cur.ReactAt == 0 && cur.DrawAt == 0)
		{
			EndSession("aim lost", unfreeze: true);
			return;
		}
		if (flag2 && !cur.Refused)
		{
			SimpleDraw(cur);
		}
		if (Cfg.RdrfrMode)
		{
			RdrfrTick(cur, num2, flag2, now);
			return;
		}
		bool flag3 = false;
		bool flag4 = Cfg.HoldUpEKey && Cfg.GateVanillaControl && !cur.Refused && cur.RemainingMs > 0f;
		if (Cfg.HoldUpEKey)
		{
			if (flag4)
			{
				N.DisableControl(_eCtrl);
				if (N.DisabledJustPressed(_eCtrl) || N.DisabledPressed(_eCtrl))
				{
					flag3 = true;
				}
			}
			else if (N.ControlPressed(_eCtrl) || N.DisabledPressed(_eCtrl))
			{
				flag3 = true;
			}
		}
		bool eTap = false;
		try
		{
			eTap = N.DisabledJustPressed(_eCtrl) || Function.Call<bool>(6342219533232326959uL, new InputArgument[2] { 0, _eCtrl });
		}
		catch
		{
		}
		if (Cfg.HoldUpEKey && eTap && flag2 && !cur.Refused && cur.RemainingMs > 0f)
		{
			bool soft = cur.Class == PedClass.Civilian && !cur.WeaponInHand && !DrawsOnYou(cur);
			float before = cur.RemainingMs;
			if (soft && Cfg.EInstantCivilian)
			{
				cur.RemainingMs = 0f;
			}
			else if (cur.Class == PedClass.Civilian || cur.Class == PedClass.Armed || IntimidationAllowed(cur))
			{
				cur.RemainingMs = Math.Max(0f, cur.RemainingMs - cur.BaseMs * Cfg.EDemandChunk);
			}
			Log.Info("holdup: E demand press on ped=" + cur.Ped + " class=" + cur.Class.ToString() + " gun=" + cur.WeaponInHand + ((soft && Cfg.EInstantCivilian) ? " -> hands up now" : " -> chunk") + " remaining " + (int)before + " -> " + (int)cur.RemainingMs + "/" + (int)cur.BaseMs + " ms");
		}
		if (flag3 && !cur.Demanded)
		{
			cur.Demanded = true;
			Log.Dbg("holdup: E demand on ped=" + cur.Ped + " class=" + cur.Class.ToString() + " remaining=" + (int)cur.RemainingMs + "/" + (int)cur.BaseMs + "ms gated=" + flag4);
			if ((cur.Class == PedClass.Enemy || cur.Class == PedClass.Lawman) && IntimidationAllowed(cur) && !cur.Frozen)
			{
				Freeze(cur, num2);
			}
		}
		if (cur.DrawAt != 0 && now >= cur.DrawAt && !cur.Refused)
		{
			DrawOnPlayer(cur, num2, now);
			return;
		}
		if (flag2 && num > 0 && !cur.Refused)
		{
			if (cur.Class == PedClass.Civilian || cur.Class == PedClass.Armed || (cur.Demanded && IntimidationAllowed(cur)))
			{
				float num3 = 1f;
				if (cur.HeadAim)
				{
					num3 *= Cfg.HeadAimFactor;
				}
				if (cur.Dist <= Cfg.CloseDistance)
				{
					num3 *= Cfg.CloseFactor;
				}
				else if (cur.Dist >= Cfg.FarAimDistance)
				{
					num3 *= Cfg.FarAimFactor;
				}
				if (cur.Melee)
				{
					num3 *= Cfg.MeleeFactor;
				}
				num3 = ((!flag3) ? (num3 * Cfg.PassiveAimFactor) : (num3 * Cfg.DemandFactor));
				if (cur.SureSurrender)
				{
					num3 *= Cfg.BehindFactor;
				}
				cur.RemainingMs = Math.Max(0f, cur.RemainingMs - (float)num * num3);
			}
			bool flag5 = cur.Demanded && RefuseCondition(cur);
			if (flag5)
			{
				cur.RefuseMs += num;
			}
			else
			{
				cur.RefuseMs = Math.Max(0, cur.RefuseMs - num);
			}
			int refuseAfter = Cfg.RefuseAfterMs;
			if (cur.WeaponInHand && Cfg.ArmedRefuseEnabled)
			{
				refuseAfter = ((cur.Class == PedClass.Civilian) ? Cfg.CivilianArmedRefuseAfterMs : Cfg.ArmedRefuseAfterMs);
			}
			if (cur.Temper == "hothead" || DrawsOnYou(cur))
			{
				refuseAfter = (int)((float)refuseAfter * Cfg.HotheadRefuseFactor);
			}
			if (Cfg.RefuseEnabled && flag5 && cur.RefuseMs >= refuseAfter)
			{
				Refuse(cur, num2, now);
				return;
			}
		}
		if (!TryFinishHoldUp(cur, num2, now) && flag2)
		{
			DrawMeter(cur);
		}
	}

	private void Acquire(int player, Vector3 ppos, bool aiming, int now)
	{
		int num = 0;
		string via = null;
		if (aiming)
		{
			try
			{
				num = AimScan.Find(player, ppos, Cfg.HoldUpRange, now, Cfg.UseFreeAimNative);
				via = AimScan.LastVia;
			}
			catch (Exception ex)
			{
				Log.Dbg("aim scan threw: " + ex.Message);
			}
		}
		string text = Validate(num, player, ppos, now);
		int num2 = ((text == null) ? num : 0);
		if (num != _lastAimLog)
		{
			LogAim(num, text ?? "ok", via);
		}
		_lastAimed = num2;
		if (num2 != 0)
		{
			if (_cur != null && _cur.Ped != num2)
			{
				EndSession("switched target", unfreeze: true);
			}
			if (_cur == null)
			{
				StartSession(num2, player, ppos, now);
			}
			else
			{
				Refresh(_cur, player, ppos);
			}
		}
	}

	private void LogAim(int e, string why, string via)
	{
		_lastAimLog = e;
		if (!Log.Debug)
		{
			return;
		}
		if (e == 0)
		{
			Log.Dbg("aim: no entity (" + why + ")");
			return;
		}
		string text = "";
		try
		{
			if (N.Exists(e) && N.IsPed(e))
			{
				text = " human=" + N.IsHuman(e) + " rel=0x" + N.RelGroup(e).ToString("X8") + " relToPlayer=" + N.Relationship(e, N.PlayerPed()) + " combat=" + N.IsInCombatWith(e, N.PlayerPed()) + " armed=" + N.IsArmed(e) + " intimidated=" + N.IsIntimidated(e) + " fleeing=" + N.IsFleeing(e) + " dist=" + HostageScript.DistTo(e, N.Coords(N.PlayerPed())).ToString("0.0");
			}
		}
		catch
		{
		}
		Log.Dbg("aim: entity=" + e + " via=" + via + " -> " + why + text);
	}

	private string Validate(int e, int player, Vector3 ppos, int now)
	{
		if (e == 0)
		{
			return "nothing under the aim";
		}
		uint num = 0u;
		try
		{
			num = N.CurrentWeapon(player);
		}
		catch
		{
		}
		if (num != _lastHeldLog)
		{
			_lastHeldLog = num;
			Log.Dbg("player held weapon=0x" + num.ToString("X8"));
		}
		if (num == 0 || _notAWeapon.Contains(num))
		{
			return "no weapon drawn (focus/lasso, not a hold-up) weapon=0x" + num.ToString("X8");
		}
		if (e == player || !N.Exists(e) || !N.IsPed(e))
		{
			return "not a ped";
		}
		if (!N.IsHuman(e) || N.IsPlayerPed(e))
		{
			return "not a human npc";
		}
		if (N.IsDead(e) || N.IsFatallyInjured(e))
		{
			return "dead/dying";
		}
		if (HostageScript.DistTo(e, ppos) > Cfg.HoldUpRange)
		{
			return "beyond HoldUpRange";
		}
		if (_s.Find(e) != null)
		{
			return "already our hostage";
		}
		if (_surrendered.ContainsKey(e))
		{
			if (!IsHandsUpTrusted(e))
			{
				return "has a weapon in hand again - not surrendered (0.6.138 [REARM])";
			}
			return "already has hands up";
		}
		if (Cfg.EndHoldUpWhenDown && OnGround(e) && HostageScript.WoundsCantStand(e, out var downWhy))
		{
			return "down for real per Wounds (" + downWhy + ") - pick up / hogtie are the game's";
		}
		if (_refusedUntil.TryGetValue(e, out var value) && now < value)
		{
			return "refused recently";
		}
		if (N.IsHogtied(e) || N.IsBeingHogtied(e) || N.IsPedInWrithe(e))
		{
			return "hogtied/downed (use Take hostage)";
		}
		if (N.IsOnMount(e))
		{
			return "mounted";
		}
		if (N.IsPlayerCarryingOrPickingUp(e, player))
		{
			return "carried";
		}
		if (!_s.HoldUpAllowed())
		{
			return "captures blocked (mission / other mod / kill switch)";
		}
		if (IsOutfitCaptive(e))
		{
			return "outfit captive";
		}
		return null;
	}

	private static bool IsOutfitCaptive(int ped)
	{
		if (ped == 0)
		{
			return false;
		}
		int now = Environment.TickCount;
		if (_outfitCaptive == null && (now - _outfitCaptiveAt > 2000 || now < _outfitCaptiveAt - 5000))
		{
			_outfitCaptiveAt = now;
			try
			{
				_outfitCaptive = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsCaptive") as Func<int, bool>;
			}
			catch
			{
			}
		}
		try
		{
			return _outfitCaptive != null && _outfitCaptive(ped);
		}
		catch
		{
			return false;
		}
	}

	private PedClass Classify(int ped, int player, out uint rel)
	{
		rel = N.RelGroup(ped);
		int num = N.Relationship(ped, player);
		bool flag = false;
		try
		{
			flag = N.IsGroupMember(ped, N.PlayerGroup());
		}
		catch
		{
		}
		if (flag)
		{
			return PedClass.Friendly;
		}
		if (_law.Contains(rel))
		{
			return PedClass.Lawman;
		}
		if (N.IsInCombatWith(ped, player) || num == 5)
		{
			return PedClass.Enemy;
		}
		if (N.IsArmed(ped) || N.HasWeaponInHand(ped))
		{
			return PedClass.Armed;
		}
		return PedClass.Civilian;
	}

	internal void NoteApiReleased(int ped)
	{
		if (ped != 0)
		{
			_apiReleasedAt[ped] = _s.Now;
		}
	}

	private void StartSession(int ped, int player, Vector3 ppos, int now)
	{
		if (_apiReleasedAt.TryGetValue(ped, out var relAt))
		{
			if (now - relAt < Cfg.ApiReleaseNoHoldupMs)
			{
				return;
			}
			_apiReleasedAt.Remove(ped);
		}
		if (_s.Cfg.BodyStateGates && HostageScript.WoundsOut(ped, out var bs))
		{
			_s.LogRlPublic("hu-out" + ped, 10000, "holdup: ped=" + ped + " is " + bs + " (Wounds) - no Hands Up, vanilla pick up / hogtie");
			return;
		}
		if (KatHold.IsStory(ped))
		{
			_s.LogRlPublic("story" + ped, 10000, "holdup: ped=" + ped + " is a story character - vanilla only (hub: mods never touch mission characters)");
			return;
		}
		uint rel;
		PedClass pedClass = Classify(ped, player, out rel);
		if (pedClass == PedClass.Friendly)
		{
			Log.Dbg("holdup: ped=" + ped + " is friendly, vanilla only");
			return;
		}
		Session session = new Session
		{
			Ped = ped,
			Class = pedClass,
			RelGroup = rel,
			StartedAt = now,
			LastAimedAt = now
		};
		session.Temper = ReadTemper(ped);
		try
		{
			session.Courage = Math.Max(0, Math.Min(10, N.AttributeRank(ped, _courageIdx)));
		}
		catch
		{
			session.Courage = 0;
		}
		try
		{
			session.Nem = NemesisBridge.Lookup(ped, player, now, Cfg) ?? new NemInfo();
		}
		catch (Exception ex)
		{
			session.Nem = new NemInfo();
			Log.Dbg("nemesis lookup threw: " + ex.Message);
		}
		if (session.Nem.Temper != null)
		{
			session.Temper = session.Nem.Temper;
		}
		try
		{
			session.Personality = PersonalityOf(ped, player, now);
		}
		catch
		{
			session.Personality = null;
		}
		session.CourageUsed = session.Nem.Bravery < 0 || Cfg.GameCourageWithNemesis;
		session.NemFactor = ComputeNemFactor(session.Nem);
		session.Allies = CountAllies(ped, rel, player);
		session.UnarmedMates = UnarmedMatesCount0135(ped, rel, player);
		UpdateSurround(session, player);
		Refresh(session, player, ppos);
		session.BaseMs = ComputeBase(session);
		session.RemainingMs = session.BaseMs;
		if (_mem.TryGetValue(ped, out var value) && now - value.At <= Cfg.ResolveMemoryMs)
		{
			session.RemainingMs = session.BaseMs * value.RemainingFrac;
		}
		if (!Cfg.HoldUpEKey && !Cfg.RdrfrMode)
		{
			session.Demanded = true;
		}
		ApproachAndDrawRoll(session, player, now);
		if (Cfg.RdrfrMode && session.DrawAt != 0)
		{
			session.PendingDrawMs = Math.Max(1, session.DrawAt - now);
			session.DrawAt = 0;
		}
		_cur = session;
		Log.Info("holdup: MIND ped=" + ped + " class=" + pedClass.ToString() + " " + NemText(session) + " courage=" + session.Courage + (session.CourageUsed ? "(used)" : "(ignored, Nemesis bravery known)") + " base=" + (int)session.BaseMs + "ms refuseNow=" + RefuseCondition(session) + " bridge[" + NemesisBridge.Status + "]");
		Log.Info("holdup: START ped=" + ped + " class=" + pedClass.ToString() + " " + GiveUpMind.PressureFacts(MindOf(session, now), MindRulesNow()) + (string.IsNullOrEmpty(session.SurroundWho) ? "" : ("; " + session.SurroundWho)) + " freshKill=" + session.FreshKill + " head=" + session.HeadAim + " dist=" + session.Dist.ToString("0.0") + " gunInHand=" + session.WeaponInHand + " refuseNow=" + RefuseCondition(session) + " intimidationOk=" + IntimidationAllowed(session));
		Log.Dbg("holdup: START ped=" + ped + " class=" + pedClass.ToString() + " rel=0x" + rel.ToString("X8") + " temper=" + session.Temper + " courage=" + session.Courage + " health=" + session.HealthFrac.ToString("0.00") + " allies=" + session.Allies + " freshKill=" + session.FreshKill + " head=" + session.HeadAim + " dist=" + session.Dist.ToString("0.0") + " combat=" + session.InCombat + " melee=" + session.Melee + " gunInHand=" + session.WeaponInHand + " base=" + (int)session.BaseMs + "ms remaining=" + (int)session.RemainingMs + " pressure=" + PressurePoints(session, now) + "/" + RequiredPressure(session) + " refuseNow=" + RefuseCondition(session) + " intimidationOk=" + IntimidationAllowed(session));
		if (!Cfg.RdrfrMode)
		{
			if (Cfg.FreezeOnAim && (pedClass == PedClass.Civilian || pedClass == PedClass.Armed) && !session.InCombat)
			{
				Freeze(session, player);
			}
			else if (!Cfg.HoldUpEKey && (pedClass == PedClass.Enemy || pedClass == PedClass.Lawman) && IntimidationAllowed(session))
			{
				Freeze(session, player);
			}
		}
		if ((pedClass == PedClass.Enemy || pedClass == PedClass.Lawman) && !IntimidationAllowed(session) && (!_noHintUntil.TryGetValue(ped, out var value2) || now > value2))
		{
			_noHintUntil[ped] = now + 15000;
			_s.Hint((pedClass == PedClass.Lawman) ? "A lawman with backup won't give up. Wound him or get him alone." : "He's fighting with friends around. Wound him, drop a friend, or aim at his head.");
		}
	}

	private void Refresh(Session s, int player, Vector3 ppos)
	{
		s.Dist = HostageScript.DistTo(s.Ped, ppos);
		int num = N.Health(s.Ped);
		int num2 = 0;
		try
		{
			num2 = N.MaxHealth(s.Ped);
		}
		catch
		{
		}
		float num3 = ((num2 > 0) ? Math.Max(0f, Math.Min(1f, (float)num / (float)num2)) : 1f);
		string wcWhy;
		float wc = HoldUpWounds.Condition(Cfg, s.Ped, _s.Now, out wcWhy);
		if (wc >= 0f)
		{
			num3 = wc;
			HoldUpWounds.LogIfChanged(s.Ped, wc, wcWhy, "ped " + s.Ped);
		}
		s.InCombat = N.IsInCombatWith(s.Ped, player);
		s.HeadAim = AimingAtHead(s.Ped);
		uint num4 = 0u;
		try
		{
			num4 = N.CurrentWeapon(player);
		}
		catch
		{
		}
		s.Melee = num4 == 0 || N.IsMeleeWeapon(num4);
		s.FreshKill = FreshKill(_s.Now);
		bool gun = false;
		try
		{
			gun = N.HasWeaponInHand(s.Ped);
		}
		catch
		{
		}
		try
		{
			s.UnarmedGun = UnarmedCore.Eligible(UnarmedCore.Enabled, gun, N.IsArmed(s.Ped), !s.Melee && !_notAWeapon.Contains(num4));
		}
		catch
		{
			s.UnarmedGun = false;
		}
		if (s.BaseMs > 0f && gun != s.WeaponInHand)
		{
			s.WeaponInHand = gun;
			Rebase(s, "weapon in hand");
		}
		else
		{
			s.WeaponInHand = gun;
		}
		if (s.BaseMs > 0f && Math.Abs(num3 - s.HealthFrac) > 0.05f)
		{
			s.HealthFrac = num3;
			Rebase(s, "health");
		}
		else
		{
			s.HealthFrac = num3;
		}
	}

	private void Rebase(Session s, string why)
	{
		float num = ((s.BaseMs > 0f) ? (s.RemainingMs / s.BaseMs) : 1f);
		float num2 = ComputeBase(s);
		if (!(Math.Abs(num2 - s.BaseMs) < 1f))
		{
			Log.Dbg("holdup: rebase (" + why + ") ped=" + s.Ped + " " + (int)s.BaseMs + " -> " + (int)num2 + "ms");
			s.BaseMs = num2;
			s.RemainingMs = num2 * num;
		}
	}

	private float ComputeBase(Session s)
	{
		float num = (float)(s.Class switch
		{
			PedClass.Lawman => Cfg.LawmanMs, 
			PedClass.Enemy => Cfg.EnemyMs, 
			PedClass.Armed => Cfg.ArmedMs, 
			_ => Cfg.CivilianMs, 
		}) + (s.CourageUsed ? ((float)(s.Courage * Cfg.CourageMsPerRank)) : 0f);
		if (s.Class != 0)
		{
			num += (float)(Math.Min(s.Allies, Cfg.MaxAllies) * Cfg.AllyMs);
		}
		if (s.Temper == "coward")
		{
			num *= Cfg.CowardFactor;
		}
		else if (s.Temper == "loyal")
		{
			num *= Cfg.LoyalFactor;
		}
		else if (s.Temper == "hothead")
		{
			num *= Cfg.HotheadFactor;
		}
		else if (s.Temper == "proud")
		{
			num *= Cfg.ProudFactor;
		}
		else if (s.Temper == "cold")
		{
			num *= Cfg.ColdFactor;
		}
		else if (s.Temper == "greedy")
		{
			num *= Cfg.GreedyFactor;
		}
		else if (s.Temper == "drifter")
		{
			num *= Cfg.DrifterFactor;
		}
		num *= ((s.Class == PedClass.Civilian) ? Math.Min(s.NemFactor, Cfg.CivilianNemesisMaxFactor) : s.NemFactor);
		num *= Cfg.HealthFloor + (1f - Cfg.HealthFloor) * s.HealthFrac;
		if (s.FreshKill)
		{
			num *= Cfg.FreshKillFactor;
		}
		if (s.InCombat)
		{
			num *= Cfg.InCombatFactor;
		}
		if (s.WeaponInHand)
		{
			num *= Cfg.ArmedInHandFactor;
			float num2 = num;
			num = num2 * s.Class switch
			{
				PedClass.Lawman => Cfg.LawArmedInHandFactor, 
				PedClass.Enemy => Cfg.EnemyArmedInHandFactor, 
				PedClass.Armed => Cfg.ArmedClassInHandFactor, 
				_ => Cfg.CivilianArmedInHandFactor, 
			};
		}
		return Math.Max(0f, num);
	}

	internal MindRules MindRulesNow()
	{
		return new MindRules
		{
			CloseDistance = Cfg.CloseDistance,
			ArmedPressureHealth = Cfg.ArmedPressureHealth,
			LawWoundedHealth = Cfg.LawWoundedHealth,
			EnemyWoundedHealth = Cfg.EnemyWoundedHealth,
			RefuseHealth = Cfg.RefuseHealth,
			ArmedMinAimMs = Cfg.ArmedMinAimMs,
			FearPressureAt = Cfg.FearPressureAt,
			FearBreaksAt = Cfg.FearBreaksAt,
			AngerDrawAt = Cfg.AngerDrawAt,
			BraveryDrawAt = Cfg.BraveryDrawAt,
			RefuseAllies = Cfg.RefuseAllies,
			LawMinPressure = Cfg.LawMinPressure,
			EnemyMinPressure = Cfg.EnemyMinPressure,
			ArmedClassMinPressure = Cfg.ArmedClassMinPressure,
			ArmedMinPressure = Cfg.ArmedMinPressure,
			ArmedRequirePressure = Cfg.ArmedRequirePressure,
			ArmedRefuseEnabled = Cfg.ArmedRefuseEnabled,
			SurroundPressure = Cfg.SurroundPressure,
			AlliesOutnumberedIgnored = Cfg.AlliesOutnumberedIgnored,
			OutnumberRatio = Cfg.OutnumberRatio,
			SurroundNear = Cfg.SurroundNear,
			SurroundMid = Cfg.SurroundMid,
			SurroundFull = Cfg.SurroundFull,
			SurroundRangeM = Cfg.SurroundRangeM,
			AlliesHealthyHealth = Cfg.AlliesHealthyHealth,
			SurroundAimNearMs = Cfg.SurroundAimNearMs,
			SurroundAimMidMs = Cfg.SurroundAimMidMs,
			SurroundAimFullMs = Cfg.SurroundAimFullMs,
			SurroundFearSkipAt = Cfg.SurroundFearSkipAt
		};
	}

	private static MindIn MindOf(Session s, int now)
	{
		NemInfo i = s.Nem;
		return new MindIn
		{
			Ped = s.Ped,
			Cls = (int)s.Class,
			SureSurrender = s.SureSurrender,
			WeaponInHand = s.WeaponInHand,
			HeadAim = s.HeadAim,
			FreshKill = s.FreshKill,
			HealthFrac = s.HealthFrac,
			Dist = s.Dist,
			Allies = s.Allies,
			UnarmedMates = s.UnarmedMates,
			AimedMs = now - s.StartedAt,
			Temper = s.Temper,
			CrewNear = s.CrewNear,
			HealthyAllies = s.HealthyAllies,
			Personality = s.Personality,
			Unarmed = s.UnarmedGun,
			OddsMine = s.OddsMine,
			OddsHis = s.OddsHis,
			Fear = (i?.Fear ?? (-1)),
			Bravery = (i?.Bravery ?? (-1)),
			Anger = (i?.Anger ?? (-1)),
			Hate = (i?.Hate ?? (-1)),
			Grudge = (i?.Grudge ?? (-1))
		};
	}

	private int RequiredPressure(Session s)
	{
		return GiveUpMind.RequiredPressure(MindOf(s, _s.Now), MindRulesNow());
	}

	private int PressurePoints(Session s, int now)
	{
		return GiveUpMind.PressurePoints(MindOf(s, now), MindRulesNow());
	}

	private bool HasEnoughPressure(Session s, int now)
	{
		return GiveUpMind.HasEnoughPressure(MindOf(s, now), MindRulesNow());
	}

	private bool IntimidationAllowed(Session s)
	{
		if (!GritRules.Enabled)
		{
			return GiveUpMind.IntimidationAllowed(MindOf(s, _s.Now), MindRulesNow());
		}
		return GritGivesUp(s);
	}

	private bool RefuseCondition(Session s)
	{
		if (!GritRules.Enabled)
		{
			return GiveUpMind.RefuseCondition(MindOf(s, _s.Now), MindRulesNow(), s.Nem != null);
		}
		MindIn i = MindOf(s, _s.Now);
		MindRules r = MindRulesNow();
		if (i.SureSurrender)
		{
			return false;
		}
		if (!GritRules.IsLayered && i.WeaponInHand && r.ArmedRefuseEnabled && i.HealthFrac >= r.RefuseHealth && !GiveUpMind.HasEnoughPressure(i, r))
		{
			return true;
		}
		if (i.Cls == 0)
		{
			return false;
		}
		return !GritGivesUp(s);
	}

	private bool AimingAtHead(int ped)
	{
		try
		{
			Vector3 vector3 = N.BoneCoords(ped, 21030);
			Vector3 vector2 = N.CamCoord();
			Vector3 vector4 = N.CamRot();
			double num = (double)vector4.X * Math.PI / 180.0;
			double num4 = (double)vector4.Z * Math.PI / 180.0;
			float num5 = (float)((0.0 - Math.Sin(num4)) * Math.Cos(num));
			float num6 = (float)(Math.Cos(num4) * Math.Cos(num));
			float num7 = (float)Math.Sin(num);
			float num8 = vector3.X - vector2.X;
			float num9 = vector3.Y - vector2.Y;
			float num10 = vector3.Z - vector2.Z;
			float num11 = num8 * num5 + num9 * num6 + num10 * num7;
			if (num11 <= 0f)
			{
				return false;
			}
			float num12 = num8 - num5 * num11;
			float num2 = num9 - num6 * num11;
			float num3 = num10 - num7 * num11;
			return (float)Math.Sqrt(num12 * num12 + num2 * num2 + num3 * num3) <= Cfg.HeadAimRadius + 0.01f * num11;
		}
		catch
		{
			return false;
		}
	}

	private int EffAnger(NemInfo n)
	{
		if (n == null)
		{
			return -1;
		}
		return Math.Max(n.Anger, Math.Max(n.Hate, n.Grudge));
	}

	private bool Terrified(Session s)
	{
		if (s.Nem != null)
		{
			return GiveUpMind.Terrified(MindOf(s, _s.Now), MindRulesNow());
		}
		return false;
	}

	private bool DrawsOnYou(Session s)
	{
		return GiveUpMind.DrawsOnYou(MindOf(s, _s.Now), MindRulesNow(), s.Nem != null);
	}

	private float ComputeNemFactor(NemInfo n)
	{
		if (n == null)
		{
			return 1f;
		}
		float f = 1f;
		if (n.Fear >= 0)
		{
			f *= 1f - Cfg.FearWeight * (float)n.Fear / 100f;
		}
		if (n.Bravery >= 0)
		{
			f *= 1f + Cfg.BraveryWeight * (float)(n.Bravery - 50) / 50f;
		}
		int anger = EffAnger(n);
		if (anger >= 0)
		{
			f *= 1f + Cfg.AngerWeight * (float)anger / 100f;
		}
		return Math.Max(Cfg.NemesisMinFactor, Math.Min(Cfg.NemesisMaxFactor, f));
	}

	private string NemText(Session s)
	{
		NemInfo i = s.Nem ?? new NemInfo();
		return "nem=" + i.Source + ((i.Name != null) ? (" name='" + i.Name + "'") : "") + " temper=" + (s.Temper ?? "n/a") + " fear=" + i.Fear + " bravery=" + i.Bravery + " anger=" + i.Anger + " hate=" + i.Hate + " grudge=" + i.Grudge + " aggr=" + i.Aggression + " mot(f/a/b)=" + i.MotFear.ToString("0.00", CultureInfo.InvariantCulture) + "/" + i.MotAnger.ToString("0.00", CultureInfo.InvariantCulture) + "/" + i.MotBrave.ToString("0.00", CultureInfo.InvariantCulture) + (i.MindsApplied ? "(minds)" : "") + " nemFactor=" + s.NemFactor.ToString("0.00", CultureInfo.InvariantCulture) + " drawsOnYou=" + DrawsOnYou(s) + " terrified=" + Terrified(s);
	}

	private string ReadTemper(int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("Nemesis.TemperOf") is Func<int, string> func)
			{
				string text = (func(ped) ?? "").Trim().ToLowerInvariant();
				switch (text)
				{
				case "coward":
				case "loyal":
				case "hothead":
					return text;
				}
			}
		}
		catch
		{
		}
		return "n/a";
	}

	private void Scan(int player, Vector3 ppos, int now)
	{
		int num = 0;
		Session cur = _cur;
		Vector3 b = ((cur != null && N.Exists(cur.Ped)) ? N.Coords(cur.Ped) : ppos);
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
			Vector3 a = N.Coords(handle);
			if (N.IsDead(handle))
			{
				if (!_deadSeen.ContainsKey(handle) && Dist(a, ppos) <= Cfg.FreshKillRadius && N.IsHuman(handle) && N.SourceOfDeath(handle) == player)
				{
					_deadSeen[handle] = now;
					Log.Dbg("holdup: fresh kill seen ped=" + handle);
				}
			}
			else if (cur != null && handle != cur.Ped && Dist(a, b) <= Cfg.ResAllyRadius && N.IsHuman(handle) && N.RelGroup(handle) == cur.RelGroup && N.IsArmed(handle) && _s.Find(handle) == null)
			{
				num++;
			}
		}
		if (_deadSeen.Count > 0)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, int> item in _deadSeen)
			{
				if (now - item.Value > 120000)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				_deadSeen.Remove(item2);
			}
		}
		if (cur != null)
		{
			bool flag = FreshKill(now);
			if (num != cur.Allies || flag != cur.FreshKill)
			{
				cur.Allies = num;
				cur.FreshKill = flag;
				Rebase(cur, "allies=" + num + " freshKill=" + flag);
			}
			UpdateSurround(cur, player);
		}
	}

	private int CountAllies(int ped, uint rel, int player)
	{
		int healthy;
		string who;
		return CountAlliesEx(ped, rel, player, out healthy, out who);
	}

	private int CountAlliesEx(int ped, uint rel, int player, out int healthy, out string who)
	{
		int num = 0;
		healthy = 0;
		List<string> names = new List<string>();
		List<string> excluded = new List<string>();
		Vector3 b = N.Coords(ped);
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped2 in allPeds)
		{
			if (ped2 == null)
			{
				continue;
			}
			int handle = ped2.Handle;
			if (handle == 0 || handle == player || handle == ped || Dist(N.Coords(handle), b) > Cfg.ResAllyRadius || N.IsDead(handle) || !N.IsHuman(handle) || N.RelGroup(handle) != rel || !N.IsArmed(handle) || _s.Find(handle) != null)
			{
				continue;
			}
			if (Cfg.ExcludeTestRiders && IsTestRiderPed(handle))
			{
				excluded.Add(CrewNameOf(handle) + " test rider");
				continue;
			}
			num++;
			float hf = 1f;
			try
			{
				int mx = N.MaxHealth(handle);
				if (mx > 0)
				{
					hf = Math.Max(0f, Math.Min(1f, (float)N.Health(handle) / (float)mx));
				}
			}
			catch
			{
			}
			bool ok = hf > Cfg.AlliesHealthyHealth;
			if (ok)
			{
				healthy++;
			}
			names.Add(CrewNameOf(handle) + " " + hf.ToString("0.00") + (ok ? " healthy" : " hurt"));
		}
		who = ((names.Count == 0) ? "none" : string.Join(", ", names));
		_exclAllySeen = excluded.Count;
		if (excluded.Count > 0)
		{
			who = who + "; excluded=[" + string.Join(", ", excluded) + "]";
		}
		return num;
	}

	private void EnsureCrewBus()
	{
		int now = 0;
		try
		{
			now = _s.Now;
		}
		catch
		{
		}
		if (now - _chBusAt > 5000 || _chIsMember == null)
		{
			_chBusAt = now;
			try
			{
				_chIsMember = AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") as Func<int, bool>;
			}
			catch
			{
				_chIsMember = null;
			}
			try
			{
				_chNameOf = AppDomain.CurrentDomain.GetData("OutfitMod.v1.NameOf") as Func<int, string>;
			}
			catch
			{
				_chNameOf = null;
			}
		}
	}

	private int CountArmedCrewNear(int ped, int player, out string who, bool forOdds = false)
	{
		int i = 0;
		List<string> names = new List<string>();
		List<string> excluded = new List<string>();
		EnsureCrewBus();
		if (_chIsMember == null)
		{
			who = "none (no Outfit bus)";
			return 0;
		}
		Vector3 b = N.Coords(ped);
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped p in allPeds)
		{
			if (p == null)
			{
				continue;
			}
			int h = p.Handle;
			if (h == 0 || h == player || h == ped)
			{
				continue;
			}
			try
			{
				if (N.IsDead(h) || !N.IsHuman(h))
				{
					continue;
				}
				goto IL_008f;
			}
			catch
			{
			}
			continue;
			IL_008f:
			bool mem = false;
			try
			{
				mem = _chIsMember(h);
			}
			catch
			{
			}
			if (!mem)
			{
				continue;
			}
			try
			{
				if (!N.HasWeaponInHand(h))
				{
					continue;
				}
			}
			catch
			{
				continue;
			}
			float d = Dist(N.Coords(h), b);
			if (!(d > Cfg.SurroundRangeM))
			{
				if (Cfg.ExcludeTestRiders && (!forOdds || !GritOddsCore.TestCountRiders) && IsTestRiderPed(h))
				{
					excluded.Add(CrewNameOf(h) + " " + d.ToString("0.0") + " m test rider");
					continue;
				}
				i++;
				names.Add(CrewNameOf(h) + " " + d.ToString("0.0") + " m");
			}
		}
		who = ((names.Count == 0) ? "none" : string.Join(", ", names));
		_exclSeen = excluded.Count;
		if (excluded.Count > 0)
		{
			who = who + "; excluded=[" + string.Join(", ", excluded) + "]";
		}
		return i;
	}

	private bool IsTestRiderPed(int ped)
	{
		string name = null;
		string id = null;
		try
		{
			if (_chNameOf != null)
			{
				name = _chNameOf(ped);
			}
		}
		catch
		{
		}
		try
		{
			id = OutfitMemberId(ped);
		}
		catch
		{
		}
		return TestRiderRules.IsTestRider(id, name);
	}

	private static string OutfitMemberId(int ped)
	{
		try
		{
			object o = ((AppDomain.CurrentDomain.GetData("OutfitMod.v1.GangCmd") is Delegate gang) ? gang.Target : null);
			if (o == null)
			{
				return null;
			}
			BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			object posse = null;
			Type typ3 = o.GetType();
			while (typ3 != null && posse == null)
			{
				FieldInfo f = typ3.GetField("_posse", flags);
				if (f != null)
				{
					posse = f.GetValue(o);
				}
				typ3 = typ3.BaseType;
			}
			if (!(posse is IEnumerable list))
			{
				return null;
			}
			foreach (object item in list)
			{
				if (item == null)
				{
					continue;
				}
				object ph = null;
				object i = null;
				Type typ2 = item.GetType();
				while (typ2 != null)
				{
					FieldInfo fp = typ2.GetField("Ped", flags);
					if (fp != null)
					{
						ph = fp.GetValue(item);
					}
					FieldInfo fm = typ2.GetField("M", flags);
					if (fm != null)
					{
						i = fm.GetValue(item);
					}
					typ2 = typ2.BaseType;
				}
				if (ph == null)
				{
					continue;
				}
				int h = 0;
				try
				{
					h = Convert.ToInt32(ph);
				}
				catch
				{
					continue;
				}
				if (h != ped)
				{
					continue;
				}
				if (i == null)
				{
					return null;
				}
				object mid = null;
				Type typ = i.GetType();
				while (typ != null && mid == null)
				{
					FieldInfo fi = typ.GetField("Id", flags);
					if (fi != null)
					{
						mid = fi.GetValue(i);
					}
					typ = typ.BaseType;
				}
				return mid as string;
			}
		}
		catch
		{
		}
		return null;
	}

	private string CrewNameOf(int ped)
	{
		try
		{
			if (_chNameOf != null)
			{
				string i = _chNameOf(ped);
				if (!string.IsNullOrEmpty(i))
				{
					return i;
				}
			}
		}
		catch
		{
		}
		return "ped " + ped;
	}

	private void UpdateSurround(Session s, int player)
	{
		if (s == null)
		{
			return;
		}
		string whoCrew = "none";
		string whoAllies = "none";
		int crew = 0;
		int allies = s.Allies;
		int healthy = s.HealthyAllies;
		try
		{
			allies = CountAlliesEx(s.Ped, s.RelGroup, player, out healthy, out whoAllies);
		}
		catch
		{
		}
		if (Cfg.SurroundPressure)
		{
			try
			{
				crew = CountArmedCrewNear(s.Ped, player, out whoCrew);
			}
			catch
			{
				crew = 0;
				whoCrew = "none";
			}
		}
		else
		{
			crew = 0;
			whoCrew = "off";
		}
		string who = "crew=[" + whoCrew + "]; friends=[" + whoAllies + "]";
		bool changed = crew != s.CrewNear || allies != s.Allies || healthy != s.HealthyAllies || who != s.SurroundWho;
		s.CrewNear = crew;
		s.Allies = allies;
		s.HealthyAllies = healthy;
		s.SurroundWho = who;
		if ((GritOddsCore.Enabled && _s.Now - s.OddsAt >= 1000) || s.OddsAt == 0)
		{
			s.OddsAt = ((_s.Now == 0) ? 1 : _s.Now);
			if (GritOddsCore.Enabled)
			{
				try
				{
					OddsFor(s.Ped, s.RelGroup, player, mineCounts: true, out s.OddsMine, out s.OddsHis);
				}
				catch
				{
					s.OddsMine = -1;
					s.OddsHis = -1;
				}
			}
		}
		if (changed && Cfg.SurroundPressure)
		{
			Log.Info("holdup: SURROUND ped=" + s.Ped + " " + GiveUpMind.PressureFacts(MindOf(s, _s.Now), MindRulesNow()) + "; " + who);
		}
	}

	internal void FillSurroundMind(int ped, uint rel, int player, MindIn mi, out string who)
	{
		string whoCrew = "none";
		string whoAllies = "none";
		int crew = 0;
		int allies = 0;
		int healthy = -1;
		try
		{
			allies = CountAlliesEx(ped, rel, player, out healthy, out whoAllies);
		}
		catch
		{
		}
		if (Cfg.SurroundPressure)
		{
			try
			{
				crew = CountArmedCrewNear(ped, player, out whoCrew);
			}
			catch
			{
			}
		}
		mi.CrewNear = crew;
		mi.Allies = allies;
		mi.HealthyAllies = healthy;
		who = "crew=[" + whoCrew + "]; friends=[" + whoAllies + "]";
		if (GritOddsCore.Enabled)
		{
			try
			{
				bool youNear = Dist(N.Coords(player), N.Coords(ped)) <= Cfg.SurroundRangeM;
				OddsFor(ped, rel, player, youNear, out var om, out var oh);
				mi.OddsMine = om;
				mi.OddsHis = oh;
				who = who + "; odds " + om + " v " + oh;
			}
			catch
			{
				mi.OddsMine = -1;
				mi.OddsHis = -1;
			}
		}
	}

	private bool FreshKill(int now)
	{
		int num = Cfg.FreshKillSeconds * 1000;
		foreach (KeyValuePair<int, int> item in _deadSeen)
		{
			if (now - item.Value <= num)
			{
				return true;
			}
		}
		return false;
	}

	private static float Dist(Vector3 a, Vector3 b)
	{
		float num4 = a.X - b.X;
		float num2 = a.Y - b.Y;
		float num3 = a.Z - b.Z;
		return (float)Math.Sqrt(num4 * num4 + num2 * num2 + num3 * num3);
	}

	private void Freeze(Session s, int player)
	{
		if (!s.Frozen && !N.IsPlayerCarryingOrPickingUp(s.Ped, player))
		{
			if (N.IsFleeing(s.Ped) || s.Class == PedClass.Enemy || s.Class == PedClass.Lawman)
			{
				N.ClearTasks(s.Ped);
			}
			N.BlockEvents(s.Ped, on: true);
			N.TurnToFace(s.Ped, player, -1);
			s.Frozen = true;
			Log.Dbg("holdup: froze ped=" + s.Ped + " (" + s.Class.ToString() + ")");
		}
	}

	private void Surrender(Session s, int player, int now)
	{
		if (N.IsPlayerCarryingOrPickingUp(s.Ped, player))
		{
			EndSession("surrender aborted, target carried", unfreeze: false);
			return;
		}
		if (Cfg.DropWeaponOnSurrender)
		{
			N.DropHeldWeapon(s.Ped);
		}
		bool flag = N.IsIntimidated(s.Ped);
		Sur sur = new Sur
		{
			At = now,
			LastNear = now
		};
		sur.KeepMs = KeepFor(s, out var keepWhy);
		sur.Name = ((s.Nem != null && !string.IsNullOrEmpty(s.Nem.Name)) ? s.Nem.Name : "He");
		Log.Info("holdup: KEEP ped=" + s.Ped + " stays put " + sur.KeepMs / 1000 + " s with your gun down / you > 6 m (" + keepWhy + "), leaves past " + Cfg.SurrenderLeaveDistance.ToString("0") + " m");
		LockHandsUp(s.Ped, player, sur, first: true);
		_surrendered[s.Ped] = sur;
		SgNow(s.Ped, "gave up to you");
		_mem.Remove(s.Ped);
		_cur = null;
		if (Cfg.GateVanillaControl)
		{
			_waitERelease = true;
			_gateUntilRelease = now + 3000;
		}
		Log.Info("holdup: SURRENDER ped=" + s.Ped + " class=" + s.Class.ToString() + " after " + (now - s.StartedAt) + "ms (vanillaIntimidated=" + flag + ") " + NemText(s));
		if (Cfg.CowardsBeg && (s.Temper == "coward" || Terrified(s)))
		{
			_s.Hint(((s.Nem != null && !string.IsNullOrEmpty(s.Nem.Name)) ? s.Nem.Name : "He") + " is begging for his life.");
		}
		else
		{
			_s.Hint("Hands up! He stays put.");
		}
	}

	private void Refuse(Session s, int player, int now)
	{
		s.Refused = true;
		_refusedUntil[s.Ped] = now + 60000;
		N.BlockEvents(s.Ped, on: false);
		bool flag = N.IsArmed(s.Ped);
		if (flag && Cfg.CowardsFlee && (s.Temper == "coward" || Terrified(s)))
		{
			flag = false;
		}
		if (flag)
		{
			N.CombatPed(s.Ped, player);
		}
		else
		{
			N.SmartFlee(s.Ped, player, 100f);
		}
		Log.Info("holdup: REFUSED ped=" + s.Ped + " class=" + s.Class.ToString() + " allies=" + s.Allies + " health=" + s.HealthFrac.ToString("0.00") + " -> " + (flag ? "fights" : "flees") + " " + NemText(s));
		_s.Hint(flag ? "He won't give up. He's drawing!" : "He bolts!");
		_mem.Remove(s.Ped);
		_cur = null;
	}

	private void EndSession(string why, bool unfreeze)
	{
		Session cur = _cur;
		_cur = null;
		if (cur != null)
		{
			if (cur.BaseMs > 0f && cur.RemainingMs > 0f)
			{
				_mem[cur.Ped] = new Mem
				{
					RemainingFrac = cur.RemainingMs / cur.BaseMs,
					At = _s.Now
				};
			}
			bool inCarry = false;
			try
			{
				inCarry = N.Exists(cur.Ped) && N.IsPlayerCarryingOrPickingUp(cur.Ped, N.PlayerPed());
			}
			catch
			{
			}
			if (unfreeze && cur.Frozen && N.Exists(cur.Ped) && !N.IsDead(cur.Ped) && !inCarry)
			{
				N.BlockEvents(cur.Ped, on: false);
				N.ClearTasks(cur.Ped);
			}
			else if (inCarry && cur.Frozen)
			{
				try
				{
					N.BlockEvents(cur.Ped, on: false);
				}
				catch
				{
				}
			}
			Log.Dbg("holdup: END ped=" + cur.Ped + " (" + why + ") remaining=" + (int)cur.RemainingMs + "/" + (int)cur.BaseMs);
		}
		N.ReleasePlayerControl();
	}

	private bool TryFinishHoldUp(Session s, int player, int now)
	{
		if (s == null || s.Refused || s.RemainingMs > 0f)
		{
			return false;
		}
		bool num = s.WeaponInHand && Cfg.BlockArmedCapture;
		bool civilianLike = s.Class == PedClass.Civilian || (s.Class == PedClass.Armed && !s.WeaponInHand);
		if (num && !HasEnoughPressure(s, now))
		{
			if (Cfg.ShowMeter && now - s.LastHintAt > 4000)
			{
				s.LastHintAt = now;
				_s.Hint(s.Demanded ? "He's holding a gun. Get closer, wound him, or wait him out." : "He's holding a gun. Get closer or wound him.");
			}
			return false;
		}
		if (civilianLike || (s.Demanded && HasEnoughPressure(s, now)))
		{
			Surrender(s, player, now);
			return true;
		}
		if (Cfg.ShowMeter && now - s.LastHintAt > 4000)
		{
			s.LastHintAt = now;
			_s.Hint("He's breaking.");
		}
		return false;
	}

	internal void MarkBusy(int ped, int ms)
	{
		if (ped != 0)
		{
			_busyUntil[ped] = _s.Now + Math.Max(250, ms);
		}
	}

	private bool IsBusy(int ped)
	{
		if (_busyUntil.TryGetValue(ped, out var until))
		{
			return _s.Now < until;
		}
		return false;
	}

	private void SuppressFlee(int ped)
	{
		try
		{
			if (N.CarryHandsOff(ped, N.PlayerPed()))
			{
				return;
			}
		}
		catch
		{
		}
		try
		{
			CarryRelease.ApplyHold(PedOps, ped, _origOff);
		}
		catch
		{
		}
		try
		{
			N.RequestAnimDict(Cfg.HandsUpAnimDict);
			N.RequestAnimDict("mech_busted@arrest");
			N.RequestAnimDict("mech_busted@unapproved");
		}
		catch
		{
		}
	}

	private void RestoreAfterDown(int ped)
	{
		ReleaseFlee(ped);
	}

	private bool OnGround(int ped)
	{
		try
		{
			if (N.IsRagdoll(ped) || N.IsPedInWrithe(ped))
			{
				return true;
			}
			if (N.IsGettingUp(ped))
			{
				return false;
			}
			return IsLying(ped);
		}
		catch
		{
			return false;
		}
	}

	private static string SafeCarriable(int ped)
	{
		try
		{
			return N.CarriableState(ped).ToString();
		}
		catch
		{
			return "?";
		}
	}

	private static string SafeMission(int ped)
	{
		try
		{
			return N.IsMissionEntity(ped) ? "yes" : "no";
		}
		catch
		{
			return "?";
		}
	}

	private void ReleaseFlee(int ped)
	{
		CarryRelease.ReleaseAll(PedOps, ped, _origOff);
	}

	private bool IsLoopPlaying(int ped)
	{
		try
		{
			return !string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict) && N.IsPlayingAnim(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsEnterPlaying(int ped)
	{
		try
		{
			if (N.AnimDictLoaded("mech_busted@unapproved") && N.IsPlayingAnim(ped, "mech_busted@unapproved", "idle_2_hands_up"))
			{
				return true;
			}
			if (N.AnimDictLoaded("mech_busted@arrest") && N.IsPlayingAnim(ped, "mech_busted@arrest", "hands_up_transition"))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void StartEnterThenLoop(int ped, Sur r)
	{
		try
		{
			N.RequestAnimDict("mech_busted@unapproved");
			N.RequestAnimDict("mech_busted@arrest");
			N.RequestAnimDict(Cfg.HandsUpAnimDict);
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
		r.LastPlantAt = _s.Now;
		if (N.AnimDictLoaded("mech_busted@unapproved"))
		{
			N.PlayAnimBlend(ped, "mech_busted@unapproved", "idle_2_hands_up", 1800, 0, 2f, -2f);
			r.Entering = true;
			r.EnterUntil = _s.Now + 1800;
			r.AnimLostSince = 0;
			Log.Info("holdup: ped=" + ped + " raising hands (mech_busted@unapproved/idle_2_hands_up)");
		}
		else if (N.AnimDictLoaded("mech_busted@arrest"))
		{
			N.PlayAnimBlend(ped, "mech_busted@arrest", "hands_up_transition", 1500, 0, 2f, -2f);
			r.Entering = true;
			r.EnterUntil = _s.Now + 1500;
			r.AnimLostSince = 0;
			Log.Info("holdup: ped=" + ped + " raising hands (mech_busted@arrest/hands_up_transition)");
		}
		else
		{
			if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
			{
				N.PlayAnimBlend(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, 2f, -2f);
			}
			r.Entering = false;
			r.EnterUntil = 0;
		}
	}

	private void TickEnter(int ped, Sur r, int now)
	{
		if (r.Entering && (!IsEnterPlaying(ped) || now >= r.EnterUntil + 600))
		{
			r.Entering = false;
			r.EnterUntil = 0;
			if (!IsLoopPlaying(ped) && !string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
			{
				N.PlayAnim(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
				N.KeepTask(ped, on: true);
				r.LastPlantAt = now;
			}
		}
	}

	private void LockHandsUp(int ped, int player, Sur r, bool first, bool useEnter = false)
	{
		if (r.LieStill)
		{
			SuppressFlee(ped);
			try
			{
				N.KeepTask(ped, on: true);
				return;
			}
			catch
			{
				return;
			}
		}
		if (r.Kneeling)
		{
			KneelLock(ped, r, force: false);
			return;
		}
		SuppressFlee(ped);
		int now = _s.Now;
		if (!first && r.LastPlantAt != 0 && now - r.LastPlantAt < Cfg.HoldWalkPlantGraceMs)
		{
			SoftHoldPlant(ped);
			return;
		}
		if (r.AnimMode && !string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictExists(Cfg.HandsUpAnimDict))
		{
			N.RequestAnimDict(Cfg.HandsUpAnimDict);
			if (!first && !useEnter && IsLoopPlaying(ped))
			{
				SoftHoldPlant(ped);
				return;
			}
			if (useEnter && !first)
			{
				if (!IsLoopPlaying(ped))
				{
					try
					{
						N.ClearTasks(ped);
					}
					catch
					{
					}
					StartEnterThenLoop(ped, r);
				}
				else
				{
					SoftHoldPlant(ped);
				}
			}
			else if (!IsLoopPlaying(ped))
			{
				N.ClearTasks(ped);
				N.StandStill(ped, -1);
				N.PlayAnim(ped, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
				r.LastPlantAt = now;
				r.AnimLostSince = 0;
			}
			else
			{
				SoftHoldPlant(ped);
			}
		}
		else
		{
			if (!first || N.IsFleeing(ped))
			{
				N.ClearTasks(ped);
			}
			N.HandsUpFlags(ped, Cfg.HandsUpTaskMs, player, (!first) ? 1 : 0);
			r.LastPlantAt = now;
		}
		N.KeepTask(ped, on: true);
		try
		{
			N.MaxMoveBlend(ped, Cfg.HoldWalkMaxBlend);
			N.DesiredMoveBlend(ped, Cfg.HoldWalkMaxBlend);
		}
		catch
		{
		}
	}

	private void StayPutPlant(int key, int player, Sur value, int now, float spd, bool fl)
	{
		try
		{
			SuppressFlee(key);
			if (value.Kneeling)
			{
				KneelLock(key, value, force: true);
			}
			else if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictExists(Cfg.HandsUpAnimDict))
			{
				value.AnimMode = true;
				N.RequestAnimDict(Cfg.HandsUpAnimDict);
				N.ClearTasks(key);
				N.StandStill(key, -1);
				N.PlayAnim(key, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
			}
			else
			{
				N.ClearTasks(key);
				N.HandsUpFlags(key, Cfg.HandsUpTaskMs, player, 1);
			}
			value.LastPlantAt = now;
			value.LastRelock = now;
			value.AnimLostSince = 0;
			N.KeepTask(key, on: true);
			try
			{
				N.MaxMoveBlend(key, Cfg.HoldWalkMaxBlend);
				N.DesiredMoveBlend(key, Cfg.HoldWalkMaxBlend);
			}
			catch
			{
			}
			Log.Info(StayPutCore.PlantLog(key, spd, fl, value.Stay.Plants));
		}
		catch (Exception ex)
		{
			Log.Dbg("staypu: " + ex.Message);
		}
	}

	private void StayPutTest(int key, int player, Sur value, int now)
	{
		if (!StayPutCore.TestKick && !value.StayKicked)
		{
			return;
		}
		try
		{
			if (!value.StayKicked)
			{
				if (!value.Kneeling)
				{
					if (value.StayTestAt == 0)
					{
						value.StayTestAt = now;
					}
					else if (now - value.StayTestAt >= 3000)
					{
						value.StayKicked = true;
						value.StayKickAt = now;
						value.StayKickFrom = N.Coords(key);
						N.SmartFlee(key, player, 60f);
						Log.Info("[STAYPUT-TEST] kicked ped=" + key + ": one flee task on a man with his hands up (" + (StayPutCore.Enabled ? "StayPut on" : "StayPut OFF") + ")");
					}
				}
			}
			else if (!value.StayJudged && now - value.StayKickAt >= 6000)
			{
				value.StayJudged = true;
				float d = (N.Coords(key) - value.StayKickFrom).Length();
				bool pass = StayPutCore.TestPass(d);
				Log.Info("[STAYPUT-TEST] " + (pass ? "PASS" : "FAIL") + " ped=" + key + " is " + d.ToString("0.0") + " m from where the flee task started it after " + 6 + " s (limit " + 2.5f.ToString("0.0") + " m)");
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("staypu test: " + ex.Message);
		}
	}

	private bool WalkingInto(int ped, int player, float dist)
	{
		try
		{
			if (dist > Cfg.NudgeDistance || N.IsOnMount(player) || N.IsRagdoll(ped))
			{
				return false;
			}
			if (N.Speed(player) < 0.25f)
			{
				return false;
			}
			Vector3 vector = N.Coords(ped);
			Vector3 pp = N.Coords(player);
			float dx = vector.X - pp.X;
			float dy = vector.Y - pp.Y;
			float len = (float)Math.Sqrt(dx * dx + dy * dy);
			if (len < 0.01f)
			{
				return false;
			}
			float rad = N.Heading(player) * (float)Math.PI / 180f;
			return (dx * (0f - (float)Math.Sin(rad)) + dy * (float)Math.Cos(rad)) / len >= 0.5f;
		}
		catch
		{
			return false;
		}
	}

	private void SoftHoldPlant(int ped)
	{
		try
		{
			SuppressFlee(ped);
			N.KeepTask(ped, on: true);
			N.MaxMoveBlend(ped, Cfg.HoldWalkMaxBlend);
			N.DesiredMoveBlend(ped, Cfg.HoldWalkMaxBlend);
		}
		catch
		{
		}
	}

	private bool RunawayShoveKeepHU(int key, Sur value, int now)
	{
		if (!RunawayGuard.Enabled)
		{
			return true;
		}
		try
		{
			if (value.ShoveStartAt == 0 || now - value.ShoveStartAt < 0)
			{
				value.ShoveStartAt = now;
				value.ShoveFrom = N.Coords(key);
			}
			float drift = (N.Coords(key) - value.ShoveFrom).Length();
			if (RunawayGuard.ShoveTick(now - value.ShoveStartAt, N.IsFleeing(key), drift, N.Speed(key), N.IsRagdoll(key)) == RunawayGuard.Shove.Relock)
			{
				Log.Info("holdup: 0.6.55 runaway: hands-up man ped=" + key + " shove window closed early after " + (now - value.ShoveStartAt) + " ms (drift " + drift.ToString("0.0") + " m) - hands up again");
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	internal static bool IsLying(int ped)
	{
		try
		{
			int bi = N.BoneIndex(ped, 21030);
			if (bi < 0)
			{
				return false;
			}
			Vector3 head = N.WorldBonePosition(ped, bi);
			Vector3 root = N.Coords(ped);
			return head != Vector3.Zero && head.Z - root.Z < 0.15f;
		}
		catch
		{
			return false;
		}
	}

	private bool HandleFallen(int ped, int player, Sur v, int now)
	{
		bool rag = false;
		bool getting = false;
		bool writhe = false;
		bool lying = false;
		try
		{
			rag = N.IsRagdoll(ped);
			getting = N.IsGettingUp(ped);
			writhe = N.IsPedInWrithe(ped);
			lying = !rag && !getting && !writhe && (!v.Kneeling || !Cfg.KneelNotFallen) && IsLying(ped);
		}
		catch
		{
		}
		bool down = rag || getting || writhe || lying;
		if (SurrenderStayCore.Enabled && v.StoodUpAt != 0)
		{
			if (!down)
			{
				return false;
			}
			v.StoodUpAt = 0;
		}
		if (v.LieStill || (v.InjuredHold && (writhe || lying)))
		{
			if (v.DownSince == 0)
			{
				v.DownSince = now;
			}
			return true;
		}
		if (HostageScript.WoundsCantStand(ped, out var cantWhy))
		{
			if (v.DownSince == 0)
			{
				v.DownSince = now;
			}
			bool being = false;
			try
			{
				being = N.IsBeingHogtied(ped);
			}
			catch
			{
			}
			bool crewJob = false;
			try
			{
				crewJob = _s.CrewTieJobOpen(ped);
			}
			catch
			{
			}
			bool mayEnd = CrewHostagesCore.MayEndHoldUpWhenDown(Cfg.EndHoldUpWhenDown, CrewHostagesCore.KeepSurrenderInHogtie, crewJob, being, HandsUpForCrew(ped) != 0);
			if (mayEnd && (rag || writhe || lying) && !getting)
			{
				if (_endDown.Add(ped))
				{
					RestoreAfterDown(ped);
					Log.Info("holdup: SURRENDER ENDED ped=" + ped + " - down for real per Wounds (" + cantWhy + "): flags restored, Hostage hold released, pick up / hogtie / loot left to the game | carriable=" + SafeCarriable(ped) + " mission=" + SafeMission(ped));
				}
				return true;
			}
			if (!mayEnd && Cfg.EndHoldUpWhenDown && (rag || writhe || lying) && !getting)
			{
				if (!v.HurtLogged)
				{
					v.HurtLogged = true;
					ReleaseFlee(ped);
					Log.Info("holdup: hands-up man ped=" + ped + " can't stand (" + cantWhy + ") - surrender kept, crew hogtie job still in flight ([CrewHostages] KeepSurrenderInHogtie)");
				}
				return true;
			}
			if (!v.HurtLogged)
			{
				v.HurtLogged = true;
				ReleaseFlee(ped);
				Log.Info("holdup: hands-up man ped=" + ped + " can't stand (" + cantWhy + ") - no stand-up, no hands-up re-lock");
			}
			return true;
		}
		if (!down)
		{
			if (v.DownSince != 0)
			{
				string okWhy = "";
				bool ok = false;
				try
				{
					ok = !N.IsInjured(ped) && !N.IsIncapacitated(ped) && _s.HealthyBruiseOnly(ped, out okWhy);
				}
				catch
				{
				}
				string wq = "";
				try
				{
					wq = HostageScript.WoundsQueryPublic(ped);
				}
				catch
				{
				}
				if (wq.IndexOf("Concussion", StringComparison.Ordinal) >= 0)
				{
					ok = false;
					okWhy = "concussed";
				}
				bool covered = Covered(ped, v, now);
				if (!ok && !covered)
				{
					if (!v.HurtLogged)
					{
						v.HurtLogged = true;
						ReleaseFlee(ped);
						Log.Info("holdup: hands-up man ped=" + ped + " got up on his own after " + (now - v.DownSince) + " ms but is hurt/dazed (" + okWhy + ") and your gun is off him - no hands-up re-lock");
					}
					return true;
				}
				if (!ok)
				{
					Log.Info("holdup: hands-up man ped=" + ped + " up again, hurt/dazed (" + okWhy + ") but your gun is on him - hands up again (hard rule)");
				}
				Log.Info("holdup: hands-up man ped=" + ped + " got up on his own after " + (now - v.DownSince) + " ms (" + okWhy + "), hands up again");
				v.DownSince = 0;
				v.StandTries = 0;
				v.HurtLogged = false;
				v.LastRelock = now;
				v.AnimMode = true;
				LockHandsUp(ped, player, v, first: false, useEnter: true);
			}
			return false;
		}
		if (v.DownSince == 0)
		{
			v.DownSince = now;
			v.HurtLogged = false;
			ReleaseFlee(ped);
			Log.Info("holdup: hands-up man ped=" + ped + " went down (ragdoll=" + rag + " gettingUp=" + getting + " writhe=" + writhe + " lying=" + lying + "), hands-up paused - he gets up by himself (no forced stand-up)");
		}
		return true;
	}

	private void MaintainSurrendered(int player, int now)
	{
		if (_endDown.Count > 0)
		{
			foreach (int e in _endDown)
			{
				if (_surrendered.ContainsKey(e))
				{
					Forget(e);
				}
				_origOff.Remove(e);
			}
			_endDown.Clear();
		}
		if (_surrendered.Count == 0)
		{
			PruneMem(now);
			return;
		}
		Vector3 p = N.Coords(player);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Sur> item in _surrendered)
		{
			int key = item.Key;
			Sur value = item.Value;
			bool exists = N.Exists(key);
			bool dead = exists && N.IsDead(key);
			bool owned = exists && _s.Find(key) != null;
			string bsOut = null;
			bool wOut = exists && !dead && !owned && _s.Cfg.BodyStateGates && HostageScript.WoundsOut(key, out bsOut);
			bool carried = exists && !dead && !owned && !wOut && (N.IsPlayerCarryingOrPickingUp(key, player) || N.IsCarriedByAnyone(key));
			if ((ReArmGuardRule.Enabled && ReArmTick(key, value, exists, dead, owned, wOut, now, list)) || (CaptiveDownCore.Enabled && CaptiveDownTick(key, value, player, now, exists, dead, owned, wOut, bsOut, carried, list)))
			{
				continue;
			}
			switch (CarryRelease.SurrenderedExit(exists, dead, owned, wOut, carried))
			{
			case CarryRelease.Exit.Forget:
				list.Add(key);
				_origOff.Remove(key);
				continue;
			case CarryRelease.Exit.ReleaseAll:
				ReleaseFlee(key);
				if (dead)
				{
					try
					{
						N.StopAnim(key, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName);
					}
					catch
					{
					}
					try
					{
						N.StopAnim(key, Cfg.KneelDict, Cfg.KneelAnim);
					}
					catch
					{
					}
				}
				if (dead)
				{
					PromptControls.HeldManDied(key);
				}
				if (dead)
				{
					Log.Info("holdup: hands-up man ped=" + key + " died - every hold flag lifted, the body is vanilla (pick up / carry)");
				}
				else if (wOut)
				{
					Log.Info("holdup: hands-up man ped=" + key + " is " + bsOut + " (Wounds) - hands-up over, he is Wounds' body now (every hold flag lifted)");
				}
				else
				{
					Log.Info("holdup: hands-up man ped=" + key + " became carried, released (every hold flag lifted, no control touched)");
				}
				list.Add(key);
				continue;
			}
			SgKeep(key, now);
			if ((value.InjuredHold || Cfg.DropWeaponOnSurrender) && N.HasWeaponInHand(key))
			{
				N.DropHeldWeapon(key);
			}
			else if (Cfg.HoldDisarmHeld && !Cfg.DropWeaponOnSurrender && N.HasWeaponInHand(key))
			{
				try
				{
					N.SetUnarmed(key, PromptControls.Joaat("WEAPON_UNARMED"));
				}
				catch
				{
				}
			}
			float numP = HostageScript.DistTo(key, p);
			float num = CrewCoverDist(key, value, numP, now);
			if (StayGuard(key, player, value, now, numP))
			{
				value.LastNear = now;
				continue;
			}
			if (num <= 6f || _lastAimed == key || N.IsAimingAt(key))
			{
				if (value.Warned)
				{
					Log.Info("holdup: hands-up man ped=" + key + " covered again - patience reset");
				}
				value.LastNear = now;
				value.Warned = false;
			}
			else if (!value.Warned && value.KeepMs > 0 && !Covered(key, value, now) && (float)(now - value.LastNear) > (float)value.KeepMs * Cfg.SurrenderWarnFrac)
			{
				value.Warned = true;
				_s.Hint(value.Name + " is getting brave - cover him or he walks.");
				Log.Info("holdup: hands-up man ped=" + key + " getting brave (" + (now - value.LastNear) / 1000 + "/" + value.KeepMs / 1000 + " s uncovered)");
			}
			try
			{
				if (N.IsBeingGrappled(key) || N.Grappler(key) == player || (numP <= 2.5f && (Function.Call<bool>(15909556250171936727uL, new InputArgument[1] { player }) || Function.Call<bool>(5629670148008661337uL, new InputArgument[1] { player }) || N.IsGrappling(player))))
				{
					if (value.ShoveUntil == 0)
					{
						Log.Info("holdup: hands-up man ped=" + key + " shoved/meleed - lock released for " + Cfg.ShoveWindowMs + " ms");
					}
					value.ShoveUntil = now + Cfg.ShoveWindowMs;
				}
			}
			catch
			{
			}
			if (Cfg.WalkIntoNudge && Cfg.HoldWalkInNoReset && !value.Kneeling && (value.ShoveUntil == 0 || value.WalkIn) && WalkingInto(key, player, numP))
			{
				if (value.ShoveUntil == 0)
				{
					value.WalkIn = true;
					Log.Info("holdup: hands-up man ped=" + key + " - you walked into him, vanilla push plays (no re-issue until you stop)");
				}
				value.ShoveUntil = now + Cfg.NudgeWindowMs;
			}
			if (value.ShoveUntil != 0 && value.WalkIn)
			{
				if (now < value.ShoveUntil)
				{
					try
					{
						N.BlockEvents(key, on: false);
						N.KeepTask(key, on: false);
					}
					catch
					{
					}
					value.LastNear = now;
					value.AnimLostSince = 0;
					continue;
				}
				value.ShoveUntil = 0;
				value.WalkIn = false;
				SuppressFlee(key);
				if (!HandleFallen(key, player, value, now) && !IsLoopPlaying(key) && !string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
				{
					N.PlayAnim(key, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
					value.LastPlantAt = now;
				}
				Log.Info("holdup: hands-up man ped=" + key + " push over - hands up (loop, no enter replay)");
				continue;
			}
			if (value.ShoveUntil != 0)
			{
				if (now < value.ShoveUntil && RunawayShoveKeepHU(key, value, now))
				{
					if (RunawayGuard.Enabled)
					{
						RunawayGuard.SoftRelease(PedOps, key);
					}
					else
					{
						ReleaseFlee(key);
					}
					value.LastNear = now;
					continue;
				}
				value.ShoveUntil = 0;
				value.ShoveStartAt = 0;
				if (!HandleFallen(key, player, value, now))
				{
					value.LastRelock = now;
					value.AnimMode = true;
					LockHandsUp(key, player, value, first: false, useEnter: true);
					Log.Info("holdup: hands-up man ped=" + key + " shove window over, standing - hands up again");
				}
				continue;
			}
			bool fallen = HandleFallen(key, player, value, now);
			if (!fallen)
			{
				SuppressFlee(key);
			}
			if (!fallen)
			{
				if (value.Kneeling)
				{
					KneelTick(key, value, now);
				}
				else
				{
					TickEnter(key, value, now);
					if (!value.Entering)
					{
						if (!value.AnimMode)
						{
							N.UpdateHandsUp(key, Cfg.HandsUpTaskMs);
						}
						else if (!string.IsNullOrEmpty(Cfg.HandsUpAnimDict) && N.AnimDictLoaded(Cfg.HandsUpAnimDict))
						{
							if (IsLoopPlaying(key))
							{
								value.AnimLostSince = 0;
							}
							else if (value.LastPlantAt != 0 && now - value.LastPlantAt < Cfg.HoldWalkPlantGraceMs)
							{
								value.AnimLostSince = 0;
								SoftHoldPlant(key);
							}
							else if (value.AnimLostSince == 0)
							{
								value.AnimLostSince = now;
							}
							else if (now - value.AnimLostSince >= 400)
							{
								N.PlayAnim(key, Cfg.HandsUpAnimDict, Cfg.HandsUpAnimName, -1, 25, null);
								N.KeepTask(key, on: true);
								value.AnimLostSince = 0;
								value.LastPlantAt = now;
								Log.Dbg("holdup: re-issued " + Cfg.HandsUpAnimDict + "/" + Cfg.HandsUpAnimName + " on ped=" + key + " (anim had stopped, grace over)");
							}
						}
					}
				}
			}
			if (!fallen && value.DownSince == 0 && N.IsFleeing(key) && num <= Cfg.SurrenderLeaveDistance && !IsBusy(key) && (value.LastRelock == 0 || now - value.LastRelock >= 1500))
			{
				bool num2 = (value.Kneeling ? IsKneelPlaying(key) : (value.Entering || IsEnterPlaying(key) || IsLoopPlaying(key)));
				bool inPlantGrace2 = value.LastPlantAt != 0 && now - value.LastPlantAt < Cfg.HoldWalkPlantGraceMs;
				if (num2 || inPlantGrace2)
				{
					SoftHoldPlant(key);
					if (value.LastRelock == 0 || now - value.LastRelock >= 8000)
					{
						value.LastRelock = now;
						Log.Dbg("holdup: hands-up man ped=" + key + " flee flagged but pose planted, not restarted");
					}
				}
				else
				{
					value.Breaks++;
					value.LastRelock = now;
					if (!value.AnimMode)
					{
						value.AnimMode = true;
					}
					LockHandsUp(key, player, value, first: false);
					Log.Info("holdup: hands-up man ped=" + key + " tried to flee (break " + value.Breaks + "), locked again" + (value.AnimMode ? (" with the " + Cfg.HandsUpAnimDict + "/" + Cfg.HandsUpAnimName + " loop") : ""));
				}
			}
			if (Cfg.HoldWalkGuard && !fallen && value.DownSince == 0 && !value.Entering && !IsBusy(key))
			{
				float spd = 0f;
				bool fl = false;
				try
				{
					spd = N.Speed(key);
					fl = N.IsFleeing(key);
				}
				catch
				{
				}
				bool posePlaying = false;
				try
				{
					posePlaying = (value.Kneeling ? IsKneelPlaying(key) : (IsLoopPlaying(key) || IsEnterPlaying(key)));
				}
				catch
				{
				}
				SoftHoldPlant(key);
				bool inPlantGrace = value.LastPlantAt != 0 && now - value.LastPlantAt < Cfg.HoldWalkPlantGraceMs;
				if (spd > Cfg.HoldWalkSpeed)
				{
					if (posePlaying || inPlantGrace || Cfg.HoldWalkRestartOnlyIfClipLost)
					{
						if (value.LastWalkBlock == 0 || now - value.LastWalkBlock >= Cfg.HoldWalkRelockMs)
						{
							value.LastWalkBlock = now;
							_s.LogRlPublic("holdwalk-soft-" + key, 5000, "HOLD WALK (soft/grace) ped=" + key + " speed " + spd.ToString("0.00") + " pose=" + posePlaying + " grace=" + inPlantGrace + " - flee cut, pose NOT restarted" + (value.Kneeling ? " (kneeling)" : ""));
						}
					}
					else if (value.LastWalkBlock == 0 || now - value.LastWalkBlock >= Cfg.HoldWalkRelockMs)
					{
						value.LastWalkBlock = now;
						bool cov = Covered(key, value, now);
						try
						{
							value.AnimMode = true;
							value.LastRelock = now;
							LockHandsUp(key, player, value, first: false);
						}
						catch
						{
						}
						Log.Info("HOLD WALK RE-PLANT ped=" + key + " '" + value.Name + "' speed " + spd.ToString("0.00") + " fleeing=" + fl + " covered=" + cov + " pose lost after grace -> one re-plant (no StandStill cadence)");
					}
				}
			}
			if (!fallen && value.DownSince == 0 && !value.Entering && !IsBusy(key))
			{
				float sp2 = 0f;
				bool fl2 = false;
				try
				{
					sp2 = N.Speed(key);
					fl2 = N.IsFleeing(key);
				}
				catch
				{
				}
				StayPutCore.Act sAct = (Cfg.HoldWalkGuard ? StayPutCore.Tick(value.Stay, StayPutCore.Enabled, now, sp2, fl2, Cfg.HoldWalkSpeed) : StayPutCore.Act.None);
				if (sAct == StayPutCore.Act.Plant && value.LastPlantAt != now)
				{
					StayPutPlant(key, player, value, now, sp2, fl2);
				}
				else if (sAct == StayPutCore.Act.Capped && !value.Stay.CapLogged)
				{
					value.Stay.CapLogged = true;
					Log.Info(StayPutCore.CapLog(key));
				}
				StayPutTest(key, player, value, now);
			}
			bool enemy = false;
			try
			{
				uint rel;
				PedClass cls = Classify(key, player, out rel);
				enemy = cls == PedClass.Enemy || cls == PedClass.Lawman || N.IsInCombatWith(key, player) || N.Relationship(key, player) >= 5;
			}
			catch
			{
			}
			bool downNoLapse = false;
			if (enemy && Cfg.HoldUpEnemyLapseM > 0f && num >= Cfg.HoldUpEnemyLapseM)
			{
				string lbs = "";
				bool lcs = false;
				bool lwr = false;
				try
				{
					lbs = HostageScript.WoundsBody(key) ?? "";
				}
				catch
				{
				}
				try
				{
					lcs = HostageScript.WoundsCantStand(key, out var _);
				}
				catch
				{
				}
				try
				{
					lwr = N.IsPedInWrithe(key);
				}
				catch
				{
				}
				downNoLapse = CarryRelease.DownForLapse(lbs, lcs, lwr);
				if (downNoLapse && (value.LapseSkipLogAt == 0 || now - value.LapseSkipLogAt > 5000))
				{
					value.LapseSkipLogAt = now;
					Log.Info("holdup: enemy ped=" + key + " is DOWN (body=" + lbs + " cantstand=" + lcs + " writhe=" + lwr + ") at " + num.ToString("0.0") + " m - no lapse, no aggro, he stays down (BUG-46)");
				}
			}
			if (HostageScript.CrewSurrenderPlain0157 && _chBy.TryGetValue(key, out int byCrew0157) && byCrew0157 != 0 && N.Exists(byCrew0157) && !N.IsDead(byCrew0157))
			{
				Vector3 cp0157 = N.Coords(byCrew0157);
				Vector3 hp0157 = N.Coords(key);
				if ((cp0157 - hp0157).Length() < 25f)
				{
					value.LastNear = now;
					continue;
				}
			}
			bool lapseNow = CarryRelease.EnemyLapse(enemy, num, Cfg.HoldUpEnemyLapseM, downNoLapse);
			if (lapseNow && !SurrenderStayCore.LapseMayFire(SurrenderStayCore.Enabled, SurrenderStayCore.NoLapseAggro))
			{
				lapseNow = false;
				if (!value.LapseLogged)
				{
					value.LapseLogged = true;
					Log.Info(SurrenderStayCore.LapseLog(key, num));
				}
			}
			if (lapseNow)
			{
				ReleaseFlee(key);
				N.ClearTasks(key);
				if (Cfg.HoldUpEnemyLapseAggro)
				{
					try
					{
						N.CombatPed(key, player);
					}
					catch
					{
					}
				}
				CrewRunAfterRelease(key, player);
				Log.Info("holdup: enemy ped=" + key + " drops hands at " + num.ToString("0.0") + " m (EnemyLapseM " + Cfg.HoldUpEnemyLapseM.ToString("0.0") + ", aggro=" + Cfg.HoldUpEnemyLapseAggro + ")");
				if (num <= Cfg.HoldUpEnemyLapseM + 40f)
				{
					_s.Hint(value.Name + (Cfg.HoldUpEnemyLapseAggro ? " turns on you." : " lowers his hands."));
				}
				_s.RaisePed("lapsed", key, "enemy_distance");
				list.Add(key);
			}
			else if (!Covered(key, value, now) && (num > Cfg.SurrenderLeaveDistance || now - value.LastNear > ((value.KeepMs > 0) ? value.KeepMs : Cfg.SurrenderKeepMs)))
			{
				ReleaseFlee(key);
				N.ClearTasks(key);
				CrewRunAfterRelease(key, player);
				bool byDist = num > Cfg.SurrenderLeaveDistance;
				string how = (byDist ? "distance" : "uncovered");
				Log.Info("holdup: hands-up man ped=" + key + " walks off: " + (byDist ? ("you went " + num.ToString("0") + " m away (SurrenderLeaveDistance " + Cfg.SurrenderLeaveDistance.ToString("0") + ")") : ("uncovered " + (now - value.LastNear) / 1000 + " s (his patience " + value.KeepMs / 1000 + " s)")));
				if (num <= Cfg.SurrenderLeaveDistance + 40f)
				{
					_s.Hint(value.Name + " lowers his hands and walks off.");
				}
				_s.RaisePed("lapsed", key, how);
				list.Add(key);
			}
		}
		foreach (int item2 in list)
		{
			if (!_cdQuiet.Remove(item2))
			{
				_s.SgRestore(item2, "hands-up hold ended");
			}
			_surrendered.Remove(item2);
			CrewForget(item2);
		}
		PruneMem(now);
	}

	private bool Covered(int ped, Sur v, int now)
	{
		bool aimed = false;
		try
		{
			aimed = _lastAimed == ped || N.IsAimingAt(ped);
		}
		catch
		{
		}
		if (aimed)
		{
			v.LastAimedAt = now;
			return true;
		}
		if (v.LastAimedAt != 0)
		{
			return now - v.LastAimedAt < Cfg.HeldCoverGraceMs;
		}
		return false;
	}

	private int KeepFor(Session s, out string why)
	{
		float fear = ((s.Nem != null && s.Nem.Fear >= 0) ? ((float)s.Nem.Fear / 100f) : 0.5f);
		float nerve = ((s.Nem != null && s.Nem.Bravery >= 0) ? ((float)s.Nem.Bravery / 100f) : Math.Max(0f, Math.Min(1f, (float)s.Courage / 3f)));
		fear = Math.Max(0f, Math.Min(1f, fear));
		nerve = Math.Max(0f, Math.Min(1f, nerve));
		float i = (float)Cfg.SurrenderKeepMs * Cfg.SurrenderKeepScale * (1f + Cfg.SurrenderFearScale * fear - Cfg.SurrenderNerveScale * nerve);
		int ms = Math.Max(Cfg.SurrenderKeepMinMs, (int)i);
		why = "base " + Cfg.SurrenderKeepMs / 1000 + " s x" + Cfg.SurrenderKeepScale.ToString("0.##") + ", fear " + fear.ToString("0.00") + ", nerve " + nerve.ToString("0.00");
		return ms;
	}

	private void PruneMem(int now)
	{
		if (_mem.Count > 0)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, Mem> item in _mem)
			{
				if (now - item.Value.At > Cfg.ResolveMemoryMs)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				_mem.Remove(item2);
			}
		}
		if (_refusedUntil.Count > 32)
		{
			_refusedUntil.Clear();
		}
		if (_noHintUntil.Count > 32)
		{
			_noHintUntil.Clear();
		}
	}

	public void ReleaseAll()
	{
		try
		{
			EndSession("release all", unfreeze: true);
		}
		catch
		{
		}
		foreach (int item in new List<int>(_surrendered.Keys))
		{
			try
			{
				if (!_surrendered.TryGetValue(item, out var cdv) || !cdv.DownCaptive)
				{
					_s.SgRestore(item, "release all");
					if (N.Exists(item) && !N.IsDead(item))
					{
						ReleaseFlee(item);
						N.ClearTasks(item);
					}
				}
			}
			catch
			{
			}
		}
		_surrendered.Clear();
		_mem.Clear();
	}

	private void RdrfrTick(Session cur, int player, bool aimedNow, int now)
	{
		if (cur.DrawAt != 0 && now >= cur.DrawAt && !cur.Refused)
		{
			DrawOnPlayer(cur, player, now);
		}
		else if (cur.ReactAt != 0)
		{
			if (now >= cur.ReactAt)
			{
				RdrfrReact(cur, player, now);
			}
		}
		else
		{
			if (cur.Refused || cur.Demanded)
			{
				return;
			}
			int pp = PromptControls.RdrfrPressedPed;
			if (pp == 0 || pp != cur.Ped || now - PromptControls.RdrfrPressedAt > 400 || PromptControls.RdrfrPressedAt - cur.StartedAt < 0)
			{
				return;
			}
			PromptControls.RdrfrPressedPed = 0;
			cur.Demanded = true;
			_waitERelease = true;
			_gateUntilRelease = now + 1500;
			string said = "";
			if (Cfg.RdrfrSpeech)
			{
				string[] handsUpLines = _handsUpLines;
				foreach (string line in handsUpLines)
				{
					bool ok = false;
					try
					{
						ok = N.SpeechExists(player, line) && N.Say(player, line, cur.Ped);
					}
					catch
					{
					}
					if (ok)
					{
						said = line;
						break;
					}
				}
			}
			Freeze(cur, player);
			try
			{
				N.LookAt(cur.Ped, player, -1);
			}
			catch
			{
			}
			if (Cfg.RdrfrArrestAnim)
			{
				try
				{
					N.RequestAnimDict("mech_busted@arrest");
				}
				catch
				{
				}
			}
			int lo = Math.Max(0, Cfg.RdrfrReactMinMs);
			int hi = Math.Max(lo + 1, Cfg.RdrfrReactMaxMs);
			cur.ReactAt = now + _rng.Next(lo, hi);
			Log.Info("holdup[rdrfr]: you shout " + ((said.Length > 0) ? said : "(no speech line for this voice)") + " at ped=" + cur.Ped + " class=" + cur.Class.ToString() + " dist " + cur.Dist.ToString("0.0") + " m (" + (now - cur.StartedAt) + " ms after aim start) - he reacts in " + (cur.ReactAt - now) + " ms");
		}
	}

	private void RdrfrReact(Session cur, int player, int now)
	{
		bool mounted = false;
		bool inVeh = false;
		try
		{
			mounted = N.IsOnMount(cur.Ped);
			inVeh = N.IsInAnyVehicle(cur.Ped);
		}
		catch
		{
		}
		if ((mounted || inVeh) && cur.DismountTries < 3)
		{
			cur.DismountTries++;
			try
			{
				if (mounted)
				{
					N.DismountAnimal(cur.Ped);
				}
				else
				{
					N.LeaveAnyVehicle(cur.Ped);
				}
			}
			catch
			{
			}
			cur.ReactAt = now + 1200;
			Log.Info("holdup[rdrfr]: ped=" + cur.Ped + " gets down off his " + (mounted ? "horse" : "wagon") + " (try " + cur.DismountTries + ")");
			return;
		}
		cur.ReactAt = 0;
		if ((cur.Class == PedClass.Enemy || cur.Class == PedClass.Lawman) && !IntimidationAllowed(cur))
		{
			if (SimpleSurrenderCore.Enabled)
			{
				GritCache rc;
				string rwhy = SimpleSurrenderCore.Short((_grit.TryGetValue(cur.Ped, out rc) && rc != null) ? rc.Why : null, "his nerve holds");
				Log.Info(SimpleSurrenderCore.RefuseLog(cur.Ped, rwhy));
				try
				{
					_s.Hint("He won't give up: " + rwhy);
				}
				catch
				{
				}
			}
			if (!UnarmedRefuseBolt(cur, player, now))
			{
				Log.Info("holdup[rdrfr]: ped=" + cur.Ped + " class=" + cur.Class.ToString() + " won't give up with armed friends around -> fights");
				DrawOnPlayer(cur, player, now);
			}
			return;
		}
		if (SimpleSurrenderCore.SkipFakeRoll(SimpleSurrenderCore.Enabled, SimpleSurrenderCore.NoFake))
		{
			cur.SureSurrender = true;
			cur.DrawAt = 0;
			cur.PendingDrawMs = 0;
			Log.Info(SimpleSurrenderCore.NoFakeLog(cur.Ped));
		}
		else if (Cfg.RdrfrRerollOnPress)
		{
			cur.SureSurrender = false;
			cur.DrawAt = 0;
			cur.PendingDrawMs = 0;
			ApproachAndDrawRoll(cur, player, now);
			if (cur.DrawAt != 0)
			{
				cur.PendingDrawMs = Math.Max(1, cur.DrawAt - now);
				cur.DrawAt = 0;
			}
		}
		if (Cfg.RdrfrScaredFace)
		{
			try
			{
				N.EmotionalPreset(cur.Ped, "DEFAULT_SCARED");
			}
			catch
			{
			}
		}
		if (cur.PendingDrawMs > 0 && !cur.SureSurrender)
		{
			try
			{
				N.HandsUpFlags(cur.Ped, cur.PendingDrawMs + 500, player, 0);
			}
			catch
			{
			}
			RdrfrArrestPose(cur.Ped, now);
			cur.DrawAt = now + cur.PendingDrawMs;
			Log.Info("holdup[rdrfr]: ped=" + cur.Ped + " class=" + cur.Class.ToString() + " FAKES IT (rare: draw chance " + (int)(cur.DrawChance * 100f) + "%), goes for his gun in " + cur.PendingDrawMs + " ms");
			return;
		}
		Log.Info("holdup[rdrfr]: ped=" + cur.Ped + " class=" + cur.Class.ToString() + " dist " + cur.Dist.ToString("0.0") + " m angle " + (int)cur.Angle + " deg" + (cur.SureSurrender ? " (from behind)" : "") + " -> complies, hands up");
		cur.RemainingMs = 0f;
		int ped = cur.Ped;
		Surrender(cur, player, now);
		if (Cfg.RdrfrArrestPoseOnHeld)
		{
			RdrfrArrestPose(ped, now);
		}
	}

	private void RdrfrArrestPose(int ped, int now)
	{
		if (Cfg.RdrfrArrestAnim)
		{
			_animPed = ped;
			_animUntil = now + 1500;
			RdrfrAnimTick(now);
		}
	}

	private void RdrfrAnimTick(int now)
	{
		if (_animPed == 0)
		{
			return;
		}
		if (now > _animUntil || !N.Exists(_animPed) || N.IsDead(_animPed))
		{
			_animPed = 0;
			return;
		}
		try
		{
			N.RequestAnimDict("mech_busted@arrest");
			if (!N.AnimDictLoaded("mech_busted@arrest"))
			{
				return;
			}
			N.PlayAnim(_animPed, "mech_busted@arrest", "hands_up_transition", -1, 26, null);
			Log.Dbg("holdup[rdrfr]: mech_busted@arrest/hands_up_transition flags 26 on ped=" + _animPed);
		}
		catch (Exception ex)
		{
			Log.Dbg("arrest anim: " + ex.Message);
		}
		_animPed = 0;
	}

	private void ApproachAndDrawRoll(Session s, int player, int now)
	{
		if (!Cfg.ApproachLogic)
		{
			return;
		}
		try
		{
			Vector3 pc = N.Coords(s.Ped);
			Vector3 vector = N.Coords(player);
			float dx = vector.X - pc.X;
			float dy = vector.Y - pc.Y;
			float len = (float)Math.Sqrt(dx * dx + dy * dy);
			float num = N.Heading(s.Ped) * (float)Math.PI / 180f;
			float fx = 0f - (float)Math.Sin(num);
			float fy = (float)Math.Cos(num);
			float dot = ((len > 0.01f) ? ((dx * fx + dy * fy) / len) : 1f);
			s.Angle = (float)(Math.Acos(Math.Max(-1f, Math.Min(1f, dot))) * 180.0 / Math.PI);
			s.Behind = s.Angle >= Cfg.BehindAngle;
			s.Facing = s.Angle <= Cfg.FrontAngle;
		}
		catch
		{
			s.Angle = 0f;
			s.Facing = true;
		}
		if (s.Behind && s.Dist <= Cfg.BehindSurrenderDistance)
		{
			s.SureSurrender = true;
			Log.Info("holdup: APPROACH ped=" + s.Ped + " from behind (angle " + (int)s.Angle + " deg, " + s.Dist.ToString("0.0") + " m) -> he gives up, no draw");
			return;
		}
		bool armed = false;
		try
		{
			armed = s.WeaponInHand || N.IsArmed(s.Ped);
		}
		catch
		{
		}
		if (!Cfg.DrawRoll || !armed || s.Temper == "coward" || Terrified(s))
		{
			Log.Info("holdup: APPROACH ped=" + s.Ped + " angle " + (int)s.Angle + " deg dist " + s.Dist.ToString("0.0") + " m facing=" + s.Facing + " -> no draw roll (" + ((!armed) ? "unarmed" : ((s.Temper == "coward") ? "coward" : (Terrified(s) ? "terrified" : "off"))) + ")");
			return;
		}
		float c = Cfg.DrawBaseChance;
		if (DrawsOnYou(s))
		{
			c += Cfg.DrawBraveBonus;
		}
		if (s.Temper == "hothead" || s.Temper == "proud")
		{
			c += Cfg.DrawHotheadBonus;
		}
		if (s.CourageUsed)
		{
			c += (float)s.Courage * Cfg.DrawCourageBonus;
		}
		if (s.Class == PedClass.Enemy || s.Class == PedClass.Lawman)
		{
			c += Cfg.DrawLawEnemyBonus;
		}
		float far = Math.Max(0f, Math.Min(1f, (s.Dist - Cfg.CloseDistance) / Math.Max(1f, Cfg.DrawFarDistance - Cfg.CloseDistance)));
		c += far * Cfg.DrawFarBonus;
		if (s.Nem != null && s.Nem.Fear >= 0)
		{
			c *= 1f - 0.6f * (float)s.Nem.Fear / 100f;
		}
		if (s.HeadAim)
		{
			c *= Cfg.DrawHeadAimFactor;
		}
		if (!s.Facing)
		{
			c *= 0.5f;
		}
		if (s.HealthFrac < 0.5f)
		{
			c *= 0.5f;
		}
		c = (s.DrawChance = Math.Max(0f, Math.Min(Cfg.DrawMaxChance, c)));
		double roll = _rng.NextDouble();
		if (roll < (double)c)
		{
			s.DrawAt = now + _rng.Next(Math.Max(0, Cfg.DrawDelayMinMs), Math.Max(Cfg.DrawDelayMinMs + 1, Cfg.DrawDelayMaxMs));
		}
		Log.Info("holdup: DRAW ROLL ped=" + s.Ped + " class=" + s.Class.ToString() + " temper=" + s.Temper + " angle " + (int)s.Angle + " deg facing=" + s.Facing + " dist " + s.Dist.ToString("0.0") + " m head=" + s.HeadAim + " drawsOnYou=" + DrawsOnYou(s) + " chance=" + (int)(c * 100f) + "% roll=" + (int)(roll * 100.0) + " -> " + ((s.DrawAt != 0) ? ("fakes it, reaches for his gun in " + (s.DrawAt - now) + " ms") : "no draw (normal surrender roll)"));
	}

	private void DrawOnPlayer(Session s, int player, int now)
	{
		s.Refused = true;
		s.DrawAt = 0;
		_refusedUntil[s.Ped] = now + 60000;
		try
		{
			N.BlockEvents(s.Ped, on: false);
			N.KeepTask(s.Ped, on: false);
			try
			{
				N.StopAnim(s.Ped, "mech_busted@arrest", "hands_up_transition");
			}
			catch
			{
			}
			if (_animPed == s.Ped)
			{
				_animPed = 0;
			}
			N.ClearTasks(s.Ped);
			N.CombatAttr(s.Ped, 46, on: true);
			N.CombatPed(s.Ped, player);
		}
		catch
		{
		}
		Log.Info("holdup: DREW ON YOU ped=" + s.Ped + " class=" + s.Class.ToString() + " after " + (now - s.StartedAt) + " ms of aim (chance was " + (int)(s.DrawChance * 100f) + "%, dist " + s.Dist.ToString("0.0") + " m, angle " + (int)s.Angle + " deg) " + NemText(s));
		_mem.Remove(s.Ped);
		_cur = null;
		N.ReleasePlayerControl();
	}

	private void DrawMeter(Session s)
	{
		try
		{
			float num = ((s.BaseMs > 0f) ? Math.Max(0f, Math.Min(1f, s.RemainingMs / s.BaseMs)) : 0f);
			float meterX = Cfg.MeterX;
			float meterY = Cfg.MeterY;
			if (Cfg.ShowMeter)
			{
				N.Rect(meterX, meterY, 0.16399999f, 0.015999999f, 0, 0, 0, 160);
				if (num > 0f)
				{
					N.Rect(meterX - 0.08f + 0.16f * num / 2f, meterY, 0.16f * num, 0.01f, 200, 40, 30, 220);
				}
			}
			string text = ((s.RemainingMs <= 0f) ? "breaking - press E" : ((s.Demanded && RefuseCondition(s)) ? ("refusing" + (s.HeadAim ? "" : " (aim at his head)")) : (((s.Class != PedClass.Enemy && s.Class != PedClass.Lawman) || s.Demanded) ? ((s.Demanded ? "resisting " : "press E: ") + (int)(num * 100f) + "%") : "press E to demand")));
			string text2 = Label(s.Class) + (s.HeadAim ? " - head" : "") + ((s.Allies > 0 && s.Class != 0) ? (" - " + s.Allies + " armed friend" + ((s.Allies > 1) ? "s" : "")) : "") + ": " + text;
			if (text2 != s.LastState)
			{
				s.LastState = text2;
				Log.Dbg("meter: " + text2);
			}
			if (!(s.RemainingMs <= 0f))
			{
				if (!s.Demanded || !RefuseCondition(s))
				{
					if (!s.Demanded)
					{
						if (s.Class != PedClass.Enemy && s.Class != PedClass.Lawman)
						{
							_ = (int)(num * 100f) + "%";
						}
					}
					else
					{
						_ = "resisting " + (int)(num * 100f) + "%";
					}
				}
				else
				{
					_ = "refusing" + (s.HeadAim ? "" : ", aim at his head");
				}
			}
			_ = Label(s.Class) + (s.HeadAim ? " - head" : "") + ((s.Allies > 0 && s.Class != 0) ? (" - " + s.Allies + " armed friend" + ((s.Allies > 1) ? "s" : "")) : "");
			PromptControls.HoldUpTitle = NemesisBridge.NameOf(s.Ped) ?? Label(s.Class);
			PromptControls.HoldUpTitleAt = _s.Now;
			PromptControls.HandsUpLabel = "Hands Up";
			if (Cfg.MeterText)
			{
				if (_text == null)
				{
					_text = new TextElement(text2, new PointF(0f, 0f), Cfg.MeterScale, Color.White, Alignment.Center, shadow: true, outline: true);
				}
				_text.Caption = text2;
				_text.Position = new PointF(meterX * 1920f, (meterY - 0.035f) * 1080f);
				_text.Draw();
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("meter draw failed: " + ex.Message);
		}
	}

	private static string Label(PedClass c)
	{
		return c switch
		{
			PedClass.Lawman => "Lawman", 
			PedClass.Enemy => "Enemy", 
			PedClass.Armed => "Armed man", 
			_ => "Civilian", 
		};
	}

	internal bool IsDownCaptive(int ped)
	{
		if (ped != 0 && _surrendered.TryGetValue(ped, out var v))
		{
			return v.DownCaptive;
		}
		return false;
	}

	internal bool IsHandsUpStanding(int ped)
	{
		if (ped != 0 && _surrendered.TryGetValue(ped, out var v))
		{
			return !v.DownCaptive;
		}
		return false;
	}

	private bool CaptiveDownTick(int key, Sur v, int player, int now, bool exists, bool dead, bool owned, bool wOut, string bsOut, bool carried, List<int> list)
	{
		try
		{
			bool carr = carried;
			bool onGround = false;
			bool cant = false;
			string cw = null;
			if (exists && !dead && !owned)
			{
				if (!carr && v.DownCaptive)
				{
					try
					{
						carr = N.IsPlayerCarryingOrPickingUp(key, player) || N.IsCarriedByAnyone(key);
					}
					catch
					{
					}
				}
				try
				{
					onGround = OnGround(key);
				}
				catch
				{
				}
				if (!wOut && (onGround || v.DownCaptive))
				{
					try
					{
						cant = HostageScript.WoundsCantStand(key, out cw);
					}
					catch
					{
					}
				}
			}
			bool spine = cant && CaptiveDownCore.IsSpine(cw);
			bool down = CaptiveDownCore.Down(wOut, cant, onGround, spine);
			if (v.DownCaptive)
			{
				if (down)
				{
					v.DownCapUpSince = 0;
				}
				else if (v.DownCapUpSince == 0)
				{
					v.DownCapUpSince = now;
				}
			}
			int upMs = ((v.DownCapUpSince != 0) ? (now - v.DownCapUpSince) : 0);
			int age = (v.DownCaptive ? (now - v.DownCapAt) : 0);
			switch (CaptiveDownCore.Step(enabled: true, v.DownCaptive, exists, dead, owned, carr, wOut, cant, onGround, age, upMs, spine))
			{
			case CaptiveDownCore.Act.Collapse:
			{
				v.DownCaptive = true;
				v.DownCapAt = now;
				v.DownCapUpSince = 0;
				v.DownCapLogAt = now;
				v.HurtLogged = true;
				if (v.DownSince == 0)
				{
					v.DownSince = now;
				}
				bool lift = CaptiveDownCore.LiftFlagsOnce(wOut);
				if (lift)
				{
					try
					{
						ReleaseFlee(key);
					}
					catch
					{
					}
				}
				Log.Info(CaptiveDownCore.CollapseLog(key, wOut ? bsOut : cw, wOut, lift));
				return true;
			}
			case CaptiveDownCore.Act.Stay:
				if (now - v.DownCapLogAt >= 30000)
				{
					v.DownCapLogAt = now;
					Log.Info(CaptiveDownCore.StayLog(key, age / 1000));
				}
				return true;
			case CaptiveDownCore.Act.Recovered:
				v.DownCaptive = false;
				v.DownCapUpSince = 0;
				Log.Info(CaptiveDownCore.RecoveredLog(key));
				return false;
			case CaptiveDownCore.Act.Dead:
				try
				{
					PromptControls.HeldManDied(key);
				}
				catch
				{
				}
				QuietLeave(key, list, "died");
				return true;
			case CaptiveDownCore.Act.Carried:
				QuietLeave(key, list, "is being carried");
				return true;
			case CaptiveDownCore.Act.Expired:
				QuietLeave(key, list, "held down for " + 10 + " minutes with no tie");
				return true;
			}
		}
		catch (Exception ex)
		{
			_s.LogRlPublic("captive-down", 5000, "[CAPTIVEDOWN] " + ex.Message);
		}
		return false;
	}

	private void QuietLeave(int key, List<int> list, string why)
	{
		_cdQuiet.Add(key);
		_origOff.Remove(key);
		list.Add(key);
		Log.Info(CaptiveDownCore.QuietLog(key, why));
	}

	internal bool IsOnHandsUpList(int ped)
	{
		if (ped != 0)
		{
			return _surrendered.ContainsKey(ped);
		}
		return false;
	}

	internal bool IsStandingHandsUp(int ped)
	{
		if (!CrewTieHandsCore.Enabled || ped == 0 || !_surrendered.TryGetValue(ped, out var v))
		{
			return false;
		}
		bool wOut = false;
		bool rag = false;
		bool writhe = false;
		bool getting = false;
		bool lying = false;
		try
		{
			wOut = HostageScript.WoundsOut(ped, out var _);
			rag = N.IsRagdoll(ped);
			writhe = N.IsPedInWrithe(ped);
			getting = N.IsGettingUp(ped);
			lying = IsLying(ped);
		}
		catch
		{
			return false;
		}
		bool lieStill = v.LieStill && v.StoodUpAt == 0;
		return CrewTieHandsCore.StandingHandsUp(enabled: true, onHoldList: true, v.DownCaptive, lieStill, wOut, rag, writhe, getting, lying);
	}

	internal string DiagCur()
	{
		Session c = _cur;
		if (c == null)
		{
			return "cur=0";
		}
		return "cur=" + c.Ped + " dem=" + (c.Demanded ? 1 : 0) + " frz=" + (c.Frozen ? 1 : 0) + " ref=" + (c.Refused ? 1 : 0) + " reactAt=" + c.ReactAt + " drawAt=" + c.DrawAt + " started=" + c.StartedAt + " lastAimed=" + c.LastAimedAt + " st=" + DiagLog.Val(c.LastState ?? "-") + " cls=" + c.Class;
	}

	internal bool DiagIsSur(int ped)
	{
		if (ped != 0)
		{
			return _surrendered.ContainsKey(ped);
		}
		return false;
	}

	internal bool ReArmCooling(int ped, int now)
	{
		if (ped == 0 || _rearmUntil.Count == 0)
		{
			return false;
		}
		if (_rearmUntil.TryGetValue(ped, out var until))
		{
			return ReArmGuardRule.Cooling(ReArmGuardRule.Enabled, until, now);
		}
		return false;
	}

	internal bool ReArmBlocksGroup(int ped, int now)
	{
		if (ReArmCooling(ped, now))
		{
			return ReArmedNow(ped);
		}
		return false;
	}

	internal void ReArmClear(int ped)
	{
		if (ped != 0 && _rearmUntil.Count > 0)
		{
			_rearmUntil.Remove(ped);
		}
	}

	private bool ReArmedNow(int ped)
	{
		try
		{
			return N.HasWeaponInHand(ped);
		}
		catch
		{
			return false;
		}
	}

	internal bool IsHandsUpTrusted(int ped)
	{
		if (ped == 0 || !_surrendered.TryGetValue(ped, out var v))
		{
			return false;
		}
		if (!ReArmGuardRule.Enabled)
		{
			return true;
		}
		if (!ReArmGuardRule.Applies(v.InjuredHold, Cfg.DropWeaponOnSurrender, Cfg.HoldDisarmHeld))
		{
			return true;
		}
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
			return true;
		}
		int age = _s.Now - v.At;
		return ReArmGuardRule.CountsAsHandsUp(enabled: true, listed: true, ReArmedNow(ped), age);
	}

	private bool ReArmTick(int key, Sur v, bool exists, bool dead, bool owned, bool wOut, int now, List<int> list)
	{
		try
		{
			bool applies = ReArmGuardRule.Applies(v.InjuredHold, Cfg.DropWeaponOnSurrender, Cfg.HoldDisarmHeld);
			bool num = ReArmGuardRule.Enabled && applies && exists && !dead && !owned && !wOut && ReArmedNow(key);
			int age = now - v.At;
			if (!num)
			{
				v.RearmSince = 0;
				return false;
			}
			switch (ReArmGuardRule.Step(enabled: true, applies, exists, dead, owned, wOut, armedNow: true, age, v.RearmSince, now))
			{
			case ReArmGuardRule.Act.None:
				return false;
			case ReArmGuardRule.Act.Watch:
				if (v.RearmSince == 0)
				{
					v.RearmSince = now;
				}
				return false;
			default:
			{
				uint held = 0u;
				try
				{
					held = N.CurrentWeapon(key);
				}
				catch
				{
				}
				// 0.6.160 downed-to-hostage flow (Mike 14 Dec 02:51, approved 03:06): a man who gave up while down stays given up.
				// At 02:52:39 the downed captive (ped 8650500) grabbed a gun and was turned hostile again, then fought. Now the gun
				// leaves his hand and he stays your captive. [Flow] DownNoRearm=false restores the old behaviour.
				if (HostageScript.DownNoRearm0160 && v.DownCaptive)
				{
					try
					{
						N.RemoveWeapon(key, held);
						N.DropHeldWeapon(key);
					}
					catch
					{
					}
					v.RearmSince = 0;
					_s.LogRlPublic("downrearm-" + key, 3000, "[DOWNFLOW] ped=" + key + " reached for a gun while down and given up - gun taken off him, he stays your captive");
					return false;
				}
				uint back = _s.SgOriginal(key);
				_s.SgRestore(key, "re-armed", force: true);
				try
				{
					ReleaseFlee(key);
				}
				catch
				{
				}
				if (_rearmUntil.Count > 64)
				{
					_rearmUntil.Clear();
				}
				_rearmUntil[key] = now + ReArmGuardRule.CooldownMs;
				Log.Info(ReArmGuardRule.RevertLog(key, held, v.DownCaptive, v.LieStill, back));
				_s.Hint((v.Name ?? "He") + " is armed again - hostile.");
				_cdQuiet.Add(key);
				_origOff.Remove(key);
				list.Add(key);
				return true;
			}
			}
		}
		catch (Exception ex)
		{
			_s.LogRlPublic("rearm", 5000, "[REARM] " + ex.Message);
		}
		return false;
	}

	private void SgNow(int ped, string why)
	{
		AnimLogCore.NoteCause(ped, why);
		if (!SurrenderGroupCore.Enabled || ped == 0)
		{
			return;
		}
		try
		{
			_s.SgPut(ped, why, _chCrew);
		}
		catch
		{
		}
	}

	internal void SgForHostage(int ped, string why)
	{
		SgNow(ped, why);
	}

	private void SgKeep(int ped, int now)
	{
		if (!SurrenderGroupCore.Enabled || (_sgNext.TryGetValue(ped, out var nx) && now - nx < 0))
		{
			return;
		}
		_sgNext[ped] = now + SurrenderGroupCore.RecheckMs;
		if (_sgNext.Count > 64)
		{
			_sgNext.Clear();
			_s.SgPrune();
		}
		try
		{
			_s.SgPut(ped, "re-check: still hands up", _chCrew);
		}
		catch
		{
		}
	}

	private static float HeadAbove(int ped)
	{
		try
		{
			int bi = N.BoneIndex(ped, 21030);
			if (bi < 0)
			{
				return 0f;
			}
			Vector3 head = N.WorldBonePosition(ped, bi);
			return (head == Vector3.Zero) ? 0f : (head.Z - N.Coords(ped).Z);
		}
		catch
		{
			return 0f;
		}
	}

	private static bool SafeCombatWithPlayer(int ped, int player)
	{
		try
		{
			return N.IsInCombatWith(ped, player);
		}
		catch
		{
			return false;
		}
	}

	private bool StayGuard(int key, int player, Sur v, int now, float distToPlayer)
	{
		if (!SurrenderStayCore.Enabled)
		{
			return false;
		}
		try
		{
			bool exists = N.Exists(key);
			bool dead = exists && N.IsDead(key);
			if (!exists || dead)
			{
				return false;
			}
			bool rag = false;
			bool getting = false;
			bool writhe = false;
			bool lying = false;
			bool onFoot = false;
			try
			{
				rag = N.IsRagdoll(key);
				getting = N.IsGettingUp(key);
				writhe = N.IsPedInWrithe(key);
				lying = IsLying(key);
				onFoot = N.IsOnFoot(key);
			}
			catch
			{
			}
			bool onGround = rag || getting || writhe || lying;
			bool combat = SafeCombatWithPlayer(key, player) || CombatWithCrew0135(key);
			float head = HeadAbove(key);
			float spd = 0f;
			try
			{
				spd = N.Speed(key);
			}
			catch
			{
			}
			bool laid = v.LieStill || v.InjuredHold;
			if (v.StoodUpAt == 0 && !SpineDown0135(key) && SurrenderStayCore.StoodUp(enabled: true, laid, onFoot, rag, getting, writhe, lying, head))
			{
				v.StoodUpAt = now;
				v.LieStill = false;
				v.DownSince = 0;
				v.HurtLogged = false;
				v.AnimMode = true;
				v.LastPlantAt = 0;
				v.AnimLostSince = 0;
				Log.Info(SurrenderStayCore.StoodUpLog(key, head, spd, combat));
				try
				{
					N.ClearTasks(key);
				}
				catch
				{
				}
				v.LastRelock = now;
				LockHandsUp(key, player, v, first: false, useEnter: true);
				return true;
			}
			if (v.StoodUpAt != 0 && onGround)
			{
				v.StoodUpAt = 0;
			}
			if (SurrenderStayCore.Hijacked(enabled: true, exists, dead, combat, onGround))
			{
				v.ShoveUntil = 0;
				v.ShoveStartAt = 0;
				v.WalkIn = false;
				if (v.StayNextAt != 0 && now - v.StayNextAt < 0)
				{
					return true;
				}
				v.StayNextAt = now + Math.Max(150, SurrenderStayCore.GuardMs);
				v.StayCount++;
				uint rel = 0u;
				try
				{
					rel = N.RelGroup(key);
				}
				catch
				{
				}
				if (v.StayCount <= 3 || v.StayLogAt == 0 || now - v.StayLogAt > 5000)
				{
					v.StayLogAt = now;
					Log.Info(SurrenderStayCore.HijackLog(key, distToPlayer, rel, v.StayCount));
				}
				try
				{
					N.ClearTasks(key);
				}
				catch
				{
				}
				try
				{
					_s.SgPut(key, "fake-surrender guard", _chCrew);
				}
				catch
				{
				}
				v.AnimMode = true;
				v.LastRelock = now;
				v.LastPlantAt = 0;
				v.AnimLostSince = 0;
				v.Entering = false;
				if (v.Kneeling)
				{
					KneelLock(key, v, force: true);
				}
				else
				{
					LockHandsUp(key, player, v, first: false, useEnter: true);
				}
				return true;
			}
			if (!onGround && !v.Kneeling && !v.LieStill && v.AnimMode)
			{
				bool loop = IsLoopPlaying(key);
				bool enter = IsEnterPlaying(key);
				if (loop || enter || v.Entering || IsBusy(key))
				{
					v.PoseBadSince = 0;
				}
				else
				{
					if (v.PoseBadSince == 0)
					{
						v.PoseBadSince = now;
					}
					int lost = now - v.PoseBadSince;
					if (SurrenderStayCore.PoseLost(enabled: true, standing: true, v.Entering, v.Kneeling, IsBusy(key), loop, enter, lost, SurrenderStayCore.PoseGraceMs) && (v.PoseFixAt == 0 || now - v.PoseFixAt > 2500))
					{
						v.PoseFixAt = now;
						Log.Info(SurrenderStayCore.PoseLog(key, lost, laid, combat));
						v.AnimMode = true;
						v.LastRelock = now;
						v.LastPlantAt = 0;
						v.AnimLostSince = 0;
						try
						{
							N.ClearTasks(key);
						}
						catch
						{
						}
						LockHandsUp(key, player, v, first: false, useEnter: true);
						return true;
					}
				}
			}
			else
			{
				v.PoseBadSince = 0;
			}
		}
		catch (Exception ex)
		{
			_s.LogRlPublic("stay-guard", 5000, "[SURRENDERSTAY] " + ex.Message);
		}
		return false;
	}

	internal string StayReason(int ped)
	{
		if (!SurrenderStayCore.Enabled || ped == 0 || !_surrendered.TryGetValue(ped, out var v))
		{
			return null;
		}
		try
		{
			bool combat = SafeCombatWithPlayer(ped, N.PlayerPed());
			bool poseLost = v.PoseBadSince != 0 && _s.Now - v.PoseBadSince >= 700 && !v.Kneeling && !v.LieStill;
			bool rag = false;
			bool writhe = false;
			bool lying = false;
			if (combat && SurrenderStayCore.LiveGround && !v.LieStill)
			{
				try
				{
					rag = N.IsRagdoll(ped);
					writhe = N.IsPedInWrithe(ped);
					lying = IsLying(ped);
				}
				catch
				{
				}
			}
			bool down = SurrenderStayCore.LyingDown(SurrenderStayCore.LiveGround, v.LieStill, rag, writhe, lying);
			if (combat && down && !v.LieStill)
			{
				try
				{
					_s.LogRlPublic("bug72", 5000, SurrenderStayCore.Bug72Log(ped, v.LieStill, rag, writhe, lying));
				}
				catch
				{
				}
			}
			return SurrenderStayCore.NotSurrenderedReason(enabled: true, combat, poseLost, down);
		}
		catch
		{
			return null;
		}
	}

	private void InjuredHoldTick(int now, int player)
	{
		if (!Cfg.IhEnabled || player == 0)
		{
			return;
		}
		MaintainFakes(now, player);
		bool aiming = false;
		try
		{
			aiming = N.IsFreeAiming() || N.IsTargettingAnything();
		}
		catch
		{
		}
		if (!aiming)
		{
			PruneIh(now);
			return;
		}
		int ped = 0;
		try
		{
			ped = AimScan.Find(player, N.Coords(player), Cfg.HoldUpRange, now, Cfg.UseFreeAimNative);
		}
		catch
		{
		}
		if (ped == 0 || ped == player || _surrendered.ContainsKey(ped) || _s.Find(ped) != null || _ihFakeUntil.ContainsKey(ped) || !N.Exists(ped) || N.IsDead(ped) || !IsHostileAim(ped, player))
		{
			return;
		}
		Qual q = Qualify(ped, now);
		if (!q.Ok)
		{
			return;
		}
		bool downed = q.Writhe || q.CantStand || q.Crawl;
		if (Cfg.IhForceDropWhenDowned && downed)
		{
			Log.Info("injured-holdup: FORCE DROP ped=" + ped + " (" + q.Why + ")");
			InjuredSurrender(ped, player, now, q);
		}
		else
		{
			if (_ihNextRoll.TryGetValue(ped, out var due) && now < due)
			{
				return;
			}
			_ihNextRoll[ped] = now + Cfg.IhRollMs;
			if (GritRules.Enabled && GritRules.InjuredHoldUp)
			{
				if (InjuredGritGivesUp(ped, player, q, now))
				{
					InjuredSurrender(ped, player, now, q);
				}
				else if (IsBrave(ped, player, now) && _ihRng.NextDouble() < (double)Cfg.IhFakeSurrenderChance)
				{
					StartFake(ped, player, now);
				}
				return;
			}
			string why;
			float chance = ComplianceChance(ped, player, q, now, out why);
			double roll = _ihRng.NextDouble();
			Log.Info("injured-holdup: ped=" + ped + " chance=" + chance.ToString("0.00", CultureInfo.InvariantCulture) + " roll=" + roll.ToString("0.00", CultureInfo.InvariantCulture) + " (" + q.Why + "; " + why + ")");
			if (roll <= (double)chance)
			{
				InjuredSurrender(ped, player, now, q);
			}
			else if (IsBrave(ped, player, now) && _ihRng.NextDouble() < (double)Cfg.IhFakeSurrenderChance)
			{
				StartFake(ped, player, now);
			}
		}
	}

	private bool IsHostileAim(int ped, int player)
	{
		try
		{
			if (N.IsInCombatWith(ped, player))
			{
				return true;
			}
			return N.Relationship(ped, player) >= 4;
		}
		catch
		{
			return false;
		}
	}

	private Qual Qualify(int ped, int now)
	{
		if (_ihQual.TryGetValue(ped, out var c) && now - c.At < Cfg.IhQualCacheMs && now >= c.At)
		{
			return c;
		}
		Qual q = new Qual
		{
			At = now
		};
		string query = "";
		try
		{
			query = HostageScript.WoundsQueryPublic(ped) ?? "";
		}
		catch
		{
		}
		bool writhe = false;
		bool rag = false;
		bool lying = false;
		try
		{
			writhe = N.IsPedInWrithe(ped);
			rag = N.IsRagdoll(ped);
			lying = IsLying(ped);
		}
		catch
		{
		}
		q.Writhe = writhe;
		q.Ground = writhe || rag || lying;
		float blood = 100f;
		bool cant = false;
		bool down = false;
		bool sinking = false;
		bool gunArm = false;
		if (!string.IsNullOrEmpty(query))
		{
			string[] array = query.Split(';');
			foreach (string part in array)
			{
				int eq = part.IndexOf('=');
				if (eq <= 0)
				{
					continue;
				}
				string i = part.Substring(0, eq);
				string val = part.Substring(eq + 1);
				switch (i)
				{
				case "blood":
					float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out blood);
					break;
				case "cantstand":
					cant = val == "1";
					break;
				case "down":
					down = val == "1";
					break;
				case "sinking":
					sinking = val == "1";
					break;
				case "wounds":
				{
					string[] array2 = val.Split('|');
					foreach (string wd in array2)
					{
						int at = wd.IndexOf('@');
						if (at >= 0)
						{
							string rest = wd.Substring(at + 1);
							if (rest.IndexOf("Arm", StringComparison.OrdinalIgnoreCase) >= 0 || rest.IndexOf("Hand", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								gunArm = true;
							}
						}
					}
					break;
				}
				}
			}
		}
		q.Loss = Math.Max(0f, 100f - blood);
		q.Shock = ((!(q.Loss < 15f)) ? ((q.Loss < 30f) ? 1 : ((q.Loss < 45f) ? 2 : ((q.Loss < 60f) ? 3 : 4))) : 0);
		q.Shock = ShockClass(q.Loss);
		q.CantStand = cant;
		q.Down = down;
		q.Crawl = sinking || (writhe && !cant);
		q.GunArm = gunArm;
		q.Ground |= down;
		bool hasWounds = query.Length > 0;
		q.Ok = hasWounds && (q.Shock >= Cfg.IhMinShockClass || q.Loss >= Cfg.IhMinBloodLossPct || (Cfg.IhCantStandQualifies && cant) || (Cfg.IhCrawlingQualifies && q.Crawl) || (Cfg.IhWritheQualifies && writhe));
		if (!hasWounds && Cfg.IhWritheQualifies && writhe)
		{
			q.Ok = true;
			q.Why = "writhing (no Wounds record)";
		}
		else
		{
			List<string> f = new List<string>();
			if (q.Loss > 0.5f)
			{
				f.Add("blood -" + q.Loss.ToString("0", CultureInfo.InvariantCulture) + "% shock " + q.Shock);
			}
			if (cant)
			{
				f.Add("can't stand");
			}
			if (q.Crawl)
			{
				f.Add("crawling");
			}
			if (writhe)
			{
				f.Add("writhing");
			}
			if (q.Ground)
			{
				f.Add("on the ground");
			}
			if (gunArm)
			{
				f.Add("gun-arm hit");
			}
			q.Why = ((f.Count == 0) ? "not badly hurt" : string.Join(", ", f));
		}
		_ihQual[ped] = q;
		return q;
	}

	private int ShockClass(float loss)
	{
		if (loss >= Cfg.WcShock4)
		{
			return 4;
		}
		if (loss >= Cfg.WcShock3)
		{
			return 3;
		}
		if (loss >= Cfg.WcShock2)
		{
			return 2;
		}
		if (loss >= 1f)
		{
			return 1;
		}
		return 0;
	}

	private float ComplianceChance(int ped, int player, Qual q, int now, out string why)
	{
		float c = Cfg.IhBaseChance;
		List<string> bits = new List<string>();
		if (q.Shock >= Cfg.IhMinShockClass)
		{
			float a3 = Cfg.IhShockAdd * (float)q.Shock;
			c += a3;
			bits.Add("shock+" + a3.ToString("0.00", CultureInfo.InvariantCulture));
		}
		if (q.Loss > 0f)
		{
			float a2 = Cfg.IhBloodAddPerPct * q.Loss;
			c += a2;
			bits.Add("blood+" + a2.ToString("0.00", CultureInfo.InvariantCulture));
		}
		if (q.GunArm)
		{
			c += Cfg.IhGunArmAdd;
			bits.Add("gun-arm");
		}
		if (q.Ground)
		{
			c += Cfg.IhGroundAdd;
			bits.Add("ground");
		}
		float dist = 99f;
		try
		{
			dist = HostageScript.DistTo(ped, N.Coords(player));
		}
		catch
		{
		}
		if (dist <= Cfg.IhCloseM)
		{
			c += Cfg.IhCloseAdd;
			bits.Add("close");
		}
		if (IsBehind(ped, player))
		{
			c += Cfg.IhBehindAdd;
			bits.Add("behind");
		}
		NemInfo nem = null;
		try
		{
			nem = NemesisBridge.Lookup(ped, player, now, Cfg);
		}
		catch
		{
		}
		string obj3 = ((nem != null) ? (nem.Temper ?? "") : "");
		if (obj3 == "coward")
		{
			c += Cfg.IhCowardAdd;
			bits.Add("coward");
		}
		if (obj3 == "loyal")
		{
			c -= Cfg.IhLoyalSub;
			bits.Add("loyal");
		}
		if (IsBrave(obj3, nem))
		{
			c -= Cfg.IhBraveSub;
			bits.Add("brave");
		}
		int allies = CountArmedAllies(ped, player, now);
		if (allies > 0)
		{
			float a = Cfg.IhAllySub * (float)Math.Min(allies, Cfg.IhAllyCap);
			c -= a;
			bits.Add("allies-" + allies);
		}
		try
		{
			if (N.HasBeenDamagedBy(player, ped))
			{
				c -= Cfg.IhGunOnMikeSub;
				bits.Add("his gun already on you");
			}
		}
		catch
		{
		}
		if (_ihMoraleUntil.TryGetValue(ped, out var until) && now < until)
		{
			c += Cfg.IhMoraleAdd;
			bits.Add("morale");
		}
		if (c < Cfg.IhChanceMin)
		{
			c = Cfg.IhChanceMin;
		}
		if (c > Cfg.IhChanceMax)
		{
			c = Cfg.IhChanceMax;
		}
		why = string.Join(", ", bits);
		return c;
	}

	private static bool IsBrave(string temper, NemInfo nem)
	{
		switch (temper)
		{
		case "hothead":
		case "proud":
		case "cold":
			return true;
		default:
			if (nem != null && nem.Bravery >= 70)
			{
				return true;
			}
			return false;
		}
	}

	private bool IsBrave(int ped, int player, int now)
	{
		try
		{
			NemInfo nem = NemesisBridge.Lookup(ped, player, now, Cfg);
			return IsBrave((nem != null) ? (nem.Temper ?? "") : "", nem);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsBehind(int ped, int player)
	{
		try
		{
			Vector3 a = N.Coords(ped);
			Vector3 vector = N.Coords(player);
			float num = N.Heading(ped) * (float)Math.PI / 180f;
			float fx = (float)Math.Sin(num);
			float fy = (float)Math.Cos(num);
			float dx = vector.X - a.X;
			float dy = vector.Y - a.Y;
			float len = (float)Math.Sqrt(dx * dx + dy * dy);
			if (len < 0.2f)
			{
				return false;
			}
			return dx / len * fx + dy / len * fy < -0.3f;
		}
		catch
		{
			return false;
		}
	}

	private int CountArmedAllies(int ped, int player, int now)
	{
		if (now >= _ihAllyScanAt || now < _ihAllyScanAt - 2000)
		{
			_ihAllyScanAt = now + 400;
			_ihAllies.Clear();
			try
			{
				Vector3 me = N.Coords(player);
				float r2 = Cfg.IhAllyRadius * Cfg.IhAllyRadius * 4f;
				Ped[] allPeds = World.GetAllPeds();
				foreach (Ped p in allPeds)
				{
					if (p == null)
					{
						continue;
					}
					int h = p.Handle;
					if (h == 0 || h == player || h == ped || !N.IsHuman(h) || N.IsDead(h))
					{
						continue;
					}
					Vector3 c = N.Coords(h);
					float num = c.X - me.X;
					float dy2 = c.Y - me.Y;
					float dz2 = c.Z - me.Z;
					if (!(num * num + dy2 * dy2 + dz2 * dz2 > r2))
					{
						uint g = 0u;
						bool armed = false;
						try
						{
							g = N.RelGroup(h);
							armed = N.HasWeaponInHand(h) || N.IsArmed(h);
						}
						catch
						{
						}
						_ihAllies.Add((h, g, c, armed));
					}
				}
			}
			catch
			{
			}
		}
		uint grp = 0u;
		try
		{
			grp = N.RelGroup(ped);
		}
		catch
		{
		}
		if (grp == 0)
		{
			return 0;
		}
		Vector3 at = N.Coords(ped);
		float rad2 = Cfg.IhAllyRadius * Cfg.IhAllyRadius;
		int i = 0;
		foreach (var a in _ihAllies)
		{
			if (a.ped != ped && a.armed && a.grp == grp && !_surrendered.ContainsKey(a.ped) && !_ihFakeUntil.ContainsKey(a.ped))
			{
				float num2 = a.pos.X - at.X;
				float dy = a.pos.Y - at.Y;
				float dz = a.pos.Z - at.Z;
				if (num2 * num2 + dy * dy + dz * dz <= rad2)
				{
					i++;
				}
			}
		}
		return i;
	}

	private void InjuredSurrender(int ped, int player, int now, Qual q)
	{
		DropGunOnGround(ped);
		ReArmClear(ped);
		bool lie = q.Writhe || q.Ground || q.CantStand || q.Crawl || IsLying(ped);
		Sur sur = new Sur
		{
			At = now,
			LastNear = now,
			InjuredHold = true,
			LieStill = lie,
			Name = "He",
			KeepMs = Math.Max(8000, Cfg.SurrenderGraceMs)
		};
		try
		{
			NemInfo nem = NemesisBridge.Lookup(ped, player, now, Cfg);
			if (nem != null && !string.IsNullOrEmpty(nem.Name))
			{
				sur.Name = nem.Name;
			}
		}
		catch
		{
		}
		if (lie)
		{
			try
			{
				N.BlockEvents(ped, on: true);
				N.KeepTask(ped, on: true);
			}
			catch
			{
			}
		}
		else
		{
			LockHandsUp(ped, player, sur, first: true);
		}
		_surrendered[ped] = sur;
		SgNow(ped, "injured hold-up");
		if (_cur != null && _cur.Ped == ped)
		{
			_cur = null;
		}
		_mem.Remove(ped);
		ApplyMorale(ped, player, now);
		_s.Hint(lie ? "He drops his gun and stays down." : "Hands up! He drops his gun.");
		Log.Info("injured-holdup: SURRENDER ped=" + ped + " lieStill=" + lie + " (" + q.Why + ")");
	}

	private void DropGunOnGround(int ped)
	{
		try
		{
			uint w = N.CurrentWeapon(ped);
			if (w != 0 && w != 2725352035u)
			{
				try
				{
					N.DropWeaponAsPickup(ped, w);
				}
				catch
				{
					N.DropHeldWeapon(ped);
				}
			}
			else
			{
				N.DropHeldWeapon(ped);
			}
			if (N.HasWeaponInHand(ped))
			{
				N.DropHeldWeapon(ped);
			}
			try
			{
				N.SetUnarmed(ped, 2725352035u);
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void StartFake(int ped, int player, int now)
	{
		try
		{
			N.ClearTasks(ped);
			N.BlockEvents(ped, on: true);
			N.HandsUpFlags(ped, Cfg.IhFakeSurrenderMs + 500, player, 0);
			N.KeepTask(ped, on: true);
		}
		catch
		{
		}
		_ihFakeUntil[ped] = now + Cfg.IhFakeSurrenderMs;
		_s.Hint("He puts his hands up...");
		Log.Info("injured-holdup: FAKE surrender ped=" + ped + " for " + Cfg.IhFakeSurrenderMs + " ms, then he shoots");
	}

	private void MaintainFakes(int now, int player)
	{
		if (_ihFakeUntil.Count == 0)
		{
			return;
		}
		List<int> done = null;
		foreach (KeyValuePair<int, int> kv in _ihFakeUntil)
		{
			if (now < kv.Value)
			{
				continue;
			}
			int ped = kv.Key;
			if (done == null)
			{
				done = new List<int>();
			}
			done.Add(ped);
			try
			{
				if (!N.Exists(ped) || N.IsDead(ped))
				{
					continue;
				}
				N.KeepTask(ped, on: false);
				N.BlockEvents(ped, on: false);
				N.ClearTasks(ped);
				N.CombatPed(ped, player);
				goto IL_007d;
			}
			catch
			{
				goto IL_007d;
			}
			IL_007d:
			Log.Info("injured-holdup: fake surrender ends, ped=" + ped + " opens fire");
			_s.Hint("It was a trick - he's shooting!");
		}
		if (done == null)
		{
			return;
		}
		foreach (int p in done)
		{
			_ihFakeUntil.Remove(p);
		}
	}

	private void ApplyMorale(int ped, int player, int now)
	{
		uint grp = 0u;
		try
		{
			grp = N.RelGroup(ped);
		}
		catch
		{
		}
		if (grp == 0)
		{
			return;
		}
		Vector3 at = N.Coords(ped);
		float r2 = Cfg.IhMoraleRadius * Cfg.IhMoraleRadius;
		int i = 0;
		try
		{
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped p in allPeds)
			{
				if (p == null)
				{
					continue;
				}
				int h = p.Handle;
				if (h == 0 || h == ped || h == player || !N.IsHuman(h) || N.IsDead(h))
				{
					continue;
				}
				try
				{
					if (N.RelGroup(h) != grp)
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				Vector3 vector = N.Coords(h);
				float dx = vector.X - at.X;
				float dy = vector.Y - at.Y;
				float dz = vector.Z - at.Z;
				if (!(dx * dx + dy * dy + dz * dz > r2) && HasLos(h, ped))
				{
					_ihMoraleUntil[h] = now + Cfg.IhMoraleMs;
					i++;
				}
			}
		}
		catch
		{
		}
		if (i > 0)
		{
			Log.Info("injured-holdup: surrender seen by " + i + " gang mate(s) - their compliance is up for " + Cfg.IhMoraleMs / 1000 + " s");
		}
	}

	private static bool HasLos(int a, int b)
	{
		try
		{
			return Function.Call<bool>(18221554983472701868uL, new InputArgument[3] { a, b, 17 });
		}
		catch
		{
			try
			{
				return Function.Call<bool>(18221554983472701868uL, new InputArgument[2] { a, b });
			}
			catch
			{
				return true;
			}
		}
	}

	private void PruneIh(int now)
	{
		if (_ihNextRoll.Count > 64)
		{
			_ihNextRoll.Clear();
		}
		if (_ihQual.Count > 64)
		{
			_ihQual.Clear();
		}
		if (_ihMoraleUntil.Count == 0)
		{
			return;
		}
		List<int> dead = null;
		foreach (KeyValuePair<int, int> kv in _ihMoraleUntil)
		{
			if (now >= kv.Value)
			{
				if (dead == null)
				{
					dead = new List<int>();
				}
				dead.Add(kv.Key);
			}
		}
		if (dead == null)
		{
			return;
		}
		foreach (int p in dead)
		{
			_ihMoraleUntil.Remove(p);
		}
	}

	internal string PersonalityOf(int e, int pl, int now, bool log = true)
	{
		if (!PersonalityCore.Enabled)
		{
			return null;
		}
		PersRec r = PersonalityRec(e, pl, now, log);
		if (r != null && !(r.Kind == "normal"))
		{
			return r.Kind;
		}
		return null;
	}

	private PersRec PersonalityRec(int e, int pl, int now, bool log = true)
	{
		try
		{
			bool mem = false;
			try
			{
				mem = _chIsMember != null && _chIsMember(e);
			}
			catch
			{
			}
			uint rel;
			PedClass cls = Classify(e, pl, out rel);
			string state;
			bool num = HostageScript.WoundsOut(e, out state);
			bool cant = !num && HostageScript.WoundsCantStand(e, out state);
			bool downed = num || cant || N.IsRagdoll(e) || N.IsPedInWrithe(e) || N.IsIncapacitated(e) || N.IsHogtied(e) || N.IsBeingHogtied(e);
			bool hostile = N.IsInCombatWith(e, pl) || N.Relationship(e, pl) >= 4;
			if (!hostile)
			{
				foreach (int c in _chCrew)
				{
					if (N.IsInCombatWith(e, c))
					{
						hostile = true;
						break;
					}
				}
			}
			bool armed = N.HasWeaponInHand(e) || N.IsArmed(e);
			if (PersonalityCore.WhyNot(enabled: true, N.Exists(e), N.IsHuman(e), N.IsDead(e), N.IsPlayerPed(e), mem, cls == PedClass.Lawman, cls == PedClass.Friendly, KatHold.IsStory(e), _s.Find(e) != null, _surrendered.ContainsKey(e), downed, hostile, armed || UnarmedCore.RollThem) != null)
			{
				return null;
			}
			if (N.IsOnMount(e))
			{
				return null;
			}
			if (!_pers.TryGetValue(e, out var r) || r.Model != N.Model(e))
			{
				string nemName = null;
				try
				{
					NemInfo nm = NemesisBridge.Lookup(e, pl, now, Cfg);
					if (nm != null && nm.Source == "nemesis")
					{
						nemName = nm.Name;
					}
				}
				catch
				{
				}
				Vector3 pc = N.Coords(e);
				uint model = N.Model(e);
				string seed = PersonalityCore.SeedText(nemName, model, pc.X, pc.Y);
				int roll = PersonalityCore.Roll(seed);
				string forced = (PersonalityCore.Enabled ? PersonalityCore.Forced() : null);
				string kind = ((!PersonalityCore.Enabled) ? "normal" : (forced ?? PersonalityCore.Kind(roll, PersonalityCore.CowardPct, PersonalityCore.StubbornPct)));
				r = new PersRec
				{
					Model = model,
					Roll = roll,
					Kind = kind,
					Seed = seed,
					FleeRoll = PersonalityCore.Roll(FleeCore.SeedFlee(seed))
				};
				if (_pers.Count > 400)
				{
					_pers.Clear();
				}
				_pers[e] = r;
				if (log && PersonalityCore.Enabled)
				{
					Log.Info(PersonalityCore.RollLine(e, roll, kind, seed, forced != null));
				}
			}
			return r;
		}
		catch (Exception ex)
		{
			Log.Dbg("personality: " + ex.Message);
			return null;
		}
	}

	internal int PersonalityRollOf(int e)
	{
		if (!_pers.TryGetValue(e, out var r))
		{
			return -1;
		}
		return r.Roll;
	}

	internal string PersonalityKindOf(int e)
	{
		if (!_pers.TryGetValue(e, out var r))
		{
			return null;
		}
		return r.Kind;
	}

	private List<int> FleeSide(Ped[] all, Vector3 pp)
	{
		List<int> i = new List<int>();
		if (_chIsMember == null)
		{
			return i;
		}
		foreach (Ped p in all)
		{
			if (p == null)
			{
				continue;
			}
			int h = p.Handle;
			if (h == 0 || N.IsDead(h) || N.IsPlayerPed(h))
			{
				continue;
			}
			bool j = false;
			try
			{
				j = _chIsMember(h);
			}
			catch
			{
			}
			if (j && !(Dist(N.Coords(h), pp) > 75f))
			{
				bool armed = false;
				try
				{
					armed = N.HasWeaponInHand(h) || N.IsArmed(h);
				}
				catch
				{
				}
				if (armed)
				{
					i.Add(h);
				}
			}
		}
		return i;
	}

	internal void FleeStart(int e, int from, int target, int now, int fleeMs, string kind, string reason, bool cancelOnHit, float cancelNearM, int roll, float dist)
	{
		int h0 = 0;
		try
		{
			h0 = N.Health(e);
		}
		catch
		{
		}
		_fl[e] = new FleeSt
		{
			Start = now,
			FleeMs = fleeMs,
			Health0 = h0,
			From = from,
			Target = target,
			CancelOnHit = cancelOnHit,
			CancelNearM = cancelNearM,
			Kind = kind,
			Reason = reason,
			Roll = roll,
			Dist0 = dist
		};
		try
		{
			N.ClearTasks(e);
		}
		catch
		{
		}
		try
		{
			N.BlockEvents(e, on: true);
		}
		catch
		{
		}
		N.SmartFlee(e, from, 120f);
		Log.Info("[FLEE] ped=" + e + " " + kind + " runs from ped=" + from + " for " + fleeMs / 1000 + " s: " + reason + " (" + dist.ToString("0") + " m from you, roll " + ((roll >= 0) ? roll.ToString() : "n/a") + ")");
	}

	private void FleeEnd(int e, FleeSt st, int now, bool back, string why, int pl)
	{
		_fl.Remove(e);
		_flCool[e] = now + 8000;
		if (back)
		{
			try
			{
				N.ClearTasks(e);
				N.BlockEvents(e, on: false);
				int tgt = ((st.Target != 0 && N.Exists(st.Target) && !N.IsDead(st.Target)) ? st.Target : pl);
				N.CombatPed(e, tgt);
			}
			catch
			{
			}
		}
		Log.Info("[FLEE] ped=" + e + " " + st.Kind + " run over after " + (now - st.Start) + " ms (" + why + ")" + (back ? " - back in the fight" : " - nothing restarted"));
	}

	internal bool IsFleeingByUs(int e)
	{
		return _fl.ContainsKey(e);
	}

	internal void PersonalityTick(int now)
	{
		if ((!PersonalityCore.Enabled && !FleeCore.Enabled && !UnarmedCore.ScanOn && _fl.Count == 0) || now - _flAt < 1000)
		{
			return;
		}
		_flAt = now;
		int pl = N.PlayerPed();
		if (pl == 0 || N.IsDead(pl))
		{
			_fl.Clear();
			return;
		}
		if (now - _persCleanAt > 10000)
		{
			_persCleanAt = now;
			List<int> gone = new List<int>();
			foreach (KeyValuePair<int, PersRec> kv2 in _pers)
			{
				bool ok = false;
				try
				{
					ok = N.Exists(kv2.Key) && !N.IsDead(kv2.Key) && N.Model(kv2.Key) == kv2.Value.Model;
				}
				catch
				{
				}
				if (!ok)
				{
					gone.Add(kv2.Key);
				}
			}
			foreach (int g in gone)
			{
				_pers.Remove(g);
				_persStubLogged.Remove(g);
				_flStayLogged.Remove(g);
				_evMenAt.Remove(g);
			}
			if (_flCool.Count > 200)
			{
				List<int> old = new List<int>();
				foreach (KeyValuePair<int, int> kv in _flCool)
				{
					if (kv.Value < now)
					{
						old.Add(kv.Key);
					}
				}
				foreach (int i in old)
				{
					_flCool.Remove(i);
				}
			}
		}
		Vector3 pp = N.Coords(pl);
		Ped[] all = null;
		List<int> side = null;
		if (_fl.Count > 0)
		{
			foreach (int e2 in new List<int>(_fl.Keys))
			{
				FleeSt st = _fl[e2];
				try
				{
					if (!N.Exists(e2) || N.IsDead(e2) || _surrendered.ContainsKey(e2) || _s.Find(e2) != null || (_cur != null && _cur.Ped == e2) || N.IsRagdoll(e2) || N.IsHogtied(e2) || N.IsPedInWrithe(e2) || N.IsIncapacitated(e2) || HostageScript.WoundsOut(e2, out var state) || HostageScript.WoundsCantStand(e2, out state))
					{
						FleeEnd(e2, st, now, back: false, "gone / down / held / surrendered / under your aim", pl);
						continue;
					}
					if (all == null)
					{
						all = World.GetAllPeds();
					}
					if (side == null)
					{
						side = FleeSide(all, pp);
					}
					Vector3 ec2 = N.Coords(e2);
					float near = Dist(ec2, pp);
					foreach (int item in side)
					{
						float dc = Dist(N.Coords(item), ec2);
						if (dc < near)
						{
							near = dc;
						}
					}
					bool hit = false;
					try
					{
						hit = N.Health(e2) < st.Health0;
					}
					catch
					{
					}
					bool fleeing = false;
					try
					{
						fleeing = N.IsFleeing(e2);
					}
					catch
					{
					}
					string why;
					switch (PersonalityCore.FleeNext(now - st.Start, st.FleeMs, fleeing, st.Reissues, 3, hit, st.CancelOnHit, near, st.CancelNearM, out why))
					{
					case PersonalityCore.FleeAct.End:
						FleeEnd(e2, st, now, back: true, why, pl);
						break;
					case PersonalityCore.FleeAct.Reissue:
						st.Reissues++;
						N.SmartFlee(e2, (st.From != 0 && N.Exists(st.From)) ? st.From : pl, 120f);
						Log.Info("[FLEE] ped=" + e2 + " flee task was not running - asked again (" + st.Reissues + "/" + 3 + ")");
						break;
					}
				}
				catch (Exception ex2)
				{
					_fl.Remove(e2);
					Log.Info("[FLEE] ped=" + e2 + " error: " + ex2.Message);
				}
			}
		}
		if (_fl.Count >= 6)
		{
			return;
		}
		if (all == null)
		{
			all = World.GetAllPeds();
		}
		if (side == null)
		{
			side = FleeSide(all, pp);
		}
		int costed = 0;
		Ped[] array = all;
		foreach (Ped p in array)
		{
			if (p == null)
			{
				continue;
			}
			int e = p.Handle;
			if (e == 0 || e == pl || _fl.ContainsKey(e) || _as.ContainsKey(e))
			{
				continue;
			}
			if (_fl.Count >= 6 || costed >= 3)
			{
				break;
			}
			try
			{
				if ((_flCool.TryGetValue(e, out var cu) && now < cu) || !N.Exists(e) || N.IsDead(e) || !N.IsHuman(e))
				{
					continue;
				}
				Vector3 ec = N.Coords(e);
				float dpl = Dist(ec, pp);
				if (dpl > 120f)
				{
					continue;
				}
				if (!N.HasWeaponInHand(e) && !N.IsArmed(e))
				{
					if (UnarmedCore.ScanOn && UnarmedScan(e, pl, pp, ec, dpl, side, now))
					{
						costed++;
					}
					continue;
				}
				bool hostile = N.IsInCombatWith(e, pl);
				int target = (hostile ? pl : 0);
				if (!hostile)
				{
					foreach (int c in side)
					{
						if (N.IsInCombatWith(e, c))
						{
							hostile = true;
							target = c;
							break;
						}
					}
				}
				if (hostile)
				{
					costed++;
					FleeDecide(e, pl, pp, ec, dpl, target, side, now);
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("flee scan: " + ex.Message);
			}
		}
	}

	private bool FleeDecide(int e, int pl, Vector3 pp, Vector3 ec, float dpl, int target, List<int> side, int now)
	{
		PersRec rec = PersonalityRec(e, pl, now);
		if (rec == null)
		{
			_flCool[e] = now + 4000;
			return false;
		}
		string kind = (PersonalityCore.Enabled ? rec.Kind : "normal");
		if (_surrendered.ContainsKey(e) || _s.Find(e) != null || (_cur != null && _cur.Ped == e))
		{
			return false;
		}
		if (N.IsOnMount(e))
		{
			return false;
		}
		Classify(e, pl, out var rel);
		float hf = 1f;
		try
		{
			int mx = N.MaxHealth(e);
			if (mx > 0)
			{
				hf = Math.Max(0f, Math.Min(1f, (float)N.Health(e) / (float)mx));
			}
		}
		catch
		{
		}
		try
		{
			string wcWhy;
			float wc = HoldUpWounds.Condition(Cfg, e, now, out wcWhy);
			if (wc >= 0f)
			{
				hf = Math.Min(hf, wc);
			}
		}
		catch
		{
		}
		int healthyFriends = 0;
		try
		{
			CountAlliesEx(e, rel, pl, out healthyFriends, out var _);
		}
		catch
		{
		}
		int his = 1 + Math.Max(0, healthyFriends);
		int mine = 1 + side.Count;
		int from = pl;
		float bd = Dist(N.Coords(pl), ec);
		foreach (int c in side)
		{
			float d = Dist(N.Coords(c), ec);
			if (d < bd)
			{
				bd = d;
				from = c;
			}
		}
		if (kind == "coward")
		{
			bool outn = PersonalityCore.OutnumberedBy(mine, his, PersonalityCore.CowardRatio);
			if (PersonalityCore.CowardRuns(outn, hf))
			{
				string reasonB = (outn ? ("outnumbered " + his + " v " + mine + " (his healthy side v your armed side, rule " + PersonalityCore.CowardRatio + ":1)") : ("hurt (condition " + hf.ToString("0.00") + " < " + PersonalityCore.CowardHurtBelow.ToString("0.00") + ")"));
				FleeStart(e, from, target, now, PersonalityCore.CowardFleeSec * 1000, "coward", reasonB, cancelOnHit: false, 0f, rec.Roll, dpl);
				return true;
			}
		}
		if (!FleeCore.Enabled)
		{
			_flCool[e] = now + 4000;
			return false;
		}
		bool evGrace = false;
		try
		{
			if (_evMenAt.TryGetValue(e, out var evAt))
			{
				evGrace = FleeCore.EventGraceActive(now, evAt);
			}
		}
		catch
		{
		}
		string why = FleeCore.WhyNot(enabled: true, N.Exists(e), !N.IsOnMount(e), eligible: true, _as.ContainsKey(e), _fl.ContainsKey(e), evGrace, held: false, downed: false, dpl, bd, mine, his, hf, kind, rec.FleeRoll);
		if (why != null)
		{
			if (FleeCore.IsRollReason(why) && _flStayLogged.Add(e))
			{
				Log.Info("[FLEE] ped=" + e + " stays: " + why + " (" + dpl.ToString("0") + " m from you, outnumbered " + his + " v " + mine + ", " + kind + ")");
			}
			_flCool[e] = now + 4000;
			return false;
		}
		FleeStart(e, from, target, now, FleeCore.FleeSec * 1000, "range", FleeCore.Reason(dpl, mine, his, kind, rec.FleeRoll), cancelOnHit: true, FleeCore.ClearM, rec.Roll, dpl);
		return true;
	}

	internal SimpleSurrenderCore.Status SimpleStatus(int ped)
	{
		if (!SimpleSurrenderCore.Enabled || ped == 0)
		{
			return default(SimpleSurrenderCore.Status);
		}
		try
		{
			bool handsUp = IsSurrendered(ped);
			string heldBy = null;
			try
			{
				Hostage h = _s.Find(ped);
				if (h != null)
				{
					if (h.State == HostageState.Surrendered)
					{
						heldBy = "Hostage holds him";
					}
					else if (h.State == HostageState.Bound)
					{
						heldBy = "tied";
					}
					else if (h.State == HostageState.Hogtied)
					{
						heldBy = "hogtied";
					}
				}
			}
			catch
			{
			}
			Session s = ((_cur != null && _cur.Ped == ped) ? _cur : null);
			bool gives = false;
			int bar = 0;
			string why = null;
			if (s != null && !handsUp && heldBy == null)
			{
				if (s.Class != PedClass.Enemy && s.Class != PedClass.Lawman)
				{
					gives = true;
					bar = 100;
				}
				else
				{
					gives = IntimidationAllowed(s);
					int grit = -1;
					int th = GritTune.Eff(GritRules.SurrenderGritThreshold);
					if (GritRules.Enabled && _grit.TryGetValue(ped, out var c) && c != null)
					{
						grit = c.Grit;
						why = c.Why;
					}
					if (GritRules.Enabled && (GritRules.IsLayered || s.Personality == "coward"))
					{
						try
						{
							th = GiveUpGrit.Threshold(MindOf(s, _s.Now), s.Nem != null);
						}
						catch
						{
						}
					}
					bar = ((grit >= 0) ? SimpleSurrenderCore.GritBar(grit, th, gives) : (gives ? 100 : SimpleSurrenderCore.HoldBar(s.RemainingMs, s.BaseMs)));
					if (!gives && string.IsNullOrEmpty(why))
					{
						why = ((!s.HeadAim) ? "aim at his head" : "his nerve holds");
					}
				}
			}
			if (handsUp && heldBy == null)
			{
				string stay = null;
				try
				{
					stay = StayReason(ped);
				}
				catch
				{
				}
				if (stay != null)
				{
					SimpleSurrenderCore.Status nr = SimpleSurrenderCore.NotReally(stay);
					SimpleNote(ped, nr, stay);
					return nr;
				}
			}
			SimpleSurrenderCore.Status st = SimpleSurrenderCore.Decide(enabled: true, handsUp, heldBy, s != null, s?.Refused ?? false, gives, bar, why);
			SimpleNote(ped, st, why);
			return st;
		}
		catch (Exception ex)
		{
			Log.Dbg("simple surrender status: " + ex.Message);
			return default(SimpleSurrenderCore.Status);
		}
	}

	private void SimpleNote(int ped, SimpleSurrenderCore.Status st, string full)
	{
		if (!st.Known)
		{
			return;
		}
		string key = st.Phase.ToString() + "/" + st.Bar / 10 + "/" + st.Why;
		if (!_ssLogged.TryGetValue(ped, out var i) || !(i == key))
		{
			if (_ssLogged.Count > 64)
			{
				_ssLogged.Clear();
			}
			_ssLogged[ped] = key;
			Log.Info(SimpleSurrenderCore.ChangeLog(ped, st, full));
		}
	}

	private void SimpleDraw(Session s)
	{
		if (!SimpleSurrenderCore.Enabled || !SimpleSurrenderCore.ShowLine || s == null)
		{
			return;
		}
		try
		{
			SimpleSurrenderCore.Status st = SimpleStatus(s.Ped);
			string line = SimpleSurrenderCore.Line(st);
			if (line.Length != 0)
			{
				float x = Cfg.MeterX;
				float y = Cfg.MeterY;
				N.Rect(x, y, 0.16399999f, 0.015999999f, 0, 0, 0, 160);
				float f = Math.Max(0f, Math.Min(1f, (float)st.Bar / 100f));
				if (f > 0f)
				{
					N.Rect(x - 0.08f + 0.16f * f / 2f, y, 0.16f * f, 0.01f, st.WillGive ? 60 : 200, st.WillGive ? 200 : 40, 30, 220);
				}
				if (_ssText == null)
				{
					_ssText = new TextElement(line, new PointF(0f, 0f), Cfg.MeterScale, Color.White, Alignment.Center, shadow: true, outline: true);
				}
				_ssText.Caption = line;
				_ssText.Position = new PointF(x * 1920f, (y - 0.035f) * 1080f);
				_ssText.Draw();
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("simple surrender draw: " + ex.Message);
		}
	}

	private void AimKeepStore0135(int e, int now)
	{
		if (AimKeepRule.Enabled && _chFirstSeen.TryGetValue(e, out var fs))
		{
			if (_aimKept0135.Count > 64)
			{
				_aimKept0135.Clear();
			}
			_aimKept0135[e] = new int[2]
			{
				now,
				Math.Max(0, now - fs)
			};
		}
	}

	private int AimKeepStart0135(int e, int now)
	{
		int[] i;
		bool has = _aimKept0135.TryGetValue(e, out i);
		int start = AimKeepRule.Start(AimKeepRule.Enabled, now, has, has ? i[0] : 0, has ? i[1] : 0, AimKeepRule.KeepMs);
		if (has && start != now)
		{
			Log.Info("[AIMKEEP] ped=" + e + " keeps " + i[1] / 1000 + " s of earned aim time (re-roll continues from it)");
		}
		return start;
	}

	private int UnarmedMatesCount0135(int ped, uint rel, int player)
	{
		if (!UnarmedMatesRule.Enabled)
		{
			return 0;
		}
		int i = 0;
		try
		{
			Vector3 b = N.Coords(ped);
			Ped[] allPeds = World.GetAllPeds();
			foreach (Ped p2 in allPeds)
			{
				if (!(p2 == null))
				{
					int h = p2.Handle;
					if (h != 0 && h != player && h != ped && !(Dist(N.Coords(h), b) > (float)UnarmedMatesRule.RadiusM) && !N.IsDead(h) && N.IsHuman(h) && N.RelGroup(h) == rel && !N.IsArmed(h) && !N.HasWeaponInHand(h) && _s.Find(h) == null)
					{
						i++;
					}
				}
			}
		}
		catch
		{
		}
		return i;
	}

	private void GritKneel0135Apply(int e)
	{
		if (!GritKneel0135.Enabled)
		{
			return;
		}
		try
		{
			if (N.Exists(e) && !N.IsDead(e) && !N.IsRagdoll(e) && !N.IsPedInWrithe(e) && !IsLying(e) && SetKneel(e, on: true))
			{
				Log.Info("[GRITKNEEL] ped=" + e + " dropped his gun under pressure: kneels, hands on head (crew path only; E hold-ups stay standing)");
			}
		}
		catch
		{
		}
	}

	private bool CombatWithCrew0135(int ped)
	{
		if (!HandsUpCombat0135.Enabled)
		{
			return false;
		}
		try
		{
			foreach (int c in _chCrew)
			{
				if (N.IsInCombatWith(ped, c))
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

	private static bool SpineDown0135(int ped)
	{
		if (!CaptiveDownCore.SpineStay)
		{
			return false;
		}
		try
		{
			string w;
			return HostageScript.WoundsCantStand(ped, out w) && CaptiveDownCore.IsSpine(w);
		}
		catch
		{
			return false;
		}
	}

	private bool UnarmedProfile(int e, int pl, int now, out PersRec rec, out bool brave, out int chargeRoll, out int runRoll, out string kind)
	{
		rec = PersonalityRec(e, pl, now, log: false);
		brave = false;
		chargeRoll = (runRoll = -1);
		kind = "normal";
		if (rec == null)
		{
			return false;
		}
		kind = (PersonalityCore.Enabled ? rec.Kind : "normal");
		int bravery = -1;
		string temper = null;
		bool nemMan = false;
		try
		{
			NemInfo nm = NemesisBridge.Lookup(e, pl, now, Cfg);
			if (nm != null && nm.Source == "nemesis")
			{
				bravery = nm.Bravery;
				temper = nm.Temper;
				nemMan = true;
			}
		}
		catch
		{
		}
		if (nemMan && !UnarmedCore.IncludeNemesis)
		{
			return false;
		}
		brave = UnarmedCore.IsBrave(kind, bravery, temper);
		chargeRoll = UnarmedCore.ChargeRoll(rec.Seed);
		runRoll = UnarmedCore.RunRoll(rec.Seed);
		return true;
	}

	private bool UnarmedScan(int e, int pl, Vector3 pp, Vector3 ec, float dpl, List<int> side, int now)
	{
		if (dpl > UnarmedCore.ScanM + 5f && !UnarmedCrewNear(ec, side, out var _))
		{
			return false;
		}
		bool hostile = false;
		int target = 0;
		try
		{
			hostile = N.IsInCombatWith(e, pl);
			if (hostile)
			{
				target = pl;
			}
		}
		catch
		{
		}
		if (!hostile)
		{
			foreach (int c3 in side)
			{
				try
				{
					if (N.IsInCombatWith(e, c3))
					{
						hostile = true;
						target = c3;
						break;
					}
				}
				catch
				{
				}
			}
		}
		if (!hostile)
		{
			_unSince.Remove(e);
			return false;
		}
		bool youGun = false;
		try
		{
			uint w = N.CurrentWeapon(pl);
			youGun = w != 0 && !_notAWeapon.Contains(w) && !N.IsMeleeWeapon(w);
		}
		catch
		{
		}
		float crewD;
		bool crewNear = UnarmedCrewNear(ec, side, out crewD);
		if (!UnarmedCore.GunThreat(youGun, dpl, crewNear ? crewD : (-1f)))
		{
			_unSince.Remove(e);
			return true;
		}
		if (!_unSince.TryGetValue(e, out var since))
		{
			_unSince[e] = now;
			since = now;
			if (_unSince.Count > 200)
			{
				_unSince.Clear();
			}
		}
		if (now - since < UnarmedCore.GraceSec * 1000)
		{
			return true;
		}
		if (_unRuns.TryGetValue(e, out var runs) && runs >= UnarmedCore.MaxRuns)
		{
			return true;
		}
		if (!UnarmedProfile(e, pl, now, out var rec, out var brave, out var chargeRoll, out var runRoll, out var kind))
		{
			_flCool[e] = now + 4000;
			return true;
		}
		if (_surrendered.ContainsKey(e) || _s.Find(e) != null || (_cur != null && _cur.Ped == e) || N.IsOnMount(e))
		{
			return true;
		}
		float dGun = (youGun ? dpl : 9999f);
		if (crewNear && crewD < dGun)
		{
			dGun = crewD;
		}
		int from = pl;
		float bd = dpl;
		foreach (int c2 in side)
		{
			float d2 = Dist(N.Coords(c2), ec);
			if (d2 < bd)
			{
				bd = d2;
				from = c2;
			}
		}
		string why;
		if (UnarmedWeightsCore.Enabled)
		{
			int phase = UnarmedWeightsCore.Phase(now - since, UnarmedCore.GraceSec * 1000);
			if (_ubPhase.TryGetValue(e, out var lastPh) && lastPh == phase)
			{
				_flCool[e] = now + 1000;
				return true;
			}
			int crewFrom = from;
			bool crewForSur = crewNear && from != pl;
			if (UnarmedWeightsCore.SingleDecision)
			{
				crewFrom = 0;
				float cfd = 9999f;
				foreach (int c in side)
				{
					try
					{
						if (Cfg.ExcludeTestRiders && !GritOddsCore.TestCountRiders && IsTestRiderPed(c))
						{
							continue;
						}
					}
					catch
					{
					}
					float d = Dist(N.Coords(c), ec);
					if (d < cfd)
					{
						cfd = d;
						crewFrom = c;
					}
				}
				crewForSur = crewFrom != 0 && cfd <= UnarmedCore.ClampM(UnarmedCore.CrewThreatM, 3f, 60f);
			}
			UnarmedWeightsCore.Beh beh = UnarmedWeighted(e, pl, kind, brave, rec, dpl, dGun, phase, crewForSur, now, refusal: false);
			if (beh == UnarmedWeightsCore.Beh.Surrender && crewForSur)
			{
				try
				{
					CrewHostSurrender(e, crewFrom, now, "unarmed, weighted", "UnarmedWeights " + kind);
				}
				catch (Exception ex)
				{
					Log.Info("[UNARMED-BEH] surrender failed: " + ex.Message);
				}
				_flCool[e] = now + 4000;
				return true;
			}
			if (beh != 0)
			{
				_flCool[e] = now + 4000;
				return true;
			}
			why = "weighted choice";
		}
		else if (UnarmedCore.Decide(kind, brave, chargeRoll, runRoll, dGun, out why) == UnarmedCore.Act.Fight)
		{
			if (_unStayLogged.Add(e))
			{
				Log.Info(UnarmedCore.StayLine(e, kind, why));
			}
			_flCool[e] = now + 4000;
			return true;
		}
		_unRuns[e] = (_unRuns.TryGetValue(e, out var r0) ? r0 : 0) + 1;
		Log.Info(UnarmedCore.RunLine(e, kind, why, dGun, UnarmedCore.FleeSec));
		FleeStart(e, from, target, now, UnarmedCore.FleeSec * 1000, "unarmed", "fists vs a gun, " + kind, cancelOnHit: false, 0f, chargeRoll, dpl);
		return true;
	}

	private bool UnarmedCrewNear(Vector3 ec, List<int> side, out float nearest)
	{
		nearest = -1f;
		foreach (int item in side)
		{
			float d = Dist(N.Coords(item), ec);
			if (nearest < 0f || d < nearest)
			{
				nearest = d;
			}
		}
		if (nearest >= 0f)
		{
			return nearest <= UnarmedCore.CrewThreatM;
		}
		return false;
	}

	private bool UnarmedRefuseBolt(Session cur, int player, int now)
	{
		if (!UnarmedCore.RefuseOn || !cur.UnarmedGun)
		{
			return false;
		}
		if (!UnarmedProfile(cur.Ped, player, now, out var rec, out var brave, out var chargeRoll, out var runRoll, out var kind))
		{
			kind = "normal";
			brave = false;
			chargeRoll = (runRoll = 99);
			if (UnarmedCore.TestRoll >= 0)
			{
				chargeRoll = (runRoll = UnarmedCore.TestRoll);
			}
		}
		string why;
		if (UnarmedWeightsCore.Enabled && UnarmedWeightsCore.SingleDecision && rec != null)
		{
			int sv;
			int sinceT = (_unSince.TryGetValue(cur.Ped, out sv) ? sv : now);
			int ph = UnarmedWeightsCore.Phase(now - sinceT, UnarmedCore.GraceSec * 1000);
			UbDec d0;
			UnarmedWeightsCore.Beh wb = ((!_ubDec.TryGetValue(cur.Ped, out d0) || d0.Phase != ph || now - d0.At >= 30000) ? UnarmedWeighted(cur.Ped, player, kind, brave, rec, cur.Dist, cur.Dist, ph, crewForSur: false, now, refusal: true) : d0.B);
			float hurt = -1f;
			try
			{
				int mh = N.MaxHealth(cur.Ped);
				if (mh > 0)
				{
					hurt = (float)N.Health(cur.Ped) / (float)mh;
				}
			}
			catch
			{
			}
			if (UnarmedWeightsCore.RefusalHolds(wb, cur.Dist, hurt))
			{
				Log.Info(UnarmedWeightsCore.HoldLine(cur.Ped, kind, wb, cur.Dist));
				return false;
			}
			why = UnarmedWeightsCore.BoltWhy(wb, cur.Dist, hurt);
		}
		else if (UnarmedCore.Decide(kind, brave, chargeRoll, runRoll, cur.Dist, out why) == UnarmedCore.Act.Fight)
		{
			Log.Info(UnarmedCore.StayLine(cur.Ped, kind, why));
			return false;
		}
		cur.Refused = true;
		_refusedUntil[cur.Ped] = now + 60000;
		try
		{
			N.BlockEvents(cur.Ped, on: false);
			N.KeepTask(cur.Ped, on: false);
			try
			{
				N.StopAnim(cur.Ped, "mech_busted@arrest", "hands_up_transition");
			}
			catch
			{
			}
			if (_animPed == cur.Ped)
			{
				_animPed = 0;
			}
			N.ClearTasks(cur.Ped);
			N.SmartFlee(cur.Ped, player, 100f);
		}
		catch
		{
		}
		Log.Info(UnarmedCore.BoltLine(cur.Ped, kind, why));
		try
		{
			_s.Hint("He bolts!");
		}
		catch
		{
		}
		_mem.Remove(cur.Ped);
		_cur = null;
		N.ReleasePlayerControl();
		return true;
	}

	internal void OddsFor(int ped, uint rel, int player, bool mineCounts, out int mine, out int his)
	{
		string wo;
		int crewO = CountArmedCrewNear(ped, player, out wo, forOdds: true);
		OddsSides(ped, rel, player, crewO, mineCounts, out mine, out his);
	}

	private UnarmedWeightsCore.Beh UnarmedWeighted(int e, int pl, string kind, bool brave, PersRec rec, float dpl, float dGun, int phase, bool crewForSur, int now, bool refusal)
	{
		int mine = -1;
		int his = -1;
		float numbers = 0f;
		if (GritOddsCore.Enabled)
		{
			try
			{
				OddsFor(e, N.RelGroup(e), pl, dpl <= Cfg.SurroundRangeM, out mine, out his);
				numbers = GritOddsCore.NumbersPoints(mine, his);
			}
			catch
			{
				mine = (his = -1);
				numbers = 0f;
			}
		}
		bool chargeOk = brave && dGun <= UnarmedCore.ClampM(UnarmedCore.ChargeMaxM, 3f, 40f);
		UnarmedWeightsCore.W w = UnarmedWeightsCore.Weights(kind, brave, numbers, phase, chargeOk, UnarmedCore.GritOn ? UnarmedCore.ClampGrit(UnarmedCore.GritDiscount) : 0);
		int roll = UnarmedWeightsCore.Roll(rec.Seed, phase);
		UnarmedWeightsCore.Beh beh = UnarmedWeightsCore.Pick(w, roll);
		if (_ubPhase.Count > 200)
		{
			_ubPhase.Clear();
		}
		if (_ubDec.Count > 200)
		{
			_ubDec.Clear();
		}
		_ubPhase[e] = phase;
		_ubDec[e] = new UbDec
		{
			Phase = phase,
			B = beh,
			At = now
		};
		string tgt = null;
		if (beh == UnarmedWeightsCore.Beh.Surrender)
		{
			tgt = (refusal ? "he refused your demand: no run, left to your hold-up" : (crewForSur ? "hands up to the crew man" : "no crew man within range (test riders do not count): left to your hold-up, he does not run"));
		}
		else if (refusal)
		{
			tgt = "asked by his refusal of your demand";
		}
		try
		{
			GritLogEmit("unarmed-beh", e, "Enemy", gun: false, armed: false, beh.ToString().ToUpperInvariant(), UnarmedCore.GritOn ? (45 - UnarmedCore.ClampGrit(UnarmedCore.GritDiscount)) : 45, -1, "weights flee " + UnarmedWeightsCore.Pct(w.Flee, w.Total) + " / surrender " + UnarmedWeightsCore.Pct(w.Sur, w.Total) + " / stay " + UnarmedWeightsCore.Pct(w.Stay, w.Total) + " / charge " + UnarmedWeightsCore.Pct(w.Charge, w.Total) + " (personality " + w.Pers.ToString("0") + ", numbers " + numbers.ToString("+0.0;-0.0;0.0") + ", phase " + phase + ") roll=" + roll + (refusal ? ", asked by his refusal" : ""));
		}
		catch
		{
		}
		Log.Info(UnarmedWeightsCore.Line(e, kind, brave, UnarmedCore.GritOn ? (45 - UnarmedCore.ClampGrit(UnarmedCore.GritDiscount)) : 45, numbers, mine, his, phase, w, roll, beh, tgt));
		return beh;
	}

	private int NearestCrewForSurrender(Vector3 ec, List<int> crew, out float dist)
	{
		int best = 0;
		dist = 9999f;
		if (crew == null)
		{
			return 0;
		}
		foreach (int c in crew)
		{
			try
			{
				if (Cfg.ExcludeTestRiders && !GritOddsCore.TestCountRiders && IsTestRiderPed(c))
				{
					continue;
				}
			}
			catch
			{
			}
			float d = Dist(N.Coords(c), ec);
			if (d < dist)
			{
				dist = d;
				best = c;
			}
		}
		return best;
	}

	private bool AssessFlipDecide(int e, int pl, int now, Vector3 ec, float near, List<int> crew)
	{
		if (!UnarmedProfile(e, pl, now, out var rec, out var brave, out var _, out var _, out var kind))
		{
			return false;
		}
		float dpl = Dist(ec, N.Coords(pl));
		float cfd;
		int crewFrom = NearestCrewForSurrender(ec, crew, out cfd);
		bool crewOk = crewFrom != 0 && cfd <= UnarmedCore.ClampM(UnarmedCore.CrewThreatM, 3f, 60f);
		UnarmedWeightsCore.Beh beh = UnarmedWeighted(e, pl, kind, brave, rec, dpl, dpl, 1, crewOk, now, refusal: false);
		if (beh == UnarmedWeightsCore.Beh.Stay || beh == UnarmedWeightsCore.Beh.Charge)
		{
			Log.Info("[ASSESS] ped=" + e + " " + kind + " badly outnumbered, weighted choice " + beh.ToString().ToUpperInvariant() + ": fights on");
			return false;
		}
		if (beh == UnarmedWeightsCore.Beh.Surrender && crewOk)
		{
			CrewHostSurrender(e, crewFrom, now, "armed, outnumbered", "Assess " + kind);
			Log.Info("[ASSESS] ped=" + e + " " + kind + " badly outnumbered: GAVE UP to crew ped=" + crewFrom + " (" + cfd.ToString("0.0") + " m), weapon dropped");
			return true;
		}
		int from = pl;
		float bd = dpl;
		foreach (int c in crew)
		{
			float d = Dist(N.Coords(c), ec);
			if (d < bd)
			{
				bd = d;
				from = c;
			}
		}
		_unRuns[e] = (_unRuns.TryGetValue(e, out var r0) ? r0 : 0) + 1;
		Log.Info("[ASSESS] ped=" + e + " " + kind + " badly outnumbered, weighted choice " + beh.ToString().ToUpperInvariant() + ((beh == UnarmedWeightsCore.Beh.Surrender) ? " but no crew man in range: runs instead" : "") + ": runs " + UnarmedCore.FleeSec + " s, never fights at these odds");
		FleeStart(e, from, (from == pl) ? pl : from, now, UnarmedCore.FleeSec * 1000, "assess", "armed, badly outnumbered, " + kind, cancelOnHit: false, 0f, 0, dpl);
		return true;
	}
}
