using System.Globalization;

namespace OutfitMod;

internal static class Bug90Perf
{
	internal sealed class StallLimiter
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

	public static bool DrawCache = true;

	public static int DrawCacheMs = 250;

	public static bool CullGateOn = true;

	public static int CullSettleMs = 3000;

	public static int CullMinIntervalMs = 10000;

	public static int CullLoopMax = 3;

	public static int CullLoopPauseMs = 120000;

	public static bool StallLog = true;

	public static int StallMs = 50;

	public static int StallGapMs = 250;

	public static int ClampInt(int v, int lo, int hi)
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

	public static bool Fresh(int now, int at, int ttlMs)
	{
		if (at != 0 && now - at >= 0)
		{
			return now - at < ttlMs;
		}
		return false;
	}

	public static string CfgLine()
	{
		return "[BUG90] cfg: CmdDrawCache=" + DrawCache + " (" + DrawCacheMs + " ms) | Law.CullGate=" + CullGateOn + " (settle " + CullSettleMs + " ms, 1 cull per " + CullMinIntervalMs + " ms, loop " + CullLoopMax + " -> pause " + CullLoopPauseMs + " ms) | StallLog=" + StallLog + " (tick > " + StallMs + " ms, gap > " + StallGapMs + " ms)";
	}

	public static string StallTickLine(string mod, double ms, string topSec, double topMs)
	{
		return "[STALL] " + mod + " tick took " + ms.ToString("0", CultureInfo.InvariantCulture) + " ms" + ((topSec != null) ? (" (longest timed section: " + topSec + " " + topMs.ToString("0", CultureInfo.InvariantCulture) + " ms)") : " (no timed section was this long: untimed code)");
	}

	public static string StallGapLine(string mod, double gapMs, double prevTickMs)
	{
		return "[STALL] " + mod + " got no tick for " + gapMs.ToString("0", CultureInfo.InvariantCulture) + " ms (own previous tick " + prevTickMs.ToString("0.0", CultureInfo.InvariantCulture) + " ms)" + ((prevTickMs * 4.0 < gapMs) ? ": the game was stopped, not this mod" : ": this mod's tick was long");
	}
}
