using System.Globalization;

namespace WoundsMod;

internal static class ArrowHeadRule0968
{
	public enum Verdict
	{
		NotHandled,
		Fracture,
		Kill
	}

	public static bool Enabled = true;

	public static float SkullPen = 40f;

	public const float DefaultSkullPen = 40f;

	public const float MinSkullPen = 1f;

	public const float MaxSkullPen = 500f;

	public const float FloorMult = 0.55f;

	public static float ClampPen(float v)
	{
		if (!(v < 1f))
		{
			if (!(v > 500f))
			{
				return v;
			}
			return 500f;
		}
		return 1f;
	}

	public static Verdict Decide(bool enabled, Caliber cls, bool nonBrainHead, bool boneTrusted, bool bonesKnown, float nbMiss, float trackMiss, bool brainTrack, float energy, float basePen, float arrowPen, float maxMiss, float grazeRadius)
	{
		if (!enabled || cls != Caliber.Arrow)
		{
			return Verdict.NotHandled;
		}
		float num = ClampPen(arrowPen);
		if (!(energy >= num) || !(energy < basePen))
		{
			return Verdict.NotHandled;
		}
		if (nonBrainHead)
		{
			if (!(nbMiss <= maxMiss))
			{
				return Verdict.NotHandled;
			}
			return Verdict.Fracture;
		}
		if (boneTrusted || !bonesKnown)
		{
			return Verdict.NotHandled;
		}
		if (brainTrack && trackMiss <= maxMiss)
		{
			return Verdict.Kill;
		}
		if (trackMiss > grazeRadius)
		{
			return Verdict.NotHandled;
		}
		return Verdict.Kill;
	}

	public static float EnergyAt(float e0, float falloffPerM, float d)
	{
		float num = 1f - falloffPerM * d;
		if (num < 0.55f)
		{
			num = 0.55f;
		}
		return e0 * num;
	}

	public static float MaxPierceRangeM(float e0, float falloffPerM, float pen)
	{
		if (e0 < pen)
		{
			return -1f;
		}
		if (e0 * 0.55f >= pen)
		{
			return float.PositiveInfinity;
		}
		if (falloffPerM <= 0f)
		{
			return float.PositiveInfinity;
		}
		return (1f - pen / e0) / falloffPerM;
	}

	public static string LoadLine(bool enabled, float pen, float basePen)
	{
		return "[Arrow] HeadRule=" + TF(enabled) + " SkullPenEnergy=" + F1(ClampPen(pen)) + " ft-lb" + (enabled ? (" (an arrow pierces the skull at or above this; guns keep [Realism] SkullPenEnergy=" + F1(basePen) + ")") : (" (off: arrows use the gun threshold " + F1(basePen) + " = 0.9.9.67)"));
	}

	public static string DryCheck(bool enabled, float pen, float basePen, float bowE, float bowImpE, float falloffPerM)
	{
		float num = (enabled ? ClampPen(pen) : basePen);
		float num2 = MaxPierceRangeM(bowE, falloffPerM, num);
		float num3 = MaxPierceRangeM(bowImpE, falloffPerM, num);
		bool flag = enabled && num2 >= 10f && num3 >= 10f;
		return (flag ? "PASS" : "FAIL") + " arrowhead: HeadRule=" + TF(enabled) + ", arrow skull threshold " + F1(num) + " ft-lb (guns " + F1(basePen) + "), bow " + F1(bowE) + " ft-lb pierces to " + Rng(num2) + ", improved bow " + F1(bowImpE) + " ft-lb pierces to " + Rng(num3) + (enabled ? "" : " (rule off = 0.9.9.67: arrows use the gun threshold)");
	}

	private static string Rng(float r)
	{
		if (!(r < 0f))
		{
			if (!float.IsPositiveInfinity(r))
			{
				return F1(r) + " m";
			}
			return "any range";
		}
		return "never";
	}

	private static string F1(float v)
	{
		return v.ToString("0.0", CultureInfo.InvariantCulture);
	}

	private static string TF(bool b)
	{
		if (!b)
		{
			return "false";
		}
		return "true";
	}
}
