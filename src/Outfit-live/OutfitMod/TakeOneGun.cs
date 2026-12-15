using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class TakeOneGun
{
	public static readonly int[] BodyPoints = new int[6] { 0, 1, 2, 3, 9, 10 };

	public static int PickPoint(int[] pointsWithHash, bool wantHeld, int preferred)
	{
		if (pointsWithHash == null || pointsWithHash.Length == 0)
		{
			return -1;
		}
		if (wantHeld)
		{
			if (Has(0))
			{
				return 0;
			}
			if (Has(1))
			{
				return 1;
			}
		}
		if (preferred >= 0 && Has(preferred))
		{
			return preferred;
		}
		int[] bodyPoints = BodyPoints;
		foreach (int p2 in bodyPoints)
		{
			if (Has(p2))
			{
				return p2;
			}
		}
		return pointsWithHash[0];
		bool Has(int p)
		{
			for (int j = 0; j < pointsWithHash.Length; j++)
			{
				if (pointsWithHash[j] == p)
				{
					return true;
				}
			}
			return false;
		}
	}

	public static int RestoreCount(int before)
	{
		return Math.Max(0, before - 1);
	}

	public static int TypeCount(int inventory, int bodySlots)
	{
		return Math.Max(Math.Max(0, bodySlots), Math.Max(0, inventory));
	}

	public static int FirearmsForWarn(int bodyFirearmSlots, int storedFirearmTypes)
	{
		return Math.Max(0, bodyFirearmSlots) + Math.Max(0, storedFirearmTypes);
	}

	public static bool IsLastFirearm(int firearmsBefore)
	{
		return firearmsBefore <= 1;
	}

	public static bool ConfirmReady(bool warnOn, int now, int pendAt, int confirmMs, string pendMan, string pendGun, string pendKind, string man, string gun, string kind)
	{
		if (!warnOn)
		{
			return true;
		}
		if (pendAt < 0)
		{
			return false;
		}
		if (!string.Equals(pendMan, man, StringComparison.Ordinal) || !string.Equals(pendGun, gun, StringComparison.Ordinal) || !string.Equals(pendKind, kind, StringComparison.Ordinal))
		{
			return false;
		}
		int dt = now - pendAt;
		if (dt >= 0)
		{
			return dt <= Math.Max(0, confirmMs);
		}
		return false;
	}

	public static string WarnText(string name, string pretty, int confirmMs)
	{
		int sec = Math.Max(1, (int)Math.Round((double)Math.Max(0, confirmMs) / 1000.0));
		string who = (string.IsNullOrEmpty(name) ? "hand it over" : ("hand it to " + name));
		return "That's your last gun. Do it again in the next " + sec + " second" + ((sec == 1) ? "" : "s") + " to " + who + " (" + (string.IsNullOrEmpty(pretty) ? "your gun" : pretty) + ").";
	}

	public static string LogBefore(string why, string gun, int typeInv, int typeBody, int firearms, int point, string how)
	{
		return "[HANDGUN] before " + why + ": " + gun + " inv=" + typeInv + " body=" + typeBody + " firearms=" + firearms + " takePoint=" + point + " via " + how;
	}

	public static string LogAfter(string why, string gun, int typeInvBefore, int typeInvAfter, int typeBodyBefore, int typeBodyAfter, int firearmsAfter, int restored, string how)
	{
		return "[HANDGUN] after " + why + ": " + gun + " inv " + typeInvBefore + "->" + typeInvAfter + " body " + typeBodyBefore + "->" + typeBodyAfter + " firearms=" + firearmsAfter + ((restored > 0) ? (" restored " + restored) : "") + " via " + how;
	}

	public static int InventoryOf(IEnumerable<GunSeen> seen, string name)
	{
		if (seen == null || string.IsNullOrEmpty(name))
		{
			return 0;
		}
		foreach (GunSeen g in seen)
		{
			if (g != null && string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return (g.Count >= 0) ? g.Count : ((g.Owned || g.Point >= 0) ? 1 : 0);
			}
		}
		return 0;
	}

	public static int StoredFirearmTypes(IEnumerable<GunSeen> seen)
	{
		int i = 0;
		if (seen == null)
		{
			return 0;
		}
		foreach (GunSeen g in seen)
		{
			if (g != null && DeathGuns.IsGun(g.Name, takeBows: false) && g.Point < 0 && g.Owned)
			{
				i++;
			}
		}
		return i;
	}
}
