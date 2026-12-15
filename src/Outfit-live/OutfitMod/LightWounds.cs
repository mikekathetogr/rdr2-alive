using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class LightWounds
{
	public static bool Enabled = true;

	public const int MaxPasses = 2;

	public const string SkipTag = "[HEALSKIP]";

	public const string PassTag = "[LIGHTHEAL]";

	public static bool Pass(bool enabled, bool crewOrCaptive, bool hasFieldTreatment, int passesUsed, float sev, float minSev)
	{
		if (enabled && crewOrCaptive && hasFieldTreatment && passesUsed >= 0 && passesUsed < 2)
		{
			return sev < minSev;
		}
		return false;
	}

	public static string UnderReason(bool crewOrCaptive, bool hasFieldTreatment, int passesUsed)
	{
		if (!crewOrCaptive)
		{
			return "not crew or a captive";
		}
		if (!hasFieldTreatment)
		{
			return "nothing a rider can treat in the field";
		}
		if (passesUsed >= 2)
		{
			return "both light passes used (" + 2 + ")";
		}
		return null;
	}

	private static string Sev(float s)
	{
		return s.ToString("0.00", CultureInfo.InvariantCulture);
	}

	public static string SkipLine(int ped, string who, string reason, float sev, float minSev)
	{
		return "[HEALSKIP] ped " + ped + " (" + who + ") skipped: " + reason + "; Severity() " + Sev(sev) + " (treat threshold " + Sev(minSev) + ")";
	}

	public static string PassLine(int ped, string who, float sev, float minSev, string treatment, int pass)
	{
		return "[LIGHTHEAL] ped " + ped + " (" + who + "): Severity() " + Sev(sev) + " is under the threshold " + Sev(minSev) + " but a rider can " + treatment + " - light pass " + pass + "/" + 2;
	}

	public static bool FirstTime(HashSet<string> seen, int ped, string reason)
	{
		if (seen.Count > 256)
		{
			seen.Clear();
		}
		return seen.Add(ped + "|" + reason);
	}
}
