using System.Collections.Generic;

namespace Favors.Core;

internal sealed class Branch
{
	public string Id;

	public string Label;

	public string ResolveText;

	public RewardKind Reward;

	public string RewardDetail;

	public readonly List<InfluenceDelta> Effects = new List<InfluenceDelta>();

	public bool IsFail;

	public bool RevealsTwist;

	public string Order = "";

	public string Risk = "";
}
