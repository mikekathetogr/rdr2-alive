using System;
using System.Diagnostics;
using System.Globalization;
using Favors.Core;

namespace Favors.Game;

internal static class StallWatch
{
	private static readonly string[] Names = new string[6] { "roster", "tb-hook", "think", "save", "lane+missions", "keys+panel/overlay" };

	private static readonly long[] _part = new long[8];

	private static readonly long[] _minMax = new long[8];

	private static long _t0;

	private static long _lap;

	private static long _lastBegin;

	private static long _sum;

	private static long _max;

	private static long _frames;

	private static long _winStart;

	private static double _prevMs;

	private static readonly PerfRules.Limiter _lim = new PerfRules.Limiter();

	public static int RosterReads;

	public static int RosterSkips;

	public static long RosterReadMs;

	public static long RosterReadMaxMs;

	public static void Begin()
	{
		if (!PerfRules.StallLog)
		{
			return;
		}
		try
		{
			long timestamp = Stopwatch.GetTimestamp();
			if (_lastBegin != 0L)
			{
				double num = (double)(timestamp - _lastBegin) * 1000.0 / (double)Stopwatch.Frequency;
				if (num > (double)PerfRules.StallGapMs && _lim.Take(Environment.TickCount))
				{
					Log.Info(PerfRules.StallGapLine(num, _prevMs));
				}
			}
			_lastBegin = timestamp;
			_t0 = timestamp;
			_lap = timestamp;
			Array.Clear(_part, 0, _part.Length);
		}
		catch
		{
		}
	}

	public static void Lap(int i)
	{
		if (!PerfRules.StallLog || _t0 == 0L)
		{
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		long num = timestamp - _lap;
		_lap = timestamp;
		if (i >= 0 && i < _part.Length)
		{
			_part[i] += num;
			if (_part[i] > _minMax[i])
			{
				_minMax[i] = _part[i];
			}
		}
	}

	public static void End()
	{
		if (!PerfRules.StallLog || _t0 == 0L)
		{
			return;
		}
		try
		{
			long timestamp = Stopwatch.GetTimestamp();
			long num = timestamp - _t0;
			double num2 = (_prevMs = (double)num * 1000.0 / (double)Stopwatch.Frequency);
			_sum += num;
			_frames++;
			if (num > _max)
			{
				_max = num;
			}
			if (num2 > (double)PerfRules.StallMs && _lim.Take(Environment.TickCount))
			{
				int num3 = -1;
				long num4 = 0L;
				for (int i = 0; i < Names.Length; i++)
				{
					if (_part[i] > num4)
					{
						num4 = _part[i];
						num3 = i;
					}
				}
				double num5 = (double)num4 * 1000.0 / (double)Stopwatch.Frequency;
				Log.Info(PerfRules.StallTickLine(num2, (num3 >= 0 && num5 * 2.0 >= num2) ? Names[num3] : null, num5));
			}
			if (_winStart == 0L)
			{
				_winStart = timestamp;
			}
			else
			{
				if (timestamp - _winStart < Stopwatch.Frequency * 60)
				{
					return;
				}
				double num6 = (double)(timestamp - _winStart) / (double)Stopwatch.Frequency;
				string text = "";
				for (int j = 0; j < Names.Length; j++)
				{
					if ((double)_minMax[j] * 1000.0 / (double)Stopwatch.Frequency >= 1.0)
					{
						text = text + " " + Names[j] + " worst " + ((double)_minMax[j] * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", CultureInfo.InvariantCulture) + " ms,";
					}
				}
				Log.Info("perf: Favors tick avg " + ((double)_sum * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, _frames)).ToString("0.000", CultureInfo.InvariantCulture) + " ms, worst " + ((double)_max * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", CultureInfo.InvariantCulture) + " ms, " + _frames + " frames (" + ((double)_frames / num6).ToString("0", CultureInfo.InvariantCulture) + "/s) | roster: " + RosterReads + " read(s) avg " + ((RosterReads > 0) ? (RosterReadMs / RosterReads) : 0) + " ms worst " + RosterReadMaxMs + " ms, " + RosterSkips + " skipped (unchanged)" + ((text.Length > 0) ? (" |" + text.TrimEnd(',')) : ""));
				_sum = 0L;
				_max = 0L;
				_frames = 0L;
				_winStart = timestamp;
				Array.Clear(_minMax, 0, _minMax.Length);
				RosterReads = 0;
				RosterSkips = 0;
				RosterReadMs = 0L;
				RosterReadMaxMs = 0L;
			}
		}
		catch
		{
		}
	}
}
