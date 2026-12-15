namespace Heat.Core;

internal sealed class PlacePoint
{
	public readonly string Name;

	public readonly string Source;

	public readonly float X;

	public readonly float Y;

	public readonly float Z;

	public readonly bool Verified;

	public PlacePoint(string name, float x, float y, float z, bool verified, string source)
	{
		Name = name;
		X = x;
		Y = y;
		Z = z;
		Verified = verified;
		Source = source;
	}
}
