namespace OutfitMod;

internal struct RescueMan
{
	public string Name;

	public string Gang;

	public string Place;

	public string Dir;

	public float Km;

	public RescueMan(string name, string gang, string place, string dir, float km)
	{
		Name = name;
		Gang = gang;
		Place = place;
		Dir = dir;
		Km = km;
	}
}
