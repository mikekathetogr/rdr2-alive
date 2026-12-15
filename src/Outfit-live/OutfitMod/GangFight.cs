using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GangFight
{
	public const string CrewGang = "vdl";

	public static bool IsFightingGang(string g)
	{
		if (!string.IsNullOrEmpty(g) && g != "army" && g != "wapiti" && g != "law")
		{
			return g != "lawmen";
		}
		return false;
	}

	public static HashSet<string> Allies(string spec)
	{
		HashSet<string> s = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string[] array = (spec ?? "").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] ab = array[i].Split('+');
			if (ab.Length == 2)
			{
				string a = ab[0].Trim();
				string b = ab[1].Trim();
				if (a.Length != 0 && b.Length != 0)
				{
					s.Add(Key(a, b));
				}
			}
		}
		return s;
	}

	public static string Key(string a, string b)
	{
		if (string.CompareOrdinal(a.ToLowerInvariant(), b.ToLowerInvariant()) > 0)
		{
			return b.ToLowerInvariant() + "+" + a.ToLowerInvariant();
		}
		return a.ToLowerInvariant() + "+" + b.ToLowerInvariant();
	}

	public static bool Hostile(GvgPed a, GvgPed b, float rangeM, bool crewEngage, Func<string, double> standing, double crewMaxStanding, HashSet<string> allies)
	{
		if (a == null || b == null || a.Id == b.Id || a.HandsOff || b.HandsOff)
		{
			return false;
		}
		if (!IsFightingGang(a.Gang) || !IsFightingGang(b.Gang))
		{
			return false;
		}
		if (string.Equals(a.Gang, b.Gang, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (a.Crew && b.Crew)
		{
			return false;
		}
		if (Dist(a, b) > rangeM)
		{
			return false;
		}
		if (a.Crew || b.Crew)
		{
			if (!crewEngage)
			{
				return false;
			}
			string rival = (a.Crew ? b.Gang : a.Gang);
			return (standing?.Invoke(rival) ?? 0.0) <= crewMaxStanding;
		}
		if (allies != null && allies.Contains(Key(a.Gang, b.Gang)))
		{
			return false;
		}
		return true;
	}

	public static float Dist(GvgPed a, GvgPed b)
	{
		float num = a.X - b.X;
		float dy = a.Y - b.Y;
		float dz = a.Z - b.Z;
		return (float)Math.Sqrt(num * num + dy * dy + dz * dz);
	}

	public static List<(GvgPed a, GvgPed b)> Pairs(List<GvgPed> men, float rangeM, int maxPairs, bool crewEngage, Func<string, double> standing, double crewMaxStanding, HashSet<string> allies)
	{
		List<(GvgPed a, GvgPed b, float d)> all = new List<(GvgPed a, GvgPed b, float d)>();
		if (men == null)
		{
			return new List<(GvgPed, GvgPed)>();
		}
		for (int i = 0; i < men.Count; i++)
		{
			for (int j = i + 1; j < men.Count; j++)
			{
				GvgPed a = men[i];
				GvgPed b = men[j];
				if ((!a.InCombat || !b.InCombat) && Hostile(a, b, rangeM, crewEngage, standing, crewMaxStanding, allies))
				{
					all.Add((a, b, Dist(a, b)));
				}
			}
		}
		HashSet<int> used = new HashSet<int>();
		List<(GvgPed, GvgPed)> L = new List<(GvgPed, GvgPed)>();
		foreach (var p in from x in all
			orderby x.d, x.a.Id, x.b.Id
			select x)
		{
			if (L.Count >= Math.Max(0, maxPairs))
			{
				break;
			}
			if (!used.Contains(p.Item1.Id) && !used.Contains(p.Item2.Id))
			{
				used.Add(p.Item1.Id);
				used.Add(p.Item2.Id);
				L.Add((p.Item1, p.Item2));
			}
		}
		return L;
	}
}
