// Chronicle 0.1.0 - a readable journal built from events the other mods already report. No keys, no menu of its own (the Outfit F2 "Chronicle" tab reads it over the bus).
// It never writes health, ragdoll, weapons, ammo, prices, tasks or spawns anything. Every tick in try/catch. Per frame: one queue-count check and one clock compare.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Chronicle.Core;
using RDR2;

namespace Chronicle.Game;

public sealed class ChronicleScript : Script
{
	public const string ModVersion = "0.1.0";
	private sealed class Raw { public char Src; public string Kind = "", Detail = "", Place = "", Text = ""; public int Ped; }
	private readonly ChronConfig _c; private Journal _j; private readonly SaveStore _store;
	private readonly ConcurrentQueue<Raw> _q = new ConcurrentQueue<Raw>();
	private int _nextWork, _nextSub, _nextShim, _nextSave, _startAt, _lastHostageAddMs, _saving, _worldSimSeenInit;
	private bool _hSub, _wSub, _shimOn, _pollMode, _guardDone, _pending; private long _lastGoodT, _pendT; private int _okReads; private long _prevT;
	private readonly HashSet<string> _wsSeen = new HashSet<string>(StringComparer.Ordinal);
	private readonly Action<string, string, string> _noteDel;
	private int _nextPoll, _dropped, _qFull;

	public ChronicleScript()
	{
		string dir = Log.ResolveDir(this, out string how);
		Log.FilePath = Path.Combine(dir, "Chronicle.log"); Log.Reset();
		_c = ChronConfig.From(Ini.Load(Path.Combine(dir, "Chronicle.ini"))); Log.Debug = _c.DebugLog;
		ChronState.Enabled = _c.Enabled;
		Log.Info("---- Chronicle " + ModVersion + " start (dir from " + how + ") Enabled=" + _c.Enabled);
		foreach (var p in _c.Problems) Log.Info("INI " + p);
		_store = new SaveStore(Path.Combine(dir, "Chronicle.save.json"), Journal.Format);
		var d = _store.Load();
		try { _j = d == null ? new Journal() : Journal.FromData(d, _c.MaxEntries); } catch (Exception ex) { Log.Error("state: " + ex.Message); _j = new Journal(); }
		Log.Info("LOAD " + _store.LoadSource + (_store.Problems.Count > 0 ? " (" + string.Join("; ", _store.Problems) + ")" : "") + ", " + _j.Items.Count + " entries, Day 1 = game day " + _j.StartDay);
		_startAt = Environment.TickCount; _noteDel = OnNote;
		if (_c.Enabled)
		{
			Bus.Set("Chronicle.v1.Version", "chronicle " + ModVersion);
			Bus.Set("Chronicle.v1.Query", (Func<string, string, string>)Query);
			Bus.Set("Chronicle.v1.Note", _noteDel);
			Bus.Set("Chronicle.v1.TestBenchHook", (Func<string, string, string>)TbHook); // TESTBENCH-HOOK 0.1.0
		}
		Tick += OnTick;
		Aborted += (s, e) => { try { Shutdown(); } catch { } };
		Log.Info("ready. Outfit " + (Bus.Has("OutfitMod.v1.IsMember") ? "up" : "absent") + ", Hostage " + (Bus.Has("HostageMod.v1.Subscribe") ? "up" : "not yet") + ", Wounds " + (Bus.Has("WoundsMod.v1.Subscribe") ? "up" : "not yet") + ", WorldSim note key " + (Bus.Has("WorldSim.v1.Note") ? "owned by another mod" : "free"));
	}

	private void Shutdown()
	{
		try { if (_shimOn && ReferenceEquals(Bus.Get<Action<string, string, string>>("WorldSim.v1.Note"), _noteDel)) Bus.Set("WorldSim.v1.Note", null); } catch { }
		foreach (var k in new[] { "Chronicle.v1.Version", "Chronicle.v1.Query", "Chronicle.v1.Note", "Chronicle.v1.TestBenchHook" }) Bus.Set(k, null);
		if (_c.Enabled && _j != null) { var t = Wait(); SaveSync(true); }
		Log.Flush();
	}
	private int Wait() { for (int i = 0; i < 20 && Volatile.Read(ref _saving) != 0; i++) Thread.Sleep(50); return 0; }

	private void OnTick(object s, EventArgs e) { try { Body(); } catch (Exception ex) { Log.Error("tick: " + ex); } }

	private void Body()
	{
		if (!_c.Enabled) return;
		int now = Environment.TickCount;
		if (!_q.IsEmpty) Drain(now);
		if (_nextWork == 0 || unchecked(now - _nextWork) >= 0) { _nextWork = now + 2000; try { Work(now); } catch (Exception ex) { Log.Error("work: " + ex.Message); } }
	}

