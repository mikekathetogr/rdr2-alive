using System;
using System.Reflection;

namespace TestBench;

internal static class EventsTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			Type type = Bridges.HostageType("HostageMod.EventsCore");
			if (type == null)
			{
				return "Hostage 0.6.108 is not running (no [Events] prototype in the loaded Hostage).";
			}
			FieldInfo field = type.GetField("ForceRequest", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field == null)
			{
				return "this Hostage has no ForceRequest.";
			}
			string text = ((what == "clear") ? "clear" : "ambush_gang");
			field.SetValue(null, text);
			Log.Info("[EVENTS-TEST] ForceRequest=" + text);
			return (text == "clear") ? "Event cleared." : "A gang ambush is being forced (Hostage checks its blockers first).";
		}
		catch (Exception ex)
		{
			return "could not force (" + ex.Message + ")";
		}
	}
}
