using System;

namespace WoundsMod;

internal static class SkipSickRules
{
	public const float ClampBelowLethalGameMin = 30f;

	public const int SickCoreValue = 8;

	public const float SickHealthFrac = 0.15f;

	public static bool IsSkipSickCause(string death)
	{
		if (string.IsNullOrEmpty(death))
		{
			return false;
		}
		if (death.IndexOf("peritonitis", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return death.IndexOf("infection", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	public static bool WakeSickInsteadOfDying(bool isPlayer, bool skipNoPlayerDeath, string death)
	{
		if (isPlayer && skipNoPlayerDeath)
		{
			return IsSkipSickCause(death);
		}
		return false;
	}

	public static float ClampClock(float currentGameMin, float lethalGameMin)
	{
		if (lethalGameMin <= 0f)
		{
			return currentGameMin;
		}
		float num = lethalGameMin - 30f;
		if (num < 0f)
		{
			num = 0f;
		}
		if (!(currentGameMin > num))
		{
			return currentGameMin;
		}
		return num;
	}

	public static int SickHealth(int maxHp)
	{
		if (maxHp < 1)
		{
			maxHp = 100;
		}
		int num = (int)((float)maxHp * 0.15f);
		if (num < 5)
		{
			num = 5;
		}
		if (num >= maxHp)
		{
			num = Math.Max(5, maxHp / 6);
		}
		return num;
	}

	public static string SickMessage(string cause)
	{
		return "You wake up burning with fever (" + cause + "). Get to a doctor.";
	}
}
