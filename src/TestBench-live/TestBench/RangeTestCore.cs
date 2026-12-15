using System;
using System.Globalization;

namespace TestBench;

internal static class RangeTestCore
{
	public static bool Enabled = true;

	public const int WatchMs = 95000;

	public const int SettleMs = 3000;

	public const int TieAtMs = 5000;

	public const int LogEveryMs = 5000;

	public const float LimitMinM = 0f;

	public static float ClampDist(float m)
	{
		return Math.Max(20f, Math.Min(90f, m));
	}

	public static float ParseDist(string a)
	{
		if (float.TryParse((a ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return ClampDist(result);
		}
		return -1f;
	}

	public static bool ExpectHeal(float dist, float healM)
	{
		if (!(healM <= 0f))
		{
			return dist <= healM;
		}
		return true;
	}

	public static bool ExpectTie(float dist, float tieM)
	{
		if (!(tieM <= 0f))
		{
			return dist <= tieM;
		}
		return true;
	}

	public static bool Good(bool expect, bool reached)
	{
		return expect == reached;
	}

	public static string Line(bool pass, float dist, float healM, float tieM, bool healStarted, bool healDone, int healSec, bool tied, int tieSec, bool expectHeal, bool expectTie, bool postFight, string note)
	{
		string text = dist.ToString("0", CultureInfo.InvariantCulture);
		return "[RANGETEST] " + (pass ? "PASS " : "FAIL ") + text + " m: heal range " + F(healM) + " m (" + (expectHeal ? "must reach" : "out of range, must stay away") + "): wounded captive " + (healStarted ? "medic sent" : "no medic") + (healDone ? (", treated in " + healSec + " s") : ", not treated") + "; tie-all range " + F(tieM) + " m (" + (expectTie ? "must reach" : "out of range, must stay away") + "): surrendered man " + (tied ? ("tied in " + tieSec + " s") : "not tied") + "; post-fight check " + (postFight ? "ran" : "did not run") + (string.IsNullOrEmpty(note) ? "" : (" - " + note));
	}

	public static string Screen(float dist, int sec, bool healStarted, bool healDone, bool tied, float healM, float tieM)
	{
		return "Range " + dist.ToString("0", CultureInfo.InvariantCulture) + " m (heal " + F(healM) + " / tie " + F(tieM) + "), " + sec + " s: wounded captive " + (healDone ? "TREATED" : (healStarted ? "medic on the way" : "waiting")) + ", surrendered man " + (tied ? "TIED" : "waiting");
	}

	public static string StartText(float dist, float healM, float tieM)
	{
		return "Range test " + dist.ToString("0", CultureInfo.InvariantCulture) + " m: heal range " + F(healM) + " m, tie-all range " + F(tieM) + " m. A wounded man and a surrendered man go " + dist.ToString("0", CultureInfo.InvariantCulture) + " m ahead of you; watch whether your riders reach them.";
	}

	private static string F(float v)
	{
		if (!(v <= 0f))
		{
			return v.ToString("0", CultureInfo.InvariantCulture);
		}
		return "?";
	}
}
