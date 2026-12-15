using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HostageMod;

public static class LeadCampCore
{
	public enum Verdict
	{
		Continue,
		Arrived,
		LagCancel,
		TimeCancel
	}

	public enum HandOver
	{
		Wait,
		Shackle,
		Park
	}

	public enum Ride
	{
		Nothing,
		GetUp,
		GetDown
	}

	public enum CampSource
	{
		None,
		Bus,
		File
	}

	public enum BusHand
	{
		Done,
		Fallback
	}

	public static bool Enabled = true;

	public static bool AutoHandOver = true;

	public static float ArriveHostageM = 16f;

	public static float ArrivePlayerM = 18f;

	public static float ArriveTogetherM = 12f;

	public static float MinStartM = 30f;

	public static float LagWarnM = 45f;

	public static float LagCancelM = 150f;

	public static int HandOverWaitMs = 8000;

	public static int MaxLeadMs = 1800000;

	public static int TickMs = 500;

	public static int FileCheckMs = 5000;

	public static bool UseCampBus = true;

	public static bool RideAlong = true;

	public static float RideStartM = 8f;

	public static bool PlainLabel = true;

	public static float Dist2D(float ax, float ay, float bx, float by)
	{
		float num = ax - bx;
		float dy = ay - by;
		return (float)Math.Sqrt(num * num + dy * dy);
	}

	public static Verdict Step(float hostageToCamp, float playerToCamp, float hostageToPlayer, int ageMs)
	{
		if (ageMs > MaxLeadMs)
		{
			return Verdict.TimeCancel;
		}
		if (hostageToPlayer > LagCancelM)
		{
			return Verdict.LagCancel;
		}
		if (hostageToCamp <= ArriveHostageM && playerToCamp <= ArrivePlayerM && hostageToPlayer <= ArriveTogetherM)
		{
			return Verdict.Arrived;
		}
		return Verdict.Continue;
	}

	public static HandOver AfterArrival(int shackleState, int waitedMs)
	{
		if (shackleState < 0)
		{
			return HandOver.Park;
		}
		if (shackleState == 1)
		{
			if (!AutoHandOver)
			{
				return HandOver.Park;
			}
			return HandOver.Shackle;
		}
		if (!AutoHandOver)
		{
			return HandOver.Park;
		}
		if (waitedMs < Math.Max(1000, HandOverWaitMs))
		{
			return HandOver.Wait;
		}
		return HandOver.Park;
	}

	public static bool Offer(bool campKnown, float playerToCamp, out bool enabled, out string reason)
	{
		enabled = true;
		reason = "";
		if (!Enabled)
		{
			return false;
		}
		if (!campKnown)
		{
			enabled = false;
			reason = "set up camp first";
			return true;
		}
		if (playerToCamp <= MinStartM)
		{
			return false;
		}
		return true;
	}

	public static string Label(bool campKnown, float playerToCamp, string reason)
	{
		if (!campKnown)
		{
			return "Lead to camp (" + reason + ")";
		}
		int i = (int)(Math.Round((double)playerToCamp / 50.0) * 50.0);
		if (i < 50)
		{
			i = 50;
		}
		if (PlainLabel)
		{
			return "Lead to camp (about " + i.ToString(CultureInfo.InvariantCulture) + " m)";
		}
		return "Lead to camp (~" + i.ToString(CultureInfo.InvariantCulture) + " m)";
	}

	public static Ride RideStep(bool youMounted, bool heRides, float himToYou, bool busy)
	{
		if (!RideAlong || busy)
		{
			return Ride.Nothing;
		}
		if (youMounted && !heRides && himToYou <= RideStartM)
		{
			return Ride.GetUp;
		}
		if (!youMounted && heRides)
		{
			return Ride.GetDown;
		}
		return Ride.Nothing;
	}

	public static bool LeadOrderOk(bool isFollow, bool isMount, bool riding)
	{
		if (!isFollow)
		{
			return isMount && riding;
		}
		return true;
	}

	public static bool HoldHandOver(bool heOnMount, int waitedMs)
	{
		if (heOnMount)
		{
			return waitedMs < Math.Max(1000, HandOverWaitMs);
		}
		return false;
	}

	public static CampSource PickCamp(bool useBus, bool busFound, float[] bus, bool fileKnown, float fx, float fy, float fz, out float x, out float y, out float z)
	{
		x = (y = (z = 0f));
		if (useBus && busFound)
		{
			if (bus == null || bus.Length < 3 || float.IsNaN(bus[0]) || float.IsNaN(bus[1]) || (bus[0] == 0f && bus[1] == 0f))
			{
				return CampSource.None;
			}
			x = bus[0];
			y = bus[1];
			z = bus[2];
			return CampSource.Bus;
		}
		if (!fileKnown)
		{
			return CampSource.None;
		}
		x = fx;
		y = fy;
		z = fz;
		return CampSource.File;
	}

	public static BusHand AfterBus(int arrived)
	{
		if (arrived != 1 && arrived != 2)
		{
			return BusHand.Fallback;
		}
		return BusHand.Done;
	}

	public static bool ParseCamp(string json, out float x, out float y, out float z)
	{
		x = (y = (z = 0f));
		if (string.IsNullOrEmpty(json))
		{
			return false;
		}
		Match set = Regex.Match(json, "\"CampSet\"\\s*:\\s*(true|false)", RegexOptions.IgnoreCase);
		if (!set.Success || !string.Equals(set.Groups[1].Value, "true", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!Num(json, "CampX", out x) || !Num(json, "CampY", out y))
		{
			return false;
		}
		if (!Num(json, "CampZ", out z))
		{
			z = 0f;
		}
		if (x == 0f)
		{
			return y != 0f;
		}
		return true;
	}

	private static bool Num(string json, string key, out float v)
	{
		v = 0f;
		Match i = Regex.Match(json, "\"" + key + "\"\\s*:\\s*(-?[0-9]+(?:\\.[0-9]+)?(?:[eE][-+]?[0-9]+)?)");
		if (i.Success)
		{
			return float.TryParse(i.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
		}
		return false;
	}
}
