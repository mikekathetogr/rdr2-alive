// WorldCore - WorldSim's brain, with no game dependency (the script feeds it the clock once a second).
//  * daily offscreen world tick at TickHour (06:00) game time, once per game day, never twice (crash / reload safe)
//  * sleeping / skipping time: missed dawns are caught up one per second, at most MaxCatchUpDays (the rest are recorded as skipped)
//  * loading an older game save (clock went back + loading screen): the world goes back to the save point of that time
//  * clock going back WITHOUT a loading screen (mission retry, trainer): the world is left as it is (no double ticks)
//  * town influence: ONE owner. Nemesis when it runs (its district Control table, read only - WorldSim never writes it);
//    WorldSim's own table only when it runs without Nemesis (standalone). Control = highest and above 60.
//  * Chronicle: every offscreen change as a plain line, in game and in WorldSim.Chronicle.txt
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace WorldSim.Core;

internal sealed class WorldCore
{
	public readonly WorldSimConfig Cfg;
	public WorldState S;
	public readonly Owners Owners = new Owners();
	public readonly SaveStore Store;
	public readonly SavePointStore Points;
	public readonly ChronicleFile Paper;
	public IInfluenceSource Nemesis;           // null = not wired
	public Action<string, string> Log = (lv, m) => { };
	/// (kind, place, detail) - mirrored onto the AppDomain bus by the script
	public Action<string, string, string> Publish = (k, p, d) => { };
	/// how file writes run: tests run them inline, the game queues them off the script thread
	public Action<Action> Run = a => a();
	public Func<DateTime> RealNow = () => DateTime.Now;

	// ---- session (not saved)
	public string Owner = "";                 // "Nemesis" / "WorldSim" / "" (deciding)
	public string OwnerWhy = "deciding";
	public bool NemesisSeenThisSession;
	public string LoadSource = "-";
	public readonly List<string> LoadProblems = new List<string>();
	public int SessionStartMs = -1, LastLoadSeenMs = int.MinValue / 2, HoldTicksUntilMs, LastSampleMs;
	public bool FirstSampleDone, Dirty, NeedBaseline = true;
	public long LastAbsSeen = -1;
	public string LastEvent = "-";
	public int PendingTicks;                   // dawns waiting to run (catch-up)
	public int TicksThisSession, ForcedTicks;
	public readonly List<string> Recent = new List<string>();   // last bus events for the overlay

	public WorldCore(WorldSimConfig cfg, SaveStore store, SavePointStore points, ChronicleFile paper)
	{
		Cfg = cfg; Store = store; Points = points; Paper = paper;
	}

	// ======================= load =======================
	public void Load()
	{
		var r = Store.Load(() => WorldState.Fresh(Cfg, Cfg.WorldSeed != 0 ? Cfg.WorldSeed : WorldRng.NewSeed(RealNow())));
		S = r.State; LoadSource = r.Source; LoadProblems.Clear(); LoadProblems.AddRange(r.Problems);
		if (Cfg.WorldSeed != 0 && S.WorldSeed != Cfg.WorldSeed) { Log("INFO", "WorldSeed from ini " + Cfg.WorldSeed + " replaces saved " + S.WorldSeed); S.WorldSeed = Cfg.WorldSeed; }
		foreach (var t in Cfg.Towns) if (!S.Own.ContainsKey(t)) S.Own[t] = Influence.Copy(WorldState.Baseline(Cfg, t));
		Log("INFO", "LOAD save from " + r.Source + (r.Problems.Count > 0 ? " (" + string.Join("; ", r.Problems) + ")" : "") + (r.CorruptCopy != null ? " damaged copy kept: " + r.CorruptCopy : "")
			+ " anchored=" + S.Anchored + " lastTickDay=" + S.LastTickDay + " clock=" + GameClock.Stamp(S.LastClockAbs) + " seed=" + S.WorldSeed);
		if (r.Source != "main" && r.Source != "fresh") AddEntry("", "SYSTEM", "The world save was damaged; loaded the " + r.Source + " copy instead.", "WorldSim");
	}

