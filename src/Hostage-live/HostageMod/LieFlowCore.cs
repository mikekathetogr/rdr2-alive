namespace HostageMod;

public static class LieFlowCore
{
	public static bool Enabled = true;

	public const int SettleMs = 4000;

	public static bool DirectKo(bool enabled, bool isLieDown, bool dead, bool ragdoll, bool gettingUp)
	{
		if (enabled && isLieDown && !dead && !ragdoll)
		{
			return !gettingUp;
		}
		return false;
	}

	public static bool HoldOff(bool enabled, bool inSettle, bool koTaskRunning)
	{
		if (enabled)
		{
			return inSettle || koTaskRunning;
		}
		return false;
	}

	public static bool InSettle(int now, int until)
	{
		if (until != 0)
		{
			return until - now > 0;
		}
		return false;
	}

	public static string OrderLog(string label)
	{
		return "[LIEFLOW] " + label + ": one fall (TASK_KNOCKED_OUT right away, no ragdoll-then-get-up-then-drop)";
	}

	public static string HoldLog(string label, bool inSettle, bool koRunning)
	{
		return "[LIEFLOW] " + label + ": KO pose not re-issued (" + (koRunning ? "knocked-out task already running" : "settling after the order") + ")";
	}
}
