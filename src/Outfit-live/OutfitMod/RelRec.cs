using System.Collections.Generic;

namespace OutfitMod;

public sealed class RelRec
{
	public string Key;

	public string Name;

	public string District;

	public int Jobs;

	public int Favors;

	public int Betrayals;

	public int Fails;

	public double Standing;

	public long LastDay;

	public List<string> Lines = new List<string>();
}
