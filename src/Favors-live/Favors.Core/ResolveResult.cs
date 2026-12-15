using System.Collections.Generic;

namespace Favors.Core;

internal sealed class ResolveResult
{
	public bool Ok;

	public string Outcome;

	public string Chronicle;

	public string Reward;

	public string RewardDetail;

	public readonly List<InfluenceDelta> Effects = new List<InfluenceDelta>();

	public readonly List<string> AppliedNotes = new List<string>();
}