	// ---------------- intake (callbacks only enqueue) ----------------
	private void Enq(Raw r) { if (_q.Count >= 256) { _qFull++; return; } _q.Enqueue(r); }
	private static readonly HashSet<string> HostageKinds = new HashSet<string> { "captured", "released", "letgo", "escaped", "recaptured", "executed", "died", "interrogated" };
	private static readonly HashSet<string> WoundKinds = new HashSet<string> { "wounded", "died", "revived", "stabilized" };
	private void OnNote(string place, string cat, string text) { try { if (_c.Notes) Enq(new Raw { Src = 'N', Place = place ?? "", Kind = cat ?? "NOTE", Text = text ?? "" }); } catch { } }

	private void Subscribe(int now)
	{
		if (unchecked(now - _nextSub) < 0) return; _nextSub = now + 3000;
		if (_c.Hostage && !_hSub && Bus.Get<Action<Action<string, int, string>>>("HostageMod.v1.Subscribe") is Action<Action<string, int, string>> hs)
		{ hs((k, p, d) => { try { if (HostageKinds.Contains(k ?? "")) Enq(new Raw { Src = 'H', Kind = k, Ped = p, Detail = d ?? "" }); } catch { } }); _hSub = true; Log.Info("subscribed to Hostage events"); }
		if (_c.Wounds && !_wSub && Bus.Get<Action<Action<string, int, string>>>("WoundsMod.v1.Subscribe") is Action<Action<string, int, string>> ws)
		{ ws((k, p, d) => { try { if (WoundKinds.Contains(k ?? "")) Enq(new Raw { Src = 'W', Kind = k, Ped = p, Detail = d ?? "" }); } catch { } }); _wSub = true; Log.Info("subscribed to Wounds events"); }
	}

	/// WorldSim.v1.Note: shim ONLY when the key is absent. Another mod owns it -> never touched; we read WorldSim's chronicle (Query "chronicle") read-only instead.
	private void NoteKey(int now)
	{
		if (!_c.Notes || unchecked(now - _nextShim) < 0) return; _nextShim = now + (unchecked(now - _startAt) < 180000 ? 10000 : 60000);
		var cur = Bus.Get<Action<string, string, string>>("WorldSim.v1.Note"); bool other = cur == null && Bus.Has("WorldSim.v1.Note");
		if (cur == null && !other) { if (_c.NoteShim) { Bus.Set("WorldSim.v1.Note", _noteDel); if (!_shimOn) Log.Info("WorldSim.v1.Note was free: Chronicle answers it (shim; it steps aside if WorldSim loads)"); _shimOn = true; _pollMode = false; } return; }
		if (ReferenceEquals(cur, _noteDel)) { _shimOn = true; _pollMode = false; return; }
		if (_shimOn || !_pollMode) { Log.Info("WorldSim.v1.Note is owned by another mod - not touched. Chronicle reads WorldSim's chronicle (read-only) every 10 s instead"); }
		_shimOn = false; _pollMode = true;
	}
	private void PollWorldSim(int now)
	{
		if (!_pollMode || unchecked(now - _nextPoll) < 0) return; _nextPoll = now + 10000;
		var q = Bus.Get<Func<string, string, string>>("WorldSim.v1.Query"); if (q == null) return;
		string txt; try { txt = q("chronicle", "12"); } catch { return; }
		bool first = _worldSimSeenInit == 0; _worldSimSeenInit = 1;
		foreach (string line in (txt ?? "").Replace("\r", "").Split('\n'))
		{
			if (line.Length == 0 || !_wsSeen.Add(line)) continue;
			if (first) continue; // what WorldSim held before we looked is not re-told
			if (WorldSimImport.Parse(line, out string place, out string text)) Enq(new Raw { Src = 'N', Place = place, Kind = "WORLD", Text = text });
		}
		if (_wsSeen.Count > 400) _wsSeen.Clear();
	}

	// ---------------- processing ----------------
	private string NameFor(int ped, bool member)
	{
		string a = null, b = null;
		var out1 = Bus.Get<Func<int, string>>("OutfitMod.v1.NameOf"); var nem = Bus.Get<Func<int, string>>("NemesisMod.v1.NameOf");
		try { if (member) { a = out1?.Invoke(ped); if (string.IsNullOrWhiteSpace(a)) a = nem?.Invoke(ped); } else { a = nem?.Invoke(ped); if (string.IsNullOrWhiteSpace(a)) a = out1?.Invoke(ped); } } catch { }
		if (string.IsNullOrWhiteSpace(a) || a.StartsWith("ped ", StringComparison.OrdinalIgnoreCase)) return "";
		return a.Trim();
	}

