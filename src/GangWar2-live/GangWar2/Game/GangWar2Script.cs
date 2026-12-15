// GangWar v2 2.0.0 - declare war (news + timer), multi-squad assaults on a marked rival camp, surrender terms when the
// enemy's strength is low: tribute (daily cash), territory (Nemesis turf shifts to you), or the boss's head (Outfit
// "bringin" mission). Menu only; one assault at a time; never runs together with a GangWar v1 assault.
// Crew are tasked only when Wounds says "awake"; dead/downed are left alone. Every tick in try/catch, no per-frame scans.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GangWar2.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace GangWar2.Game;

public sealed class GangWar2Script : Script
{
	public const string ModVersion = "2.0.0";
	private W2Config _c; private W2State _s; private SaveStore _store; private KeyCombo _key; private readonly Menu _menu = new Menu(); private readonly List<Action> _acts = new List<Action>();
	private int _next, _nextSave, _lastDay; private bool _dirty;
	// assault
	private sealed class Man { public int Ped, Squad; public bool AtApproach, Converged; }
	private War _aWar; private Vector3 _aAt; private readonly List<Man> _men = new List<Man>(); private List<(float x, float y)> _app; private int _aStart, _aQuiet, _aMenStart; private bool _aAlly, _aConverged;
	private readonly Dictionary<string, Vector3> _spots = new Dictionary<string, Vector3>
	{
		["heartlands"] = new Vector3(-324.63f, 803.98f, 117.88f), ["scarlett_meadows"] = new Vector3(1328.17f, -1293.22f, 77.02f), ["bayou_nwa"] = new Vector3(2824.86f, -1319.7f, 46.75f), ["roanoke"] = new Vector3(2932.45f, 1302.07f, 44.48f),
		["big_valley"] = new Vector3(-1789.69f, -387.86f, 160.33f), ["great_plains"] = new Vector3(-785.28f, -1323.79f, 44.88f), ["cholla_springs"] = new Vector3(-3687.33f, -2622.47f, -13.43f), ["gaptooth_ridge"] = new Vector3(-5485.73f, -2938.13f, -0.39f),
	};

	public GangWar2Script()
	{
		string dir = Log.ResolveDir(this, out string how);
		Log.FilePath = Path.Combine(dir, "GangWar2.log"); Log.Reset();
		_c = W2Config.From(Ini.Load(Path.Combine(dir, "GangWar2.ini"))); Log.Debug = _c.DebugLog;
		Log.Info("---- GangWar2 " + ModVersion + " start (dir from " + how + ")");
		foreach (var p in _c.Problems) Log.Info("INI " + p);
		_store = new SaveStore(Path.Combine(dir, "GangWar2.save.json"), W2State.Format);
		var d = _store.Load(); try { _s = d == null ? new W2State { Seed = Rng.NewSeed(DateTime.Now) } : W2State.FromData(d); } catch (Exception ex) { Log.Error("state: " + ex.Message); _s = new W2State { Seed = Rng.NewSeed(DateTime.Now) }; }
		Log.Info("LOAD " + _store.LoadSource + (_store.Problems.Count > 0 ? " (" + string.Join("; ", _store.Problems) + ")" : "") + " wars running " + _s.Running.Count());
		_key = new KeyCombo(_c.MenuKey);
		Bus.Set("GangWar2.v1.Version", "gangwar2 " + ModVersion);
		Bus.Set("GangWar2.v1.AtWar", (Func<string, bool>)(g => { try { return _s.Running.Any(w => w.Gang == g); } catch { return false; } }));
		Bus.Set("GangWar2.v1.Query", (Func<string, string>)(w => { try { return w == "wars" ? string.Join("\n", _s.Running.Select(x => "W|" + x.Gang + "|" + x.Strength + "|" + x.EndDay)) : w == "assault" ? (_aWar == null ? "off" : "on;gang=" + _aWar.Gang + ";men=" + _men.Count) : null; } catch { return null; } }));
		Tick += OnTick;
		Aborted += (s, e) => { try { foreach (var k in new[] { "GangWar2.v1.Version", "GangWar2.v1.AtWar", "GangWar2.v1.Query" }) Bus.Set(k, null); if (_dirty) Save(true); Log.Flush(); } catch { } };
		Log.Info("ready. Menu=" + _key.Text + " | Outfit " + (Bus.Has("OutfitMod.v1.IsMember") ? "up" : "absent") + ", Nemesis turf " + (Bus.Has("NemesisMod.v1.Turf.Rows") ? "up" : "absent") + ", ParleyAlly " + (Bus.Has("ParleyAlly.v1.UseAssault") ? "up" : "absent") + ", AddCampCash hook " + (Bus.Has("OutfitMod.v1.AddCampCash") ? "up" : "absent (wallet)"));
	}

