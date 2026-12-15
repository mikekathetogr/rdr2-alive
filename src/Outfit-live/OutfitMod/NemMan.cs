using System.Collections.Generic;

namespace OutfitMod;

internal sealed class NemMan
{
	public string Id;

	public string Name;

	public string Gang;

	public string Temper;

	public string CampId;

	public int Rank;

	public int Fear = -1;

	public int Hate = -1;

	public int LastHandle;

	public uint LastModel;

	public float X;

	public float Y;

	public float Z;

	public bool Alive = true;

	public string Personality;

	public List<string> Quirks = new List<string>();

	public List<string> Skills = new List<string>();
}
