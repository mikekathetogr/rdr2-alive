// DistrictLife 0.1.0 - districts that visibly show who holds them: lookouts and a campfire for the holder, townsfolk (children and mothers where your side holds a calm town),
// fewer people when a gang is losing. A HARD cap on extra people (ini 0..30, default 12) and a frame-time guard come first. It reads WorldSim (read only), writes no health, wound,
// weapon, ammo or price, binds no key at all, and cleans up everything it made on unload, kill switch, loading screen and a changed player ped.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using DistrictLife.Core;
using RDR2;
using RDR2.Math;
using RDR2.Native;

namespace DistrictLife.Game;

public sealed class DistrictLifeScript : Script
{
	public const string ModVersion = "0.1.0";
	private sealed class Pend { public string Kind; public string[] Names; public uint[] Hashes; public long ReqMs; public string Town; public string Gang; }

	private readonly DlConfig _c; private readonly FpsGuard _fps; private readonly CapState _cap; private readonly Registry _reg = new Registry();
	private readonly Gate _gate; private readonly Gate _removeGate = new Gate(1500); private readonly LogGate _logs = new LogGate(10000); private readonly NoteGate _notes;
	private readonly Stopwatch _sw = Stopwatch.StartNew(); private long _lastTs; private readonly Random _rng = new Random();
	private readonly Dictionary<string, TownWatch> _watch = new Dictionary<string, TownWatch>(StringComparer.OrdinalIgnoreCase);
	private readonly HashSet<uint> _bad = new HashSet<uint>(); private readonly Dictionary<string, long> _blocked = new Dictionary<string, long>();
	private readonly Action<string, string, string> _noop = null;
	private int _pp; private long _nextStep, _nextRead, _nextMaintain, _nextLoadCheck, _nextBackoffLog; private int _mi;
	private TownDef _town; private Mood _mood; private Targets _want = new Targets(), _alloc = new Targets(); private string _whyText = "";
	private Pend _pend; private int _fire; private Vector3 _firePos; private long _fireNoCampSince;
	private uint _relWatch; private bool _relDone;
	// test hook state (TESTBENCH-HOOK 0.1.0)
	private bool _killRt; private long _forceUntil; private int _testCap = -1; private int _peak, _overrun, _spotFails; private float _minSpawnDist = 9999f; private long _offAt; private int _spawnedAtOff;
	private int _lastLoadingSeen;

	public DistrictLifeScript()
	{
		string dir = Log.ResolveDir(this, out string how);
		Log.FilePath = Path.Combine(dir, "DistrictLife.log"); Log.Reset();
		_c = DlConfig.From(Ini.Load(Path.Combine(dir, "DistrictLife.ini"))); Log.Debug = _c.Debug; DlState.Enabled = _c.Enabled;
		Log.Info("---- DistrictLife " + ModVersion + " start (dir from " + how + ") Enabled=" + _c.Enabled);
		foreach (var p in _c.Problems) Log.Info("INI " + p);
		_fps = new FpsGuard(_c.MinFps, _c.HeadroomFps, _c.BackoffSec, _c.FpsGuard); _cap = new CapState(_c.MaxPeds); _gate = new Gate(_c.SpawnGapMs); _notes = new NoteGate(_c.NoteGapMin);
		if (!_c.Enabled) { Log.Info("kill switch: Enabled=false - nothing is hooked, nothing spawns, nothing is drawn (the old game)."); Log.Flush(); return; }
		_lastTs = Stopwatch.GetTimestamp();
		Bus.SetOwn("DistrictLife.v1.Version", "districtlife " + ModVersion);
		Bus.SetOwn("DistrictLife.v1.Why", (Func<string, string>)WhyFor);
		Bus.SetOwn("DistrictLife.v1.TestBenchHook", (Func<string, string, string>)TbHook); // TESTBENCH-HOOK 0.1.0
		Tick += OnTick;
		Aborted += (s, e) => { try { CleanAll("unload"); foreach (var k in new[] { "DistrictLife.v1.Version", "DistrictLife.v1.Why", "DistrictLife.v1.TestBenchHook" }) Bus.SetOwn(k, null); Log.Flush(); } catch { } };
		Log.Info("ready. cap " + _c.MaxPeds + " people / " + _c.MaxProps + " props, fps floor " + _c.MinFps + "+" + _c.HeadroomFps + ". WorldSim " + (Bus.Has("WorldSim.v1.Query") ? "up" : "not yet") + ", Outfit " + (Bus.Has("OutfitMod.v1.IsMember") ? "up" : "absent") + ", GangWar2 " + (Bus.Has("GangWar2.v1.Query") ? "up" : "absent"));
	}

