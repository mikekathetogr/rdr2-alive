using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class BagGunsRules
{
	public const string Stockpile = "stockpile";

	public const string Chest = "chest";

	public static string Into(string s)
	{
		if (s == null || !s.Trim().Equals("chest", StringComparison.OrdinalIgnoreCase))
		{
			return "stockpile";
		}
		return "chest";
	}

	public static bool FightOver(int now, int lastCombat, int quietMs, int windowMs)
	{
		if (lastCombat == 0)
		{
			return false;
		}
		int age = now - lastCombat;
		if (age >= quietMs)
		{
			return age < quietMs + Math.Max(10000, windowMs);
		}
		return false;
	}

	public static string GunWhy(bool knownGun, bool attached, bool nearBody, bool bodyOurs, bool pickupFlag, bool looseAllowed, float toYouM, float youToBodyM, float rangeM, float keepNearYouM, float youLootingM, bool skipped)
	{
		if (!knownGun)
		{
			return "not a gun";
		}
		if (attached)
		{
			return "on someone (holstered / carried)";
		}
		if (skipped)
		{
			return "tried already";
		}
		if (toYouM > rangeM)
		{
			return "too far from you";
		}
		if (toYouM <= keepNearYouM)
		{
			return "next to you - yours to pick up";
		}
		if (nearBody && bodyOurs)
		{
			return "by your own man / a captive";
		}
		if (nearBody && youToBodyM <= youLootingM)
		{
			return "you are at that body";
		}
		if (!nearBody && !looseAllowed)
		{
			return "loose guns off";
		}
		if (!nearBody && !pickupFlag)
		{
			return "loose and not a pickup";
		}
		return null;
	}

	public static string ManWhy(bool alive, bool down, bool held, bool busy, string mode, bool inCombat, float toGunM, float reachM)
	{
		if (!alive)
		{
			return "dead";
		}
		if (down)
		{
			return "down (Wounds)";
		}
		if (held)
		{
			return "held by another mod";
		}
		if (busy)
		{
			return "on another job";
		}
		if (mode != "follow")
		{
			return "not following (" + (mode ?? "?") + ")";
		}
		if (inCombat)
		{
			return "fighting";
		}
		if (toGunM > reachM)
		{
			return "too far";
		}
		return null;
	}

	public static bool Room(int count, int max)
	{
		return count < Math.Max(1, max);
	}

	public static string ChestEntry(string weapon, int ammo)
	{
		return weapon + ":" + Math.Max(0, ammo);
	}

	public static int Nearest(IList<float> d)
	{
		int best = -1;
		float bd = float.MaxValue;
		if (d == null)
		{
			return -1;
		}
		for (int i = 0; i < d.Count; i++)
		{
			if (d[i] < bd)
			{
				bd = d[i];
				best = i;
			}
		}
		return best;
	}

	public static int ScanGapMs(int scanMs)
	{
		return Math.Max(2000, Math.Min(5000, (scanMs <= 0) ? 3000 : scanMs));
	}

	public static bool MayScan(int now, int lastScanAt, int scanMs)
	{
		if (lastScanAt == 0)
		{
			return true;
		}
		return now - lastScanAt >= ScanGapMs(scanMs);
	}

	public static string PickupLine(string man, string weapon, int body, float toBodyM, int stock, int max, string into, int nThisFight)
	{
		return man + " bagged " + weapon + ((body != 0) ? (" (dead man's gun, body " + body + ", " + toBodyM.ToString("0.0", CultureInfo.InvariantCulture) + " m)") : " (loose on the ground)") + " -> " + into + " " + stock + "/" + max + " - #" + nThisFight + " this fight";
	}
}
