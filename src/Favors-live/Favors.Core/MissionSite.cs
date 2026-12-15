namespace Favors.Core;

internal sealed class MissionSite
{
	public string Id;

	public string District;

	public string Name;

	public float X;

	public float Y;

	public float Z;

	public MissionSite(string id, string district, string name, float x, float y, float z)
	{
		Id = id;
		District = district;
		Name = name;
		X = x;
		Y = y;
		Z = z;
	}
}
