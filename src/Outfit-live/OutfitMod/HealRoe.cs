namespace OutfitMod;

internal static class HealRoe
{
	public static bool Enabled = true;

	public const int Gang = 0;

	public const int Hostages = 1;

	public const int PrioHostages = 0;

	public const int PrioAnyMeans = 3;

	public const string LogTag = "[HEALROE]";

	public static int Effective(bool enabled, int choice, int crewPrio)
	{
		if (!enabled || choice >= 1 || (crewPrio != 0 && crewPrio != 3))
		{
			return choice;
		}
		return 1;
	}

	public static string RaisedLine(int choice, int prio)
	{
		return "[HEALROE] heal choice " + ((choice == 0) ? "my gang" : choice.ToString()) + " raised to \"take hostages and heal them\" because F3 row 9 is " + ((prio == 3) ? "CAPTURE BY ANY MEANS" : "TAKE THEM ALIVE") + " (saved choice unchanged; [Heal] FollowRoe=false stops this)";
	}

	public static string CfgLine(bool enabled)
	{
		return "[HEALROE] " + (enabled ? "on: take-alive / any-means ROE heal captives even when the heal row says my gang" : "off = 0.7.375 (the saved heal choice alone decides)");
	}
}
