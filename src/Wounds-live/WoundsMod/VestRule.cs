using System.Globalization;

namespace WoundsMod;

internal static class VestRule
{
	public const float Missing = 1f;

	public const float Floor = 0.05f;

	public static float Clamp(float m)
	{
		if (float.IsNaN(m) || float.IsInfinity(m))
		{
			return 1f;
		}
		if (m < 0.05f)
		{
			return 0.05f;
		}
		if (m > 1f)
		{
			return 1f;
		}
		return m;
	}

	public static float Mult(bool enabled, bool busPresent, float raw)
	{
		if (!enabled || !busPresent)
		{
			return 1f;
		}
		return Clamp(raw);
	}

	public static float Scale(float value, float vest)
	{
		return value * vest;
	}

	public static bool Applies(bool isTorso, float vest)
	{
		if (isTorso)
		{
			return vest < 0.999f;
		}
		return false;
	}

	public static string LogLine(int ped, float vest)
	{
		return "VEST ped=" + ped + " mult=" + vest.ToString("0.00", CultureInfo.InvariantCulture) + " torso";
	}
}
