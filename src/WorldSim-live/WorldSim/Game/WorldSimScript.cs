// WorldSimScript - the only game hook. Feeds WorldCore the clock once a second, draws the debug overlay,
// and publishes a small AppDomain bus. It never creates native UI prompts, never calls PromptSetActiveGroup,
// and never writes tasks, anims, flags, health, freeze, or anything else to a ped. Wounds stays the sole
// master of body state; this script only reads whether the Wounds bus exists, for the Mods overlay page.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using WorldSim.Core;
using RDR2;
using RDR2.Native;

namespace WorldSim.Game;

public sealed class WorldSimScript : Script
{
	private const ulong GET_IS_LOADING_SCREEN_ACTIVE = 8202391208449121036UL;

	private WorldSimConfig _cfg;
	private WorldCore _core;
	private ChronicleFile _paper;
	private NemesisSource _nem;
	private KeyCombo _overlayKey, _scrollKey, _forceKey;
	private string _dir, _iniPath;
	private readonly ConcurrentQueue<Action> _io = new ConcurrentQueue<Action>();
	private Thread _ioThread;
	private volatile bool _alive = true;

	private int _page;                 // 0 off, 1 World, 2 Chronicle, 3 Mods & owners
	private int _chronScroll;
	private int _nextSample, _nextOverlayBuild, _nextSave;
	private string[] _overlayLines = Array.Empty<string>();
	private string _notify = "";
	private int _notifyUntil;
	private int _lastChronCount;
	private bool _busUp;

	public WorldSimScript()
	{
		string how;
		_dir = ResolveDir(this, out how);
		Log.FilePath = Path.Combine(_dir, "WorldSim.log");
		Log.Info("---- WorldSim " + WorldState.ModVersion + " session start, log=" + Log.FilePath + " (dir from " + how + ")");
		_iniPath = Path.Combine(_dir, "WorldSim.ini");
		_cfg = WorldSimConfig.Load(_iniPath);
		foreach (var p in _cfg.Problems) Log.Info("INI " + p);

		_paper = new ChronicleFile(Path.Combine(_dir, string.IsNullOrWhiteSpace(_cfg.ChronicleFile) ? "WorldSim.Chronicle.txt" : Path.GetFileName(_cfg.ChronicleFile)), _cfg.ChronicleMaxBytes, background: true);
		_core = new WorldCore(_cfg, new SaveStore(Path.Combine(_dir, "WorldSim.save.json")), new SavePointStore(Path.Combine(_dir, "WorldSim.savepoints")), _paper);
		_core.Log = (lv, m) => Log.Line(lv, m);
		_core.Run = EnqueueIo;
		_core.Publish = OnPublish;
		_nem = new NemesisSource(_cfg.NemesisReadSeconds, UniqueDistricts());
		_core.Nemesis = _nem;
		_core.Load();
		_lastChronCount = _core.S != null ? _core.S.Chronicle.Count : 0;

		_overlayKey = new KeyCombo(_cfg.OverlayKey);
		_scrollKey = new KeyCombo(_cfg.ChronicleScrollKey);
		_forceKey = new KeyCombo(_cfg.TestKeys ? _cfg.ForceTickKey : "None");

		InstallBus();
		StartIoThread();
		Tick += OnTick;
		Aborted += OnAborted;
		Log.Info("WorldSim " + WorldState.ModVersion + " ready. Enabled=" + _cfg.Enabled
			+ " Overlay=" + _overlayKey.Text + " Scroll=" + _scrollKey.Text
			+ (_forceKey.Valid ? " ForceTick=" + _forceKey.Text : "")
			+ " OwnerMode=" + _cfg.Owner + " TickHour=" + _cfg.TickHour.ToString("00") + ":00");
	}

	private IEnumerable<string> UniqueDistricts()
	{
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (var kv in _cfg.TownDistrict)
			if (!string.IsNullOrEmpty(kv.Value) && seen.Add(kv.Value)) yield return kv.Value;
	}

	private void StartIoThread()
	{
		_ioThread = new Thread(IoLoop) { IsBackground = true, Name = "WorldSim-io" };
		_ioThread.Start();
	}

	private void EnqueueIo(Action a)
	{
		if (a != null) _io.Enqueue(a);
	}

	private void IoLoop()
	{
		while (_alive || !_io.IsEmpty)
		{
			if (_io.TryDequeue(out var a))
			{
				try { a(); }
				catch (Exception ex) { Log.Error("IO " + ex.GetType().Name + ": " + ex.Message); }
			}
			else Thread.Sleep(25);
		}
	}

