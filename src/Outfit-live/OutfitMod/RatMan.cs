namespace OutfitMod;

public sealed class RatMan
{
	public string Id;

	public string Name;

	public string Temper;

	public string Origin;

	public string State;

	public string Faction;

	public string Place;

	public int Loyalty;

	public int Nerve;

	public double DaysIn;

	public RatMan()
	{
	}

	public RatMan(string id, string name, int loyalty, string temper = "drifter", string state = "home", double daysIn = 10.0, string origin = null, string faction = null, string place = null, int nerve = 50)
	{
		Id = id;
		Name = name;
		Loyalty = loyalty;
		Temper = temper;
		State = state;
		DaysIn = daysIn;
		Origin = origin;
		Faction = faction;
		Place = place;
		Nerve = nerve;
	}
}
