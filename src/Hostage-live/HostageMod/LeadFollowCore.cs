namespace HostageMod;

public static class LeadFollowCore
{
	public static bool KeepFollowOnBump = true;

	public static bool SpeedRow = true;

	public static int ReissueWindowMs = 4000;

	public const int MaxReissue = 2;

	public const int Walk = 0;

	public const int Brisk = 1;

	public const int Run = 2;

	public const int Sprint = 3;

	public const int Count = 4;

	public static int Mode = 0;

	public static int ParseName(string name)
	{
		return (name ?? "").Trim().ToLowerInvariant() switch
		{
			"walk" => 0, 
			"brisk" => 1, 
			"run" => 2, 
			"sprint" => 3, 
			_ => -1, 
		};
	}

	public static bool RestoreFollowNotStop(bool enabled, bool wasFollow)
	{
		return enabled && wasFollow;
	}

	public static bool ReissueAfterBump(bool enabled, bool beingLed, bool orderIsStopOrNone, int msSinceBump, int tries)
	{
		if (enabled && beingLed && orderIsStopOrNone && msSinceBump >= 0 && msSinceBump < ReissueWindowMs)
		{
			return tries < 2;
		}
		return false;
	}

	public static int Next(int m)
	{
		if (m != 3)
		{
			return (m % 3 + 1 + 3) % 3;
		}
		return 0;
	}

	public static int Effective(bool speedRow, int m)
	{
		if (!speedRow || m < 0 || m >= 4)
		{
			return 0;
		}
		return m;
	}

	public static float MoveSpeed(bool speedRow, int m)
	{
		return Effective(speedRow, m) switch
		{
			1 => 1.5f, 
			2 => 2f, 
			3 => 3f, 
			_ => 1f, 
		};
	}

	public static bool WalkOnly(bool speedRow, int m)
	{
		return Effective(speedRow, m) == 0;
	}

	public static string Name(int m)
	{
		return m switch
		{
			1 => "Brisk", 
			2 => "Run", 
			3 => "Sprint", 
			_ => "Walk", 
		};
	}

	public static string RowLabel(int m)
	{
		return "Escort speed: " + Name(m) + "  (accept = next speed)";
	}

	public static string ChangedText(int m)
	{
		return "Escort speed: " + Name(m) + ". Every tied man who follows you now moves at this speed.";
	}

	public static string BumpLog(string who, string was)
	{
		return who + ": walk-in bump over - Follow order given back (was " + was + "), the lead goes on";
	}
}
