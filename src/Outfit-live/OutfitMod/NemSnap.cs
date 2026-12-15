using System;
using System.Collections.Generic;

namespace OutfitMod;

internal sealed class NemSnap
{
	public Dictionary<int, NemPrint> Prints = new Dictionary<int, NemPrint>();

	public Dictionary<string, NemPerson> People = new Dictionary<string, NemPerson>();

	public Dictionary<string, NemMan> ById = new Dictionary<string, NemMan>();

	public Dictionary<int, NemMan> ByHandle = new Dictionary<int, NemMan>();

	public Dictionary<string, Dictionary<string, int>> Control = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, long> TreasuryRobbedAt = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, string> Treasuries = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public HashSet<string> CampsCleared = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	public bool HasWorld;

	public bool HasState;

	public DateTime LoadedUtc;
}
