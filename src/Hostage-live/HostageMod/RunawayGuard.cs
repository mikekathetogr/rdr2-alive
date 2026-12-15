using System;

namespace HostageMod;

internal static class RunawayGuard
{
	internal enum Shove
	{
		Keep,
		Relock
	}

	public static bool Enabled = true;

	public static bool LiveWoundsCheck = true;

	public static int FleeGuardMs = 800;

	public static int ShoveGraceMs = 350;

	public static float ShoveMaxDrift = 1.6f;

	public static float ShoveRunSpeed = 2.2f;

	internal static string QVal(string t, string key)
	{
		if (string.IsNullOrEmpty(t))
		{
			return null;
		}
		string[] array = t.Split(';');
		foreach (string part in array)
		{
			int eq = part.IndexOf('=');
			if (eq > 0 && string.Equals(part.Substring(0, eq).Trim(), key, StringComparison.Ordinal))
			{
				return part.Substring(eq + 1).Trim();
			}
		}
		return null;
	}

	internal static bool WoundsClaimStale(string bodyState, string query, bool ragdoll, bool upright, out string why)
	{
		why = null;
		if (!Enabled || !LiveWoundsCheck)
		{
			return false;
		}
		if (bodyState != "awake")
		{
			return false;
		}
		if (ragdoll || !upright)
		{
			return false;
		}
		string q = query ?? "";
		if (QVal(q, "state") == "dead")
		{
			return false;
		}
		string[] array = new string[5] { "cantstand", "ko", "lfd", "unconscious", "down" };
		foreach (string i in array)
		{
			if (QVal(q, i) == "1")
			{
				return false;
			}
		}
		why = "live Wounds body=awake, upright, no can't-stand/KO/lfd flag";
		return true;
	}

	internal static Shove ShoveTick(int elapsedMs, bool fleeing, float drift, float speed, bool ragdoll)
	{
		if (!Enabled)
		{
			return Shove.Keep;
		}
		if (fleeing)
		{
			return Shove.Relock;
		}
		if (elapsedMs < ShoveGraceMs)
		{
			return Shove.Keep;
		}
		if (ragdoll)
		{
			return Shove.Keep;
		}
		if (drift > ShoveMaxDrift || speed > ShoveRunSpeed)
		{
			return Shove.Relock;
		}
		return Shove.Keep;
	}

	internal static void SoftRelease(CarryRelease.IPedOps o, int ped)
	{
		try
		{
			o.BlockEvents(ped, on: false);
		}
		catch
		{
		}
		try
		{
			o.KeepTask(ped, on: false);
		}
		catch
		{
		}
		try
		{
			o.FleeAttributesOff(ped);
		}
		catch
		{
		}
		try
		{
			o.CombatAttr(ped, 17, on: false);
		}
		catch
		{
		}
		try
		{
			o.CombatAttr(ped, 58, on: true);
		}
		catch
		{
		}
		try
		{
			o.CombatAttr(ped, 78, on: true);
		}
		catch
		{
		}
		try
		{
			o.SetFlag(ped, 442, on: true);
		}
		catch
		{
		}
		try
		{
			o.SetFlag(ped, 453, on: false);
		}
		catch
		{
		}
	}

	internal static bool FleeGuardDue(int now, int lastAt)
	{
		if (Enabled)
		{
			if (lastAt != 0 && now - lastAt < FleeGuardMs)
			{
				return now - lastAt < 0;
			}
			return true;
		}
		return false;
	}
}
