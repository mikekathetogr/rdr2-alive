using System;
using System.Reflection;

namespace TestBench;

internal static class StayPutTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			Type type = Bridges.HostageType("HostageMod.StayPutCore");
			if (type == null)
			{
				return "Hostage 0.6.112 is not running (no [HoldWalk] StayPut in the loaded Hostage).";
			}
			FieldInfo field = type.GetField("TestKick", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				return "this Hostage has no TestKick.";
			}
			bool flag = what != "clear";
			field.SetValue(null, flag);
			Log.Info("[STAYPUT-TEST] TestKick=" + (flag ? "on" : "(cleared)"));
			return flag ? "StayPut test on: the next man you hold with hands up gets one flee task after 3 s." : "StayPut test cleared.";
		}
		catch (Exception ex)
		{
			return "could not set the StayPut test (" + ex.Message + ")";
		}
	}
}
