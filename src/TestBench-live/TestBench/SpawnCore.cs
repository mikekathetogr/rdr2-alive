using System;

namespace TestBench;

public static class SpawnCore
{
	public enum Next
	{
		Wait,
		Clear,
		NextModel,
		GiveUp
	}

	public static bool Enabled = true;

	public static int Tries = 8;

	public static int GapMs = 600;

	public static int CrowdPool = 140;

	public static int CrowdNear = 80;

	public static float CrowdNearM = 90f;

	public static bool ClearAmbient = true;

	public static int ClearCount = 4;

	public static float ClearMinDistM = 60f;

	public static bool Armed = true;

	public const string Sidearm = "WEAPON_REVOLVER_CATTLEMAN";

	public const string LongGun = "WEAPON_REPEATER_CARBINE";

	public const int SideAmmo = 60;

	public const int LongAmmo = 80;

	public static bool IsRiderRole(string role)
	{
		switch (role)
		{
		default:
			return role == "helper";
		case "crew":
		case "healer":
		case "hurtcrew":
		case "carrier":
		case "carrier2":
			return true;
		}
	}

	public static bool IsEnemyRole(string role)
	{
		switch (role)
		{
		default:
			return role == "gritfoe";
		case "gunman":
		case "robber":
		case "planted":
		case "gunright":
		case "squad":
		case "armed":
			return true;
		}
	}

	public static bool Crowded(int pool, int near)
	{
		if (pool < CrowdPool)
		{
			return near >= CrowdNear;
		}
		return true;
	}

	public static Next AfterFail(int tries, bool crowded, bool cleared, bool modelsLeft)
	{
		if (crowded && ClearAmbient && !cleared && tries >= 2)
		{
			return Next.Clear;
		}
		if (tries < Tries)
		{
			return Next.Wait;
		}
		if (!modelsLeft)
		{
			return Next.GiveUp;
		}
		return Next.NextModel;
	}

	public static void Jitter(int tryNo, out float side, out float fwd, out float lift)
	{
		int num = Math.Max(0, tryNo) % 4;
		side = num switch
		{
			2 => -1.5f, 
			1 => 1.5f, 
			_ => 0f, 
		};
		fwd = ((num == 3) ? 1.5f : 0f);
		lift = ((tryNo == 0) ? 0f : 0.5f);
	}

	public static bool MayClear(bool alive, bool human, bool player, bool mission, bool crew, bool hostage, bool inCombat, bool onMount, bool inVehicle, bool ragdoll, bool onScreen, float dist)
	{
		if (alive && human && !player && !mission && !crew && !hostage && !inCombat && !onMount && !inVehicle && !ragdoll && !onScreen)
		{
			return dist >= ClearMinDistM;
		}
		return false;
	}

	public static string RetryStatus(bool crowded, int tryNo, int of)
	{
		return (crowded ? "Town too crowded, retrying" : "Spawn didn't take, retrying") + " (" + tryNo + "/" + of + ")...";
	}
}
