using System;

namespace WoundsMod;

public static class Potions09980
{
	public static bool BloodRestore = true;

	public static float RegularBlood = 5f;

	public static float RegularBloodSec = 90f;

	public static float OnDrink(PotionRule0970.State s, PotionRule0970.Kind k, int nowMs)
	{
		if (!BloodRestore || !PotionRule0970.Enabled || s == null || k != PotionRule0970.Kind.Regular)
		{
			return 0f;
		}
		float num = Math.Max(0f, Math.Min(30f, RegularBlood));
		if (num <= 0f || s.Pending >= num)
		{
			return 0f;
		}
		s.Pending = num;
		s.Rate = num / Math.Max(1f, Math.Min(3600f, RegularBloodSec));
		s.PendingSinceMs = nowMs;
		s.LastDeliverMs = nowMs;
		return num;
	}
}
