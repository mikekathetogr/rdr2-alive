using System.Globalization;

namespace DownedMod.Core;

public sealed class Place
{
	public string Name;

	public Vec3 Pos;

	public float Heading;

	public Place(string name, float x, float y, float z, float heading = 0f)
	{
		Name = name;
		Pos = new Vec3(x, y, z);
		Heading = heading;
	}

	public static Place Parse(string name, string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string[] array = value.Split(',');
		if (array.Length < 3)
		{
			return null;
		}
		float v = 0f;
		if (!F(array[0], out var v2) || !F(array[1], out var v3) || !F(array[2], out var v4))
		{
			return null;
		}
		if (array.Length > 3)
		{
			F(array[3], out v);
		}
		return new Place(name.Trim(), v2, v3, v4, v);
	}

	private static bool F(string s, out float v)
	{
		return float.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
	}
}
