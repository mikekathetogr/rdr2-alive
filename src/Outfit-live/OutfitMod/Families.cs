using System;
using System.Collections.Generic;

namespace OutfitMod;

internal static class Families
{
	private static readonly string[] Wives = new string[10] { "Martha", "Ida", "Clara", "Edith", "Lottie", "Nell", "Mae", "Hattie", "Rose", "Effie" };

	private static readonly string[] Sons = new string[8] { "Billy", "Tom", "Jesse", "Amos", "Eli", "Walt", "Sam", "Ned" };

	private static readonly string[] Daughters = new string[8] { "Annie", "Lucy", "Pearl", "Sadie", "Etta", "Josie", "Kate", "Belle" };

	public static readonly string[] Towns = new string[10] { "Valentine", "Rhodes", "Strawberry", "Blackwater", "Saint Denis", "Annesburg", "Van Horn", "Armadillo", "Tumbleweed", "Emerald Ranch" };

	public static uint Seed(string id)
	{
		uint h = 2166136261u;
		string text = id ?? "";
		foreach (char c in text)
		{
			h ^= c;
			h *= 16777619;
		}
		return h;
	}

	public static RivalFamily Make(string nemId, string name, string gang, int rank)
	{
		uint s = Seed(nemId + "|" + gang);
		List<string> parts = new List<string>();
		if (s % 5 != 0)
		{
			parts.Add("wife " + Wives[(s >> 3) % (uint)Wives.Length]);
		}
		int kids = (int)((s >> 7) % 3);
		for (int i = 0; i < kids; i++)
		{
			bool son = ((s >> 11 + i) & 1) == 0;
			string[] arr = (son ? Sons : Daughters);
			parts.Add((son ? "son " : "daughter ") + arr[(s >> 13 + i * 3) % (uint)arr.Length] + " (" + (int)(4 + (s >> 17 + i * 4) % 12) + ")");
		}
		if (parts.Count == 0)
		{
			parts.Add("an old mother");
		}
		return new RivalFamily
		{
			NemId = nemId,
			Of = name,
			Gang = gang,
			Rank = rank,
			Town = Towns[(s >> 21) % (uint)Towns.Length],
			Members = string.Join(", ", parts)
		};
	}

	public static string Who(RivalFamily f)
	{
		return ((f.Rank >= 5) ? "boss " : "lieutenant ") + f.Of;
	}

	public static string Line(RivalFamily f, Func<string, string> gangName)
	{
		return Who(f) + " (" + gangName(f.Gang) + "): " + f.Members + " in " + f.Town + (f.Held ? " - HELD by you" : "");
	}
}
