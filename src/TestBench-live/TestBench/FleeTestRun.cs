using System;
using System.Reflection;

namespace TestBench;

internal static class FleeTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			Type type = Bridges.HostageType("HostageMod.PersonalityCore");
			Type type2 = Bridges.HostageType("HostageMod.FleeCore");
			if (type == null || type2 == null)
			{
				return "Hostage 0.6.111 is not running (no [Flee] in the loaded Hostage).";
			}
			FieldInfo field = type.GetField("TestForce", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo field2 = type2.GetField("TestPct", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null || field2 == null)
			{
				return "this Hostage has no TestForce / TestPct.";
			}
			bool flag = what == "clear";
			field.SetValue(null, flag ? "" : "cycle");
			field2.SetValue(null, flag ? (-1) : 100);
			if (!flag)
			{
				try
				{
					type.GetMethod("ResetCycle", BindingFlags.Static | BindingFlags.Public)?.Invoke(null, null);
				}
				catch
				{
				}
			}
			Log.Info("[FLEE-TEST] TestForce=" + (flag ? "(cleared)" : "cycle") + " TestPct=" + (flag ? "off" : "100"));
			return flag ? "Flee test cleared (rolls are seeded again, 25% as in the ini)." : "Flee test on: the next men roll coward, stubborn, normal ...; a normal man always passes his flee roll.";
		}
		catch (Exception ex)
		{
			return "could not set the flee test (" + ex.Message + ")";
		}
	}
}
