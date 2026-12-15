using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RDR2;
using RDR2.Native;
using StrictLaw.Core;

namespace StrictLaw.Game;

public sealed class LawScript : Script
{
	private readonly object _sync = new object();

	private LawConfig _cfg;

	private LawEngine _eng;

	private WorldSimBus _world;

	private KeyCombo _overlayKey;

	private KeyCombo _crimeKey;

	private KeyCombo _bribeKey;

	private KeyCombo _lawmenKey;

	private KeyCombo _captureKey;

	private KeyCombo _deathKey;

	private KeyCombo _nextDayKey;

	private KeyCombo _squadKey;

	private KeyCombo _successionKey;

	private string _dir;

	private int _page;

	private int _nextThink;

	private int _nextOverlayBuild;

	private int _nextSave;

	private int _qaCrime;

	private int _qaSucc;

	private int _qaExtraDays;

	private string[] _lines = Array.Empty<string>();

	private string _notify = "";

	private int _notifyUntil;

	private static readonly string[] BusKeys = new string[9] { "StrictLaw.v1.Query", "StrictLaw.v1.RecordCrime", "StrictLaw.v1.Bribe", "StrictLaw.v1.CheckLawmenResponse", "StrictLaw.v1.RecordCapture", "StrictLaw.v1.RecordDeath", "StrictLaw.v1.ChooseSuccession", "StrictLaw.v1.SetSquadSize", "StrictLaw.v1.WeakCrewRoll" };

	public LawScript()
	{
		_dir = ResolveDir(this, out var how);
		Log.FilePath = Path.Combine(_dir, "StrictLaw.log");
		Log.Reset();
		Log.Info("---- StrictLaw 0.1.0 session start, log=" + Log.FilePath + " (dir from " + how + ")");
		_cfg = LawConfig.Load(Path.Combine(_dir, "StrictLaw.ini"));
		foreach (string problem in _cfg.Problems)
		{
			Log.Info("INI " + problem);
		}
		_world = new WorldSimBus();
		_eng = new LawEngine(_cfg, new LawSaveStore(Path.Combine(_dir, "StrictLaw.save.json")));
		_eng.World = _world;
		_eng.Log = delegate(string lv, string m)
		{
			Log.Line(lv, m);
		};
		_eng.Load();
		Log.Info("LOAD " + _eng.LoadSource + ((_eng.LoadProblems.Count > 0) ? (" problems: " + string.Join("; ", _eng.LoadProblems)) : "") + ((_eng.CorruptCopy != null) ? (" corrupt copy kept: " + _eng.CorruptCopy) : ""));
		_overlayKey = new KeyCombo(_cfg.OverlayKey);
		Func<string, KeyCombo> func = (string k) => new KeyCombo(_cfg.TestKeys ? k : "None");
		_crimeKey = func(_cfg.CrimeKey);
		_bribeKey = func(_cfg.BribeKey);
		_lawmenKey = func(_cfg.LawmenKey);
		_captureKey = func(_cfg.CaptureKey);
		_deathKey = func(_cfg.DeathKey);
		_nextDayKey = func(_cfg.NextDayKey);
		_squadKey = func(_cfg.SquadKey);
		_successionKey = func(_cfg.SuccessionKey);
		InstallBus();
		base.Tick += OnTick;
		base.Aborted += OnAborted;
		Log.Info("StrictLaw 0.1.0 ready. Enabled=" + _cfg.Enabled + " Overlay=" + _overlayKey.Text + " TestKeys=" + _cfg.TestKeys + " Town=" + _cfg.Town + " Permadeath=" + _cfg.PermadeathMode + " LoseGunsOnDeath=" + _cfg.LoseGunsOnDeath + " (recorded only, no inventory writes) WorldSim " + (_world.Available ? "up" : "not present (standalone day)") + " Wounds " + WoundsGuard.Status());
	}

