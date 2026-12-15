using System;

namespace TestBench;

internal static class PfCheckTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (what != "fight")
			{
				return "pfcheck: only 'fight' is known.";
			}
			string text = Bridges.Hook("OutfitMod", "pfcheck", "fight");
			Log.Info("[PFCHECK-TEST] " + text);
			return text;
		}
		catch (Exception ex)
		{
			return "could not start the post-fight test (" + ex.Message + ")";
		}
	}
}