	// ======================= owner of influence =======================
	public void ResolveOwner(int nowMs)
	{
		if (SessionStartMs < 0) SessionStartMs = nowMs;
		bool nem = Nemesis != null && Nemesis.Available;
		if (nem) NemesisSeenThisSession = true;
		string want, why;
		switch (Cfg.Owner)
		{
		case OwnerMode.WorldSim: want = "WorldSim"; why = "ini Owner = WorldSim"; break;
		case OwnerMode.Nemesis: want = "Nemesis"; why = nem ? "ini Owner = Nemesis" : "ini Owner = Nemesis (waiting for Nemesis)"; break;
		default:
			if (nem || NemesisSeenThisSession) { want = "Nemesis"; why = nem ? "Nemesis is running: its district table is the one owner" : "Nemesis ran earlier this session (waiting for it)"; }
			else if (nowMs - SessionStartMs >= Cfg.NemesisWaitSeconds * 1000) { want = "WorldSim"; why = "no Nemesis after " + Cfg.NemesisWaitSeconds + " s: WorldSim runs its own table (standalone)"; }
			else { want = ""; why = "waiting up to " + Cfg.NemesisWaitSeconds + " s to see if Nemesis is running"; }
			break;
		}
		OwnerWhy = why;
		if (want == Owner) return;
		string old = Owner;
		Owner = want;
		Owners.Set("influence", want == "" ? "?" : want);
		if (want == "") return;
		Log("INFO", "OWNER influence: " + (old == "" ? "-" : old) + " -> " + want + " (" + why + ")");
		NeedBaseline = true;                    // the new owner's numbers are the start line; no fake "changes"
		if (S.OwnerLast != want)
		{
			if (S.OwnerLast != "") AddEntry("", "SYSTEM", "Town influence now comes from " + want + " (was " + S.OwnerLast + ").", "WorldSim");
			S.OwnerLast = want; Dirty = true;
		}
		Publish("owner", "", want);
	}

	public Dictionary<string, int> Row(string town)
	{
		if (Owner == "Nemesis")
		{
			if (Nemesis == null || !Nemesis.Available) return null;
			return Cfg.TownDistrict.TryGetValue(town, out var d) ? Nemesis.Row(d) : null;
		}
		if (Owner == "WorldSim") return S.Own.TryGetValue(town, out var r) ? Influence.Copy(r) : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		return null;
	}

	public string ControlOf(string town) { return Influence.ControlOf(Row(town), Cfg.ControlAbove); }

	// ======================= clock =======================
	/// call about once a second. abs = game minutes (null = clock unreadable), loading = a loading screen is up now
	public void OnSample(int nowMs, long? abs, bool loading)
	{
		LastSampleMs = nowMs;
		if (SessionStartMs < 0) SessionStartMs = nowMs;
		if (loading) { LastLoadSeenMs = nowMs; return; }
		if (abs == null) return;
		long a = abs.Value;
		LastAbsSeen = a;
		if (!S.Anchored) { Anchor(nowMs, a); return; }

		bool first = !FirstSampleDone;
		FirstSampleDone = true;
		if (first) HoldTicksUntilMs = nowMs + Cfg.LoadSettleSeconds * 1000;

		if (a < S.LastClockAbs - Cfg.RewindMinGameMinutes)
		{
			bool load = first || nowMs - LastLoadSeenMs <= 120000;
			if (load) RestoreTo(nowMs, a, first ? "game started on an older save" : "an older save was loaded");
			else
			{
				Log("INFO", "CLOCK went back " + GameClock.Span(S.LastClockAbs - a) + " with no loading screen (mission retry / trainer): world left as it is, dawns already run are not run again");
				S.LastClockAbs = a; Dirty = true;
			}
			return;
		}
		if (first && nowMs - LastLoadSeenMs <= 120000 && a > S.LastClockAbs + 1440)
			Log("INFO", "LOAD the game is " + GameClock.Span(a - S.LastClockAbs) + " ahead of the world save: the missed dawns are caught up (max " + Cfg.MaxCatchUpDays + ")");

		S.LastClockAbs = Math.Max(S.LastClockAbs, a);
		int td = GameClock.TickDay(a, Cfg.TickHour);
		int behind = td - S.LastTickDay;
		if (behind > Cfg.MaxCatchUpDays)
		{
			int skip = behind - Cfg.MaxCatchUpDays;
			S.DaysSkipped += skip; S.LastTickDay += skip; Dirty = true;
			AddEntry("", "SYSTEM", skip + " day(s) passed with no record (more than " + Cfg.MaxCatchUpDays + " at once). The world kept its numbers.", "WorldSim");
			Log("INFO", "CATCHUP skipped " + skip + " day(s); " + Cfg.MaxCatchUpDays + " will run");
			behind = Cfg.MaxCatchUpDays;
		}
		PendingTicks = Math.Max(0, behind);

		if (S.LastSavePointAbs < 0 || a - S.LastSavePointAbs >= Cfg.SavePointEveryGameHours * 60L)
			if (PendingTicks == 0) SavePoint(a, "every " + Cfg.SavePointEveryGameHours + " game hours");
	}