	private void InstallBus()
	{
		try
		{
			Set("StrictLaw.v1.Query", (Func<string, string, string>)((string w, string a) => Guard(() => _eng.Query(w, a), null)));
			Set("StrictLaw.v1.RecordCrime", (Func<string, string, bool, string, string>)((string t, string k, bool wit, string d) => Guard(() => Saved(_eng.RecordCrime(t, k, wit, d)))));
			Set("StrictLaw.v1.Bribe", (Func<string, int, int, string>)((string t, int amt, int days) => Guard(() => Saved(_eng.Bribe(t, amt, days)))));
			Set("StrictLaw.v1.CheckLawmenResponse", (Func<string, int, int, string>)((string t, int sq, int b) => Guard(() => _eng.CheckLawmenResponse(t, sq, b).Summary())));
			Set("StrictLaw.v1.RecordCapture", (Func<string, string>)((string t) => Guard(() => Saved(_eng.RecordCapture(t)))));
			Set("StrictLaw.v1.RecordDeath", (Func<string, string, int, string>)((string t, string g, int cash) => Guard(() => Saved(_eng.RecordDeath(t, g, cash)))));
			Set("StrictLaw.v1.ChooseSuccession", (Func<string, string, string>)((string m, string n) => Guard(() => Saved(_eng.ChooseSuccession(m, n)))));
			Set("StrictLaw.v1.SetSquadSize", (Func<int, string>)((int n) => Guard(() => _eng.SetSquadSize(n))));
			Set("StrictLaw.v1.WeakCrewRoll", (Func<string, int, string>)((string m, int loy) => Guard(() => _eng.WeakCrewRoll(m, loy))));
		}
		catch (Exception ex)
		{
			Log.Error("bus install: " + ex.Message);
		}
	}

