using System;
using System.Globalization;

namespace OutfitMod;

internal static class BleedFirst
{
	public static bool Enabled = true;

	public static float Severity = 0.4f;

	public const string LogTag = "[BLEEDFIRST]";

	public static float ClampSev(float v)
	{
		return Math.Max(0.05f, Math.Min(1f, v));
	}

	public static bool Bleeding(bool enabled, bool downed, float sev, float threshold)
	{
		if (enabled)
		{
			if (!downed)
			{
				return sev >= threshold;
			}
			return true;
		}
		return false;
	}

	public static string Line(string where, int ped, bool downed, float sev)
	{
		return "[BLEEDFIRST] ped " + ped + " (" + (downed ? "down" : "standing") + ", sev " + sev.ToString("0.00", CultureInfo.InvariantCulture) + ") is bleeding: " + ((where == "heal") ? "the heal goes before the tie" : "counted as a patient by the fight-time check");
	}

	public static string Seen(int ped, string pulse, float sev, float dist)
	{
		return "ped " + ped + " pulse=" + (string.IsNullOrEmpty(pulse) ? "?" : pulse) + " sev=" + sev.ToString("0.00", CultureInfo.InvariantCulture) + " " + dist.ToString("0", CultureInfo.InvariantCulture) + "m";
	}

	public static string CfgLine(bool enabled, float sev)
	{
		return "[BLEEDFIRST] " + (enabled ? ("on: a captive with severity >= " + sev.ToString("0.00", CultureInfo.InvariantCulture) + " (or down) is healed before he is tied and seen by the fight-time check") : "off = 0.7.376");
	}
}
