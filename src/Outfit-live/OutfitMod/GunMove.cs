using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GunMove
{
	public static bool KeepsHis(bool keepYours, bool trueTransfer, string why)
	{
		if (!trueTransfer)
		{
			return GunKeep.KeepsHis(keepYours, why);
		}
		return false;
	}

	public static string SayLine(bool keepYours, bool trueTransfer, string man, string gun)
	{
		return GunKeep.SayLine(keepYours && !trueTransfer, man, gun);
	}

	public static List<string> OthersLost(IDictionary<string, int> before, IDictionary<string, int> after, string handed)
	{
		List<string> L = new List<string>();
		if (before == null)
		{
			return L;
		}
		foreach (KeyValuePair<string, int> kv in before)
		{
			if (!string.Equals(kv.Key, handed, StringComparison.OrdinalIgnoreCase) && kv.Value > 0)
			{
				int a = 0;
				after?.TryGetValue(kv.Key, out a);
				for (int i = a; i < kv.Value; i++)
				{
					L.Add(kv.Key);
				}
			}
		}
		return L;
	}

	public static List<string> Extras(IEnumerable<string> onHim, IEnumerable<string> handedNames)
	{
		HashSet<string> own = new HashSet<string>(handedNames ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
		return (onHim ?? Enumerable.Empty<string>()).Where((string g) => !own.Contains(g)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	public static Dictionary<string, int> Counts(IEnumerable<GunSeen> seen)
	{
		Dictionary<string, int> d = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (seen == null)
		{
			return d;
		}
		foreach (GunSeen g in seen)
		{
			if (g != null && !string.IsNullOrEmpty(g.Name) && (g.Owned || g.Point >= 0) && DeathGuns.IsGun(g.Name, takeBows: false))
			{
				int i = ((g.Count < 0) ? 1 : g.Count);
				if (i <= 0)
				{
					i = 1;
				}
				d[g.Name] = Math.Max(d.TryGetValue(g.Name, out var o) ? o : 0, i);
			}
		}
		return d;
	}
}