	private void InstallBus()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("WorldSim.v1.Query", (Func<string, string, string>)((what, arg) =>
			{
				try { return _core != null ? _core.Query(what, arg) : null; }
				catch (Exception ex) { Log.Error("bus Query: " + ex.Message); return null; }
			}));
			AppDomain.CurrentDomain.SetData("WorldSim.v1.AddInfluence", (Func<string, string, int, string, string, string>)((town, faction, delta, source, reason) =>
			{
				try
				{
					if (_core == null) return "no core";
					return _core.AddInfluence(town, faction, delta, source ?? "bus", reason ?? "", out string why) ? "ok" : why;
				}
				catch (Exception ex) { Log.Error("bus AddInfluence: " + ex.Message); return ex.Message; }
			}));
			AppDomain.CurrentDomain.SetData("WorldSim.v1.Note", (Action<string, string, string>)((place, cat, text) =>
			{
				try { _core?.AddEntry(place, cat, text, "bus"); }
				catch (Exception ex) { Log.Error("bus Note: " + ex.Message); }
			}));
			_busUp = true;
		}
		catch (Exception ex) { Log.Error("bus install: " + ex.Message); _busUp = false; }
	}

	private void ClearBus()
	{
		try { AppDomain.CurrentDomain.SetData("WorldSim.v1.Query", null); } catch { }
		try { AppDomain.CurrentDomain.SetData("WorldSim.v1.AddInfluence", null); } catch { }
		try { AppDomain.CurrentDomain.SetData("WorldSim.v1.Note", null); } catch { }
		_busUp = false;
	}

	private void OnPublish(string kind, string place, string detail)
	{
		_core.Note((kind ?? "?") + "|" + (place ?? "") + "|" + (detail ?? ""));
		if (!_cfg.Notify) return;
		if (kind == "chronicle" || kind == "control" || kind == "owner")
		{
			string text = detail ?? "";
			if (kind == "chronicle" && _core.S != null && _core.S.Chronicle.Count > 0)
				text = _core.S.Chronicle[_core.S.Chronicle.Count - 1].Line();
			else if (kind == "control") text = "Control: " + (place ?? "town") + " " + text;
			else if (kind == "owner") text = "Influence now comes from " + text;
			_notify = text.Length > 140 ? text.Substring(0, 140) : text;
			_notifyUntil = Environment.TickCount + Math.Max(1, _cfg.NotifySeconds) * 1000;
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		try { OnTickBody(); }
		catch (Exception ex) { Log.Error("tick: " + ex); }
	}

	private void OnTickBody()
	{
		int now = Environment.TickCount;
		if (_overlayKey.Pressed())
		{
			_page = (_page + 1) % 4;
			_nextOverlayBuild = 0;
			if (_page == 0) Log.Info("OVERLAY off");
			else Log.Info("OVERLAY page " + PageName(_page));
		}
		if (_page == 2 && _scrollKey.Pressed())
		{
			_chronScroll++;
			_nextOverlayBuild = 0;
		}
		if (_cfg.Enabled && _cfg.TestKeys && _forceKey.Pressed())
		{
			try { _core.ForceTestTick(); Log.Info("QA ForceTick (world unchanged)"); }
			catch (Exception ex) { Log.Error("ForceTick: " + ex.Message); }
		}

		if (_cfg.Enabled)
		{
			try { _nem.Update(now); } catch (Exception ex) { Log.Error("NemesisSource: " + ex.Message); }
			if (_nextSample == 0 || now - _nextSample >= 0 || now < _nextSample - 60000)
			{
				_nextSample = now + 1000;
				Sample(now);
			}
			if (_core.Dirty && (_nextSave == 0 || now - _nextSave >= 0))
			{
				_nextSave = now + 15000;
				try { _core.SaveNow(false); } catch (Exception ex) { Log.Error("autosave: " + ex.Message); }
			}
		}

		if (!string.IsNullOrEmpty(_notify) && unchecked(now - _notifyUntil) >= 0)
			_notify = "";
		if (_page > 0)
		{
			if (_nextOverlayBuild == 0 || now - _nextOverlayBuild >= 0)
			{
				_nextOverlayBuild = now + Math.Max(100, _cfg.OverlayRefreshMs);
				try { _overlayLines = BuildOverlay(); }
				catch (Exception ex) { _overlayLines = new[] { "WorldSim overlay error: " + ex.Message }; }
			}
			DrawOverlay();
		}
		if (!string.IsNullOrEmpty(_notify))
			DrawNotify();
	}

	private void Sample(int now)
	{
		_core.ResolveOwner(now);
		long? abs = ReadClock();
		bool loading = IsLoading();
		_core.OnSample(now, abs, loading);
		if (!loading) _core.Step(now);
		if (_core.S != null && _core.S.Chronicle.Count != _lastChronCount)
		{
			if (_cfg.Notify && _core.S.Chronicle.Count > _lastChronCount && string.IsNullOrEmpty(_notify))
			{
				_notify = _core.S.Chronicle[_core.S.Chronicle.Count - 1].Line();
				if (_notify.Length > 140) _notify = _notify.Substring(0, 140);
				_notifyUntil = now + Math.Max(1, _cfg.NotifySeconds) * 1000;
			}
			_lastChronCount = _core.S.Chronicle.Count;
			_nextOverlayBuild = 0;
		}
	}

	private static long? ReadClock()
	{
		try
		{
			int y = CLOCK.GET_CLOCK_YEAR();
			int mo = CLOCK.GET_CLOCK_MONTH();          // 0..11
			int d = CLOCK.GET_CLOCK_DAY_OF_MONTH();
			int h = CLOCK.GET_CLOCK_HOURS();
			int mi = CLOCK.GET_CLOCK_MINUTES();
			if (y < 1898) return null;
			return GameClock.Abs(y, mo, d, h, mi);
		}
		catch { return null; }
	}

	private static bool IsLoading()
	{
		try { if (RDR2.Game.IsLoading) return true; } catch { }
		try { if (Function.Call<bool>(GET_IS_LOADING_SCREEN_ACTIVE)) return true; } catch { }
		return false;
	}

	private static string PageName(int p)
	{
		return p == 1 ? "World" : p == 2 ? "Chronicle" : p == 3 ? "Mods & owners" : "off";
	}

	private string[] BuildOverlay()
	{
		if (_page == 1) return BuildWorldPage();
		if (_page == 2) return BuildChroniclePage();
		if (_page == 3) return BuildModsPage();
		return Array.Empty<string>();
	}

	private string[] BuildWorldPage()
	{
		var lines = new List<string>(20);
		string date = _core.S != null && _core.S.Anchored ? GameClock.Stamp(_core.S.LastClockAbs) : "(clock not anchored yet)";
		int day = _core.DayNo;
		lines.Add("WorldSim " + WorldState.ModVersion + "   Day " + (day > 0 ? day.ToString(CultureInfo.InvariantCulture) : "-") + "   " + date);
		lines.Add("Owner: " + (string.IsNullOrEmpty(_core.Owner) ? "deciding" : _core.Owner) + "  -  " + _core.OwnerWhy);
		lines.Add("Daily tick at " + _cfg.TickHour.ToString("00", CultureInfo.InvariantCulture) + ":00   pending dawns " + _core.PendingTicks
			+ "   ticks this session " + _core.TicksThisSession + "   seed " + (_core.S != null ? _core.S.WorldSeed.ToString(CultureInfo.InvariantCulture) : "-"));
		lines.Add("");
		foreach (var town in _cfg.Towns)
		{
			var row = _core.Row(town);
			string human = Influence.Human(row, _cfg.Name, 5);
			string ctl = Influence.ControlOf(row, _cfg.ControlAbove);
			string hold = ctl == null ? "nobody controls it (needs over " + _cfg.ControlAbove + ")" : _cfg.Name(ctl) + " control it";
			string mark = _cfg.WatchTowns.Exists(t => string.Equals(t, town, StringComparison.OrdinalIgnoreCase)) ? " *" : "";
			lines.Add(town + mark + ": " + human + "  -  " + hold);
		}
		lines.Add("");
		string last = "-";
		if (_core.S != null && _core.S.Chronicle.Count > 0) last = _core.S.Chronicle[_core.S.Chronicle.Count - 1].Line();
		lines.Add("Last Chronicle: " + last);
		lock (_core.Recent)
		{
			if (_core.Recent.Count > 0) lines.Add("Recent: " + string.Join("  |  ", _core.Recent));
		}
		lines.Add("Ctrl+F8 cycles World / Chronicle / Mods / off");
		return lines.ToArray();
	}

	private string[] BuildChroniclePage()
	{
		var lines = new List<string>(20);
		int kept = _core.S != null ? _core.S.Chronicle.Count : 0;
		int show = Math.Max(4, Math.Min(20, _cfg.ChronicleLinesOnScreen));
		int maxOff = Math.Max(0, kept - show);
		if (_chronScroll > maxOff) _chronScroll = 0;
		int start = Math.Max(0, kept - show - _chronScroll);
		int end = Math.Min(kept, start + show);
		lines.Add("Chronicle  (" + kept + " in memory, file " + Path.GetFileName(_paper.Path) + ")   scroll " + _chronScroll + "/" + maxOff + "   Ctrl+Shift+F8 older");
		if (kept == 0) lines.Add("(empty - a line is written at each 06:00 tick and on system events)");
		else
		{
			for (int i = start; i < end; i++) lines.Add(_core.S.Chronicle[i].Line());
		}
		return lines.ToArray();
	}

	private string[] BuildModsPage()
	{
		var lines = new List<string>(20);
		lines.Add("WorldSim " + WorldState.ModVersion + "   bus " + (_busUp ? "up" : "down") + "   save " + (_core.Store != null ? Path.GetFileName(_core.Store.Path) : "-")
			+ "   load source " + _core.LoadSource);
		lines.Add("Nemesis: " + (_nem.Found ? "found " + (_nem.Version ?? "") + (_nem.Available ? " (table live)" : " (not readable yet)") : "not found")
			+ "   reads " + _nem.Reads + "  fails " + _nem.Fails + (_nem.LastError != "" ? "  last error: " + _nem.LastError : ""));
		lines.Add("Wounds body-state bus: " + WoundsBusStatus() + "   (WorldSim never writes bodies; Wounds is the only master)");
		lines.Add("Owners (first claim wins):");
		foreach (var kv in _core.Owners.All())
			lines.Add("  " + kv.Key + " = " + kv.Value);
		if (_core.Owners.Conflicts.Count > 0)
		{
			lines.Add("Conflicts:");
			foreach (var c in _core.Owners.Conflicts) lines.Add("  " + c);
		}
		if (_core.LoadProblems.Count > 0)
		{
			lines.Add("Load notes:");
			foreach (var p in _core.LoadProblems) lines.Add("  " + p);
		}
		lines.Add("This mod has zero native prompts and never calls set-active-prompt-group.");
		return lines.ToArray();
	}

	private static string WoundsBusStatus()
	{
		try
		{
			bool body = AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") != null;
			bool hands = AppDomain.CurrentDomain.GetData("WoundsMod.v1.HandsOff") != null;
			if (body && hands) return "present (BodyState + HandsOff)";
			if (body) return "present (BodyState only)";
			if (hands) return "present (HandsOff only)";
			return "not seen this session";
		}
		catch { return "lookup failed"; }
	}

	private void DrawOverlay()
	{
		var lines = _overlayLines;
		if (lines == null || lines.Length == 0) return;
		float x = 0.012f, y = 0.08f, lh = 0.022f, w = 0.76f;
		float hgt = lines.Length * lh + 0.024f;
		try
		{
			Gfx.Rect(x, y, w, hgt, 10, 8, 6, 185, false);
			for (int i = 0; i < lines.Length; i++)
			{
				bool head = i == 0;
				Gfx.Text(lines[i], x + 0.006f, y + 0.008f + i * lh, head ? 0.34f : 0.25f,
					head ? 235 : 215, head ? 220 : 210, head ? 190 : 200, 255);
			}
		}
		catch { }
	}

	private void DrawNotify()
	{
		try
		{
			Gfx.Rect(0.18f, 0.02f, 0.64f, 0.045f, 10, 8, 6, 180, false);
			Gfx.Text(_notify, 0.19f, 0.028f, 0.28f, 235, 220, 190, 255);
		}
		catch { }
	}

	private void OnAborted(object sender, EventArgs e)
	{
		_alive = false;
		try { if (_core != null && _core.S != null) _core.SaveNow(true); } catch (Exception ex) { Log.Error("abort save: " + ex.Message); }
		try { _paper?.Dispose(); } catch { }
		ClearBus();
		try { if (_ioThread != null && _ioThread.IsAlive) _ioThread.Join(1500); } catch { }
		Log.Info("WorldSim aborted, saved and bus cleared");
		Log.Flush();
	}

	private static string ResolveDir(Script script, out string how)
	{
		try
		{
			string b = script.BaseDirectory;
			if (!string.IsNullOrEmpty(b) && Directory.Exists(b)) { how = "Script.BaseDirectory"; return b; }
		}
		catch { }
		try
		{
			string d = Path.Combine(Directory.GetCurrentDirectory(), "scripts");
			if (Directory.Exists(d)) { how = "cwd\\scripts"; return d; }
		}
		catch { }
		try
		{
			string d = Log.GameDir();
			string scripts = Path.Combine(d, "scripts");
			if (Directory.Exists(scripts)) { how = "game\\scripts"; return scripts; }
		}
		catch { }
		how = "cwd";
		return Directory.GetCurrentDirectory();
	}
}
