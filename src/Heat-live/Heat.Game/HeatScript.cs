using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Heat.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace Heat.Game;

public sealed class HeatScript : Script
{
	private readonly object _sync = new object();

	private HeatConfig _cfg;

	private HeatEngine _eng;

	private WorldSimBus _world;

	private IntelBus _intel;

	private KeyCombo _overlayKey;

	private KeyCombo _turnKey;

	private KeyCombo _sleeperKey;

	private KeyCombo _captureKey;

	private KeyCombo _nextDayKey;

	private KeyCombo _squadKey;

	private KeyCombo _lookoutKey;

	private KeyCombo _sleepKey;

	private string _dir;

	private int _page;

	private int _nextThink;

	private int _nextOverlayBuild;

	private int _nextSave;

	private int _qaTurn;

	private int _qaExtraDays;

	private int _lastNewsCount;

	private bool _qaAsleep;

	private int _lastRawGameMin = int.MinValue;

	private bool _hadPlayer;

	private bool _sawPlayerDead;

	private string[] _lines = Array.Empty<string>();

	private string _notify = "";

	private int _notifyUntil;

	private static readonly string[] QaKinds = new string[4] { "take_town", "kill_lieutenant", "burn_shop", "kill_boss" };

	private static readonly string[] BusKeys = new string[10] { "Heat.v1.Query", "Heat.v1.AddGrudge", "Heat.v1.TriggerTurningPoint", "Heat.v1.CheckSleeper", "Heat.v1.CaptureSleeper", "Heat.v1.SetSquadSize", "Heat.v1.SetLookouts", "Heat.v1.RecordKill", "Heat.v1.Resolve", "Heat.v1.SetAsleep" };

	public HeatScript()
	{
		_dir = ResolveDir((Script)(object)this, out var how);
		Log.FilePath = Path.Combine(_dir, "Heat.log");
		Log.Reset();
		Log.Info("---- Heat 0.1.3 session start, log=" + Log.FilePath + " (dir from " + how + ")");
		_cfg = HeatConfig.Load(Path.Combine(_dir, "Heat.ini"));
		foreach (string problem in _cfg.Problems)
		{
			Log.Info("INI " + problem);
		}
		_world = new WorldSimBus();
		_intel = new IntelBus();
		_eng = new HeatEngine(_cfg, new HeatSaveStore(Path.Combine(_dir, "Heat.save.json")));
		_eng.World = _world;
		_eng.Intel = _intel;
		_eng.Log = delegate(string lv, string m)
		{
			Log.Line(lv, m);
		};
		_eng.Load();
		_lastNewsCount = _eng.News.Count;
		Log.Info("LOAD " + _eng.LoadSource + ((_eng.LoadProblems.Count > 0) ? (" problems: " + string.Join("; ", _eng.LoadProblems)) : "") + ((_eng.CorruptCopy != null) ? (" corrupt copy kept: " + _eng.CorruptCopy) : ""));
		_overlayKey = new KeyCombo(_cfg.OverlayKey);
		Func<string, KeyCombo> func = (string k) => new KeyCombo(_cfg.TestKeys ? k : "None");
		_turnKey = func(_cfg.TurningPointKey);
		_sleeperKey = func(_cfg.SleeperKey);
		_captureKey = func(_cfg.CaptureKey);
		_nextDayKey = func(_cfg.NextDayKey);
		_squadKey = func(_cfg.SquadKey);
		_lookoutKey = func(_cfg.LookoutKey);
		_sleepKey = func(_cfg.SleepKey);
		InstallBus();
		((Script)this).Tick += OnTick;
		((Script)this).Aborted += OnAborted;
		Log.Info("Heat 0.1.3 ready. Enabled=" + _cfg.Enabled + " Overlay=" + _overlayKey.Text + " TestKeys=" + _cfg.TestKeys + " Town=" + _cfg.Town + " WorldSim " + (_world.Available ? "up" : "not present (standalone day)") + " Intel " + (_intel.Available ? "up" : "not present") + " Wounds " + WoundsGuard.Status());
	}