	private void Drain(int now)
	{
		int guard = 0;
		while (guard++ < 16 && _q.TryDequeue(out Raw r))
		{
			try
			{
				if (!Me.GameT(out long t)) { _dropped++; Log.Dbg("drop (game clock not readable): " + r.Kind); continue; }
				Said said = null; string place = r.Place; string kind;
				if (r.Src == 'H')
				{
					if (!_c.Hostage) continue;
					said = Narrator.Hostage(r.Kind, r.Detail, NameFor(r.Ped, false), r.Ped); if (said == null) continue;
					place = Me.PlaceOf(r.Ped);
				}
				else if (r.Src == 'W')
				{
					if (!_c.Wounds) continue;
					bool you = r.Ped != 0 && r.Ped == Me.Ped; bool crew = false;
					if (!you) { var im = Bus.Get<Func<int, bool>>("OutfitMod.v1.IsMember"); try { crew = im != null && im(r.Ped); } catch { } }
					if (!you && !crew) continue;
					said = Narrator.Wounds(_c, r.Kind, r.Detail, you ? "" : NameFor(r.Ped, true), you ? "you" : "crew", r.Ped); if (said == null) continue;
					place = Me.PlaceOf(r.Ped);
				}
				else
				{
					if (_c.SkipCat(r.Kind)) continue;
					said = new Said { Kind = r.Kind, Text = r.Text, CoolKey = null };
					if (string.IsNullOrWhiteSpace(place)) place = Me.PlaceOf(0);
				}
				kind = said.Kind;
				var e = _j.Add(t, place, kind, said.Text, now, _c, said.CoolKey, out string why);
				if (e != null) { if (kind == "HOSTAGE") _lastHostageAddMs = now == 0 ? 1 : now; Log.Info("+ " + Fmt.Line(_j, e)); }
				else Log.Dbg("skipped (" + why + "): " + said.Text);
			}
			catch (Exception ex) { Log.Error("drain: " + ex.Message); }
		}
	}

	private void Work(int now)
	{
		Subscribe(now); NoteKey(now); PollWorldSim(now);
		if (_c.RewindGuard) RewindCheck(now);
		if (_j.Dirty && (_nextSave == 0 || unchecked(now - _nextSave) >= 0)) { _nextSave = now + _c.SaveSec * 1000; SaveAsync(false); }
	}

	/// the game clock now reads earlier than entries we hold -> an older game save was loaded (or a new game): drop the entries from the abandoned timeline.
	private void RewindCheck(int now)
	{
		if (unchecked(now - _startAt) < _c.BootDelaySec * 1000) return;
		if (Me.Ped == 0 || !Me.GameT(out long t)) { _okReads = 0; return; }
		if (!_guardDone)
		{
			if (_okReads > 0 && Math.Abs(t - _prevT) < 180) _okReads++; else _okReads = 1; _prevT = t;
			if (_okReads < 2) return;
			_guardDone = true; _lastGoodT = t; int n = _j.Rewind(t, _c.RewindGraceMin);
			Log.Info("rewind guard armed at Day " + _j.DayNumber(t) + " " + Fmt.Time(t) + (n > 0 ? ": dropped " + n + " entries from a later timeline (older save or new game)" : ": nothing ahead of the clock"));
			return;
		}
		if (t + _c.RewindGraceMin < _lastGoodT)
		{
			if (_pending && Math.Abs(t - _pendT) < 180) { int n = _j.Rewind(t, _c.RewindGraceMin); _lastGoodT = t; _pending = false; Log.Info("clock went back to Day " + _j.DayNumber(t) + " " + Fmt.Time(t) + ": dropped " + n + " entries from the abandoned timeline"); }
			else { _pending = true; _pendT = t; }
			return;
		}
		_pending = false; _lastGoodT = Math.Max(_lastGoodT, t);
	}

	// ---------------- save (text built here, written on a pool thread) ----------------
	private void SaveAsync(bool rotate)
	{
		if (Interlocked.CompareExchange(ref _saving, 1, 0) != 0) { _nextSave = Environment.TickCount + 1000; return; }
		string text; try { text = SaveStore.Wrap(Journal.Format, Journal.Version, _j.ToData()); _j.Dirty = false; } catch (Exception ex) { Interlocked.Exchange(ref _saving, 0); Log.Error("save build: " + ex.Message); return; }
		ThreadPool.QueueUserWorkItem(_ => { try { if (!_store.Write(text, rotate)) { _j.Dirty = true; Log.Error("SAVE failed: " + _store.LastError); } } catch (Exception ex) { _j.Dirty = true; Log.Error("SAVE: " + ex.Message); } finally { Interlocked.Exchange(ref _saving, 0); } });
	}
	private void SaveSync(bool rotate) { try { if (_j.Dirty) { string text = SaveStore.Wrap(Journal.Format, Journal.Version, _j.ToData()); if (_store.Write(text, rotate)) _j.Dirty = false; else Log.Error("SAVE failed: " + _store.LastError); } } catch (Exception ex) { Log.Error("final save: " + ex.Message); } }

