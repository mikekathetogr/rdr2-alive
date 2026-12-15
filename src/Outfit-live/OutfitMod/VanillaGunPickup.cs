using System;
using System.Collections.Generic;
using System.Text;

namespace OutfitMod;

internal static class VanillaGunPickup
{
	public static uint Hash(string s)
	{
		uint h = 0u;
		byte[] bytes = Encoding.UTF8.GetBytes((s ?? "").ToLowerInvariant());
		foreach (byte b in bytes)
		{
			h += b;
			h += h << 10;
			h ^= h >> 6;
		}
		h += h << 3;
		h ^= h >> 11;
		return h + (h << 15);
	}

	public static string PickupTypeName(string weapon)
	{
		if (!string.IsNullOrEmpty(weapon) && weapon.StartsWith("WEAPON_", StringComparison.OrdinalIgnoreCase))
		{
			return "PICKUP_" + weapon;
		}
		return null;
	}

	public static IEnumerable<KeyValuePair<string, string>> AliasModels(IDictionary<string, string> worldModels)
	{
		if (worldModels == null)
		{
			yield break;
		}
		foreach (KeyValuePair<string, string> kv in worldModels)
		{
			if (!string.IsNullOrEmpty(kv.Key) && kv.Key.StartsWith("w_", StringComparison.OrdinalIgnoreCase))
			{
				string rest = kv.Key.Substring(2);
				yield return new KeyValuePair<string, string>("p_" + rest, kv.Value);
				yield return new KeyValuePair<string, string>("s_" + rest, kv.Value);
				yield return new KeyValuePair<string, string>("p_pickup_" + rest, kv.Value);
			}
		}
	}

	public static Dictionary<int, string> HashMap(IDictionary<string, string> worldModels)
	{
		Dictionary<int, string> i = new Dictionary<int, string>();
		if (worldModels != null)
		{
			foreach (KeyValuePair<string, string> kv2 in worldModels)
			{
				add(kv2.Key, kv2.Value);
				add(kv2.Value, kv2.Value);
				add(PickupTypeName(kv2.Value), kv2.Value);
			}
			foreach (KeyValuePair<string, string> kv in AliasModels(worldModels))
			{
				add(kv.Key, kv.Value);
			}
		}
		return i;
		void add(string name, string weapon)
		{
			if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(weapon))
			{
				int j = (int)Hash(name);
				if (!i.ContainsKey(j))
				{
					i[j] = weapon;
				}
			}
		}
	}

	public static string Resolve(string worldWeapon, bool isPickup, string pickupWeapon, bool vanillaPickups)
	{
		if (!string.IsNullOrEmpty(worldWeapon))
		{
			return worldWeapon;
		}
		if (vanillaPickups && isPickup && !string.IsNullOrEmpty(pickupWeapon))
		{
			return pickupWeapon;
		}
		return null;
	}

	public static string ScanLine(int worldGuns, int vanillaPickups, int toBag, int leftAlone, int dead)
	{
		return "[BAGGUNS] fight over: " + worldGuns + " gun object(s) seen near you, " + vanillaPickups + " vanilla pickup(s), " + toBag + " to bag, " + leftAlone + " left alone (vanilla / too far / by you), " + dead + " dead within range";
	}
}
