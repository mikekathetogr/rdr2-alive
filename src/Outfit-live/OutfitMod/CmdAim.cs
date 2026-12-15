using System;

namespace OutfitMod;

internal static class CmdAim
{
	public static void Forward(float pitchDeg, float yawDeg, out float dx, out float dy, out float dz)
	{
		double p = (double)pitchDeg * Math.PI / 180.0;
		double y = (double)yawDeg * Math.PI / 180.0;
		dx = (float)((0.0 - Math.Sin(y)) * Math.Cos(p));
		dy = (float)(Math.Cos(y) * Math.Cos(p));
		dz = (float)Math.Sin(p);
	}

	public static float RayMiss(float ox, float oy, float oz, float dx, float dy, float dz, float px, float py, float pz, float maxM, out float along)
	{
		float vx = px - ox;
		float vy = py - oy;
		float vz = pz - oz;
		along = vx * dx + vy * dy + vz * dz;
		if (along <= 0.5f || along > maxM)
		{
			return -1f;
		}
		float num = vx - along * dx;
		float cy = vy - along * dy;
		float cz = vz - along * dz;
		return (float)Math.Sqrt(num * num + cy * cy + cz * cz);
	}

	public static float Tolerance(float along)
	{
		return 0.9f + along * 0.02f;
	}

	public static float Score(float miss, float along)
	{
		if (!(miss < 0f) && !(miss > Tolerance(along)))
		{
			return miss / Tolerance(along) + along * 0.002f;
		}
		return -1f;
	}
}
