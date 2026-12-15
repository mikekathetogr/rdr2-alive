using System;

namespace WoundsMod;

public struct Vec3
{
	public float X;

	public float Y;

	public float Z;

	public float Length => (float)Math.Sqrt(X * X + Y * Y + Z * Z);

	public Vec3 Normalized
	{
		get
		{
			float length = Length;
			if (!(length < 1E-06f))
			{
				return this * (1f / length);
			}
			return new Vec3(0f, 0f, 0f);
		}
	}

	public bool IsZero
	{
		get
		{
			if (Math.Abs(X) < 0.0001f && Math.Abs(Y) < 0.0001f)
			{
				return Math.Abs(Z) < 0.0001f;
			}
			return false;
		}
	}

	public Vec3(float x, float y, float z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public static Vec3 operator +(Vec3 a, Vec3 b)
	{
		return new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static Vec3 operator -(Vec3 a, Vec3 b)
	{
		return new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static Vec3 operator *(Vec3 a, float s)
	{
		return new Vec3(a.X * s, a.Y * s, a.Z * s);
	}

	public static float Dot(Vec3 a, Vec3 b)
	{
		return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
	}

	public static Vec3 Cross(Vec3 a, Vec3 b)
	{
		return new Vec3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
	}

	public override string ToString()
	{
		return X.ToString("0.00") + "," + Y.ToString("0.00") + "," + Z.ToString("0.00");
	}
}
