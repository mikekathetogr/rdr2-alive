namespace HostageMod;

internal static class GPanelCore
{
	public static bool HideLieDownLeadCamp = true;

	public const int MinRepeatMs = 3000;

	public static bool HideLieDown(bool on, bool tied)
	{
		return on && tied;
	}

	public static bool HideLeadCamp(bool on, bool tied)
	{
		return on && tied;
	}

	public static string Line(string surface, string label, int ped, bool lieHidden, bool leadHidden)
	{
		if (!lieHidden && !leadHidden)
		{
			return null;
		}
		string rows = ((lieHidden && leadHidden) ? "Lie down, Lead to camp" : (lieHidden ? "Lie down" : "Lead to camp"));
		return "[GPANEL] " + surface + " for " + (string.IsNullOrEmpty(label) ? "tied man" : label) + " ped " + ped + ": hidden rows: " + rows + " (other rows kept, incl. crew 'take him to camp'; [GPanel] HideLieDownLeadCamp=false restores them)";
	}

	public static bool ShouldLog(string last, string line, int lastAt, int now)
	{
		if (line != null)
		{
			if (!(line != last))
			{
				return now - lastAt >= 3000;
			}
			return true;
		}
		return false;
	}
}
