using System.Collections.Generic;

namespace OutfitMod;

public sealed class CrewFavourJob
{
	public string FavourId;

	public string Title;

	public string Asker;

	public string District;

	public string Kind;

	public float X;

	public float Y;

	public List<string> Ids = new List<string>();

	public int WinChance;

	public int Risk;

	public long LeftMin;

	public long ArriveMin;

	public long EtaMin;
}
