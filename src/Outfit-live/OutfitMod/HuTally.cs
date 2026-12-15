using System.Collections.Generic;

namespace OutfitMod;

internal sealed class HuTally
{
	public int Total;

	public readonly Dictionary<string, int> ByPlace = new Dictionary<string, int>();
}
