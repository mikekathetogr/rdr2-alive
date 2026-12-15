using System.Collections.Generic;

namespace OutfitMod;

internal sealed class QuestCtx
{
	public string Giver;

	public string Town;

	public string District;

	public double Respect;

	public LawTier Law = LawTier.Watched;

	public int RelJobs;

	public int RelBetrayals;

	public string Target;

	public List<(string key, string town, float distM)> Dests = new List<(string, string, float)>();

	public Dictionary<QuestType, int> Weights;

	public double PayMult = 1.0;
}
