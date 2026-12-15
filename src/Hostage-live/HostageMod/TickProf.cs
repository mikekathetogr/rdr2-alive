using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace HostageMod;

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

	public static readonly string[] SecNames = new string[16]
	{
		"start/keys", "holdup", "prompts", "guards", "cuffs", "disarm", "unhorse", "rob", "surrender", "pin",
		"heldbus", "beat", "interrogate", "pickup", "logic", "draw"
	};

	private static readonly long[] _secSum = new long[16];

	private static readonly long[] _secMax = new long[16];

	public static bool SecOn = true;

	public static Func<int> Active;

	public static int CapMax = 0;

	public static bool CapLog = true;

	private static int _activeMax;

	private static int _bandLogged;

	private static long _lastSample;

	public static Func<string> Extra;

	public static long Begin()
	{
		return Stopwatch.GetTimestamp();
	}

	public static long Sec(int i, long t0)
	{
		long now = Stopwatch.GetTimestamp();
		if (!SecOn)
		{
			return now;
		}
		long d = now - t0;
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
		for (int k = 0; k < 6 && k < idx.Length; k++)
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
		_sum += d;
		_frames++;
		if (d > _max)
		{
			_max = d;
		}
		if (CapLog && Active != null && now - _lastSample >= Stopwatch.Frequency)
		{
			_lastSample = now;
			try
			{
				int a = Active();
				if (a > _activeMax)
				{
					_activeMax = a;
				}
				int bd = MaxHostagesRules.Band(a);
				if (bd > _bandLogged)
				{
					_bandLogged = bd;
					Log.Info(MaxHostagesRules.CapLine(a, CapMax, (double)_sum * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, _frames), (double)_max * 1000.0 / (double)Stopwatch.Frequency, _frames));
				}
				else if (bd < _bandLogged && a < 12)
				{
					_bandLogged = bd;
				}
			}
			catch
			{
			}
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
				if (CapLog && _activeMax >= 12)
				{
					Log.Info(MaxHostagesRules.CapLine(_activeMax, CapMax, (double)_sum * 1000.0 / (double)Stopwatch.Frequency / (double)Math.Max(1L, _frames), (double)_max * 1000.0 / (double)Stopwatch.Frequency, _frames));
				}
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
			_activeMax = 0;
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
