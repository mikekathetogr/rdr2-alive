namespace OutfitMod;

internal static class CrewCpr
{
	public const string Awake = "awake";

	public const string Downed = "downed";

	public const string NoPulse = "no-pulse";

	public const string DeadFinal = "dead-final";

	public static string Pulse(string bus, bool noPulse, bool revivable, bool woundsDown, bool alive)
	{
		string s = (bus ?? "").Trim().ToLowerInvariant();
		switch (s)
		{
		case "awake":
		case "downed":
		case "no-pulse":
		case "dead-final":
			return s;
		default:
			if (noPulse && revivable)
			{
				return "no-pulse";
			}
			if (!alive)
			{
				return "dead-final";
			}
			if (woundsDown || noPulse)
			{
				return "downed";
			}
			return "awake";
		}
	}

	public static bool PatientOk(string pulse)
	{
		if (!(pulse == "no-pulse"))
		{
			return pulse == "downed";
		}
		return true;
	}

	public static string PatientBlock(string pulse)
	{
		if (pulse == "dead-final")
		{
			return "he's gone";
		}
		if (pulse == "awake")
		{
			return "he's on his feet";
		}
		if (pulse != "no-pulse" && pulse != "downed")
		{
			return "Wounds has not asked for CPR";
		}
		return null;
	}

	public static string HelperBlock(bool exists, bool alive, bool down, bool mission, bool busy, bool combat, bool calm, bool inRange, bool isPatient)
	{
		if (!exists)
		{
			return "he isn't here";
		}
		if (!alive || down)
		{
			return "he's down";
		}
		if (mission)
		{
			return "not during a mission";
		}
		if (isPatient)
		{
			return "that's the man on the ground";
		}
		if (busy)
		{
			return "he's busy";
		}
		if (combat)
		{
			return "not while there's a fight";
		}
		if (!calm)
		{
			return "not calm yet";
		}
		if (!inRange)
		{
			return "too far";
		}
		return null;
	}

	public static bool InRange(float distM, float rangeM)
	{
		if (distM >= 0f)
		{
			return distM <= rangeM;
		}
		return false;
	}

	public static bool Done(int startedAt, int now, int ms)
	{
		return now - startedAt >= ms;
	}

	public static string StartSay(string helper, string patient, string pulse)
	{
		string h = (string.IsNullOrEmpty(helper) ? "Your man" : helper);
		string p = (string.IsNullOrEmpty(patient) ? "your man" : patient);
		if (pulse == "no-pulse")
		{
			return h + " is giving " + p + " CPR.";
		}
		return h + " is trying to help " + p + " up.";
	}

	public static string DoneSay(string helper, string patient, bool broughtBack)
	{
		string h = (string.IsNullOrEmpty(helper) ? "Your man" : helper);
		string p = (string.IsNullOrEmpty(patient) ? "your man" : patient);
		if (broughtBack)
		{
			return h + " brought " + p + " back.";
		}
		return h + " couldn't bring " + p + " back. Wounds has him.";
	}

	public static string RefuseSay(string patient, string why)
	{
		return (string.IsNullOrEmpty(patient) ? "Your man" : patient) + " - " + (why ?? "Wounds has him") + ".";
	}
}
