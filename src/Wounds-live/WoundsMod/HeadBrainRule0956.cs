namespace WoundsMod;

internal static class HeadBrainRule0956
{
	public enum Verdict
	{
		Brain,
		NonBrain,
		Unknown
	}

	public static bool Enabled = true;

	public static float Radius = 0.075f;

	public const float DefaultRadius = 0.075f;

	public const float MinRadius = 0.03f;

	public const float CentreAboveHeadM = 0.05f;

	public static float EffectiveRadius(float radius, float maxMiss)
	{
		float num = ((radius <= 0f) ? 0.075f : radius);
		float num2 = ((maxMiss > 0.03f) ? maxMiss : 0.03f);
		if (num < 0.03f)
		{
			num = 0.03f;
		}
		if (num > num2)
		{
			num = num2;
		}
		return num;
	}

	public static bool TryMiss(Vec3 head, Vec3 neck, Vec3 impact, Vec3 shooter, out float miss)
	{
		miss = 0f;
		if (head.IsZero || neck.IsZero || impact.IsZero || shooter.IsZero)
		{
			return false;
		}
		Vec3 normalized = (head - neck).Normalized;
		if (normalized.IsZero)
		{
			return false;
		}
		Vec3 vec = head + normalized * 0.05f;
		Vec3 normalized2 = (impact - shooter).Normalized;
		if (normalized2.IsZero)
		{
			return false;
		}
		Vec3 vec2 = vec - shooter;
		miss = (vec2 - normalized2 * Vec3.Dot(vec2, normalized2)).Length;
		return true;
	}

	public static Verdict Judge(bool enabled, bool geometryKnown, float missM, float radiusM)
	{
		if (!enabled || !geometryKnown)
		{
			return Verdict.Unknown;
		}
		if (!(missM <= radiusM))
		{
			return Verdict.NonBrain;
		}
		return Verdict.Brain;
	}

	public static string Judge(Verdict v, bool dead, out string why)
	{
		why = null;
		switch (v)
		{
		case Verdict.Unknown:
			why = "geometry unknown, hit kept as a brain hit (nothing to judge)";
			return "INFO";
		case Verdict.Brain:
			if (dead)
			{
				return "PASS";
			}
			why = "brain hit but he is alive";
			return "FAIL";
		default:
			if (!dead)
			{
				return "PASS";
			}
			why = "non-brain head hit but he is dead";
			return "FAIL";
		}
	}

	public static string Line(string verdict, string text)
	{
		return "[HEADSPLIT] " + verdict + " " + text;
	}
}
