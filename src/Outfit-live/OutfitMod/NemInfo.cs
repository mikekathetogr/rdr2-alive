using System.Collections.Generic;

namespace OutfitMod;

internal sealed class NemInfo
{
	public string Name;

	public string Temper;

	public string Faction;

	public string NemId;

	public string AcqId;

	public string Town;

	public int Fear = -1;

	public int Grudge = -1;

	public int Rank;

	public int Like;

	public bool Met;

	public List<string> Quirks = new List<string>();

	public List<string> Skills = new List<string>();

	public bool Known
	{
		get
		{
			if (NemId == null)
			{
				return AcqId != null;
			}
			return true;
		}
	}
}
