using System;

namespace OutfitMod;

internal static class WitnessRescan
{
	public static bool Enabled = true;

	public static int RescanMs = 3000;

	public const int MinMs = 500;

	public const int MaxMs = 60000;

	public const string LogTag = "[WORDRESCAN]";

	public static int Clamp(int ms)
	{
		if (ms > 0)
		{
			return Math.Max(500, Math.Min(60000, ms));
		}
		return 0;
	}

	public static int Interval(bool enabled, int ms)
	{
		if (!enabled)
		{
			return 0;
		}
		return Clamp(ms);
	}

	public static bool Due(bool enabled, int intervalMs, bool wanted, int now, int lastAt, int witnesses, int maxWitnesses)
	{
		int iv = Interval(enabled, intervalMs);
		if (iv <= 0 || !wanted)
		{
			return false;
		}
		if (witnesses >= maxWitnesses)
		{
			return false;
		}
		if (lastAt != 0)
		{
			return now - lastAt >= iv;
		}
		return true;
	}

	public static bool Reopen(bool enabled, string state, string via, int newReporters)
	{
		if (enabled && state == "done" && string.IsNullOrEmpty(via))
		{
			return newReporters > 0;
		}
		return false;
	}

	public static string ScanLine(int evId, int scanNo, int added, int total, int jumped, int reporters, bool reopened)
	{
		return "[WORDRESCAN] event #" + evId + " re-scan " + scanNo + ": +" + added + " witness(es) (total " + total + ", " + jumped + " jumped you, " + reporters + " will tell)" + (reopened ? " - event reopened for the late report" : "");
	}

	public static string CfgLine(bool enabled, int ms)
	{
		return "[WORDRESCAN] " + ((enabled && Clamp(ms) > 0) ? ("on, a beating re-scans for witnesses every " + Clamp(ms) + " ms") : "off = 0.7.373 (witnesses are looked for once, at the first punch)");
	}

	public static string Status(bool enabled, int ms, int scans, int added)
	{
		return "[WORDRESCAN] " + ((enabled && Clamp(ms) > 0) ? "on" : "off") + ", interval " + Clamp(ms) + " ms, re-scans " + scans + ", witnesses found by them " + added;
	}
}
