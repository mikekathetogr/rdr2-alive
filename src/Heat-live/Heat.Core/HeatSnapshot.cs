using System.Collections.Generic;

namespace Heat.Core;

internal sealed class HeatSnapshot
{
	public ulong Seed;

	public int Day;

	public int Hour;

	public int LocalAnchorTickDay;

	public int SquadSize;

	public int Seq;

	public bool Lookouts;

	public int WakeGraceUntilGameMin = -1;

	public List<GangHeat> Gangs = new List<GangHeat>();

	public List<HitSquad> Squads = new List<HitSquad>();

	public List<Sleeper> Sleepers = new List<Sleeper>();

	public List<Vendetta> Vendettas = new List<Vendetta>();

	public List<NewsItem> News = new List<NewsItem>();

	public List<DiceRoll> Rolls = new List<DiceRoll>();
}
