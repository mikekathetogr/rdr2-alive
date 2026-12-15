using System;

namespace TestBench;

internal static class DlifeRun
{
	public static string Do(string arg)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			string text = (arg ?? "").ToLowerInvariant();
			string cmd = text;
			string arg2 = "";
			if (text == "capforce")
			{
				cmd = "force";
				arg2 = "cap3";
			}
			else if (text != "force" && text != "judge" && text != "clear" && text != "off" && text != "judgeoff" && text != "on")
			{
				return "dlife: argument must be force, capforce, judge, clear, off, judgeoff or on.";
			}
			if (Bridges.HostageType("DistrictLife.Core.Registry") == null)
			{
				Log.Info("[DLIFETEST] INFO: DistrictLife 0.1.0 is not installed (no DistrictLife loaded) - nothing to test.");
				return "INFO: DistrictLife 0.1.0 is not installed (no DistrictLife loaded) - nothing to test.";
			}
			string text2 = Bridges.Hook("DistrictLife", cmd, arg2);
			Log.Info("[DLIFETEST] " + text + " -> " + text2);
			return text2;
		}
		catch (Exception ex)
		{
			return "could not run the DistrictLife test (" + ex.Message + ")";
		}
	}
}
