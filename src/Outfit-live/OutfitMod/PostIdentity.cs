using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class PostIdentity
{
	public struct Who
	{
		public string RecId;

		public string Name;

		public string Gang;

		public int Ped;

		public string Where;
	}

	private static bool Same(string a, string b)
	{
		if (!string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b))
		{
			return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool RealName(string n)
	{
		if (string.IsNullOrWhiteSpace(n))
		{
			return false;
		}
		string t = n.Trim().ToLowerInvariant();
		switch (t)
		{
		default:
			if (!t.EndsWith(" man"))
			{
				return t.IndexOf(' ') > 0;
			}
			goto case "him";
		case "him":
		case "he":
		case "prisoner":
		case "captive":
		case "stranger":
		case "?":
			return false;
		}
	}

	public static string TakenBy(string recId, string name, string gang, int self, IEnumerable<Who> alive)
	{
		if (alive == null)
		{
			return null;
		}
		foreach (Who w in alive)
		{
			if (self == 0 || w.Ped != self)
			{
				if (Same(recId, w.RecId))
				{
					return w.Where ?? "elsewhere";
				}
				if (RealName(name) && Same(name, w.Name) && (string.IsNullOrEmpty(gang) || string.IsNullOrEmpty(w.Gang) || Same(gang, w.Gang)))
				{
					return w.Where ?? "elsewhere";
				}
			}
		}
		return null;
	}

	public static string OldRecordFor(string old, IEnumerable<Who> alive)
	{
		if (!string.IsNullOrEmpty(old) && TakenBy(old, null, null, 0, alive) == null)
		{
			return old;
		}
		return null;
	}
}