	private void Save(bool rotate) { if (_store.Write(SaveStore.Wrap(W2State.Format, W2State.Version, _s.ToData()), rotate)) _dirty = false; else Log.Error("SAVE failed: " + _store.LastError); }
	private void OnTick(object s, EventArgs e) { try { Body(); } catch (Exception ex) { Log.Error("tick: " + ex); } }

	private void Body()
	{
		int now = Environment.TickCount;
		if (_key.Pressed()) { if (_menu.Open) _menu.Close(); else if (!Me.OtherMenuOpen()) Open(); }
		if (_menu.Open) { int i = _menu.Poll(); if (i >= 0 && i < _acts.Count) { try { _acts[i](); } catch (Exception ex) { Log.Error("menu: " + ex.Message); } } _menu.Draw(); }
		if (_c.Enabled && (_next == 0 || unchecked(now - _next) >= 0)) { _next = now + 2000; try { Work(now); } catch (Exception ex) { Log.Error("work: " + ex.Message); } }
		if (_dirty && (_nextSave == 0 || unchecked(now - _nextSave) >= 0)) { _nextSave = now + 10000; Save(false); }
		Screen.DrawSay();
	}

	private List<TurfRow> Rows() { var f = Bus.Get<Func<string>>("NemesisMod.v1.Turf.Rows"); try { return Turf.Parse(f?.Invoke()); } catch { return new List<TurfRow>(); } }

	private void Work(int now)
	{
		int day = Me.GameDay();
		if (day != _lastDay)
		{
			_lastDay = day;
			foreach (var ev in _s.DayTick(_c, day)) { _dirty = true; Log.Info("WAR " + ev); string g = ev.Substring(8); Bus.Toast("War over", "The war with the " + _c.NameOf(g) + " burned out. Nobody won."); Bus.Note("", "WAR", "The war with the " + _c.NameOf(g) + " burned out."); }
			foreach (var w in _s.Paying.ToList()) PayTribute(w, day);
		}
		foreach (var w in _s.Paying.ToList()) Territory(w);
		if (_aWar != null) AssaultTick(now);
	}

	private void PayTribute(War w, int day)
	{
		int cents = _s.TributeDue(_c, w, day); if (cents <= 0) return;
		_dirty = true;
		var add = Bus.Get<Func<int, int>>("OutfitMod.v1.AddCampCash");
		string where;
		if (add != null) { int got = 0; try { got = add(cents); } catch (Exception ex) { Log.Error("AddCampCash: " + ex.Message); } where = got > 0 ? "camp chest" : "chest refused"; if (got > 0) w.TributePaidCents += got; else w.TributeOwedCents += cents; }
		else if (_c.TributeToWallet) { try { MONEY._MONEY_INCREMENT_CASH_BALANCE(cents, unchecked((uint)MISC.GET_HASH_KEY("ADD_REASON_DEFAULT"))); w.TributePaidCents += cents; where = "your wallet"; } catch (Exception ex) { w.TributeOwedCents += cents; where = "wallet failed: " + ex.Message; } }
		else { w.TributeOwedCents += cents; where = "owed (no chest hook, TributeToWallet=false)"; }
		Log.Info("TRIBUTE " + w.Gang + " " + Kit.Money(cents) + " -> " + where + ", days left " + w.TributeLeft);
		Bus.Toast("Tribute", "The " + _c.NameOf(w.Gang) + " paid " + Kit.Money(cents) + " (" + where + ").");
	}

