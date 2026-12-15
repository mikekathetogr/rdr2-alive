namespace OutfitMod;

internal sealed class CrewView
{
	public int Ped;

	public string Name;

	public bool Alive = true;

	public bool Downed;

	public bool OnShootJob;

	public bool OnOtherJob;

	public bool Holding;

	public bool HasGun = true;

	public bool FistsOnly;

	public bool Posted;

	public bool HubHeld;

	public bool InVehicle;

	public bool HitSuspect;

	public float DistToSuspect = 999f;
}
