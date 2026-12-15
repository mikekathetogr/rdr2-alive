namespace OutfitMod;

public static class StanceLabel07392
{
	public static bool Enabled = true;

	public const string Live = "Crew: LIVE FIRE (guns out)";

	public const string Fists = "Crew: FISTS ONLY (guns holstered)";

	public const string FistsNoGuns = "Crew: FISTS ONLY (no guns - hand them one with N)";

	public const string ToGuns = "Hold 0: switch to guns";

	public const string ToFists = "Hold 0: switch to fists";

	public const string Sep = "   |   ";

	public static bool EffectiveFists(bool stanceFists, int riders, int ridersWithGun)
	{
		if (!stanceFists)
		{
			if (riders > 0)
			{
				return ridersWithGun == 0;
			}
			return false;
		}
		return true;
	}

	public static string CurrentLine(bool stanceFists, int riders, int ridersWithGun)
	{
		if (stanceFists)
		{
			return "Crew: FISTS ONLY (guns holstered)";
		}
		if (riders > 0 && ridersWithGun == 0)
		{
			return "Crew: FISTS ONLY (no guns - hand them one with N)";
		}
		return "Crew: LIVE FIRE (guns out)";
	}

	public static bool HoldResult(bool stanceFists, bool hasPending, bool pendingFists, bool holdToggles)
	{
		if (hasPending)
		{
			return pendingFists;
		}
		if (!holdToggles)
		{
			return stanceFists;
		}
		return !stanceFists;
	}

	public static string SwitchLine(bool stanceFists, bool hasPending, bool pendingFists, bool holdToggles)
	{
		bool r = HoldResult(stanceFists, hasPending, pendingFists, holdToggles);
		if (r == stanceFists)
		{
			if (!stanceFists)
			{
				return "Hold 0: stays live fire";
			}
			return "Hold 0: stays fists only";
		}
		if (!r)
		{
			return "Hold 0: switch to guns";
		}
		return "Hold 0: switch to fists";
	}

	public static string Row(bool stanceFists, int riders, int ridersWithGun, bool hasPending, bool pendingFists, bool holdToggles)
	{
		return CurrentLine(stanceFists, riders, ridersWithGun) + "   |   " + SwitchLine(stanceFists, hasPending, pendingFists, holdToggles);
	}

	public static string ToastTitle(bool stanceFists, int riders, int ridersWithGun)
	{
		return CurrentLine(stanceFists, riders, ridersWithGun);
	}
}