	private void LogR(string key, string msg, long now) { if (_logs.Allow(key, now, out int held)) Log.Info("[DISTRICT] " + msg + (held > 0 ? " (+" + held + " like it in the last 10 s)" : "")); }

	private int CapNow() => _testCap >= 0 ? Math.Min(_testCap, _cap.Effective) : _cap.Effective;
	private int CapHard() => _testCap >= 0 ? Math.Min(_testCap, _c.MaxPeds) : _c.MaxPeds;
	private bool Forced(long now) => now < _forceUntil;

	private void OnTick(object s, EventArgs e) { try { Body(); } catch (Exception ex) { Log.Error("tick: " + ex); } }

	private void Body()
	{
		long now = _sw.ElapsedMilliseconds, ts = Stopwatch.GetTimestamp();
		_fps.Frame((ts - _lastTs) * 1000.0 / Stopwatch.Frequency, now); _lastTs = ts;
		if (_killRt) { if (_reg.Count > 0 || _reg.Props.Count > 0 || _fire != 0) CleanAll("test kill switch"); return; }
		int pp = 0; try { pp = PLAYER.PLAYER_PED_ID(); } catch { }
		if (pp != _pp) { if (_pp != 0) CleanAll("player ped changed (new save / reload)"); _pp = pp; _town = null; _mood = null; _alloc = new Targets(); _pend = null; }
		DrawWhy(now);
		if (_pend != null) Pending(now);
		if (now < _nextStep) return; _nextStep = now + 250;
		if (now >= _nextLoadCheck) { _nextLoadCheck = now + 1000; if (Nat.Loading()) { if (_reg.Count > 0 || _reg.Props.Count > 0) CleanAll("loading screen"); _lastLoadingSeen = (int)now; _pend = null; return; } }
		if (now - _lastLoadingSeen < 4000 && _lastLoadingSeen != 0) return;
		Maintain(now);
		if (now >= _nextRead) { _nextRead = now + 3000; ReadWorld(now); }
		Guard(now);
		Remove(now);
		TrySpawn(now);
		if (_reg.Count > _peak) _peak = _reg.Count;
		if (_reg.Count > CapHard()) { _overrun++; LogR("overrun", "OVER THE CAP: " + _reg.Count + " > " + CapHard(), now); }
	}

	// ---------------- world read ----------------
	private void ReadWorld(long now)
	{
		Vector3 p = Nat.Pos(_pp); if (p.X == 0 && p.Y == 0) return;
		TownDef t = Towns.At(p.X, p.Y, _c.RadiusPct);
		bool forced = Forced(now);
		if (forced && t == null) t = Towns.ByName("Valentine");
		_town = t;
		if (t == null) { _mood = null; _alloc = new Targets(); _whyText = "Open country: DistrictLife adds nobody here."; return; }
		var mood = ComputeMood(t, now, forced);
		_mood = mood; _whyText = mood.Why;
		int hour = 12; try { hour = CLOCK.GET_CLOCK_HOURS(); } catch { }
		_want = Plan.For(mood, _c, forced ? 12 : hour); _alloc = Plan.Allocate(_want, CapNow());
		if (_c.Notes && !forced && mood.Kind != "unknown" && _notes.Allow(t.Name, mood.Sig, now))
		{
			var note = Bus.Get<Action<string, string, string>>("WorldSim.v1.Note");
			if (note != null) { try { note(t.Name, "DISTRICT", Short(mood.Why, t.Name)); LogR("note" + t.Name, "told the Chronicle: " + mood.Why, now); } catch { } }
		}
		LogR("plan" + t.Name + mood.Sig, t.Name + ": " + mood.Kind + (mood.War ? " war" : "") + (mood.Losing ? " losing" : "") + " -> want " + _want + " | allowed now " + _alloc + " | cap " + CapNow() + " | " + _fps.Describe(), now);
	}