	private void Territory(War w)
	{
		if (w.Term != "territory" || w.TerritoryLeft <= 0) return;
		var shift = Bus.Get<Action<string, int, string>>("NemesisMod.v1.Turf.Shift");
		if (shift == null) return; // waits until Nemesis is up
		var their = Rows().Where(r => r.TopRival == w.Gang).ToList();
		if (their.Count == 0) { Log.Info("TERRITORY " + w.Gang + " holds no district any more - " + w.TerritoryLeft + " points dropped"); w.TerritoryLeft = 0; _dirty = true; return; }
		int step = _s.TerritoryStep(_c, w);
		var r = their.OrderByDescending(x => x.RivalHold).First();
		try { shift(r.Key, step, "GangWar2 surrender of the " + _c.NameOf(w.Gang)); } catch (Exception ex) { Log.Error("Turf.Shift: " + ex.Message); }
		_dirty = true; Log.Info("TERRITORY " + w.Gang + " cedes " + step + " in " + r.Key + " (" + r.Town + "), left " + w.TerritoryLeft);
	}

	// ======================= menu =======================
	private void Open()
	{
		var items = new List<string>(); var en = new List<bool>(); _acts.Clear(); int day = Me.GameDay();
		void Add(string t, bool on, Action a) { items.Add(t); en.Add(on); _acts.Add(a ?? (() => { })); }
		if (!_c.Enabled) Add("GangWar v2 is off (Enabled=false)", false, null);
		var rows = Rows();
		foreach (var w in _s.Running.ToList())
		{
			Add("WAR: " + _c.NameOf(w.Gang) + " - strength " + w.Strength + " (surrender at " + _c.SurrenderAt + "), ends day " + w.EndDay + ", " + w.Wins + "/" + w.Assaults + " assaults won", false, null);
			Add("  Assault their camp (mark it on the map)", _aWar == null, () => StartAssault(w));
			if (_s.CanOffer(_c, w, day))
				foreach (var t in new[] { "tribute", "territory", "head" }) { string term = t; Add("  Offer terms: " + (t == "head" ? "the boss's head" : t) + " (" + _s.AcceptChance(_c, w, t) + "%)", true, () => Offer(w, term)); }
			Add("  Call off the war", true, () => { Say(_s.CallOff(_c, w.Gang, day)); _dirty = true; _menu.Close(); });
		}
		foreach (var w in _s.Paying) Add("PAYING: " + _c.NameOf(w.Gang) + " - " + (w.Term == "tribute" ? w.TributeLeft + " days of tribute left, paid " + Kit.Money((int)w.TributePaidCents) : w.TerritoryLeft + " turf points still to cede"), false, null);
		var ally = Bus.Call<string>("ParleyAlly.v1.Query", d => ((Func<string, string>)d)("pact"), "");
		string allyGang = string.IsNullOrEmpty(ally) ? "" : ally.Split('|')[0];
		foreach (var g in _c.GangList())
		{
			if (_s.Running.Any(w => w.Gang == g.id)) continue;
			var held = rows.Where(r => r.TopRival == g.id).ToList();
			int avg = held.Count > 0 ? (int)held.Average(r => r.RivalHold) : 0;
			string gid = g.id;
			Add("Declare war on the " + g.name + (held.Count > 0 ? " (top in " + held.Count + " districts, hold " + avg + ")" : ""), allyGang != gid, () => Declare(gid, avg, allyGang == gid));
		}
		_menu.Show("GANG WAR", items, en);
	}

	private void Say(string r) { Screen.Say(r.StartsWith("ok:") || r.StartsWith("no:") ? r.Substring(3) : r, 8000); }

	private void Declare(string gang, int avg, bool ally)
	{
		string r = _s.Declare(_c, gang, Me.GameDay(), avg, ally);
		Log.Info("DECLARE " + gang + " -> " + r); Say(r); _menu.Close();
		if (!r.StartsWith("ok:")) return;
		_dirty = true; Save(true);
		Bus.Note("", "WAR", "Mike's gang declared war on the " + _c.NameOf(gang) + ".");
		Bus.Toast("War declared", "Word is out: you've declared war on the " + _c.NameOf(gang) + ". " + _c.WarDays + " days.");
		Bus.Call<string>("Heat.v1.AddGrudge", d => ((Func<string, int, string, string>)d)(gang, 15, "war declared"), "");
	}

