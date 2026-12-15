using System;

namespace OutfitMod;

internal static class RescueTied
{
	public static string Block(bool enabled, RescueTiedView v)
	{
		if (!enabled)
		{
			return "off";
		}
		if (v == null || !v.Exists || !v.Alive)
		{
			return "gone";
		}
		if (v.Freed)
		{
			return "freed";
		}
		if (v.WoundsDown)
		{
			return "down (Wounds owns him)";
		}
		if (v.Hogtied || v.BeingHogtied)
		{
			return "hogtied (vanilla)";
		}
		if (v.Hostage)
		{
			return "held by Hostage";
		}
		if (v.Ragdoll)
		{
			return "ragdoll";
		}
		return null;
	}

	public static RescueTiedStep Decide(bool enabled, RescueTiedView v)
	{
		if (Block(enabled, v) != null)
		{
			return RescueTiedStep.HandsOff;
		}
		if (v.PlayingTied)
		{
			return RescueTiedStep.Keep;
		}
		if (!v.DictLoaded)
		{
			return RescueTiedStep.Wait;
		}
		return RescueTiedStep.Play;
	}

	public static bool UseFallback(int failedLoads, int after)
	{
		return failedLoads >= Math.Max(1, after);
	}

	public static string SayLine(string name, int guards, string faction)
	{
		return (string.IsNullOrEmpty(name) ? "Your man" : name) + " is somewhere close, tied up on the ground. " + ((guards > 0) ? (guards + " " + (string.IsNullOrEmpty(faction) ? "gang" : faction) + " men watch him.") : "Nobody seems to be watching.");
	}
}
