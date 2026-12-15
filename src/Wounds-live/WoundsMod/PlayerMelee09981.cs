using System;

namespace WoundsMod;

internal static class PlayerMelee09981
{
	public static bool RestoreOnDrop = true;

	public static float MaxHitFraction = 0.4f;

	public static int Before(int curHp, int snapHp, int dmg)
	{
		int num = curHp + Math.Max(0, dmg);
		if (snapHp <= 0)
		{
			return num;
		}
		return Math.Min(snapHp, num);
	}

	public static int RestoreTarget(bool enabled, bool gameDead, int curHp, int snapHp, int dmg, int maxHp)
	{
		if (!enabled || gameDead || dmg <= 0)
		{
			return -1;
		}
		int num = Before(curHp, snapHp, dmg);
		if (maxHp > 0)
		{
			num = Math.Min(num, maxHp);
		}
		if (num <= curHp)
		{
			return -1;
		}
		return num;
	}

	public static int Allowed(float frac, int maxHp)
	{
		return Math.Max(1, (int)((float)Math.Max(1, maxHp) * frac));
	}

	public static int CapTarget(float frac, bool gameDead, int curHp, int snapHp, int dmg, int maxHp)
	{
		if (frac <= 0f || gameDead || dmg <= 0)
		{
			return -1;
		}
		int num = Allowed(frac, maxHp);
		int num2 = Before(curHp, snapHp, dmg);
		if (num2 <= num)
		{
			return -1;
		}
		int num3 = num2 - num;
		if (num3 <= curHp)
		{
			return -1;
		}
		return num3;
	}

	public static string RestoreLog(int cur, int to, float dmg)
	{
		return "[PLAYERMELEE] dropped hit (" + dmg.ToString("0") + " dmg): HP " + cur + " -> " + to + " restored the same frame (BUG-095 guard now undoes what the game took)";
	}

	public static string CapLog(int cur, int to, float dmg, int allowed)
	{
		return "[PLAYERMELEE] NPC melee hit " + dmg.ToString("0") + " > cap " + allowed + " (MaxHitFraction " + MaxHitFraction.ToString("0.##") + "): HP " + cur + " -> " + to;
	}

	public static string LateLog(float dmg, string why)
	{
		return "[PLAYERMELEE] " + why + " (" + dmg.ToString("0") + " dmg) but the game already has the player dead - NOT resurrecting (0.9.8.7), vanilla death proceeds";
	}
}