	private void InstallBus()
	{
		try
		{
			Set("Heat.v1.Query", (Func<string, string, string>)((string w, string a) => Guard(() => _eng.Query(w, a), null)));
			Set("Heat.v1.AddGrudge", (Func<string, int, string, string>)((string g, int d, string r) => Guard(() => _eng.AddGrudge(g, d, r))));
			Set("Heat.v1.TriggerTurningPoint", (Func<string, string, string, string>)((string g, string k, string d) => Guard(delegate
			{
				string text2 = _eng.TriggerTurningPoint(g, k, d);
				if (text2.StartsWith("ok"))
				{
					_eng.Save(rotate: true);
				}
				return text2;
			})));
			Set("Heat.v1.CheckSleeper", (Func<string, int, string>)((string t, int s) => Guard(() => _eng.CheckSleeper(t, s).Summary())));
			Set("Heat.v1.CaptureSleeper", (Func<string, string>)((string id) => Guard(delegate
			{
				string text = _eng.CaptureSleeper(id);
				if (text.StartsWith("ok"))
				{
					_eng.Save(rotate: true);
				}
				return text;
			})));
			Set("Heat.v1.SetSquadSize", (Func<int, string>)((int n) => Guard(() => _eng.SetSquadSize(n))));
			Set("Heat.v1.SetLookouts", (Func<bool, string>)((bool on) => Guard(() => _eng.SetLookouts(on))));
			Set("Heat.v1.RecordKill", (Func<string, string, string, string>)((string g, string v, string role) => Guard(() => _eng.RecordKill(g, v, role))));
			Set("Heat.v1.Resolve", (Func<string, string, string>)((string id, string o) => Guard(() => _eng.Resolve(id, o))));
			Set("Heat.v1.SetAsleep", (Func<bool, string>)((bool a) => Guard(delegate
			{
				if (_eng.Asleep && !a)
				{
					_eng.MarkWake(_eng.Day, _eng.Hour, _eng.Minute, Environment.TickCount, "woke");
				}
				_eng.Tick(a);
				return "ok: asleep=" + (a ? "yes" : "no");
			})));
		}
		catch (Exception ex)
		{
			Log.Error("bus install: " + ex.Message);
		}
	}

	private static void Set(string k, object v)
	{
		AppDomain.CurrentDomain.SetData(k, v);
	}

