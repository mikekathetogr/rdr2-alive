using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Honor.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace HonorMod;

public class HonorScript : Script
{
	private readonly CombatTally _tally = new CombatTally();

	private readonly HashSet<int> _deadScan = new HashSet<int>();

	private readonly HashSet<int> _testMen = new HashSet<int>();

	private int _nextSummary;

	public const string Version = "0.1.2";

	private string _dir;

	private string _iniPath;

	private HonorConfig _cfg = HonorConfig.Defaults();

	private readonly HonorGuard _g = new HonorGuard();

	private readonly Dictionary<uint, string> _relNames = new Dictionary<uint, string>();

	private readonly Dictionary<uint, string> _modelNames = new Dictionary<uint, string>();

	private readonly HashSet<uint> _gangRels = new HashSet<uint>();

	private readonly HashSet<uint> _lawRels = new HashSet<uint>();

	private readonly HashSet<uint> _gangModels = new HashSet<uint>();

	private readonly Dictionary<int, VictimFacts> _cache = new Dictionary<int, VictimFacts>();

	private readonly HashSet<int> _surrendered = new HashSet<int>();

	private readonly HashSet<int> _countedDead = new HashSet<int>();

	private uint _testFoes;

	private bool _maps;

	private bool _woundsHooked;

	private bool _hostageHooked;

	private int _nextHook;

	private int _nextScan;

	private int _floorLogged;

	private int _lastOk = int.MinValue;

	private bool _broken;

	private readonly HashSet<int> _woundLogged = new HashSet<int>();

	private int _woundAccepted;

	private int _tbJudgeAt;

	private int _tbH0;

	private int _tbHo0;

	private int _tbS0;

	private int _tbK0;

	private int _tbC0;

	private int[] _tbMen;

	private static int Now
	{
		get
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
	}

	private void CountsInit()
	{
		_tally.FightGapMs = _cfg.FightGapMs;
		CountsRules011.Enabled = _cfg.SplitKillCategories;
		if (!_cfg.SplitKillCategories)
		{
			Log.Info("[COUNT] off (Honor.ini [Counts] SplitKillCategories=false) - 0.1.0 behaviour");
			return;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Honor.v1.Counts", (Func<string>)(() => _tally.Line()));
			AppDomain.CurrentDomain.SetData("Honor.v1.CountOf", new Func<string, int>(CountOf));
			Log.Info("[COUNT] on: fight gap " + _cfg.FightGapMs + " ms; bus Honor.v1.Counts (string) and Honor.v1.CountOf(hit|hostage|subdued|killed|crewkilled)");
		}
		catch (Exception ex)
		{
			Log.Error("[COUNT] bus: " + ex.Message);
		}
	}

	private int CountOf(string name)
	{
		return (name ?? "").Trim().ToLowerInvariant() switch
		{
			"hit" => _tally.Hit, 
			"hostage" => _tally.Hostage, 
			"subdued" => _tally.Subdued, 
			"killed" => _tally.Killed, 
			"crewkilled" => _tally.KilledCrew, 
			_ => -1, 
		};
	}

