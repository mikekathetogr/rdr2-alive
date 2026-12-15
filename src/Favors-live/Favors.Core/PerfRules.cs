using System;
using System.Globalization;

namespace Favors.Core;

internal static class PerfRules
{
	internal sealed class Limiter
	{
		private int _winStart;

		private int _n;

		public int Max = 12;

		public bool Take(int now)
		{
			if (_winStart == 0 || now - _winStart >= 60000 || now - _winStart < 0)
			{
				_winStart = ((now == 0) ? 1 : now);
				_n = 0;
			}
			if (_n >= Max)
			{
				return false;
			}
			_n++;
			return true;
		}
	}

	public static bool RosterOnChange = true;

	public static bool StallLog = true;

	public static int StallMs = 50;

	public static int StallGapMs = 250;

	public static int Clamp(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	public static string FileSig(bool exists, long len, long writeTicks)
	{
		if (!exists)
		{
			return "-";
		}
		return len.ToString(CultureInfo.InvariantCulture) + ":" + writeTicks.ToString(CultureInfo.InvariantCulture);
	}

	public static bool NeedRead(bool onChange, bool force, string lastGoodSig, string sig)
	{
		if (!onChange || force)
		{
			return true;
		}
		if (sig == null || lastGoodSig == null)
		{
			return true;
		}
		return !string.Equals(sig, lastGoodSig, StringComparison.Ordinal);
	}

	public static string ReadLine(double ms, long worldBytes, long nemBytes, bool gameThread)
	{
		return "[PERF] roster read " + ms.ToString("0", CultureInfo.InvariantCulture) + " ms (world.json " + worldBytes / 1024 + " KB, nemeses.json " + nemBytes / 1024 + " KB) on the " + (gameThread ? "GAME THREAD" : "worker thread");
	}

	public static string StallTickLine(double ms, string topSection, double topMs)
	{
		return "[STALL] Favors tick took " + ms.ToString("0", CultureInfo.InvariantCulture) + " ms" + ((topSection != null) ? (" (longest part: " + topSection + " " + topMs.ToString("0", CultureInfo.InvariantCulture) + " ms)") : " (no single part this long)");
	}

	public static string StallGapLine(double gapMs, double prevTickMs)
	{
		return "[STALL] Favors got no tick for " + gapMs.ToString("0", CultureInfo.InvariantCulture) + " ms (own previous tick " + prevTickMs.ToString("0.0", CultureInfo.InvariantCulture) + " ms)" + ((prevTickMs * 4.0 < gapMs) ? ": the game was stopped, not this mod" : ": this mod's tick was long");
	}
}
