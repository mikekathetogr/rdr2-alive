using System;

namespace TestBench;

internal static class ChronicleRun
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
			if (text != "selftest" && text != "hostagecheck" && text != "newtest")
			{
				return "chron: argument must be selftest, hostagecheck or newtest.";
			}
			if (Bridges.HostageType("Chronicle.Core.Journal") == null)
			{
				Log.Info("[CHRONTEST] INFO: Chronicle is not installed (no Chronicle loaded) - nothing to test.");
				return "INFO: Chronicle is not installed (no Chronicle loaded) - nothing to test.";
			}
			string text2 = Bridges.Hook("Chronicle", text, "");
			Log.Info("[CHRONTEST] " + text + " -> " + text2);
			return text2;
		}
		catch (Exception ex)
		{
			return "could not run the Chronicle test (" + ex.Message + ")";
		}
	}
}
