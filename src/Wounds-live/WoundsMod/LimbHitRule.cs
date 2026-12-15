namespace WoundsMod;

internal static class LimbHitRule
{
	public static bool Enabled = true;

	public const int DownSecDefault = 20;

	public static int DownSec = 20;

	public const string DownText = "leg shot";

	public static int ClampSec(int s)
	{
		if (s >= 3)
		{
			if (s <= 120)
			{
				return s;
			}
			return 120;
		}
		return 3;
	}

	public static bool IsLegPart(BodyPart p)
	{
		if (p != BodyPart.LThigh && p != BodyPart.RThigh && p != BodyPart.LCalf)
		{
			return p == BodyPart.RCalf;
		}
		return true;
	}

	public static bool Starts(bool enabled, bool melee, bool knife, bool freshLegWound, bool vitalAlsoHit, bool dead, bool unconscious, bool hogtied, bool pendingDeath)
	{
		if (enabled && !melee && !knife && freshLegWound && !vitalAlsoHit && !dead && !unconscious && !hogtied)
		{
			return !pendingDeath;
		}
		return false;
	}

	public static int Until(int now, int downSec)
	{
		return now + ClampSec(downSec) * 1000;
	}

	public static bool Active(bool enabled, int now, int until, bool dead, bool unconscious, bool hogtied, bool pendingDeath)
	{
		if (enabled && until != 0 && now < until && !dead && !unconscious && !hogtied)
		{
			return !pendingDeath;
		}
		return false;
	}
}