	private void Anchor(int nowMs, long a)
	{
		FirstSampleDone = true;
		S.Anchored = true;
		S.StartTickDay = GameClock.TickDay(a, Cfg.TickHour);
		S.LastTickDay = S.StartTickDay;                 // today's dawn is "already done": the first tick is the next 06:00
		S.LastClockAbs = a;
		HoldTicksUntilMs = nowMs + Cfg.LoadSettleSeconds * 1000;
		AddEntry("", "SYSTEM", "WorldSim starts keeping the Chronicle. This is Day 1. The world's day turns at " + Cfg.TickHour.ToString("00") + ":00.", "WorldSim");
		Log("INFO", "ANCHOR day 1 = tick day " + S.StartTickDay + " (" + GameClock.Stamp(a) + "), seed " + S.WorldSeed);
		SavePoint(a, "anchor");
		SaveNow(true);
	}

	private void RestoreTo(int nowMs, long a, string why)
	{
		var problems = new List<string>();
		long at;
		var sp = Points.Best(a, out at, problems);
		string from = GameClock.Stamp(S.LastClockAbs);
		foreach (var p in problems) Log("ERROR", "RESTORE " + p);
		if (sp != null)
		{
			var keepSeq = S.ChronicleSeq; var seed = S.WorldSeed; long restores = S.Restores + 1;
			S = sp;
			S.ChronicleSeq = Math.Max(S.ChronicleSeq, keepSeq);   // sequence numbers never repeat
			S.WorldSeed = seed; S.Restores = restores;
			int dropped = Points.DropAfter(at);
			S.LastClockAbs = a;
			Paper?.Append("---- " + why + ": the world went back from " + from + " to " + GameClock.Stamp(at) + " (Day " + S.DayNumber(GameClock.TickDay(at, Cfg.TickHour)) + "). Lines above dated after that did not happen. ----");
			Log("INFO", "RESTORE " + why + ": clock " + from + " -> " + GameClock.Stamp(a) + ", save point " + GameClock.Stamp(at) + " used, " + dropped + " later save point(s) dropped, lastTickDay=" + S.LastTickDay);
			Publish("rewind", "", "to=" + at + ";day=" + S.DayNumber(GameClock.TickDay(at, Cfg.TickHour)));
		}
		else
		{
			// nothing that old: keep the world, but never re-run a dawn that already ran
			S.LastClockAbs = a; S.Restores++;
			Paper?.Append("---- " + why + ": the game went back from " + from + " to " + GameClock.Stamp(a) + ", but no world save point is that old. The world keeps its numbers; days already run will not run twice. ----");
			Log("INFO", "RESTORE " + why + ": no save point at or before " + GameClock.Stamp(a) + " (" + problems.Count + " rejected); world kept, lastTickDay stays " + S.LastTickDay);
			Publish("rewind", "", "to=none");
		}
		HoldTicksUntilMs = nowMs + Cfg.LoadSettleSeconds * 1000;
		NeedBaseline = Owner == "Nemesis";      // Nemesis restores its own world on a load; re-read it before comparing
		PendingTicks = 0;
		Dirty = true;
		SaveNow(true);
	}

