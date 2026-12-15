using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GunChest
{
	public static string PutWhy(bool atCamp, bool holdingGun, int count, int max)
	{
		if (atCamp)
		{
			if (holdingGun)
			{
				if (count < max)
				{
					return null;
				}
				return "the chest is full (" + max + ")";
			}
			return "hold the gun you want to store";
		}
		return "only at your camp";
	}

	public static bool Put(List<string> chest, string weapon, int ammo, int max)
	{
		if (chest == null || string.IsNullOrEmpty(weapon) || chest.Count >= max)
		{
			return false;
		}
		chest.Add(weapon + ":" + Math.Max(0, ammo));
		return true;
	}

	public static string Take(List<string> chest, int index)
	{
		if (chest == null || index < 0 || index >= chest.Count)
		{
			return null;
		}
		string result = chest[index];
		chest.RemoveAt(index);
		return result;
	}

	public static bool ManTakes(bool enabled, bool stdKit, int handedCount, int chestCount)
	{
		if (enabled && !stdKit && handedCount == 0)
		{
			return chestCount > 0;
		}
		return false;
	}

	public static string Summary(IEnumerable<string> chest, Func<string, string> pretty)
	{
		List<string> g = (from n in (chest ?? new string[0]).Select(HandGuns.Name)
			where n.Length > 0
			group n by n into x
			select pretty(x.Key) + ((x.Count() > 1) ? (" x" + x.Count()) : "")).ToList();
		if (g.Count != 0)
		{
			return string.Join(", ", g);
		}
		return "empty";
	}
}
