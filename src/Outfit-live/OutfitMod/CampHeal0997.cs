using System.Globalization;

namespace OutfitMod;

internal static class CampHeal0997
{
	public static bool Enabled = true;

	public static bool IsPatient(bool enabled, bool exists, bool dead, bool mounted, float distToCampM, float rangeM)
	{
		if (enabled && exists && !dead && !mounted)
		{
			return distToCampM <= rangeM;
		}
		return false;
	}

	public static string Line(string who, float sev, float dist)
	{
		return "[CAMPHEAL] " + who + " is hurt at camp (sev " + sev.ToString("0.00", CultureInfo.InvariantCulture) + ", " + dist.ToString("0", CultureInfo.InvariantCulture) + " m from camp) - on the camp medic's list";
	}
}
