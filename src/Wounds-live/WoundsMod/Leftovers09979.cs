using System;

namespace WoundsMod;

internal static class Leftovers09979
{
	public static bool PollBoneBullet = true;

	public static int PollBulletWindowMs = 2000;

	public static bool ChestOnTop = true;

	public static int TopDelayMs = 150;

	public static int TopMinGapMs = 1500;

	public const int MaxHolesPerPed = 8;

	public static bool OrphanSweep = true;

	public static int SweepEveryMs = 5000;

	public static float SweepRangeM = 80f;

	public static bool PollIsBullet(bool enabled, bool fromPoll, bool victimIsPlayer, bool kindIsFall, int damager, uint weapon, int bone, bool landingRecorded, int msSinceGunHit, int windowMs)
	{
		if (enabled && fromPoll && !victimIsPlayer && kindIsFall && damager == 0 && weapon == 0 && bone != 0 && !landingRecorded && msSinceGunHit >= 0)
		{
			return msSinceGunHit <= windowMs;
		}
		return false;
	}

	public static int RepaintDue(int nowMs, int lastRepaintMs, int delayMs, int minGapMs)
	{
		int num = nowMs + Math.Max(0, delayMs);
		if (lastRepaintMs >= 0)
		{
			int num2 = lastRepaintMs + Math.Max(0, minGapMs);
			if (num2 - num > 0)
			{
				num = num2;
			}
		}
		return num;
	}

	public static bool PackAllowed(bool enabled, bool torso, bool alreadyDone)
	{
		return !(enabled && torso && alreadyDone);
	}

	public static bool IsOrphan(bool enabled, bool dressingModel, bool tracked, bool attachedToPed, bool missionEntity)
	{
		if (enabled && dressingModel && !tracked)
		{
			return attachedToPed || missionEntity;
		}
		return false;
	}

	public static string LoadLine()
	{
		return "[Hits] PollBoneBullet=" + PollBoneBullet + " | [Decals] ChestHoleOnTop=" + ChestOnTop + " (delay " + TopDelayMs + " ms, gap " + TopMinGapMs + " ms) | [Props] OrphanSweep=" + OrphanSweep + " (every " + SweepEveryMs + " ms, " + (int)SweepRangeM + " m)";
	}
}
