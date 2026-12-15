namespace WoundsMod;

public static class Arrows09980
{
	public enum Outcome
	{
		NotHandled,
		Kill,
		BoneLodged,
		FaceLodged,
		ScalpGlance
	}

	public static bool HeadRealism = true;

	public static bool LodgedDown = true;

	public static float LodgeMaxMissM = 0.1f;

	public static float HeadBleed = 1.5f;

	public const float DefaultLodgedMult = 0.35f;

	public static Outcome Decide(bool enabled, bool isArrow, bool headHit, bool pendingDeath, bool freshHeadFracture, float missM)
	{
		if (!enabled || !isArrow || !headHit)
		{
			return Outcome.NotHandled;
		}
		if (pendingDeath)
		{
			return Outcome.Kill;
		}
		if (freshHeadFracture)
		{
			return Outcome.BoneLodged;
		}
		if (missM < 0f || float.IsNaN(missM))
		{
			return Outcome.NotHandled;
		}
		if (!(missM <= Clamp(LodgeMaxMissM, 0.02f, 0.3f)))
		{
			return Outcome.ScalpGlance;
		}
		return Outcome.FaceLodged;
	}

	public static bool Lodges(Outcome o)
	{
		if (o != Outcome.BoneLodged)
		{
			return o == Outcome.FaceLodged;
		}
		return true;
	}

	public static bool DropHere(Outcome o, bool lodgedDown)
	{
		return o == Outcome.FaceLodged && lodgedDown;
	}

	public static float LodgedMult(float profMult)
	{
		if (!(profMult > 0f) || !(profMult < 1f))
		{
			return 0.35f;
		}
		return profMult;
	}

	public static float Bleed(float v)
	{
		return Clamp(v, 0.2f, 4f);
	}

	public static string CardLine(Outcome o)
	{
		return o switch
		{
			Outcome.BoneLodged => "ARROW lodged in the skull (brain missed): bleeding, concussion, down ALIVE - dress it to pull the arrow out", 
			Outcome.FaceLodged => "ARROW lodged in the face / jaw (brain missed): bleeding, concussion, stunned, ALIVE - dress it to pull the arrow out", 
			Outcome.ScalpGlance => "ARROW glanced off the skull: scalp cut bleeding, concussion, ALIVE", 
			_ => "", 
		};
	}

	private static float Clamp(float v, float lo, float hi)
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
