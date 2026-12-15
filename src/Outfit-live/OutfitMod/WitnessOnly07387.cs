namespace OutfitMod;

internal static class WitnessOnly07387
{
	public static bool Enabled = true;

	public static bool Skip(bool anyoneSaw)
	{
		if (Enabled)
		{
			return !anyoneSaw;
		}
		return false;
	}

	public static string TypeOf(string pedGang, string victimGang, bool isLaw, bool isLocal)
	{
		if (!string.IsNullOrEmpty(pedGang))
		{
			if (string.IsNullOrEmpty(victimGang) || !(pedGang == victimGang))
			{
				return "othergang";
			}
			return "gang";
		}
		if (isLaw)
		{
			return "law";
		}
		if (isLocal)
		{
			return "local";
		}
		return null;
	}

	public static int HeardRange(string type, float d, float noLosM, float hearM)
	{
		if (type != "gang")
		{
			return 0;
		}
		if (d <= noLosM)
		{
			return 1;
		}
		if (d > hearM)
		{
			return 0;
		}
		return -1;
	}

	public static string SeenLine(string what, int victim, string how)
	{
		return "[WITNESSONLY] seen: " + what + " ped=" + victim + " - " + how;
	}

	public static string UnseenLine(string what, int victim)
	{
		return "[WITNESSONLY] nobody saw: " + what + " ped=" + victim + " - world effects skipped (town alert, respect, fear, standing, law power, renown, 'will hear of it')";
	}

	public static string HeldLine(string what)
	{
		return "[WITNESSONLY] renown held back: " + what + " (nobody saw it)";
	}

	public static string CfgLine()
	{
		return "[WITNESSONLY] cfg WitnessOnlyImpact=" + Enabled + (Enabled ? " (an unseen kill / hostage has no world effect)" : " (= 0.7.386: every kill / hostage hits the world)");
	}
}
