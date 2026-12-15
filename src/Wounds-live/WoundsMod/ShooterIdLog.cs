using System.Globalization;

namespace WoundsMod;

internal static class ShooterIdLog
{
	public static bool Enabled = true;

	public static bool ShouldLog(bool enabled, bool held, bool melee)
	{
		if (enabled && held)
		{
			return !melee;
		}
		return false;
	}

	public static string Who(int damager, int player)
	{
		if (damager != 0)
		{
			if (damager != player)
			{
				return "ped " + damager;
			}
			return "you";
		}
		return "none (damager 0)";
	}

	public static string Verdict(int damager, int player, int msSincePlayerShot)
	{
		if (damager == player && player != 0)
		{
			return "damager is you";
		}
		if (damager == 0)
		{
			if (msSincePlayerShot < 0 || msSincePlayerShot >= 1500)
			{
				return "damager unknown, you did not fire in the last 1.5 s";
			}
			return "damager unknown, you fired " + msSincePlayerShot + " ms ago (unproven)";
		}
		return "damager is another ped" + ((msSincePlayerShot >= 0 && msSincePlayerShot < 1500) ? (", you also fired " + msSincePlayerShot + " ms ago") : ", you did not fire in the last 1.5 s");
	}

	public static string Line(int victim, string part, string weapon, string who, string verdict, float distToVictim, float victimToPlayer, bool hogtied, string src)
	{
		return "[SHOOTERID] held ped " + victim + " hit (" + (part ?? "?") + ", " + (weapon ?? "?") + ", " + (src ?? "?") + ") by " + who + "; " + verdict + "; shooter-to-victim " + ((distToVictim >= 0f) ? (distToVictim.ToString("0.0", CultureInfo.InvariantCulture) + " m") : "?") + ", victim-to-you " + ((victimToPlayer >= 0f) ? (victimToPlayer.ToString("0.0", CultureInfo.InvariantCulture) + " m") : "?") + (hogtied ? ", hogtied" : "");
	}
}
