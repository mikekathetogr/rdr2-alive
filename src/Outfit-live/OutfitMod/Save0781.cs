using System.Collections.Generic;

namespace OutfitMod;

public sealed class Save0781
{
	public long EvDay;

	public int SetbackAtMin = -1;

	public int PositiveAtMin = -1;

	public bool SetbackDone;

	public bool PositiveDone;

	public long LastSetbackDay;

	public long LastPositiveDay;

	public List<string> EventLog = new List<string>();

	public Dictionary<string, RelRec> Rel = new Dictionary<string, RelRec>();

	public int GvgFights;
}
