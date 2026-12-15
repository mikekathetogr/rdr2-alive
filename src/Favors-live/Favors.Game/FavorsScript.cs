using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Favors.Core;
using RDR2;
using RDR2.Math;

namespace Favors.Game;

public sealed partial class FavorsScript : Script
{
	private FavorsConfig _cfg;

	private FavorEngine _eng;

	private WorldSimBus _bus;

	private KeyCombo _overlayKey;

	private KeyCombo _forceKey;

	private string _dir;

	private int _page;

	private int _nextThink;

	private int _nextOverlayBuild;

	private int _nextSave;

	private string[] _lines = Array.Empty<string>();

	private string _notify = "";

	private int _notifyUntil;

	private readonly ArrowKeys _keys = new ArrowKeys();

	private int _sel;

	private volatile RosterSnap _rosterReady;

	private volatile bool _rosterBusy;

	private int _nextRoster;

	private string _rosterWhy = "";

	private const string LaneName = "Favors";

	private int _lanePageWas;

	private string _markKeptLogged = "";

	private int _giver;

	private int _giverBlip;

	private bool _giverMarkLogged014;

	private bool _giverNearHint014;

	private int _siteBlip;

	private int _siteArea;

	private int _markBlip;

	private int _mark;

	private readonly List<int> _decoys = new List<int>();

	private readonly List<int> _guards = new List<int>();

	private readonly HashSet<int> _lookedAt = new HashSet<int>();

	private readonly HashSet<int> _deadSeen = new HashSet<int>();

	private bool _spawned;

	private bool _giverGone;

	private bool _arrivedSaid;

	private bool _blipsTried;

	private int _nextMission;

	private int _loudAt;

	private int _spawnTry;

	private Vector3 _center;

	private Vector3 _home;

	private Vector3 _away;

	private int _stepPhase;

	private int _stepUntil;

	private string _giverFor;

	private uint _markModel;

	private uint _giverModel;

	private readonly HashSet<int> _lifeBroken = new HashSet<int>();

	private readonly HashSet<int> _pendingReact = new HashSet<int>();

	private readonly List<int> _leftovers = new List<int>();

	private bool _tbOn = true;

	private bool _tbForce;

	public FavorsScript()
	{
		_dir = ResolveDir((Script)(object)this, out var how);
		Log.FilePath = Path.Combine(_dir, "Favors.log");
		Log.Info("---- Favors 0.1.13 session start, log=" + Log.FilePath + " (dir from " + how + ")");
		_cfg = FavorsConfig.Load(Path.Combine(_dir, "Favors.ini"));
		foreach (string problem in _cfg.Problems)
		{
			Log.Info("INI " + problem);
		}
		_bus = new WorldSimBus();
		_eng = new FavorEngine(_cfg, new FavorSaveStore(Path.Combine(_dir, "Favors.save.json")));
		_eng.Bus = _bus;
		_eng.Log = delegate(string lv, string m)
		{
			Log.Line(lv, m);
		};
		_eng.Load();
		_eng.CrewStats = (string who) => CrewStatsIO.Load(who);
		_overlayKey = new KeyCombo(_cfg.OverlayKey);
		_forceKey = new KeyCombo(_cfg.TestKeys ? _cfg.ForceOfferKey : "None");
		_eng.Standing = NemesisStanding;
		InstallBus();
		MarkNameInstall();
		SceneKindInstall();
		TbHookInstall();
		((Script)this).Tick += OnTick;
		((Script)this).Aborted += OnAborted;
		Log.Info("Favors 0.1.13 ready. Enabled=" + _cfg.Enabled + " Overlay=" + _overlayKey.Text + (_forceKey.Valid ? (" ForceOffer=" + _forceKey.Text) : "") + " Town=" + _cfg.Town + " WorldSim bus " + (_bus.Available ? "up" : "not present yet") + " Wounds " + WoundsGuard.Status() + " roster " + (_cfg.UseNemesisRoster ? "on (FavorsUseNemesisRoster=true)" : "OFF (invented names)") + " two-modes " + (_cfg.UseTwoModes ? "on (FavorsTwoModes=true)" : "OFF") + " daily-life " + (_cfg.Missions.TargetsDailyLife ? "on (TargetsDailyLife=true)" : "OFF"));
		Log.Info("[FAVOR] in-person jobs " + (_cfg.Missions.Enabled ? "on" : "OFF (Favors.ini [Missions] Enabled)") + ": giver in town + map marker, Enter to hear him out; panel Up/Down/Enter/Backspace" + ((_eng.Current != null) ? ("; open favor " + _eng.Current.Title + " " + _eng.Current.State) : "") + ((_eng.Mission != null) ? ("; job " + _eng.Mission.Mark + " at " + _eng.Mission.SiteName + " " + _eng.Mission.Stage) : ""));
		List<FavorDef> list = Catalog.Active(_cfg);
		Log.Info("[FAVOR] Favors 0.1.13 catalog: " + list.Count + " of " + Catalog.All.Count + " favors on (NewFavors " + (_cfg.NewFavorsEnabled ? "on" : "OFF") + ", TakeAlive " + (_cfg.TakeAlive ? "on" : "OFF") + ", rotation " + (_cfg.RotateFavors ? ("bag, no repeat within last " + _cfg.NoRepeatWithin) : "OFF") + ", targets within " + (int)_cfg.MaxTargetM + " m): " + string.Join(", ", list.ConvertAll((FavorDef d) => d.Id).ToArray()));
	}

