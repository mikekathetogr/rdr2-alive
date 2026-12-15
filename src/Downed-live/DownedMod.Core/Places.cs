using System;
using System.Collections.Generic;

namespace DownedMod.Core;

public static class Places
{
	public static Place Nearest(IList<Place> list, Vec3 from)
	{
		Place result = null;
		float num = float.MaxValue;
		if (list == null)
		{
			return null;
		}
		foreach (Place item in list)
		{
			if (item != null)
			{
				float num2 = item.Pos.Dist2D(from);
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public static Vec3 OffsetPoint(Vec3 origin, uint seed, float minDist, float maxDist)
	{
		uint num = Mix(seed);
		double num2 = (double)(num % 3600) / 10.0 * Math.PI / 180.0;
		float num3 = Math.Max(0f, maxDist - minDist);
		float num4 = minDist + ((num3 <= 0f) ? 0f : ((float)(Mix(num) % 1000) / 1000f * num3));
		return new Vec3(origin.X + (float)Math.Cos(num2) * num4, origin.Y + (float)Math.Sin(num2) * num4, origin.Z);
	}

	public static Vec3 AwayFrom(Vec3 origin, Vec3 awayFrom, float dist)
	{
		float num = origin.X - awayFrom.X;
		float num2 = origin.Y - awayFrom.Y;
		float num3 = (float)Math.Sqrt(num * num + num2 * num2);
		if (num3 < 0.01f)
		{
			num = 1f;
			num2 = 0f;
			num3 = 1f;
		}
		return new Vec3(origin.X + num / num3 * dist, origin.Y + num2 / num3 * dist, origin.Z);
	}

	public static uint Mix(uint x)
	{
		x ^= x >> 16;
		x *= 2146121005;
		x ^= x >> 15;
		x *= 2221713035u;
		x ^= x >> 16;
		return x;
	}
}
