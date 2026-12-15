using System.Globalization;

namespace HostageMod;

public static class EscortLetGoCore
{
	public static bool Enabled = true;

	public const int MinHoldMsDefault = 900;

	public static int MinHoldMs = 900;

	public static bool TestKick = false;

	public const int TestPressAfterMs = 3000;

	public const int TestJudgeAfterMs = 1500;

	public const float TestSearchM = 8f;

	public static int ClampMinHold(int v)
	{
		if (v >= 300)
		{
			if (v <= 5000)
			{
				return v;
			}
			return 5000;
		}
		return 300;
	}

	public static bool ShouldRelease(bool enabled, bool grabbed, string mode, bool freshPress, int now, int grabAt, int minHoldMs)
	{
		if (enabled && grabbed && mode == "escort" && freshPress)
		{
			return now - grabAt >= minHoldMs;
		}
		return false;
	}

	public static string GrabHint(string label, bool enabled)
	{
		return label + ": grabbed. Walk him where you want." + (enabled ? " Tap E (or hold G) to let go." : "");
	}

	public static string Log(string label, int heldMs, bool simulated)
	{
		return "[LETGO] " + (simulated ? "TEST press" : "E pressed") + " " + heldMs.ToString(CultureInfo.InvariantCulture) + " ms after the grab - letting go of " + label;
	}

	public static bool TestPass(bool stillGrabbed)
	{
		return !stillGrabbed;
	}
}
