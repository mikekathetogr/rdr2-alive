using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class PosseHorse
{
	public static PosseHorseStep Decide(bool enabled, HorseView v)
	{
		if (v == null || !v.Follow)
		{
			return PosseHorseStep.Skip;
		}
		if (!v.PlayerMounted)
		{
			return PosseHorseStep.Dismount;
		}
		if (v.RiderMounted)
		{
			return PosseHorseStep.Mount;
		}
		if (!enabled)
		{
			if (!v.HasLiveHorse)
			{
				return PosseHorseStep.Spawn;
			}
			return PosseHorseStep.Mount;
		}
		if (v.HasLiveHorse)
		{
			return PosseHorseStep.Mount;
		}
		if (v.HorseLost)
		{
			return PosseHorseStep.FootDead;
		}
		if (v.InTownZone)
		{
			return PosseHorseStep.FootTown;
		}
		return PosseHorseStep.Spawn;
	}

	public static bool InTownZone(bool hasTown, float distToStore, float townRadius, float outOfTownM)
	{
		if (hasTown && distToStore >= 0f)
		{
			return distToStore <= townRadius + Math.Max(0f, outOfTownM);
		}
		return false;
	}

	public static string ModelFor(string memberId, IList<string> pool, int bump = 0)
	{
		if (pool == null || pool.Count == 0)
		{
			return null;
		}
		uint h = 2166136261u;
		string text = memberId ?? "";
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		int i = (int)((uint)((int)h + Math.Max(0, bump)) % (uint)pool.Count);
		return pool[i];
	}

	public static string Next(string current, IList<string> pool)
	{
		if (pool == null || pool.Count == 0)
		{
			return current;
		}
		int i = -1;
		for (int j = 0; j < pool.Count; j++)
		{
			if (string.Equals(pool[j], current, StringComparison.OrdinalIgnoreCase))
			{
				i = j;
				break;
			}
		}
		return pool[(i + 1 + pool.Count) % pool.Count];
	}

	public static List<string> ParsePool(string csv, string fallback)
	{
		List<string> i = new List<string>();
		string[] array = (csv ?? "").Split(',', ';');
		for (int j = 0; j < array.Length; j++)
		{
			string t = array[j].Trim();
			if (t.Length > 0 && !i.Contains(t))
			{
				i.Add(t);
			}
		}
		if (i.Count == 0 && !string.IsNullOrWhiteSpace(fallback))
		{
			i.Add(fallback.Trim());
		}
		return i;
	}

	public static string DeadMsg(string name)
	{
		return (string.IsNullOrEmpty(name) ? "Your man" : name) + "'s horse is down. He'll follow you on foot till he's back at camp.";
	}

	public static string NewHorseMsg(string name)
	{
		return (string.IsNullOrEmpty(name) ? "Your man" : name) + " got a new horse at camp.";
	}
}
