namespace Favors.Core;

internal sealed class LifeSite
{
	public string Id;

	public string Town;

	public string Kind;

	public string Name;

	public float X;

	public float Y;

	public float Z;

	public LifeSite(string id, string town, string kind, string name, float x, float y, float z)
	{
		Id = id;
		Town = town;
		Kind = kind;
		Name = name;
		X = x;
		Y = y;
		Z = z;
	}
}
