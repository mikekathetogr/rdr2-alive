namespace OutfitMod;

internal sealed class ShopGun
{
	public string Weapon;

	public string Label;

	public int Cents;

	public int Ammo;

	public ShopGun(string weapon, string label, int cents, int ammo)
	{
		Weapon = weapon;
		Label = label;
		Cents = cents;
		Ammo = ammo;
	}
}
