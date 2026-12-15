using System;

namespace OutfitMod;

internal static class WitnessReact
{
	public static bool Enabled = false;

	public static int Pct = 70;

	public static int FaceMs = 4000;

	public static int MaxPerEvent = 3;

	public static float RangeM = 30f;

	public const string LogTag = "[WITREACT]";

	public const string GangShout = "GENERIC_ANGRY_SHOUT";

	public static int ClampPct(int v)
	{
		return Math.Max(0, Math.Min(100, v));
	}

	public static int ClampFace(int v)
	{
		return Math.Max(500, Math.Min(15000, v));
	}

	public static int ClampMax(int v)
	{
		return Math.Max(0, Math.Min(8, v));
	}

	public static float ClampRange(float v)
	{
		return Math.Max(3f, Math.Min(80f, v));
	}

	public static bool Should(bool enabled, bool silentOrStays, bool joined, float distM, float rangeM, int reactedSoFar, int maxPerEvent, int roll, int pct)
	{
		if (enabled && silentOrStays && !joined && distM <= rangeM && reactedSoFar < maxPerEvent)
		{
			return roll < ClampPct(pct);
		}
		return false;
	}

	public static string Shout(string witnessType)
	{
		if (!(witnessType == "gang"))
		{
			return null;
		}
		return "GENERIC_ANGRY_SHOUT";
	}

	public static string Line(string name, string type, string shout)
	{
		return "[WITREACT] " + name + " (" + type + ") turns to face you" + ((shout != null) ? (" (shout " + shout + ")") : "");
	}

	public static string CfgLine(bool enabled)
	{
		return "[WITREACT] " + (enabled ? ("on: a witness who stays turns to face you for " + FaceMs + " ms, gang men shout, up to " + MaxPerEvent + " per event, " + Pct + " %, within " + (int)RangeM + " m") : "off (default): witnesses react only through the existing jump-in / tell logic");
	}
}
