using System;

namespace OutfitMod;

public static class HoldFireEvery
{
	public const float AimConeDeg = 35f;

	public static bool MustStandDown(bool respect, bool surrendered, bool currentTarget, bool inCombat, bool aimingAt, bool shootingAt)
	{
		if (!respect || !surrendered)
		{
			return false;
		}
		return currentTarget || inCombat || aimingAt || shootingAt;
	}

	public static bool RecheckEveryTick(bool respect, bool surrendered, bool tied)
	{
		if (respect && surrendered)
		{
			return !tied;
		}
		return false;
	}

	public static bool SkipSpareCooldown(bool respect, bool surrendered)
	{
		return respect && surrendered;
	}

	public static bool IsTied(bool hogtied, bool beingHogtied, bool bound)
	{
		return hogtied || beingHogtied || bound;
	}

	public static bool IsGenericName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return true;
		}
		if (!string.Equals(name.Trim(), "Stranger", StringComparison.OrdinalIgnoreCase))
		{
			return name.Trim() == "?";
		}
		return true;
	}

	public static string ShotName(string crewName, string screenName)
	{
		string crew = (string.IsNullOrWhiteSpace(crewName) ? null : crewName.Trim());
		string screen = (string.IsNullOrWhiteSpace(screenName) ? null : screenName.Trim());
		if (crew != null && !IsGenericName(crew))
		{
			return crew;
		}
		if (screen != null && !IsGenericName(screen))
		{
			return screen;
		}
		if (crew != null)
		{
			return crew;
		}
		if (screen != null)
		{
			return screen;
		}
		return "?";
	}

	public static bool FacingToward(float headingDeg, float fromX, float fromY, float toX, float toY, float coneDeg)
	{
		float dx = toX - fromX;
		float dy = toY - fromY;
		if (dx == 0f && dy == 0f)
		{
			return true;
		}
		float want = (float)(Math.Atan2(dx, dy) * 180.0 / Math.PI);
		if (want < 0f)
		{
			want += 360f;
		}
		float h = headingDeg % 360f;
		if (h < 0f)
		{
			h += 360f;
		}
		float diff = Math.Abs(h - want);
		if (diff > 180f)
		{
			diff = 360f - diff;
		}
		return diff <= coneDeg;
	}

	public static bool ShootingToward(bool shooting, bool los, bool facing, bool recentShotAtHim)
	{
		if (!shooting || !(facing || los || recentShotAtHim))
		{
			return recentShotAtHim && shooting;
		}
		return true;
	}
}
