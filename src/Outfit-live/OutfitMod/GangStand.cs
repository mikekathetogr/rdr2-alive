using System;
using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

internal static class GangStand
{
	public static double Of(IDictionary<string, double> map, string gang)
	{
		if (string.IsNullOrEmpty(gang) || map == null)
		{
			return 0.0;
		}
		if (map.TryGetValue(gang, out var v))
		{
			return v;
		}
		foreach (KeyValuePair<string, double> kv in map)
		{
			if (string.Equals(kv.Key, gang, StringComparison.OrdinalIgnoreCase))
			{
				return kv.Value;
			}
		}
		return 0.0;
	}

	public static string Invariant(double v)
	{
		return v.ToString("0.###", CultureInfo.InvariantCulture);
	}
}
