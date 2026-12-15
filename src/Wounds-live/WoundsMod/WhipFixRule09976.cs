using System;
using System.Globalization;

namespace WoundsMod;

internal static class WhipFixRule09976
{
	public static bool BulletOnly = true;

	public static int BulletWindowMs = 2500;

	public static bool NoWhipKill = true;

	public static bool PhysicsCheck = true;

	public static float MinDropShare = 0.35f;

	public const int WhipKillWindowMs = 4000;

	public const float G = 9.81f;

	public const float FirstSpeed = 2.5f;

	public static bool StaggerAllowed(bool bulletOnly, int nowMs, int lastBulletHitMs)
	{
		if (!bulletOnly)
		{
			return true;
		}
		if (lastBulletHitMs == 0)
		{
			return false;
		}
		int num = nowMs - lastBulletHitMs;
		if (num >= 0)
		{
			return num <= Math.Max(250, BulletWindowMs);
		}
		return false;
	}

	public static float DropNeeded(float v)
	{
		if (v <= 2.5f)
		{
			return 0f;
		}
		return (v * v - 6.25f) / 19.62f;
	}

	public static bool FallPlausible(bool on, float peakDown, float dropM, float share)
	{
		if (!on)
		{
			return true;
		}
		float num = DropNeeded(peakDown) * Math.Max(0f, Math.Min(1f, share));
		return dropM >= num;
	}

	public static bool IsWhipKill(bool on, bool gunBlow, float dmg, float killMoveMinDamage)
	{
		if (on && gunBlow && killMoveMinDamage > 0f)
		{
			return dmg >= killMoveMinDamage;
		}
		return false;
	}

	public static bool KeepLethalSuppressed(bool on, bool noLethalMelee, bool holdingFirearm, bool holdingBlade)
	{
		if (on && noLethalMelee && holdingFirearm)
		{
			return !holdingBlade;
		}
		return false;
	}

	public static bool WhipKillLive(int nowMs, int markedMs, int markedFlag)
	{
		if (markedFlag != 0 && nowMs - markedMs >= 0)
		{
			return nowMs - markedMs < 4000;
		}
		return false;
	}

	public static string LoadLine()
	{
		return "[BodyShot] BulletOnly=" + (BulletOnly ? "true" : "false") + " BulletWindowMs=" + BulletWindowMs + " | [Blunt] NoWhipKill=" + (NoWhipKill ? "true" : "false") + " | [Falls] PhysicsCheck=" + (PhysicsCheck ? "true" : "false") + " MinDropShare=" + MinDropShare.ToString("0.00", CultureInfo.InvariantCulture) + (BulletOnly ? "; the spine stagger only follows a real bullet hit" : "; stagger on any spine wound (0.9.9.75)") + (NoWhipKill ? "; a pistol-whip kill move is never left dead (left-for-dead after the animation)" : "; a pistol-whip kill move stands (0.9.9.75)") + (PhysicsCheck ? "; a fall must have dropped far enough for its speed" : "; any fast ground snap counts as a fall (0.9.9.75)");
	}
}
