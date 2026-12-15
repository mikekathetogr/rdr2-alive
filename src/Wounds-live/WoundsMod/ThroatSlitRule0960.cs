namespace WoundsMod;

internal static class ThroatSlitRule0960
{
	public static bool Enabled = true;

	public const string KillText = "throat cut";

	public static bool Remap(bool on, bool byPlayer, bool noImpact, bool helpless, bool grapple, bool behindWindow, BodyPart part)
	{
		if (!on || !byPlayer || !noImpact)
		{
			return false;
		}
		if (part == BodyPart.Neck)
		{
			return false;
		}
		return helpless || grapple || behindWindow;
	}

	public static string Cause(string knifeKill)
	{
		if (knifeKill != null)
		{
			return "throat cut (" + knifeKill + ")";
		}
		return null;
	}

	public static string Judge(bool neckWound, bool otherKnifeWound, out string why)
	{
		if (neckWound && !otherKnifeWound)
		{
			why = null;
			return "PASS";
		}
		why = ((!neckWound) ? "no neck wound from the knife" : "a knife wound went somewhere other than the neck");
		return "FAIL";
	}
}
