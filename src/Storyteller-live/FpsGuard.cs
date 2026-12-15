// FpsGuard + CapState (pure, no game): the 60+ fps promise. Fed with real frame times (ms) by the script.
//  - one fps sample per completed second (frames * 1000 / ms), last 60 kept
//  - SPAWN is allowed only with headroom: smoothed fps (last 3 s) >= MinFps + HeadroomFps. A game that is capped at the floor (e.g. vsync 60: 95% of the last 20+ seconds sit within 1.5 fps of MinFps and
//    the median is at least MinFps - 0.5) is detected and the headroom is waived, so a capped game still gets its people.
//  - BACK-OFF is called for when the smoothed fps (last 3 s) sits more than 1.5 below MinFps: the caller then removes people one by one, no new person appears for BackoffSec, and the allowed
//    number (CapState) drops by a quarter of MaxPeds; it climbs back one at a time after 30 s of good fps.
//  - a hitch (one frame over 500 ms: loading screen, pause, alt-tab) is not counted as fps, but starts a 5 s spawn pause.
using System;
using System.Collections.Generic;

namespace Storyteller.Core;

internal sealed class FpsGuard
{
	public int MinFps = 60, HeadroomFps = 3, BackoffSec = 20; public bool On = true;
	private readonly List<double> _sec = new List<double>();
	private double _accMs; private int _accFrames;
	private long _pauseUntilMs; private long _backoffUntilMs;
	public int Hitches, Backoffs;

	public FpsGuard(int minFps = 60, int headroom = 3, int backoffSec = 20, bool on = true) { MinFps = minFps; HeadroomFps = headroom; BackoffSec = backoffSec; On = on; }

	public int Samples => _sec.Count;

	/// one frame of ms milliseconds finished at nowMs
	public void Frame(double ms, long nowMs)
	{
		if (ms <= 0) return;
		if (ms > 500) { Hitches++; _pauseUntilMs = nowMs + 5000; _accMs = 0; _accFrames = 0; return; }
		_accMs += ms; _accFrames++;
		if (_accMs >= 1000)
		{
			_sec.Add(_accFrames * 1000.0 / _accMs); _accMs = 0; _accFrames = 0;
			if (_sec.Count > 60) _sec.RemoveAt(0);
		}
	}

	public double Smoothed
	{
		get
		{
			int n = Math.Min(3, _sec.Count); if (n == 0) return 0;
			double s = 0; for (int i = _sec.Count - n; i < _sec.Count; i++) s += _sec[i];
			return s / n;
		}
	}

	public double Median
	{
		get
		{
			if (_sec.Count == 0) return 0;
			var a = new List<double>(_sec); a.Sort(); int m = a.Count / 2;
			return a.Count % 2 == 1 ? a[m] : (a[m - 1] + a[m]) / 2.0;
		}
	}

	/// 95th percentile of the second-samples (the best the game ever did lately)
	public double P95
	{
		get
		{
			if (_sec.Count == 0) return 0;
			var a = new List<double>(_sec); a.Sort(); int i = (int)Math.Floor(0.95 * (a.Count - 1)); return a[i];
		}
	}

	public bool LooksCapped => _sec.Count >= 20 && P95 <= MinFps + 1.5 && Median >= MinFps - 0.5;

	public bool Warm => _sec.Count >= 5;

	public bool CanSpawn(long nowMs)
	{
		if (!On) return true;
		if (!Warm) return false;
		if (nowMs < _pauseUntilMs || nowMs < _backoffUntilMs) return false;
		double s = Smoothed;
		if (LooksCapped) return s >= MinFps - 0.5;
		return s >= MinFps + HeadroomFps;
	}

	/// true while the game is below the floor (more than 1.5 fps below) - the caller removes people
	public bool BelowFloor => On && _sec.Count >= 3 && Smoothed < MinFps - 1.5;

	public void NoteBackoff(long nowMs) { Backoffs++; _backoffUntilMs = nowMs + BackoffSec * 1000L; }
	public bool InBackoff(long nowMs) => nowMs < _backoffUntilMs;
	public string Describe() => "fps " + Smoothed.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " (median " + Median.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + ", " + _sec.Count + " s)" + (LooksCapped ? " capped-game" : "") + (Warm ? "" : " warming up");
}

/// how many people are allowed right now: MaxPeds minus a penalty that grows on every back-off and shrinks 1 per 30 s of good fps
internal sealed class CapState
{
	public int Max; public int Penalty; private long _lastChangeMs;
	public CapState(int max) { Max = Math.Max(0, Math.Min(30, max)); }
	public int Effective => Math.Max(0, Max - Penalty);
	public void Backoff(long nowMs) { Penalty = Math.Min(Max, Penalty + Math.Max(1, Max / 4)); _lastChangeMs = nowMs; }
	public void Good(long nowMs) { if (Penalty > 0 && nowMs - _lastChangeMs >= 30000) { Penalty--; _lastChangeMs = nowMs; } }
}

