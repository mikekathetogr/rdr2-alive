namespace OutfitMod;

internal sealed class SelfHealView
{
	public int Ped;

	public string Name;

	public bool Exists = true;

	public bool Alive = true;

	public bool Mission;

	public bool Posted;

	public bool Mounted;

	public bool InVehicle;

	public bool Ragdoll;

	public bool Writhe;

	public bool Hogtied;

	public bool Carried;

	public bool HeldByOther;

	public bool OnJob;

	public bool Arresting;

	public bool InCombat;

	public bool PlayerInCombat;

	public bool PlayerMounting;

	public bool WoundsDown;

	public bool NoPulse;

	public bool Revivable;

	public float Health01 = 1f;

	public float Blood = 100f;

	public int Shock;

	public int OpenWounds;

	public int OpenLight;

	public int Serious;

	public string SeriousWhy;

	public int CalmForMs = int.MaxValue;

	public int UsedToday;

	public int CoolLeftMs;

	public int PocketLeft = 2;

	public int CampLeft;
}
