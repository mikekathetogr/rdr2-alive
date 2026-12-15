namespace Favors.Core;

internal sealed class MissionPlan
{
	public string FavorId;

	public string DefId;

	public string Town;

	public string District;

	public string Faction;

	public string FactionName;

	public string Giver;

	public string GiverRole;

	public string Mark;

	public string SiteId;

	public string SiteName;

	public string TellId;

	public string MarkId;

	public string MarkRole;

	public string MarkCampId;

	public string MarkSource;

	public string RosterWhy;

	public string LifeKind;

	public float GX;

	public float GY;

	public float GZ;

	public float SX;

	public float SY;

	public float SZ;

	public int Decoys;

	public int Guards;

	public int PayCents;

	public int QuietBonusCents;

	public MissionStage Stage;

	public bool Identified;

	public bool Alerted;

	public bool MarkDead;

	public bool Quiet;

	public bool ByYou;

	public bool TakenAlive;

	public int WrongKills;

	public long AcceptedMin;

	public long ExpiresMin;

	public string Outcome = "";

	public string AlertWhy = "";
}
