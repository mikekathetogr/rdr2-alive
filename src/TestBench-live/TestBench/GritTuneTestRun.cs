using System;
using System.Reflection;

namespace TestBench;

internal static class GritTuneTestRun
{
	public static string Run()
	{
		if (!GritTuneTestCore.Enabled)
		{
			return GritTuneTestCore.Off();
		}
		GritTuneTestCore.Reading reading = new GritTuneTestCore.Reading();
		try
		{
			Type type = Bridges.HostageType("HostageMod.GritRules");
			reading.HostagePresent = type != null;
			if (type != null)
			{
				reading.GatesBase = AsInt(Bridges.Field(type, "SurrenderGritThreshold"), reading.GatesBase);
				reading.BraveBase = AsInt(Bridges.Field(type, "BraveThreshold"), reading.BraveBase);
				reading.NormalBase = AsInt(Bridges.Field(type, "NormalThreshold"), reading.NormalBase);
				reading.CowardBase = AsInt(Bridges.Field(type, "CowardThreshold"), reading.CowardBase);
			}
			Type type2 = Bridges.HostageType("HostageMod.GritTune");
			reading.TunePresent = type2 != null;
			if (type2 != null)
			{
				reading.TuneEnabled = Convert.ToBoolean(Bridges.Field(type2, "Enabled") ?? ((object)false));
				reading.Bonus = AsInt(Bridges.Field(type2, "Bonus"), 0);
				MethodInfo method = type2.GetMethod("Eff", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					reading.GatesEff = AsInt(method.Invoke(null, new object[1] { reading.GatesBase }), -1);
					reading.BraveEff = AsInt(method.Invoke(null, new object[1] { reading.BraveBase }), -1);
					reading.NormalEff = AsInt(method.Invoke(null, new object[1] { reading.NormalBase }), -1);
					reading.CowardEff = AsInt(method.Invoke(null, new object[1] { reading.CowardBase }), -1);
				}
			}
		}
		catch (Exception ex)
		{
			return "FAIL: could not read the grit grid (" + ex.Message + "). Watch Hostage.log [GRIT] instead.";
		}
		return GritTuneTestCore.Judge(reading);
	}

	private static int AsInt(object o, int d)
	{
		try
		{
			return (o == null) ? d : Convert.ToInt32(o);
		}
		catch
		{
			return d;
		}
	}
}
