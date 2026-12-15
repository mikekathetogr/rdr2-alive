using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class DeathGuns
{
	public static bool ShouldArm(bool enabled, bool inMission, bool allowInMission)
	{
		if (enabled)
		{
			return !inMission || allowInMission;
		}
		return false;
	}

	public static bool Due(bool pending, bool deadNow, int now, int aliveSince, int delayMs)
	{
		if (pending && !deadNow && aliveSince != 0)
		{
			return now - aliveSince >= delayMs;
		}
		return false;
	}

	public static bool IsGun(string weaponName, bool takeBows)
	{
		if (string.IsNullOrEmpty(weaponName))
		{
			return false;
		}
		string i = weaponName.ToUpperInvariant();
		if (i.StartsWith("WEAPON_BOW"))
		{
			return takeBows;
		}
		string[] array = new string[6] { "WEAPON_REVOLVER_", "WEAPON_PISTOL_", "WEAPON_REPEATER_", "WEAPON_RIFLE_", "WEAPON_SNIPERRIFLE_", "WEAPON_SHOTGUN_" };
		foreach (string p in array)
		{
			if (i.StartsWith(p))
			{
				return true;
			}
		}
		return false;
	}

	public static List<string> Filter(IEnumerable<string> all, bool takeBows)
	{
		return all.Where((string w) => IsGun(w, takeBows)).ToList();
	}

	public static string Pretty(string w)
	{
		if (string.IsNullOrEmpty(w))
		{
			return "?";
		}
		string[] parts = w.Split('_');
		string s = ((parts.Length >= 3) ? parts[2] : parts[parts.Length - 1]);
		if (s.Length != 0)
		{
			return char.ToUpperInvariant(s[0]) + s.Substring(1).ToLowerInvariant();
		}
		return w;
	}
}