	// ======================= the daily tick =======================
	/// run at most ONE pending dawn. Returns true if one ran.
	public bool Step(int nowMs)
	{
		if (!S.Anchored || Owner == "" || nowMs < HoldTicksUntilMs) return false;
		if (Owner == "Nemesis" && (Nemesis == null || !Nemesis.Available)) return false;
		if (NeedBaseline) { Rebaseline("owner start / load"); NeedBaseline = false; }
		int td = GameClock.TickDay(S.LastClockAbs, Cfg.TickHour);
		if (S.LastTickDay >= td) { PendingTicks = 0; return false; }
		RunTick(S.LastTickDay + 1, false);
		PendingTicks = Math.Max(0, td - S.LastTickDay);
		return true;
	}

	/// QA: report what a dawn would say right now, WITHOUT changing the world or the day count
	public void ForceTestTick()
	{
		if (!S.Anchored || Owner == "") { Log("INFO", "TEST tick refused: " + (!S.Anchored ? "clock not read yet" : "influence owner not decided yet")); return; }
		ForcedTicks++;
		int td = GameClock.TickDay(S.LastClockAbs, Cfg.TickHour);
		RunTick(td, true);
	}

	private void Rebaseline(string why)
	{
		foreach (var t in Cfg.Towns)
		{
			var r = Row(t);
			if (r == null) continue;
			S.Seen[t] = r;
			S.SeenControl[t] = Influence.ControlOf(r, Cfg.ControlAbove) ?? "";
		}
		Dirty = true;
		Log("INFO", "BASELINE influence read from " + Owner + " (" + why + "): " + string.Join(" | ", Cfg.Towns.Where(t => S.Seen.ContainsKey(t)).Select(t => t + " " + Influence.Text(S.Seen[t]))));
	}

