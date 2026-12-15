using System;
using RDR2;
using RDR2.Math;

namespace TestBench;

internal static class DeadNameTestRun
{
	public static string Do(string what)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (!(Bridges.Get("WoundsMod.v1.DeadCardName") is Func<int, string> func))
			{
				return "Wounds 0.9.9.50 is not running (no WoundsMod.v1.DeadCardName bus).";
			}
			Vector3 position = N.Coords(N.PlayerPed());
			int num = 0;
			int num2 = 0;
			string text = "";
			Ped[] allPeds = World.GetAllPeds();
			for (int i = 0; i < allPeds.Length; i++)
			{
				int handle = allPeds[i].Handle;
				if (handle != 0 && N.Exists(handle) && N.IsDead(handle) && N.IsHuman(handle) && !(N.Coords(handle).DistanceTo(position) > 40f))
				{
					num++;
					string text2 = "";
					try
					{
						text2 = func(handle) ?? "";
					}
					catch
					{
					}
					if (text2.Length > 0)
					{
						num2++;
						text = text2;
					}
				}
			}
			Log.Info("[DEADNAME-TEST] dead men within 40 m: " + num + ", with a header name: " + num2 + ((text.Length > 0) ? (" (last " + text + ")") : ""));
			return (num == 0) ? "No dead man within 40 m - kill one of the test men (a named man shows his name), then press Enter again." : (num + " dead man/men checked, " + num2 + " with a name for the header (see Wounds.log [DEADNAME]).");
		}
		catch (Exception ex)
		{
			return "could not run the dead-name check (" + ex.Message + ")";
		}
	}
}
