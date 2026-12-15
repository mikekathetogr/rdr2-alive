using System.Globalization;

namespace OutfitMod;

public static class Crowd07398
{
	public static bool Reduce = true;

	public static float HumanMult = 0.8f;

	public static float ScenarioMult = 0.8f;

	public const float MinMult = 0.2f;

	public const float MaxMult = 1f;

	public static float Clamp(float m)
	{
		if (float.IsNaN(m) || float.IsInfinity(m))
		{
			return 1f;
		}
		if (!(m < 0.2f))
		{
			if (!(m > 1f))
			{
				return m;
			}
			return 1f;
		}
		return 0.2f;
	}

	public static float HumanFor(bool reduce, bool inTown, float cfg)
	{
		if (!reduce || !inTown)
		{
			return -1f;
		}
		float i = Clamp(cfg);
		if (!(i >= 0.999f))
		{
			return i;
		}
		return -1f;
	}

	public static string CfgLine()
	{
		return "[POPULATION] CrowdReduce=" + Reduce + " HumanMult=" + HumanMult.ToString("0.##", CultureInfo.InvariantCulture) + " ScenarioMult=" + ScenarioMult.ToString("0.##", CultureInfo.InvariantCulture) + " (town only; 1.0 = vanilla; no one is deleted)";
	}
}
