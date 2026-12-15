using System.Globalization;

namespace HostageMod;

public static class StayPutCore
{
	public enum Act
	{
		None,
		Wait,
		Plant,
		Capped
	}

	public sealed class State
	{
		public int SoftSince;

		public int LastPlant;

		public int Plants;

		public int CalmSince;

		public bool CapLogged;
	}

	public static bool Enabled = true;

	public const int AfterMsDefault = 1000;

	public const int RelockMsDefault = 2500;

	public const int MaxPlantsDefault = 6;

	public const int CalmMs = 10000;

	public const float RunSpeedDefault = 1.5f;

	public const int FastAfterMs = 300;

	public static bool Fast = true;

	public static int AfterMs = 1000;

	public static int RelockMs = 2500;

	public static int MaxPlants = 6;

	public static float RunSpeed = 1.5f;

	public static bool TestKick = false;

	public const float TestMaxDriftM = 2.5f;

	public const int TestKickAfterMs = 3000;

	public const int TestJudgeAfterMs = 6000;

	public static int DefaultAfter(bool fast)
	{
		if (!fast)
		{
			return 1000;
		}
		return 300;
	}

	public static int ClampAfter(int v)
	{
		if (v >= 300)
		{
			if (v <= 10000)
			{
				return v;
			}
			return 10000;
		}
		return 300;
	}

	public static int ClampRelock(int v)
	{
		if (v >= 500)
		{
			if (v <= 15000)
			{
				return v;
			}
			return 15000;
		}
		return 500;
	}

	public static int ClampPlants(int v)
	{
		if (v >= 1)
		{
			if (v <= 20)
			{
				return v;
			}
			return 20;
		}
		return 1;
	}

	public static float ClampRun(float v)
	{
		if (!(v < 0.5f))
		{
			if (!(v > 5f))
			{
				return v;
			}
			return 5f;
		}
		return 0.5f;
	}

	public static bool Running(float speed, bool fleeing, float holdWalkSpeed)
	{
		if (speed > holdWalkSpeed)
		{
			if (!fleeing)
			{
				return speed >= RunSpeed;
			}
			return true;
		}
		return false;
	}

	public static Act Tick(State s, bool enabled, int now, float speed, bool fleeing, float holdWalkSpeed)
	{
		if (s == null)
		{
			return Act.None;
		}
		if (!enabled || !Running(speed, fleeing, holdWalkSpeed))
		{
			s.SoftSince = 0;
			if (s.Plants > 0)
			{
				if (s.CalmSince == 0)
				{
					s.CalmSince = now;
				}
				else if (now - s.CalmSince >= 10000)
				{
					s.Plants = 0;
					s.CapLogged = false;
					s.CalmSince = 0;
				}
			}
			return Act.None;
		}
		s.CalmSince = 0;
		if (s.SoftSince == 0)
		{
			s.SoftSince = now;
			return Act.Wait;
		}
		if (now - s.SoftSince < AfterMs)
		{
			return Act.Wait;
		}
		if (s.LastPlant != 0 && now - s.LastPlant < RelockMs)
		{
			return Act.Wait;
		}
		if (s.Plants >= MaxPlants)
		{
			return Act.Capped;
		}
		s.Plants++;
		s.LastPlant = now;
		return Act.Plant;
	}

	public static string PlantLog(int ped, float speed, bool fleeing, int plantNo)
	{
		return "[STAYPUT] ped=" + ped + " hands-up man was running (speed " + speed.ToString("0.00", CultureInfo.InvariantCulture) + ", fleeing=" + fleeing + ") - tasks cleared, hands up planted again (" + plantNo + "/" + MaxPlants + ")";
	}

	public static string CapLog(int ped)
	{
		return "[STAYPUT] ped=" + ped + " still running after " + MaxPlants + " replants - no more replants until he has stood still " + 10 + " s";
	}

	public static bool TestPass(float driftM)
	{
		return driftM <= 2.5f;
	}
}
