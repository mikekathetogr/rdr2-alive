using System;
using System.Reflection;

namespace TestBench;

internal static class DelayedLethalTestRun
{
	public const string GateStep = "dlethal:gate";

	public static bool IsGate(string step)
	{
		return step == "dlethal:gate";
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

	public static string Gate(string rowId)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		if (Bridges.HostageType("WoundsMod.DelayedLethalRule0958") != null)
		{
			return null;
		}
		string text = LiveWounds();
		string text2 = PatchCheckCore.NeedsText(PatchCheckCore.Find(rowId ?? "dlbelly"), (text == null) ? "Wounds is not running" : ("loaded Wounds " + text)) + " Nothing was spawned.";
		Log.Info("[DLETHAL] gate: " + text2);
		return text2;
	}

	public static string Do(string what, string kase, string variant)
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
				return "dlethal: give gate, run:<case>:<variant> or clear.";
			}
			if (Bridges.HostageType("WoundsMod.DelayedLethalRule0958") == null)
			{
				Log.Info("[DLETHAL] INFO: Wounds 0.9.9.58 is not installed - nothing to test.");
				return "INFO: Wounds 0.9.9.58 is not installed - nothing to test.";
			}
			string text = ((what == "clear") ? "clear" : ("run:" + (kase ?? "belly") + ":" + (variant ?? "plain")));
			string text2 = Bridges.Hook("WoundsMod", "delayedlethal", text);
			Log.Info("[DLETHAL] hook " + text + " -> " + text2);
			return text2;
		}
		catch (Exception ex)
		{
			return "could not run the delayed-lethal test (" + ex.Message + ")";
		}
	}
}
