using System;

namespace StrictLaw.Core;

internal static class LawRng
{
	public static ulong Mix(ulong z)
	{
		z += 11400714819323198485uL;
		z = (z ^ (z >> 30)) * 13787848793156543929uL;
		z = (z ^ (z >> 27)) * 10723151780598845931uL;
		return z ^ (z >> 31);
	}

	public static ulong Hash(string s)
	{
		ulong num = 14695981039346656037uL;
		if (s != null)
		{
			foreach (char c in s)
			{
				num ^= c;
				num *= 1099511628211L;
			}
		}
		return num;
	}

	public static int Roll(ulong seed, string stream, int day, int salt)
	{
		return (int)(Mix(seed ^ Mix(Hash(stream ?? "") ^ Mix(((ulong)(uint)day << 32) | (uint)salt))) % 100);
	}

	public static int Range(ulong seed, string stream, int day, int salt, int lo, int hi)
	{
		if (hi <= lo)
		{
			return lo;
		}
		ulong num = Mix(seed ^ Mix(Hash(stream ?? "") ^ Mix(((ulong)(uint)day << 32) | (uint)salt)) ^ 0x5DEECE66DuL);
		return lo + (int)(num % (ulong)(hi - lo + 1));
	}

	public static ulong NewSeed(DateTime now)
	{
		ulong num = Mix((ulong)now.Ticks ^ 0xC3A5C85C97CB3127uL);
		if (num != 0L)
		{
			return num;
		}
		return 1uL;
	}

	public static int Clamp(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}
}
