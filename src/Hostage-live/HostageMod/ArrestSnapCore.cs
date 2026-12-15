using System.Globalization;

namespace HostageMod;

public static class ArrestSnapCore
{
	public static bool Enabled = true;

	public const float MaxMDefault = 2.5f;

	public static float MaxM = 2.5f;

	public static float ClampMaxM(float v)
	{
		if (!(v < 1f))
		{
			if (!(v > 10f))
			{
				return v;
			}
			return 10f;
		}
		return 1f;
	}

	public static bool UseScene(bool enabled, float distM, float maxM)
	{
		if (enabled)
		{
			return distM <= maxM;
		}
		return true;
	}

	public static string Log(int crew, int victim, float distM, bool scene, bool enabled)
	{
		return "[ARRESTSNAP] crew ped=" + crew + " was " + distM.ToString("0.0", CultureInfo.InvariantCulture) + " m from victim ped=" + victim + " at clip start: " + ((!enabled) ? "guard off (scene clip as before)" : (scene ? ("within " + MaxM.ToString("0.0", CultureInfo.InvariantCulture) + " m, scene clip kept") : "too far, clip played where he stands (no snap onto the victim)"));
	}
}
