// Seeded randomness for WORLD events only (never for the human element - that is each module's own dice, shown in debug).
// Deterministic: the same (world seed, stream, day, salt) always gives the same number, so a reloaded day replays the same
// world and a bug report can be replayed. SplitMix64 over an FNV-1a hash of the stream name.
using System;

namespace WorldSim.Core;

internal static class WorldRng
{
	public static ulong Mix(ulong z)
	{
		z += 0x9E3779B97F4A7C15UL;
		z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
		z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
		return z ^ (z >> 31);
	}

	public static ulong Hash(string s)
	{
		ulong h = 14695981039346656037UL;
		if (s != null) foreach (char c in s) { h ^= c; h *= 1099511628211UL; }
		return h;
	}

	/// 0..99
	public static int Roll(ulong worldSeed, string stream, int day, int salt)
	{
		ulong z = Mix(worldSeed ^ Mix(Hash(stream ?? "") ^ Mix((ulong)(uint)day << 32 | (uint)salt)));
		return (int)(z % 100UL);
	}

	/// lo..hi inclusive
	public static int Range(ulong worldSeed, string stream, int day, int salt, int lo, int hi)
	{
		if (hi <= lo) return lo;
		ulong z = Mix(worldSeed ^ Mix(Hash(stream ?? "") ^ Mix((ulong)(uint)day << 32 | (uint)salt)) ^ 0x5DEECE66DUL);
		return lo + (int)(z % (ulong)(hi - lo + 1));
	}

	public static ulong NewSeed(DateTime now)
	{
		ulong s = Mix((ulong)now.Ticks ^ 0xA5A5A5A55A5A5A5AUL);
		return s == 0 ? 1 : s;
	}
}
