namespace NemesisSystem;

internal sealed class P4InfCfg
{
	public bool Enabled = true;

	public bool TurnOption = true;

	public bool TurnInTalk = true;

	public bool TurnInInterro = true;

	public bool TellOnTurn = true;

	public bool Bus = true;

	public float TurnBasePct = 55f;

	public float TurnDim = 1.3f;

	public float TurnAvg = 1f;

	public float TurnSharp = 0.5f;

	public float TurnTerrorW = 0.15f;

	public float TurnCapPct = 85f;

	public int BadRollMargin = 40;

	public int SeenFailNotoriety = 4;

	public int SeenBadNotoriety = 8;

	public int QuietGameDays = 4;

	public bool CrewBetrayal = true;

	public bool BetrayReassert = true;

	public int BetrayMaxLoyalty = 40;

	public int BetrayCheckGameMin = 60;

	public int BetrayCooldownGameMin = 10080;

	public int BetrayWarnGameMin = 90;

	public int BetrayStrikeWindowGameMin = 180;

	public int BetrayWarnSharpPct = 30;

	public float BetrayMaxPct = 3f;

	public float BetrayNearM = 60f;

	public bool StoreRatLetters = true;

	public int KeepLetters = 20;

	public bool FlipBus = true;

	public bool TurnStandIns = true;

	public bool TurnStandInTalk = true;
}
