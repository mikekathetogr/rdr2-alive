using System.Collections.Generic;

namespace WoundsMod;

public sealed class HitInput
{
	public Dictionary<int, Vec3> Bones = new Dictionary<int, Vec3>();

	public Vec3 Impact;

	public Vec3 Shooter;

	public int DamageBone;

	public bool Melee;

	public CaliberProfile Profile;

	public bool Estimated;

	public uint GunBlowWeapon;

	public float RangeM;
}
