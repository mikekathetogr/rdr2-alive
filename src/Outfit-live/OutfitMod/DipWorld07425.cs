using System;
using System.Collections.Generic;
using System.Linq;

namespace OutfitMod;

internal sealed class DipWorld07425
{
	public DateTime At;

	public Dictionary<string, int> Notoriety = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, int> Relations = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

	public List<string[]> Wars = new List<string[]>();

	public Dictionary<string, string[]> Leaders = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

	public bool FortKnown;

	public bool FortCleared;

	public bool HasWorld;

	public bool HasState;

	public HashSet<string> Destroyed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	public int Rel(string a, string b)
	{
		if (Relations.TryGetValue(a + "|" + b, out var v))
		{
			return v;
		}
		if (Relations.TryGetValue(b + "|" + a, out v))
		{
			return v;
		}
		return 0;
	}

	public List<string> WarsOf(string g)
	{
		return (from w in Wars
			where string.Equals(w[0], g, StringComparison.OrdinalIgnoreCase) || string.Equals(w[1], g, StringComparison.OrdinalIgnoreCase)
			select (!string.Equals(w[0], g, StringComparison.OrdinalIgnoreCase)) ? w[0] : w[1]).ToList();
	}
}