	// ---------------- bus ----------------
	private string Query(string what, string arg)
	{
		try { Me.GameT(out long t); return Fmt.Query(_j, _c.Enabled, "chronicle " + ModVersion, what, arg, t); } catch (Exception ex) { Log.Error("query: " + ex.Message); return null; }
	}

	// TESTBENCH-HOOK BEGIN 0.1.0 - bus Chronicle.v1.TestBenchHook. "selftest": adds a tagged TEST line through the real intake rules, checks it is read back, a repeat is dropped, an in-memory save round-trip, then removes its own TEST lines.
	// "hostagecheck": read-only, was a HOSTAGE line added in the last 90 s. Both write one [CHRON-TEST] line to Chronicle.log. Nothing is spawned, hurt, paid or tasked.
	private string TbHook(string cmd, string arg)
	{
		try
		{
			switch ((cmd ?? "").ToLowerInvariant())
			{
				case "selftest":
					{
						if (!Me.GameT(out long t)) return Fin(false, "INFO: the game clock does not read yet, try again in a few seconds");
						string token = "TB" + Environment.TickCount.ToString("X"); int startBefore = (int)_j.StartDay; int now = Environment.TickCount; var bad = new List<string>();
						var e1 = _j.Add(t, "Test Range", "TEST", "TestBench check " + token, now, _c, null, out string why1);
						if (e1 == null) { if (why1 != null && why1.StartsWith("rate")) return Fin(true, "INFO: intake was at its rate limit (" + why1 + "), self-test skipped"); bad.Add("add refused: " + why1); }
						var e2 = _j.Add(t, "Test Range", "TEST", "TestBench check " + token, now + 1, _c, null, out string why2); if (e2 != null && _c.DedupeSec > 0) bad.Add("repeat was not dropped");
						string rec = Fmt.Query(_j, true, "v", "recent", "5", t); if (rec == null || rec.IndexOf(token, StringComparison.Ordinal) < 0) bad.Add("not in the bus 'recent' answer");
						var pr = rec == null ? null : rec.Split('\n').Select(Fmt.ParseRecord).FirstOrDefault(x => x != null && x.Text.Contains(token)); if (pr == null || pr.Place != "Test Range" || pr.Kind != "TEST") bad.Add("record did not parse back");
						try { var back = Journal.FromData(SaveStore.Unwrap(Journal.Format, SaveStore.Wrap(Journal.Format, Journal.Version, _j.ToData())), _c.MaxEntries); if (back.Items.Count != _j.Items.Count || !back.Items.Any(x => x.Text.Contains(token))) bad.Add("save round-trip lost entries"); } catch (Exception ex) { bad.Add("save round-trip threw " + ex.Message); }
						_j.RemoveKind("TEST"); if (_j.Items.Count == 0) _j.StartDay = startBefore;
						return Fin(bad.Count == 0, bad.Count == 0 ? "intake, dedupe, bus answer and save round-trip ok (" + _j.Items.Count + " real entries kept, TEST line removed again)" : string.Join("; ", bad));
					}
				case "cleartest":
					{
						int n = _j.RemoveKind("TEST"); if (_j.Items.Count == 0 && n > 0) _j.StartDay = 0;
						string line = "[CHRON-TEST] cleartest: removed " + n + " TEST line(s); " + _j.Items.Count + " real entries kept"; Log.Info(line); Log.Flush(); return line;
					}
				case "hostagecheck":
					{
						bool recent = _lastHostageAddMs != 0 && unchecked(Environment.TickCount - _lastHostageAddMs) < 90000;
						string line = "[CHRON-TEST] " + (recent ? "PASS" : "INFO") + " hostagecheck: " + (recent ? "a HOSTAGE line was written in the last 90 s" : "no HOSTAGE line in the last 90 s (Hostage subscribed=" + _hSub + "); the spawn may not go through the Hostage event bus - not a failure") + " | Hostage sub=" + _hSub + " Wounds sub=" + _wSub + " noteShim=" + _shimOn + " worldSimPoll=" + _pollMode;
						Log.Info(line); Log.Flush(); return line;
					}
			}
			return "Chronicle test hook: unknown command " + cmd;
		}
		catch (Exception ex) { Log.Error("[CHRON-TEST] " + ex.Message); return "Chronicle test hook failed: " + ex.Message; }
	}
	private string Fin(bool ok, string text)
	{
		string kind = text.StartsWith("INFO") ? "INFO" : ok ? "PASS" : "FAIL";
		string line = "[CHRON-TEST] " + kind + " selftest: " + text; Log.Info(line); Log.Flush(); return line;
	}
	// TESTBENCH-HOOK END 0.1.0
}
