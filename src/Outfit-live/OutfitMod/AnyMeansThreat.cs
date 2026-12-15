using System;
using System.Globalization;

namespace OutfitMod;

internal static class AnyMeansThreat
{
	public static float ThreatM = 6f;

	public const string LogTag = "[ANYMEANS]";

	public static float ClampM(float v)
	{
		if (!float.IsNaN(v))
		{
			return Math.Max(0f, Math.Min(30f, v));
		}
		return 6f;
	}

	public static bool Holds(float threatM, float nearestM)
	{
		if (threatM > 0f && nearestM >= 0f)
		{
			return nearestM <= threatM;
		}
		return false;
	}

	public static string Action(string coverFirstAction)
	{
		if (!(coverFirstAction == "tie") && !string.IsNullOrEmpty(coverFirstAction))
		{
			return coverFirstAction;
		}
		return "cover";
	}

	public static string Line(string rider, string captive, float nearestM, float threatM)
	{
		return "[ANYMEANS] " + rider + " does not walk in to tie " + captive + ": an armed man is " + nearestM.ToString("0.0", CultureInfo.InvariantCulture) + " m from him (limit " + threatM.ToString("0.#", CultureInfo.InvariantCulture) + " m) - covering until he is gone";
	}

	public static string CfgLine(float threatM)
	{
		return "[ANYMEANS] " + ((threatM > 0f) ? ("on: any-means riders do not walk into an armed man within " + threatM.ToString("0.#", CultureInfo.InvariantCulture) + " m") : "off = 0.7.379");
	}
}