	private void Offer(War w, string term)
	{
		string r = _s.Offer(_c, w, term, Me.GameDay(), out string trace);
		Log.Info("TERMS " + w.Gang + " " + term + ": " + trace + " -> " + r); _dirty = true; Save(true); _menu.Close();
		Screen.Say((r.Length > 3 ? r.Substring(3) : r) + "  [" + trace + "]", 9000);
		if (!r.StartsWith("ok:")) return;
		Bus.Note("", "WAR", "The " + _c.NameOf(w.Gang) + " surrendered (" + term + ").");
		if (term == "head")
		{
			var row = Rows().Where(x => x.TopRival == w.Gang).OrderByDescending(x => x.RivalHold).FirstOrDefault();
			Vector3 at = row != null && _spots.TryGetValue(row.Key, out Vector3 v) ? v : Me.Pos(Me.Ped);
			string m = Bus.Call<string>("OutfitMod.v1.StageMission", d => ((Func<string, string, float, float, float, string, string>)d)("bringin", w.Gang, at.X, at.Y, at.Z, "GangWar2 surrender"), "no:Outfit absent");
			Log.Info("HEAD " + w.Gang + " -> Outfit StageMission bringin: " + m);
			if (!m.StartsWith("queued")) Screen.Say("They gave up their boss, but Outfit could not stage the bring-in (" + m + "). Logged.", 9000);
		}
	}

	// ======================= multi-squad assault =======================
	private void StartAssault(War w)
	{
		_menu.Close();
		if (_aWar != null) { Screen.Say("One assault at a time."); return; }
		var v1 = Bus.Call<string>("GangWar.v1.Query", d => ((Func<string, string>)d)("assault"), "off");
		if (v1 != null && v1.StartsWith("on")) { Screen.Say("A GangWar v1 assault is already running."); return; }
		if (!Me.Waypoint(out Vector3 at)) { Screen.Say("Mark their camp on the map first (waypoint)."); return; }
		try { unsafe { float g = 0; if (MISC.GET_GROUND_Z_FOR_3D_COORD(at.X, at.Y, 1000f, &g, false)) at = new Vector3(at.X, at.Y, g); } } catch { }
		if (!_c.DirectAssault) { Screen.Say("DirectAssault=false and Outfit has no assault hook yet."); return; }
		var isMember = Bus.Get<Func<int, bool>>("OutfitMod.v1.IsMember"); if (isMember == null) { Screen.Say("Outfit is not loaded - no crew."); return; }
		var isCaptive = Bus.Get<Func<int, bool>>("OutfitMod.v1.IsCaptive");
		int me = Me.Ped; var mp = Me.Pos(me);
		var cands = new List<(int ped, float d)>();
		foreach (var p in World.GetAllPeds())
		{
			int h = p.Handle; if (h == 0 || h == me) continue;
			bool m = false; try { m = isMember(h); } catch { } if (!m) continue;
			bool cap = false; try { cap = isCaptive != null && isCaptive(h); } catch { } if (cap || !Bus.Awake(h)) continue;
			float dd = Me.Dist(Me.Pos(h), mp); if (dd <= _c.CrewPickRadiusM) cands.Add((h, dd));
		}
		var men = cands.OrderBy(x => x.d).Take(_c.AssaultMaxMen).Select(x => x.ped).ToList();
		if (men.Count == 0) { Screen.Say("No awake crew within " + (int)_c.CrewPickRadiusM + " m."); return; }
		var sq = Squads.Split(men, _c.MaxSquads, _c.MinMenPerSquad);
		_app = Squads.Approaches(at.X, at.Y, mp.X, mp.Y, sq.Count, _c.ApproachM);
		_men.Clear();
		for (int s = 0; s < sq.Count; s++) foreach (var h in sq[s]) _men.Add(new Man { Ped = h, Squad = s });
		_aWar = w; _aAt = at; _aStart = Environment.TickCount; _aQuiet = 0; _aConverged = false; _aMenStart = _men.Count;
		string ally = Bus.Call<string>("ParleyAlly.v1.UseAssault", d => ((Func<string, string>)d)(w.Gang), "");
		_aAlly = !string.IsNullOrEmpty(ally);
		foreach (var m in _men)
		{
			var a = _app[m.Squad]; float z = at.Z;
			try { unsafe { float g = 0; if (MISC.GET_GROUND_Z_FOR_3D_COORD(a.x, a.y, at.Z + 60f, &g, false)) z = g; } } catch { }
			try { TASK.CLEAR_PED_TASKS(m.Ped, true, false); TASK.TASK_GO_TO_COORD_ANY_MEANS(m.Ped, a.x, a.y, z, _c.RideSpeed, 0, false, 786603, -1f); PED.SET_PED_KEEP_TASK(m.Ped, true); } catch (Exception ex) { Log.Dbg("task " + m.Ped + ": " + ex.Message); }
		}
		Log.Info("ASSAULT war #" + w.Id + " on " + w.Gang + ": " + _men.Count + " men in " + sq.Count + " squads (" + string.Join("/", sq.Select(x => x.Count)) + ")" + (_aAlly ? ", ally " + ally + " rides too" : "") + " target " + at.X.ToString("0", CultureInfo.InvariantCulture) + "," + at.Y.ToString("0", CultureInfo.InvariantCulture));
		Screen.Say(_men.Count + " men in " + sq.Count + " squads circle the camp" + (_aAlly ? ", the " + _c.NameOf(ally) + " ride with you" : "") + ". They hit it together.", 8000);
	}

