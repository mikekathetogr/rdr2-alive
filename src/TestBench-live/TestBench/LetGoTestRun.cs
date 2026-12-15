using System;
using System.Reflection;

namespace TestBench;

internal static class LetGoTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			Type type = Bridges.HostageType("HostageMod.EscortLetGoCore");
			if (type == null)
			{
				return "Hostage 0.6.116 is not running (no [EscortLetGo] in the loaded Hostage).";
			}
			FieldInfo field = type.GetField("TestKick", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				return "this Hostage has no TestKick.";
			}
			bool flag = what != "clear";
			field.SetValue(null, flag);
			Log.Info("[LETGO-TEST] TestKick=" + (flag ? "on" : "(cleared)"));
			return flag ? "Let-go test on: the next man you hold with hands up is grabbed by Hostage, then let go by a simulated E tap." : "Let-go test cleared.";
		}
		catch (Exception ex)
		{
			return "could not set the let-go test (" + ex.Message + ")";
		}
	}
}
