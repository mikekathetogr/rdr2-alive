using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class ChestRows
{
	public struct Group
	{
		public string Gun;

		public int Count;
	}

	public static bool On = true;

	public static List<Group> Groups(IList<string> chest)
	{
		List<Group> L = new List<Group>();
		Dictionary<string, int> at = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		if (chest == null)
		{
			return L;
		}
		foreach (string item in chest)
		{
			string g = HandGuns.Name(item);
			if (!string.IsNullOrEmpty(g))
			{
				if (at.TryGetValue(g, out var i))
				{
					Group x = L[i];
					x.Count++;
					L[i] = x;
				}
				else
				{
					at[g] = L.Count;
					L.Add(new Group
					{
						Gun = g,
						Count = 1
					});
				}
			}
		}
		return L;
	}

	public static int FirstOf(IList<string> chest, string gun)
	{
		if (chest == null || string.IsNullOrEmpty(gun))
		{
			return -1;
		}
		for (int i = 0; i < chest.Count; i++)
		{
			if (string.Equals(HandGuns.Name(chest[i]), gun, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return -1;
	}

	public static string Label(string pretty, int count)
	{
		return "Arm him: " + pretty + " from the chest" + ((count > 1) ? (" (" + count + " in the chest)") : "");
	}
}
