using System;
using System.Globalization;

namespace OutfitMod;

internal static class ParleyHold07385
{
	public static bool Enabled = true;

	public static float ReleaseM = 6f;

	public static int ResumeMs = 1200;

	public const int StepMs = 1000;

	public const int StandMs = 2500;

	public const int TurnMs = 1200;

	public const float FaceTolDeg = 25f;

	public const float DriftLogM = 0.8f;

	public const float ResumeMovedM = 1.5f;

	public const string LogTag = "[PARLEY-HOLD]";

	public static int Held;

	public static Func<bool> MenuProbe;

	public static bool Blocks(int ped)
	{
		if (ped == 0 || ped != Held)
		{
			return false;
		}
		try
		{
			return MenuProbe == null || MenuProbe();
		}
		catch
		{
			return true;
		}
	}

	public static float ClampRelease(float v)
	{
		return Math.Max(3f, Math.Min(15f, v));
	}

	public static int ClampResume(int v)
	{
		return Math.Max(300, Math.Min(5000, v));
	}

	public static string StartBlock(bool enabled, bool deadOrDown, bool mission, bool exists, bool dead, bool mounted, bool tiedOrHandsUp, bool ragdoll, bool fightingOrFleeing, bool carried, float dist, float releaseM)
	{
		if (!enabled)
		{
			return "off";
		}
		if (deadOrDown)
		{
			return "you are dead or down";
		}
		if (mission)
		{
			return "story mission";
		}
		if (!exists || dead)
		{
			return "he is gone or dead";
		}
		if (mounted)
		{
			return "he is on a horse";
		}
		if (carried)
		{
			return "he is carried";
		}
		if (tiedOrHandsUp)
		{
			return "he is tied / held / hands up";
		}
		if (ragdoll)
		{
			return "he is down";
		}
		if (fightingOrFleeing)
		{
			return "he is fighting or fleeing";
		}
		if (dist > releaseM)
		{
			return "he is " + dist.ToString("0.0") + " m away (limit " + releaseM.ToString("0") + " m)";
		}
		return null;
	}

	public static string KeepBlock(bool enabled, bool deadOrDown, bool mission, bool exists, bool dead, bool mounted, bool tiedOrHandsUp, bool fightingOrFleeing, bool menuStillOn, float dist, float releaseM, out bool resume)
	{
		resume = false;
		if (!enabled)
		{
			return "off";
		}
		if (!exists || dead)
		{
			return "he is gone or dead";
		}
		if (deadOrDown || mission)
		{
			if (!deadOrDown)
			{
				return "story mission";
			}
			return "you are dead or down";
		}
		if (mounted || tiedOrHandsUp || fightingOrFleeing)
		{
			return "his own state took over";
		}
		if (!menuStillOn)
		{
			resume = true;
			return "talk over";
		}
		if (dist > releaseM)
		{
			resume = true;
			return "you are " + dist.ToString("0.0") + " m away";
		}
		return null;
	}

	public static string ResumeKind(bool tookOver, bool movedFromHold, bool isPost)
	{
		if (tookOver || movedFromHold)
		{
			return "left";
		}
		if (!isPost)
		{
			return "clear";
		}
		return "roam";
	}

	public static float HeadingTo(float px, float py, float tx, float ty)
	{
		return (float)(Math.Atan2(0f - (tx - px), ty - py) * 180.0 / Math.PI);
	}

	public static float AngleDiff(float a, float b)
	{
		return Math.Abs(((a - b) % 360f + 540f) % 360f - 180f);
	}

	public static string StepAction(float pedHeading, float wantHeading)
	{
		if (!(AngleDiff(pedHeading, wantHeading) > 25f))
		{
			return "stand";
		}
		return "turn";
	}

	public static string CfgLine(bool on, float releaseM, int resumeMs)
	{
		return "[PARLEY-HOLD] HoldDuringParley=" + on + " ReleaseM=" + releaseM.ToString("0.#", CultureInfo.InvariantCulture) + " ResumeMs=" + resumeMs;
	}

	public static string EndLine(string who, int ped, string why, float heldSec, float maxDriftM, int reissues, string resume)
	{
		return "[PARLEY-HOLD] end " + (who ?? "?") + " ped=" + ped + " (" + why + "): held " + heldSec.ToString("0.0", CultureInfo.InvariantCulture) + " s, drifted at most " + maxDriftM.ToString("0.0", CultureInfo.InvariantCulture) + " m, " + reissues + " step(s) re-issued -> " + resume;
	}
}
