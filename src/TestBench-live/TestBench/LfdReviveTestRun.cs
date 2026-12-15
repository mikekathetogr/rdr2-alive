using System;
using System.Reflection;

namespace TestBench;

internal static class LfdReviveTestRun
{
	public const string GateStep = "lfdrevive:gate";

	public static bool IsGate(string step)
	{
		return step == "lfdrevive:gate";
	}

	public static string LiveWounds()
	{
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					AssemblyName name = assembly.GetName();
					if (string.Equals(name.Name, "Wounds", StringComparison.OrdinalIgnoreCase))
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
		if (Bridges.HostageType("WoundsMod.LfdReviveRules0955") != null)
		{
			return null;
		}
		string text = LiveWounds();
		string text2 = PatchCheckCore.NeedsText(PatchCheckCore.Find("lfdrevive"), (text == null) ? "Wounds is not running" : ("loaded Wounds " + text)) + " Nothing was spawned.";
		Log.Info("[LFDREVIVE] gate: " + text2);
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
				return "lfdrevive: give gate, run or clear.";
			}
			if (Bridges.HostageType("WoundsMod.LfdReviveRules0955") == null)
			{
				Log.Info("[LFDREVIVE] INFO: Wounds 0.9.9.55 is not installed - nothing to test.");
				return "INFO: Wounds 0.9.9.55 is not installed - nothing to test.";
			}
			string text = Bridges.Hook("WoundsMod", "lfdrevive", what);
			Log.Info("[LFDREVIVE] hook " + what + " -> " + text);
			return text;
		}
		catch (Exception ex)
		{
			return "could not run the left-for-dead revive test (" + ex.Message + ")";
		}
	}
}
