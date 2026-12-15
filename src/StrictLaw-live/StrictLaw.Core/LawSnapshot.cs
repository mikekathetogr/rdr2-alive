using System.Collections.Generic;

namespace StrictLaw.Core;

internal sealed class LawSnapshot
{
	public ulong Seed;

	public int Day;

	public int Hour;

	public int LocalAnchorTickDay;

	public int SquadSize;

	public int Seq;

	public string LastSuccession = "";

	public Character Char;

	public List<TownLaw> Towns = new List<TownLaw>();

	public List<Fallen> Fallen = new List<Fallen>();

	public List<DeathCost> DeathCosts = new List<DeathCost>();

	public List<DiceRoll> Rolls = new List<DiceRoll>();
}