	private static string WoundsBodyState(int ped)
	{
		try
		{
			return (AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") is Func<int, string> func) ? func(ped) : null;
		}
		catch
		{
			return null;
		}
	}

	private static bool HostageHandsUp(int ped)
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("HostageMod.v1.IsHandsUp") is Func<int, bool> func && func(ped);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsHumanPed(int ped)
	{
		try
		{
			return PED.IS_PED_HUMAN(ped);
		}
		catch
		{
			return true;
		}
	}

	private void LogCount(string what, int ped, string extra)
	{
		Log.Info("[COUNT] " + what + " ped=" + ped + ((extra != null) ? (" " + extra) : "") + " -> " + _tally.Line());
	}

	private bool CountScan(int now, int h, int player, bool dead, bool hurt, bool youKilled, int src)
	{
		bool result = true;
		if (!IsHumanPed(h) || IsCrew(h))
		{
			return result;
		}
		if (dead)
		{
			_deadScan.Add(h);
			if (_tally.IsCounted(h))
			{
				return result;
			}
			bool flag = youKilled || _testMen.Contains(h);
			bool flag2 = !flag && src != 0 && src != player && IsCrew(src);
			if (!flag && !flag2)
			{
				return result;
			}
			string text = WoundsBodyState(h);
			if (text != null && text.StartsWith("unconscious", StringComparison.OrdinalIgnoreCase))
			{
				return result;
			}
			if (_tally.NoteKilled(h, flag, flag2))
			{
				LogCount("KILLED", h, flag ? "by=you" : ("by=crew(ped " + src + ")"));
			}
			return result;
		}
		if (hurt && !_tally.Knows(h))
		{
			_tally.NoteHit(now, h, out var fightId);
			LogCount("HIT", h, "fight #" + fightId + " (first seen hurt)");
		}
		else if (hurt)
		{
			result = false;
		}
		if (_tally.HitRecently(now, h))
		{
			string text2 = WoundsBodyState(h);
			if (CombatTally.IsKnockOutState(text2))
			{
				if (_tally.NoteSubdued(now, h))
				{
					LogCount("SUBDUED", h, "knocked out (Wounds BodyState '" + text2 + "')");
				}
			}
			else if ((HostageHandsUp(h) || _surrendered.Contains(h)) && _tally.NoteSubdued(now, h))
			{
				LogCount("SUBDUED", h, "surrendered after he was hit");
			}
		}
		return result;
	}

	private void CountsEndOfScan(int now)
	{
		if (!_cfg.SplitKillCategories)
		{
			return;
		}
		TbJudge(now);
		if (now >= _nextSummary)
		{
			_nextSummary = now + 2000;
			if (_cfg.LogHitSummary)
			{
				foreach (string item in _tally.Sweep(now, _deadScan))
				{
					Log.Info(item + " -> " + _tally.Line());
				}
			}
		}
		_deadScan.Clear();
	}

	private void CountWoundHit(int ped)
	{
		if (_cfg.SplitKillCategories)
		{
			int num = N.PlayerPed();
			if (num != 0 && ped != 0 && ped != num && N.Exists(ped) && !N.IsDead(ped) && (N.YouHurt(ped, num) || _testMen.Contains(ped)) && !IsCrew(ped) && IsHumanPed(ped) && _tally.NoteHit(Now, ped, out var fightId))
			{
				LogCount("HIT", ped, "fight #" + fightId + " (new fight: " + _cfg.FightGapMs + " ms since his last hit)");
			}
		}
	}

	private void CountHostageEvent(string kind, int ped)
	{
		if (!_cfg.SplitKillCategories || ped == 0)
		{
			return;
		}
		if (CombatTally.IsCaptureStart(kind))
		{
			if (_tally.NoteCaptured(ped))
			{
				LogCount("HOSTAGE", ped, "(" + kind + ")");
			}
		}
		else if (CombatTally.IsCaptureEnd(kind))
		{
			_tally.NoteCaptureEnded(ped);
		}
	}

	public HonorScript()
	{
		_dir = ResolveDir(out var how);
		Log.FilePath = Path.Combine(_dir, "Honor.log");
		_iniPath = Path.Combine(_dir, "Honor.ini");
		LoadIni();
		_g.Load(_cfg);
		Log.Verbose = _cfg.LogVerbose;
		Log.Info("---- Honor 0.1.2 start, log=" + Log.FilePath + " (dir from " + how + ") Enabled=" + _cfg.Enabled + " NoLossVsGang=" + _cfg.NoLossVsGang + " NoLossVsSurrendered=" + _cfg.NoLossVsSurrendered + " HonorGlobal=" + _cfg.HonorGlobal + " (0x" + _cfg.HonorGlobal.ToString("X") + ")");
		CountsInit();
		TbHookInstall();
		base.Interval = 50;
		base.Tick += OnTick;
		base.Aborted += OnAborted;
	}

	private void OnAborted(object sender, EventArgs e)
	{
		Log.FlushNow();
	}

	private void LoadIni()
	{
		try
		{
			if (File.Exists(_iniPath))
			{
				_cfg = HonorConfig.Parse(File.ReadAllText(_iniPath));
			}
			else
			{
				_cfg = HonorConfig.Defaults();
			}
		}
		catch (Exception ex)
		{
			Log.Error("ini: " + ex.Message);
			_cfg = HonorConfig.Defaults();
		}
	}

	private void BuildMaps()
	{
		if (!_maps)
		{
			_maps = true;
			string[] gangRelNames = Catalog.GangRelNames;
			foreach (string text in gangRelNames)
			{
				uint num = Catalog.Joaat(text);
				_gangRels.Add(num);
				_relNames[num] = text;
			}
			gangRelNames = Catalog.LawRelNames;
			foreach (string text2 in gangRelNames)
			{
				uint num2 = Catalog.Joaat(text2);
				_lawRels.Add(num2);
				_relNames[num2] = text2;
			}
			_testFoes = Catalog.Joaat("TESTBENCH_FOES");
			_relNames[_testFoes] = "TESTBENCH_FOES";
			_relNames[Catalog.Joaat("REL_CIVMALE")] = "REL_CIVMALE";
			_relNames[Catalog.Joaat("REL_CIVFEMALE")] = "REL_CIVFEMALE";
			gangRelNames = Catalog.GangModels;
			foreach (string text3 in gangRelNames)
			{
				uint num3 = Catalog.Joaat(text3);
				_gangModels.Add(num3);
				_modelNames[num3] = text3;
			}
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		try
		{
			int now = Now;
			Log.FlushIfDue(now);
			if (!_cfg.Enabled)
			{
				base.Interval = 1000;
				return;
			}
			base.Interval = 50;
			HookBuses(now);
			Scan(now);
			TickHonor(now);
		}
		catch (Exception ex)
		{
			Log.Error("tick: " + ex.GetType().Name + " " + ex.Message);
		}
	}

	private void TickHonor(int now)
	{
		if (_broken)
		{
			return;
		}
		if (!N.ReadHonor(_cfg.HonorGlobal, out var raw))
		{
			_broken = true;
			Log.Info("honor: can't read the honor global (" + _cfg.HonorGlobal + ") - this script will not write honor");
			return;
		}
		if (raw < -400 || raw > 400)
		{
			if (_floorLogged == 0)
			{
				_floorLogged = 1;
				Log.Info("honor: global " + _cfg.HonorGlobal + " holds " + raw + " (not honor on this game build?) - this script will not write honor");
			}
			_broken = true;
			return;
		}
		if (!_g.Seen)
		{
			int num = N.Scaled(raw);
			Log.Info("honor: " + num + " (raw " + raw + ")");
			if (raw <= -320)
			{
				Log.Info("honor is already at the floor (raw " + raw + ") - a further loss will not show as a number change until honor goes up");
			}
		}
		int restoreTo;
		HonorDecision honorDecision = _g.OnRead(now, raw, out restoreTo);
		switch (honorDecision)
		{
		case HonorDecision.Restore:
		case HonorDecision.Hold:
			if (N.WriteHonor(_cfg.HonorGlobal, restoreTo))
			{
				Log.Info(((honorDecision == HonorDecision.Hold) ? "HOLD " : "RESTORE ") + "honor raw " + raw + " -> " + restoreTo + " (scaled " + N.Scaled(restoreTo) + ") why=" + _g.LastWhy + " restores=" + _g.Restores + " (player honor only, no ped writes)");
			}
			else
			{
				Log.Error("honor write failed (raw was " + raw + ", wanted " + restoreTo + ")");
			}
			break;
		case HonorDecision.AcceptLoss:
			Log.Info("honor loss accepted: raw " + raw + " (scaled " + N.Scaled(raw) + ") - no qualifying gang / test-enemy / surrendered victim in the last " + _cfg.WindowMs + " ms");
			break;
		case HonorDecision.AcceptGain:
			Log.Info("honor: " + N.Scaled(raw) + " (raw " + raw + ")");
			break;
		default:
			if (_g.Seen && raw != _lastOk && _cfg.LogVerbose)
			{
				Log.Dbg("honor still " + N.Scaled(raw) + " (raw " + raw + ")");
			}
			break;
		}
		_lastOk = raw;
	}

	private void HookBuses(int now)
	{
		if (now < _nextHook)
		{
			return;
		}
		_nextHook = now + 3000;
		if (!_woundsHooked)
		{
			try
			{
				if (AppDomain.CurrentDomain.GetData("WoundsMod.v1.Subscribe") is Action<Action<string, int, string>> action)
				{
					action(OnWoundEvent);
					_woundsHooked = true;
					Log.Info("bus: subscribed to WoundsMod.v1");
				}
			}
			catch (Exception ex)
			{
				Log.Dbg("wounds hook: " + ex.Message);
			}
		}
		if (_hostageHooked)
		{
			return;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("HostageMod.v1.Subscribe") is Action<Action<string, int, string>> action2)
			{
				action2(OnHostageEvent);
				_hostageHooked = true;
				Log.Info("bus: subscribed to HostageMod.v1");
			}
		}
		catch (Exception ex2)
		{
			Log.Dbg("hostage hook: " + ex2.Message);
		}
	}

	private void OnWoundEvent(string kind, int ped, string detail)
	{
		try
		{
			if (ped == 0)
			{
				return;
			}
			string text = kind ?? "";
			bool woundEventFix = _cfg.WoundEventFix;
			if (!WoundFilter.KindAccepted(text, woundEventFix))
			{
				return;
			}
			if (text.Equals("wounded", StringComparison.OrdinalIgnoreCase))
			{
				CountWoundHit(ped);
			}
			string text2 = detail ?? "";
			if (!((!woundEventFix) ? (text2.IndexOf("by=player", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("by=you", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("player", StringComparison.OrdinalIgnoreCase) >= 0 || text2.Length == 0) : WoundEventIsYours(ped, text2)))
			{
				if (woundEventFix && _cfg.LogVerbose)
				{
					Log.Dbg("wound event " + text + " ped=" + ped + " not yours (no damage flag)");
				}
			}
			else
			{
				_woundAccepted++;
				Remember(Now, ped, "wounds:" + text, !woundEventFix || _woundLogged.Add(ped));
				if (_woundLogged.Count > 400)
				{
					_woundLogged.Clear();
				}
			}
		}
		catch (Exception ex)
		{
			Log.Dbg("wound event: " + ex.Message);
		}
	}

	private bool WoundEventIsYours(int ped, string detail)
	{
		if (WoundFilter.TextSaysPlayer(detail))
		{
			return true;
		}
		int num = N.PlayerPed();
		if (num == 0 || ped == num)
		{
			return false;
		}
		if (N.Exists(ped))
		{
			return N.YouHurt(ped, num);
		}
		return false;
	}

	private void OnHostageEvent(string kind, int ped, string detail)
	{
		try
		{
			if (ped == 0)
			{
				return;
			}
			string text = (kind ?? "").ToLowerInvariant();
			CountHostageEvent(text, ped);
			if (text.IndexOf("surrender", StringComparison.Ordinal) >= 0 || text.IndexOf("handsup", StringComparison.Ordinal) >= 0 || text.IndexOf("hands-up", StringComparison.Ordinal) >= 0 || text.IndexOf("hostage", StringComparison.Ordinal) >= 0 || text.IndexOf("hogtie", StringComparison.Ordinal) >= 0 || text.IndexOf("cuff", StringComparison.Ordinal) >= 0 || text.IndexOf("tie", StringComparison.Ordinal) >= 0)
			{
				_surrendered.Add(ped);
				if (_surrendered.Count > 80)
				{
					_surrendered.Clear();
				}
				CacheFacts(ped, forcedSurrender: true);
			}
		}
		catch
		{
		}
	}

	private void Scan(int now)
	{
		if (now < _nextScan)
		{
			return;
		}
		_nextScan = now + 100;
		BuildMaps();
		int num = N.PlayerPed();
		if (num == 0 || !N.Exists(num))
		{
			return;
		}
		Ped[] allPeds;
		try
		{
			allPeds = World.GetAllPeds();
		}
		catch
		{
			return;
		}
		Vector3 position;
		try
		{
			position = Game.Player.Character.Position;
		}
		catch
		{
			return;
		}
		Ped[] array = allPeds;
		foreach (Ped ped in array)
		{
			int num2 = 0;
			try
			{
				num2 = ped.Handle;
			}
			catch
			{
				continue;
			}
			if (num2 == 0 || num2 == num)
			{
				continue;
			}
			try
			{
				if (position.DistanceTo(ped.Position) > 80f)
				{
					continue;
				}
			}
			catch
			{
			}
			if (!N.Exists(num2))
			{
				continue;
			}
			bool flag = N.IsDead(num2);
			if (!flag)
			{
				CacheFacts(num2, forcedSurrender: false);
			}
			bool flag2 = N.YouHurt(num2, num);
			int num3 = 0;
			if (flag)
			{
				try
				{
					num3 = N.SourceOfDeath(num2);
				}
				catch
				{
				}
			}
			bool flag3 = flag && num3 == num;
			bool flag4 = !_cfg.SplitKillCategories || CountScan(now, num2, num, flag, flag2, flag3, num3);
			if (!(flag2 || flag3))
			{
				continue;
			}
			if (flag)
			{
				if (_countedDead.Contains(num2))
				{
					continue;
				}
				_countedDead.Add(num2);
				if (_countedDead.Count > 80)
				{
					_countedDead.Clear();
					_countedDead.Add(num2);
				}
			}
			Remember(now, num2, flag3 ? "killed" : "hurt", flag3 || flag4);
		}
		if (_countedDead.Count > 120)
		{
			_countedDead.Clear();
		}
		CountsEndOfScan(now);
	}

	private void CacheFacts(int ped, bool forcedSurrender)
	{
		BuildMaps();
		VictimFacts value = Snapshot(ped, forcedSurrender);
		_cache[ped] = value;
		if (_cache.Count > 120)
		{
			_cache.Clear();
			_cache[ped] = value;
		}
	}

	private VictimFacts Snapshot(int ped, bool forcedSurrender)
	{
		BuildMaps();
		uint num = N.RelGroup(ped);
		uint num2 = N.Model(ped);
		bool flag = N.IsHogtied(ped) || N.IsBeingHogtied(ped);
		bool law = _lawRels.Contains(num);
		bool testEnemy = num == _testFoes || IsTestBenchEnemy(ped);
		bool gangRel = _gangRels.Contains(num);
		bool gangModel = _gangModels.Contains(num2) || ModelLooksGang(num2);
		bool crew = IsCrew(ped);
		bool flag2 = forcedSurrender || _surrendered.Contains(ped);
		_relNames.TryGetValue(num, out var value);
		_modelNames.TryGetValue(num2, out var value2);
		bool armyFirst = ArmyAttackedFirst013(ped, num2);
		return new VictimFacts
		{
			ArmyAttackedFirst = armyFirst,
			GangRel = gangRel,
			GangModel = gangModel,
			TestEnemy = testEnemy,
			Surrendered = flag2,
			Hogtied = flag,
			HandsUp = (flag2 && !flag),
			Law = law,
			Crew = crew,
			Player = false,
			RelName = (value ?? ("0x" + num.ToString("X8"))),
			ModelName = (value2 ?? ("0x" + num2.ToString("X8")))
		};
	}

	private readonly HashSet<int> _armyHostile013 = new HashSet<int>();

	private static readonly uint ArmyM013 = Catalog.Joaat("S_M_M_ARMY_01");

	private static readonly uint ArmyY013 = Catalog.Joaat("S_M_Y_ARMY_01");

	// 0.1.3 (#17): a soldier counts as "attacked first" if he hurt you, or was fighting you before you hurt him.
	// Remembered per ped, so the later kill still qualifies. Kill switch: Honor.ini NoLossVsArmyAttackers=false.
	private bool ArmyAttackedFirst013(int ped, uint model)
	{
		if (_cfg == null || !_cfg.NoLossVsArmyAttackers || (model != ArmyM013 && model != ArmyY013))
		{
			return false;
		}
		if (_armyHostile013.Contains(ped))
		{
			return true;
		}
		try
		{
			int pl = N.PlayerPed();
			bool hurtYou = ENTITY.HAS_ENTITY_BEEN_DAMAGED_BY_ENTITY(pl, ped, p2: true, p3: true);
			bool foughtFirst = !N.IsDead(ped) && PED.IS_PED_IN_COMBAT(ped, pl) && !N.YouHurt(ped, pl);
			if (hurtYou || foughtFirst)
			{
				if (_armyHostile013.Count > 64)
				{
					_armyHostile013.Clear();
				}
				_armyHostile013.Add(ped);
				Log.Info("army ped=" + ped + " attacked first (" + (hurtYou ? "hurt you" : "fighting you before you hurt him") + ") - killing him costs no honor");
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool ModelLooksGang(uint model)
	{
		return false;
	}

	private static bool IsTestBenchEnemy(int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("TestBench.v1.IsEnemy") is Func<int, bool> func)
			{
				return func(ped);
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool IsCrew(int ped)
	{
		try
		{
			if (AppDomain.CurrentDomain.GetData("OutfitMod.v1.IsMember") is Func<int, bool> func && func(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("TestBench.v1.IsCrew") is Func<int, bool> func2 && func2(ped))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void Remember(int now, int ped, string how, bool logIt = true)
	{
		if (!_cache.TryGetValue(ped, out var value) || value == null)
		{
			value = Snapshot(ped, _surrendered.Contains(ped));
		}
		bool qualify;
		string text = Qualify.Why(value, _g.NoLossVsGang, _g.NoLossVsSurrendered, out qualify);
		_g.NoteVictim(now, ped, qualify, text);
		if (logIt)
		{
			Log.Info("victim ped=" + ped + " how=" + how + " qualify=" + qualify + " why=" + text + " rel=" + value.RelName + " model=" + value.ModelName + " gangRel=" + value.GangRel + " gangModel=" + value.GangModel + " test=" + value.TestEnemy + " surrendered=" + value.Surrendered + " hogtied=" + value.Hogtied + " law=" + value.Law + " crew=" + value.Crew);
		}
	}

	internal string StatusLine()
	{
		string text = (_g.Seen ? ("honor raw " + _g.LastRaw + " scaled " + N.Scaled(_g.LastRaw)) : "honor not read yet");
		return "Honor 0.1.3 Enabled=" + _cfg.Enabled + " NoLossVsGang=" + _cfg.NoLossVsGang + " NoLossVsSurrendered=" + _cfg.NoLossVsSurrendered + " " + text + " restores=" + _g.Restores + ((_g.Restores > 0) ? (" last=" + _g.LastWhy) : "");
	}

	private string ResolveDir(out string how)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string text = Path.Combine(directoryName, "scripts");
				if (Directory.Exists(text))
				{
					how = "game exe\\scripts";
					return text;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (!string.IsNullOrEmpty(base.BaseDirectory) && Directory.Exists(base.BaseDirectory))
			{
				how = "Script.BaseDirectory";
				return base.BaseDirectory;
			}
		}
		catch
		{
		}
		try
		{
			string directoryName2 = Path.GetDirectoryName(typeof(HonorScript).Assembly.Location);
			if (!string.IsNullOrEmpty(directoryName2) && Directory.Exists(directoryName2))
			{
				how = "assembly location";
				return directoryName2;
			}
		}
		catch
		{
		}
		how = "cwd";
		return Directory.GetCurrentDirectory();
	}

	private void TbHookInstall()
	{
		if (!_cfg.TestBenchHookEnabled)
		{
			Log.Info("[TESTBENCH-HOOK] off (Honor.ini [TestBenchHook] Enabled=false)");
			return;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Honor.v1.TestBenchHook", new Func<string, string, string>(TbHook));
			Log.Info("[TESTBENCH-HOOK] bus Honor.v1.TestBenchHook up");
		}
		catch (Exception ex)
		{
			Log.Error("[TESTBENCH-HOOK] bus: " + ex.Message);
		}
	}

	private string TbHook(string cmd, string arg)
	{
		try
		{
			switch ((cmd ?? "").Trim().ToLowerInvariant())
			{
			case "":
			case "status":
			case "honor":
				return "Honor: " + StatusLine();
			case "splitcounts":
				return TbSplitCounts((arg ?? "").Trim().ToLowerInvariant());
			case "woundfilter":
				return TbWoundFilter();
			default:
				return "Honor test hook: unknown command " + cmd + " (status and splitcounts run|clear; it never writes honor)";
			}
		}
		catch (Exception ex)
		{
			return "Honor test hook failed: " + ex.Message;
		}
	}

	private string TbSplitCounts(string what)
	{
		if (!_cfg.SplitKillCategories)
		{
			return "INFO: [Counts] SplitKillCategories=false - nothing to test.";
		}
		if (what == "clear")
		{
			_testMen.Clear();
			_tbJudgeAt = 0;
			Log.Info("[SPLITCOUNTS-TEST] cleared");
			return "splitcounts test cleared";
		}
		if (what != "run")
		{
			return "splitcounts: give run or clear.";
		}
		int num = N.PlayerPed();
		if (num == 0)
		{
			return "splitcounts: no player ped";
		}
		List<KeyValuePair<float, int>> list = new List<KeyValuePair<float, int>>();
		Vector3 position = Game.Player.Character.Position;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			int handle;
			try
			{
				handle = ped.Handle;
			}
			catch
			{
				continue;
			}
			if (handle != 0 && handle != num && N.Exists(handle) && !N.IsDead(handle) && !IsCrew(handle) && IsHumanPed(handle))
			{
				float num2;
				try
				{
					num2 = position.DistanceTo(ped.Position);
				}
				catch
				{
					continue;
				}
				if (num2 <= 12f)
				{
					list.Add(new KeyValuePair<float, int>(num2, handle));
				}
			}
		}
		list.Sort((KeyValuePair<float, int> a, KeyValuePair<float, int> b) => a.Key.CompareTo(b.Key));
		if (list.Count < 3)
		{
			string text = "INFO: need 3 men within 12 m (the row spawns them); found " + list.Count + " - nothing was done.";
			Log.Info("[SPLITCOUNTS-TEST] " + text);
			return text;
		}
		_tbMen = new int[3]
		{
			list[0].Value,
			list[1].Value,
			list[2].Value
		};
		int[] tbMen = _tbMen;
		foreach (int item in tbMen)
		{
			_testMen.Add(item);
		}
		_tbH0 = _tally.Hit;
		_tbHo0 = _tally.Hostage;
		_tbS0 = _tally.Subdued;
		_tbK0 = _tally.Killed;
		_tbC0 = _tally.KilledCrew;
		Log.Info("[SPLITCOUNTS-TEST] start: men " + _tbMen[0] + " (hit x3 + subdued), " + _tbMen[1] + " (hostage x2), " + _tbMen[2] + " (killed); before: " + _tally.Line());
		int ped2 = _tbMen[0];
		int ped3 = _tbMen[1];
		int entity = _tbMen[2];
		for (int j = 0; j < 3; j++)
		{
			CountWoundHit(ped2);
		}
		if (_tally.NoteSubdued(Now, ped2))
		{
			LogCount("SUBDUED", ped2, "(test row)");
		}
		CountHostageEvent("captured", ped3);
		CountHostageEvent("captured", ped3);
		try
		{
			ENTITY.SET_ENTITY_HEALTH(entity, 0, 0);
		}
		catch (Exception ex)
		{
			Log.Error("[SPLITCOUNTS-TEST] kill: " + ex.Message);
		}
		_tbJudgeAt = Now + 5000;
		return "splitcounts test started - result in Honor.log in about 5 s";
	}

	private void TbJudge(int now)
	{
		if (_tbJudgeAt != 0 && now >= _tbJudgeAt)
		{
			_tbJudgeAt = 0;
			int num = _tally.Hit - _tbH0;
			int num2 = _tally.Hostage - _tbHo0;
			int num3 = _tally.Subdued - _tbS0;
			int num4 = _tally.Killed - _tbK0;
			int num5 = _tally.KilledCrew - _tbC0;
			bool flag = num == 1 && num2 == 1 && num3 == 1 && num4 == 1 && num5 == 0;
			Log.Info("[SPLITCOUNTS-TEST] " + (flag ? "PASS" : "FAIL") + ": hit +" + num + " (want 1, three signals deduped), hostage +" + num2 + " (want 1, two events deduped), subdued +" + num3 + " (want 1), killed +" + num4 + " (want 1), crew killed +" + num5 + " (want 0) | now " + _tally.Line());
			_testMen.Clear();
		}
	}

	private string TbWoundFilter()
	{
		int num = N.PlayerPed();
		if (num == 0)
		{
			return "woundfilter: no player ped";
		}
		int num2 = 0;
		float num3 = 99f;
		Vector3 position = Game.Player.Character.Position;
		Ped[] allPeds = World.GetAllPeds();
		foreach (Ped ped in allPeds)
		{
			int handle;
			try
			{
				handle = ped.Handle;
			}
			catch
			{
				continue;
			}
			if (handle != 0 && handle != num && N.Exists(handle) && !IsCrew(handle) && IsHumanPed(handle))
			{
				float num4;
				try
				{
					num4 = position.DistanceTo(ped.Position);
				}
				catch
				{
					continue;
				}
				if (num4 <= 12f && num4 < num3)
				{
					num3 = num4;
					num2 = handle;
				}
			}
		}
		if (num2 == 0)
		{
			Log.Info("[WOUNDFILTER-TEST] INFO: no man within 12 m - nothing done");
			return "INFO: no man within 12 m";
		}
		bool flag = N.YouHurt(num2, num);
		int woundAccepted = _woundAccepted;
		OnWoundEvent("wounded", num2, "");
		OnWoundEvent("died", num2, "gunshot");
		int num5 = _woundAccepted - woundAccepted;
		bool flag2 = !_cfg.WoundEventFix || (flag ? (num5 == 2) : (num5 == 0));
		string text = (flag2 ? "PASS" : "FAIL") + ": man " + num2 + " your damage flag=" + flag + " events accepted " + num5 + "/2 (want " + (flag ? 2 : 0) + ") WoundEventFix=" + _cfg.WoundEventFix;
		Log.Info("[WOUNDFILTER-TEST] " + text);
		return text;
	}
}
