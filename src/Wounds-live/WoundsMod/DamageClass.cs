namespace WoundsMod;

public static class DamageClass
{
	public static DamageKind Classify(bool byGun, bool byMelee, bool byFire, bool byAnimal, bool hasBone, bool byAnyPed, bool anyWeapon)
	{
		if (byAnimal)
		{
			return DamageKind.Animal;
		}
		if (byMelee)
		{
			return DamageKind.Melee;
		}
		if (byFire)
		{
			return DamageKind.Fire;
		}
		if (byGun)
		{
			return DamageKind.Gun;
		}
		return DamageKind.Fall;
	}

	public static DamageKind ResolvePollKind(DamageKind kind, bool verifiedUnarmed, bool hasWeaponEvidence, bool playerWasDamager, int millisecondsSincePlayerShot)
	{
		if (kind == DamageKind.Animal || kind == DamageKind.Fire)
		{
			return kind;
		}
		if (verifiedUnarmed)
		{
			return DamageKind.Melee;
		}
		if (kind == DamageKind.Gun && (!hasWeaponEvidence || (playerWasDamager && millisecondsSincePlayerShot > 700)))
		{
			return DamageKind.Fall;
		}
		return kind;
	}
}
