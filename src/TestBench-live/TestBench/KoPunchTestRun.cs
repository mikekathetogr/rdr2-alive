using System;

namespace TestBench;

internal static class KoPunchTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			string text = (what ?? "").Split(':')[0];
			if (text != "bound" && text != "cuffed" && text != "free" && text != "clear")
			{
				return "kopunch: give bound, cuffed, free or clear.";
			}
			string text2 = Bridges.Hook("WoundsMod", "kopunch", what);
			Log.Info("[KOPUNCH-TEST] hook " + what + " -> " + text2);
			return text2;
		}
		catch (Exception ex)
		{
			return "could not run the kopunch test (" + ex.Message + ")";
		}
	}
}
