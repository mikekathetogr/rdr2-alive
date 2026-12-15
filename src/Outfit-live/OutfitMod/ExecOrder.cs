namespace OutfitMod;

internal static class ExecOrder
{
	public static bool Enabled = true;

	public const int WindowMs = 10000;

	public static int WindowOverrideMs = 0;

	public const float MaxRiderM = 25f;

	public const float ShootM = 1.9f;

	public const float StandM = 1.3f;

	public const int ShotMs = 900;

	public const int RetaskMs = 1500;

	public const string LogTag = "[EXECHOST]";

	public static int EffectiveWindowMs
	{
		get
		{
			if (WindowOverrideMs <= 0)
			{
				return 10000;
			}
			return WindowOverrideMs;
		}
	}

	public static string ArmSay(string name)
	{
		return "Execute " + name + "? Press again within 3 s to confirm - Esc cancels.";
	}

	public static string RowArmed(string name)
	{
		return "Execute " + name + "? press again";
	}

	public static string RowAim(string name, string dist)
	{
		return "Execute: " + name + " (" + dist + " m)";
	}

	public static string NoGunSay(string crew)
	{
		return crew + ": \"I've got no gun.\"";
	}

	public static string FistsSay()
	{
		return "Fists only is on - the guns are put away. Hold 0 for guns, then give the order again.";
	}

	public static string Block(bool enabled, bool fistsOnly, int riders, int armedRiders, int armedNear)
	{
		if (!enabled)
		{
			return "off";
		}
		if (riders <= 0)
		{
			return "nobody is riding with you";
		}
		if (fistsOnly)
		{
			return "fists only";
		}
		if (armedRiders <= 0)
		{
			return "no gun";
		}
		if (armedNear <= 0)
		{
			return "nobody with a gun is within " + 25f.ToString("0") + " m";
		}
		return null;
	}

	public static bool PairLive(bool enabled, int crewPed, int runCrew, int victim, int runVictim, int now, int at, bool done)
	{
		if (!enabled || done || crewPed == 0 || victim == 0)
		{
			return false;
		}
		if (crewPed != runCrew || victim != runVictim)
		{
			return false;
		}
		int age = now - at;
		if (age >= 0)
		{
			return age < EffectiveWindowMs;
		}
		return false;
	}

	public static bool Expired(int now, int at)
	{
		int age = now - at;
		if (age >= 0)
		{
			return age >= EffectiveWindowMs;
		}
		return true;
	}

	public static bool Executable(bool exists, bool human, bool dead, bool isPlayer, bool crew, bool woundsOut, bool attached, bool campCaptive, bool held)
	{
		return exists && human && !dead && !isPlayer && !crew && !woundsOut && !attached && !campCaptive && held;
	}

	public static string CfgLine()
	{
		return "[EXECHOST] [Crew] AllowExecuteOrder=" + (Enabled ? "on" : "off") + " window " + 10000 + " ms, crewman within " + 25f.ToString("0") + " m";
	}
}
