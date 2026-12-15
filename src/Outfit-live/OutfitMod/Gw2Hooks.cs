using System;
using System.Globalization;

namespace OutfitMod;

internal static class Gw2Hooks
{
	public static bool AddCampCash = true;

	public static bool NoRetask = true;

	public static int MaxHoldSec = 600;

	public const int MaxAddCents = 1000000;

	public const int RefreshBusMs = 3000;

	public const string LogTag = "[GW2-HOOK]";

	public const string Category = "tribute (beaten gang)";

	public static int ClampHoldSec(int v)
	{
		return Math.Max(30, Math.Min(3600, v));
	}

	public static int AddAmount(bool enabled, bool chestBusOn, bool storeReady, int cents, out string reason)
	{
		reason = null;
		if (!enabled)
		{
			reason = "[GangWar2Hooks] AddCampCash is off";
			return 0;
		}
		if (!chestBusOn)
		{
			reason = "[Gang] CampCashBus is off";
			return 0;
		}
		if (!storeReady)
		{
			reason = "Outfit's store is not ready";
			return 0;
		}
		if (cents <= 0)
		{
			reason = "nothing to add (" + cents + ")";
			return 0;
		}
		if (cents > 1000000)
		{
			reason = "more than the " + Money(1000000) + " per-call limit";
			return 0;
		}
		return cents;
	}

	public static int ChestAfter(int chest, int add)
	{
		long t = (long)Math.Max(0, chest) + (long)Math.Max(0, add);
		return (int)Math.Min(2147483647L, t);
	}

	public static bool Holds(bool enabled, bool assaulting, int since, int now, int maxHoldSec)
	{
		if (!enabled || !assaulting)
		{
			return false;
		}
		if (since == 0)
		{
			return true;
		}
		if (now - since >= 0)
		{
			return now - since <= ClampHoldSec(maxHoldSec) * 1000;
		}
		return true;
	}

	public static string Money(int c)
	{
		return "$" + (c / 100).ToString(CultureInfo.InvariantCulture) + "." + (Math.Abs(c) % 100).ToString("00", CultureInfo.InvariantCulture);
	}

	public static string ChestLine(int cents, int before, int after)
	{
		return "[GW2-HOOK] AddCampCash +" + Money(cents) + " tribute -> camp chest " + Money(before) + " -> " + Money(after);
	}

	public static string RefuseLine(int cents, string why)
	{
		return "[GW2-HOOK] AddCampCash " + cents + " cents refused: " + why;
	}

	public static string HoldLine(string name, int ped)
	{
		return "[GW2-HOOK] " + name + " (ped " + ped + ") is in a GangWar2 assault - follow / post code leaves him alone until the assault lets go";
	}

	public static string ReleaseLine(string name, int ped, int heldMs, bool valve)
	{
		return "[GW2-HOOK] " + name + " (ped " + ped + ") released after " + heldMs / 1000 + " s" + (valve ? " (safety valve: held longer than MaxHoldSec)" : "");
	}

	public static string CfgLine(bool add, bool noRetask, int maxHold)
	{
		return "[GW2-HOOK] [GangWar2Hooks] AddCampCash=" + add + " NoRetask=" + noRetask + " MaxHoldSec=" + maxHold;
	}
}
