using System;
using System.Diagnostics;
using System.Globalization;

namespace WoundsMod;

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

	public static long Begin()
	{
		return Stopwatch.GetTimestamp();
	}

	public static void End(long t0, string mod)
	{
		long timestamp = Stopwatch.GetTimestamp();
		long num = timestamp - t0;
		_sum += num;
		_frames++;
		if (num > _max)
		{
			_max = num;
		}
		if (num > Ms1)
		{
			_over1++;
		}
		if (num > Ms4)
		{
			_over4++;
		}
		if (_windowStart == 0L)
		{
			_windowStart = timestamp;
			_g0 = GC.CollectionCount(0);
			_g2 = GC.CollectionCount(2);
		}
		else if (timestamp - _windowStart >= Stopwatch.Frequency * 60)
		{
			double num2 = (double)(timestamp - _windowStart) / (double)Stopwatch.Frequency;
			int num3 = GC.CollectionCount(0);
			int num4 = GC.CollectionCount(2);
			try
			{
				Log.Info("perf: " + mod + " tick avg " + ((double)_sum * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, _frames)).ToString("0.000", CultureInfo.InvariantCulture) + " ms, worst " + ((double)_max * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", CultureInfo.InvariantCulture) + " ms, " + _frames + " frames (" + ((double)_frames / num2).ToString("0", CultureInfo.InvariantCulture) + "/s), >1ms " + _over1 + ", >4ms " + _over4 + " | process GCs this minute: gen0 " + (num3 - _g0) + ", gen2 " + (num4 - _g2));
			}
			catch
			{
			}
			_sum = 0L;
			_max = 0L;
			_frames = 0L;
			_over1 = 0L;
			_over4 = 0L;
			_windowStart = timestamp;
			_g0 = num3;
			_g2 = num4;
		}
	}
}
