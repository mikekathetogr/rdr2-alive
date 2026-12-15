using System.Collections.Generic;

namespace OutfitMod;

public sealed class SquadHitJob
{
	public string SquadId;

	public string SquadName;

	public string Target;

	public string TargetKey;

	public string Gang;

	public string GangName;

	public string Kind;

	public string CampId;

	public float X;

	public float Y;

	public float FromX;

	public float FromY;

	public bool TakeAlive;

	public int Rank;

	public List<string> Ids = new List<string>();

	public int WinChance;

	public long LeftMin;

	public long ArriveMin;

	public long EtaMin;
}