	private void InstallBus()
	{
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.Panel", (Func<string, string, string>)PanelBus015);
			AppDomain.CurrentDomain.SetData("Favors.v1.Query", (Func<string, string, string>)delegate(string what, string arg)
			{
				try
				{
					return (what ?? "").ToLowerInvariant() switch
					{
						"version" => "0.1.15", 
						"state" => _eng.State.ToString(), 
						"current" => (_eng.Current == null) ? "" : (_eng.Current.DefId + ":" + _eng.Current.State.ToString() + ":" + _eng.Current.Town), 
						"title" => _eng.Current?.Title ?? "", 
						_ => null, 
					};
				}
				catch (Exception ex4)
				{
					Log.Error("bus Query: " + ex4.Message);
					return (string)null;
				}
			});
		}
		catch (Exception ex)
		{
			Log.Error("bus install: " + ex.Message);
		}
		if (!_cfg.CrewEnabled)
		{
			Log.Info("[FAVOR] crew favours off ([Crew] Enabled=false) - Favors.v1.CrewResolve not published");
			return;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.CrewResolve", (Func<string, string, string, string>)delegate(string verb, string id, string arg)
			{
				string text = _eng.CrewBus(verb, id, arg);
				string text2 = (verb ?? "").ToLowerInvariant();
				if (text2 != "can")
				{
					Log.Info("[FAVOR] crew " + text2 + " " + id + (string.IsNullOrEmpty(arg) ? "" : (" (" + arg + ")")) + " -> " + text);
				}
				if (text.StartsWith("ok|", StringComparison.Ordinal) && text2 != "can")
				{
					_nextOverlayBuild = 0;
					if (text2 == "win" || text2 == "fail")
					{
						string[] array = text.Split('|');
						if (array.Length > 2)
						{
							Toast(array[2]);
						}
					}
					try
					{
						_eng.Save(rotate: true);
					}
					catch (Exception ex3)
					{
						Log.Error("crew save: " + ex3.Message);
					}
				}
				return text;
			});
			Log.Info("[FAVOR] crew bus up: Favors.v1.CrewResolve (can / take / release / win / fail)");
		}
		catch (Exception ex2)
		{
			Log.Error("crew bus install: " + ex2.Message);
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		StallWatch.Begin();
		try
		{
			OnTickBody();
		}
		catch (Exception ex)
		{
			Log.Error("tick: " + ex);
		}
		finally
		{
			StallWatch.End();
		}
	}

	private void OnTickBody()
	{
		int tickCount = Environment.TickCount;
		_eng.ClockHour = Nat.ClockHour();
		RosterTick(tickCount);
		StallWatch.Lap(0);
		bool ovKey015 = _overlayKey.Pressed();
		if (ovKey015 && F2Hosts015())
		{
			Toast("Favours are in F2 > Leads now (top of the list).");
			Log.Info("[F2FAVOR] Ctrl+F7 pressed - pointed to F2 > Leads");
		}
		else if (ovKey015)
		{
			_page = (_page + 1) % 4;
			_nextOverlayBuild = 0;
			if (_page == 2)
			{
				_sel = 0;
				_keys.Settle();
			}
			Log.Info("OVERLAY " + PageName(_page));
			if (_page != 0)
			{
				MarkCheck("F7");
				_nextRoster = Environment.TickCount - 1;
			}
		}
		if (_cfg.Enabled)
		{
			TbHookTick();
		}
		StallWatch.Lap(1);
		if (_cfg.Enabled && _cfg.TestKeys && _forceKey.Pressed())
		{
			WorldSnap worldSnap = SafeSnap();
			int roll = worldSnap.Day * 17 + _eng.OffersMade;
			if (_eng.Consider(worldSnap, roll, force: true))
			{
				EnsureRoster();
				MissionPlan missionPlan = (_cfg.Missions.Enabled ? _eng.PreviewMission(RollFor(_eng.Current)) : null);
				Toast((missionPlan != null) ? (missionPlan.Giver + " in " + worldSnap.Town + " wants a word: " + _eng.Current.Title + (_cfg.MarkOnlyWhenAccepted ? " - he is somewhere in town (" + (missionPlan.GiverRole ?? "a local") + "); walk up to him and press Enter to hear him out" + (F2Hosts015() ? ", or answer it in F2 > Leads" : "") : " (marked on your map)")) : ("Offered: " + _eng.Current.Title + " in " + _eng.Current.Town));
				Log.Info("[FAVOR] offered " + _eng.Current.Title + " in " + worldSnap.Town + " vs " + _eng.Current.Faction + OfferTail(missionPlan));
				MarkCheck("offer");
				if (_page == 0)
				{
					_page = 2;
				}
				_nextOverlayBuild = 0;
				_eng.Save(rotate: true);
			}
			else
			{
				Toast("Could not force a favor (one already open, or no match).");
			}
		}
		if (_cfg.Enabled && (_nextThink == 0 || tickCount - _nextThink >= 0))
		{
			_nextThink = tickCount + 1000;
			Think();
		}
		StallWatch.Lap(2);
		if (_cfg.Enabled && _eng.Dirty && (_nextSave == 0 || tickCount - _nextSave >= 0))
		{
			_nextSave = tickCount + 15000;
			try
			{
				_eng.Save(rotate: false);
			}
			catch (Exception ex)
			{
				Log.Error("autosave: " + ex.Message);
			}
		}
		StallWatch.Lap(3);
		LaneSync();
		try
		{
			MissionFrame(tickCount);
			MissionTick(tickCount);
		}
		catch (Exception ex2)
		{
			Log.Error("[FAVOR] mission tick: " + ex2);
		}
		if (!string.IsNullOrEmpty(_notify) && tickCount - _notifyUntil >= 0)
		{
			_notify = "";
			UiLane.ToastDone("Favors");
		}
		StallWatch.Lap(4);
		bool flag = false;
		try
		{
			flag = global::RDR2.Game.IsPaused || global::RDR2.Game.IsLoading;
		}
		catch
		{
		}
		_keys.Poll();
		if (_cfg.Enabled && !flag && _page == 0 && UiLane.Owner.Length == 0 && GiverNearSafe())
		{
			MissionPlan mission = _eng.Mission;
			Panel.Hint("Enter  -  hear out " + (mission?.Giver ?? "him") + " (" + _eng.Current.Title + ")");
			if (_keys.Enter)
			{
				_page = 2;
				_sel = 0;
				_keys.Settle();
				_nextOverlayBuild = 0;
				Log.Info("OVERLAY Active favor (talked to " + (mission?.Giver ?? "giver") + ")");
			}
		}
		if (_page == 2)
		{
			if (!(!_cfg.Enabled || flag))
			{
				PanelTick();
			}
		}
		else if (_page > 0)
		{
			if (_nextOverlayBuild == 0 || tickCount - _nextOverlayBuild >= 0)
			{
				_nextOverlayBuild = tickCount + Math.Max(100, _cfg.OverlayRefreshMs);
				try
				{
					_lines = BuildOverlay();
				}
				catch (Exception ex3)
				{
					_lines = new string[1] { "Favors overlay error: " + ex3.Message };
				}
			}
			DrawOverlay();
		}
		if (!string.IsNullOrEmpty(_notify))
		{
			DrawNotify();
		}
		StallWatch.Lap(5);
	}

	private void Think()
	{
		WorldSnap worldSnap = SafeSnap();
		if (worldSnap.Day <= 0 && !worldSnap.BusUp)
		{
			return;
		}
		string text = _eng.PaperTick(Nat.GameMin());
		if (!string.IsNullOrEmpty(text))
		{
			Toast(text);
			_nextOverlayBuild = 0;
			try
			{
				_eng.Save(rotate: true);
			}
			catch
			{
			}
		}
		int roll = worldSnap.Day * 17 + (worldSnap.Get("laramie") + worldSnap.Get("odriscoll"));
		if (_eng.Consider(worldSnap, roll, force: false))
		{
			EnsureRoster();
			MissionPlan missionPlan = (_cfg.Missions.Enabled ? _eng.PreviewMission(RollFor(_eng.Current)) : null);
			Toast((missionPlan != null) ? (missionPlan.Giver + " in " + worldSnap.Town + " wants a word: " + _eng.Current.Title + (_cfg.MarkOnlyWhenAccepted ? " - he is somewhere in town (" + (missionPlan.GiverRole ?? "a local") + "); walk up to him and press Enter to hear him out" + (F2Hosts015() ? ", or answer it in F2 > Leads" : "") : " (marked on your map)")) : ("A favor in " + worldSnap.Town + ": " + _eng.Current.Title + "  (Ctrl+F7)"));
			Log.Info("[FAVOR] offered " + _eng.Current.Title + " in " + worldSnap.Town + " vs " + _eng.Current.Faction + OfferTail(missionPlan));
			MarkCheck("offer");
			_nextOverlayBuild = 0;
			_eng.Save(rotate: true);
		}
	}

	private static string OfferTail(MissionPlan gp)
	{
		if (gp == null)
		{
			return "";
		}
		string text = ", giver " + gp.Giver + " waits in town";
		if (!string.IsNullOrEmpty(gp.Mark))
		{
			text = text + ", mark " + gp.Mark + (string.IsNullOrEmpty(gp.MarkRole) ? "" : (" (" + gp.MarkRole + ")")) + (string.IsNullOrEmpty(gp.SiteName) ? "" : (" at " + gp.SiteName));
		}
		return text;
	}

	private void RosterTick(int now)
	{
		RosterSnap rosterReady = _rosterReady;
		if (rosterReady != null)
		{
			_rosterReady = null;
			_eng.Roster = rosterReady;
			_rosterWhy = rosterReady.Why ?? "";
			int num = 0;
			int num2 = 0;
			foreach (RosterMan person in rosterReady.People)
			{
				if (NemesisRoster.Alive(person))
				{
					num++;
					if (person.Role == "lieutenant")
					{
						num2++;
					}
				}
			}
			Log.Info("[FAVOR] roster ready: " + num + " living, " + num2 + " lieutenants" + ((_rosterWhy.Length > 0) ? (" (" + _rosterWhy + ")") : "") + " from " + RosterIO.Dir());
			MarkCheck("roster refresh");
		}
		if (!_cfg.UseNemesisRoster)
		{
			return;
		}
		if (_nextRoster == 0)
		{
			_nextRoster = now + 2000;
			RosterIO.LoadBackground(delegate(RosterSnap s)
			{
				if (s != null)
				{
					_rosterReady = s;
				}
			}, force: true);
		}
		else
		{
			if (_rosterBusy || now - _nextRoster < 0)
			{
				return;
			}
			_nextRoster = now + 60000;
			_rosterBusy = true;
			RosterIO.LoadBackground(delegate(RosterSnap s)
			{
				if (s != null)
				{
					_rosterReady = s;
				}
				_rosterBusy = false;
			});
		}
	}

	private void EnsureRoster()
	{
		if (!_cfg.UseNemesisRoster)
		{
			_eng.Roster = null;
		}
		else
		{
			if (_eng.Roster != null && _eng.Roster.Loaded)
			{
				return;
			}
			RosterSnap rosterReady = _rosterReady;
			if (rosterReady == null)
			{
				try
				{
					RosterSnap rosterSnap = RosterIO.Load();
					_eng.Roster = rosterSnap;
					_rosterWhy = rosterSnap.Why ?? "";
					Log.Info("[FAVOR] roster loaded for offer: " + (rosterSnap.Loaded ? (rosterSnap.People.Count + " records") : "failed") + (string.IsNullOrEmpty(_rosterWhy) ? "" : (" (" + _rosterWhy + ")")));
					return;
				}
				catch (Exception ex)
				{
					Log.Error("roster load: " + ex.Message);
					return;
				}
			}
			_rosterReady = null;
			_eng.Roster = rosterReady;
			_rosterWhy = rosterReady.Why ?? "";
		}
	}

	private WorldSnap SafeSnap()
	{
		try
		{
			return _bus.Snapshot(_cfg.Town);
		}
		catch (Exception ex)
		{
			Log.Error("snapshot: " + ex.Message);
			return new WorldSnap
			{
				Town = _cfg.Town,
				BusError = ex.Message
			};
		}
	}

	private bool GiverNearSafe()
	{
		try
		{
			return GiverNear();
		}
		catch
		{
			return false;
		}
	}

	private List<PanelRow> PanelRows()
	{
		List<PanelRow> list = new List<PanelRow>();
		FavorInstance current = _eng.Current;
		if (current == null || current.State == FavorState.Resolved || current.State == FavorState.Idle)
		{
			list.Add(new PanelRow
			{
				Id = "close",
				Label = "Close"
			});
			return list;
		}
		if (_eng.CrewHolds)
		{
			PaperRun paper = _eng.Paper;
			if (_cfg.UseTwoModes && paper != null && paper.Pending == "orders")
			{
				foreach (PaperChoice item in PaperGen.Choices(paper.DefId, paper.Who))
				{
					list.Add(new PanelRow
					{
						Id = "p:" + item.Id,
						Label = item.Label
					});
				}
			}
			list.Add(new PanelRow
			{
				Id = "close",
				Label = "Close (your men are on this one - " + current.CrewHeld + ")"
			});
			return list;
		}
		if (_eng.MissionOpen)
		{
			list.Add(new PanelRow
			{
				Id = "calloff",
				Label = "Call off the job (counts as walking away)"
			});
			list.Add(new PanelRow
			{
				Id = "close",
				Label = "Close"
			});
			return list;
		}
		if (_eng.CanDoInPerson)
		{
			list.Add(new PanelRow
			{
				Id = "inperson",
				Label = "Do it yourself, in person (marked on your map)"
			});
		}
		if (current.State == FavorState.Offered)
		{
			list.Add(new PanelRow
			{
				Id = "accept",
				Label = "Settle it on paper"
			});
		}
		else
		{
			for (int i = 0; i < current.Branches.Count; i++)
			{
				list.Add(new PanelRow
				{
					Id = "b:" + current.Branches[i].Id,
					Label = "On paper: " + current.Branches[i].Label
				});
			}
		}
		list.Add(new PanelRow
		{
			Id = "walk",
			Label = "Walk away"
		});
		list.Add(new PanelRow
		{
			Id = "close",
			Label = "Close"
		});
		return list;
	}

	private void PanelTick()
	{
		List<PanelRow> list = PanelRows();
		if (_sel >= list.Count)
		{
			_sel = list.Count - 1;
		}
		if (_sel < 0)
		{
			_sel = 0;
		}
		if (_keys.Up)
		{
			_sel = (_sel + list.Count - 1) % list.Count;
		}
		if (_keys.DownKey)
		{
			_sel = (_sel + 1) % list.Count;
		}
		FavorInstance current = _eng.Current;
		Panel.Draw((current == null || current.State == FavorState.Resolved) ? "Favors" : (current.Title + "  -  " + current.Town), PanelLines(), list, _sel, "Up / Down  move    Enter  pick    Backspace  close");
		if (_keys.Back)
		{
			ClosePanel("back");
		}
		else
		{
			if (!_keys.Enter)
			{
				return;
			}
			string id = list[_sel].Id;
			Log.Info("[FAVOR] panel pick " + id + ((current != null) ? (" on " + current.Title + " (" + current.State.ToString() + ")") : ""));
			if (id == "close")
			{
				ClosePanel("close");
			}
			else
			{
				if (current == null)
				{
					return;
				}
				switch (id)
				{
				case "inperson":
				{
					MissionPlan missionPlan = _eng.StartMission(RollFor(current), Nat.GameMin());
					if (missionPlan == null)
					{
						Toast("Can't take this one on in person.");
						return;
					}
					MLog("job taken: " + current.Title + " - " + missionPlan.Mark + " (" + missionPlan.FactionName + ") at " + missionPlan.SiteName + " " + missionPlan.SX.ToString("0") + "," + missionPlan.SY.ToString("0") + ", tell " + missionPlan.TellId + ", " + (missionPlan.Decoys + 1) + " men + " + missionPlan.Guards + " guards, expires in " + _cfg.Missions.Hours + " h");
					Toast(missionPlan.Mark + " is at " + missionPlan.SiteName + ". Marked on your map.");
					_eng.Save(rotate: true);
					_nextOverlayBuild = 0;
					_sel = 0;
					return;
				}
				case "accept":
					if (_eng.Accept())
					{
						Toast("Accepted on paper: " + current.Title + ". Pick a path.");
						_eng.Save(rotate: true);
						_sel = 0;
					}
					return;
				case "walk":
				case "calloff":
				{
					ResolveResult resolveResult = _eng.Decline();
					Toast(resolveResult.Chronicle);
					_eng.Save(rotate: true);
					if (id == "calloff")
					{
						MLog("job called off: " + current.Title);
					}
					ClosePanel(id);
					return;
				}
				}
				if (id.StartsWith("p:", StringComparison.Ordinal))
				{
					string text = _eng.PaperChoose(id.Substring(2));
					if (text != null)
					{
						Toast(text);
						_eng.Save(rotate: true);
						_sel = 0;
						_nextOverlayBuild = 0;
					}
				}
				else if (id.StartsWith("b:", StringComparison.Ordinal))
				{
					ResolveResult resolveResult2 = _eng.Choose(id.Substring(2));
					Toast(resolveResult2.Chronicle + RewardLine0118(resolveResult2));
					_eng.Save(rotate: true);
					Log.Info("[FAVOR] paper path " + id.Substring(2) + " -> " + resolveResult2.Outcome + " | " + string.Join("; ", resolveResult2.AppliedNotes));
					ClosePanel("resolved");
				}
			}
		}
	}

	private List<string> PanelLines()
	{
		List<string> list = new List<string>();
		FavorInstance current = _eng.Current;
		if (current == null || current.State == FavorState.Resolved || current.State == FavorState.Idle)
		{
			list.Add("No open favor. One is offered when the town's state calls for it; the man who asks waits in town with a marker on your map.");
			if (current != null && current.State == FavorState.Resolved)
			{
				list.Add("Last: " + current.Title + " - " + current.Outcome + (string.IsNullOrEmpty(current.RewardDetail) ? "" : (". " + current.RewardDetail)));
			}
			return list;
		}
		list.Add(current.Setup);
		string text = _eng.PlaceLine();
		if (!string.IsNullOrEmpty(text) && (_eng.Mission == null || !(_eng.Mission.FavorId == current.Id) || !_cfg.Missions.Enabled))
		{
			list.Add("Where: " + text + ((_eng.CanDoInPerson || _eng.MissionOpen) ? " (marked on your map)" : "") + ".");
		}
		MissionPlan mission = _eng.Mission;
		if (mission != null && mission.FavorId == current.Id && _cfg.Missions.Enabled)
		{
			list.AddRange(MissionGen.Brief(mission));
		}
		if (_eng.MissionOpen)
		{
			list.Add("Job: " + ((mission.Stage == MissionStage.Travel) ? ("ride to " + mission.SiteName) : ("find " + mission.Mark)) + (mission.Identified ? " (you know his face)" : "") + (mission.Alerted ? " - they know you're here" : ""));
		}
		if (!string.IsNullOrEmpty(current.Twist) && current.TwistRevealed)
		{
			list.Add("Twist: " + current.Twist);
		}
		if (_eng.CrewHolds)
		{
			PaperRun paper = _eng.Paper;
			if (paper != null && _cfg.UseTwoModes)
			{
				list.Add(paper.Who + " is on this one, on paper, at " + paper.SiteName + ".");
				for (int i = Math.Max(0, paper.Updates.Count - 3); i < paper.Updates.Count; i++)
				{
					list.Add(paper.Updates[i]);
				}
				if (paper.Pending == "orders")
				{
					list.Add("He is waiting on your word.");
				}
			}
			else
			{
				list.Add("Your men took this one on (" + current.CrewHeld + "). Outfit reports how it went.");
			}
		}
		return list;
	}

	private void ClosePanel(string why)
	{
		_page = 0;
		_sel = 0;
		_nextOverlayBuild = 0;
		Log.Info("OVERLAY off (" + why + ")");
	}

	private string NemesisStanding(string town, int pts, string why)
	{
		if (pts == 0)
		{
			return "nothing to send";
		}
		Action<string, int, string> action = AppDomain.CurrentDomain.GetData("NemesisMod.v1.Turf.Shift") as Action<string, int, string>;
		string text = MissionGen.DistrictOf(town);
		if (action == null)
		{
			return "Nemesis turf not found - not sent";
		}
		action(text, pts, "favor");
		return "sent to Nemesis " + text;
	}

	private void Toast(string text)
	{
		if (_cfg.Notify && !string.IsNullOrEmpty(text))
		{
			_notify = ((text.Length > 140) ? text.Substring(0, 140) : text);
			_notifyUntil = Environment.TickCount + Math.Max(1, _cfg.NotifySeconds) * 1000;
		}
	}

	private static string PageName(int p)
	{
		return p switch
		{
			3 => "Trace", 
			2 => "Active favor", 
			1 => "Status", 
			_ => "off", 
		};
	}

	private string[] BuildOverlay()
	{
		if (_page == 1)
		{
			return BuildStatus();
		}
		if (_page == 2)
		{
			return BuildActive();
		}
		if (_page == 3)
		{
			return BuildTrace();
		}
		return Array.Empty<string>();
	}

	private string[] BuildStatus()
	{
		WorldSnap worldSnap = SafeSnap();
		List<string> list = new List<string>();
		list.Add("Favors 0.1.13   " + (_cfg.Enabled ? "on" : "OFF"));
		if (worldSnap.BusUp)
		{
			list.Add("Day " + worldSnap.Day + "  " + worldSnap.Date);
		}
		list.Add(worldSnap.Town + " influence: " + FavorEngine.InfluenceText(worldSnap) + "   control: " + (string.IsNullOrEmpty(worldSnap.Control) ? "nobody" : Catalog.Name(worldSnap.Control)));
		list.Add("State: " + _eng.State.ToString() + ((_eng.Current != null) ? ("  " + _eng.Current.Title + " in " + _eng.Current.Town) : "") + "   cooldown until day " + _eng.CooldownUntilDay);
		if (_eng.Current != null && _eng.Current.State != 0 && _eng.Current.State != FavorState.Resolved)
		{
			string text = _eng.PlaceLine();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add("Where: " + text + ".");
			}
		}
		MissionPlan mission = _eng.Mission;
		list.Add("In-person jobs: " + (_cfg.Missions.Enabled ? "on" : "off") + ((mission != null && _eng.MissionOpen) ? ("   job: " + mission.Mark + " at " + mission.SiteName + " (" + mission.Stage.ToString() + (mission.Identified ? ", identified" : "") + (mission.Alerted ? ", alerted" : "") + ")") : ((_eng.CanDoInPerson && mission != null) ? ("   " + mission.Mark + " at " + mission.SiteName + " (marked)") : "")));
		list.Add("Outfit's own favours (Ask around for work) are separate and left alone.");
		list.Add("Ctrl+F7 cycles Status / Active favor / Trace / off" + (_forceKey.Valid ? ("   " + _forceKey.Text + " force-offers a favor (QA)") : ""));
		return list.ToArray();
	}

	private string[] BuildActive()
	{
		List<string> list = new List<string>();
		FavorInstance current = _eng.Current;
		if (current == null || current.State == FavorState.Resolved || current.State == FavorState.Idle)
		{
			list.Add("Favors  —  no open favor");
			list.Add("A dilemma is offered when WorldSim's town state matches a catalog trigger (contested Valentine -> The Debt, and so on).");
			list.Add("When one is offered, a line appears at the top of the screen. Come back here to accept it and pick a path.");
			return list.ToArray();
		}
		list.Add(current.Title + "   " + current.State.ToString() + "   " + current.Town + "   Day " + current.OfferedOnDay);
		list.Add(current.Setup);
		if (current.State == FavorState.Offered)
		{
			list.Add("Accept, or walk away. Prompts are frontend-only (Enter / backing out) — they never attach to a person.");
		}
		else
		{
			for (int i = 0; i < current.Branches.Count; i++)
			{
				list.Add(Catalog.ChoiceLine(i, current.Branches[i]));
			}
			if (!string.IsNullOrEmpty(current.Twist) && current.TwistRevealed)
			{
				list.Add("Twist: " + current.Twist);
			}
		}
		return list.ToArray();
	}

	private string[] BuildTrace()
	{
		List<string> list = new List<string>();
		list.Add("Favor trace  (" + _eng.Trace.Count + " lines, offers " + _eng.OffersMade + ", resolves " + _eng.ResolvesMade + ")");
		for (int i = Math.Max(0, _eng.Trace.Count - 14); i < _eng.Trace.Count; i++)
		{
			list.Add(_eng.Trace[i].Line());
		}
		if (_eng.Trace.Count == 0)
		{
			list.Add("(empty)");
		}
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
		float w = 0.76f;
		float h = (float)lines.Length * num3 + 0.024f;
		try
		{
			Gfx.Rect(num, num2, w, h, 10, 8, 6, 185);
			for (int i = 0; i < lines.Length; i++)
			{
				Gfx.Text(lines[i], num + 0.006f, num2 + 0.008f + (float)i * num3, (i == 0) ? 0.34f : 0.25f, (i == 0) ? 235 : 215, (i == 0) ? 220 : 210, (i == 0) ? 190 : 200, 255);
			}
		}
		catch
		{
		}
	}

	private void DrawNotify()
	{
		try
		{
			int num = UiLane.ToastSlot("Favors");
			if (num < 0)
			{
				_notifyUntil = Environment.TickCount + Math.Max(1, _cfg.NotifySeconds) * 1000;
				return;
			}
			float num2 = UiLane.ToastY(num);
			Gfx.Rect(0.18f, num2, 0.64f, 0.033f, 10, 8, 6, 180);
			Gfx.Text(_notify, 0.19f, num2 + 0.005f, 0.28f, 235, 220, 190, 255);
		}
		catch
		{
		}
	}

	private void LaneSync()
	{
		if (_page > 0 && _lanePageWas == 0)
		{
			UiLane.Claim("Favors");
		}
		else if (_page == 0 && _lanePageWas > 0)
		{
			UiLane.Release("Favors");
		}
		if (_page > 0 && !UiLane.Mine("Favors"))
		{
			_page = 0;
			Log.Info("OVERLAY closed: " + UiLane.Owner + " opened its menu");
		}
		_lanePageWas = _page;
	}

	private void OnAborted(object sender, EventArgs e)
	{
		try
		{
			UiLane.Release("Favors");
			UiLane.ToastDone("Favors");
		}
		catch
		{
		}
		try
		{
			MissionShutdown();
		}
		catch
		{
		}
		try
		{
			if (_eng != null)
			{
				_eng.Save(rotate: true);
			}
		}
		catch (Exception ex)
		{
			Log.Error("abort save: " + ex.Message);
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.Query", null);
			AppDomain.CurrentDomain.SetData("Favors.v1.Panel", null);
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.MarkNameOf", null);
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.SceneKind", null);
		}
		catch
		{
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.CrewResolve", null);
		}
		catch
		{
		}
		Log.Info("Favors aborted, prompts deleted, saved");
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

	private void MarkNameInstall()
	{
		Log.Info("[MARKNAME] BindMarkName=" + _cfg.BindMarkName + " DropIfRosterDead=" + _cfg.DropIfRosterDead + " SpawnBoundPed=" + _cfg.SpawnBoundPed);
		if (!_cfg.BindMarkName)
		{
			Log.Info("[MARKNAME] bus Favors.v1.MarkNameOf not published ([MarkName] BindMarkName=false)");
			return;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.MarkNameOf", new Func<int, string>(MarkNameOfPed));
			Log.Info("[MARKNAME] bus Favors.v1.MarkNameOf up");
		}
		catch (Exception ex)
		{
			Log.Error("[MARKNAME] bus: " + ex.Message);
		}
	}

	private void SceneKindInstall()
	{
		if (!_cfg.PublishSceneKind)
		{
			Log.Info("[MARKNAME] bus Favors.v1.SceneKind not published ([MarkName] PublishSceneKind=false)");
			return;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.SceneKind", new Func<int, string>(SceneKindOfPed));
			Log.Info("[MARKNAME] bus Favors.v1.SceneKind up (mark / lookalike / guard)");
		}
		catch (Exception ex)
		{
			Log.Error("[MARKNAME] scene bus: " + ex.Message);
		}
	}

	private string SceneKindOfPed(int ped)
	{
		try
		{
			return MarkNameLogic.KindFor(_cfg.PublishSceneKind, ped, _mark, _decoys, _guards, _spawned, _eng.MissionOpen);
		}
		catch
		{
			return null;
		}
	}

	private string MarkNameOfPed(int ped)
	{
		try
		{
			return MarkNameLogic.NameFor(_cfg.BindMarkName, ped, _mark, _spawned, _eng.MissionOpen, _eng.Mission?.Mark);
		}
		catch
		{
			return null;
		}
	}

	private void MarkCheck(string when)
	{
		try
		{
			if (!_cfg.Enabled || !_cfg.Missions.Enabled)
			{
				return;
			}
			FavorInstance current = _eng.Current;
			MissionPlan mission = _eng.Mission;
			if (current == null || mission == null || mission.FavorId != current.Id)
			{
				return;
			}
			string text = MarkNameLogic.Status(_eng.Roster, mission.MarkId, mission.Mark);
			if (!MarkNameLogic.ShouldDrop(mission, current.State, _spawned, text, _cfg.DropIfRosterDead, _cfg.SpawnBoundPed, out var why))
			{
				if ((text == "dead" || text == "missing") && _cfg.DropIfRosterDead && _cfg.SpawnBoundPed && !_spawned && _markKeptLogged != mission.FavorId)
				{
					_markKeptLogged = mission.FavorId;
					MLog("[MARKNAME] " + when + ": " + mission.Mark + " is " + ((text == "dead") ? "dead on" : "not on") + " the Nemesis roster, job kept (SpawnBoundPed=true): the man Favors spawns carries the contract name");
				}
				return;
			}
			MLog("[MARKNAME] " + when + ": " + why + " - job '" + current.Title + "' dropped (no pay, no standing change, no cooldown)");
			if (_eng.DropStale(why))
			{
				Toast("The job is off: " + why + ".");
				_eng.Save(rotate: true);
				_nextOverlayBuild = 0;
			}
		}
		catch (Exception ex)
		{
			Log.Error("[MARKNAME] check: " + ex.Message);
		}
	}

	private static string GangModel(string f)
	{
		switch ((f ?? "").Trim().ToLowerInvariant())
		{
		case "laramie":
			return "G_M_M_UNIRANCHERS_01";
		case "odriscoll":
			return "G_M_M_UNIDUSTER_01";
		case "lemoyneraiders":
			return "G_M_Y_UNIEXCONFEDS_01";
		case "murfree":
			return "G_M_M_UNIINBRED_01";
		case "skinner":
		case "skinners":
			return "G_M_M_UNIMOUNTAINMEN_01";
		case "delobo":
			return "G_M_M_UNIBANDITOS_01";
		case "nightfolk":
			return "G_M_M_UNISWAMP_01";
		case "bronte":
			return "G_M_M_UNIBRONTEGOONS_01";
		case "army":
			return "S_M_M_ARMY_01";
		default:
			return "G_M_M_UNIDUSTER_01";
		}
	}

	private static int RollFor(FavorInstance f)
	{
		int num = 17;
		string text = f?.Id ?? "";
		foreach (char c in text)
		{
			num = num * 31 + c;
		}
		return num & 0x7FFFFFFF;
	}

	private void MLog(string m)
	{
		Log.Info("[FAVOR] " + m);
	}

	private void MissionTick(int now)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		if (!_cfg.Enabled || !_cfg.Missions.Enabled)
		{
			if (_spawned || _giver != 0 || _giverBlip != 0 || _blipsTried)
			{
				EndScene("missions off in Favors.ini");
				GiverClear(all: true);
			}
			LeftoverTick();
		}
		else
		{
			if (now - _nextMission < 0)
			{
				return;
			}
			_nextMission = now + 250;
			if (Nat.Paused())
			{
				return;
			}
			GiverTick();
			LeftoverTick();
			MissionPlan mission = _eng.Mission;
			if (!_eng.MissionOpen)
			{
				if (_spawned || _blipsTried)
				{
					EndScene("job closed");
				}
				return;
			}
			int num = Nat.PlayerPed();
			if (num == 0)
			{
				return;
			}
			Vector3 val = Nat.Coords(num);
			string why;
			if ((why = MissionLogic.Clock(mission, Nat.GameMin())) != null)
			{
				Failed(why);
				return;
			}
			if (Nat.IsDead(num))
			{
				MissionLogic.Fail(mission, "you went down before " + mission.Mark + " did");
				Failed("player died");
				return;
			}
			if (!_blipsTried)
			{
				_blipsTried = true;
				SiteBlips(mission);
			}
			float num2 = Nat.Dist2D(val, (Vector3)(_spawned ? _center : new Vector3(mission.SX, mission.SY, mission.SZ)));
			if (mission.Stage == MissionStage.Travel)
			{
				if (!_spawned && num2 <= _cfg.Missions.SpawnM)
				{
					Spawn(mission, num);
				}
				if (_spawned && num2 <= _cfg.Missions.ArriveM)
				{
					MissionLogic.Arrive(mission);
					_eng.Dirty = true;
					MLog("arrived " + mission.SiteName + " (" + num2.ToString("0") + " m): " + (mission.Decoys + 1) + " look-alikes, " + _guards.Count + " guards, tell " + mission.TellId);
					if (!_arrivedSaid)
					{
						_arrivedSaid = true;
						Toast(mission.Identified ? (mission.Mark + " is here.") : ("One of these men is " + mission.Mark + ". " + MissionGen.Tell(mission.TellId).Brief));
					}
				}
				else if (_spawned && num2 > _cfg.Missions.DespawnM)
				{
					MLog("rode away before arriving (" + num2.ToString("0") + " m): scene put away, back when you ride up");
					Despawn();
				}
				if (!_spawned || (mission.Stage == MissionStage.Travel && num2 > _cfg.Missions.DespawnM))
				{
					return;
				}
			}
			if (mission.Stage != MissionStage.Search && mission.Stage != MissionStage.Travel)
			{
				return;
			}
			if (!_spawned)
			{
				Spawn(mission, num);
				return;
			}
			if (_loudAt != 0 && now - _loudAt < 1500 && !mission.Alerted)
			{
				Alerted(mission, num, "a gunshot near the camp");
			}
			if (!mission.Alerted)
			{
				foreach (int item in All())
				{
					if (Nat.Exists(item) && !Nat.IsDead(item) && Nat.InCombatWith(item, num))
					{
						Alerted(mission, num, "his men made you");
						break;
					}
				}
			}
			if (!mission.Alerted && _cfg.AlertOnSideDamage)
			{
				foreach (int item2 in All())
				{
					if (Nat.Exists(item2) && Nat.DamagedByYourSide(item2, num, out var by))
					{
						Alerted(mission, num, ((item2 == _mark) ? mission.Mark : "one of his men") + " was hurt by " + ((by == num) ? "you" : ("your crew (ped " + by + ")")));
						break;
					}
				}
			}
			if (mission.Alerted && _pendingReact.Count > 0 && _cfg.AlertOnSideDamage)
			{
				foreach (int item3 in new List<int>(_pendingReact))
				{
					if (!Nat.Exists(item3) || Nat.IsDead(item3))
					{
						_pendingReact.Remove(item3);
					}
					else if (!Nat.Held(item3) && !Nat.Ragdoll(item3))
					{
						Nat.BlockEvents(item3, on: false);
						if (Nat.DailyLifeOk(item3))
						{
							Nat.StopScenario(item3);
						}
						if (item3 == _mark)
						{
							Nat.Flee(item3, num, 400f);
						}
						else
						{
							Nat.Combat(item3, num);
						}
						_pendingReact.Remove(item3);
						MLog(((item3 == _mark) ? mission.Mark : "one of his men") + " is up again after the alert: " + ((item3 == _mark) ? "runs" : "fights"));
					}
				}
			}
			foreach (int decoy in _decoys)
			{
				if (!Nat.Exists(decoy))
				{
					continue;
				}
				if (Nat.IsDead(decoy))
				{
					if (_deadSeen.Add(decoy))
					{
						bool byYou = Nat.ByYou(decoy, num);
						string text = MissionLogic.DecoyKilled(mission, byYou);
						if (text != null)
						{
							MLog(text);
							Toast("Wrong man. The rest of them scatter.");
							OnAlert(mission, num);
						}
					}
				}
				else if (!_lookedAt.Contains(decoy) && Looks(decoy, val) && MissionLogic.Inspect(mission, isMark: false) != null)
				{
					_lookedAt.Add(decoy);
					Toast("Not him.");
					MLog("looked at a look-alike: not him");
				}
			}
			if (_mark != 0 && Nat.Exists(_mark))
			{
				if (_cfg.TakeAlive && MissionGen.AliveBranch(mission.DefId) != null && !Nat.IsDead(_mark) && !WoundsGuard.Dying(_mark) && Nat.TakenAlive(_mark))
				{
					string text2 = MissionLogic.MarkTaken(mission);
					if (text2 != null)
					{
						MLog(text2 + " " + mission.Mark + " ped " + _mark + " alerted=" + mission.Alerted + " wrong=" + mission.WrongKills);
						Completed(mission);
						return;
					}
				}
				if (Nat.IsDead(_mark) || WoundsGuard.Dying(_mark))
				{
					bool byYou2 = Nat.ByYou(_mark, num);
					bool seen = false;
					foreach (int item4 in All())
					{
						if (item4 != _mark && Nat.Exists(item4) && !Nat.IsDead(item4) && !WoundsGuard.Dying(item4) && Nat.Dist(Nat.Coords(item4), Nat.Coords(_mark)) <= _cfg.Missions.SeenM && Nat.Los(item4, _mark))
						{
							seen = true;
							break;
						}
					}
					bool loudShot = now - _loudAt < 1500 && _loudAt != 0;
					MLog(MissionLogic.MarkKilled(mission, byYou2, seen, loudShot) + " byYou=" + byYou2 + " seen=" + seen + " loudShot=" + loudShot + " alerted=" + mission.Alerted + " wrong=" + mission.WrongKills);
					Completed(mission);
					return;
				}
				if (!mission.Identified && Looks(_mark, val) && MissionLogic.Inspect(mission, isMark: true) != null)
				{
					_eng.Dirty = true;
					Nat.RemoveBlip(ref _markBlip);
					_markBlip = Nat.BlipEntity("BLIP_STYLE_ENEMY", _mark, mission.Mark);
					Toast("That's him: " + mission.Mark + ".");
					MLog("identified " + mission.Mark + " ped " + _mark + " (markId " + mission.MarkId + ", card name from the bus: " + (_cfg.BindMarkName ? "yes" : "no") + ")");
				}
				if (!mission.Alerted)
				{
					LifeWatch(mission, num, val);
					if (!_lifeBroken.Contains(_mark))
					{
						StepAway(mission, now, val);
					}
				}
				float markToYou = Nat.Dist2D(Nat.Coords(_mark), val);
				float markToSite = Nat.Dist2D(Nat.Coords(_mark), _center);
				if ((why = MissionLogic.Distances(mission, num2, markToYou, markToSite, markSpawned: true, _cfg.Missions)) != null)
				{
					Failed(why);
				}
			}
			else if ((why = MissionLogic.Distances(mission, num2, 0f, 0f, markSpawned: false, _cfg.Missions)) != null)
			{
				Failed(why);
			}
		}
	}

	private void MissionFrame(int now)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!_spawned || !_eng.MissionOpen)
		{
			return;
		}
		int num = Nat.PlayerPed();
		int num2 = 0;
		if (Nat.Shooting(num))
		{
			num2 = num;
		}
		else if (_cfg.AlertOnSideDamage)
		{
			foreach (int item in Nat.YourSide(num))
			{
				if (item != num && Nat.Shooting(item))
				{
					num2 = item;
					break;
				}
			}
		}
		if (num2 != 0 && !Nat.QuietWeapon(Nat.CurrentWeapon(num2)) && !(Nat.Dist2D(Nat.Coords(num2), _center) > _cfg.Missions.LoudM))
		{
			if (_loudAt == 0 || now - _loudAt > 500)
			{
				MLog("loud shot near the camp" + ((num2 == num) ? "" : (" (your crew ped " + num2 + ")")));
			}
			_loudAt = ((now == 0) ? 1 : now);
		}
	}

	private IEnumerable<int> All()
	{
		if (_mark != 0)
		{
			yield return _mark;
		}
		foreach (int decoy in _decoys)
		{
			yield return decoy;
		}
		foreach (int guard in _guards)
		{
			yield return guard;
		}
	}

	private bool Looks(int ped, Vector3 pp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		float num = Nat.Dist(Nat.Coords(ped), pp);
		if (num <= _cfg.Missions.IdNearM)
		{
			return true;
		}
		if (num <= _cfg.Missions.IdAimM)
		{
			return Nat.AimingAt(ped);
		}
		return false;
	}

	private void SiteBlips(MissionPlan m)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Vector3 p = default(Vector3);
		p = new Vector3(m.SX, m.SY, m.SZ);
		_siteArea = Nat.BlipRadius(p, 60f, "Favor: find " + m.Mark);
		_siteBlip = Nat.BlipCoords("BLIP_STYLE_OBJECTIVE", p, "Favor: " + m.Mark + " (" + m.SiteName + ")");
	}

	private void Spawn(MissionPlan m, int me)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		if (_spawned)
		{
			return;
		}
		if (SpawnGate0117(m))
		{
			return;
		}
		_markModel = Nat.Joaat(GangModel(m.Faction));
		if (!Nat.ModelValid(_markModel))
		{
			_markModel = Nat.Joaat("G_M_M_UNIDUSTER_01");
		}
		if (!Nat.ModelReady(_markModel))
		{
			if (++_spawnTry % 40 == 0)
			{
				MLog("waiting on model " + GangModel(m.Faction));
			}
			return;
		}
		_spawnTry = 0;
		int num = RollFor(_eng.Current);
		double num2 = (double)(num % 360) * Math.PI / 180.0;
		bool flag = !string.IsNullOrEmpty(m.LifeKind);
		_center = (Vector3)(flag ? new Vector3(m.SX, m.SY, m.SZ) : Nat.Ground(new Vector3(m.SX + (float)Math.Cos(num2) * 25f, m.SY + (float)Math.Sin(num2) * 25f, m.SZ)));
		MissionTell missionTell = MissionGen.Tell(m.TellId);
		uint num3 = Nat.MarkGroup();
		uint b = Nat.PlayerGroup(me);
		Nat.Relate(num3, b, 3);
		int num4 = m.Decoys + 1;
		int num5 = num % num4;
		HashSet<int> used = new HashSet<int>();
		LifeSite mark = null;
		if (flag)
		{
			LifeSite[] sites = DailyLife.Sites;
			foreach (LifeSite lifeSite in sites)
			{
				if (lifeSite.Id == m.SiteId)
				{
					mark = lifeSite;
					break;
				}
			}
		}
		LifeSite lifeSite2 = (flag ? DailyLife.Companion(m.Town, mark, num + 11) : null);
		string[] array = ((!flag) ? null : new string[1] { missionTell.MarkScenario });
		for (int j = 0; j < num4; j++)
		{
			bool flag2 = j == num5;
			Vector3 val = _center;
			if (flag)
			{
				if (!flag2 && m.LifeKind == "bath" && lifeSite2 != null)
				{
					val = new Vector3(lifeSite2.X, lifeSite2.Y, lifeSite2.Z);
				}
			}
			else
			{
				double num6 = num2 + (double)j * (Math.PI * 2.0 / (double)num4);
				val = Nat.Ground(new Vector3(_center.X + (float)Math.Cos(num6) * 4.5f, _center.Y + (float)Math.Sin(num6) * 4.5f, _center.Z));
			}
			float heading = (float)(num2 * 180.0 / Math.PI + 180.0) % 360f;
			int num7 = Nat.CreatePed(_markModel, val, heading);
			if (num7 == 0)
			{
				continue;
			}
			Nat.SetGroup(num7, num3);
			Nat.BlockEvents(num7, on: true);
			Nat.Accuracy(num7, 25);
			Nat.GiveWeapon(num7, "WEAPON_REVOLVER_CATTLEMAN", 24);
			string text = (flag2 ? missionTell.MarkScenario : missionTell.DecoyScenarios[((!flag2) ? _decoys.Count : 0) % missionTell.DecoyScenarios.Length]);
			if (flag)
			{
				string[] prefer = (flag2 ? array : missionTell.DecoyScenarios);
				if (Nat.DailyLifeOk(num7))
				{
					Nat.SeatLife(num7, val, prefer, used, flag2 ? 18f : 22f, text);
				}
			}
			else
			{
				Nat.Scenario(num7, text);
			}
			Nat.KeepTask(num7);
			if (flag2)
			{
				_mark = num7;
				_home = val;
			}
			else
			{
				_decoys.Add(num7);
			}
		}
		Vector3 val2 = default(Vector3);
		for (int k = 0; k < m.Guards; k++)
		{
			if (flag)
			{
				LifeSite lifeSite3 = lifeSite2 ?? new LifeSite("", "", "cigar", "", _center.X, _center.Y, _center.Z);
				double num8 = num2 + Math.PI / 4.0 + (double)k * (Math.PI * 2.0 / (double)Math.Max(1, m.Guards));
				val2 = new Vector3(lifeSite3.X + (float)Math.Cos(num8) * 3.5f, lifeSite3.Y + (float)Math.Sin(num8) * 3.5f, lifeSite3.Z);
			}
			else
			{
				double num9 = num2 + Math.PI / 4.0 + (double)k * (Math.PI * 2.0 / (double)Math.Max(1, m.Guards));
				val2 = Nat.Ground(new Vector3(_center.X + (float)Math.Cos(num9) * 16f, _center.Y + (float)Math.Sin(num9) * 16f, _center.Z));
			}
			int num10 = Nat.CreatePed(_markModel, val2, (float)(num2 * 180.0 / Math.PI % 360.0));
			if (num10 != 0)
			{
				Nat.SetGroup(num10, num3);
				Nat.BlockEvents(num10, on: true);
				Nat.Accuracy(num10, 30);
				Nat.GiveWeapon(num10, "WEAPON_REPEATER_CARBINE", 60);
				string text2 = (flag ? DailyLife.GuardScenarios[k % DailyLife.GuardScenarios.Length] : MissionGen.GuardScenario);
				if (flag && Nat.DailyLifeOk(num10))
				{
					Nat.SeatLife(num10, val2, DailyLife.GuardScenarios, used, 20f, text2);
				}
				else
				{
					Nat.Scenario(num10, text2);
				}
				Nat.KeepTask(num10);
				_guards.Add(num10);
			}
		}
		Nat.ModelDone(_markModel);
		double num11 = num2 + Math.PI;
		float num12 = ((!flag) ? 35f : ((m.LifeKind == "cigar") ? 16f : 10f));
		Vector3 val3 = default(Vector3);
		val3 = new Vector3(_center.X + (float)Math.Cos(num11) * num12, _center.Y + (float)Math.Sin(num11) * num12, _center.Z);
		_away = (flag ? val3 : Nat.Ground(val3));
		_stepPhase = 0;
		_stepUntil = Environment.TickCount + _cfg.Missions.StepAwayEverySec * 1000 / 2;
		_spawned = _mark != 0;
		_lookedAt.Clear();
		_deadSeen.Clear();
		_loudAt = 0;
		if (m.Identified && _mark != 0)
		{
			_markBlip = Nat.BlipEntity("BLIP_STYLE_ENEMY", _mark, m.Mark);
		}
		MLog("scene up at " + m.SiteName + " " + _center.X.ToString("0") + "," + _center.Y.ToString("0") + ": mark " + m.Mark + " (" + GangModel(m.Faction) + ") + " + _decoys.Count + " look-alikes + " + _guards.Count + " guards, tell " + m.TellId + (flag ? (", daily life " + m.LifeKind) : "") + "; mark ped " + _mark + ", contract name " + m.Mark + ", name bus Favors.v1.MarkNameOf " + (_cfg.BindMarkName ? "published" : "off"));
		if (!_spawned)
		{
			SpawnFailed0117(m);
		}
	}

	private void LifeWatch(MissionPlan m, int me, Vector3 pp)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(m.LifeKind) || m.Alerted)
		{
			return;
		}
		bool flag = Nat.WeaponDrawn(me);
		foreach (int item in All())
		{
			if (_lifeBroken.Contains(item) || !Nat.Exists(item))
			{
				continue;
			}
			if (!Nat.DailyLifeOk(item))
			{
				_lifeBroken.Add(item);
				continue;
			}
			bool flag2 = Nat.Dist(Nat.Coords(item), pp) <= 4f;
			if (DailyLife.MustLeave(Nat.InCombat(item) || Nat.InCombatWith(item, me), Nat.AimingAt(item), flag2 && flag))
			{
				Nat.StopScenario(item);
				_lifeBroken.Add(item);
				MLog(((item == _mark) ? m.Mark : "a man") + " left his daily-life scene (combat / aim / hold-up)");
			}
		}
	}

	private void StepAway(MissionPlan m, int now, Vector3 pp)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (_mark == 0 || Nat.Held(_mark) || _lifeBroken.Contains(_mark))
		{
			return;
		}
		Vector3 val = Nat.Coords(_mark);
		switch (_stepPhase)
		{
		case 0:
			if (now - _stepUntil >= 0)
			{
				Nat.WalkTo(_mark, _away);
				Nat.KeepTask(_mark);
				_stepPhase = 1;
				_stepUntil = now + 40000;
				MLog(m.Mark + " walks off alone");
				if (m.Identified && Nat.Dist2D(pp, val) < 160f)
				{
					Toast(m.Mark + " is walking off on his own. Now's your chance.");
				}
			}
			break;
		case 1:
			if (Nat.Dist2D(val, _away) <= 2.5f || now - _stepUntil >= 0)
			{
				Nat.Scenario(_mark, MissionGen.Tell(m.TellId).MarkScenario);
				Nat.KeepTask(_mark);
				_stepPhase = 2;
				_stepUntil = now + _cfg.Missions.StepAwaySec * 1000;
			}
			break;
		case 2:
			if (now - _stepUntil >= 0)
			{
				Nat.WalkTo(_mark, _home);
				Nat.KeepTask(_mark);
				_stepPhase = 3;
				_stepUntil = now + 40000;
				MLog(m.Mark + " heads back to his men");
			}
			break;
		default:
			if (Nat.Dist2D(val, _home) <= 2.5f || now - _stepUntil >= 0)
			{
				Nat.Scenario(_mark, MissionGen.Tell(m.TellId).MarkScenario);
				Nat.KeepTask(_mark);
				_stepPhase = 0;
				_stepUntil = now + _cfg.Missions.StepAwayEverySec * 1000;
			}
			break;
		}
	}

	private void Alerted(MissionPlan m, int me, string why)
	{
		string text = MissionLogic.Alert(m, why);
		if (text != null)
		{
			MLog(text);
			Toast("They've made you. " + (m.Identified ? m.Mark : "Their man") + " is running.");
			OnAlert(m, me);
		}
	}

	private void OnAlert(MissionPlan m, int me)
	{
		_eng.Dirty = true;
		Nat.Relate(Nat.MarkGroup(), Nat.PlayerGroup(me), 5);
		foreach (int item in All())
		{
			if (!Nat.Exists(item) || Nat.IsDead(item))
			{
				continue;
			}
			if (_cfg.AlertOnSideDamage)
			{
				Nat.BlockEvents(item, on: false);
			}
			if (Nat.Held(item) || Nat.Ragdoll(item))
			{
				_pendingReact.Add(item);
				continue;
			}
			if (Nat.DailyLifeOk(item))
			{
				Nat.StopScenario(item);
			}
			_lifeBroken.Add(item);
			if (!_cfg.AlertOnSideDamage)
			{
				Nat.BlockEvents(item, on: false);
			}
			if (item == _mark)
			{
				Nat.Flee(item, me, 400f);
			}
			else
			{
				Nat.Combat(item, me);
			}
			_pendingReact.Remove(item);
		}
		if (_markBlip == 0 && _mark != 0)
		{
			_markBlip = Nat.BlipEntity("BLIP_STYLE_ENEMY", _mark, m.Mark);
		}
	}

	private void Completed(MissionPlan m)
	{
		MissionReward missionReward = MissionLogic.Reward(m, _cfg.Missions);
		bool flag = Nat.AddCash(missionReward.Cents);
		ResolveResult resolveResult = _eng.CompleteMission(missionReward);
		MLog("done " + m.Outcome + ": paid " + missionReward.Line + " cash=" + (flag ? "ok" : "FAILED") + " -> " + (resolveResult.Ok ? resolveResult.Outcome : resolveResult.Chronicle) + " | " + string.Join("; ", resolveResult.AppliedNotes));
		Toast((m.Quiet ? "Clean. " : "Done. ") + "Paid " + missionReward.Line + ".");
		_eng.Save(rotate: true);
		_nextOverlayBuild = 0;
		EndScene("done");
	}

	private void Failed(string why)
	{
		MissionPlan mission = _eng.Mission;
		ResolveResult resolveResult = _eng.FailMission(why);
		MLog("failed: " + (mission?.Outcome ?? why) + " -> " + (resolveResult.Ok ? resolveResult.Outcome : resolveResult.Chronicle));
		Toast("Favor failed: " + (mission?.Outcome ?? why) + ".");
		_eng.Save(rotate: true);
		_nextOverlayBuild = 0;
		EndScene("failed");
	}

	// 0.1.17 (Mike Q14: cigar favour spawned 380 army men in a minute). The mark failed to spawn and Spawn() retried every
	// tick, leaving its look-alikes and guards behind each time. Now: wait 4 s between tries, delete every man a failed try
	// made, and after 3 failed tries drop the favour with a message. Kill switch: Favors.ini SpawnRetryCap=false.
	private int _spawnFails0117;
	private int _spawnRetryAt0117;
	private string _spawnFavor0117;

	private bool SpawnGate0117(MissionPlan m)
	{
		if (!_cfg.SpawnRetryCap)
		{
			return false;
		}
		string id = m?.FavorId ?? "";
		if (id != _spawnFavor0117)
		{
			_spawnFavor0117 = id;
			_spawnFails0117 = 0;
			_spawnRetryAt0117 = 0;
		}
		if (_spawnFails0117 >= 3)
		{
			MLog("[SPAWNCAP] mark failed to spawn 3 times - favour dropped");
			_spawnFails0117 = 0;
			Failed("the mark never showed up");
			return true;
		}
		return Environment.TickCount < _spawnRetryAt0117;
	}

	private void SpawnFailed0117(MissionPlan m)
	{
		if (!_cfg.SpawnRetryCap)
		{
			MLog("mark failed to spawn - will try again");
			Despawn();
			return;
		}
		int made = 0;
		foreach (int item in All())
		{
			if (item != 0 && Nat.Exists(item))
			{
				Nat.Let(item, deleteIfAlive: true);
				made++;
			}
		}
		Nat.RemoveBlip(ref _markBlip);
		_mark = 0;
		_decoys.Clear();
		_guards.Clear();
		_lifeBroken.Clear();
		_spawned = false;
		_arrivedSaid = false;
		_spawnFails0117++;
		_spawnRetryAt0117 = Environment.TickCount + 4000;
		MLog("[SPAWNCAP] mark failed to spawn (try " + _spawnFails0117 + "/3) - deleted " + made + " men from this try, next try in 4 s");
	}

	private void Despawn()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 b = Nat.Coords(Nat.PlayerPed());
		foreach (int item in All())
		{
			if (Nat.Exists(item) && !Nat.IsDead(item))
			{
				Nat.BlockEvents(item, on: false);
			}
			bool flag = Nat.Dist(Nat.Coords(item), b) > 120f;
			if (_cfg.DeleteLeftovers && !flag && Nat.Exists(item) && !Nat.IsDead(item))
			{
				if (!_leftovers.Contains(item))
				{
					_leftovers.Add(item);
				}
			}
			else
			{
				Nat.Let(item, flag);
			}
		}
		Nat.RemoveBlip(ref _markBlip);
		_mark = 0;
		_decoys.Clear();
		_guards.Clear();
		_lifeBroken.Clear();
		_spawned = false;
		_arrivedSaid = false;
	}

	private void LeftoverTick()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_leftovers.Count == 0)
		{
			return;
		}
		Vector3 b = Nat.Coords(Nat.PlayerPed());
		for (int num = _leftovers.Count - 1; num >= 0; num--)
		{
			int num2 = _leftovers[num];
			if (!Nat.Exists(num2))
			{
				_leftovers.RemoveAt(num);
			}
			else if (Nat.IsDead(num2))
			{
				Nat.Let(num2, deleteIfAlive: false);
				_leftovers.RemoveAt(num);
			}
			else if (!_cfg.DeleteLeftovers)
			{
				Nat.Let(num2, deleteIfAlive: false);
				_leftovers.RemoveAt(num);
			}
			else if (!Nat.Held(num2) && !Nat.Attached(num2))
			{
				float num3 = Nat.Dist(Nat.Coords(num2), b);
				bool flag = !Nat.OnScreen(num2);
				if (SceneRules.Leftover(switchOn: true, exists: true, dead: false, heldOrCarried: false, num3, !flag, _cfg.LeftoverFarM) == LeftoverAct.Delete)
				{
					Nat.Delete(num2);
					_leftovers.RemoveAt(num);
					MLog("leftover scene man ped " + num2 + " deleted (" + ((num3 > _cfg.LeftoverFarM) ? "far " : "out of sight ") + num3.ToString("0") + " m)");
				}
			}
		}
	}

	private void EndScene(string why)
	{
		if (_spawned || _blipsTried)
		{
			MLog("scene closed (" + why + ")");
		}
		Despawn();
		Nat.RemoveBlip(ref _siteBlip);
		Nat.RemoveBlip(ref _siteArea);
		_blipsTried = false;
	}

	private bool GiverWanted()
	{
		FavorInstance current = _eng.Current;
		if (current != null && (current.State == FavorState.Offered || current.State == FavorState.Active) && MissionGen.Supports(current.DefId) && !_eng.MissionOpen)
		{
			return !_eng.CrewHolds;
		}
		return false;
	}

	private void GiverTick()
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		FavorInstance current = _eng.Current;
		if (!GiverWanted())
		{
			GiverClear(all: false);
			return;
		}
		if (_giverFor != current.Id)
		{
			GiverClear(all: true);
			_giverFor = current.Id;
			_giverGone = false;
			_giverMarkLogged014 = false;
			_giverNearHint014 = false;
		}
		EnsureRoster();
		MissionPlan missionPlan = _eng.PreviewMission(RollFor(current));
		if (missionPlan == null)
		{
			return;
		}
		Vector3 val = default(Vector3);
		val = new Vector3(missionPlan.GX, missionPlan.GY, missionPlan.GZ);
		bool markIt = !_cfg.MarkOnlyWhenAccepted || current.State == FavorState.Active;
		if (!markIt && _giverBlip != 0)
		{
			Nat.RemoveBlip(ref _giverBlip);
		}
		if (!markIt && !_giverMarkLogged014)
		{
			_giverMarkLogged014 = true;
			MLog("giver " + missionPlan.Giver + " waits in " + current.Town + " for " + current.Title + " - no map marker until you accept (MarkOnlyWhenAccepted)");
		}
		if (markIt && _giverBlip == 0)
		{
			_giverBlip = Nat.BlipCoords("BLIP_STYLE_OBJECTIVE", val, "Favor: " + missionPlan.Giver + " (" + current.Title + ")");
			MLog("giver " + missionPlan.Giver + " (" + missionPlan.GiverRole + ") waits in " + current.Town + " for " + current.Title);
		}
		float num = Nat.Dist2D(Nat.Coords(Nat.PlayerPed()), val);
		if (!markIt && !_giverNearHint014 && _giver != 0 && num <= 30f)
		{
			_giverNearHint014 = true;
			Toast(missionPlan.Giver + " (" + (missionPlan.GiverRole ?? "a local") + ") is here and wants a word about " + current.Title + ". Walk up and press Enter.");
		}
		if (_giver != 0 && Nat.Exists(_giver) && Nat.IsDead(_giver))
		{
			MLog("giver " + missionPlan.Giver + " is dead - the favor stays on Ctrl+F7 only");
			Nat.Let(_giver, deleteIfAlive: false);
			_giver = 0;
			_giverGone = true;
		}
		else
		{
			if (_giverGone)
			{
				return;
			}
			if (_giver == 0 && num <= _cfg.Missions.GiverSpawnM)
			{
				if (_giverModel == 0)
				{
					_giverModel = Nat.Joaat("A_M_M_VALTOWNFOLK_01");
				}
				if (Nat.ModelReady(_giverModel))
				{
					Vector3 at = Nat.Ground(new Vector3(val.X + 3f, val.Y + 2f, val.Z));
					_giver = Nat.CreatePed(_giverModel, at, 0f);
					Nat.ModelDone(_giverModel);
					if (_giver != 0)
					{
						Nat.BlockEvents(_giver, on: true);
						Nat.Scenario(_giver, "WORLD_HUMAN_SMOKE");
						Nat.KeepTask(_giver);
						MLog("giver spawned at " + at.X.ToString("0") + "," + at.Y.ToString("0"));
					}
				}
			}
			else if (_giver != 0 && num > _cfg.Missions.GiverSpawnM + 80f)
			{
				Nat.Let(_giver, deleteIfAlive: true);
				_giver = 0;
			}
		}
	}

	private void GiverClear(bool all)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (_giver != 0)
		{
			Vector3 b = Nat.Coords(Nat.PlayerPed());
			if (Nat.Exists(_giver) && !Nat.IsDead(_giver))
			{
				Nat.BlockEvents(_giver, on: false);
			}
			Nat.Let(_giver, Nat.Dist(Nat.Coords(_giver), b) > 60f);
			_giver = 0;
		}
		Nat.RemoveBlip(ref _giverBlip);
		if (all)
		{
			_giverFor = null;
		}
	}

	private bool GiverNear()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (_giver == 0 || !Nat.Exists(_giver) || Nat.IsDead(_giver) || !GiverWanted())
		{
			return false;
		}
		int num = Nat.PlayerPed();
		if (Nat.IsOnFoot(num))
		{
			return Nat.Dist(Nat.Coords(num), Nat.Coords(_giver)) <= _cfg.Missions.GiverTalkM;
		}
		return false;
	}

	private void MissionShutdown()
	{
		try
		{
			EndScene("script stopped");
		}
		catch
		{
		}
		try
		{
			GiverClear(all: true);
		}
		catch
		{
		}
	}

	private void TbHookInstall()
	{
		try
		{
			string path = Path.Combine(_dir, "Favors.ini");
			bool flag = false;
			if (File.Exists(path))
			{
				string[] array = File.ReadAllLines(path);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					int num = text.IndexOf(';');
					if (num >= 0)
					{
						text = text.Substring(0, num).Trim();
					}
					if (text.StartsWith("["))
					{
						flag = text.Equals("[TestBenchHook]", StringComparison.OrdinalIgnoreCase);
						continue;
					}
					int num2 = text.IndexOf('=');
					if (flag && num2 > 0 && text.Substring(0, num2).Trim().Equals("Enabled", StringComparison.OrdinalIgnoreCase))
					{
						string text2 = text.Substring(num2 + 1).Trim().ToLowerInvariant();
						int tbOn;
						switch (text2)
						{
						default:
							tbOn = ((!(text2 == "off")) ? 1 : 0);
							break;
						case "false":
						case "0":
						case "no":
							tbOn = 0;
							break;
						}
						_tbOn = (byte)tbOn != 0;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[TESTBENCH-HOOK] ini: " + ex.Message);
		}
		if (!_tbOn)
		{
			Log.Info("[TESTBENCH-HOOK] off (Favors.ini [TestBenchHook] Enabled=false)");
			return;
		}
		try
		{
			AppDomain.CurrentDomain.SetData("Favors.v1.TestBenchHook", new Func<string, string, string>(TbHook));
			Log.Info("[TESTBENCH-HOOK] bus Favors.v1.TestBenchHook up");
		}
		catch (Exception ex2)
		{
			Log.Error("[TESTBENCH-HOOK] bus: " + ex2.Message);
		}
	}

	private string TbHook(string cmd, string arg)
	{
		try
		{
			string text = (cmd ?? "").Trim().ToLowerInvariant();
			Log.Info("[TESTBENCH-HOOK] " + text);
			if (!_cfg.Enabled)
			{
				return "Favors is off (Favors.ini Enabled=false).";
			}
			switch (text)
			{
			case "force":
				if (_eng.Current != null)
				{
					return "Favors already has an open favor: " + _eng.Current.Title + " (" + _eng.Current.State.ToString() + ") - finish or drop it first.";
				}
				_tbForce = true;
				return "Favors: forcing an offer (like Ctrl+Alt+F7) - watch for '<giver> in <town> wants a word' and a map mark.";
			case "daily":
			{
				FavorInstance current = _eng.Current;
				if (current == null)
				{
					return "No open favor - use 'A favor plays live near you' first.";
				}
				if (!_cfg.Missions.TargetsDailyLife)
				{
					return "Daily life is off (Favors.ini TargetsDailyLife=false).";
				}
				int num = ((_eng.ClockHour < 0) ? 12 : _eng.ClockHour);
				int roll = RollFor(current);
				StringBuilder stringBuilder = new StringBuilder("Mark in " + current.Town + ": ");
				for (int i = 0; i < 4; i++)
				{
					int hour = (num + i * 6) % 24;
					LifeSite lifeSite = DailyLife.Pick(current.Town, roll, hour);
					stringBuilder.Append(((i == 0) ? "now " : ("+" + i * 6 + "h ")) + hour.ToString("00") + ":00 " + ((lifeSite == null) ? "camp / road" : (lifeSite.Name + " (" + lifeSite.Kind + ")")) + ((i < 3) ? "; " : ""));
				}
				return stringBuilder.ToString();
			}
			case "markwho":
				return MarkWho();
			default:
				return "Favors test hook: unknown command " + text;
			}
		}
		catch (Exception ex)
		{
			Log.Error("[TESTBENCH-HOOK] " + cmd + ": " + ex.Message);
			return "Favors test hook failed: " + ex.Message;
		}
	}

	private string MarkWho()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		FavorInstance current = _eng.Current;
		MissionPlan mission = _eng.Mission;
		if (current == null || mission == null || mission.FavorId != current.Id)
		{
			return "markwho: no open job with a named mark - use 'A favor plays live near you' first, then take it in person.";
		}
		string text = MarkNameLogic.Status(_eng.Roster, mission.MarkId, mission.Mark);
		string text2 = "no mark ped (scene not up)";
		if (_mark != 0)
		{
			text2 = (Nat.Exists(_mark) ? ("mark ped " + _mark + (Nat.IsDead(_mark) ? " DEAD" : " alive") + ", " + Nat.Dist2D(Nat.Coords(_mark), Nat.Coords(Nat.PlayerPed())).ToString("0") + " m from you") : ("mark ped " + _mark + " gone"));
		}
		string text3 = ((_mark == 0) ? "-" : (MarkNameOfPed(_mark) ?? "null"));
		string why;
		bool flag = MarkNameLogic.ShouldDrop(mission, current.State, _spawned, text, _cfg.DropIfRosterDead, _cfg.SpawnBoundPed, out why);
		return "markwho: '" + current.Title + "' (" + current.State.ToString() + "/" + mission.Stage.ToString() + ") contract name '" + mission.Mark + "' (" + (mission.MarkSource ?? "?") + " id " + mission.MarkId + "), roster says " + text + "; " + text2 + "; Favors.v1.MarkNameOf(mark ped) = " + text3 + (_cfg.BindMarkName ? "" : " [BindMarkName=false]") + "; stale-job check would " + (flag ? ("DROP it (" + why + ")") : "keep it") + " [DropIfRosterDead=" + _cfg.DropIfRosterDead + ", SpawnBoundPed=" + _cfg.SpawnBoundPed + "]. Nemesis 2.39 draws the card name from that bus.";
	}

	private void TbHookTick()
	{
		if (!_tbForce)
		{
			return;
		}
		_tbForce = false;
		WorldSnap worldSnap = SafeSnap();
		int roll = worldSnap.Day * 17 + _eng.OffersMade;
		if (_eng.Consider(worldSnap, roll, force: true))
		{
			EnsureRoster();
			MissionPlan missionPlan = (_cfg.Missions.Enabled ? _eng.PreviewMission(RollFor(_eng.Current)) : null);
			Toast((missionPlan != null) ? (missionPlan.Giver + " in " + worldSnap.Town + " wants a word: " + _eng.Current.Title + (_cfg.MarkOnlyWhenAccepted ? " - he is somewhere in town (" + (missionPlan.GiverRole ?? "a local") + "); walk up to him and press Enter to hear him out" + (F2Hosts015() ? ", or answer it in F2 > Leads" : "") : " (marked on your map)")) : ("Offered: " + _eng.Current.Title + " in " + _eng.Current.Town));
			Log.Info("[FAVOR] offered (TestBench) " + _eng.Current.Title + " in " + worldSnap.Town + " vs " + _eng.Current.Faction + OfferTail(missionPlan));
			if (_page == 0)
			{
				_page = 2;
			}
			_nextOverlayBuild = 0;
			_eng.Save(rotate: true);
		}
		else
		{
			Toast("Could not force a favor (one already open, or no match).");
		}
	}
}
