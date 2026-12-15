using System.Globalization;

namespace OutfitMod;

public static class Perf07431
{
	public static bool Throttle = true;

	public static bool RelevantOnly = true;

	public static bool DensityOn = true;

	public static bool HumansOnly = true;

	public static bool CullOn = true;

	public static int CacheMs = 250;

	public static int Spread = 3;

	public static int ShopScanMs = 250;

	public static int CullMax = 4;

	public static int CullEveryMs = 3000;

	public static int LogEveryMs = 30000;

	public static float RelevantM = 30f;

	public static float Density = 0.6f;

	public static float CullM = 150f;

	public static float ClampDensity(float v)
	{
		if (float.IsNaN(v) || float.IsInfinity(v))
		{
			return 1f;
		}
		if (!(v < 0f))
		{
			if (!(v > 1f))
			{
				return v;
			}
			return 1f;
		}
		return 0f;
	}

	public static float ClampRange(float v, float lo, float hi, float d)
	{
		if (float.IsNaN(v) || float.IsInfinity(v))
		{
			return d;
		}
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

	public static int ClampInt(int v, int lo, int hi)
	{
		if (v >= lo)
		{
			if (v <= hi)
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	public static float DensityFor(bool on, float cfg, float townMult)
	{
		if (!on)
		{
			return -1f;
		}
		float c = ClampDensity(cfg);
		if (c >= 0.999f)
		{
			return -1f;
		}
		if (!(townMult >= 0f) || !(townMult < c))
		{
			return c;
		}
		return townMult;
	}

	public static bool IdleCrew(int currentTarget, bool shooting, bool melee, bool inCombat)
	{
		if (currentTarget == 0 && !shooting && !melee)
		{
			return !inCombat;
		}
		return false;
	}

	public static bool CrewTurn(int frame, int idx, int spread)
	{
		if (spread <= 1)
		{
			return true;
		}
		long v = (long)frame + (long)idx;
		if (v < 0)
		{
			v = -v;
		}
		return v % spread == 0;
	}

	public static bool NeedLive(int ped, int currentTarget, bool shooting, bool melee)
	{
		return ped == currentTarget || shooting || melee;
	}

	public static bool Relevant(bool on, bool human, bool onScreen, float distM, float rangeM)
	{
		if (on)
		{
			if (human)
			{
				if (!onScreen)
				{
					return distM <= rangeM;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public static bool CullOk(bool exists, bool dead, bool onScreen, float distM, float cullM, bool protectedMan)
	{
		if (exists && !dead && !onScreen && distM > cullM)
		{
			return !protectedMan;
		}
		return false;
	}

	public static string OverLine(int humans, int other, int max, int culled, int held)
	{
		return "[POOLGUARD] over the limit: " + humans + " humans loaded + " + other + " horses/animals/bodies (limit " + max + " humans, game pool " + 150 + ")" + ((culled > 0) ? (", culled " + culled + " far off-screen mod man(men) this pass") : ", nobody culled this pass") + ", " + held + " ambient spawn(s) held so far";
	}

	public static string CfgLine()
	{
		return "[PERF] cfg: PromptThrottle=" + Throttle + " (cache " + CacheMs + " ms, idle-crew rotation " + Spread + ", shop rescan " + ShopScanMs + " ms) | RelevantPedsOnly=" + RelevantOnly + " (" + RelevantM.ToString("0.#", CultureInfo.InvariantCulture) + " m) | AmbientPedDensity=" + Density.ToString("0.##", CultureInfo.InvariantCulture) + (DensityOn ? "" : " (OFF)") + " | [Perf] PoolGuardHumans=" + HumansOnly + " PoolCull=" + CullOn + " (>" + CullM.ToString("0") + " m, off screen, max " + CullMax + " per pass)";
	}
}
