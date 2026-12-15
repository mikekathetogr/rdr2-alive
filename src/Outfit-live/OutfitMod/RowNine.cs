namespace OutfitMod;

internal static class RowNine
{
	public static bool StayOpen(bool on, CmdOrder o)
	{
		if (on)
		{
			return o == CmdOrder.CrewHostages;
		}
		return false;
	}

	public static bool FirstPress(bool alreadyDown)
	{
		return !alreadyDown;
	}

	public static bool ClosesMenu(bool autoClose, bool stay, CmdOrder o)
	{
		if (autoClose)
		{
			return !StayOpen(stay, o);
		}
		return false;
	}

	public static string ModeName(int p)
	{
		return CrewHostageRules.ModeName(p);
	}

	public static string CurrentLabel(int p)
	{
		if (!Roe.Enabled)
		{
			return "Current: " + ModeName(p);
		}
		return Roe.CurrentLabel(p);
	}

	public static string ActiveWords(int p)
	{
		return ModeName(p);
	}

	public static string NextWords(int p)
	{
		return ModeName(p);
	}

	public static string StayLabel(int current, bool killAllOption, bool anyMeansOption)
	{
		int next = CrewHostageRules.Next(current, killAllOption, anyMeansOption);
		return CurrentLabel(current) + "  (9 = next: " + NextWords(next) + ")";
	}

	public static string ConfirmSay(int p)
	{
		if (!Roe.Enabled)
		{
			return CurrentLabel(p) + ".";
		}
		return Roe.ConfirmSay(p, AnyMeans.Option);
	}

	public static string MenuLabel(CmdOrder o, bool stay, int current, bool killAllOption, bool anyMeansOption, bool holdFire, bool fists)
	{
		if (!StayOpen(stay, o))
		{
			return CmdKeys.Label(o, holdFire, fists);
		}
		return StayLabel(current, killAllOption, anyMeansOption);
	}

	public static string[] AllVisibleStrings(int current, bool killAllOption, bool anyMeansOption)
	{
		int p = CrewHostageRules.Migrate(current);
		int next = CrewHostageRules.Next(p, killAllOption, anyMeansOption);
		return new string[13]
		{
			ModeName(p),
			CurrentLabel(p),
			ActiveWords(p),
			NextWords(next),
			StayLabel(p, killAllOption, anyMeansOption),
			ConfirmSay(p),
			CrewHostageRules.RowLabel(p),
			CrewHostageRules.RowAck(p),
			CrewHostageRules.PrioSay(p),
			CrewHostageRules.ToggleSay(killAllNow: false),
			MenuLabel(CmdOrder.CrewHostages, stay: true, p, killAllOption, anyMeansOption, holdFire: false, fists: false),
			TapHoldAll.CycleRow(CurrentLabel(p), ModeName(next), pendingDiffers: false, NextWords(next)),
			TapHoldAll.CycleRow(CurrentLabel(p), ModeName(next), pendingDiffers: true, NextWords(next))
		};
	}

	public static bool NoneContainKill(string[] strings)
	{
		if (strings == null)
		{
			return true;
		}
		foreach (string s in strings)
		{
			if (!string.IsNullOrEmpty(s) && s.ToLower().Contains("kill"))
			{
				return false;
			}
		}
		return true;
	}
}
