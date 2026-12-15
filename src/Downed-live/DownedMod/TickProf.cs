using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace DownedMod;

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

	private static long _lap;

	public static readonly string[] SecNames = new string[4] { "keys/hold", "start", "wounds-bridge", "main" };

	private static readonly long[] _secSum = new long[4];

	private static readonly long[] _secMax = new long[4];

	public static bool SecOn = true;

	public static Func<string> Extra;

	public static long Begin()
	{
		_lap = Stopwatch.GetTimestamp();
		return _lap;
	}

	public static void Lap(int i)
	{
		_lap = Sec(i, _lap);
	}

	public static long Sec(int i, long t0)
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (!SecOn)
		{
			return timestamp;
		}
		long num = timestamp - t0;
		_secSum[i] += num;
		if (num > _secMax[i])
		{
			_secMax[i] = num;
		}
		return timestamp;
	}

	private static void LogSections(long frames)
	{
		if (!SecOn)
		{
			return;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		int[] array = new int[_secSum.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i;
		}
		Array.Sort(array, (int a, int b) => _secSum[b].CompareTo(_secSum[a]));
		StringBuilder stringBuilder = new StringBuilder("perf: sections (avg / worst ms):");
		for (int j = 0; j < 8 && j < array.Length; j++)
		{
			int num = array[j];
			if (_secSum[num] == 0L)
			{
				break;
			}
			stringBuilder.Append(' ').Append(SecNames[num]).Append(' ')
				.Append(((double)_secSum[num] * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, frames)).ToString("0.000", invariantCulture))
				.Append('/')
				.Append(((double)_secMax[num] * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", invariantCulture))
				.Append(',');
		}
		Log.Info(stringBuilder.ToString().TrimEnd(','));
		Array.Clear(_secSum, 0, _secSum.Length);
		Array.Clear(_secMax, 0, _secMax.Length);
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
		else
		{
			if (timestamp - _windowStart < Stopwatch.Frequency * 60)
			{
				return;
			}
			double num2 = (double)(timestamp - _windowStart) / (double)Stopwatch.Frequency;
			int num3 = GC.CollectionCount(0);
			int num4 = GC.CollectionCount(2);
			try
			{
				Log.Info("perf: " + mod + " tick avg " + ((double)_sum * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, _frames)).ToString("0.000", CultureInfo.InvariantCulture) + " ms, worst " + ((double)_max * 1000.0 / (double)Stopwatch.Frequency).ToString("0.0", CultureInfo.InvariantCulture) + " ms, " + _frames + " frames (" + ((double)_frames / num2).ToString("0", CultureInfo.InvariantCulture) + "/s), >1ms " + _over1 + ", >4ms " + _over4 + " | process GCs this minute: gen0 " + (num3 - _g0) + ", gen2 " + (num4 - _g2));
				LogSections(_frames);
				if (Extra != null)
				{
					try
					{
						string text = Extra();
						if (!string.IsNullOrEmpty(text))
						{
							Log.Info("perf: " + text);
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
			_windowStart = timestamp;
			_g0 = num3;
			_g2 = num4;
		}
	}
}
