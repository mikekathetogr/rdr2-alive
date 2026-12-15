using System;
using System.Globalization;

namespace OutfitMod;

internal static class TieDiag
{
	public static bool Enabled = true;

	public static bool SettleEnabled = true;

	public static int SettleMs = 3000;

	public const string LogTag = "[TIEDIAG]";

	public static int ClampSettle(int v)
	{
		return Math.Max(0, Math.Min(15000, v));
	}

	public static bool IsFail(string why)
	{
		if (!string.IsNullOrEmpty(why))
		{
			return why.IndexOf("did not take", StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	public static bool SettleWait(bool enabled, bool ragdoll, ref int settleAt, int now)
	{
		if (!enabled || !Enabled || SettleMs <= 0 || !ragdoll)
		{
			return false;
		}
		if (settleAt == 0)
		{
			settleAt = ((now == 0) ? 1 : now);
		}
		return now - settleAt < SettleMs;
	}

	public static string Line(string job, int captive, string why, string state)
	{
		return "[TIEDIAG] " + job + " ped " + captive + ": " + why + " | " + state;
	}

	public static string State(bool ragdoll, bool handsOff, bool writhe, string pulse, string body, bool hogtied, bool being, bool held, bool carried, float distM, bool riderAlive, bool riderDown)
	{
		return "ragdoll=" + (ragdoll ? 1 : 0) + " handsOff=" + (handsOff ? 1 : 0) + " writhe=" + (writhe ? 1 : 0) + " pulse=" + (string.IsNullOrEmpty(pulse) ? "?" : pulse) + " body=" + (string.IsNullOrEmpty(body) ? "?" : body) + " hogtied=" + (hogtied ? 1 : 0) + " beingHogtied=" + (being ? 1 : 0) + " heldByHostage=" + (held ? 1 : 0) + " carried=" + (carried ? 1 : 0) + " riderDist=" + distM.ToString("0.0", CultureInfo.InvariantCulture) + "m rider=" + ((!riderAlive) ? "dead" : (riderDown ? "down" : "ok"));
	}

	public static string CfgLine(bool enabled, bool settle, int ms)
	{
		return "[TIEDIAG] " + (enabled ? ("on: failed ties are logged with the captive's state; " + (settle ? ("collapsed men settle up to " + ms + " ms before the hogtie order") : "settle wait off")) : "off = 0.7.377");
	}
}
