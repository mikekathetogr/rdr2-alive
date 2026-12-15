using System;

namespace OutfitMod;

internal static class RescueNews
{
	public static bool HasSite(bool held, float x, float y)
	{
		if (held)
		{
			if (x == 0f)
			{
				return y != 0f;
			}
			return true;
		}
		return false;
	}

	public static bool HasMapLead(bool held, float x, float y, bool heard)
	{
		return HasSite(held, x, y) && heard;
	}

	public static bool MigrateHeard(bool held, float x, float y, bool heard, long newsMin)
	{
		if (!heard && newsMin == 0L)
		{
			return HasSite(held, x, y);
		}
		return false;
	}

	public static bool Due(long nowMin, long newsMin)
	{
		if (newsMin > 0 && nowMin > 0)
		{
			return nowMin >= newsMin;
		}
		return false;
	}

	public static long DueAt(long nowMin, int delayMin)
	{
		int d = ((delayMin >= 0) ? delayMin : 0);
		if (nowMin <= 0)
		{
			return (d <= 0) ? 1 : d;
		}
		return nowMin + d;
	}

	public static bool EarlyWord(string askKey, string holdKey)
	{
		if (!string.IsNullOrEmpty(askKey) && !string.IsNullOrEmpty(holdKey))
		{
			return string.Equals(askKey, holdKey, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static string HeldLine(string gang, string place, bool heard)
	{
		string g = (string.IsNullOrEmpty(gang) ? "a rival outfit" : gang);
		if (!heard)
		{
			return "held by the " + g + " (no word on where yet)";
		}
		string at = (string.IsNullOrEmpty(place) ? "a camp" : place);
		return "held by the " + g + " near " + at + " (on your map)";
	}

	public static string Word(string name, string gang, string place)
	{
		string who = (string.IsNullOrEmpty(name) ? "one of your men" : name);
		string g = (string.IsNullOrEmpty(gang) ? "a rival outfit" : gang);
		string at = (string.IsNullOrEmpty(place) ? "a camp out west" : place);
		return "Word is " + who + " is being held by the " + g + " near " + at + ".";
	}

	public static string CampReport(string name, string gang, string place)
	{
		return Word(name, gang, place) + " The area is on your map.";
	}
}
