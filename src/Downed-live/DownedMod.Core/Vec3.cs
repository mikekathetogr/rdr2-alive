using System;
using System.Globalization;

namespace DownedMod.Core;

public struct Vec3
{
	public float X;

	public float Y;

	public float Z;

	public Vec3(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public float Dist(Vec3 o)
	{
		float num = X - o.X;
		float num2 = Y - o.Y;
		float num3 = Z - o.Z;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public float Dist2D(Vec3 o)
	{
		float num = X - o.X;
		float num2 = Y - o.Y;
		return (float)Math.Sqrt(num * num + num2 * num2);
	}

	public override string ToString()
	{
		return X.ToString("0.0", CultureInfo.InvariantCulture) + "," + Y.ToString("0.0", CultureInfo.InvariantCulture) + "," + Z.ToString("0.0", CultureInfo.InvariantCulture);
	}
}
