using System;

namespace TestBench;

internal static class PersistDupRun
{
	public const string Tag = "[PERSISTDUP-TEST]";

	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		if (!PatchMenuCore.Tonight)
		{
			return "Tonight's rows are off ([TestBench] TonightRows=false).";
		}
		try
		{
			Func<string, string> func = PersistCleanRun.Hook();
			if (func == null)
			{
				string text = "INFO: Hostage 0.6.131 persistdup test is not available (Hostage not running or older than 0.6.131). Nothing was spawned.";
				Log.Info("[PERSISTDUP-TEST] gate: " + text);
				return text;
			}
			string text2 = (string.Equals(what, "judge", StringComparison.OrdinalIgnoreCase) ? "persistdup judge" : "persistdup");
			string text3 = func(text2) ?? "";
			Log.Info("[PERSISTDUP-TEST] " + text2 + " -> " + text3);
			return text3;
		}
		catch (Exception ex)
		{
			return "could not run the Hostage persistdup test (" + ex.Message + ")";
		}
	}
}
