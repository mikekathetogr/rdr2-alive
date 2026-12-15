using System;

namespace WoundsMod;

internal static class ChestHoleRule09977
{
	public static bool NoWipe = true;

	public static bool EntryPaint = true;

	public static float EntryScale = 0.5f;

	public static string EntryName = "BulletLarge";

	public const int Torso = 0;

	public static float ClampScale(float s)
	{
		return Math.Max(0.05f, Math.Min(1f, s));
	}

	public static bool MayWipe(bool guardOn, int zone)
	{
		if (guardOn)
		{
			return zone != 0;
		}
		return true;
	}

	public static bool WantsEntry(bool on, bool repaintMode, bool smallEntryHolesActive, bool pellets, int zone, bool hasPart)
	{
		if (on && !repaintMode && !smallEntryHolesActive && !pellets && hasPart)
		{
			return zone == 0;
		}
		return false;
	}
}
