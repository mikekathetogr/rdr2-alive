using System;
using System.Globalization;

namespace OutfitMod;

public static class EscortTravel07426
{
	public const float DefaultSpeed = 1.6f;

	public const float MinSpeed = 1f;

	public const float MaxSpeed = 2.5f;

	public const float DefaultHopM = 45f;

	public const float MinHopM = 15f;

	public const float MaxHopM = 90f;

	public const int DefaultTripMs = 420000;

	public const int MinTripMs = 60000;

	public static bool On = true;

	public static float Speed = 1.6f;

	public static float HopM = 45f;

	public static int TripMs = 420000;

	public static float ClampSpeed(float v)
	{
		if (float.IsNaN(v) || float.IsInfinity(v))
		{
			return 1.6f;
		}
		if (!(v < 1f))
		{
			if (!(v > 2.5f))
			{
				return v;
			}
			return 2.5f;
		}
		return 1f;
	}

	public static float ClampHop(float v)
	{
		if (float.IsNaN(v) || float.IsInfinity(v))
		{
			return 45f;
		}
		if (!(v < 15f))
		{
			if (!(v > 90f))
			{
				return v;
			}
			return 90f;
		}
		return 15f;
	}

	public static int ClampTrip(int v)
	{
		if (v >= 60000)
		{
			if (v <= 3600000)
			{
				return v;
			}
			return 3600000;
		}
		return 60000;
	}

	public static bool CaptiveWalks(bool hogtied, bool beingTied, bool ragdoll)
	{
		if (!hogtied && !beingTied)
		{
			return !ragdoll;
		}
		return false;
	}

	public static void HopPoint(float fx, float fy, float tx, float ty, float hopM, int stall, out float ox, out float oy)
	{
		float dx = tx - fx;
		float dy = ty - fy;
		float len = (float)Math.Sqrt(dx * dx + dy * dy);
		if (len <= hopM || len < 0.01f)
		{
			ox = tx;
			oy = ty;
			return;
		}
		float ux = dx / len;
		float uy = dy / len;
		float bx = fx + ux * hopM;
		float by = fy + uy * hopM;
		if (stall <= 0)
		{
			ox = bx;
			oy = by;
		}
		else
		{
			float side = Math.Min(60f, (float)((stall + 1) / 2) * 15f) * ((stall % 2 == 1) ? 1f : (-1f));
			ox = bx - uy * side;
			oy = by + ux * side;
		}
	}

	public static bool Stalled(float movedM, float minM)
	{
		return movedM < minM;
	}

	public static bool MayVanish(bool exists, bool dead, float distM, bool los, bool onScreen, float farM)
	{
		return NoVanish.CanRemove(exists, dead, distM, los, onScreen, farM);
	}

	public static bool HandIn(float captiveToCampM, float holdRadiusM, bool campUp, bool facilityReady)
	{
		if (campUp && facilityReady)
		{
			return captiveToCampM <= holdRadiusM;
		}
		return false;
	}

	public static bool PaperAtCamp(float riderToCampM, float holdRadiusM, bool campUp)
	{
		if (!campUp)
		{
			return riderToCampM <= holdRadiusM + 10f;
		}
		return false;
	}

	public static bool RiderWaits(float captiveToRiderM, bool walkable)
	{
		if (walkable)
		{
			return captiveToRiderM > 22f;
		}
		return false;
	}

	public static bool RiderGoes(float captiveToRiderM, bool walkable)
	{
		if (walkable)
		{
			return captiveToRiderM <= 12f;
		}
		return true;
	}

	public static string Line(string rider, string captive, float riderToCamp, float capToRider, int stall, string what)
	{
		return "[ESCORTWALK] " + (rider ?? "?") + " / " + (captive ?? "?") + ": " + what + " (rider " + (int)riderToCamp + " m from camp, captive " + (int)capToRider + " m behind, stall " + stall + ")";
	}

	public static string CfgLine()
	{
		return "[Escort] VisibleTravel=" + On + " TravelSpeed=" + Speed.ToString("0.0#", CultureInfo.InvariantCulture) + " HopM=" + (int)HopM + " TripMs=" + TripMs;
	}
}
