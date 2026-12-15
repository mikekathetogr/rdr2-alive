using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal static class GunsBackPlan
{
	public static readonly string[] Always = new string[2] { "WEAPON_REVOLVER_CATTLEMAN:60", "WEAPON_REPEATER_CARBINE:100" };

	public static List<KeyValuePair<string, int>> Build(IEnumerable<string> stash)
	{
		List<string> order = new List<string>();
		Dictionary<string, int> ammo = new Dictionary<string, int>();
		foreach (string e in (stash ?? Enumerable.Empty<string>()).Concat(Always))
		{
			if (string.IsNullOrWhiteSpace(e))
			{
				continue;
			}
			string[] kv = e.Trim().Split(':');
			string w2 = kv[0].Trim().ToUpperInvariant();
			if (w2.StartsWith("WEAPON_") && !(w2 == "WEAPON_UNARMED"))
			{
				int a = 0;
				if (kv.Length > 1)
				{
					int.TryParse(kv[1], out a);
				}
				if (!ammo.ContainsKey(w2))
				{
					order.Add(w2);
					ammo[w2] = 0;
				}
				ammo[w2] = Math.Min(999, ammo[w2] + Math.Max(0, a));
			}
		}
		return order.Select((string w) => new KeyValuePair<string, int>(w, Math.Max(ammo[w], 30))).ToList();
	}
}