	private void RunTick(int td, bool test)
	{
		int dayNo = S.DayNumber(td);
		long at = GameClock.TickAbs(td, Cfg.TickHour);
		string tag = test ? " (test tick, nothing changed)" : "";
		Log("INFO", "TICK day " + dayNo + " (" + GameClock.Stamp(at) + ")" + (test ? " TEST" : "") + " owner=" + Owner);
		int changes = 0, controls = 0;

		// 1) WorldSim's own table drifts back toward its seed when nobody pushes it (standalone only; Nemesis drifts its own)
		var owned = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
		foreach (var t in Cfg.Towns)
		{
			var row = Row(t);
			if (row == null) continue;
			if (Owner == "WorldSim" && Cfg.DriftPerDay > 0)
			{
				var b = WorldState.Baseline(Cfg, t);
				var keys = new HashSet<string>(row.Keys, StringComparer.OrdinalIgnoreCase); foreach (var k in b.Keys) keys.Add(k);
				foreach (var f in keys)
				{
					int v = row.TryGetValue(f, out var x) ? x : 0, bv = b.TryGetValue(f, out var y) ? y : 0;
					if (v == bv) continue;
					row[f] = v > bv ? v - Math.Min(Cfg.DriftPerDay, v - bv) : v + Math.Min(Cfg.DriftPerDay, bv - v);
				}
				if (!test) S.Own[t] = Influence.Copy(row);
			}
			owned[t] = row;
		}

		// 2) what changed since the last dawn -> Chronicle + bus
		foreach (var t in Cfg.Towns)
		{
			if (!owned.TryGetValue(t, out var now)) continue;
			S.Seen.TryGetValue(t, out var before);
			foreach (var c in Influence.Diff(before, now, Cfg.ChangeNoteMin))
			{
				changes++;
				string verb = c.New > c.Old ? "rose" : "fell";
				AddEntry(t, "INFLUENCE", Cfg.Name(c.Faction) + " influence " + verb + " " + c.Old + " -> " + c.New + "." + tag, Owner, test);
				if (!test) Publish("influence", t, c.Faction + ";" + c.Old + ";" + c.New + ";" + Owner);
			}
			string ctlBefore = S.SeenControl.TryGetValue(t, out var cb) ? cb : "";
			string ctlNow = Influence.ControlOf(now, Cfg.ControlAbove) ?? "";
			if (!string.Equals(ctlBefore, ctlNow, StringComparison.OrdinalIgnoreCase))
			{
				controls++;
				string line = ctlNow == "" ? Cfg.Name(ctlBefore) + " lost control of " + t + ". Nobody holds it now (control needs over " + Cfg.ControlAbove + ")."
					: Cfg.Name(ctlNow) + " took control of " + t + " (influence " + now[ctlNow] + ")" + (ctlBefore == "" ? "." : ", from " + Cfg.Name(ctlBefore) + ".");
				AddEntry(t, "CONTROL", line + tag, Owner, test);
				if (!test) Publish("control", t, ctlBefore + ";" + ctlNow);
			}
			if (!test) { S.Seen[t] = Influence.Copy(now); S.SeenControl[t] = ctlNow; }
		}

		// 3) the dawn report for the towns Mike watches (Valentine first)
		foreach (var w in Cfg.WatchTowns)
		{
			string t = Cfg.CanonTown(w);
			if (t == null || !owned.TryGetValue(t, out var row)) continue;
			string ctl = Influence.ControlOf(row, Cfg.ControlAbove);
			AddEntry(t, "DAWN", Influence.Human(row, Cfg.Name) + ". " + (ctl == null ? "Nobody controls it (needs over " + Cfg.ControlAbove + ")." : Cfg.Name(ctl) + " control it.") + tag, Owner, test);
		}

		if (test) { Log("INFO", "TEST tick done: " + changes + " change(s), " + controls + " control change(s)"); return; }
		S.LastTickDay = td; S.TicksRun++; TicksThisSession++;
		S.LastTickReal = RealNow().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		LastEvent = "day " + dayNo + ": " + changes + " change(s), " + controls + " control change(s)";
		Publish("day", "", "day=" + dayNo + ";tickDay=" + td + ";date=" + GameClock.Date(td) + ";changes=" + changes + ";control=" + controls);
		Dirty = true;
		SavePoint(at, "dawn of day " + dayNo);
		SaveNow(true);
	}

	// ======================= Chronicle =======================
	public ChronicleEntry AddEntry(string place, string cat, string text, string source, bool testOnly = false)
	{
		var e = new ChronicleEntry
		{
			Seq = ++S.ChronicleSeq, Abs = S.Anchored ? S.LastClockAbs : -1, Place = place ?? "", Cat = (cat ?? "NOTE").ToUpperInvariant(),
			Text = Clean(text), Source = source ?? "",
		};
		e.Day = S.Anchored ? S.DayNumber(GameClock.TickDay(Math.Max(e.Abs, 0), Cfg.TickHour)) : 0;
		if (e.Day < 1 && S.Anchored) e.Day = 1;
		S.Chronicle.Add(e);
		while (S.Chronicle.Count > Cfg.ChronicleKept) S.Chronicle.RemoveAt(0);
		Paper?.Append(e.Line());
		Dirty = true;
		if (!testOnly) Publish("chronicle", e.Place, e.Cat + ";" + e.Text);
		return e;
	}

	private static string Clean(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		s = s.Replace('\r', ' ').Replace('\n', ' ').Replace("~", "");
		return s.Length > 300 ? s.Substring(0, 300) : s;
	}

