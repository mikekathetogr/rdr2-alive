using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class ArmRule
{
	public static bool IsSide(string w)
	{
		if (!string.IsNullOrEmpty(w))
		{
			if (!w.StartsWith("WEAPON_REVOLVER_", StringComparison.Ordinal))
			{
				return w.StartsWith("WEAPON_PISTOL_", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static bool IsLong(string w)
	{
		if (!string.IsNullOrEmpty(w) && !IsSide(w))
		{
			if (!w.StartsWith("WEAPON_REPEATER_", StringComparison.Ordinal) && !w.StartsWith("WEAPON_RIFLE_", StringComparison.Ordinal) && !w.StartsWith("WEAPON_SHOTGUN_", StringComparison.Ordinal))
			{
				return w.StartsWith("WEAPON_SNIPERRIFLE_", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static List<string> Convert(IEnumerable<string> handed, string[] kit, int[] ammo, int max)
	{
		List<string> L = new List<string>();
		foreach (string e in handed ?? new string[0])
		{
			string k = HandGuns.Name(e);
			if (k.Length > 0 && !L.Any((string x) => HandGuns.Name(x) == k))
			{
				L.Add(e);
			}
		}
		max = Math.Max(1, max);
		int i = 0;
		while (kit != null && i < kit.Length)
		{
			if (L.Count >= max)
			{
				break;
			}
			string j = kit[i];
			if (!string.IsNullOrEmpty(j))
			{
				bool side = IsSide(j);
				if (!L.Any((string x) => (!side) ? IsLong(HandGuns.Name(x)) : IsSide(HandGuns.Name(x))))
				{
					L.Add(j + ":" + ((ammo != null && i < ammo.Length) ? ammo[i] : 60));
				}
			}
			i++;
		}
		return L;
	}

	public static bool SameSpawn(int lastPed, int lastAt, int ped, int now, int windowMs)
	{
		if (ped != 0 && ped == lastPed && now - lastAt >= 0)
		{
			return now - lastAt < windowMs;
		}
		return false;
	}

	public static bool MatchRearms(bool oneRule, bool handGunsEnabled)
	{
		return !(oneRule && handGunsEnabled);
	}

	public static List<string> Missing(IEnumerable<string> expected, Func<string, bool> has)
	{
		List<string> L = new List<string>();
		foreach (string w in expected ?? new string[0])
		{
			bool h = false;
			try
			{
				h = has(w);
			}
			catch
			{
			}
			if (!h)
			{
				L.Add(w);
			}
		}
		return L;
	}

	public static string Verdict(int expected, int missing, bool retried)
	{
		if (expected != 0)
		{
			if (missing != 0)
			{
				if (!retried)
				{
					return "regive";
				}
				return "fail";
			}
			return "ok";
		}
		return "none";
	}

	public static string Pretty(string w)
	{
		return (w ?? "").Replace("WEAPON_", "").Replace("_", " ").ToLowerInvariant();
	}

	public static string List(IEnumerable<string> ws)
	{
		List<string> a = (ws ?? new string[0]).Select(Pretty).ToList();
		if (a.Count != 0)
		{
			return string.Join(", ", a);
		}
		return "nothing";
	}

	public static string NoGunNote(string name)
	{
		return (name ?? "Your man") + " has no gun of his own - hand him one (N near him) or put one in the camp chest.";
	}
}
