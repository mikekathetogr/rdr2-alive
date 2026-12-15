using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace OutfitMod;

internal static class GraveCamp
{
	public static bool On = true;

	public static float RadiusM = 35f;

	public const int LogGapMs = 10000;

	public static bool DigHere(bool on, bool campSet, float distToCamp)
	{
		return DigHere(on, campSet, distToCamp, RadiusM);
	}

	public static bool DigHere(bool on, bool campSet, float distToCamp, float radius)
	{
		if (!on)
		{
			return true;
		}
		if (!campSet)
		{
			return false;
		}
		if (float.IsNaN(distToCamp) || distToCamp < 0f)
		{
			return false;
		}
		return distToCamp <= radius;
	}

	public static bool BeyondRadius(bool on, bool campSet, float distToCamp, float radius)
	{
		if (on && campSet && !float.IsNaN(distToCamp))
		{
			return distToCamp > radius;
		}
		return false;
	}

	public static List<string> Labels(List<string> labels, bool digHere)
	{
		if (!digHere)
		{
			return labels.Where((string l) => !l.StartsWith("Dig a grave here")).ToList();
		}
		return labels;
	}

	public static string ShownLine(bool campSet, float distToCamp, float radius, bool enabled, int body)
	{
		return "[GRAVE] Dig a grave here shown: camp " + (campSet ? "set" : "no") + ", dist " + distToCamp.ToString("0.0", CultureInfo.InvariantCulture) + " m, radius " + radius.ToString("0.0", CultureInfo.InvariantCulture) + " m, GraveAtCamp.Enabled=" + (enabled ? "true" : "false") + ((body != 0) ? (", body " + body) : "");
	}

	public static string LeakLine(bool campSet, float distToCamp, float radius, int body)
	{
		return "[GRAVE] Dig a grave here blocked (beyond radius): camp " + (campSet ? "set" : "no") + ", dist " + distToCamp.ToString("0.0", CultureInfo.InvariantCulture) + " m, radius " + radius.ToString("0.0", CultureInfo.InvariantCulture) + " m, GraveAtCamp.Enabled=true" + ((body != 0) ? (", body " + body) : "");
	}

	public static bool ShouldLog(int now, int lastAt, int lastBody, int body, int gapMs = 10000)
	{
		if (lastAt == 0)
		{
			return true;
		}
		if (body != lastBody)
		{
			return true;
		}
		return now - lastAt >= gapMs;
	}
}