	private void AssaultTick(int now)
	{
		_men.RemoveAll(m => { if (!Bus.Awake(m.Ped)) { Log.Info("ASSAULT man " + m.Ped + " down/dead (Wounds) - left alone"); return true; } return false; });
		if (_men.Count == 0) { EndAssault(false, "every man went down"); return; }
		if (!_aConverged)
		{
			foreach (var m in _men) { var a = _app[m.Squad]; var p = Me.Pos(m.Ped); float dx = p.X - a.x, dy = p.Y - a.y; if (Math.Sqrt(dx * dx + dy * dy) <= _c.ArriveM) m.AtApproach = true; }
			if (_men.All(m => m.AtApproach) || unchecked(now - _aStart) > _c.ConvergeAfterSec * 1000)
			{
				_aConverged = true;
				foreach (var m in _men) { try { TASK.TASK_COMBAT_HATED_TARGETS_IN_AREA(m.Ped, _aAt.X, _aAt.Y, _aAt.Z, _c.AssaultRadiusM, 0, 0); PED.SET_PED_KEEP_TASK(m.Ped, true); m.Converged = true; } catch { } }
				Log.Info("ASSAULT converge: " + _men.Count(m => m.AtApproach) + "/" + _men.Count + " at their approach points");
			}
			return;
		}
		bool fighting = false; foreach (var m in _men) { try { if (PED.IS_PED_IN_COMBAT(m.Ped, 0)) { fighting = true; break; } } catch { } }
		if (!fighting) { if (_aQuiet == 0) _aQuiet = now; else if (unchecked(now - _aQuiet) > 30000) { EndAssault(true, "camp quiet, " + _men.Count + "/" + _aMenStart + " men standing"); return; } }
		else _aQuiet = 0;
		if (unchecked(now - _aStart) > _c.AssaultMinutesMax * 60000) EndAssault(null, "time limit");
	}

	private void EndAssault(bool? won, string how)
	{
		var w = _aWar; _aWar = null;
		string r = won.HasValue ? _s.Assaulted(_c, w, won.Value, _aAlly, Me.GameDay()) : "indecisive - no strength change";
		_dirty = true; Log.Info("ASSAULT end: " + how + " -> " + r);
		foreach (var m in _men) if (Bus.Awake(m.Ped)) { try { PED.SET_PED_KEEP_TASK(m.Ped, false); TASK.CLEAR_PED_TASKS(m.Ped, true, false); } catch { } }
		_men.Clear();
		Bus.Toast("Assault " + (won == true ? "won" : won == false ? "lost" : "over"), _c.NameOf(w?.Gang ?? "") + ": " + r);
		if (w != null && _s.CanOffer(_c, w, Me.GameDay())) Bus.Toast("They're breaking", "The " + _c.NameOf(w.Gang) + " are low (strength " + w.Strength + "). Open the war menu to offer terms.");
	}
}