	private static string Short(string why, string town) { string s = why.StartsWith(town + ": ") ? why.Substring(town.Length + 2) : why; return s.Length > 120 ? s.Substring(0, 117) + "..." : s; }

	private Mood ComputeMood(TownDef t, long now, bool forced)
	{
		if (forced) return Plan.Read(t.Name, new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { [Plan.You] = 80, ["laramie"] = 10 }, Plan.You, new string[0], 0, false, "");
		var q = Bus.Get<Func<string, string, string>>("WorldSim.v1.Query");
		if (q == null) return Plan.Read(t.Name, null, null, null, 0, false, "");
		Dictionary<string, int> row; string ctl;
		try { row = Plan.ParseRow(q("influence", t.Name)); string c = q("control", t.Name); ctl = string.IsNullOrEmpty(c) ? null : c; }
		catch { return Plan.Read(t.Name, null, null, null, 0, false, ""); }
		if (row.Count == 0) return Plan.Read(t.Name, null, null, null, 0, false, "");
		if (!_watch.TryGetValue(t.Name, out var w)) { w = new TownWatch(); _watch[t.Name] = w; }
		row.TryGetValue(ctl ?? "", out int hs); w.Observe(now, ctl ?? "", hs);
		return Plan.Read(t.Name, row, ctl, WarGangs(row), w.Trend(now), w.Takeover(now), w.TookFrom);
	}

