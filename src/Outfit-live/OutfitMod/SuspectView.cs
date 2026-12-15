namespace OutfitMod;

internal sealed class SuspectView
{
	public int Ped;

	public bool Exists = true;

	public bool Human = true;

	public bool IsPlayer;

	public bool Dead;

	public bool WoundsHandsOff;

	public bool WoundsDown;

	public bool Writhe;

	public bool Hogtied;

	public bool BeingHogtied;

	public bool Cuffed;

	public bool Carried;

	public bool Grappled;

	public bool IsCrew;

	public bool IsOurMan;

	public bool IsCaptive;

	public bool IsHostage;

	public bool HeldByOtherMod;

	public bool Story;

	public bool InVehicle;

	public bool Mounted;

	public bool Fleeing;

	public bool MovingAway;

	public bool Armed;

	public bool Intimidated;

	public float DistToCrew = 999f;

	public float DistToPlayer = 999f;

	public int LastHitMs;

	public float Health01 = 1f;

	public float Blood = 100f;

	public float Shock;

	public int Wounds;

	public int Nerve = -1;

	public bool Gang;
}
