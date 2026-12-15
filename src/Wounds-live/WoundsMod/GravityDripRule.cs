using System;

namespace WoundsMod;

public static class GravityDripRule
{
	public enum State
	{
		OnBody,
		Falling,
		Pooled,
		Stopped
	}

	public enum Probe
	{
		Pending,
		HitSamePed,
		HitOther,
		Miss,
		Invalid
	}

	public enum Act
	{
		WaitProbe,
		SnapToHull,
		LeaveLip,
		FallStep,
		HitGround,
		Stop,
		Freeze
	}

	public static bool Enabled(bool gravityOn, bool bloodOn)
	{
		return gravityOn && bloodOn;
	}

	public static bool CanWriteBody(bool exists, bool dead, bool knockedOut, bool leftForDead)
	{
		if (exists && !dead && !knockedOut)
		{
			return !leftForDead;
		}
		return false;
	}

	public static bool AtCap(int active, int cap)
	{
		if (cap <= 0)
		{
			return true;
		}
		return active >= cap;
	}

	public static int LodBand(float distM, float nearM, float farM)
	{
		if (distM <= nearM)
		{
			return 0;
		}
		if (distM <= farM)
		{
			return 1;
		}
		return 2;
	}

	public static bool InRange(float dist2, float maxM)
	{
		if (maxM <= 0f)
		{
			return false;
		}
		return dist2 <= maxM * maxM;
	}

	public static Act PickOnBody(bool enabled, Probe probe, bool bleedEnded, int lod)
	{
		if (!enabled)
		{
			return Act.Stop;
		}
		if (lod >= 2)
		{
			return Act.Stop;
		}
		if (lod == 1)
		{
			return Act.Freeze;
		}
		if (bleedEnded)
		{
			return Act.LeaveLip;
		}
		switch (probe)
		{
		case Probe.Pending:
			return Act.WaitProbe;
		case Probe.HitSamePed:
			return Act.SnapToHull;
		case Probe.HitOther:
		case Probe.Miss:
		case Probe.Invalid:
			return Act.LeaveLip;
		default:
			return Act.LeaveLip;
		}
	}

	public static Act PickFalling(bool enabled, bool hitGround, float z, float groundZ, int lod)
	{
		if (!enabled)
		{
			return Act.Stop;
		}
		if (lod >= 2)
		{
			return Act.Stop;
		}
		if (lod == 1)
		{
			return Act.Freeze;
		}
		if (hitGround || z <= groundZ + 0.04f)
		{
			return Act.HitGround;
		}
		return Act.FallStep;
	}

	public static bool ShouldStain(bool canWriteBody, int stainsOnPed, int stainCap, float distSinceLastStain, float stainStepM)
	{
		if (!canWriteBody)
		{
			return false;
		}
		if (stainCap <= 0 || stainsOnPed >= stainCap)
		{
			return false;
		}
		return distSinceLastStain >= stainStepM;
	}

	public static int SpawnIntervalMs(float bleed, int minMs, int maxMs)
	{
		if (minMs < 50)
		{
			minMs = 50;
		}
		if (maxMs < minMs)
		{
			maxMs = minMs;
		}
		float num = bleed / 0.4f;
		if (num < 0f)
		{
			num = 0f;
		}
		if (num > 1f)
		{
			num = 1f;
		}
		return minMs + (int)((float)(maxMs - minMs) * (1f - num));
	}

	public static int PerPedCap(int globalCap)
	{
		if (globalCap <= 1)
		{
			return 1;
		}
		int num = globalCap / 4;
		if (num < 1)
		{
			num = 1;
		}
		if (num > 2)
		{
			num = 2;
		}
		return num;
	}

	public static void BodyProbe(float px, float py, float pz, float cx, float cy, float cz, float stepM, float inwardM, out float x1, out float y1, out float z1, out float x2, out float y2, out float z2)
	{
		float num = cx - px;
		float num2 = cy - py;
		float num3 = cz - pz;
		float num4 = (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (num4 > 0.001f)
		{
			num /= num4;
			num2 /= num4;
			num3 /= num4;
		}
		else
		{
			num = 0f;
			num2 = 0f;
			num3 = 0f;
		}
		if (stepM < 0.005f)
		{
			stepM = 0.005f;
		}
		if (inwardM < 0f)
		{
			inwardM = 0f;
		}
		x1 = px;
		y1 = py;
		z1 = pz;
		x2 = px + num * inwardM;
		y2 = py + num2 * inwardM;
		z2 = pz - stepM;
	}

	public static void Snap(float hitX, float hitY, float hitZ, float nx, float ny, float nz, float bump, out float x, out float y, out float z)
	{
		float num = (float)Math.Sqrt(nx * nx + ny * ny + nz * nz);
		if (num > 0.001f)
		{
			nx /= num;
			ny /= num;
			nz /= num;
		}
		else
		{
			nx = 0f;
			ny = 0f;
			nz = 1f;
		}
		if (bump < 0f)
		{
			bump = 0f;
		}
		x = hitX + nx * bump;
		y = hitY + ny * bump;
		z = hitZ + nz * bump;
	}

	public static void FallIntegrate(float dt, float grav, ref float vx, ref float vy, ref float vz, ref float x, ref float y, ref float z)
	{
		if (dt < 0f)
		{
			dt = 0f;
		}
		if (dt > 0.05f)
		{
			dt = 0.05f;
		}
		if (grav < 0f)
		{
			grav = 0f;
		}
		vz -= grav * dt;
		x += vx * dt;
		y += vy * dt;
		z += vz * dt;
	}

	public static float Dist3(float ax, float ay, float az, float bx, float by, float bz)
	{
		float num = ax - bx;
		float num2 = ay - by;
		float num3 = az - bz;
		return (float)Math.Sqrt(num * num + num2 * num2 + num3 * num3);
	}

	public static string Line(int ped, string state, int handle, int stains, string why)
	{
		return "[GRAVDRIP] ped=" + ped + " state=" + state + " fx=" + ((handle != 0) ? "1" : "0") + " stains=" + stains + (string.IsNullOrEmpty(why) ? "" : (" why=" + why));
	}

	public static bool UseBoneDrips(bool gravityOn)
	{
		return !gravityOn;
	}
}
