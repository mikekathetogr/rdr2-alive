using System;
using System.Reflection;

namespace TestBench;

internal static class SmallEntryTestRun
{
	public const string GateStep = "smallentry:gate";

	public static bool IsGate(string step)
	{
		return step == "smallentry:gate";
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
		if (Bridges.HostageType("WoundsMod.SmallEntryRules0953") != null)
		{
			return null;
		}
		string text = LiveWounds();
		string text2 = PatchCheckCore.NeedsText(PatchCheckCore.Find("smallentry"), (text == null) ? "Wounds is not running" : ("loaded Wounds " + text)) + " Nothing was spawned.";
		Log.Info("[SMALLENTRY] gate: " + text2);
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
			if (what != "paint" && what != "clear")
			{
				return "smallentry: give gate, paint or clear.";
			}
			if (Bridges.HostageType("WoundsMod.SmallEntryRules0953") == null)
			{
				Log.Info("[SMALLENTRY] INFO: Wounds 0.9.9.53 is not installed - nothing to test.");
				return "INFO: Wounds 0.9.9.53 is not installed - nothing to test.";
			}
			string text = Bridges.Hook("WoundsMod", "smallentry", what);
			Log.Info("[SMALLENTRY] hook " + what + " -> " + text);
			return text;
		}
		catch (Exception ex)
		{
			return "could not run the small-entry test (" + ex.Message + ")";
		}
	}
}
