using System.Collections.Generic;

namespace OutfitMod;

internal sealed class Skirmish
{
	public string Key;

	public string Town;

	public string GangA;

	public string GangB;

	public readonly List<int> A = new List<int>();

	public readonly List<int> B = new List<int>();

	public int StartedAt;

	public int Spawning;

	public bool Done;
}
