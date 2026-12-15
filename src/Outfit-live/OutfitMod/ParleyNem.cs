using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class ParleyNem
{
	public const string Lone = "drifters";

	private static string Norm(string s)
	{
		if (s == null)
		{
			return "";
		}
		s = s.Trim().ToLowerInvariant();
		if (s.StartsWith("the "))
		{
			s = s.Substring(4);
		}
		return s.Replace("'", "").Replace("’", "");
	}

	public static string Resolve(string affil, IDictionary<string, string> names)
	{
		string a = Norm(affil);
		if (a.Length != 0)
		{
			switch (a)
			{
			default:
				if (names == null)
				{
					break;
				}
				foreach (KeyValuePair<string, string> kv in names)
				{
					if (string.Equals(kv.Key, a, StringComparison.OrdinalIgnoreCase))
					{
						return kv.Key.ToLowerInvariant();
					}
					if (Norm(kv.Value) == a)
					{
						return kv.Key.ToLowerInvariant();
					}
				}
				return null;
			case "vdl":
			case "law":
			case "cop":
				break;
			}
		}
		return null;
	}

	public static string LoneGang(bool enabled, string resolved, bool hasNemId, bool nemFoe)
	{
		if (!(enabled && resolved == null && hasNemId && nemFoe))
		{
			return null;
		}
		return "drifters";
	}
}