	private string Guard(Func<string> f, string onError = "error")
	{
		try
		{
			lock (_sync)
			{
				string result = f();
				_nextOverlayBuild = 0;
				return result;
			}
		}
		catch (Exception ex)
		{
			Log.Error("bus: " + ex.Message);
			return (onError == null) ? null : (onError + ": " + ex.Message);
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		try
		{
			OnTickBody();
		}
		catch (Exception ex)
		{
			Log.Error("tick: " + ex);
		}
	}

	private void OnTickBody()
	{
		int tickCount = Environment.TickCount;
		if (_overlayKey.Pressed())
		{
			_page = (_page + 1) % 5;
			_nextOverlayBuild = 0;
			Log.Info("OVERLAY " + PageName(_page));
		}
		if (_cfg.Enabled && _cfg.TestKeys)
		{
			QaKeys();
		}
		if (_cfg.Enabled && (_nextThink == 0 || tickCount - _nextThink >= 0))
		{
			_nextThink = tickCount + 1000;
			Think();
		}
		if (_cfg.Enabled && _eng.Dirty && (_nextSave == 0 || tickCount - _nextSave >= 0))
		{
			_nextSave = tickCount + 15000;
			try
			{
				lock (_sync)
				{
					_eng.Save(rotate: false);
				}
			}
			catch (Exception ex)
			{
				Log.Error("autosave: " + ex.Message);
			}
		}
		if (!string.IsNullOrEmpty(_notify) && tickCount - _notifyUntil >= 0)
		{
			_notify = "";
		}
		if (_page > 0)
		{
			if (_nextOverlayBuild == 0 || tickCount - _nextOverlayBuild >= 0)
			{
				_nextOverlayBuild = tickCount + Math.Max(100, _cfg.OverlayRefreshMs);
				try
				{
					lock (_sync)
					{
						_lines = BuildOverlay();
					}
				}
				catch (Exception ex2)
				{
					_lines = new string[1] { "Heat overlay error: " + ex2.Message };
				}
			}
			DrawOverlay();
		}
		if (!string.IsNullOrEmpty(_notify))
		{
			DrawNotify();
		}
	}

	private void QaKeys()
	{
		string text = null;
		lock (_sync)
		{
			if (_turnKey.Pressed())
			{
				string text2 = _cfg.Gangs[_qaTurn % _cfg.Gangs.Count];
				string text3 = QaKinds[_qaTurn / Math.Max(1, _cfg.Gangs.Count) % QaKinds.Length];
				_qaTurn++;
				text = "Turning point " + Pools.GangName(text2) + " " + text3 + ": " + _eng.TriggerTurningPoint(text2, text3, (text3 == "kill_boss") ? (text2 + ".boss") : ((text3 == "kill_lieutenant") ? (text2 + ".lt1") : ""));
			}
			else if (_sleeperKey.Pressed())
			{
				SleeperCheck sleeperCheck = _eng.CheckSleeper(_cfg.Town, -1);
				text = ((sleeperCheck.Outcome == "none") ? sleeperCheck.Text : (sleeperCheck.Outcome + ": " + sleeperCheck.Text));
			}
			else if (_captureKey.Pressed())
			{
				Sleeper sleeper = _eng.Sleepers.LastOrDefault((Sleeper x) => x.State == "struck" || x.State == "exposed");
				text = ((sleeper == null) ? "No revealed sleeper to take alive." : _eng.CaptureSleeper(sleeper.Id));
			}
			else if (_nextDayKey.Pressed())
			{
				_qaExtraDays++;
				if (_eng.LocalAnchorTickDay >= 0 && !_world.Available)
				{
					_eng.LocalAnchorTickDay--;
				}
				_eng.SetDay(_eng.Day + 1, _eng.Hour);
				text = "Heat day " + _eng.Day + " (QA jump, game clock unchanged)";
			}
			else if (_squadKey.Pressed())
			{
				text = "Riding with " + _eng.SetSquadSize((_eng.SquadSize + 1) % 4).Substring(10) + " men";
			}
			else if (_lookoutKey.Pressed())
			{
				text = _eng.SetLookouts(!_eng.Lookouts);
			}
			else if (_sleepKey.Pressed())
			{
				_qaAsleep = !_qaAsleep;
				if (!_qaAsleep)
				{
					_eng.MarkWake(_eng.Day, _eng.Hour, _eng.Minute, Environment.TickCount, "woke (QA sleep key)");
				}
				_eng.Tick(_qaAsleep);
				text = (_qaAsleep ? "Simulated: asleep" : "Simulated: awake (wake grace)");
			}
			if (text != null)
			{
				_eng.Save(rotate: true);
				Log.Info("QA " + text);
			}
		}
		if (text != null)
		{
			Toast(text);
			if (_page == 0)
			{
				_page = 1;
			}
			_nextOverlayBuild = 0;
		}
	}

	private void Think()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		int num2 = 0;
		int num3 = int.MinValue;
		int num4 = int.MinValue;
		try
		{
			int cLOCK_YEAR = CLOCK.GET_CLOCK_YEAR();
			int cLOCK_MONTH = CLOCK.GET_CLOCK_MONTH();
			int cLOCK_DAY_OF_MONTH = CLOCK.GET_CLOCK_DAY_OF_MONTH();
			num = CLOCK.GET_CLOCK_HOURS();
			num2 = CLOCK.GET_CLOCK_MINUTES();
			if (cLOCK_YEAR >= 1898 && cLOCK_MONTH >= 0 && cLOCK_MONTH <= 11 && cLOCK_DAY_OF_MONTH >= 1)
			{
				int num5 = (int)(new DateTime(cLOCK_YEAR, cLOCK_MONTH + 1, Math.Min(cLOCK_DAY_OF_MONTH, DateTime.DaysInMonth(cLOCK_YEAR, cLOCK_MONTH + 1))) - new DateTime(1898, 1, 1)).TotalDays;
				num3 = ((num < 6) ? (num5 - 1) : num5);
				num4 = num5 * 24 * 60 + Math.Max(0, num) * 60 + Math.Max(0, num2);
			}
		}
		catch
		{
		}
		bool flag = false;
		bool flag2 = false;
		float x = 0f;
		float y = 0f;
		try
		{
			Ped character = Game.Player.Character;
			if ((Entity)(object)character != (Entity)null && ((PoolObject)character).Exists())
			{
				flag = true;
				flag2 = ((Entity)character).IsDead;
				Vector3 position = ((Entity)character).Position;
				x = position.X;
				y = position.Y;
			}
		}
		catch
		{
		}
		string text = null;
		lock (_sync)
		{
			int num6 = 0;
			try
			{
				num6 = _world.Day();
			}
			catch
			{
			}
			if (num6 <= 0 && num3 != int.MinValue)
			{
				if (_eng.LocalAnchorTickDay < 0 || num3 - _eng.LocalAnchorTickDay + 1 < _eng.Day)
				{
					_eng.LocalAnchorTickDay = num3 - (_eng.Day - 1);
					_eng.Dirty = true;
				}
				num6 = Math.Max(1, num3 - _eng.LocalAnchorTickDay + 1);
			}
			else if (num6 > 0)
			{
				num6 += _qaExtraDays;
			}
			int tickCount = Environment.TickCount;
			_eng.RealMs = tickCount;
			if (flag)
			{
				_eng.SetPlayer(x, y);
			}
			if (num2 >= 0)
			{
				_eng.Minute = num2;
			}
			if (num4 != int.MinValue)
			{
				if (_lastRawGameMin != int.MinValue)
				{
					int num7 = num4 - _lastRawGameMin;
					if (num7 >= _cfg.SquadGraceSkipMin)
					{
						_eng.MarkWake((num6 > 0) ? num6 : _eng.Day, (num >= 0) ? num : _eng.Hour, num2, tickCount, "time skip +" + num7 + " game min");
					}
				}
				_lastRawGameMin = num4;
			}
			if (_hadPlayer && _sawPlayerDead && flag && !flag2)
			{
				_eng.MarkWake((num6 > 0) ? num6 : _eng.Day, (num >= 0) ? num : _eng.Hour, num2, tickCount, "respawn");
			}
			if (flag)
			{
				_hadPlayer = true;
				_sawPlayerDead = flag2;
			}
			int day = _eng.Day;
			_eng.SetDay(num6, num);
			_eng.Tick(_qaAsleep);
			if (_eng.Day != day)
			{
				_eng.Save(rotate: true);
				_nextOverlayBuild = 0;
			}
			if (_eng.News.Count != _lastNewsCount)
			{
				NewsItem newsItem = _eng.News.LastOrDefault();
				if (newsItem != null && _eng.News.Count > _lastNewsCount)
				{
					text = newsItem.Text;
				}
				_lastNewsCount = _eng.News.Count;
			}
		}
		if (text != null)
		{
			Toast(text);
		}
	}

