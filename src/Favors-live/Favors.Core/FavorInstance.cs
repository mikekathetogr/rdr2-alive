using System.Collections.Generic;

namespace Favors.Core;

internal sealed class FavorInstance
{
	public string Id;

	public string DefId;

	public string Title;

	public string Town;

	public string Setup;

	public string Faction;

	public FavorState State = FavorState.Offered;

	public int OfferedOnDay;

	public int ResolvedOnDay;

	public string ChosenBranch = "";

	public string Outcome = "";

	public string Reward = "";

	public string RewardDetail = "";

	public string Twist = "";

	public bool TwistRevealed;

	public string CrewHeld = "";

	public readonly List<InfluenceDelta> Applied = new List<InfluenceDelta>();

	public readonly List<Branch> Branches = new List<Branch>();
}
