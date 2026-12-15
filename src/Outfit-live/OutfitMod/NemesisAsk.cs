using System;

namespace OutfitMod;

internal static class NemesisAsk
{
	public static bool Start(int ped, out string why)
	{
		why = null;
		if (ped == 0)
		{
			why = "no ped";
			return false;
		}
		try
		{
			if (AppDomain.CurrentDomain.GetData("NemesisMod.v1.Interrogate") is Func<int, string> fn)
			{
				string r = fn(ped);
				if (r == "ok")
				{
					return true;
				}
				why = (string.IsNullOrEmpty(r) ? "no reply" : r);
				return false;
			}
		}
		catch (Exception ex)
		{
			why = ex.Message;
			return false;
		}
		why = "needs NemesisMod X-ray 2.3";
		return false;
	}
}
