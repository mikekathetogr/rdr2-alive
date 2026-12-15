namespace WoundsMod;

internal static class KoFixRule0952
{
	public enum Plan
	{
		None,
		Now,
		Later
	}

	public const int PendingGiveUpMs = 6000;

	public const int GettingUpWaitMs = 2000;

	public const int VerifyMs = 3000;

	public const int TookAfterMs = 1200;

	public static Plan PlanFor(bool enabled, bool hostage, bool dead, bool hogtiedOrBeing, bool carriedOrAttached, bool koTaskRunning, bool ragdoll, bool gettingUp)
	{
		if (!enabled || !hostage || dead || hogtiedOrBeing || carriedOrAttached || koTaskRunning)
		{
			return Plan.None;
		}
		if (!(ragdoll || gettingUp))
		{
			return Plan.Now;
		}
		return Plan.Later;
	}

	public static bool PendingReady(int now, int since, bool ragdoll, bool gettingUp)
	{
		if (!ragdoll)
		{
			if (gettingUp)
			{
				return now - since >= 2000;
			}
			return true;
		}
		return false;
	}

	public static bool PendingExpired(int now, int since)
	{
		return now - since >= 6000;
	}

	public static bool Took(int lastOrderAt, int now, bool ragdoll, bool koTask)
	{
		if (!koTask)
		{
			if (ragdoll && lastOrderAt != 0)
			{
				return now - lastOrderAt >= 1200;
			}
			return false;
		}
		return true;
	}

	public static bool OrderAllowed(bool enabled, int cap, int consecutiveFails, bool gaveUp)
	{
		if (enabled && cap > 0)
		{
			if (!gaveUp)
			{
				return consecutiveFails < cap;
			}
			return false;
		}
		return true;
	}

	public static bool VerifyDue(int now, int appliedAt)
	{
		return now - appliedAt >= 3000;
	}

	public static bool ClipFailed(bool koTask, bool ragdoll, bool gettingUp, bool upright)
	{
		if (!koTask && !ragdoll)
		{
			return upright || gettingUp;
		}
		return false;
	}

	public static string ClipLine(int ped, bool afterWait, string raw = "")
	{
		return "[KOCLIP] ped " + ped + ": hostage (not hogtied) - tasks cleared once, one non-permanent knock-out task" + (afterWait ? " (after his flinch ended)" : "") + " instead of 'already down'" + raw;
	}

	public static string WaitLine(int ped, bool rag, bool getting, string raw = "")
	{
		return "[KOCLIP] ped " + ped + ": hostage KO - knock-out clip waits for his flinch to end (rag=" + (rag ? "Y" : "N") + " gettingUp=" + (getting ? "Y" : "N") + ")" + raw;
	}

	public static string OkLine(int ped, bool koTask, bool rag, string raw = "")
	{
		return "[KOCLIP] ped " + ped + " " + 3 + " s after the clip: down (koTask=" + (koTask ? "Y" : "N") + " rag=" + (rag ? "Y" : "N") + ")" + raw;
	}

	public static string FailLine(int ped, bool upright, bool getting, string raw = "")
	{
		return "[KOFAIL] ped " + ped + " knock-out clip did not take " + 3 + " s after it: upright=" + (upright ? "Y" : "N") + " gettingUp=" + (getting ? "Y" : "N") + " koTask=N rag=N" + raw;
	}

	public static string CapLine(int ped, int orders, string raw = "")
	{
		return "[KOFAIL] ped " + ped + " ragdoll did not take after " + orders + " 'ragdoll again' orders - no more orders for him until he is seen down" + raw;
	}

	public static bool KoTaskReal(bool fix2, bool statusRunning, bool ragdoll, bool gettingUp, bool upright)
	{
		if (!fix2)
		{
			return statusRunning;
		}
		if (statusRunning && !ragdoll && !gettingUp)
		{
			return !upright;
		}
		return false;
	}

	public static bool IsDown(bool ragdoll, bool upright)
	{
		if (!ragdoll)
		{
			return !upright;
		}
		return true;
	}

	public static bool ClipFailedFor(bool fix2, bool koTask, bool ragdoll, bool gettingUp, bool upright)
	{
		if (!fix2)
		{
			return ClipFailed(koTask, ragdoll, gettingUp, upright);
		}
		return !IsDown(ragdoll, upright);
	}

	public static bool OrdersHeld(bool fix2, bool clipPending, bool clipWindowOpen)
	{
		if (fix2)
		{
			return clipPending || clipWindowOpen;
		}
		return false;
	}

	private static string Yn(bool b)
	{
		if (!b)
		{
			return "N";
		}
		return "Y";
	}

	public static string RawText(int koStatus, int koHogStatus, bool rag, bool getting, bool upright, bool canRagdoll, bool shotBlock, bool koTaskReal)
	{
		return " | raw KOstatus=" + koStatus + " KOHOGstatus=" + koHogStatus + " rag=" + Yn(rag) + " gettingUp=" + Yn(getting) + " upright=" + Yn(upright) + " canRagdoll=" + Yn(canRagdoll) + " woundsShotBlock=" + Yn(shotBlock) + " koTaskReal=" + Yn(koTaskReal);
	}

	public static string NoClipLine(int ped, string why, string raw)
	{
		return "[KOCLIP] ped " + ped + ": hostage KO - no knock-out clip planned (" + why + ")" + raw;
	}

	public static string NoClipWhy(bool dead, bool hogtiedOrBeing, bool carriedOrAttached, bool koTaskReal)
	{
		if (!dead)
		{
			if (!hogtiedOrBeing)
			{
				if (!carriedOrAttached)
				{
					if (!koTaskReal)
					{
						return "not a held hostage or clip off";
					}
					return "already lying down";
				}
				return "carried or attached";
			}
			return "hogtied or being hogtied";
		}
		return "dead";
	}
}
