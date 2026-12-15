using System;
using System.Reflection;

namespace TestBench;

internal static class PersistCleanRun
{
	public const string Tag = "[PERSISTCLEAN-TEST]";

	public const string Need = "Needs Hostage 0.6.126 ([PersistClean]). Older Hostage or PersistClean off: INFO, nothing was spawned.";

	public static string LiveHostage()
	{
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					AssemblyName name = assembly.GetName();
					if (string.Equals(name.Name, "Hostage", StringComparison.OrdinalIgnoreCase))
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

	public static Func<string, string> Hook()
	{
		try
		{
			return AppDomain.CurrentDomain.GetData("HostageMod.v1.PersistCleanHook") as Func<string, string>;
		}
		catch
		{
			return null;
		}
	}

	public static string Gate()
	{
		if (Hook() != null)
		{
			return null;
		}
		string text = LiveHostage();
		string text2 = ((text == null) ? "Hostage is not running. Needs Hostage 0.6.126 ([PersistClean]). Older Hostage or PersistClean off: INFO, nothing was spawned." : ("loaded Hostage " + text + " has no PersistClean hook. Needs Hostage 0.6.126 ([PersistClean]). Older Hostage or PersistClean off: INFO, nothing was spawned."));
		Log.Info("[PERSISTCLEAN-TEST] gate: " + text2);
		return text2;
	}

	public static string Do()
	{
		string text = Gate();
		if (text != null)
		{
			return text;
		}
		Func<string, string> func = Hook();
		string text2;
		try
		{
			text2 = func("start") ?? "";
		}
		catch (Exception ex)
		{
			return "PersistClean hook start failed: " + ex.Message;
		}
		Log.Info("[PERSISTCLEAN-TEST] start: " + text2);
		if (text2.StartsWith("[PERSISTCLEAN-TEST] INFO", StringComparison.Ordinal) || text2.StartsWith("[PERSISTCLEAN-TEST] FAIL", StringComparison.Ordinal))
		{
			return text2;
		}
		string text3;
		try
		{
			text3 = func("judge") ?? "";
		}
		catch (Exception ex2)
		{
			return "PersistClean hook judge failed: " + ex2.Message;
		}
		Log.Info("[PERSISTCLEAN-TEST] judge: " + text3);
		if (!string.IsNullOrEmpty(text3))
		{
			return text3;
		}
		return text2;
	}
}