	private static string PageName(int p)
	{
		return p switch
		{
			4 => "Debug", 
			3 => "News & revenge", 
			2 => "Threats", 
			1 => "Heat", 
			_ => "off", 
		};
	}

	private string[] BuildOverlay()
	{
		return _page switch
		{
			1 => BuildHeat(), 
			2 => BuildThreats(), 
			3 => BuildNews(), 
			4 => BuildDebug(), 
			_ => Array.Empty<string>(), 
		};
	}

	private string[] BuildHeat()
	{
		List<string> list = new List<string>();
		list.Add("Heat 0.1.3   Day " + _eng.Day + " " + _eng.Hour.ToString("00") + ":00   WorldSim " + (_world.Available ? "up" : "standalone") + "   Intel " + (_intel.Available ? "up" : "off"));
		foreach (GangHeat gang in _eng.Gangs)
		{
			list.Add(Pools.GangName(gang.Gang) + "   grudge " + gang.Grudge + "/100   tension " + gang.Tension + "/100   " + (gang.HighAlert ? ("HIGH ALERT 24/7 until day " + gang.AlertUntilDay + " (" + gang.LastTurningPoint.Replace('_', ' ') + ")") : "calm"));
		}
		_eng.Sleepers.Count((Sleeper s) => s.Hidden && s.Town == _cfg.Town);
		list.Add(_eng.Gangs.Any((GangHeat g) => g.HighAlert) ? ("Any face in " + _cfg.Town + " could be one of theirs. Roll with your squad.") : "No gang is hunting you right now.");
		list.Add("Riding with " + _eng.SquadSize + " men   (solo strike chance " + StrikeText(0) + ", with 3 men " + StrikeText(3) + ")   Lookouts " + (_eng.Lookouts ? "posted" : "none") + (_qaAsleep ? "   [asleep]" : ""));
		list.Add("Shift+F9: Heat / Threats / News & revenge / Debug / off" + (_cfg.TestKeys ? ("   QA: " + _turnKey.Text + " turning pt, " + _sleeperKey.Text + " sleeper dice, " + _captureKey.Text + " capture, " + _nextDayKey.Text + " +1 day, " + _squadKey.Text + " squad, " + _lookoutKey.Text + " lookouts, " + _sleepKey.Text + " sleep") : ""));
		return list.ToArray();
	}

