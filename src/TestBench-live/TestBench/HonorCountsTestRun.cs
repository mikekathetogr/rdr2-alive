using System;
using System.Reflection;

namespace TestBench;

internal static class HonorCountsTestRun
{
	public const string GateStep = "honorcounts:gate";

	public static bool IsGate(string step)
	{
		return step == "honorcounts:gate";
	}

	public static string LiveHonor()
	{
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					AssemblyName name = assembly.GetName();
					if (string.Equals(name.Name, "Honor", StringComparison.OrdinalIgnoreCase))
					{
						return name.Version.ToString();
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static string Gate()
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		if (Bridges.HostageType("Honor.Core.CountsRules011") != null)
		{
			return null;
		}
		string text = LiveHonor();
		string text2 = PatchCheckCore.NeedsText(PatchCheckCore.Find("honorcounts"), (text == null) ? "Honor is not running" : ("loaded Honor " + text)) + " Nothing was spawned.";
		Log.Info("[HONORCOUNTS] gate: " + text2);
		return text2;
	}

	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (what == "gate")
			{
				return "";
			}
			if (what != "run" && what != "clear")
			{
				return "honorcounts: give gate, run or clear.";
			}
			if (Bridges.HostageType("Honor.Core.CountsRules011") == null)
			{
				Log.Info("[HONORCOUNTS] INFO: Honor 0.1.1 is not installed - nothing to test.");
				return "INFO: Honor 0.1.1 is not installed - nothing to test.";
			}
			string text = Bridges.Hook("Honor", "splitcounts", what);
			Log.Info("[HONORCOUNTS] hook " + what + " -> " + text);
			return text;
		}
		catch (Exception ex)
		{
			return "could not run the Honor counters test (" + ex.Message + ")";
		}
	}
}
