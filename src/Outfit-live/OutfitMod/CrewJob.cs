using System.Collections.Generic;
using RDR2.Math;

namespace OutfitMod;

internal sealed class CrewJob
{
	public string Kind;

	public int Phase;

	public int Until;

	public int Body;

	public int Got;

	public int Looted;

	public Vector3 To;

	public bool Retask;

	public string LastWhy;

	public int Guns;

	public readonly Queue<int> Bodies = new Queue<int>();

	public HoldState07396 Hold;

	public float Best07507 = float.MaxValue;

	public int CheckAt07507;

	public int Started07507;

	public int Resends07507;
}