	private HashSet<string> WarGangs(Dictionary<string, int> row)
	{
		var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			var gq = Bus.Get<Func<string, string>>("GangWar2.v1.Query");
			string wars = gq?.Invoke("wars");
			if (!string.IsNullOrEmpty(wars)) foreach (var l in wars.Replace("\r", "").Split('\n')) { var f = l.Split('|'); if (f.Length >= 2 && f[0] == "W" && f[1].Length > 0) set.Add(f[1]); }
		}
		catch { }
		try
		{
			var aw = Bus.Get<Func<string, bool>>("OutfitMod.v1.AtWar");
			if (aw != null) foreach (var g in row.Keys) if (!g.Equals(Plan.You, StringComparison.OrdinalIgnoreCase) && aw(g)) set.Add(g);
		}
		catch { }
		return set;
	}

	private string WhyFor(string town)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(town)) return _whyText ?? "";
			var t = Towns.ByName(town); if (t == null) return "";
			if (_town != null && _town.Name == t.Name && _mood != null) return _mood.Why;
			return ComputeMood(t, _sw.ElapsedMilliseconds, false).Why;
		}
		catch { return ""; }
	}

	// ---------------- fps guard / cap ----------------
	private void Guard(long now)
	{
		if (_fps.BelowFloor)
		{
			if (!_fps.InBackoff(now)) { _fps.NoteBackoff(now); _cap.Backoff(now); LogR("backoff", "BACK-OFF: " + _fps.Describe() + " is under the " + _c.MinFps + " floor - people are being removed, allowed now " + _cap.Effective + " of " + _c.MaxPeds, now); }
		}
		else if (_fps.Warm && !_fps.InBackoff(now)) _cap.Good(now);
	}

	// ---------------- upkeep of what we own ----------------
	private bool Adopted(int ped)
	{
		try { var h = Bus.Get<Func<int, string>>("HostageMod.v1.Held"); if (h != null && !string.IsNullOrEmpty(h(ped))) return true; } catch { }
		try { var m = Bus.Get<Func<int, bool>>("OutfitMod.v1.IsMember"); if (m != null && m(ped)) return true; } catch { }
		try { var m = Bus.Get<Func<int, bool>>("OutfitMod.v1.IsCaptive"); if (m != null && m(ped)) return true; } catch { }
		try { var m = Bus.Get<Func<int, bool>>("HostageMod.v1.IsHandsUp"); if (m != null && m(ped)) return true; } catch { }
		try { var m = Bus.Get<Func<int, bool>>("WoundsMod.v1.HandsOff"); if (m != null && m(ped) && !Nat.Dead(ped)) return true; } catch { }
		try { if (PED.IS_PED_HOGTIED(ped) || PED.IS_PED_BEING_HOGTIED(ped)) return true; } catch { }
		return false;
	}

	private void Maintain(long now)
	{
		Vector3 me = Nat.Pos(_pp);
		int n = Math.Min(4, _reg.Peds.Count);
		for (int k = 0; k < n; k++)
		{
			if (_reg.Peds.Count == 0) break;
			if (_mi >= _reg.Peds.Count) _mi = 0;
			var o = _reg.Peds[_mi++];
			if (!Nat.Exists(o.Handle)) { _reg.Remove(o, false); _mi--; continue; }
			if (Adopted(o.Handle)) { _reg.Adopted++; _reg.Remove(o, false); _mi--; LogR("adopt", "ped " + o.Handle + " (" + o.Kind + ") was taken over by another mod - DistrictLife lets go and never deletes him", now); continue; }
			Vector3 pos = Nat.Pos(o.Handle); float d = Towns.Dist2D(me.X, me.Y, pos.X, pos.Y);
			if (Nat.Dead(o.Handle))
			{
				if (!o.Dead) { o.Dead = true; o.DeadAtMs = now; }
				else if (now - o.DeadAtMs >= _c.DeadDelaySec * 1000L && d > 6f) { Nat.Release(o.Handle); _reg.Remove(o, false); _mi--; LogR("dead", "a dead " + o.Kind + " was let go after " + _c.DeadDelaySec + " s (the game clears him)", now); }
				continue;
			}
			if (d > _c.DespawnM) { Nat.DeletePed(o.Handle); _reg.Remove(o, true); _mi--; LogR("far", "removed a " + o.Kind + " (" + (int)d + " m away)", now); continue; }
			if (o.Retiring && (now >= o.RetireAtMs || !Nat.OnScreen(o.Handle))) { Nat.DeletePed(o.Handle); _reg.Remove(o, true); _mi--; LogR("retire", "removed a " + o.Kind + " that was asked to leave", now); continue; }
		}
		// a fire nobody sits at, that is not wanted any more
		if (_fire != 0)
		{
			if (!Nat.Exists(_fire)) { _fire = 0; _reg.Props.Clear(); }
			else
			{
				bool men = _reg.Peds.Any(p => p.Kind == "camp");
				Vector3 fp = Nat.Pos(_fire); float fd = Towns.Dist2D(me.X, me.Y, fp.X, fp.Y);
				bool wanted = _alloc.Fire && _town != null;
				if (!men && !wanted) { if (_fireNoCampSince == 0) _fireNoCampSince = now; if (now - _fireNoCampSince > 15000 || !Nat.OnScreen(_fire)) DropFire("not wanted any more"); }
				else _fireNoCampSince = 0;
				if (_fire != 0 && fd > _c.DespawnM) DropFire("too far (" + (int)fd + " m)");
			}
		}
	}

	private void DropFire(string why) { Nat.DeleteProp(_fire); _reg.Props.Remove(_fire); _fire = 0; _fireNoCampSince = 0; Log.Info("[DISTRICT] campfire removed: " + why); }

	private void Retire(Owned o, long now)
	{
		if (o.Dead) return;
		if (!Nat.OnScreen(o.Handle)) { Nat.DeletePed(o.Handle); _reg.Remove(o, true); return; }
		o.Retiring = true; o.RetireAtMs = now + _c.RetireSec * 1000L;
		try { TASK.CLEAR_PED_TASKS(o.Handle, false, false); TASK.TASK_WANDER_STANDARD(o.Handle, 10f, 10); } catch { }
	}

	/// excess over the cap (ini lowered, fps back-off) first; then a kind above its allocation
	private void Remove(long now)
	{
		if (!_removeGate.Ready(now)) return;
		Vector3 me = Nat.Pos(_pp);
		Func<Owned, float> dist = o => { var p = Nat.Pos(o.Handle); return Towns.Dist2D(me.X, me.Y, p.X, p.Y); };
		Func<Owned, bool> on = o => Nat.OnScreen(o.Handle);
		if (_reg.Excess(CapNow()) > 0 || _fps.BelowFloor)
		{
			if (_reg.Peds.Count(p => p.Living) == 0) return;
			var v = _reg.PickVictim(dist, on); if (v == null) return;
			_removeGate.Fire(now);
			if (v.Dead) return;
			if (_fps.BelowFloor) { Nat.DeletePed(v.Handle); _reg.Remove(v, true); } else Retire(v, now);
			LogR("shed", "shedding a " + v.Kind + ": " + _reg.Excess(CapNow()) + " over the allowed " + CapNow() + ", " + _fps.Describe(), now);
			return;
		}
		string sur = _reg.Surplus(_alloc);
		if (sur != null)
		{
			var v = _reg.PickVictim(dist, on, sur); if (v == null || v.Dead) return;
			_removeGate.Fire(now); Retire(v, now);
			if (v.Kind == "mom") { var kid = _reg.Peds.FirstOrDefault(k => k.Handle == v.Partner); if (kid != null) Retire(kid, now); }
			LogR("surplus", "the mood changed: a " + v.Kind + " is asked to leave", now);
		}
	}

	// ---------------- spawning ----------------
	private bool Blocked(string kind, long now) => _blocked.TryGetValue(kind, out long t) && now < t;

	private void TrySpawn(long now)
	{
		if (_pend != null || _town == null || _mood == null || !_gate.Ready(now)) return;
		if (_alloc.People == 0 && !_alloc.Fire) return;
		if (!_fps.CanSpawn(now)) { LogR("fpshold", "no new people: " + _fps.Describe() + " (needs " + (_c.MinFps + _c.HeadroomFps) + "+ or a detected cap)", now); return; }
		int cap = CapNow();
		string kind = _reg.Next(_alloc, cap);
		if (kind == null) return;
		if (Blocked(kind, now)) return;
		if (!EnsureRel()) { }
		string gang = _mood.Holder; string[] names;
		switch (kind)
		{
			case "lookout": case "camp": names = Models.ForGang(gang); break;
			case "civ": names = (_rng.Next(2) == 0 ? Models.Men(_town.Name) : Models.Women(_town.Name)); if (names.Length == 0) names = Models.Men(_town.Name); break;
			default: names = Models.Women(_town.Name); break;
		}
		names = names.Where(n => !_bad.Contains(Nat.Hash(n))).ToArray();
		string[] kids = kind == "family" ? Models.Kids.Where(n => !_bad.Contains(Nat.Hash(n))).ToArray() : new string[0];
		if (names.Length == 0 || (kind == "family" && kids.Length == 0)) { _blocked[kind] = now + 60000; LogR("nomodel" + kind, "no usable model for " + kind + " (" + gang + "); skipped for 60 s", now); return; }
		string a = names[_rng.Next(names.Length)]; var list = new List<string> { a }; if (kind == "family") list.Add(kids[_rng.Next(kids.Length)]);
		_pend = new Pend { Kind = kind, Names = list.ToArray(), Hashes = list.Select(Nat.Hash).ToArray(), ReqMs = now, Town = _town.Name, Gang = gang };
		foreach (uint h in _pend.Hashes) Nat.Request(h);
		// the campfire first when camp men are allocated and there is no fire yet
	}

	private bool EnsureRel()
	{
		if (_relDone) return _relWatch != 0; _relDone = true;
		try { _relWatch = Nat.Group("DISTRICTLIFE_WATCH"); uint pg = Nat.PlayerGroup(); if (_relWatch != 0 && pg != 0) { PED.SET_RELATIONSHIP_BETWEEN_GROUPS(3, _relWatch, pg); PED.SET_RELATIONSHIP_BETWEEN_GROUPS(3, pg, _relWatch); PED.SET_RELATIONSHIP_BETWEEN_GROUPS(0, _relWatch, _relWatch); } } catch { _relWatch = 0; }
		return _relWatch != 0;
	}

	private void Pending(long now)
	{
		var p = _pend;
		if (_town == null || _mood == null || _alloc.People == 0 && !_alloc.Fire || p.Town != _town.Name) { _pend = null; return; }
		bool all = true; foreach (uint h in p.Hashes) if (!Nat.Loaded(h)) all = false;
		if (!all)
		{
			if (now - p.ReqMs > 4000) { foreach (uint h in p.Hashes) if (!Nat.Loaded(h)) { _bad.Add(h); LogR("badmodel", "model not loaded in 4 s, marked bad: " + p.Names[Array.IndexOf(p.Hashes, h)], now); } _pend = null; _gate.Fire(now); }
			return;
		}
		if (now - p.ReqMs > 9000) { _pend = null; return; }
		if (!_fps.CanSpawn(now) && !Forced(now)) { _pend = null; return; }
		if (_reg.Count + (p.Kind == "family" ? 2 : 1) > CapHard()) { _pend = null; return; }
		Vector3 me = Nat.Pos(_pp);
		if (p.Kind == "camp" && _fire == 0)
		{
			if (!_alloc.Fire || _reg.Props.Count >= _c.MaxProps) { _pend = null; _gate.Fire(now); return; }
			if (!FindSpot("camp", me, out Vector3 fs)) { _spotFails++; if (now - p.ReqMs > 8000) { _pend = null; _gate.Fire(now); } return; }
			int f = Nat.MakeProp(Nat.Hash(Models.CampfireProp), fs);
			if (f == 0) { LogR("firefail", "campfire prop failed to create", now); _blocked["camp"] = now + 60000; _pend = null; return; }
			_fire = f; _firePos = Nat.Pos(f); _reg.Props.Add(f); LogR("fire", "campfire up in " + p.Town + " at " + (int)_firePos.X + "," + (int)_firePos.Y, now);
			return; // the camp man comes next tick
		}
		string sk = p.Kind == "family" ? "civ" : p.Kind;
		Vector3 at; float heading = (float)(_rng.NextDouble() * 360.0);
		if (p.Kind == "camp")
		{
			double ang = _rng.NextDouble() * Math.PI * 2; at = new Vector3(_firePos.X + (float)Math.Cos(ang) * 1.9f, _firePos.Y + (float)Math.Sin(ang) * 1.9f, _firePos.Z + 0.3f);
			heading = Spots.HeadingTo(at.X, at.Y, _firePos.X, _firePos.Y);
		}
		else if (!FindSpot(sk, me, out at)) { _spotFails++; if (now - p.ReqMs > 8000) { _pend = null; _gate.Fire(now); } return; }
		float dme = Towns.Dist2D(me.X, me.Y, at.X, at.Y);
		if (dme < _minSpawnDist) _minSpawnDist = dme;
		if (p.Kind == "lookout") heading = Spots.HeadingTo(at.X, at.Y, _town.X, _town.Y);
		int ped = Nat.MakePed(p.Hashes[0], at, heading);
		if (ped == 0) { _bad.Add(p.Hashes[0]); LogR("pedfail", "CREATE_PED failed for " + p.Names[0] + ", marked bad", now); _pend = null; _gate.Fire(now); return; }
		var o = _reg.Add(ped, p.Kind == "family" ? "mom" : p.Kind, p.Town, p.Names[0], now);
		Dress(o, p, at, now);
		if (p.Kind == "family")
		{
			var back = new Vector3(at.X + 1.2f, at.Y + 1.2f, at.Z);
			int kid = Nat.MakePed(p.Hashes[1], back, heading);
			if (kid != 0)
			{
				var ko = _reg.Add(kid, "kid", p.Town, p.Names[1], now); o.Partner = kid; ko.Partner = ped;
				try { TASK.TASK_FOLLOW_TO_OFFSET_OF_ENTITY(kid, ped, 1f, -1f, 0f, 1f, -1, 2f, true, false, false, false, false, false); PED.SET_PED_KEEP_TASK(kid, true); } catch { }
			}
		}
		foreach (uint h in p.Hashes) Nat.ModelDone(h);
		_pend = null; _gate.Fire(now);
		LogR("spawn" + p.Kind, "spawned a " + p.Kind + " (" + p.Names[0] + ") in " + p.Town + " " + (int)dme + " m from you; now " + _reg.Count + "/" + CapNow() + " people", now);
	}

	private void Dress(Owned o, Pend p, Vector3 at, long now)
	{
		int ped = o.Handle;
		try
		{
			if (p.Kind == "lookout" || p.Kind == "camp")
			{
				if (_relWatch != 0) PED.SET_PED_RELATIONSHIP_GROUP_HASH(ped, _relWatch);
				PED.SET_PED_COMBAT_ATTRIBUTES(ped, 17, true); // run, do not fight
				string[] pool = p.Kind == "camp" ? Models.CampSeat : (IsNightNow() ? Models.LookoutNight : Models.LookoutDay);
				string sc = pool[_rng.Next(pool.Length)];
				TASK.TASK_START_SCENARIO_IN_PLACE_HASH(ped, Nat.Hash(sc), -1, true, 0u, -1f, false);
				PED.SET_PED_KEEP_TASK(ped, true);
			}
			else { TASK.TASK_WANDER_STANDARD(ped, 10f, 10); PED.SET_PED_KEEP_TASK(ped, true); }
		}
		catch (Exception ex) { Log.Dbg("dress: " + ex.Message); }
	}

	private static bool IsNightNow() { try { return Plan.IsNight(CLOCK.GET_CLOCK_HOURS()); } catch { return false; } }

	private bool FindSpot(string kind, Vector3 me, out Vector3 spot)
	{
		spot = default; bool forced = Forced(_sw.ElapsedMilliseconds);
		for (int i = 0; i < 2; i++)
		{
			double a = _rng.NextDouble() * Math.PI * 2; float d = _c.SpawnMinM + (float)_rng.NextDouble() * (_c.SpawnMaxM - _c.SpawnMinM);
			if (!Nat.SafeSpot(me.X + (float)Math.Cos(a) * d, me.Y + (float)Math.Sin(a) * d, me.Z, out Vector3 o)) continue;
			if (Towns.Dist2D(me.X, me.Y, o.X, o.Y) < _c.SpawnMinM) continue;
			if (!forced)
			{
				var tt = Towns.At(o.X, o.Y, _c.RadiusPct); if (tt == null || tt.Name != _town.Name) continue;
				if (!Spots.Ok(kind, Towns.Dist2D(o.X, o.Y, _town.X, _town.Y), _town.Radius * _c.RadiusPct / 100f)) continue;
			}
			if (!Nat.OnGround(o) || Nat.Indoors(o) || Nat.PointOnScreen(o)) continue;
			spot = o; return true;
		}
		return false;
	}

	// ---------------- cleanup ----------------
	private void CleanAll(string reason)
	{
		int n = _reg.Count, props = _reg.Props.Count;
		foreach (var o in _reg.Peds.ToList())
		{
			if (Nat.Exists(o.Handle) && !Adopted(o.Handle)) Nat.DeletePed(o.Handle);
			_reg.Remove(o, true);
		}
		foreach (int pr in _reg.Props.ToList()) Nat.DeleteProp(pr);
		_reg.Props.Clear(); _fire = 0; _pend = null; _fireNoCampSince = 0;
		if (n > 0 || props > 0) Log.Info("[DISTRICT] cleanup (" + reason + "): " + n + " people and " + props + " props removed");
	}

	// ---------------- the why box (only while the Outfit F2 menu is open) ----------------
	private void DrawWhy(long now)
	{
		if (!_c.Why || string.IsNullOrEmpty(_whyText)) return;
		if (_c.WhyOnlyWithMenu && !Bus.Has("OutfitMod.v1.MenuOpen")) return;
		try
		{
			var lines = new List<string>(); string t = _whyText;
			while (t.Length > 0) { if (t.Length <= 150) { lines.Add(t); break; } int cut = t.LastIndexOf(' ', 150); if (cut < 40) cut = 150; lines.Add(t.Substring(0, cut)); t = t.Substring(cut).TrimStart(); if (lines.Count >= 2) break; }
			lines.Add("DistrictLife: " + _reg.Count + " of " + CapNow() + " people out (limit " + _c.MaxPeds + "), " + _fps.Describe());
			float x = 0.012f, y = 0.925f, lh = 0.0205f, w = 0.96f, h = lines.Count * lh + 0.012f;
			Gfx.Rect(x, y - (lines.Count - 2) * lh, w, h, 10, 8, 6, 185, false);
			for (int i = 0; i < lines.Count; i++) Gfx.Text(lines[i], x + 0.006f, y - (lines.Count - 2) * lh + 0.005f + i * lh, i == 0 ? 0.25f : 0.22f, i == lines.Count - 1 ? 190 : 235, i == lines.Count - 1 ? 190 : 225, i == lines.Count - 1 ? 175 : 195, 255);
		}
		catch { }
	}

	// ---------------- TESTBENCH-HOOK 0.1.0 (DistrictLife.v1.TestBenchHook) ----------------
	private string Fin(bool pass, string text) { string s = "[DLIFE-TEST] " + (pass ? "PASS " : "FAIL ") + text; Log.Info(s); Log.Flush(); return s; }
	private string Info(string text) { string s = "[DLIFE-TEST] INFO " + text; Log.Info(s); Log.Flush(); return s; }

	private string TbHook(string cmd, string arg)
	{
		try
		{
			long now = _sw.ElapsedMilliseconds;
			switch ((cmd ?? "").ToLowerInvariant())
			{
				case "force":
					_killRt = false; _forceUntil = now + 120000; _testCap = string.Equals(arg, "cap3", StringComparison.OrdinalIgnoreCase) ? 3 : -1; _peak = 0; _overrun = 0; _spotFails = 0; _minSpawnDist = 9999f; _nextRead = 0;
					return Info("demo mode on for 120 s" + (_testCap >= 0 ? " with the cap forced to " + _testCap : "") + ": your own calm town is assumed wherever you stand, people are spawned 35+ m away out of sight, one per second");
				case "judge":
				{
					int sp = _reg.Spawned; string mix = "lookout " + _reg.CountKind("lookout") + ", camp " + _reg.CountKind("camp") + ", townsfolk " + _reg.CountKind("civ") + ", mothers " + _reg.CountKind("mom") + ", kids " + _reg.CountKind("kid") + ", fire " + (_fire != 0 ? 1 : 0);
					string facts = "spawned " + sp + ", out now " + _reg.Count + ", peak " + _peak + ", limit " + CapHard() + ", closest spawn " + (_minSpawnDist > 9000 ? "-" : ((int)_minSpawnDist).ToString(CultureInfo.InvariantCulture)) + " m, " + mix + ", spot misses " + _spotFails + ", " + _fps.Describe();
					if (_overrun > 0 || _peak > CapHard()) return Fin(false, "THE CAP WAS EXCEEDED (peak " + _peak + " > " + CapHard() + "): " + facts);
					if (sp > 0 && _minSpawnDist < _c.SpawnMinM - 2) return Fin(false, "someone appeared closer than " + _c.SpawnMinM + " m: " + facts);
					if (sp == 0) return Info("nobody spawned yet (fps guard " + (_fps.CanSpawn(now) ? "open" : "held it back") + ", bad models " + _bad.Count + "): " + facts);
					if (_testCap >= 0 && _peak > _testCap) return Fin(false, "forced cap " + _testCap + " exceeded: " + facts);
					return Fin(true, "cap held" + (_testCap >= 0 ? " at the forced " + _testCap : "") + ", nobody closer than " + _c.SpawnMinM + " m: " + facts);
				}
				case "clear":
				{
					_forceUntil = 0; _testCap = -1; CleanAll("test clear");
					return _reg.Count == 0 && _reg.Props.Count == 0 && _fire == 0 ? Fin(true, "cleanup: 0 people and 0 props left") : Fin(false, "cleanup left " + _reg.Count + " people");
				}
				case "off": _offAt = now; _spawnedAtOff = _reg.Spawned; _killRt = true; CleanAll("test kill switch"); return Info("kill switch simulated: everything removed, nothing may spawn now");
				case "judgeoff":
				{
					bool ok = _reg.Count == 0 && _reg.Props.Count == 0 && _reg.Spawned == _spawnedAtOff;
					return Fin(ok, ok ? "with the switch off for " + ((now - _offAt) / 1000) + " s nobody spawned and nothing is left" : "people " + _reg.Count + ", spawned since off " + (_reg.Spawned - _spawnedAtOff));
				}
				case "on": _killRt = false; _forceUntil = 0; _testCap = -1; return Info("switch back on, normal rules");
			}
			return "dlife: unknown command " + cmd;
		}
		catch (Exception ex) { return "dlife test hook: " + ex.Message; }
	}
}