	// ======================= API for other modules =======================
	/// only while WorldSim owns influence (standalone). With Nemesis running, influence belongs to Nemesis: refused.
	public bool AddInfluence(string town, string faction, int delta, string source, string reason, out string why)
	{
		why = "";
		string t = Cfg.CanonTown(town);
		if (t == null) { why = "unknown town '" + town + "'"; return false; }
		if (string.IsNullOrWhiteSpace(faction)) { why = "no faction"; return false; }
		if (Owner != "WorldSim") { why = "influence is owned by " + (Owner == "" ? "nobody yet" : Owner) + ", not WorldSim"; Log("INFO", "API AddInfluence refused (" + source + "): " + why); return false; }
		string f = faction.Trim().ToLowerInvariant();
		if (!S.Own.TryGetValue(t, out var row)) S.Own[t] = row = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		string before = Influence.ControlOf(row, Cfg.ControlAbove) ?? "";
		int old = row.TryGetValue(f, out var o) ? o : 0, nv = Influence.Clamp(old + delta);
		row[f] = nv;
		string after = Influence.ControlOf(row, Cfg.ControlAbove) ?? "";
		Log("INFO", "API AddInfluence " + t + " " + f + " " + old + " -> " + nv + " (asked " + delta + ") by " + source + ": " + reason);
		Publish("influence", t, f + ";" + old + ";" + nv + ";" + (source ?? "?"));
		if (before != after)
		{
			AddEntry(t, "CONTROL", after == "" ? Cfg.Name(before) + " lost control of " + t + "." : Cfg.Name(after) + " took control of " + t + " (influence " + row[after] + ").", source);
			S.SeenControl[t] = after;
			Publish("control", t, before + ";" + after);
		}
		Dirty = true;
		return true;
	}

	public int Roll(string stream, int day, int salt) { return WorldRng.Roll(S.WorldSeed, stream, day, salt); }

	public int TodayTickDay { get { return S.Anchored ? GameClock.TickDay(S.LastClockAbs, Cfg.TickHour) : -1; } }
	public int DayNo { get { return S.Anchored ? S.DayNumber(TodayTickDay) : 0; } }

	/// small text answers for other mods (no object sharing across assemblies)
	public string Query(string what, string arg)
	{
		switch ((what ?? "").ToLowerInvariant())
		{
		case "version": return WorldState.ModVersion;
		case "day": return DayNo.ToString(CultureInfo.InvariantCulture);
		case "tickday": return TodayTickDay.ToString(CultureInfo.InvariantCulture);
		case "date": return S.Anchored ? GameClock.Stamp(S.LastClockAbs) : "";
		case "owner": return Owner;
		case "owners": return string.Join(";", Owners.All().Select(kv => kv.Key + "=" + kv.Value));
		case "influence": { string t = Cfg.CanonTown(arg); return t == null ? "" : Influence.Text(Row(t)); }
		case "control": { string t = Cfg.CanonTown(arg); return t == null ? "" : (ControlOf(t) ?? ""); }
		case "towns": return string.Join(",", Cfg.Towns);
		case "chronicle":
		{
			int n = 10; int.TryParse(arg, out n); n = Math.Max(1, Math.Min(100, n == 0 ? 10 : n));
			return string.Join("\n", S.Chronicle.Skip(Math.Max(0, S.Chronicle.Count - n)).Select(e => e.Line()));
		}
		default: return null;
		}
	}

	public void Note(string s)
	{
		lock (Recent) { Recent.Add(s); while (Recent.Count > 8) Recent.RemoveAt(0); }
	}

	// ======================= persistence =======================
	public void SavePoint(long abs, string why)
	{
		S.LastSavePointAbs = abs;
		string text = S.ToFileText();
		int keep = Cfg.SavePointsKept;
		Run(() => Points.Put(abs, text, keep));
		if (Cfg.LogVerbose) Log("INFO", "SAVEPOINT " + GameClock.Stamp(abs) + " (" + why + ")");
		Dirty = true;
	}

	public void SaveNow(bool rotate)
	{
		S.SaveSeq++;
		string text = S.ToFileText();
		Run(() => { if (!Store.Write(text, rotate)) Log("ERROR", "SAVE failed: " + Store.LastError); });
		Dirty = false;
	}
}
