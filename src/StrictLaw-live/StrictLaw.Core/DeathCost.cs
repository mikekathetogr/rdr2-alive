namespace StrictLaw.Core;

internal sealed class DeathCost
{
	public int Day;

	public string Town = "";

	public string KillerGang = "";

	public string Character = "";

	public int CashOnHand;

	public int CashLost;

	public int CashKept;

	public bool PurseSafe = true;

	public int RespectLossTown;

	public int RespectLossElsewhere;

	public int CrewLoyaltyHit;

	public int WeakCrewBelow;

	public int WeakCrewLeaveChance;

	public int RivalWindowDays;

	public int KillerBraveryGain;

	public bool WakeInjured = true;

	public bool GunsLost;

	public bool Permadeath;

	public string Line()
	{
		return "day=" + Inv.S(Day) + ";character=" + Character + ";town=" + Town + ";killer=" + ((KillerGang.Length > 0) ? KillerGang : "-") + ";cash=" + Inv.S(CashOnHand) + ";cashLost=" + Inv.S(CashLost) + ";cashKept=" + Inv.S(CashKept) + ";purseSafe=" + (PurseSafe ? "true" : "false") + ";respectTown=-" + Inv.S(RespectLossTown) + ";respectElsewhere=-" + Inv.S(RespectLossElsewhere) + ";crewLoyalty=-" + Inv.S(CrewLoyaltyHit) + ";weakCrewBelow=" + Inv.S(WeakCrewBelow) + ";weakCrewLeaveChance=" + Inv.S(WeakCrewLeaveChance) + ";rivalWindowDays=" + Inv.S(RivalWindowDays) + ";killerBravery=+" + Inv.S(KillerBraveryGain) + ";wakeInjured=" + (WakeInjured ? "true" : "false") + ";gunsLost=" + (GunsLost ? "true" : "false") + ";permadeath=" + (Permadeath ? "true" : "false") + ";applied=false";
	}
}