	private string Saved(string r)
	{
		if (r != null && !r.StartsWith("refused") && !r.StartsWith("unknown") && !r.StartsWith("town required"))
		{
			_eng.Save(rotate: true);
		}
		return r;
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
			_page = (_page + 1) % 4;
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
					_lines = new string[1] { "StrictLaw overlay error: " + ex2.Message };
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
			string town = _cfg.Town;
			if (_crimeKey.Pressed())
			{
				string text2 = LawEngine.CrimeKinds[_qaCrime % LawEngine.CrimeKinds.Length];
				_qaCrime++;
				text = "Crime " + text2 + ": " + _eng.RecordCrime(town, text2, witnessed: true, "QA key");
			}
			else if (_bribeKey.Pressed())
			{
				TownLaw t = _eng.TownOrNew(town);
				text = _eng.Bribe(town, _eng.BribeMinimum(t, _cfg.BribeDefaultDays), _cfg.BribeDefaultDays);
			}
			else if (_lawmenKey.Pressed())
			{
				LawResponse lawResponse = _eng.CheckLawmenResponse(town, -1, -1);
				text = lawResponse.Outcome + ": " + lawResponse.Text;
			}
			else if (_captureKey.Pressed())
			{
				text = _eng.RecordCapture(town);
			}
			else if (_deathKey.Pressed())
			{
				text = _eng.RecordDeath(town, "odriscoll", 120);
			}
			else if (_nextDayKey.Pressed())
			{
				_qaExtraDays++;
				if (_eng.LocalAnchorTickDay >= 0 && !_world.Available)
				{
					_eng.LocalAnchorTickDay--;
				}
				_eng.SetDay(_eng.Day + 1, _eng.Hour);
				text = "Law day " + _eng.Day + " (QA jump, game clock unchanged)";
			}
			else if (_squadKey.Pressed())
			{
				text = "Riding with " + _eng.SetSquadSize((_eng.SquadSize + 1) % 4).Substring(10) + " men";
			}
			else if (_successionKey.Pressed())
			{
				text = _eng.ChooseSuccession((_qaSucc % 2 == 0) ? "underboss" : "fresh", "");
				if (text.StartsWith("ok"))
				{
					_qaSucc++;
				}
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
		int num = -1;
		int num2 = int.MinValue;
		try
		{
			int cLOCK_YEAR = CLOCK.GET_CLOCK_YEAR();
			int cLOCK_MONTH = CLOCK.GET_CLOCK_MONTH();
			int cLOCK_DAY_OF_MONTH = CLOCK.GET_CLOCK_DAY_OF_MONTH();
			num = CLOCK.GET_CLOCK_HOURS();
			if (cLOCK_YEAR >= 1898 && cLOCK_MONTH >= 0 && cLOCK_MONTH <= 11 && cLOCK_DAY_OF_MONTH >= 1)
			{
				int num3 = (int)(new DateTime(cLOCK_YEAR, cLOCK_MONTH + 1, Math.Min(cLOCK_DAY_OF_MONTH, DateTime.DaysInMonth(cLOCK_YEAR, cLOCK_MONTH + 1))) - new DateTime(1898, 1, 1)).TotalDays;
				num2 = ((num < 6) ? (num3 - 1) : num3);
			}
		}
		catch
		{
		}
		lock (_sync)
		{
			int num4 = 0;
			try
			{
				num4 = _world.Day();
			}
			catch
			{
			}
			if (num4 <= 0 && num2 != int.MinValue)
			{
				if (_eng.LocalAnchorTickDay < 0 || num2 - _eng.LocalAnchorTickDay + 1 < _eng.Day)
				{
					_eng.LocalAnchorTickDay = num2 - (_eng.Day - 1);
					_eng.Dirty = true;
				}
				num4 = Math.Max(1, num2 - _eng.LocalAnchorTickDay + 1);
			}
			else if (num4 > 0)
			{
				num4 += _qaExtraDays;
			}
			int day = _eng.Day;
			_eng.SetDay(num4, num);
			if (_eng.Day != day)
			{
				_eng.Save(rotate: true);
				_nextOverlayBuild = 0;
			}
		}
	}

	private static string PageName(int p)
	{
		return p switch
		{
			3 => "Debug", 
			2 => "Character & death", 
			1 => "Law", 
			_ => "off", 
		};
	}

	private string[] BuildOverlay()
	{
		return _page switch
		{
			1 => BuildLaw(), 
			2 => BuildCharacter(), 
			3 => BuildDebug(), 
			_ => Array.Empty<string>(), 
		};
	}

	private string[] BuildLaw()
	{
		List<string> list = new List<string>();
		list.Add("StrictLaw 0.1.0   Day " + _eng.Day + " " + _eng.Hour.ToString("00") + ":00   WorldSim " + (_world.Available ? "up" : "standalone") + "   " + _eng.Char.Name + ": " + _eng.Char.State + "   riding with " + _eng.SquadSize + " men");
		foreach (TownLaw item in _eng.Towns.Where((TownLaw t) => Same(t.Town, _cfg.Town) || _eng.Points(t) > 0 || t.Heat > 0 || t.BribeState != "none" || t.Outcome.Length > 0).Take(7))
		{
			string text = (item.Bribed(_eng.Day) ? ("PAID until d" + item.BribeUntilDay) : ((item.BribeState == "voided") ? "deal VOIDED" : ((item.BribeState == "expired") ? "bribe ran out" : "unbribed")));
			list.Add(item.Town + "   " + _eng.Stage(item).ToUpperInvariant() + "   charges " + _eng.Points(item) + (_eng.Capital(item) ? " (CAPITAL - rope)" : "") + "   bounty $" + item.Bounty + "   heat " + item.Heat + "/100   law " + item.Deputies + " men, bravery " + item.Bravery + (_eng.PosseReady(item, item.Bounty) ? ", POSSE READY" : "") + "   " + text);
		}
		list.Add("Clear > Watched > Warrant > Manhunt > Jail > Hanging.  Unbribed charges never fade.");
		list.Add(_overlayKey.Text + ": Law / Character & death / Debug / off" + (_cfg.TestKeys ? ("   QA: " + _crimeKey.Text + " crime, " + _bribeKey.Text + " bribe, " + _lawmenKey.Text + " lawmen dice, " + _captureKey.Text + " capture, " + _deathKey.Text + " death, " + _nextDayKey.Text + " +1 day, " + _squadKey.Text + " squad, " + _successionKey.Text + " succession") : ""));
		return list.ToArray();
	}

	private static bool Same(string a, string b)
	{
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}

	private string[] BuildCharacter()
	{
		Character @char = _eng.Char;
		List<string> list = new List<string> { "StrictLaw  -  character & death cost   (permadeath: " + _cfg.PermadeathMode + ")" };
		list.Add(@char.Name + " (generation " + @char.Generation + ")   " + (@char.Permadead ? ("DEAD - " + @char.Cause + " in " + @char.DiedTown + " day " + @char.DiedDay + ". Dead stays dead.") : ((@char.State == "jailed") ? ("IN JAIL in " + @char.JailTown + " until day " + @char.JailedUntilDay) : "alive")) + "   deaths " + @char.Deaths);
		if (@char.Permadead)
		{
			list.Add("Succession: " + _successionKey.Text + " -> your underboss takes over, or a fresh face in the same world.");
		}
		DeathCost deathCost = _eng.DeathCosts.LastOrDefault();
		if (deathCost == null)
		{
			list.Add("No death recorded yet.");
		}
		else
		{
			list.Add("Last death d" + deathCost.Day + " in " + deathCost.Town + ((deathCost.KillerGang.Length > 0) ? (" (" + deathCost.KillerGang + ")") : "") + ": cash $" + deathCost.CashOnHand + " -> lost $" + deathCost.CashLost + ", kept $" + deathCost.CashKept + ", purse safe");
			list.Add("  respect -" + deathCost.RespectLossTown + " in " + deathCost.Town + ", -" + deathCost.RespectLossElsewhere + " elsewhere; crew loyalty -" + deathCost.CrewLoyaltyHit + " (below " + deathCost.WeakCrewBelow + ": " + deathCost.WeakCrewLeaveChance + "% walk)");
			list.Add("  rivals' window " + deathCost.RivalWindowDays + " days; killers +" + deathCost.KillerBraveryGain + " bravery; wake injured; guns lost: " + (deathCost.GunsLost ? "yes" : "no") + "  [recorded only - 0.1.0 never touches inventory]");
		}
		foreach (Fallen item in _eng.FallenList.AsEnumerable().Reverse().Take(3))
		{
			list.Add("  Fallen: " + item.Name + " (gen " + item.Generation + ") " + item.Cause + " in " + item.Town + " day " + item.Day);
		}
		return list.ToArray();
	}

	private string[] BuildDebug()
	{
		List<string> list = new List<string> { "StrictLaw DEBUG (truth)   " + _eng.Query("status", null) };
		list.Add("Last dice:");
		foreach (DiceRoll item in _eng.Rolls.Skip(Math.Max(0, _eng.Rolls.Count - 3)))
		{
			list.Add("  " + ((item.Line().Length > 230) ? (item.Line().Substring(0, 230) + "...") : item.Line()));
		}
		if (_eng.Rolls.Count == 0)
		{
			list.Add("  (no rolls yet)");
		}
		foreach (TraceEntry item2 in _eng.Trace.Skip(Math.Max(0, _eng.Trace.Count - 4)))
		{
			list.Add("  " + ((item2.Line().Length > 230) ? (item2.Line().Substring(0, 230) + "...") : item2.Line()));
		}
		list.Add("Save: " + _eng.LoadSource + " writes=" + _eng.Store.Writes + " fails=" + _eng.Store.Failures + (string.IsNullOrEmpty(_eng.Store.LastError) ? "" : (" err=" + _eng.Store.LastError)) + "   WorldSim hits=" + _world.Hits + " fails=" + _world.Fails + "   Wounds " + WoundsGuard.Status() + "   pins=" + Gfx.PinnedCount);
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
		float w = 0.86f;
		try
		{
			Gfx.Rect(num, num2, w, (float)lines.Length * num3 + 0.024f, 12, 8, 6, 185);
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
			Gfx.Rect(0.18f, 0.02f, 0.64f, 0.045f, 12, 8, 6, 180);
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
		Log.Info("StrictLaw aborted, bus cleared, saved (no prompts to delete: StrictLaw creates none)");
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
