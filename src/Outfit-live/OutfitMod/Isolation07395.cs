using System.Collections.Generic;
using System.Globalization;

namespace OutfitMod;

public static class Isolation07395
{
	public static bool Gate = true;

	public static bool Defer = true;

	public static float CampM = 50f;

	public static float PersonM = 30f;

	public static float TownM = 200f;

	public static float ArriveM = 60f;

	public static int DeferMaxMs = 180000;

	public static bool Bypass;

	public static IsoCtx07395 TestCtx;

	public static bool? TestArrived;

	public static bool Applies(string src)
	{
		if (!(src == "nemesis") && !(src == "scan"))
		{
			return src == "raid";
		}
		return true;
	}

	public static string Messenger(IsoCtx07395 c, float townM, float campM, float personM)
	{
		if (c == null)
		{
			return null;
		}
		if (c.InTown)
		{
			return "in " + (string.IsNullOrEmpty(c.Town) ? "town" : c.Town);
		}
		if (c.CampM >= 0f && c.CampM <= campM)
		{
			return "at camp (" + c.CampM.ToString("0", CultureInfo.InvariantCulture) + " m)";
		}
		if (c.CrewM >= 0f && c.CrewM <= personM)
		{
			return "crew within " + c.CrewM.ToString("0", CultureInfo.InvariantCulture) + " m";
		}
		if (c.PersonM >= 0f && c.PersonM <= personM)
		{
			return "a person within " + c.PersonM.ToString("0", CultureInfo.InvariantCulture) + " m";
		}
		return null;
	}

	public static string Messenger(IsoCtx07395 c)
	{
		return Messenger(c, TownM, CampM, PersonM);
	}

	public static float Nearest(IsoCtx07395 c)
	{
		if (c == null)
		{
			return -1f;
		}
		float a = c.CrewM;
		float b = c.PersonM;
		if (a < 0f)
		{
			return b;
		}
		if (b < 0f)
		{
			return a;
		}
		if (!(a < b))
		{
			return b;
		}
		return a;
	}

	public static string SuppressLine(string text, float nearestM)
	{
		string i = ((nearestM < 0f) ? "none seen" : (nearestM.ToString("0", CultureInfo.InvariantCulture) + " m"));
		return "[ISOLATION] warning suppressed: " + text + " (alone, nearest person " + i + ")";
	}

	public static string DeferStep(bool expired, bool hunterArrived, bool messenger)
	{
		if (expired)
		{
			return "drop-expired";
		}
		if (hunterArrived)
		{
			return "drop-arrived";
		}
		if (!messenger)
		{
			return "keep";
		}
		return "deliver";
	}

	public static bool Expired(int now, int at, int maxMs)
	{
		return now - at > maxMs;
	}

	public static void AddPending(List<IsoPending07395> l, IsoPending07395 p)
	{
		for (int i = 0; i < l.Count; i++)
		{
			if (l[i].Key == p.Key)
			{
				l.RemoveAt(i);
				break;
			}
		}
		l.Add(p);
		while (l.Count > 4)
		{
			l.RemoveAt(0);
		}
	}

	public static string CfgLine()
	{
		return "[ISOLATION] gate " + (Gate ? "on" : "OFF (= 0.7.394)") + ", defer to town " + (Defer ? "on" : "off") + ", camp " + CampM.ToString("0") + " m, person " + PersonM.ToString("0") + " m, town " + TownM.ToString("0") + " m, defer max " + DeferMaxMs / 1000 + " s";
	}

	public static float ClampM(float v, float lo, float hi)
	{
		if (!(v < lo))
		{
			if (!(v > hi))
			{
				return v;
			}
			return hi;
		}
		return lo;
	}
}
