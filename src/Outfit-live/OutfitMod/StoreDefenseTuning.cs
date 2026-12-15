namespace OutfitMod;

internal sealed class StoreDefenseTuning
{
	public int BraveNerve = 60;

	public int LeaveBasePct = 40;

	public int LeavePerExtraPct = 15;

	public int LeaveMinPct = 20;

	public int LeaveMaxPct = 95;

	public double BasePerMan = 1.0;

	public double LoyaltyWeight = 1.0;

	public double RaidPerMan = 1.0;

	public double DiceWeight = 1.0;

	public double HeldMinScore = 1.5;

	public double SkirmishMinScore;

	public int SkirmishLoyaltyDip = 5;

	public int OverrunLoyaltyDip = 10;

	public int FreezeDays = 2;

	public static readonly StoreDefenseTuning Default = new StoreDefenseTuning();
}
