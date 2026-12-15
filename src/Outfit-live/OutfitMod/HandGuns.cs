using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class HandGuns
{
	public static string Add(List<string> handed, string weapon, int ammo, int max)
	{
		if (handed == null || string.IsNullOrEmpty(weapon))
		{
			return null;
		}
		handed.RemoveAll((string e) => Name(e) == weapon);
		handed.Add(weapon + ":" + Math.Max(0, ammo));
		string dropped = null;
		while (handed.Count > Math.Max(1, max))
		{
			dropped = Name(handed[0]);
			handed.RemoveAt(0);
		}
		return dropped;
	}

	public static string Name(string entry)
	{
		if (string.IsNullOrEmpty(entry))
		{
			return "";
		}
		int i = entry.IndexOf(':');
		if (i >= 0)
		{
			return entry.Substring(0, i);
		}
		return entry;
	}

	public static int Ammo(string entry, int def)
	{
		if (string.IsNullOrEmpty(entry))
		{
			return def;
		}
		int i = entry.IndexOf(':');
		if (i < 0 || !int.TryParse(entry.Substring(i + 1), out var a))
		{
			return def;
		}
		return a;
	}

	public static List<string> Kit(bool featureOn, bool stdKit, IEnumerable<string> standard, IEnumerable<string> handed)
	{
		List<string> L = new List<string>();
		if (!featureOn || stdKit)
		{
			L.AddRange(standard ?? new string[0]);
		}
		foreach (string item in handed ?? new string[0])
		{
			string i = Name(item);
			if (i.Length > 0 && !L.Contains(i))
			{
				L.Add(i);
			}
		}
		return L;
	}

	public static string Why(bool nearHim, bool holdingGun, bool hisBodyHere)
	{
		if (hisBodyHere)
		{
			if (nearHim)
			{
				if (holdingGun)
				{
					return null;
				}
				return "hold the gun you want to give";
			}
			return "walk up to him";
		}
		return "he is not here";
	}
}
