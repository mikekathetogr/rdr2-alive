using System.Globalization;

namespace OutfitMod;

internal static class IndoorWalk07410
{
	public static bool Enabled = true;

	public const float DefaultBlend = 3f;

	public const float MinLiftBlend = 2f;

	public static float BlendValue = 3f;

	public const string OffLine = "[INDOORWALK] off: left the interior, mounted, in a vehicle, dead or down - vanilla movement as before";

	public static bool ShouldLift(bool enabled, bool indoors, bool onFoot, bool inVehicle, bool alive, bool downed)
	{
		if (enabled && indoors && onFoot && !inVehicle && alive)
		{
			return !downed;
		}
		return false;
	}

	public static float Blend(float requested)
	{
		if (float.IsNaN(requested) || float.IsInfinity(requested) || requested < 2f)
		{
			return 3f;
		}
		if (!(requested > 3f))
		{
			return requested;
		}
		return 3f;
	}

	public static string CfgLine()
	{
		return "[INDOORWALK] cfg [IndoorWalk] AllowRun=" + (Enabled ? "true" : "false") + " Blend=" + BlendValue.ToString("0.#", CultureInfo.InvariantCulture) + (Enabled ? " (vanilla indoor walk cap lifted for YOU only while inside an interior, on foot)" : " (= 0.7.409: vanilla indoor walk stays)");
	}

	public static string OnLine(int interior)
	{
		return "[INDOORWALK] on: inside interior " + interior + " - vanilla indoor walk cap lifted for you (blend " + BlendValue.ToString("0.#", CultureInfo.InvariantCulture) + ")";
	}
}
