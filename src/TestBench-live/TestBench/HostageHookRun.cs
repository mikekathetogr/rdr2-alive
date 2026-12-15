using System;
using System.Reflection;

namespace TestBench;

internal static class HostageHookRun
{
	public static string LiveVersion()
	{
		try
		{
			Type type = Bridges.HostageType("HostageMod.PersonalityCore");
			return (type == null) ? null : type.Assembly.GetName().Version.ToString();
		}
		catch
		{
			return null;
		}
	}

	public static string Gate(string step)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		string text = Core.StepArg(step, 2);
		if (HostageRowsCore.Find(text) == null)
		{
			return HostageRowsCore.ArgText("gate");
		}
		string text2 = LiveVersion();
		if (text2 == null || !HostageRowsCore.VersionOk(text, text2))
		{
			string text3 = HostageRowsCore.NeedText(text, text2);
			Log.Info("[HROWS] gate:" + text + " " + text3);
			return text3;
		}
		return null;
	}

	public static string Do(string cmd, string arg)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (!HostageRowsCore.Known(cmd))
			{
				return HostageRowsCore.UnknownText(cmd);
			}
			if (!HostageRowsCore.ArgOk(cmd, arg))
			{
				return HostageRowsCore.ArgText(cmd);
			}
			if (cmd == "gate")
			{
				return "";
			}
			Type type = Bridges.HostageType("HostageMod.PersonalityCore");
			Type type2 = Bridges.HostageType("HostageMod.UnarmedWeightsCore");
			string text;
			switch (cmd)
			{
			case "force":
			{
				FieldInfo fieldInfo2 = type?.GetField("TestForce", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (fieldInfo2 == null)
				{
					text = "this Hostage has no TestForce.";
					break;
				}
				fieldInfo2.SetValue(null, arg);
				try
				{
					type.GetMethod("ResetCycle", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.Invoke(null, null);
				}
				catch
				{
				}
				text = "the next men Hostage rolls are " + ((arg == "cycle") ? "coward, stubborn, normal ..." : arg) + ".";
				break;
			}
			case "legacy":
			{
				FieldInfo fieldInfo = type2?.GetField("Enabled", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (fieldInfo == null)
				{
					text = "this Hostage has no weighted behaviour model (0.6.121): its old run / fight gates already run.";
					break;
				}
				fieldInfo.SetValue(null, false);
				text = "weighted model off for this test: the 0.6.117 [UNARMED] lines are logged.";
				break;
			}
			case "count":
			{
				FieldInfo fieldInfo3 = Bridges.HostageType("HostageMod.GritOddsCore")?.GetField("TestCountRiders", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (fieldInfo3 == null)
				{
					text = "this Hostage has no TestCountRiders (needs 0.6.122): the riders stay excluded from the odds.";
					break;
				}
				fieldInfo3.SetValue(null, true);
				text = "TestBench riders now COUNT in the odds (grit, unarmed choice, assess) for this test.";
				break;
			}
			default:
				try
				{
					Bridges.HostageType("HostageMod.GritOddsCore")?.GetField("TestCountRiders", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, false);
				}
				catch
				{
				}
				type?.GetField("TestForce", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, "");
				type2?.GetField("Enabled", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.SetValue(null, true);
				text = "Hostage test settings cleared (rolls are seeded again, weighted model on).";
				break;
			}
			Log.Info(HostageRowsCore.Log(cmd, arg, text));
			return text;
		}
		catch (Exception ex)
		{
			return "could not run the Hostage test step " + cmd + " (" + ex.Message + ")";
		}
	}
}
