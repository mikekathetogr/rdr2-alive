// Small pure helpers: a spawn gate (one person per gap), a rate-limited log gate, a note gate (one chronicle note per town per N minutes).
using System;
using System.Collections.Generic;

namespace DistrictLife.Core;

internal sealed class Gate
{
	private long _next; private readonly int _gap;
	public Gate(int gapMs) { _gap = gapMs; }
	public bool Ready(long nowMs) => nowMs >= _next;
	public void Fire(long nowMs) { _next = nowMs + _gap; }
}

/// at most one line per key per window; the count of lines that were held back is reported with the next one that passes
internal sealed class LogGate
{
	private readonly Dictionary<string, long> _at = new Dictionary<string, long>(); private readonly Dictionary<string, int> _held = new Dictionary<string, int>(); private readonly int _windowMs;
	public LogGate(int windowMs) { _windowMs = windowMs; }
	public bool Allow(string key, long nowMs, out int heldBack)
	{
		heldBack = 0;
		if (_at.TryGetValue(key, out long t) && nowMs - t < _windowMs) { _held[key] = (_held.TryGetValue(key, out int n) ? n : 0) + 1; return false; }
		_at[key] = nowMs; if (_held.TryGetValue(key, out int h)) { heldBack = h; _held.Remove(key); }
		if (_at.Count > 200) { _at.Clear(); _held.Clear(); }
		return true;
	}
}

internal sealed class NoteGate
{
	private readonly Dictionary<string, long> _last = new Dictionary<string, long>(); private readonly Dictionary<string, string> _sig = new Dictionary<string, string>();
	private readonly long _gapMs;
	public NoteGate(int gapMin) { _gapMs = gapMin * 60000L; }
	/// a note is allowed when the look of the town changed (sig differs) AND the gap has passed since the last note about this town. The first look of a session is never noted.
	public bool Allow(string town, string sig, long nowMs)
	{
		if (!_sig.TryGetValue(town, out string old)) { _sig[town] = sig; return false; }
		if (old == sig) return false;
		if (_last.TryGetValue(town, out long t) && nowMs - t < _gapMs) return false; // changed again too soon: keep the old sig so the change is told when the gap is over
		_sig[town] = sig; _last[town] = nowMs; return true;
	}
}

/// the master switch as a static (TestBench reads it by reflection, like the other mods' switch fields)
internal static class DlState { public static bool Enabled = true; }
