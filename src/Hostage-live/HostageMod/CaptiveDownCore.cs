using System;

namespace HostageMod;

public static class CaptiveDownCore
{
	public enum Act
	{
		None,
		Collapse,
		Stay,
		Recovered,
		Dead,
		Carried,
		Expired
	}

	public static bool Enabled = true;

	public const int MaxHoldMs = 600000;

	public const int RecoverMs = 2500;

	public const int LogEveryMs = 30000;

	public static bool SpineStay = true;

	public static bool Down(bool wOut, bool cantStand, bool onGround)
	{
		if (!wOut)
		{
			return cantStand && onGround;
		}
		return true;
	}

	public static bool IsSpine(string why)
	{
		if (!string.IsNullOrEmpty(why))
		{
			return why.IndexOf("spine", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public static bool Down(bool wOut, bool cantStand, bool onGround, bool spine)
	{
		if (!wOut)
		{
			if (cantStand)
			{
				if (!onGround)
				{
					return SpineStay && spine;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public static bool Collapsed(bool enabled, bool exists, bool dead, bool owned, bool carried, bool wOut, bool cantStand, bool onGround)
	{
		if (enabled && exists && !dead && !owned && !carried)
		{
			return Down(wOut, cantStand, onGround);
		}
		return false;
	}

	public static Act Step(bool enabled, bool already, bool exists, bool dead, bool owned, bool carried, bool wOut, bool cantStand, bool onGround, int ageMs, int upMs, bool spine = false)
	{
		if (!enabled)
		{
			return Act.None;
		}
		if (!already)
		{
			if (!(enabled && exists) || dead || owned || carried || !Down(wOut, cantStand, onGround, spine))
			{
				return Act.None;
			}
			return Act.Collapse;
		}
		if (!exists || owned)
		{
			return Act.None;
		}
		if (dead)
		{
			return Act.Dead;
		}
		if (carried)
		{
			return Act.Carried;
		}
		if (ageMs < 0 || ageMs >= 600000)
		{
			return Act.Expired;
		}
		if (Down(wOut, cantStand, onGround, spine))
		{
			return Act.Stay;
		}
		if (upMs < 2500)
		{
			return Act.Stay;
		}
		return Act.Recovered;
	}

	public static bool LiftFlagsOnce(bool wOut)
	{
		return !wOut;
	}

	public static string CollapseLog(int ped, string why, bool wOut, bool lifted)
	{
		return "[CAPTIVEDOWN] ped=" + ped + " collapsed while held (" + (why ?? "down") + "): stays a captive - hold kept, crew may tie / heal / collect him; " + (lifted ? "Hostage's own hold flags lifted once (he is still awake)" : ("nothing written to him (" + (wOut ? "knocked out" : "no flags to lift") + ")"));
	}

	public static string StayLog(int ped, int sec)
	{
		return "[CAPTIVEDOWN] ped=" + ped + " still down and held (" + sec + " s) - nothing written to him";
	}

	public static string RecoveredLog(int ped)
	{
		return "[CAPTIVEDOWN] ped=" + ped + " is up again - normal hands-up rules";
	}

	public static string QuietLog(int ped, string why)
	{
		return "[CAPTIVEDOWN] ped=" + ped + " " + why + " - released from the captive list, nothing written to the body";
	}
}
