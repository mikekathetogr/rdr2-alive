namespace WoundsMod;

internal static class BodyShotRule
{
	public static bool Enabled = true;

	public static int SpineDownHits = 2;

	public static float SpineDownBloodPct = 20f;

	public static int StaggerMinMs = 900;

	public static int StaggerMaxMs = 1500;

	public static bool SpineDowns(bool on, int spineWounds, float bloodLostPct, bool alreadyDown)
	{
		if (!(!on || alreadyDown) && spineWounds < SpineDownHits)
		{
			return bloodLostPct >= SpineDownBloodPct;
		}
		return true;
	}

	public static bool PointBlankDowns(bool on, bool vitalCore)
	{
		return !on || vitalCore;
	}

	public static bool StaggerNow(bool on, int woundCount, int lastStaggeredAt, bool alive, bool awake, bool standing)
	{
		if (on && alive && awake && standing)
		{
			return woundCount > lastStaggeredAt;
		}
		return false;
	}
}
