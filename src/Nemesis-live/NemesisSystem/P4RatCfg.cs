namespace NemesisSystem;

internal sealed class P4RatCfg
{
	public bool Enabled = true;

	public bool CrewRats = true;

	public bool EnemyRats = true;

	public bool Letters = true;

	public bool InterroLetters = true;

	public bool CarryLetter = true;

	public bool AttackPressure = true;

	public bool IsolationGate = true;

	public bool LogRolls = true;

	public bool CrewIdFix = true;

	public int IntervalGameMin = 720;

	public float TurnMaxPct = 20f;

	public float TurnSmarts = 0.15f;

	public float TurnBiasMin = 0.5f;

	public float TurnBiasMax = 1.5f;

	public float FindMaxPct = 25f;

	public float FindDim = 1f;

	public float FindAvg = 0.6f;

	public float FindSharp = 0.3f;

	public float FindBiasMin = 0.5f;

	public float FindBiasMax = 1.5f;

	public float FindLoyalW = 0.3f;

	public int FeedMikePct = 35;

	public int MaxEnemyRats = 12;

	public int MaxCrewRats = 2;

	public int PayLetterPct = 35;

	public int ThreatLetterPct = 25;

	public int ReleaseLetterPct = 15;

	public int CarryNormalPct = 10;

	public int PressFlipPct = 50;

	public int AccDim = 50;

	public int AccAvg = 75;

	public int AccSharp = 95;

	public float AttackFreqMult = 2f;

	public float TensionPerMin = 1.5f;

	public float WRat = 1.5f;

	public float PersonM = 30f;

	public int DeferMaxGameMin = 2880;

	public uint Seed = 2551u;

	public bool FamilyThreat = true;

	public int FamilyBasePct = 30;

	public int FamilyNotoriety = 5;

	public int FamilyLiePct = 50;
}
