using System;
using System.Collections.Generic;

namespace OutfitMod;

public sealed class Save0780
{
	public long CapDay;

	public int RansomsToday;

	public int SalesToday;

	public double Law;

	public string LawTier;

	public long DecayDay;

	public Dictionary<string, double> GangVol = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	public double LawVol;

	public List<string> DecayLog = new List<string>();
}
