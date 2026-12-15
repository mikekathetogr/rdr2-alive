using System;
using System.Globalization;

namespace NemesisSystem;

internal static class P4CrewRatRules
{
	public static int Handle(string text, string name)
	{
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(name))
		{
			return 0;
		}
		string b = name.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
		string[] array = text.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim('\r').Split('|');
			if (array2.Length == 4 && !(array2[0] != "CH") && !(array2[1] != "1") && array2[2].Length != 0 && string.Equals(array2[2], b, StringComparison.Ordinal) && int.TryParse(array2[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result != 0)
			{
				return result;
			}
		}
		return 0;
	}

	public static bool Known(string side, string state, bool intel)
	{
		if (side == "crew" && intel)
		{
			if (!(state == "active"))
			{
				return state == "found";
			}
			return true;
		}
		return false;
	}

	public static bool Allowed(P4SpotCfg c, int guards, bool ratInGuardRange)
	{
		if (!c.GuardGate)
		{
			return true;
		}
		return guards - (ratInGuardRange ? 1 : 0) > 0;
	}
}
