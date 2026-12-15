using System;
using System.Collections.Generic;
using System.Globalization;

namespace HostageMod;

public static class GritLogCore
{
	public sealed class Limiter
	{
		private sealed class E
		{
			public string Key;

			public int At;
		}

		private readonly Dictionary<int, E> _m = new Dictionary<int, E>();

		private int _winStart;

		private int _winCount;

		private int _dropped;

		public int Dropped => _dropped;

		public bool Allow(int ped, string key, int now, out string note)
		{
			note = null;
			if (now - _winStart >= 1000 || now < _winStart)
			{
				if (_dropped > 0)
				{
					note = "[GRIT-ALL] " + _dropped + " more decision(s) in the last second were not written (cap " + ClampCap(CapPerSec) + " lines/s; the verdicts themselves were unaffected)";
				}
				_winStart = now;
				_winCount = 0;
				_dropped = 0;
			}
			_m.TryGetValue(ped, out var e);
			bool num = e == null || e.Key != key;
			bool due = e == null || now - e.At >= ClampRepeat(RepeatMs) || now < e.At;
			if (!num && !due)
			{
				return false;
			}
			if (_winCount >= ClampCap(CapPerSec))
			{
				_dropped++;
				return false;
			}
			_winCount++;
			if (e == null)
			{
				if (_m.Count > 128)
				{
					_m.Clear();
				}
				e = (_m[ped] = new E());
			}
			e.Key = key;
			e.At = now;
			return true;
		}

		public void Forget(int ped)
		{
			_m.Remove(ped);
		}
	}

	public static bool Unified = true;

	public static bool HoldGate = true;

	public const int RepeatMsD = 3000;

	public const int CapPerSecD = 8;

	public static int RepeatMs = 3000;

	public static int CapPerSec = 8;

	public const string Tag = "[GRIT-ALL]";

	public static readonly string[] Paths = new string[4] { "hold-up", "injured-aim", "crew", "unarmed-beh" };

	public static int ClampRepeat(int v)
	{
		if (v >= 500)
		{
			if (v <= 30000)
			{
				return v;
			}
			return 30000;
		}
		return 500;
	}

	public static int ClampCap(int v)
	{
		if (v >= 1)
		{
			if (v <= 50)
			{
				return v;
			}
			return 50;
		}
		return 1;
	}

	public static string Key(string path, string verdict, int grit, int thr)
	{
		return path + "|" + verdict + "|" + grit + "|" + thr;
	}

	public static string HoldGateOf(string path, string verdict, int grit, int threshold, string why)
	{
		if (path == "unarmed-beh")
		{
			return "n/a";
		}
		if (verdict == "GIVES UP")
		{
			return "none";
		}
		if (verdict != "HOLDS")
		{
			return "n/a";
		}
		string w = why ?? "";
		if (w.StartsWith("stubborn - holds out", StringComparison.Ordinal))
		{
			return "stubborn";
		}
		if (w.StartsWith("gate: gun in hand, not enough pressure (", StringComparison.Ordinal))
		{
			int e = w.IndexOf(')', "gate: gun in hand, not enough pressure (".Length);
			return "pressure(" + ((e > "gate: gun in hand, not enough pressure (".Length) ? w.Substring("gate: gun in hand, not enough pressure (".Length, e - "gate: gun in hand, not enough pressure (".Length).Replace(" ", "") : "?") + ")";
		}
		if (w.StartsWith("gate: surround hold ", StringComparison.Ordinal))
		{
			int e2 = w.IndexOf(';', "gate: surround hold ".Length);
			return "surround-hold(" + ((e2 > "gate: surround hold ".Length) ? w.Substring("gate: surround hold ".Length, e2 - "gate: surround hold ".Length).Replace(" ", "") : "?") + ")";
		}
		if (grit >= 0 && threshold >= 0 && grit >= threshold)
		{
			return "grit>=threshold";
		}
		return "unknown";
	}

	public static string Line(string path, int ped, string cls, string armed, string personality, string verdict, int grit, int threshold, int mine, int his, int excludedRiders, string why, bool holdGate = false)
	{
		CultureInfo ci = CultureInfo.InvariantCulture;
		return "[GRIT-ALL] path=" + path + " ped=" + ped + " class=" + (string.IsNullOrEmpty(cls) ? "?" : cls) + " armed=" + (string.IsNullOrEmpty(armed) ? "?" : armed) + " personality=" + (string.IsNullOrEmpty(personality) ? "unrolled" : personality) + " verdict=" + verdict + " grit=" + ((grit < 0) ? "n/a" : grit.ToString(ci)) + " threshold=" + ((threshold < 0) ? "n/a" : threshold.ToString(ci)) + " numbers=" + ((mine < 0) ? "?" : mine.ToString(ci)) + " v " + ((his < 0) ? "?" : his.ToString(ci)) + " (yours v his; test riders excluded " + excludedRiders.ToString(ci) + ")" + (holdGate ? (" hold=" + HoldGateOf(path, verdict, grit, threshold, why)) : "") + " | " + why;
	}
}
