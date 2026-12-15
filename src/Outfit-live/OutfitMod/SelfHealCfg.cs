namespace OutfitMod;

internal sealed class SelfHealCfg
{
	public bool Enabled = true;

	public int CalmMs = 8000;

	public int HealMs = 6000;

	public int CooldownMs = 90000;

	public int PerDay = 2;

	public int MaxAtOnce = 1;

	public int HitHp = 5;

	public float HpBelow = 0.6f;

	public float BloodBelow = 95f;

	public float SeriousBloodBelow = 75f;

	public float HpTo = 0.75f;

	public int SeriousShock = 2;

	public bool NeedMeds = true;

	public int PocketStart = 2;

	public int CampUnits = 1;
}
