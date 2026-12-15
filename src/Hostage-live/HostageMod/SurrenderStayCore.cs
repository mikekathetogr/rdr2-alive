namespace HostageMod;

public static class SurrenderStayCore
{
	public static bool Enabled = true;

	public static bool NoLapseAggro = true;

	public static bool LiveGround = true;

	public static int GuardMs = 400;

	public static int PoseGraceMs = 1500;

	public const float StandingHeadM = 0.45f;

	public static bool LyingDown(bool liveGround, bool lieStillFlag, bool ragdoll, bool writhe, bool lying)
	{
		if (!lieStillFlag)
		{
			if (liveGround)
			{
				return ragdoll || writhe || lying;
			}
			return false;
		}
		return true;
	}

	public static string Bug72Log(int ped, bool lieStillFlag, bool ragdoll, bool writhe, bool lying)
	{
		return "[BUG72] ped=" + ped + " is on the ground (lieStillFlag=" + lieStillFlag + ", ragdoll=" + ragdoll + ", writhe=" + writhe + ", lying=" + lying + ") with a stale combat flag: not shown as 'still fighting you' ([SurrenderStay] LiveGroundCheck)";
	}

	public static bool StoodUp(bool enabled, bool laidDown, bool onFoot, bool ragdoll, bool gettingUp, bool writhe, bool lying, float headAboveRootM)
	{
		if (enabled && laidDown && onFoot && !ragdoll && !gettingUp && !writhe && !lying)
		{
			return headAboveRootM >= 0.45f;
		}
		return false;
	}

	public static bool Hijacked(bool enabled, bool exists, bool dead, bool inCombatWithPlayer, bool onGround)
	{
		if (enabled && exists && !dead && inCombatWithPlayer)
		{
			return !onGround;
		}
		return false;
	}

	public static bool LapseMayFire(bool enabled, bool noLapseAggro)
	{
		return !(enabled && noLapseAggro);
	}

	public static bool ShoveWindowMayOpen(bool enabled, bool grappledByYou, bool manInCombatWithPlayer)
	{
		if (enabled && manInCombatWithPlayer)
		{
			return grappledByYou;
		}
		return true;
	}

	public static bool PoseLost(bool enabled, bool standing, bool entering, bool kneeling, bool busy, bool loopPlaying, bool enterPlaying, int lostMs, int graceMs)
	{
		if (enabled && standing && !entering && !kneeling && !busy && !loopPlaying && !enterPlaying)
		{
			return lostMs >= graceMs;
		}
		return false;
	}

	public static string NotSurrenderedReason(bool enabled, bool inCombatWithPlayer, bool poseLost, bool lyingDown = false)
	{
		if (!enabled)
		{
			return null;
		}
		if (inCombatWithPlayer && !lyingDown)
		{
			return "He is still fighting you - not surrendering. Your gun stays on him; his hands go back up.";
		}
		if (poseLost)
		{
			return "His hands are down - he is not really holding still. They go back up.";
		}
		return null;
	}

	public static string StoodUpLog(int ped, float head, float speed, bool combat)
	{
		return "[SURRENDERSTAY] ped=" + ped + " gave up lying down but is on his feet now (head " + head.ToString("0.00") + " m above root, speed " + speed.ToString("0.0") + ", combat=" + combat + "): standing hands-up man again - hands up re-applied, no more 'he stays down'";
	}

	public static string HijackLog(int ped, float dist, uint rel, int n)
	{
		return "[SURRENDERSTAY] ped=" + ped + " has a COMBAT task against you while 'hands up' (dist " + dist.ToString("0.0") + " m, group 0x" + rel.ToString("X8") + ", #" + n + "): another script gave it (Outfit jump-in / gang war?) - combat cleared, hands up again, shove window closed";
	}

	public static string PoseLog(int ped, int lostMs, bool laid, bool combat)
	{
		return "[SURRENDERSTAY] ped=" + ped + " is standing with NO hands-up clip for " + lostMs + " ms (lieStill=" + laid + ", combat=" + combat + ") - pose re-applied";
	}

	public static string LapseLog(int ped, float dist)
	{
		return "[SURRENDERSTAY] ped=" + ped + " would have dropped his hands and turned on you at " + dist.ToString("0.0") + " m (0.6.26 enemy lapse) - kept hands up instead ([SurrenderStay] NoLapseAggro)";
	}
}
