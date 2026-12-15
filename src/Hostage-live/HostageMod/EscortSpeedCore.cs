using System.Globalization;

namespace HostageMod;

public static class EscortSpeedCore
{
	public static int IniDefault = 2;

	public static bool PanelChose;

	public static string IniRaw = "run";

	public const float TestM = 40f;

	public static bool ApplyIni(string raw)
	{
		IniRaw = raw ?? "";
		int i = LeadFollowCore.ParseName(raw);
		bool num = i >= 0;
		IniDefault = (num ? i : 2);
		if (!PanelChose)
		{
			LeadFollowCore.Mode = IniDefault;
		}
		return num;
	}

	public static void PanelCycled()
	{
		PanelChose = true;
	}

	public static string Status()
	{
		return "[ESCORTSPEED] Hostage 0.6.130 [Escort] Speed=" + ((IniRaw.Length == 0) ? "(missing)" : IniRaw) + " -> ini default " + LeadFollowCore.Name(IniDefault) + "; current escort speed " + LeadFollowCore.Name(LeadFollowCore.Effective(LeadFollowCore.SpeedRow, LeadFollowCore.Mode)) + " (task speed " + LeadFollowCore.MoveSpeed(LeadFollowCore.SpeedRow, LeadFollowCore.Mode).ToString("0.0", CultureInfo.InvariantCulture) + ", walkOnly=" + LeadFollowCore.WalkOnly(LeadFollowCore.SpeedRow, LeadFollowCore.Mode) + "); panel chose this session=" + PanelChose + "; SpeedRow=" + LeadFollowCore.SpeedRow + " EscortRun=" + EscortRunCore.Enabled;
	}

	public static string Judge(float walked, bool anyFollow, float nearestFollowDist, float followDistance)
	{
		if (!anyFollow)
		{
			return "INFO";
		}
		if (walked < 40f)
		{
			return "INFO";
		}
		if (nearestFollowDist <= followDistance + 3f)
		{
			return "PASS";
		}
		if (nearestFollowDist > 15f)
		{
			return "FAIL";
		}
		return "INFO";
	}
}
