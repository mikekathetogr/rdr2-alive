namespace HostageMod;

public static class RobberArmCore
{
	public enum Act
	{
		Wait,
		Done,
		Rearm,
		GiveUp,
		Stop
	}

	public static bool Enabled = true;

	public static int CheckMs = 1000;

	public static int WatchMs = 10000;

	public static int Tries = 3;

	public static Act Decide(bool enabled, bool alive, bool hasGun, bool inHand, int sinceSpawnMs, int tries)
	{
		if (!enabled)
		{
			return Act.Stop;
		}
		if (!alive)
		{
			return Act.Stop;
		}
		if (hasGun && inHand)
		{
			return Act.Done;
		}
		if (sinceSpawnMs > WatchMs)
		{
			return Act.GiveUp;
		}
		if (tries >= Tries)
		{
			return Act.GiveUp;
		}
		return Act.Rearm;
	}

	public static string Line(Act a, bool hasGun, bool inHand, int tries)
	{
		return "[ROBARM] " + a.ToString() + " hasGun=" + hasGun + " inHand=" + inHand + " tries=" + tries + "/" + Tries;
	}
}
