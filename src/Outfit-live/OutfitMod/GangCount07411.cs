using System.Collections.Generic;

namespace OutfitMod;

internal static class GangCount07411
{
	public static bool ActiveMenCount = true;

	public static bool Unavailable(string state)
	{
		if (!(state == "dead") && !(state == "held"))
		{
			return state == "gone";
		}
		return true;
	}

	public static int MenCount(IEnumerable<string> states, bool activeOnly)
	{
		int i = 0;
		if (states == null)
		{
			return 0;
		}
		foreach (string s in states)
		{
			if (!(activeOnly ? Unavailable(s) : (s == "dead")))
			{
				i++;
			}
		}
		return i;
	}

	public static string CfgLine()
	{
		return "[GANGCOUNT] cfg [GangCount] ActiveMenCount=" + ActiveMenCount + (ActiveMenCount ? " (YOUR GANG 'N men' leaves out kidnapped / held, dead and missing men)" : " (= 0.7.408: YOUR GANG 'N men' = everyone not dead, kidnapped men included)");
	}
}
