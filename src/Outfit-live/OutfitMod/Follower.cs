namespace OutfitMod;

internal sealed class Follower
{
	public Member M;

	public int Ped;

	public int Horse;

	public int Blip;

	public string Mode = "follow";

	public int NextTask;

	public bool FollowMounted;

	public bool FootFollowing;

	public bool FootRun;

	public bool Blocking;

	public int Stuck;

	public int FollowLogAt;

	public bool WasCombat;

	public int Slot;

	public bool AtPost;

	public PostTripState Trip;

	public bool PostIdling;

	public int PatrolLeg;
}