	private string StrikeText(int squad)
	{
		GangHeat gangHeat = _eng.Gangs.OrderByDescending((GangHeat x) => x.Grudge).FirstOrDefault();
		if (gangHeat != null && _eng.Sleepers.Any((Sleeper s) => s.Hidden))
		{
			return _eng.StrikeChance(gangHeat, squad) + "%";
		}
		return "-";
	}

	private string[] BuildThreats()
	{
		List<string> list = new List<string> { "Heat  -  threats" };
		List<HitSquad> list2 = _eng.Squads.Where((HitSquad s) => s.Open || s.State == "arrived").ToList();
		if (list2.Count == 0)
		{
			list.Add("No hit squad on its way.");
		}
		foreach (HitSquad item in list2)
		{
			string text = ((item.State == "warned") ? (" (earliest day " + item.StrikeDay + ")") : ((item.State == "held") ? " (waiting for you to wake up)" : ""));
			if ((item.State == "warned" || item.State == "held") && _eng.InWakeGrace())
			{
				text += " (delayed: wake grace)";
			}
			list.Add(Pools.GangName(item.Gang) + " hit squad, " + item.Size + " men -> " + ((item.Target == "you") ? "you" : "hideout") + "   " + item.State + text + "   " + item.WarningText);
		}
		int num = _eng.Sleepers.Count((Sleeper s) => s.Hidden);
		list.Add("Sleepers: " + ((num > 0) ? (num + " unknown face(s) in " + _cfg.Town + " - no markers") : "none known to be around"));
		foreach (Sleeper item2 in _eng.Sleepers.Where((Sleeper x) => x.State == "struck" || x.State == "exposed" || x.State == "captured").Reverse().Take(4))
		{
			list.Add("  " + Pools.GangName(item2.Gang) + " sleeper (" + item2.Cover + "): " + item2.State);
		}
		return list.ToArray();
	}

	private string[] BuildNews()
	{
		List<string> list = new List<string> { "Heat  -  messengers, news and vendettas" };
		List<NewsItem> list2 = _eng.News.Where((NewsItem n) => n.State == "open").Reverse().Take(8)
			.ToList();
		if (list2.Count == 0)
		{
			list.Add("(no open news)");
		}
		foreach (NewsItem item in list2)
		{
			list.Add("  d" + item.Day + " " + item.Kind + ((item.Deadline >= 0) ? (" - until day " + item.Deadline) : "") + ": " + item.Text);
		}
		foreach (Vendetta item2 in _eng.Vendettas.Where((Vendetta v) => v.State == "arrived").ToList())
		{
			list.Add("Vendetta: " + item2.Avenger + " (" + item2.VictimName + "'s " + item2.Relation + ") is in " + _cfg.Town);
		}
		int num = _eng.Vendettas.Count((Vendetta v) => v.State == "pending");
		if (num > 0)
		{
			list.Add(num + " killing(s) somebody has not forgiven yet.");
		}
		return list.ToArray();
	}

