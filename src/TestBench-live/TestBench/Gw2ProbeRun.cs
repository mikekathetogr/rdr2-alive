using System;

namespace TestBench;

internal static class Gw2ProbeRun
{
	public static string Do(string arg)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (!string.Equals(arg, "probe", StringComparison.OrdinalIgnoreCase))
			{
				return "gw2: argument must be probe.";
			}
			if (Bridges.HostageType("GangWar2.Core.W2Hooks") == null)
			{
				Log.Info("[GW2PROBE] INFO: GangWar2 2.0.0 is not installed (no GangWar2 loaded) - nothing to probe.");
				return "INFO: GangWar2 2.0.0 is not installed (no GangWar2 loaded) - nothing to probe.";
			}
			string text = Bridges.Hook("GangWar2", "probe", "");
			Log.Info("[GW2PROBE] probe -> " + text);
			return text;
		}
		catch (Exception ex)
		{
			return "could not run the GangWar2 probe (" + ex.Message + ")";
		}
	}
}
