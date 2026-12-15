using System.Collections.Generic;

namespace OutfitMod;

internal static class CaptiveCare
{
	public static bool CanTreat(bool exists, bool dead, bool mounted, float distToCamp, float range)
	{
		if (exists && !dead && !mounted)
		{
			return distToCamp <= range;
		}
		return false;
	}

	public static List<(int ped, string name)> Order(IEnumerable<(int ped, string name)> you, IEnumerable<(int ped, string name)> riders, IEnumerable<(int ped, string name)> captives)
	{
		List<(int, string)> i = new List<(int, string)>();
		HashSet<int> seen = new HashSet<int>();
		IEnumerable<(int, string)>[] array = new IEnumerable<(int, string)>[3] { you, riders, captives };
		foreach (IEnumerable<(int, string)> src in array)
		{
			if (src == null)
			{
				continue;
			}
			foreach (var p in src)
			{
				if (p.Item1 != 0 && seen.Add(p.Item1))
				{
					i.Add(p);
				}
			}
		}
		return i;
	}

	public static string Line(string medic, string captive)
	{
		return medic + " sees to " + (string.IsNullOrEmpty(captive) ? "the captive" : captive) + "'s wounds.";
	}
}
