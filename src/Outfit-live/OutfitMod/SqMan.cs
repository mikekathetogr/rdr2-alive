namespace OutfitMod;

internal sealed class SqMan
{
	public string Id;

	public string Name;

	public string State;

	public int Loyalty;

	public SqMan(string id, string name, string state, int loyalty)
	{
		Id = id;
		Name = name;
		State = state;
		Loyalty = loyalty;
	}
}
