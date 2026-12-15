namespace OutfitMod;

internal sealed class CrewJobCfg
{
	public int MinMen = 1;

	public int MaxMen = 4;

	public int TargetWin = 60;

	public double MinPerKm = 20.0;

	public double MinMinutes = 60.0;

	public double MaxMinutes = 720.0;

	public int WinBase = 45;

	public int WinPerMan = 10;

	public int WinPerLoyalty10 = 2;

	public int NearBonus = 15;

	public int WinMin = 10;

	public int WinMax = 90;

	public double RiskWeight = 0.4;

	public int WinDeathPct = 4;

	public int WinHurtPct = 15;

	public int LossDeathPct = 15;

	public int LossHurtPct = 35;

	public int ThanksMin = 10;

	public int ThanksMax = 25;

	public int FailRespect = 5;

	public int LoyaltyWin = 3;

	public int LoyaltyLoss = -3;

	public float NearM = 250f;

	public int CooldownMin = 120;

	public int ExpiryPadMin = 60;
}