	private string[] BuildDebug()
	{
		List<string> list = new List<string> { "Heat DEBUG (truth)   " + _eng.Query("status", null) };
		foreach (Sleeper item in _eng.Sleepers.Where((Sleeper x) => x.Hidden).Take(5))
		{
			list.Add("  sleeper " + item.Id + " '" + item.Cover + "' in " + item.Town + " attempts=" + item.Attempts);
		}
		foreach (Vendetta item2 in _eng.Vendettas.Where((Vendetta x) => x.State == "pending").Take(3))
		{
			list.Add("  vendetta " + item2.Id + " " + item2.Avenger + " (" + item2.Relation + " of " + item2.VictimName + ") due d" + item2.DueDay);
		}
		list.Add("Last dice:");
		foreach (DiceRoll item3 in _eng.Rolls.Skip(Math.Max(0, _eng.Rolls.Count - 4)))
		{
			list.Add("  " + item3.Line());
		}
		if (_eng.Rolls.Count == 0)
		{
			list.Add("  (no rolls yet)");
		}
		foreach (TraceEntry item4 in _eng.Trace.Skip(Math.Max(0, _eng.Trace.Count - 3)))
		{
			list.Add("  " + item4.Line());
		}
		list.Add("Save: " + _eng.LoadSource + " writes=" + _eng.Store.Writes + " fails=" + _eng.Store.Failures + (string.IsNullOrEmpty(_eng.Store.LastError) ? "" : (" err=" + _eng.Store.LastError)) + "   WorldSim hits=" + _world.Hits + " fails=" + _world.Fails + "   Intel hits=" + _intel.Hits + " fails=" + _intel.Fails + "   Wounds " + WoundsGuard.Status() + "   pins=" + Gfx.PinnedCount);
		return list.ToArray();
	}

	private void DrawOverlay()
	{
		string[] lines = _lines;
		if (lines == null || lines.Length == 0)
		{
			return;
		}
		float num = 0.012f;
		float num2 = 0.1f;
		float num3 = 0.022f;
		float w = 0.82f;
		try
		{
			Gfx.Rect(num, num2, w, (float)lines.Length * num3 + 0.024f, 10, 8, 6, 185);
			for (int i = 0; i < lines.Length; i++)
			{
				Gfx.Text(lines[i], num + 0.006f, num2 + 0.008f + (float)i * num3, (i == 0) ? 0.32f : 0.24f, (i == 0) ? 235 : 215, (i == 0) ? 220 : 210, (i == 0) ? 190 : 200, 255);
			}
		}
		catch
		{
		}
	}

	private void Toast(string text)
	{
		if (_cfg.Notify && !string.IsNullOrEmpty(text))
		{
			_notify = ((text.Length > 140) ? text.Substring(0, 140) : text);
			_notifyUntil = Environment.TickCount + Math.Max(1, _cfg.NotifySeconds) * 1000;
		}
	}

	private void DrawNotify()
	{
		try
		{
			Gfx.Rect(0.18f, 0.02f, 0.64f, 0.045f, 10, 8, 6, 180);
			Gfx.Text(_notify, 0.19f, 0.028f, 0.28f, 235, 220, 190, 255);
		}
		catch
		{
		}
	}

	private void OnAborted(object sender, EventArgs e)
	{
		try
		{
			lock (_sync)
			{
				if (_eng != null)
				{
					_eng.Save(rotate: true);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("abort save: " + ex.Message);
		}
		string[] busKeys = BusKeys;
		foreach (string name in busKeys)
		{
			try
			{
				AppDomain.CurrentDomain.SetData(name, null);
			}
			catch
			{
			}
		}
		Log.Info("Heat aborted, bus cleared, saved (no prompts to delete: Heat creates none)");
		Log.Flush();
	}

	private static string ResolveDir(Script script, out string how)
	{
		try
		{
			string baseDirectory = script.BaseDirectory;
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
			string text2 = Path.Combine(Log.GameDir(), "scripts");
			if (Directory.Exists(text2))
			{
				how = "game\\scripts";
				return text2;
			}
		}
		catch
		{
		}
		how = "cwd";
		return Directory.GetCurrentDirectory();
	}
}
