using System;

namespace StrictLaw.Game;

internal static class WoundsGuard
{
	public static string Status()
	{
		try
		{
			bool flag = AppDomain.CurrentDomain.GetData("WoundsMod.v1.BodyState") != null;
			bool flag2 = AppDomain.CurrentDomain.GetData("WoundsMod.v1.HandsOff") != null;
			if (flag && flag2)
			{
				return "present (BodyState + HandsOff)";
			}
			if (flag)
			{
				return "present (BodyState only)";
			}
			if (flag2)
			{
				return "present (HandsOff only)";
			}
			return "not seen this session";
		}
		catch
		{
			return "lookup failed";
		}
	}
}
