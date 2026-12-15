using System.Globalization;

namespace OutfitMod;

public static class Pool07424
{
	public const int HardPool = 150;

	public const int DefaultMax = 140;

	public const int MinMax = 60;

	public const float MinMult = 0.2f;

	public const float MaxMult = 1f;

	public const float DefaultToneMult = 0.5f;

	public static bool Guard = true;

	public static bool Tone = true;

	public static int Max = 140;

	public static float ToneMult = 0.5f;

	public static int ClampMax(int v)
	{
		if (v >= 60)
		{
			if (v <= 149)
			{
				return v;
			}
			return 149;
		}
		return 60;
	}

	public static float ClampMult(float m)
	{
		if (float.IsNaN(m) || float.IsInfinity(m))
		{
			return 0.5f;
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

	public static bool Hold(bool on, int loaded, int max)
	{
		if (on)
		{
			return loaded >= max;
		}
		return false;
	}

	public static float ToneFor(bool tone, float cfg, float toneMult)
	{
		float t = ClampMult(toneMult);
		if (!tone || !(cfg > t))
		{
			return cfg;
		}
		return t;
	}

	public static string Line(int loaded, int max, string who)
	{
		return "[POOLGUARD] " + loaded + " people are loaded (limit " + max + " of the game's " + 150 + ") - the " + who + " is held for now, nobody is removed";
	}

	public static string CfgLine(float iniHuman, float iniScenario)
	{
		return "[POOLGUARD] cfg: [Spawn] PoolGuard=" + Guard + " PoolGuardMax=" + Max + " | [Population] PoolToneDown=" + Tone + " PoolToneMult=" + ToneMult.ToString("0.##", CultureInfo.InvariantCulture) + (Tone ? (" -> town crowd reduction is at most " + ToneMult.ToString("0.##", CultureInfo.InvariantCulture) + " (ini HumanMult " + iniHuman.ToString("0.##", CultureInfo.InvariantCulture) + " / ScenarioMult " + iniScenario.ToString("0.##", CultureInfo.InvariantCulture) + "); set PoolToneDown=false to go back to the ini numbers") : " (ini HumanMult / ScenarioMult used as written)");
	}
}
