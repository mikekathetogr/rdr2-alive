namespace OutfitMod;

internal sealed class OutpostSpot
{
	public readonly string Id;

	public readonly string District;

	public readonly string Name;

	public readonly OutpostKind Kind;

	public readonly float X;

	public readonly float Y;

	public readonly float Z;

	public readonly int Money;

	public string KindName => OutpostTable.KindName(Kind);

	public OutpostSpot(string id, string district, string name, OutpostKind kind, float x, float y, float z, int money)
	{
		Id = id;
		District = district;
		Name = name;
		Kind = kind;
		X = x;
		Y = y;
		Z = z;
		Money = money;
	}
}
