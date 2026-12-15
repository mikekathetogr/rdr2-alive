using System;
using System.Reflection;

namespace TestBench;

internal static class PersonalityTestRun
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
			if (type == null)
			{
				return "Hostage 0.6.110 is not running (no [Personality] in the loaded Hostage).";
			}
			FieldInfo field = type.GetField("TestForce", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				return "this Hostage has no TestForce.";
			}
			string text = ((what == "clear") ? "" : "cycle");
			field.SetValue(null, text);
			if (text == "cycle")
			{
				try
				{
					type.GetMethod("ResetCycle", BindingFlags.Static | BindingFlags.Public)?.Invoke(null, null);
				}
				catch
				{
				}
			}
			Log.Info("[PERSONALITY-TEST] TestForce=" + ((text.Length == 0) ? "(cleared)" : text));
			return (text.Length == 0) ? "Personality force cleared (rolls are seeded again)." : "Personality force on: the next men roll coward, stubborn, normal, coward ...";
		}
		catch (Exception ex)
		{
			return "could not set the force (" + ex.Message + ")";
		}
	}
}
