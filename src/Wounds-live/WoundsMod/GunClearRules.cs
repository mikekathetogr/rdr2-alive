using System;

namespace WoundsMod;

internal static class GunClearRules
{
	public const int ScanMs = 750;

	public static bool ShouldMove(bool isPickup, bool attached, bool alreadyMoved, float gunToBody, float gunToYou, float onGunM, float nearYouM)
	{
		if (isPickup && !attached && !alreadyMoved && gunToBody >= 0f && gunToBody < onGunM)
		{
			return gunToYou <= nearYouM;
		}
		return false;
	}

	public static (float x, float y) Target(float bx, float by, float gx, float gy, float px, float py, float clearM)
	{
		float num = gx - bx;
		float num2 = gy - by;
		float num3 = (float)Math.Sqrt(num * num + num2 * num2);
		if (num3 < 0.05f)
		{
			num = px - bx;
			num2 = py - by;
			num3 = (float)Math.Sqrt(num * num + num2 * num2);
		}
		if (num3 < 0.05f)
		{
			num = 1f;
			num2 = 0f;
			num3 = 1f;
		}
		return (x: bx + num / num3 * clearM, y: by + num2 / num3 * clearM);
	}
}
