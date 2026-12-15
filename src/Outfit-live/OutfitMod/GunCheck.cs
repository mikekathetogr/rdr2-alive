using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GunCheck
{
	public static readonly int[] DefaultPoints = new int[6] { 0, 1, 2, 3, 9, 10 };

	public static int[] ParsePoints(string s)
	{
		List<int> r = new List<int>();
		string[] array = (s ?? "").Split(',', ' ', ';');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i].Trim(), out var v) && v >= 0 && v <= 15 && !r.Contains(v))
			{
				r.Add(v);
			}
		}
		if (r.Count != 0)
		{
			return r.ToArray();
		}
		return DefaultPoints.ToArray();
	}

	public static List<string> ToRemove(IEnumerable<GunSeen> seen, bool carriedOnly, bool takeBows)
	{
		return (from g in seen ?? new GunSeen[0]
			where g != null && DeathGuns.IsGun(g.Name, takeBows) && g.Owned && (!carriedOnly || g.Point >= 0)
			select g.Name).Distinct().ToList();
	}

	public static string PointName(int p)
	{
		return p switch
		{
			0 => "hand", 
			1 => "off hand", 
			2 => "right holster", 
			3 => "left holster", 
			9 => "shoulder", 
			10 => "shoulder 2", 
			_ => "point " + p, 
		};
	}

	public static string Line(string why, IEnumerable<GunSeen> seen, string current)
	{
		List<GunSeen> L = (seen ?? new GunSeen[0]).Where((GunSeen g) => g != null && (g.Owned || g.OwnedInv || g.Point >= 0 || g.Count > 0)).ToList();
		IEnumerable<string> carried = from g in L
			where g.Point >= 0
			select DeathGuns.Pretty(g.Name) + "@" + PointName(g.Point);
		IEnumerable<string> stored = from g in L
			where g.Point < 0 && g.Owned
			select DeathGuns.Pretty(g.Name);
		IEnumerable<string> odd = from g in L
			where !g.Owned && (g.OwnedInv || g.Count > 0)
			select DeathGuns.Pretty(g.Name) + "(inv " + g.Count + ")";
		return "[GUNCHECK] " + why + " | carried: " + Join(carried) + " | owned, not carried (horse/locker): " + Join(stored) + " | inventory-only: " + Join(odd) + " | in hand: " + (string.IsNullOrEmpty(current) ? "none" : current) + " | counts: " + Join(from g in L
			where g.Count >= 0
			select DeathGuns.Pretty(g.Name) + "=" + g.Count);
	}

	private static string Join(IEnumerable<string> s)
	{
		List<string> i = s.ToList();
		if (i.Count != 0)
		{
			return string.Join(", ", i);
		}
		return "none";
	}

	public static List<string> ParseList(string s)
	{
		return (from x in (s ?? "").Split(',', ';', ' ')
			select x.Trim().ToUpperInvariant() into x
			where x.StartsWith("WEAPON_")
			select x).Distinct().ToList();
	}

	public static bool RepairDue(bool askOnce, bool done, bool mission)
	{
		if (askOnce && !done)
		{
			return !mission;
		}
		return false;
	}

	public static bool ShopDue(bool nearGunsmith, int now, int lastAt, int everyMs)
	{
		if (nearGunsmith)
		{
			if (lastAt != 0)
			{
				return now - lastAt >= everyMs;
			}
			return true;
		}
		return false;
	}
}
