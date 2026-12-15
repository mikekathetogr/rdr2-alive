namespace NemesisSystem;

internal sealed class P4ThreatCfg
{
	public bool Enabled = true;

	public bool UseWar = true;

	public bool TownNeedsCrew = true;

	public float CrewRadiusM = 40f;

	public float WCrew = 1f;

	public float WTown = 1.5f;

	public float WAggr = 1f;

	public float AggrPerStep = 4f;

	public float RankMult = 0.1f;

	public float ResMult = 0.3f;

	public float PerScore = 0.3f;

	public float RandomMax = 1f;

	public float WarSquadMult = 1.75f;

	public int CrewCap = 6;

	public int AggrDays = 3;

	public int AggrCap = 3;

	public int MaxSquad = 10;

	public bool WarLinkFix = true;

	public bool WarLinkMirror = true;

	public bool WarMultFromGangWar2 = true;

	internal P4ThreatCfg Copy()
	{
		return (P4ThreatCfg)MemberwiseClone();
	}
}
