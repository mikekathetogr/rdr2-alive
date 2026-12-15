using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace OutfitMod;

internal static class TickProf
{
	private static long _sum;

	private static long _max;

	private static long _frames;

	private static long _over1;

	private static long _over4;

	private static long _windowStart;

	private static int _g0;

	private static int _g2;

	private static readonly long Ms1 = Stopwatch.Frequency / 1000;

	private static readonly long Ms4 = Stopwatch.Frequency / 250;

	private static long _lastBegin;

	private static double _prevTickMs;

	private static readonly long[] _frameSec = new long[20];

	private static readonly Bug90Perf.StallLimiter _stallLim = new Bug90Perf.StallLimiter();

	private static long _lap;

	public static readonly string[] SecNames = new string[20]
	{
		"keys/hub", "guardian", "start/nemesis", "state", "L:turf/clock", "L:scankills", "L:posse", "L:raid..world", "L:camp..release", "L:word/body",
		"L:rest", "prompts", "msgs/store", "draw", "p:menus", "p:frame0773", "p:holdfire", "p:frame0774", "p:shopscan(in prompts)", "p:scanNear(in frame0773)"
	};

	private static readonly long[] _secSum = new long[20];

	private static readonly long[] _secMax = new long[20];

	public static bool SecOn = true;

	public static Func<string> Extra;

	public static long Begin()
	{
		_lap = Stopwatch.GetTimestamp();
		if (Bug90Perf.StallLog)
		{
			StallBegin(_lap);
		}
		return _lap;
	}

	private static void StallBegin(long now)
	{
		try
		{
			if (_lastBegin != 0L)
			{
				double gap = (double)(now - _lastBegin) * 1000.0 / (double)Stopwatch.Frequency;
				if (gap > (double)Bug90Perf.StallGapMs && _stallLim.Take(Environment.TickCount))
				{
					Log.Info(Bug90Perf.StallGapLine("Outfit", gap, _prevTickMs));
				}
			}
			_lastBegin = now;
			Array.Clear(_frameSec, 0, _frameSec.Length);
		}
		catch
		{
		}
	}

	private static void StallEnd(string mod, long d)
	{
		try
		{
			double ms = (_prevTickMs = (double)d * 1000.0 / (double)Stopwatch.Frequency);
			if (ms <= (double)Bug90Perf.StallMs || !_stallLim.Take(Environment.TickCount))
			{
				return;
			}
			int top = -1;
			long best = 0L;
			for (int i = 0; i < _frameSec.Length; i++)
			{
				if (_frameSec[i] > best)
				{
					best = _frameSec[i];
					top = i;
				}
			}
			double topMs = (double)best * 1000.0 / (double)Stopwatch.Frequency;
			Log.Info(Bug90Perf.StallTickLine(mod, ms, (top >= 0 && topMs * 2.0 >= ms) ? SecNames[top] : null, topMs));
		}
		catch
		{
		}
	}

	public static void Lap(int i)
	{
		_lap = Sec(i, _lap);
	}

	public static long Sec(int i, long t0)
	{
		long now = Stopwatch.GetTimestamp();
		if (!SecOn)
		{
			return now;
		}
		long d = now - t0;
		if (Bug90Perf.StallLog)
		{
			_frameSec[i] += d;
		}
		_secSum[i] += d;
		if (d > _secMax[i])
		{
			_secMax[i] = d;
		}
		return now;
	}

	private static void LogSections(long frames)
	{
		if (!SecOn)
		{
			return;
		}
		CultureInfo ci = CultureInfo.InvariantCulture;
		int[] idx = new int[_secSum.Length];
		for (int j = 0; j < idx.Length; j++)
		{
			idx[j] = j;
		}
		Array.Sort(idx, (int a, int b) => _secSum[b].CompareTo(_secSum[a]));
		StringBuilder sb = new StringBuilder("perf: sections (avg / worst ms):");
		for (int k = 0; k < 12 && k < idx.Length; k++)
		{
			int i = idx[k];
			if (_secSum[i] == 0L)
			{
				break;
			}
			sb.Append(' ').Append(SecNames[i]).Append(' ')
				.Append(((double)_secSum[i] * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, frames)).ToString("0.000", ci))
				.Append('/')
				.Append(((double)_secMax[i] * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", ci))
				.Append(',');
		}
		Log.Info(sb.ToString().TrimEnd(','));
		Array.Clear(_secSum, 0, _secSum.Length);
		Array.Clear(_secMax, 0, _secMax.Length);
	}

	public static void End(long t0, string mod)
	{
		long now = Stopwatch.GetTimestamp();
		long d = now - t0;
		if (Bug90Perf.StallLog)
		{
			StallEnd(mod, d);
		}
		_sum += d;
		_frames++;
		if (d > _max)
		{
			_max = d;
		}
		if (d > Ms1)
		{
			_over1++;
		}
		if (d > Ms4)
		{
			_over4++;
		}
		if (_windowStart == 0L)
		{
			_windowStart = now;
			_g0 = GC.CollectionCount(0);
			_g2 = GC.CollectionCount(2);
		}
		else
		{
			if (now - _windowStart < Stopwatch.Frequency * 60)
			{
				return;
			}
			double secs = (double)(now - _windowStart) / (double)Stopwatch.Frequency;
			int g0 = GC.CollectionCount(0);
			int g = GC.CollectionCount(2);
			try
			{
				Log.Info("perf: " + mod + " tick avg " + ((double)_sum * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, _frames)).ToString("0.000", CultureInfo.InvariantCulture) + " ms, worst " + ((double)_max * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", CultureInfo.InvariantCulture) + " ms, " + _frames + " frames (" + ((double)_frames / secs).ToString("0", CultureInfo.InvariantCulture) + "/s), >1ms " + _over1 + ", >4ms " + _over4 + " | process GCs this minute: gen0 " + (g0 - _g0) + ", gen2 " + (g - _g2));
				LogSections(_frames);
				if (Extra != null)
				{
					try
					{
						string x = Extra();
						if (!string.IsNullOrEmpty(x))
						{
							Log.Info("perf: " + x);
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			_sum = 0L;
			_max = 0L;
			_frames = 0L;
			_over1 = 0L;
			_over4 = 0L;
			_windowStart = now;
			_g0 = g0;
			_g2 = g;
		}
	}
}
