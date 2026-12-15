using System;

namespace TestBench;

internal static class OutfitHookRun
{
	public static string Do(string cmd, string arg)
	{
		if (!PatchCheckCore.Enabled)
		{
			return PatchCheckCore.Off();
		}
		try
		{
			if (!OutfitRowsCore.Known(cmd))
			{
				return OutfitRowsCore.UnknownText(cmd);
			}
			if (!OutfitRowsCore.ArgOk(cmd, arg))
			{
				return OutfitRowsCore.ArgText(cmd);
			}
			string text = Bridges.OutfitVersion();
			if (text == null || !OutfitRowsCore.VersionOk(cmd, text))
			{
				string text2 = OutfitRowsCore.NeedText(cmd, text);
				Log.Info("[OHOOK] " + cmd + ":" + arg + " " + text2);
				return text2;
			}
			int num = OutfitRowsCore.PrioFor(cmd);
			bool flag = false;
			int previous = 0;
			string err = null;
			if (num >= 0)
			{
				flag = Bridges.TrySetCrewPriority(num, out previous, out var _, out err);
			}
			string text3;
			try
			{
				text3 = Bridges.Hook("OutfitMod", cmd, arg);
			}
			finally
			{
				if (flag)
				{
					try
					{
						Bridges.TrySetCrewPriority(previous, out var _, out var _, out var _);
					}
					catch
					{
					}
				}
			}
			string text4 = OutfitRowsCore.Log(cmd, arg, text3, flag, SimCore.PrioName(previous));
			if (num >= 0 && !flag)
			{
				text4 = text4 + " (could not set F3 row 9: " + err + ")";
			}
			Log.Info(text4);
			return text3;
		}
		catch (Exception ex)
		{
			return "could not run the Outfit test " + cmd + " (" + ex.Message + ")";
		}
	}
}
